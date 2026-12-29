using Spotify.Core.Services;
using Spotify.Core.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Spotify.Core.Data;

var builder = WebApplication.CreateBuilder(args);

foreach (var argument in args)
{
    Console.WriteLine(argument);
}

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddScoped<ISongServices,SongServices>();
builder.Services.AddScoped<IGenreServices, GenreServices>();
builder.Services.AddScoped<IPlaylistServices, PlaylistServices>();
builder.Services.AddScoped<ICommentServices, CommentServices>();

var connectionString = builder.Configuration
                           .GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException(
                           "Database connection string is missing."
                       );

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(connectionString);
});

var app = builder.Build();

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

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();
