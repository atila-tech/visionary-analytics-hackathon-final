using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Models;
using System.Text;
using System.Text.Json;

namespace VideoProcessing.Service.Services
{
    public class RabbitMqConsumer : IMessageConsumer, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;
        private readonly IVideoProcessor _videoProcessor;
        private readonly IResultStorage _resultStorage;
        private readonly ILogger<RabbitMqConsumer> _logger;
        private readonly string _queueName = "video_processing_queue";

        public RabbitMqConsumer(
            IConfiguration configuration,
            IVideoProcessor videoProcessor,
            IResultStorage resultStorage,
            ILogger<RabbitMqConsumer> logger)
        {
            _videoProcessor = videoProcessor;
            _resultStorage = resultStorage;
            _logger = logger;

            var factory = new ConnectionFactory()
            {
                HostName = configuration.GetConnectionString("RabbitMQ") ?? "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            _connection = factory.CreateConnectionAsync().Result;
            _channel = _connection.CreateChannelAsync().Result;

            // Declare the queue
            _channel.QueueDeclareAsync(queue: _queueName,
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null).Wait();

            // Set QoS to process one message at a time
            _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false).Wait();
        }

        public async Task StartConsumingAsync(CancellationToken cancellationToken)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);
            
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                
                try
                {
                    _logger.LogInformation($"Received message: {message}");
                    
                    var request = JsonSerializer.Deserialize<VideoProcessingRequest>(message);
                    if (request != null)
                    {
                        // Update status to processing
                        await _resultStorage.UpdateStatusAsync(request.Id, ProcessingStatus.Processing);
                        
                        // Process the video
                        var result = await _videoProcessor.ProcessVideoAsync(request);
                        
                        // Store the result
                        await _resultStorage.StoreResultAsync(result);
                        
                        _logger.LogInformation($"Video processing completed for {request.Id}");
                    }
                    
                    // Acknowledge the message
                    await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error processing message: {message}");
                    
                    // Reject the message and don't requeue
                    await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                }
            };

            await _channel.BasicConsumeAsync(queue: _queueName,
                                           autoAck: false,
                                           consumer: consumer);

            _logger.LogInformation("Started consuming messages from RabbitMQ");

            // Keep the consumer running
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(1000, cancellationToken);
            }
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}

