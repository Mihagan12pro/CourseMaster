namespace CourseMaster.Domain.Enums
{
    public enum CourseFileStatus
    {
        Draft,

        SendedToAuthor,
        SendedForModeration,

        AcceptedByAuthor,
        RejectedByAuthor,

        AcceptedByAdmin,
        RejectedByAdmin
    }
}
