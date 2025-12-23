using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString;
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Keep property names as-is
        options.JsonSerializerOptions.WriteIndented = false;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework
builder.Services.AddDbContext<BibliotekaDbContext>(options =>
    options.UseInMemoryDatabase("BibliotekaDb"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Explicitly configure static files to use wwwroot from this project
// Use ContentRootPath which points to the project directory
var webRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
Console.WriteLine($"=== STATIC FILES CONFIGURATION ===");
Console.WriteLine($"Current directory: {Directory.GetCurrentDirectory()}");
Console.WriteLine($"Static files path: {webRootPath}");
Console.WriteLine($"Directory exists: {Directory.Exists(webRootPath)}");

if (Directory.Exists(webRootPath))
{
    var files = Directory.GetFiles(webRootPath);
    Console.WriteLine($"Files in wwwroot: {string.Join(", ", files.Select(Path.GetFileName))}");
    
    // Configure static files (without default files to avoid interfering with root redirect)
    var staticFileOptions = new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(webRootPath),
        RequestPath = "",
        OnPrepareResponse = ctx =>
        {
            // Disable caching for static files in development
            if (app.Environment.IsDevelopment())
            {
                ctx.Context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                ctx.Context.Response.Headers["Pragma"] = "no-cache";
                ctx.Context.Response.Headers["Expires"] = "0";
                ctx.Context.Response.Headers["Last-Modified"] = DateTime.UtcNow.ToString("R");
            }
            Console.WriteLine($"Serving file: {ctx.File.Name} from {webRootPath}");
        }
    };
    
    app.UseStaticFiles(staticFileOptions);
}
else
{
    Console.WriteLine("WARNING: wwwroot directory not found!");
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.UseAuthorization();
app.MapControllers();

// Map root path to redirect to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

