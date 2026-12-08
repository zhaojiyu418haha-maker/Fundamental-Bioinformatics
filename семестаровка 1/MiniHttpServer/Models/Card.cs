namespace MiniHttpServer.Models;

public sealed class Card
{
    public int Id { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int Attack { get; set; }

    public int Health { get; set; }

    public int Tier { get; set; }

    public string ImagePath { get; set; } = string.Empty;
}