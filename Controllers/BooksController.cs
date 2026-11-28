using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

// הגדרת המחלקה כקונטרולר API וקביעת נתיב הבסיס.
// המילה [controller] תוחלף אוטומטית ב-Books, ולכן הנתיב יהיה: api/Books
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    // רשימת הספרים הועברה לכאן. היא מוגדרת כ-static כדי שהנתונים יישמרו בזיכרון
    // ולא יתאפסו בכל פעם שלקוח שולח בקשה חדשה לשרת.
    private static readonly List<Book> books = new List<Book>
    {
        new Book
        {
            Id = 1,
            Title = "איסתרק",
            Author = "מיה קינן",
            Summary = "בלב לבה של אתיל, בירת הממלכה...",
            Heroes = new List<string> { "איסתרק", "לאונרד", "מרדכי" },
            Quotes = new List<string> { "לפעמים הצעד הקשה ביותר הוא פשוט להיות נאמן לעצמך." },
            ImageUrl = "/images/isterak.jpg"
        },
        new Book
        {
            Id = 2,
            Title = "אל תסתר",
            Author = "ליבי קליין",
            Summary = "לייבי ואסתי מתעוררים למציאות חדשה...",
            Heroes = new List<string> { "לייבי", "אסתי", "גולדי", "שאולי" },
            Quotes = new List<string> { "מוצא את ה' יתברך דווקא בתוך החושך, בתוך ההסתר." },
            ImageUrl = "/images/altaster.jpg"
        }
    };

    // מקביל ל-app.MapGet("/api/books")
    [HttpGet]
    public IActionResult GetAllBooks()
    {

        return Ok(books);
    }

    // מקביל ל-app.MapGet("/api/books/search")
    [HttpGet("search")]
    public IActionResult SearchBooks([FromQuery] string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Ok(books);
        }

        var matchingBooks = books
            .Where(book =>
                book.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                book.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(matchingBooks);
    }

    // מקביל ל-app.MapPost("/api/books/{id:int}/insights")
    [HttpPost("{id:int}/insights")]
    public IActionResult AddInsight(int id, [FromBody] AddInsightRequest request)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            return NotFound(new { message = "הספר לא נמצא." });
        }

        var insight = request.Insight?.Trim();
        if (string.IsNullOrWhiteSpace(insight))
        {
            return BadRequest(new { message = "יש להזין תובנה לפני השליחה." });
        }

        book.UserInsights.Add(insight);
        return Ok(book);
    }
}

// המחלקות של המודלים (בדרך כלל נשמרות בקבצים נפרדים בתיקיית Models)
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<string> Heroes { get; set; } = new();
    public List<string> Quotes { get; set; } = new();
    public string ImageUrl { get; set; } = "";
    public List<string> UserInsights { get; set; } = new();
}

public class AddInsightRequest
{
    public string? Insight { get; set; }
}