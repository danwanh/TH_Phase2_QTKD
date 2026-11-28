using QTKD.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                       // /openapi/v1.json
    app.UseSwaggerUI(o =>                   // /swagger
    {
        o.SwaggerEndpoint("/openapi/v1.json", "QTKD API v1");
        o.DocumentTitle = "QTKD API";
    });
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

app.Run();

// Cho phép WebApplicationFactory<Program> dùng trong integration test (tuần 07).
public partial class Program;
