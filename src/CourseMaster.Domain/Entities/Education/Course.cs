using CourseMaster.Domain.Enums;
using CourseMaster.Domain.ValueObjects;
using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Entities.Education
{
    public class Course
    {
        public Guid Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public required CourseStatus Status { get; set; }

        [JsonIgnore]
        public List<ModerationSolution>? ModerationSolutions { get; set; }

        [JsonIgnore]
        public List<CourseFile>? CourseFiles { get; set; }
    }
}
