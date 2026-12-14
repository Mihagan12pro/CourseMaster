using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Entities.Education
{
    public class CourseFile
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public required string Path { get; set; }

        public required Guid CourseId { get; set; }

        [JsonIgnore]
        public Course? Course { get; set; }
    }
}
