using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using SemanticKernalIntegration.API.Dtos;

namespace SemanticKernalIntegration.API
{
    [ApiController]
    [Route("api/ask")]
    public class AskController(Kernel kernal) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> AskQuestion([FromBody] AskRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Question))
                return BadRequest("You have to insert a question.");

            var prompt = $@"
                You are a helpful assistant. Please answer the following question:
                Question: {request.Question}";

            var result = await kernal.InvokePromptAsync(prompt);

            return Ok(new
            {
                answer = result.ToString()
            });
        }
    }
}
