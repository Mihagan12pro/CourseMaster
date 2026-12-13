namespace CourseMaster.Application.Auth
{
    public class JwtSymmetric
    {
        public const string SectionName = "JwtSymmetric";

        public string SecretKey { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int ExpirationMinutes { get; set; }
    }
}
