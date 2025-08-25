var builder = WebApplication.CreateBuilder(args);

// OpenAPI (Swagger için)
builder.Services.AddOpenApi();

// Controller desteği
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Attribute-routed controller'ları (UsersController vb.) aktif eder
app.MapControllers();

app.Run();
