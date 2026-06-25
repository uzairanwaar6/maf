using Microsoft.AspNetCore.Mvc;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;

namespace MinimalAgent.Controllers;

[ApiController]
[Route("[controller]")]
public class ChatController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    /*[HttpPost]
    public async Task<IActionResult> Chat(
      ChatRequest request,
      [FromServices] AIAgent historyAgent)
    {
        var response = await historyAgent.RunAsync(request.Message);

        return Ok(response);
    }*/
}
