using NovaDeck.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var libraryFilePath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "library.json");
builder.Services.AddSingleton<ILibraryService>(_ => new JsonLibraryService(libraryFilePath));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
