namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class HtmlTemplateRendererTests
{
    private IHtmlTemplateRenderer _renderer = null!;

    [TestInitialize]
    public void SetUp()
    {
        // MSTest 为每个 [TestMethod] 新建一个测试类实例，
        // 所以这里不存在测试之间的状态共享。
        _renderer = new HtmlTemplateRenderer();
    }

    [TestMethod]
    public void RenderFromString_ValidProperty_ReplacesPlaceholder()
    {
        // Arrange
        const string template = "<h1>{{Name}}</h1>";
        var model = new { Name = "Alex" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<h1>Alex</h1>", result);
    }

    [TestMethod]
    public void RenderFromString_MultipleProperties_ReplacesAllPlaceholders()
    {
        // Arrange
        const string template = "<p>{{LastName}} {{FirstName}}, {{Age}}</p>";
        var model = new { FirstName = "Alex", LastName = "Ivanov", Age = 20 };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p>Ivanov Alex, 20</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplate_ReturnsEmptyString()
    {
        // Arrange
        const string template = "";
        var model = new { Name = "Alex" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void RenderFromString_TrueCondition_RendersIfBlock()
    {
        // Arrange
        const string template = "@if (IsActive)<span>Активен</span>@endif";
        var model = new { IsActive = true };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<span>Активен</span>", result);
    }

    [TestMethod]
    public void RenderFromString_Collection_RendersAllItems()
    {
        // Arrange
        const string template = "<ul>@foreach (var item in Items)<li>{{item}}</li>@endforeach</ul>";
        var model = new { Items = new[] { "A", "B", "C" } };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<ul><li>A</li><li>B</li><li>C</li></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_NegatedCondition_RendersIfBlock()
    {
        // Arrange
        const string template = "<p>@if (!IsActive)скрыто@endif</p>";
        var model = new { IsActive = true };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p></p>", result);
    }

    [TestMethod]
    public void RenderFromString_NegatedConditionFalse_RendersIfBlock()
    {
        // Arrange
        const string template = "<p>@if (!IsActive)скрыто@endif</p>";
        var model = new { IsActive = false };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p>скрыто</p>", result);
    }

    [TestMethod]
    public void RenderFromString_RepeatedProperty_ReplacesAllOccurrences()
    {
        // Arrange
        const string template = "{{Name}} {{Name}}";
        var model = new { Name = "Alex" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Alex Alex", result);
    }

    [TestMethod]
    public void RenderFromString_NestedProperty_ReplacesPlaceholder()
    {
        // Arrange
        const string template = "<span>{{User.Name}}</span>";
        var model = new { User = new { Name = "Alex" } };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<span>Alex</span>", result);
    }

    [TestMethod]
    public void RenderFromString_FalseCondition_RendersNothing()
    {
        // Arrange
        const string template = "<p>@if (IsActive)скрыто@endif</p>";
        var model = new { IsActive = false };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p></p>", result);
    }

    [TestMethod]
    public void RenderFromString_FalseCondition_RendersElseBlock()
    {
        // Arrange
        const string template = "@if (IsActive)да@else нет@endif";
        var model = new { IsActive = false };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(" нет", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyCollection_RendersNoItems()
    {
        // Arrange
        const string template = "<ul>@foreach (var item in Items)<li>{{item}}</li>@endforeach</ul>";
        var model = new { Items = Array.Empty<string>() };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<ul></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_NestedConditions_RendersInnerBlock()
    {
        // Arrange
        const string template = "@if (IsAdmin)@if (IsActive)admin@endif@endif";
        var model = new { IsAdmin = true, IsActive = true };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("admin", result);
    }

    [TestMethod]
    public void RenderFromString_NestedLoops_RendersAllCombinations()
    {
        // Arrange
        const string template =
            "@foreach (var g in Groups)<h2>{{g.Title}}</h2>@foreach (var i in g.Items)<li>{{i}}</li>@endforeach@endforeach";
        var model = new
        {
            Groups = new[]
            {
                new { Title = "A", Items = new[] { "1", "2" } },
                new { Title = "B", Items = new[] { "3" } }
            }
        };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<h2>A</h2><li>1</li><li>2</li><h2>B</h2><li>3</li>", result);
    }

    [TestMethod]
    public void RenderFromString_ConditionInsideLoop_RendersOnlyActiveItems()
    {
        // Arrange
        const string template = "@foreach (var item in Items)@if (item.IsActive)<li>{{item.Name}}</li>@endif@endforeach";
        var model = new
        {
            Items = new[]
            {
                new { Name = "A", IsActive = true },
                new { Name = "B", IsActive = false }
            }
        };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<li>A</li>", result);
    }

    [TestMethod]
    public void RenderFromString_HtmlSymbols_EncodesValue()
    {
        // Arrange
        const string template = "<div>{{Content}}</div>";
        var model = new { Content = "<b>" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<div>&lt;b&gt;</div>", result);
    }

    [TestMethod]
    public void RenderFromString_UnknownProperty_ThrowsTemplateException()
    {
        // Arrange
        const string template = "{{Unknown}}";
        var model = new { Name = "Alex" };

        // Act & Assert
        Assert.ThrowsException<TemplateException>(
            () => _renderer.RenderFromString(template, model));
    }

    [TestMethod]
    public void RenderFromString_MissingEndIf_ThrowsTemplateException()
    {
        // Arrange
        const string template = "@if (Flag)текст";

        // Act & Assert
        Assert.ThrowsException<TemplateException>(
            () => _renderer.RenderFromString(template, new { Flag = true }));
    }

    [TestMethod]
    public void RenderFromString_StrayEndIf_ThrowsTemplateException()
    {
        // Arrange
        const string template = "текст@endif";

        // Act & Assert
        Assert.ThrowsException<TemplateException>(
            () => _renderer.RenderFromString(template, new { Flag = true }));
    }

    [TestMethod]
    public void RenderFromString_MalformedForeach_ThrowsTemplateException()
    {
        // Arrange
        const string template = "@foreach (Items)x@endforeach";

        // Act & Assert
        Assert.ThrowsException<TemplateException>(
            () => _renderer.RenderFromString(template, new { Items = new[] { "A" } }));
    }
    [TestMethod]
    public void RenderFromString_StringEquality_Works()
    {
        const string template =
            "@if (Name == \"Alex\")<p>yes</p>@else<p>no</p>@endif";

        string result = _renderer.RenderFromString(
            template,
            new { Name = "Alex" });

        Assert.AreEqual("<p>yes</p>", result);
    }

    [TestMethod]
    public void RenderFromString_StringInequality_Works()
    {
        const string template =
            "@if (Name != \"\")<p>yes</p>@endif";

        string result = _renderer.RenderFromString(
            template,
            new { Name = "Alex" });

        Assert.AreEqual("<p>yes</p>", result);
    }

    [TestMethod]
    public void RenderFromString_NumberComparison_Works()
    {
        const string template =
            "@if (Count > 0)<p>yes</p>@endif";

        string result = _renderer.RenderFromString(
            template,
            new { Count = 3 });

        Assert.AreEqual("<p>yes</p>", result);
    }

    [TestMethod]
    public void RenderFromString_ZeroComparison_Works()
    {
        const string template =
            "@if (Count == 0)<p>empty</p>@endif";

        string result = _renderer.RenderFromString(
            template,
            new { Count = 0 });

        Assert.AreEqual("<p>empty</p>", result);
    }

    [TestMethod]
    public void RenderFromString_ModelNullComparison_Works()
    {
        const string template =
            "@if (model != null)<p>yes</p>@endif";

        string result = _renderer.RenderFromString(
            template,
            new { Name = "Alex" });

        Assert.AreEqual("<p>yes</p>", result);
    }
}