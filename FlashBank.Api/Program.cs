
using DotNetEnv;
using FlashBank.Application;
using FlashBank.Application.DTO;
using FlashBank.Infrastructure;
using Microsoft.Extensions.Options;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

Env.Load();
builder.Configuration.AddEnvironmentVariables()
 .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
string urlCriptoActivo = builder.Configuration["DB_CONNECTION_STRING"];





// --- Redis Configuration desde appsettings.json ---
var redisConfig = builder.Configuration.GetSection("Redis");
//var options = new ConfigurationOptions
//{
//    EndPoints = { $"{redisConfig["Host"]}:{redisConfig["Port"]}" },
//    Password = redisConfig["Password"],
//    Ssl = bool.Parse(redisConfig["Ssl"] ?? "true"),
//    AbortOnConnectFail = false
//};

var options = new ConfigurationOptions
{
    EndPoints = { { "redis-10047.crce219.us-east-1-4.ec2.cloud.redislabs.com", 10047 } },
    User = "default",
    Password = "pr6DjpMs6QE3eRncvpf8c507GpD0HD80"
};
// --- Registrar ConnectionMultiplexer como singleton en DI ---
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var muxer = ConnectionMultiplexer.Connect(options);

    // Prueba de conexión
    if (!muxer.IsConnected)
        throw new Exception("No se pudo conectar a Redis");

    Console.WriteLine($"Conexión a Redis establecida: {muxer.IsConnected}");
    muxer.GetDatabase().Ping(); // Ping de prueba
    Console.WriteLine("Ping a Redis OK");

    return muxer;
});





//builder.Services.AddIOC(builder.Configuration);

//builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();

builder.Services.AddControllers();
//var logger = new LoggerConfiguration() // NOSONAR
//    .ReadFrom.Configuration(builder.Configuration)
//    .Enrich.FromLogContext()
//    .Filter.ByExcluding(e => e.Properties.ContainsKey("SensitiveData")).CreateLogger();
//builder.Logging.AddSerilog(logger);

// --- Configuración Redis (opcional, puedes dejar en appsettings.json) ---


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("CustomCorsPolicy");
//app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

// Middleware
//app.UseMiddleware<BasicAuthMiddleware>();
app.UseAuthorization();
app.Run();