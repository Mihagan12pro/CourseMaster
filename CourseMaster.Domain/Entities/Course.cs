using CourseMaster.Domain.Enums;
using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public required CourseStatus Status { get; set; }
    }
}
