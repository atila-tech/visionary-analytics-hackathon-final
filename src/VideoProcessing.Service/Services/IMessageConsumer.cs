namespace VideoProcessing.Service.Services
{
    public interface IMessageConsumer
    {
        Task StartConsumingAsync(CancellationToken cancellationToken);
    }
}

