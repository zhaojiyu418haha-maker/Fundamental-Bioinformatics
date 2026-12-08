namespace MiniHttpServer.Models;

public sealed class CardListItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int Attack { get; set; }

    public int Health { get; set; }

    public int Tier { get; set; }

    public string ImagePath { get; set; } = string.Empty;

    public string TribeNames { get; set; } = string.Empty;
}