using Microsoft.AspNetCore.Mvc;
using online_bookstore.API.Models;
using Microsoft.EntityFrameworkCore;


namespace online_bookstore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookstoreController : ControllerBase
{
    private BookstoreContext _context;

    public BookstoreController(BookstoreContext context)
    {
        _context = context;
    }

    // Routes adn endpoints defined here:
    
}