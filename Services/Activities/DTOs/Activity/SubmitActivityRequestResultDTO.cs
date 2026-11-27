namespace ProjetCitoyens.Services.Activities.DTOs.Activity;
public sealed class SubmitActivityRequestResult
{
    public bool Success { get; init; }

    public int? RequestId { get; init; }

    public Dictionary<string, List<string>> Errors { get; init; } = new();
}