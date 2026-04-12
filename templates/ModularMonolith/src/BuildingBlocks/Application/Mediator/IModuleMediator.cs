namespace BuildingBlocks.Application.Mediator;

public interface IModuleMediator
{
    Task SendAsync<TCommand>(TCommand command, CancellationToken ct = default) where TCommand : class;
    Task<TResult> QueryAsync<TResult>(object query, CancellationToken ct = default);
}
