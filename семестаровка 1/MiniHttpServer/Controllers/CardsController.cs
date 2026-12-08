using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.Repositories;
using System.Net;

namespace MiniHttpServer.Controllers;

[Controller]
public class CardsController : BaseController
{
    private readonly CardRepository _cards;

    public CardsController(HttpListenerContext context) : base(context)
    {
        var settings = ConfigurationManager.Instance.Settings;
        _cards = new CardRepository(settings.ConnectionString);
    }

    [Get]
    public async Task<IHttpResult> Tier(int id)
    {
        var cards = await _cards.GetAllAsync();

        var filtered = cards
            .Where(card => card.Tier == id)
            .ToList();

        return RenderCards(filtered);
    }

    [Get]
    public async Task<IHttpResult> Details(int id)
    {
        var cards = await _cards.GetAllAsync();

        var card = cards.FirstOrDefault(c => c.Id == id);

        if (card is null)
        {
            return Page("Cards/Details.html", new
            {
                HasCard = false
            });
        }

        var tribes = card.TribeNames
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        return Page("Cards/Details.html", new
        {
            HasCard = true,
            Name = card.Name,
            Description = card.Description,
            Attack = card.Attack,
            Health = card.Health,
            Tier = card.Tier,
            ImagePath = card.ImagePath,
            Tribes = tribes
        });
    }

    [Get]
    public async Task<IHttpResult> Tribe(string name)
    {
        var cards = await _cards.GetAllAsync();

        var filtered = cards
            .Where(card =>
                card.TribeNames
                    .Split(',')
                    .Contains(name))
            .ToList();

        return RenderCards(filtered);
    }

    private IHttpResult RenderCards(
        IReadOnlyList<CardListItem> cards ,string query = "")
    {
        return Page("Cards/Index.html", new
        {
            Title = "随从图鉴",
            Query = string.Empty,
            HasCards = cards.Count > 0,
            Count = cards.Count,
            Cards = cards
        });
    }

    [Get]
    public async Task<IHttpResult> Index()
    {
        //调用 GetAllAsync,await表示等待查询数据库完成，逻辑走到CardRepository45行
        //此时返回一个未完成的Task<IHttpResult>给actionResult
        var cards = await _cards.GetAllAsync();
        //查询完成后
        //拿到数据后在下面调用Page保存为model逻辑转到BaseController25，26行
        //下面的模板是匿名对象页面模型
        //后面调用Page
        //会返回PageResult 给ControllersHandler94行
        
        //逻辑走回到ControllerHanlder94行
        return Page("Cards/Index.html", new
        {
            Title = "随从图鉴",
            Query = string.Empty,
            HasCards = cards.Count > 0,
            Count = cards.Count,
            Cards = cards
        });
    }

    
    [Get]
    public async Task<IHttpResult> Search(string q)
    {
        var cards = await _cards.GetAllAsync();

        string keyword = q.Trim();

        var filtered = cards
            .Where(card =>
                card.Name.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) ||
                card.Description.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        return RenderCards(filtered, keyword);
    }
}