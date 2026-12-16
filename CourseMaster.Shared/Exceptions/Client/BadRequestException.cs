namespace CourseMaster.Shared.Exceptions.Client
{
    public class BadRequestException : ClientSideException
    {
        public BadRequestException(string message) : base(message)
        {
        }
    }
}
