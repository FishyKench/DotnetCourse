using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var users = new List<User>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseGlobalErrorHandling();   
app.UseTokenAuth();             
app.UseRequestLogging();        

app.UseHttpsRedirection();


// Helper: Validate user input
bool IsValidUser(User user, out string error)
{
    if (string.IsNullOrWhiteSpace(user.Name))
    {
        error = "Name is required.";
        return false;
    }

    if (string.IsNullOrWhiteSpace(user.Email) ||
        !Regex.IsMatch(user.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
    {
        error = "A valid email is required.";
        return false;
    }

    if (string.IsNullOrWhiteSpace(user.Role))
    {
        error = "Role is required.";
        return false;
    }

    error = "";
    return true;
}

// GET: All users
app.MapGet("/users", () =>
{
    try
    {
        return Results.Ok(users);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Unexpected error: {ex.Message}");
    }
});

// GET: User by ID
app.MapGet("/users/{id}", (int id) =>
{
    try
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        return user is not null ? Results.Ok(user) : Results.NotFound($"User with ID {id} not found.");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Unexpected error: {ex.Message}");
    }
});

// POST: Create user
app.MapPost("/users", (User newUser) =>
{
    try
    {
        if (!IsValidUser(newUser, out var error))
            return Results.BadRequest(error);

        newUser.Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;
        users.Add(newUser);

        return Results.Created($"/users/{newUser.Id}", newUser);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Unexpected error: {ex.Message}");
    }
});

// PUT: Update user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    try
    {
        var existing = users.FirstOrDefault(u => u.Id == id);
        if (existing is null)
            return Results.NotFound($"User with ID {id} not found.");

        if (!IsValidUser(updatedUser, out var error))
            return Results.BadRequest(error);

        existing.Name = updatedUser.Name;
        existing.Email = updatedUser.Email;
        existing.Role = updatedUser.Role;

        return Results.Ok(existing);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Unexpected error: {ex.Message}");
    }
});

// DELETE: Remove user
app.MapDelete("/users/{id}", (int id) =>
{
    try
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user is null)
            return Results.NotFound($"User with ID {id} not found.");

        users.Remove(user);
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Unexpected error: {ex.Message}");
    }
});

app.Run();

record User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
}