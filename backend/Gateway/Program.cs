/// <summary>
/// YARP Reverse Proxy Gateway for Student Registration Microservices Application
/// Routes incoming requests to appropriate backend microservices based on domain paths
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Add Swagger for gateway-level documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Student Registration Gateway API",
        Version = "v1",
        Description = "YARP Reverse Proxy Gateway routing requests to Student Registration microservices"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gateway API v1");
        options.RoutePrefix = "swagger";
    });
}

app.MapGet("/", () => Results.Ok(new
{
    service = "Student Registration Gateway",
    status = "running",
    version = "1.0.0",
    routes = new[]
    {
        "/api/student_management",
        "/api/course_catalog",
        "/api/enrollment",
        "/api/academic_metadata",
        "/api/administration"
    }
})).WithName("HealthCheck").WithOpenApi();

app.MapReverseProxy();

app.Run();