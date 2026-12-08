namespace MiniHttpServer.ORM.UnitTests.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

/// <summary>只有主键，用来测“没有可写入属性”的情况。</summary>
public class OnlyId
{
    public int Id { get; set; }
}