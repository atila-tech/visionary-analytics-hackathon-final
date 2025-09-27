using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VideoProcessing.Service.Services;

namespace VideoProcessing.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private IServiceScope? _scope;

    public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Video Processing Service started");

        // Cria um scope para resolver serviços Scoped (IMessageConsumer, DbContext, etc.)
        _scope = _serviceProvider.CreateScope();
        var consumer = _scope.ServiceProvider.GetRequiredService<IMessageConsumer>();

        try
        {
            // Se StartConsumingAsync for um loop que só termina quando o token for cancelado,
            // isso aguardará até o término natural.
            var consumeTask = consumer.StartConsumingAsync(stoppingToken);

            // Se StartConsumingAsync retorna imediatamente (apenas registra callbacks), 
            // aguardar o stoppingToken manterá o scope vivo enquanto o host rodar.
            await Task.WhenAny(consumeTask, Task.Delay(Timeout.Infinite, stoppingToken));

            // opcional: se consumeTask terminou com falha, repropaga a exceção
            if (consumeTask.IsFaulted)
            {
                _logger.LogError(consumeTask.Exception, "Consumer task faulted");
                await Task.Yield();
                throw consumeTask.Exception!;
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Stopping requested.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Video Processing Service");
            throw;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker StopAsync called");

        try
        {
            // Se o IMessageConsumer tiver um método de stop/Dispose, chame aqui.
            // Exemplo:
            // if (_scope != null) {
            //     var consumer = _scope.ServiceProvider.GetService<IMessageConsumer>() as IDisposable;
            //     consumer?.Dispose();
            // }

            _scope?.Dispose();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while stopping worker");
        }

        await base.StopAsync(cancellationToken);
    }
}
