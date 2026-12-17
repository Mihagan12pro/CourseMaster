using System.Text.Json.Serialization;

namespace CourseMaster.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Roles
    {
        Teacher,

        Admin
    }
}
