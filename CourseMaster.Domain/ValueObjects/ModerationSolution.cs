using CourseMaster.Domain.Entities;

namespace CourseMaster.Domain.ValueObjects
{
    public class ModerationSolution
    {
        public Guid Id { get; set; }

        public required bool IsAccepted { get; set; }

        public required Guid CourseId { get; set; }

        public required DateTime DateTime { get; set; }

        public string? Comment { get; set; }

        public Course? Course { get; set; }
    }
}
