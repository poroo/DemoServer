using System;
using System.IO;
using Microsoft.AspNetCore.ResponseCompression;
using DemoServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

const string webRoot = "demo";
var contentRoot = $"{Directory.GetCurrentDirectory()}";
var demoDir = Path.Combine(contentRoot, webRoot);

var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions()
{
    ContentRootPath = contentRoot,
    WebRootPath = webRoot
});
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
// Clear all logging, since we don't need any.
builder.Logging.ClearProviders();
builder.WebHost.UseKestrel()
    .UseUrls("http://localhost:5000");

var url = "http://localhost:5000/?t=" + DateTime.Now.Ticks;
var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(() => BrowserUtil.OpenBrowser(url));
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions {
            ServeUnknownFileTypes = true,
            DefaultContentType = "application/octet-stream"
        });

var size = FileUtil.CalculateSize(demoDir);
Console.WriteLine($"Chrome should now open at '{url}'. If it doesn't, open the url manually in any browser.");
Console.WriteLine("Demo size:");
Console.WriteLine($"No compression: {size.Bytes/1024d:F1} Kb ({size.Bytes/1024/1024} Mb, {size.Bytes} bytes)");
Console.WriteLine($"Gzip: {size.GzBytes/1024d:F1} Kb ({size.GzBytes/1024/1024} Mb, {size.GzBytes} bytes)");
Console.WriteLine($"Brotli: {size.BrBytes/1024d:F1} Kb ({size.BrBytes/1024/1024} Mb, {size.BrBytes} bytes)");

Console.WriteLine("Press Ctrl-C to exit");
await app.RunAsync();