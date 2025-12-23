var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => "Payment Service is running");

app.MapGet("/status", () => new
{
    service = "PaymentService",
    status = "OK",
    timestamp = DateTime.UtcNow
});

app.Run();