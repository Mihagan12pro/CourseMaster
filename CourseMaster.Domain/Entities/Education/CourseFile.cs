using CourseMaster.Domain.Entities.Human;
using CourseMaster.Domain.Enums;
using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Entities.Education
{
    public class CourseFile
    {
        public Guid Id { get; set; }
        public required Guid CourseId { get; set; }
        public required Guid AdderId { get; set; }
        

        public required CourseFileStatus Status { get; set; }

        public required string Name { get; set; }

        public required string Path { get; set; }

        [JsonIgnore]
        public Course? Course { get; set; }

        [JsonIgnore]
        public User? Adder { get; set; }
    }
}
