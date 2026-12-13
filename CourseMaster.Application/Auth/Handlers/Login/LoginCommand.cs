namespace CourseMaster.Application.Auth.Handlers.Login
{
    public record LoginCommand(
        string Login,
        string Password) : ICommand;
}
