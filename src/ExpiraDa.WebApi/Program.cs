using ExpiraDa.Inventory.Infrastructure.DependencyInjection;
using ExpiraDa.Notifications.Infrastructure.DependencyInjection;
using ExpiraDa.Users.Infrastructure.DependencyInjection;

namespace ExpiraDa.WebApi;

/// <summary>Configures and starts the ExpiraDa HTTP API host.</summary>
public class Program
{
    /// <summary>Runs the web application.</summary>
    /// <param name="args">Command-line arguments passed to the host.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.Services.AddUsersModule(builder.Configuration);
        builder.Services.AddInventoryModule(builder.Configuration);
        builder.Services.AddNotificationsModule(builder.Configuration);
        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
