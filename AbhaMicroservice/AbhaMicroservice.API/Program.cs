using AbhaMicroservice.API.Extensions;
using AbhaMicroservice.API.Middleware;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog
    builder.Host.UseSerilog((context, services, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration)
                     .ReadFrom.Services(services)
                     .WriteTo.Console());

    // Add controllers
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    // ABHA/ABDM configuration, HTTP clients and services
    builder.Services.AddAbdmConfiguration(builder.Configuration);
    builder.Services.AddAbdmHttpClients();
    builder.Services.AddAbdmServices();
    builder.Services.AddSwaggerDocumentation();

    builder.Services.AddHealthChecks();

    var app = builder.Build();

    // Global exception handling
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // Swagger (enabled in all environments for demo; restrict in production)
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ABHA Microservice v1");
        c.RoutePrefix = string.Empty; // Serve Swagger at root
        c.DocumentTitle = "ABHA M1/M2/M3 API";
    });

    app.UseHttpsRedirection();
    app.UseSerilogRequestLogging();

    app.MapControllers();
    app.MapHealthChecks("/health");

    Log.Information("ABHA Microservice starting...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
