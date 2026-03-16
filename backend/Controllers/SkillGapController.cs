// Controllers/SkillGapController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.PromptTemplates.Handlebars;
using System.Text.Json;

[ApiController]
[Route("api/skillgap")]
public class SkillGapController : ControllerBase
{
    private readonly IChatCompletionService _chat;
    private readonly Kernel _kernel;

    public SkillGapController(IConfiguration config)
    {
        var apiKey     = config["AzureOpenAI:ApiKey"]     ?? throw new InvalidOperationException("AzureOpenAI:ApiKey is not configured.");
        var endpoint   = config["AzureOpenAI:Endpoint"]   ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is not configured.");
        var deployment = config["AzureOpenAI:Deployment"] ?? throw new InvalidOperationException("AzureOpenAI:Deployment is not configured.");

        var builder = Kernel.CreateBuilder();
        builder.AddAzureOpenAIChatCompletion(deployment, endpoint, apiKey);
        _kernel = builder.Build();
        _chat = _kernel.GetRequiredService<IChatCompletionService>();
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> Analyze([FromBody] SkillGapRequest request)
    {
        var template = new HandlebarsPromptTemplateFactory().Create(new PromptTemplateConfig
        {
            TemplateFormat = "handlebars",
            Template = """
                <message role="system">
                You are a career advisor. Analyze the skill gap between the user's current skills
                and the requirements of the target role.
                Return ONLY a JSON object with keys: missingSkills, coursesToTake, certificationSuggestions.
                Each key is an array of strings. No extra text.
                </message>
                <message role="user">Target Role: {{targetRole}}</message>
                <message role="user">Current Skills: {{currentSkills}}</message>
            """
        });

        var rendered = await template.RenderAsync(_kernel, new KernelArguments
        {
            ["targetRole"]    = request.TargetRole,
            ["currentSkills"] = request.CurrentSkills
        });

        var history = new ChatHistory();
        history.AddUserMessage(rendered);
        var reply = await _chat.GetChatMessageContentAsync(history, kernel: _kernel);

        // Strip markdown code fences if present
        var json = reply.ToString().Trim().TrimStart('`').TrimEnd('`');
        if (json.StartsWith("json")) json = json[4..].Trim();

        var result = JsonSerializer.Deserialize<SkillGapResult>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return Ok(result);
    }
}

public record SkillGapRequest(string TargetRole, string CurrentSkills);

public record SkillGapResult(
    List<string> MissingSkills,
    List<string> CoursesToTake,
    List<string> CertificationSuggestions
);
