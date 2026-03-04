using BookList.API.Extensions;
using BookList.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using BookList.Infrastructure.Extensions;
using BookList.Application.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SqlLiteConnection")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//swagger+api explorer
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
//my extension
builder.Services.AddInfrastructure();
builder.Services.AddApplication();

builder.Services.AddCors(options => {

    options.AddPolicy("AllowWebUI",
        policy => {
            policy.WithOrigins("https://localhost:7039") //WebUI portu
                .AllowAnyHeader()
                .AllowAnyMethod();
        
        } );

});

var app = builder.Build();
app.UseCors("AllowWebUI");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
