namespace CourseMaster.Domain.Enums
{
    public enum CourseFileStatus
    {
        Draft,

        SendedToAuthor,
        SendedForModearion,

        AcceptedByAuthor,
        RejectedByAuthor,

        AcceptedByAdmin,
        RejectedByAdmin
    }
}
