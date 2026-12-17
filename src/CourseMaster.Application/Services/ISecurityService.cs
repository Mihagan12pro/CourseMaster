namespace CourseMaster.Application.Services
{
    public interface ISecurityService
    {
        string HashSha256(string originalString);
    }
}
