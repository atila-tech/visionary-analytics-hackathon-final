using VideoProcessing.Service;
using VideoProcessing.Service.Services;

var builder = Host.CreateApplicationBuilder(args);

// Add services
builder.Services.AddHostedService<Worker>();
builder.Services.AddScoped<IVideoProcessor, VideoProcessor>();
var mongoConn = builder.Configuration["MONGO_CONNECTIONSTRING"] ?? "mongodb://mongo:27017";
builder.Services.AddSingleton<IResultStorage>(sp => new VideoProcessing.Service.Services.MongoResultStorage(mongoConn));
builder.Services.AddScoped<IMessageConsumer, RabbitMqConsumer>();

var host = builder.Build();
host.Run();

