using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using phiRedactorApp.Models;
using phiRedactorApp.Services;

var builder = WebApplication.CreateBuilder(args);

//Bind redactionOptions from config
builder.Services.Configure<RedactedOptions>(
    builder.Configuration.GetSection("RedactedOptions"));

builder.Services.AddScoped<IRedactedService, RedactedService>();
builder.Services.AddScoped<IFileService, FileService>();
// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

var opts = app.Services.GetRequiredService<IOptions<RedactedOptions>>().Value;
Directory.CreateDirectory(opts.OutputFolder);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.GetFullPath(opts.OutputFolder)),
    RequestPath = "/outputs"
});



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
