using BookList.Application.Interfaces;
using BookList.Application.Services;
using BookList.Infrastructure.Interfaces;
using BookList.Infrastructure.Repositories;
using BookList.WebUI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<BookApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7198/");//Api Adresi
});
builder.Services.AddHttpClient<CategoryApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7198/");
});
builder.Services.AddHttpClient<ReviewApiService>(client => 
{
    client.BaseAddress = new Uri("https://localhost:7198/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
