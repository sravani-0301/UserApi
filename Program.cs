var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

List<string> users = new()
{
    "Yaswanth",
    "Sravani",
    "Kumar"
};

app.MapGet("/", () => "Welcome to User API");

app.MapGet("/users", () => users);

app.MapPost("/users/{name}", (string name) =>
{
    users.Add(name);
    return Results.Ok(users);
});

app.MapDelete("/users/{name}", (string name) =>
{
    users.Remove(name);
    return Results.Ok(users);
});

app.Run();