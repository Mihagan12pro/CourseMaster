using FileSignatures;
using FileSignatures.Formats;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CourseMaster.Shared.AspNet.Services.Files
{
    internal class FilesServiceV2 : IFilesService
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

            string path = Path.Combine(
                Directory.GetParent(Assembly.GetExecutingAssembly().Location)
                    .Parent
                    .Parent
                    .Parent
                    .Parent
                    .Parent
                    .FullName,
                "static");

            string fileName = string.Format(
                    "{0}.{1}",
                    fileForm.FileName,
                    extension
            );

            string filePath = Path.Combine(
                path,
                fileName
            );

            if (File.Exists(filePath))
            {
                DirectoryInfo guidDirectory = new DirectoryInfo(
                    Path.Combine(path, Guid.NewGuid().ToString())
                );
                guidDirectory.Create();

                filePath = Path.Combine(
                    guidDirectory.FullName,
                    fileName
                );
            }

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await fileForm.CopyToAsync(fileStream);
            }

            return filePath;
        }

        public FilesServiceV2(IFileFormatInspector inspector)
        {
            _inspector = inspector;
        }
    }
}
