namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class HtmlTemplateRendererFileTests
{
    private IHtmlTemplateRenderer _renderer = null!;
    private string _tempDirectory = null!;

    [TestInitialize]
    public void SetUp()
    {
        _renderer = new HtmlTemplateRenderer();
        // 并行执行下必须每个测试一个独立目录，不能共用固定文件名
        _tempDirectory = Path.Combine(Path.GetTempPath(), "MiniHttpServerTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
    }

    [TestCleanup]
    public void CleanUp()
    {
        if (Directory.Exists(_tempDirectory))
            Directory.Delete(_tempDirectory, recursive: true);
    }

    [TestMethod]
    public void RenderFromFile_ValidTemplate_ReturnsRenderedHtml()
    {
        // Arrange
        string templatePath = Path.Combine(_tempDirectory, "index.html");
        File.WriteAllText(templatePath, "<h1>{{ Title }}</h1>");
        var model = new { Title = "Главная" };

        // Act
        string result = _renderer.RenderFromFile(templatePath, model);

        // Assert
        Assert.AreEqual("<h1>Главная</h1>", result);
    }

    [TestMethod]
    public void RenderToFile_ValidTemplate_WritesRenderedHtmlToOutputFile()
    {
        // Arrange
        string templatePath = Path.Combine(_tempDirectory, "index.html");
        string outputPath = Path.Combine(_tempDirectory, "result.html");
        File.WriteAllText(templatePath, "<h1>{{ Title }}</h1>");
        var model = new { Title = "Главная" };

        // Act
        string returned = _renderer.RenderToFile(templatePath, outputPath, model);

        // Assert
        Assert.AreEqual("<h1>Главная</h1>", File.ReadAllText(outputPath));
        Assert.AreEqual(returned, File.ReadAllText(outputPath));
    }

    [TestMethod]
    public void RenderFromFile_MissingFile_ThrowsFileNotFoundException()
    {
        // Arrange
        string missingPath = Path.Combine(_tempDirectory, "missing.html");

        // Act & Assert
        Assert.ThrowsException<FileNotFoundException>(
            () => _renderer.RenderFromFile(missingPath, new { Title = "x" }));
    }
}