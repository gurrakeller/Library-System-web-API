using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Api.Models;

namespace LibrarySystem.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();
        
        var books = new List<Book>
        {
            new Book { Id = 1, Title = "Moby Dick", CopiesAvailable = 2 },
            new Book { Id = 2, Title = "1984", CopiesAvailable = 4 }
        };

        app.MapGet("/api/books", () => books);

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.Run();
    }
}