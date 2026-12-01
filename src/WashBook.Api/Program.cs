using Scalar.AspNetCore;
using WashBook.Api.Options;
using WashBook.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<IServiceCatalog, InMemoryServiceCatalog>();
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
// builder.Configuration.GetConnectionString("Default");
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
