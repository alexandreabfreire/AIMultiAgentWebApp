namespace AIMultiAgentWebApp.Models;

public sealed class HotelServiceDocument
{
    public string Id { get; set; } = string.Empty;

    public string ServiceName { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new();

    public HotelServiceMetadata Metadata { get; set; } = new();
}
