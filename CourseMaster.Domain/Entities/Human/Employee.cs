using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Entities.Human
{
    public class Employee
    {
        public int Id { get; set; }

        public required string FullName { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        [JsonIgnore]
        public List<User>? Users { get; set; }
    }
}
