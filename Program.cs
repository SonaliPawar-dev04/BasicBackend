
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// API 1: Welcome message
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        message = "Welcome to .NET Backend"
    });
});

// API 2: Health status
app.MapGet("/api/health", () =>
{
    return Results.Ok(new
    {
        status = "healthy",
        message = "Server is running"
    });
});

// API 3: User details
app.MapGet("/api/user", () =>
{
    return Results.Ok(new
    {
        id = 1,
        name = "John",
        role = "Developer"
    });
});

app.Run();
