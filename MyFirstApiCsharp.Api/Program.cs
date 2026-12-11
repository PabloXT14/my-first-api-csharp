using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
// builder.Services.AddSwaggerGen();

// Getting values from appsettings.json
var host = builder.Configuration["Database:Host"];
var host2 = builder.Configuration.GetSection("Database").GetSection("Host").Value;

var port = builder.Configuration["Database:Port"];
var port2 = builder.Configuration.GetValue<int>("Database:Port");

var name = builder.Configuration["Database:Name"];

var databaseConfig = builder.Configuration.GetSection("Database").Get<DatabaseConfig>();

var unknownValue = builder.Configuration["Database:UnknownValue"]; // This will return null if the key does not exist

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // SWAGGER UI
    // app.UseSwagger();
    // app.UseSwaggerUI();

    // SCALAR
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () =>
{
    return Results.Ok(new { status = "Healthy" });
});

app.MapControllers();

app.Run();

