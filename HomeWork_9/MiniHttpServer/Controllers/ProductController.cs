using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.ORM;

namespace MiniHttpServer.Controllers;

[Controller]
public class ProductController : BaseController
{
    public ProductController(HttpListenerContext context) : base(context) { }

    [Get]
    public async Task<IHttpResult> List()
    {
        var settings = ConfigurationManager.Instance.Settings;
        IOrmContext orm = new OrmContext(settings.ConnectionString);

        IReadOnlyList<Product> products =
            await orm.GetAllAsync<Product>("products");

        return Json(products);
    }
}