namespace CourseMaster.Shared.Exceptions.Client
{
    public abstract class ClientSideException : Exception
    {
        public ClientSideException(string message) : base(message)
        {
                    
        }
    }
}
