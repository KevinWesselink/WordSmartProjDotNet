using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class WordListController : ControllerBase
{
    [HttpGet]
    public IActionResult GetWords()
    {
        var words = new List<object>
        {
            new { Id = 1, LanguageA = "Apple", LanguageB = "Appel" },
            new { Id = 2, LanguageA = "House", LanguageB = "Huis" },
        };
        return Ok(words);
    }
}