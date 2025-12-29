namespace QuotationService.Application.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync<T>(T @event);
}