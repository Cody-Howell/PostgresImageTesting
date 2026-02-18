var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

app.MapGet("/", () => "Hello World!");

app.MapFallbackToFile("index.html");

app.Run();
