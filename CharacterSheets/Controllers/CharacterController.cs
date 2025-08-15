using CharacterSheets.Services;
using Microsoft.AspNetCore.Mvc;

namespace CharacterSheets.Controllers;

[Controller]
public class CharacterController(ICharacterService service)
{
    [HttpGet]
    [Route("/heyhey")]
    public IActionResult GetA()
    {
        return new OkObjectResult( "Hello World");
    }  
    [HttpGet]
    [Route("/hedfsyhey")]
    public IActionResult GetB()
    {
        return new OkObjectResult( "Hello World");
    }
    
    [HttpGet]
    [Route("/users/{userId}/books/{bookId}")]
    public IActionResult GetC(int userId, int bookId)
    {
        return new OkObjectResult($"The user id is {userId} and book id is {bookId}");
    }  
    
    [HttpGet]
    [Route("/todo")]
    public IActionResult GetD()
    {
        return new OkObjectResult( new { Item = "Water plants", Complete = "false" });
    }
}