using System.Windows.Input;

namespace CourseMaster.Application
{
    public interface ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        Task HandleAsync(
            TCommand command, 
            CancellationToken token);
    }

    public interface ICommandHandler<TCommand, TResult>
       where TCommand : ICommand
    {
        Task<TResult> HandleAsync(
            TCommand command,
            CancellationToken token);
    }
}
