using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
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
