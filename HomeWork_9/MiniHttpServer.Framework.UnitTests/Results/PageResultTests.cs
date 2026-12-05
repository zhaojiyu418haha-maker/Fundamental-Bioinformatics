using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class PageResultTests
{
    private sealed class StubTemplateRenderer : IHtmlTemplateRenderer
    {
        public string? ReceivedPath { get; private set; }
        public object? ReceivedModel { get; private set; }

        public string RenderFromString(string htmlTemplate, object dataModel) => htmlTemplate;

        public string RenderFromFile(string filePath, object dataModel)
        {
            ReceivedPath = filePath;
            ReceivedModel = dataModel;
            return "<h1>stub</h1>";
        }

        public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel)
            => RenderFromFile(inputFilePath, dataModel);
    }

    private string _tempDirectory = null!;

    [TestInitialize]
    public void SetUp()
    {
        _tempDirectory = Path.Combine(
            Path.GetTempPath(), "MiniHttpServerTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
    }

    [TestCleanup]
    public void CleanUp()
    {
        if (Directory.Exists(_tempDirectory))
            Directory.Delete(_tempDirectory, recursive: true);
    }

    [TestMethod]
    public void Render_ValidTemplate_ReturnsRendererOutput()
    {
        // Arrange
        string templatePath = Path.Combine(_tempDirectory, "page.html");
        File.WriteAllText(templatePath, "<h1>${Title}</h1>");
        var renderer = new StubTemplateRenderer();
        var result = new PageResult(templatePath, new { Title = "Главная" }, renderer);

        // Act
        string html = result.Render();

        // Assert
        Assert.AreEqual("<h1>stub</h1>", html);
    }

    [TestMethod]
    public void Render_ValidTemplate_PassesAbsolutePathAndModelToRenderer()
    {
        // Arrange
        string templatePath = Path.Combine(_tempDirectory, "page.html");
        File.WriteAllText(templatePath, "<h1>${Title}</h1>");
        var renderer = new StubTemplateRenderer();
        var model = new { Title = "Главная" };
        var result = new PageResult(templatePath, model, renderer);

        // Act
        result.Render();

        // Assert
        Assert.AreEqual(templatePath, renderer.ReceivedPath);
        Assert.AreSame(model, renderer.ReceivedModel);
    }

    [TestMethod]
    public void Render_MissingTemplate_ThrowsFileNotFoundException()
    {
        // Arrange
        string missingPath = Path.Combine(_tempDirectory, "missing.html");
        var result = new PageResult(missingPath, new { Title = "x" }, new StubTemplateRenderer());

        // Act & Assert
        Assert.ThrowsException<FileNotFoundException>(() => result.Render());
    }
}