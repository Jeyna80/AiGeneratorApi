using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;

namespace AiGeneratorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiController : ControllerBase
    {
        [HttpPost("generate")]
        public IActionResult Generate([FromBody] AiRequest request)
        {
            // Här kan du koppla in riktig AI (t.ex. OpenAI API eller ML.NET)
            string generatedText = $"AI-svar baserat på prompt: {request.Prompt}";

            return Ok(new { result = generatedText });
        }
    }

    public class AiRequest
    {
        public string Prompt { get; set; }
    }
}
