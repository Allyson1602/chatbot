using Clinic.Application;
using Clinic.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<IConversationStore, InMemoryConversationStore>();
builder.Services.AddSingleton<IAuditSink, InMemoryAuditSink>();
builder.Services.AddSingleton<IOutbox, InMemoryOutbox>();
builder.Services.AddSingleton<IWhatsAppVerifier, HmacWhatsAppVerifier>();
builder.Services.AddSingleton<IntakeService>();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new { title = "Erro interno", correlationId = context.TraceIdentifier });
}));
app.MapHealthChecks("/health");
app.MapControllers();
app.Run();

public partial class Program { }
