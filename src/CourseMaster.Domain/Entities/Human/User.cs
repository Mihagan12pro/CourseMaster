using CourseMaster.Domain.Entities.Education;
using CourseMaster.Domain.Enums;
using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Entities.Human
{
    public class User
    {
        public Guid Id { get; set; }

        public required Guid SaltId { get; set; }

        public required string Login { get; set; }

        public required int EmployeeId { get; set; }

        public required string HashedPassword { get; set; }

        public required Roles Role { get; set; }

        [JsonIgnore]
        public Employee? Employee { get; set; }

        [JsonIgnore]
        public List<CourseFile>? Files { get; set; }
    }
}
