using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.Repositories;
using MiniHttpServer.Services;
using System.Net;

namespace MiniHttpServer.Controllers;

[Controller]
public class AdminController : BaseController
{
    private readonly CardRepository _cards;

    public AdminController(HttpListenerContext context) : base(context)
    {
        var settings = ConfigurationManager.Instance.Settings;
        _cards = new CardRepository(settings.ConnectionString);
    }

    [Get]
    public IHttpResult Index()
    {
        if (!AdminSessionStore.TryGet(Context, out string username))
        {
            return Redirect("/account/login");
        }

        return Page("Admin/Index.html", new
        {
            Username = username
        });
    }

    [Get]
    public async Task<IHttpResult> Cards()
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        var cards = await _cards.GetAllAsync();

        return Page("Admin/Cards.html", new
        {
            Title = "卡牌管理",
            Cards = cards
        });
    }

    [Get]
    public async Task<IHttpResult> Edit(int id)
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        var card = await _cards.GetByIdAsync(id);

        if (card is null)
        {
            return Text("没有找到这张卡牌");
        }

        var tribes = await _cards.GetTribeOptionsAsync(id);

        return Page("Admin/CardForm.html", new
        {
            Title = "编辑卡牌",
            Action = "/admin/cards/edit",
            Error = string.Empty,
            Card = card,
            Tribes = tribes
        });
    }

    [Post]
    public async Task<IHttpResult> Edit(
    int id,
    string slug,
    string name,
    string description,
    int attack,
    int health,
    int tier,
    string image_path,
    string tribe_ids)
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        var card = new Card
        {
            Id = id,
            Slug = slug.Trim(),
            Name = name.Trim(),
            Description = description,
            Attack = attack,
            Health = health,
            Tier = tier,
            ImagePath = image_path.Trim()
        };

        await _cards.UpdateAsync(card);
        var selectedTribeIds = tribe_ids
    .Split(',', StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .Distinct()
    .ToList();

        await _cards.SaveTribesAsync(card.Id, selectedTribeIds);
        return Redirect("/admin/cards");
    }
    [Post]
    public async Task<IHttpResult> Delete(int id)
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        await _cards.DeleteAsync(id);

        return Redirect("/admin/cards");
    }
    
    [Get]
    public async Task<IHttpResult> Create()
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        var card = new Card
        {
            Attack = 1,
            Health = 1,
            Tier = 1,
            ImagePath = ""
        };

        var tribes = await _cards.GetTribeOptionsAsync(0);

        return Page("Admin/CardForm.html", new
        {
            Title = "新增卡牌",
            Action = "/admin/cards/create",
            Error = string.Empty,
            Card = card,
            Tribes = tribes
        });
    }

    [Post]
    public async Task<IHttpResult> Create(
    string slug,
    string name,
    string description,
    int attack,
    int health,
    int tier,
    string image_path,
    string tribe_ids)
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        var card = new Card
        {
            Slug = slug.Trim(),
            Name = name.Trim(),
            Description = description,
            Attack = attack,
            Health = health,
            Tier = tier,
            ImagePath = image_path.Trim()
        };

        if (!IsValidCard(card))
        {
            var tribes = await _cards.GetTribeOptionsAsync(0);

            return Page("Admin/CardForm.html", new
            {
                Title = "新增卡牌",
                Action = "/admin/cards/create",
                Error = "请检查输入内容。",
                Card = card,
                Tribes = tribes
            });
        }

        
        int newCardId = await _cards.InsertAsync(card);

        var selectedTribeIds = tribe_ids
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .Distinct()
            .ToList();

        await _cards.SaveTribesAsync(newCardId, selectedTribeIds);
        return Redirect("/admin/cards");
    }
    private static bool IsValidCard(Card card)
    {
        if (string.IsNullOrWhiteSpace(card.Slug) ||
            string.IsNullOrWhiteSpace(card.Name) ||
            string.IsNullOrWhiteSpace(card.ImagePath))
        {
            return false;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(
                card.Slug,
                @"^[a-z0-9][a-z0-9\-]{0,119}$"))
        {
            return false;
        }

        if (card.Name.Length > 100 ||
            card.Attack < 0 ||
            card.Health < 0 ||
            card.Tier < 1 ||
            card.Tier > 7)
        {
            return false;
        }

        return true;
    }
    [Post]
    public async Task<IHttpResult> Upload()
    {
        if (!AdminSessionStore.TryGet(Context, out _))
        {
            return Redirect("/account/login");
        }

        string slug = Context.Request.QueryString["slug"]?.Trim() ?? "";

        if (!System.Text.RegularExpressions.Regex.IsMatch(
                slug,
                @"^[a-z0-9][a-z0-9\-]{0,119}$"))
        {
            return Json(new { error = "slug 不合法" }, 400);
        }

        using var memory = new MemoryStream();
        await Context.Request.InputStream.CopyToAsync(memory);
        byte[] bytes = memory.ToArray();

        if (bytes.Length == 0 || bytes.Length > 5 * 1024 * 1024)
        {
            return Json(new { error = "图片大小不合法" }, 400);
        }

        // PNG 文件头
        if (bytes.Length < 8 ||
            bytes[0] != 0x89 ||
            bytes[1] != 0x50 ||
            bytes[2] != 0x4E ||
            bytes[3] != 0x47 ||
            bytes[4] != 0x0D ||
            bytes[5] != 0x0A ||
            bytes[6] != 0x1A ||
            bytes[7] != 0x0A)
        {
            return Json(new { error = "不是有效的 PNG 文件" }, 400);
        }

        string directory = Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            "assets",
            "cards");

        Directory.CreateDirectory(directory);

        string fileName = $"{slug}.png";
        string filePath = Path.Combine(directory, fileName);

        await File.WriteAllBytesAsync(filePath, bytes);

        return Json(new
        {
            imagePath = $"assets/cards/{fileName}"
        });
    }
}