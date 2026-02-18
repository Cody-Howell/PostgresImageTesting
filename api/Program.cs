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

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

app.MapGet("/api", () => "Hello World!");
app.MapGet("/api/ids", (DBService service) => service.GetIdsAsync());

app.MapFallbackToFile("index.html");

app.Run();
