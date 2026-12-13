using CourseMaster.Domain.Enums;
using CourseMaster.Domain.ValueObjects;

namespace CourseMaster.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public required CourseStatus Status { get; set; }

        public List<ModerationSolution>? ModerationSolutions { get; set; }
    }
}
