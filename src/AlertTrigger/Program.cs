using AlertTrigger.Components;
using AlertTrigger.Workflow;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var seqUrl = builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341";

builder.Services.AddSerilog(logger => logger
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "AlertTrigger")
    // AlertIntake looks up logs by these two properties.
    .Enrich.WithProperty("service", "order-service")
    .Enrich.WithProperty("environment", builder.Environment.EnvironmentName)
    .WriteTo.Console()
    .WriteTo.Seq(seqUrl));

builder.Services.AddSingleton<OrderWorkflow>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/api/orders", async (OrderWorkflow workflow, string? scenario) =>
{
    var parsed = OrderScenario.Success;

    // Parsed by hand: enum binding of query parameters is case sensitive.
    if (scenario is not null && (!Enum.TryParse(scenario, ignoreCase: true, out parsed) || !Enum.IsDefined(parsed)))
    {
        return Results.BadRequest(new { error = "Unknown order scenario." });
    }

    return Results.Ok(await workflow.RunAsync(SampleOrders.Create(parsed)));
});

app.Run();
