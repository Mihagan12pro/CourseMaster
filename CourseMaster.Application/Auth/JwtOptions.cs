namespace CourseMaster.Application.Auth
{
    public class JwtOptions
    {
        public const string SectionName = "JwtOptions";

        public string SecretKey { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int ExpirationMinutes { get; set; }
    }
}
