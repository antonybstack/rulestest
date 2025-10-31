using RulesEngine.Models;
using RulesEngineDemo.Api.Models;
using RulesEngineDemo.Api.Rules;
using RulesEngineDemo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader());
});
builder.Services.AddSingleton(provider =>
{
    var workflows = DiscountWorkflow.Build();
    var settings = new ReSettings
    {
        CustomTypes = [typeof(OrderEvaluationRequest)]
    };
    return new RulesEngine.RulesEngine(workflows, settings);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapPost("/api/discount/evaluate", async (OrderEvaluationRequest request, RulesEngine.RulesEngine engine) =>
{
    var evaluation = await DiscountEvaluator.EvaluateAsync(request, engine);
    return Results.Ok(evaluation);
})
.WithName("EvaluateDiscount")
.WithOpenApi();

app.Run();
