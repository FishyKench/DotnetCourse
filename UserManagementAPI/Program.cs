using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// In-memory user store
var users = new List<User>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// GET: All users
app.MapGet("/users", () =>
{
    return Results.Ok(users);
});

// GET: User by ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    return user is not null ? Results.Ok(user) : Results.NotFound();
});

// POST: Create user
app.MapPost("/users", (User newUser) =>
{
    newUser.Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;
    users.Add(newUser);
    return Results.Created($"/users/{newUser.Id}", newUser);
});

// PUT: Update user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var existing = users.FirstOrDefault(u => u.Id == id);
    if (existing is null) return Results.NotFound();

    existing.Name = updatedUser.Name;
    existing.Email = updatedUser.Email;
    existing.Role = updatedUser.Role;

    return Results.Ok(existing);
});

// DELETE: Remove user
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return Results.NotFound();

    users.Remove(user);
    return Results.NoContent();
});

app.Run();

record User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
}