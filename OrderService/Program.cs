var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => "Order Service is running");

app.MapGet("/status", () => new
{
    service = "OrderService",
    status = "OK",
    timestamp = DateTime.UtcNow
});

app.Run();