using Microsoft.AspNetCore.Mvc;

namespace SampleWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SampleController : ControllerBase
{
    [HttpGet("get")]
    public IActionResult Get()
    {
        var response = new
        {
            Message = "This is a GET response",
            Timestamp = DateTime.UtcNow,
            Data = new
            {
                Id = 1,
                Name = "Sample Item",
                Description = "This is sample data from GET endpoint"
            }
        };
        
        return Ok(response);
    }

    [HttpPost("post")]
    public IActionResult Post([FromBody] PostRequest request)
    {
        if (request == null)
        {
            return BadRequest(new { Error = "Invalid request" });
        }

        var response = new
        {
            Message = "Data received successfully",
            Timestamp = DateTime.UtcNow,
            ReceivedData = new
            {
                Name = request.Name,
                Age = request.Age
            },
            ProcessedInfo = new
            {
                NameLength = request.Name?.Length ?? 0,
                IsAdult = request.Age >= 18,
                Category = request.Age switch
                {
                    < 13 => "Child",
                    < 18 => "Teenager",
                    < 65 => "Adult",
                    _ => "Senior"
                }
            }
        };

        return Ok(response);
    }
}

public class PostRequest
{
    public string? Name { get; set; }
    public int Age { get; set; }
}
