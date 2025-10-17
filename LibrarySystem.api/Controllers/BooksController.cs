using LibrarySystem.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private static readonly List<Book> Books = new()
    {
        new Book { Id = 1, Title = "Moby Dick", CopiesAvailable = 2 },
        new Book { Id = 2, Title = "1984", CopiesAvailable = 4 },
    };

    [HttpGet]
    public IActionResult GetBooks()
    {
        return Ok(Books);
    }
}