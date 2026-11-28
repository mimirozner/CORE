using Microsoft.AspNetCore.Mvc;
using System;

[ApiController]
[Route("api/[controller]")] // ניתוב אוטומטי לפי שם המחלקה, במקרה הזה: api/Test
public class TestController : ControllerBase
{
    [HttpGet("throw-error")]
    public IActionResult TriggerError()
    {
        // הפקודה הזו זורקת שגיאה באופן יזום
        throw new Exception("זוהי שגיאת ניסיון שנועדה להיבדק על ידי המידלוור.");
    }
}