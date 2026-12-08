namespace MiniHttpServer.Models;

public sealed class TribeOption
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool Selected { get; set; }
}