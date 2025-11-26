namespace SemanticKernalIntegration.API.Dtos;
public record AskRequest
{
    public string Question { get; set; } = string.Empty;
}
