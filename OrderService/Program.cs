using OrderServices.Infrastructure.Extensions;
using OrderService.Domain.Finder;
using OrderServices.Infrastructure.Finder;
using OrderService.Infrastructure.Extensions;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();  
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        //Dependency Injection
        builder.Services
            .AddCustomDependencyInjection()
            .AddCustomOption(builder.Configuration)
            .AddProblemDetails();

        var app = builder.Build();


        if(app.Environment.IsDevelopment())
        {
            //Middleware
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}