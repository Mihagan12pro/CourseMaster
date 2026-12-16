namespace CourseMaster.Shared.Exceptions.Client
{
    public class NotFoundException : ClientSideException
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
