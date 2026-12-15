namespace CourseMaster.Domain.Enums
{
    public enum CourseFileStatus
    {
        Draft,

        SendedToAuthor,
        SentForModeration,

        AcceptedByAuthor,
        RejectedByAuthor,

        AcceptedByAdmin,
        RejectedByAdmin
    }
}
