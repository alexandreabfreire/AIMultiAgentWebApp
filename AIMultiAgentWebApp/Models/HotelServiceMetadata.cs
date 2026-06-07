namespace AIMultiAgentWebApp.Models;

public sealed class HotelServiceMetadata
{
    public string? Location { get; set; }

    public string? Schedule { get; set; }

    public List<string> OpenDays { get; set; } = new();

    public bool IsAvailable { get; set; }
}
