using api;
using HowlDev.Web.Helpers.DbConnector;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<DbConnector>();
builder.Services.AddSingleton<DBService>();
var app = builder.Build();

app.Use(async (context, next) =>
{
    Stopwatch s = Stopwatch.StartNew();
    await next.Invoke(context);
    s.Stop();
    Console.WriteLine($"Path: {context.Request.Path}, Time: {s.ElapsedMilliseconds}");
});

// Ensure apidata directory exists
var apiDataDir = Path.Combine(Directory.GetCurrentDirectory(), "apidata");
if (!Directory.Exists(apiDataDir))
{
    Directory.CreateDirectory(apiDataDir);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

app.MapGet("/api", () => "Hello World!");
app.MapGet("/api/ids", (DBService service) => service.GetIdsAsync());
app.MapGet("/api/images/postgres/{id}", async (DBService service, int id) => {
    try
    {
        var image = await service.GetImageAsync(id);

        var contentType = DetectImageContentType(image);
        return Results.File(image, contentType);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error retrieving postgres image: {ex.Message}");
        return Results.Problem("Error retrieving image");
    }
});

static string DetectImageContentType(byte[] imageBytes)
{
    if (imageBytes.Length >= 2)
    {
        // JPEG: FF D8
        if (imageBytes[0] == 0xFF && imageBytes[1] == 0xD8)
            return "image/jpeg";
        // PNG: 89 50 4E 47
        if (imageBytes.Length >= 4 && imageBytes[0] == 0x89 && imageBytes[1] == 0x50 && imageBytes[2] == 0x4E && imageBytes[3] == 0x47)
            return "image/png";
        // GIF: 47 49 46
        if (imageBytes.Length >= 3 && imageBytes[0] == 0x47 && imageBytes[1] == 0x49 && imageBytes[2] == 0x46)
            return "image/gif";
    }
    return "image/jpeg"; // Default fallback
}

app.MapGet("/api/images/local/{id}", async (DBService service, int id) => {
    try
    {
        // Get path from Postgres (only path)
        var imagePath = await service.GetImagePathAsync(id);
        if (string.IsNullOrEmpty(imagePath))
        {
            return Results.NotFound("Image not found");
        }

        // Retrieve it from local file system 
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), imagePath);
        if (!File.Exists(fullPath))
        {
            return Results.NotFound("Image file not found on disk");
        }

        var imageBytes = await File.ReadAllBytesAsync(fullPath);
        var contentType = GetContentType(Path.GetExtension(fullPath));
        
        return Results.File(imageBytes, contentType);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error retrieving local image: {ex.Message}");
        return Results.Problem("Error retrieving image");
    }
});

static string GetContentType(string extension) => extension.ToLower() switch
{
    ".jpg" or ".jpeg" => "image/jpeg",
    ".png" => "image/png",
    ".gif" => "image/gif",
    ".webp" => "image/webp",
    _ => "application/octet-stream"
};

app.MapPost("/api/upload", async (HttpRequest request, DBService service) =>
{
    if (!request.HasFormContentType)
    {
        return Results.BadRequest("Invalid content type");
    }

    var form = await request.ReadFormAsync();
    var file = form.Files.FirstOrDefault();

    if (file == null || file.Length == 0)
    {
        return Results.BadRequest("No file uploaded");
    }

    // Validate file is an image
    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
    if (!allowedTypes.Contains(file.ContentType))
    {
        return Results.BadRequest("Only image files are allowed");
    }

    // Generate unique filename
    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
    var filePath = Path.Combine(apiDataDir, fileName);
    var relativePath = $"apidata/{fileName}";

    try
    {
        // Save file to disk
        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        // Read file as bytes for database
        var imageBytes = await File.ReadAllBytesAsync(filePath);

        // Save to database
        var imageId = await service.SaveImageAsync(relativePath, imageBytes);

        return Results.Ok(new { id = imageId, path = relativePath, message = "Image uploaded successfully" });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error uploading image: {ex.Message}");
        return Results.Problem("Error uploading image");
    }
});

app.MapFallbackToFile("index.html");

app.Run();
