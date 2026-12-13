using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CourseStatus
    {
        Created,

        Moderating,

        Rejected,

        Published
    }
}
