namespace CourseMaster.Domain.Pivots
{
    public class CourseAuthor
    {
        public required Guid AuthorId { get; set; }

        public required Guid CourseId { get; set; }
    }
}
