using back_end;
using back_end.Repositories;
using back_end.Services;
using Serilog;
using Serilog.Settings.Configuration;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Serilog Configuration 
builder.Host.UseSerilog((context, configuration) => 
    configuration.ReadFrom.Configuration(context.Configuration));


//打包成一個檔時，serilog要這樣寫
/*
var readerOptions = new ConfigurationReaderOptions(
    typeof(ConsoleLoggerConfigurationExtensions).Assembly, // 這是 Console Sink
    typeof(FileLoggerConfigurationExtensions).Assembly    // 如果你有用 File Sink
    // 有用到其他的 Sink (如 Seq, MSSqlServer) 也要在這邊加入
);

// 套用設定時帶入 readerOptions
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration, readerOptions)
    .ReadFrom.Services(services)
);
*/

// Add services to the container.
builder.Services.AddControllers();

// Global Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Register Three-Tier Layers
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// 1. 先設定服務選項 (這部分放在 builder 區塊)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // 實務練習時，清空已知網路以確保它讀取 Nginx 傳來的標頭
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();
Log.Information("server running...");

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // You can add Swagger here if needed
}

app.UseForwardedHeaders();

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
