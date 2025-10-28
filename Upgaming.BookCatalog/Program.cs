using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Upgaming.BookCatalog.Data;
using Upgaming.BookCatalog.DTOs;
using Upgaming.BookCatalog.Endpoints;
using Upgaming.BookCatalog.Models;
using Upgaming.BookCatalog.DTOs;
using Upgaming.BookCatalog.Validators;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateAuthorRequestValidator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapGroup("/api/books").MapBookCatalogEndpoints();
app.MapGroup("/api").MapAuthorEndpoints();

app.Run();