using CourseMaster.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Files.Contracts
{
    public record GetFileDto(
        Guid Id, 
        string FileName,
        CourseFileStatus Status
    );
}
