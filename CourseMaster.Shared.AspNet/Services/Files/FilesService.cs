using FileSignatures;
using FileSignatures.Formats;
using Microsoft.AspNetCore.Http;
using System.Reflection;

namespace CourseMaster.Shared.AspNet.Services.Files
{
    internal class FilesService : IFilesService
    {
        private readonly IFileFormatInspector _inspector;

        public async Task<string> SaveAsync(IFormFile fileForm, CancellationToken token)
        {
            using var stream = fileForm.OpenReadStream();

            var format = _inspector.DetermineFileFormat(stream);

            string extension = string.Empty;

            if (format is Pdf)
                extension = "pdf";
            else if (format is Word)
                extension = "docx";
            else if (format is PowerPoint)
                extension = "pptx";
            else
                throw new Exception("Invalid file format!");

            if (fileForm.Length > 50 * 1024 * 1024)
                throw new Exception("The input file size must not exceed 50 MB!");

            if (fileForm.FileName.Contains("__"))
                throw new Exception("The input file name must not contain '__'!");

            string path = Path.Combine(
                Directory.GetParent(Assembly.GetExecutingAssembly().Location)
                    .Parent
                    .Parent
                    .Parent
                    .Parent
                    .FullName, 
                "static",
                string.Format("{0}__{1}.{2}", fileForm.Name, Guid.NewGuid(), extension
            ));

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await fileForm.CopyToAsync(fileStream);
            }

            return path;
        }

        public FilesService(IFileFormatInspector inspector)
        {
            _inspector = inspector;
        }
    }
}
