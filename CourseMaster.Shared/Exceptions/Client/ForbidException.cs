namespace CourseMaster.Shared.Exceptions.Client
{
    public class ForbidException : ClientSideException
    {
        public ForbidException(string message) : base(message)
        {
        }
    }
}
