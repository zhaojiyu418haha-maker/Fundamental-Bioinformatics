# 课题：开发自有 HTML 模板引擎。将组件抽取为类库，并将模板引擎与 HTTP 框架集成

**课时：** 2 次课（4 学时）

**项目：** HTTP Server

在之前的实践课上，我们开发了自有的 HTTP 框架，它支持静态文件处理、请求路由、控制器以及使用 `IHttpResult` 构建 HTTP 响应。

现在需要实现基于模板和所传数据对象动态生成 HTML 页面的机制。

**本课目标：** 学会创建可复用的类库，实现一个简单的 HTML 模板引擎，并将其与自有的 HTTP 框架集成。

---

# 第一部分 理论部分

## 📚 理论要点

### 1. 在 C# 中生成 HTML 的问题

在之前的课程中我们实现了 `HtmlResult`，它允许从控制器方法返回 HTML 内容。

例如：

```csharp
[Get]
public IHttpResult Index()
{
    return Html("<h1>Hello World!</h1>");
}
```

但是，当需要生成一个完整的 HTML 页面时，就不得不把大量 HTML 标记直接写在 C# 源代码中。

示例：

```csharp
string html = $"""
    <!DOCTYPE html>
    <html lang="ru">
    <head>
        <meta charset="UTF-8">
        <title>Профиль</title>
    </head>
    <body>
        <h1>Пользователь: {user.Name}</h1>
        <p>Возраст: {user.Age}</p>
    </body>
    </html>
    """;
```

这种方法有几个缺点：

- HTML 标记与应用程序代码混杂在一起。
- 修改页面外观变得困难。
- 重复的标记片段导致代码重复。
- 页面设计与控制器实现耦合。
- 使用条件结构和循环变得复杂。

在开发 Web 应用时，最好将数据表示与程序逻辑分离。

### 2. 什么是 HTML 模板引擎

HTML 模板引擎（Template Engine）是一种软件组件，它基于模板和所传数据模型生成最终的 HTML 文档。

HTML 模板包含普通标记以及用于插入值、条件和重复元素的特殊结构。

模板示例：

```html
<h1>Профиль пользователя</h1>
<p>Имя: ${Name}</p>
<p>Возраст: ${Age}</p>
```

数据模型：

```csharp
var user = new
{
    Name = "Alex",
    Age = 20
};
```

处理结果：

```html
<h1>Профиль пользователя</h1>
<p>Имя: Alex</p>
<p>Возраст: 20</p>
```

将模板和数据转换为最终 HTML 的过程称为**渲染**（Rendering）。

### 3. 模板引擎的工作原理

模板引擎接收两个输入参数：

1. HTML 模板。
2. 数据模型对象。

然后执行以下操作：

1. 分析模板内容。
2. 查找特殊结构。
3. 确定模型中的对应值。
4. 执行值替换。
5. 处理条件结构和循环。
6. 返回生成的 HTML 字符串。

总体流程：

```
HTML-шаблон ───┐
               |
               v
       HtmlTemplateRenderer
               |
               v
        Готовый HTML
               ^
               |
Модель данных ─┘
```

在本实践课中，我们将实现现代 HTML 模板引擎的简化版本。

### 4. 自有模板引擎的语法

我们的模板引擎将支持以下结构：

| 结构 | 用途 | 示例 |
|------|------|------|
| `${Property}` | 替换属性值 | `${Name}` |
| `${Object.Property}` | 访问嵌套属性 | `${User.Name}` |
| `$if ... $else ... $endif` | 条件显示标记 | `$if(IsActive)` |
| `$foreach ... $endfor` | 对集合重复标记 | `$foreach(var item in Items)` |

变量替换：

```html
<h1>Привет, ${Name}!</h1>
```

条件结构：

```html
$if(IsActive)
    <p>Пользователь активен</p>
$else
    <p>Пользователь неактивен</p>
$endif
```

循环：

```html
<ul>
$foreach(var item in Items)
    <li>${item.Name}</li>
$endfor
</ul>
```

模板引擎必须能够正确处理单独的结构及其嵌套。

### 5. 抽取类库

类库（Class Library）是一种 .NET 项目，包含可被其他应用程序使用的可复用类型和组件。

到目前为止，整个 HTTP 框架都位于控制台应用内的 `Framework` 目录中。

但是，将来该框架可能被不同的 Web 应用使用。

因此，需要将其与具体应用分离。

在本实践课中，我们将创建两个独立项目：

| 项目 | 类型 | 用途 |
|------|------|------|
| `MiniHttpServer` | Console Application | 启动服务器、控制器、服务和 HTML 页面 |
| `MiniHttpServer.Framework` | Class Library | HTTP 服务器、处理器、路由、结果 |
| `MiniHttpServer.HtmlTemplating` | Class Library | HTML 模板引擎的接口与实现 |

**为什么要把模板引擎单独抽取出来？**

模板引擎执行的是将 HTML 和数据模型转换为字符串的工作。对于这项任务，它不需要知道：

- `HttpListener` 如何工作。
- 存在哪些 HTTP 头。
- `ControllersHandler` 如何构造。
- HTTP 请求如何传递。
- 响应如何发送给客户端。

因此，模板引擎库不仅可以用于 Web 应用，还可以用于控制台程序、报表生成器及其他项目。

### 6. 职责分离原则

抽取类库后，每个组件只负责自己的任务：

| 组件 | 职责 |
|------|------|
| `HtmlTemplateRenderer` | 处理 HTML 模板 |
| `IHtmlTemplateRenderer` | HTML 模板引擎的契约 |
| `PageResult` | 基于 HTML 模板生成 HTTP 响应 |
| `BaseController` | 控制器的通用功能 |
| `ControllersHandler` | 查找并调用控制器方法 |
| `HttpServer` | 接收 HTTP 请求 |

这种划分符合单一职责原则（Single Responsibility）和依赖倒置原则（Dependency Inversion）。

### 7. 接口 IHtmlTemplateRenderer

为了定义模板引擎的契约，我们创建接口 `IHtmlTemplateRenderer`。

它应包含三个方法：

```csharp
/// <summary>
/// 定义 HTML 模板引擎的契约，用于基于模板和所传数据模型生成 HTML 标记。
/// </summary>
/// <remarks>
/// 支持替换模型属性值（${Property}）、
/// 条件结构（$if、$else、$endif）
/// 以及循环（$foreach、$endfor）。
/// </remarks>
public interface IHtmlTemplateRenderer
{
    /// <summary>
    /// 处理以字符串形式传入的 HTML 模板。
    /// </summary>
    /// <param name="htmlTemplate">
    /// 包含变量、条件结构和循环的 HTML 模板字符串。
    /// </param>
    /// <param name="dataModel">
    /// 数据模型对象，其属性值用于处理模板。
    /// </param>
    /// <returns>
    /// 处理模板后生成的 HTML 标记字符串。
    /// </returns>
    string RenderFromString(string htmlTemplate, object dataModel);

    /// <summary>
    /// 处理从文件中加载的 HTML 模板。
    /// </summary>
    /// <param name="filePath">
    /// 包含源 HTML 模板的文件路径。
    /// </param>
    /// <param name="dataModel">
    /// 数据模型对象，其属性值用于处理模板。
    /// </param>
    /// <returns>
    /// 处理模板后生成的 HTML 标记字符串。
    /// </returns>
    string RenderFromFile(string filePath, object dataModel);

    /// <summary>
    /// 处理文件中的 HTML 模板，并将结果保存到指定文件。
    /// </summary>
    /// <param name="inputFilePath">
    /// 包含源 HTML 模板的文件路径。
    /// </param>
    /// <param name="outputFilePath">
    /// 用于保存所生成 HTML 标记的文件路径。
    /// </param>
    /// <param name="dataModel">
    /// 数据模型对象，其属性值用于处理模板。
    /// </param>
    /// <returns>
    /// 已保存到文件中的 HTML 标记字符串。
    /// </returns>
    string RenderToFile(
        string inputFilePath,
        string outputFilePath,
        object dataModel);
}
```

方法用途：

| 方法 | 用途 |
|------|------|
| `RenderFromString` | 处理以字符串传入的 HTML 模板 |
| `RenderFromFile` | 从文件加载 HTML 模板并执行渲染 |
| `RenderToFile` | 处理文件中的模板，并将结果保存到另一个文件 |

主要处理逻辑应位于 `RenderFromString` 中。

其余方法复用它。这样可避免重复实现变量替换、条件和循环的处理逻辑。

### 8. 使用反射（Reflection）获取数据

在第 5 次实践中，我们在实现控制器和方法的查找时已经接触过反射。

现在使用反射来获取数据模型的属性。

示例：

```csharp
var user = new
{
    Name = "Alex",
    Age = 20
};
```

获取属性值：

```csharp
Type type = user.GetType();

PropertyInfo? property = type.GetProperty("Name");

object? value = property?.GetValue(user);
```

结果：`Alex`。

同理，模板引擎可以获取属性值并将其代入 HTML 模板。

要处理表达式 `${User.Name}`，需要先获取 `User` 属性，再获取嵌套对象的 `Name` 属性。

### 9. IHttpResult 的发展：PageResult

在之前的实践中，我们实现了 `IHttpResult`、`HtmlResult` 和 `JsonResult`。

现在增加 `PageResult`。

`PageResult` 是 `IHttpResult` 的实现，用于基于模板文件和模型数据生成 HTML 响应。

与接收现成 HTML 的 `HtmlResult` 不同，`PageResult` 应当：

1. 获取 HTML 模板路径。
2. 获取数据模型。
3. 调用 `IHtmlTemplateRenderer`。
4. 获取生成的 HTML。
5. 返回 `text/html` 类型的 HTTP 响应。

使用示例：

```csharp
[Get]
public IHttpResult Profile()
{
    var user = new
    {
        Name = "Alex",
        Age = 20
    };

    return Page("User/Profile.html", user);
}
```

方法 `Page()` 将被添加到 `BaseController` 中，成为此前实现的 `Html()` 和 `Json()` 的同类方法。

### 10. HtmlResult 与 PageResult 的区别

| | HtmlResult | PageResult |
|---|---|---|
| HTML 来源 | 现成的字符串 | 带模板的 HTML 文件 |
| 数据模型 | 非必需 | 为渲染而传入 |
| 模板处理 | 不执行 | 使用 `IHtmlTemplateRenderer` |
| 用途 | 返回 HTML 内容 | 动态 HTML 页面 |
| HTTP Content-Type | `text/html` | `text/html` |

`PageResult` 可以复用 `HtmlResult` 来直接写入生成的 HTML 到 HTTP 响应，从而避免重复实现流处理逻辑。

---

# 第二部分 实践部分

**任务：** 将 HTTP 框架抽取为单独项目，创建 HTML 模板引擎库，实现值替换，并将 HTML 页面渲染与控制器集成。

## 第 1 部分 抽取 HTTP 框架

### 步骤 1. 创建类库

在现有解决方案中新建一个 Class Library 类型项目。

项目名称：

```
MiniHttpServer.Framework
```

### 步骤 2. 迁移组件

将此前 `Framework` 目录中的全部内容迁移到类库中：

- `HttpServer`。
- `Configuration`。
- `Attributes`。
- `Content`。
- `Handlers`。
- `Routing`。
- `Controllers/BaseController`。
- `Results`。

保留内部目录结构。

### 步骤 3. 连接类库

在控制台应用 `MiniHttpServer` 中添加对项目 `MiniHttpServer.Framework` 的引用。

更新命名空间和 `using` 指令。

**检查：**

- 解决方案可成功编译。
- HTTP 服务器可启动。
- 静态文件可正常返回。
- 控制器路由正常工作。
- `HtmlResult` 与 `JsonResult` 能正确生成 HTTP 响应。

## 第 2 部分 创建 HTML 模板引擎库

### 步骤 4. 创建项目

在解决方案中再添加一个 Class Library 类型项目。

名称：

```
MiniHttpServer.HtmlTemplating
```

### 步骤 5. 创建接口

创建接口 `IHtmlTemplateRenderer`。

添加三个方法：

```csharp
public interface IHtmlTemplateRenderer
{
    string RenderFromString(
        string htmlTemplate,
        object dataModel);

    string RenderFromFile(
        string filePath,
        object dataModel);

    string RenderToFile(
        string inputFilePath,
        string outputFilePath,
        object dataModel);
}
```

为接口编写 XML 文档，说明方法用途、参数和返回值。

### 步骤 6. 创建实现

创建实现 `IHtmlTemplateRenderer` 的类 `HtmlTemplateRenderer`。

（接口及 XML 文档见上文第 7 节。）

## 第 3 部分 实现 RenderFromString

### 步骤 7. 简单的值替换

实现最初的变量替换版本。

例如，模板如下：

```html
<h1>Привет, ${Name}!</h1>
```

需要将 `${Name}` 替换为传入的值。

示例：

```csharp
string htmlTemplate =
    "<h1>Привет, ${Name}!</h1>";

string result =
    htmlTemplate.Replace("${Name}", "Alex");
```

预期结果：

```html
<h1>Привет, Alex!</h1>
```

思考：为什么这种方法只适用于预先已知的变量。

### 步骤 8. 从对象替换值

改进 `RenderFromString`，使其接受任意数据模型对象。

模型示例：

```csharp
var user = new
{
    Name = "Alex",
    Age = 20,
    Email = "alex@example.com"
};
```

HTML 模板：

```html
<h1>${Name}</h1>
<p>Возраст: ${Age}</p>
<p>Email: ${Email}</p>
```

**要求：**

- 在模板中查找 `${Property}` 结构。
- 确定属性名。
- 使用反射从对象获取对应值。
- 将值转换为字符串。
- 将值代入 HTML。
- 处理所有变量出现位置。

可以使用正则表达式（Regex）来查找形如 `${...}` 的表达式。

**结果：** `RenderFromString` 方法能够将对象属性值替换到 HTML 模板中。

## 第 4 部分 实现其余方法

### 步骤 9. RenderFromFile

实现 `RenderFromFile` 方法。

**要求：**

- 获取 HTML 文件路径。
- 读取其内容。
- 将内容和数据模型传给 `RenderFromString`。
- 返回得到的 HTML 字符串。

示例实现：

```csharp
public string RenderFromFile(
    string filePath,
    object dataModel)
{
    string template = File.ReadAllText(filePath);

    return RenderFromString(template, dataModel);
}
```

### 步骤 10. RenderToFile

实现 `RenderToFile` 方法。

**要求：**

- 获取源 HTML 模板路径。
- 获取输出文件路径。
- 通过 `RenderFromFile` 执行渲染。
- 保存生成的 HTML。
- 返回生成的 HTML 字符串。

示例实现：

```csharp
public string RenderToFile(
    string inputFilePath,
    string outputFilePath,
    object dataModel)
{
    string result = RenderFromFile(
        inputFilePath,
        dataModel);

    File.WriteAllText(outputFilePath, result);

    return result;
}
```

## 第 5 部分 将模板引擎与 HTTP 框架集成

### 步骤 11. 连接类库

在项目 `MiniHttpServer.Framework` 中添加对 `MiniHttpServer.HtmlTemplating` 的引用。

使用接口 `IHtmlTemplateRenderer` 与模板引擎交互。

### 步骤 12. 创建 PageResult

在项目 `MiniHttpServer.Framework` 的 `Results` 目录中创建类 `PageResult`。

该类应实现 `IHttpResult`。

**要求：**

- 接收 HTML 模板路径。
- 接收数据模型。
- 使用 `IHtmlTemplateRenderer` 渲染 HTML。
- 生成正确的 HTTP 响应。
- 设置 `Content-Type: text/html; charset=utf-8`。
- 将生成的 HTML 页面返回给客户端。

建议复用现有的 `HtmlResult` 来写入 HTTP 响应。

### 步骤 13. 改进 BaseController

在 `BaseController` 中添加辅助方法 `Page()`。

该方法应接收：

- 模板路径。
- 数据模型。

返回类型为 `IHttpResult`。

之后控制器即可使用：

```csharp
return Page("User/Profile.html", user);
```

## 第 6 部分 创建动态 HTML 页面

### 步骤 14. 创建 Templates 目录

在控制台应用 `MiniHttpServer` 中创建 `Templates` 目录。

添加 HTML 模板：

```
Templates/User/Profile.html
```

示例内容：

```html
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Профиль пользователя</title>
</head>
<body>
    <h1>Профиль пользователя</h1>
    <p>Имя: ${Name}</p>
    <p>Возраст: ${Age}</p>
    <p>Email: ${Email}</p>
</body>
</html>
```

### 步骤 15. 创建控制器

在 `Controllers` 目录中创建 `UserController`。

添加 `Profile` 方法，返回基于数据模型的 HTML 页面。

```csharp
[Controller]
public class UserController : BaseController
{
    [Get]
    public IHttpResult Profile()
    {
        var user = new
        {
            Name = "Alex",
            Age = 20,
            Email = "alex@example.com"
        };

        return Page("User/Profile.html", user);
    }
}
```

### 步骤 16. 检查

启动 HTTP 服务器并打开：

```
GET /user/profile
```

检查：

- 控制器通过 `ControllersHandler` 被调用。
- `PageResult` 接收模板路径和数据模型。
- 模板引擎处理 HTML。
- 变量被对象的值替换。
- 浏览器显示生成的 HTML 页面。

---

# 第三部分 作业部分

## 📝 作业

**任务：** 完成自有 HTML 模板引擎的实现，添加对条件结构、循环和嵌套表达式的支持，并通过 HTTP 服务器验证动态 HTML 页面的工作。

### 任务 1. 完成集成

完善课堂上未能完成的部分。

**要求：**

- HTTP 框架应位于单独的类库中。
- HTML 模板引擎应位于单独的类库中。
- `PageResult` 应实现 `IHttpResult`。
- 控制器应通过 `Page()` 返回 HTML 页面。
- 静态文件和现有路由应继续工作。

### 任务 2. 扩展变量替换

改进 `RenderFromString` 方法。

**要求：**

- 支持对象属性值替换。
- 支持同一模板中的多个变量。
- 支持对同一属性的重复引用。
- 支持嵌套对象属性。

示例：

```html
<p>${User.Name}</p>
<p>${User.Email}</p>
```

值应从嵌套对象 `User` 的对应属性中提取。

**附加要求：** 插入普通 HTML 标记中的文本值必须进行 HTML 编码，以免用户数据被浏览器解释为任意 HTML 标签或脚本。

### 任务 3. 实现条件结构

添加对 `$if`、`$else` 和 `$endif` 的支持。

示例模板：

```html
$if(IsActive)
    <p>Пользователь активен</p>
$else
    <p>Пользователь неактивен</p>
$endif
```

**要求：**

- 确定条件结构的开始与结束。
- 获取模型中指定属性的值。
- 基于布尔值执行条件判断。
- 返回相应的 HTML 片段。
- 支持 `$else` 分支。
- 处理嵌套的条件结构。

### 任务 4. 实现 foreach 循环

添加对循环 `$foreach` 的支持。

示例模板：

```html
<ul>
$foreach(var item in Items)
    <li>${item.Name}</li>
$endfor
</ul>
```

**要求：**

- 查找 `$foreach` 和 `$endfor` 结构。
- 确定需要迭代的集合。
- 从数据模型获取集合元素。
- 为每个元素重复 HTML 片段。
- 支持访问当前元素的属性。
- 正确处理空集合。
- 支持嵌套循环。

### 任务 5. 嵌套结构

确保条件与循环能够协同工作。

示例：

```html
<h2>Список пользователей</h2>

<ul>
$foreach(var user in Users)
    $if(user.IsActive)
        <li>${user.Name} — активен</li>
    $else
        <li>${user.Name} — неактивен</li>
    $endif
$endfor
</ul>
```

**预期结果：** 模板引擎生成用户列表，并显示每个元素对应的状态。

### 任务 6. 演示模板引擎的功能

完善 `Templates` 目录中的 `UserController` 和模板。

**要求：**

- 创建用户资料 HTML 页面。
- 添加用户状态的按条件显示。
- 添加通过 `$foreach` 显示的对象列表。
- 确保从控制器传递数据。
- 通过浏览器验证结果。

为进行验证，使用直接在控制器方法中创建的测试对象即可。

### ⭐ 附加任务

实现 HTML 模板语法错误的处理。

例如：

- 缺少结束标记 `$endif`。
- 缺少结束标记 `$endfor`。
- 指定了不存在的属性。
- `$foreach` 结构写法不正确。

错误信息应清晰，并指出无法处理模板的原因。

## 📁 作业目录结构

作业必须放置在 `HomeWork_7` 目录中。

预期的解决方案结构：

```
HomeWork_7/
└── MiniHttpServer/
    ├── MiniHttpServer.sln
    │
    ├── MiniHttpServer/
    │   ├── Program.cs
    │   ├── settings.json
    │   ├── MiniHttpServer.csproj
    │   │
    │   ├── Controllers/
    │   │   ├── TestController.cs
    │   │   ├── AuthController.cs
    │   │   └── UserController.cs
    │   │
    │   ├── Services/
    │   │
    │   ├── Templates/
    │   │   └── User/
    │   │       ├── Profile.html
    │   │       └── List.html
    │   │
    │   └── static/
    │       ├── SearcherFinder/
    │       ├── Satisfactory/
    │       └── Steam/
    │
    ├── MiniHttpServer.Framework/
    │   ├── MiniHttpServer.Framework.csproj
    │   ├── HttpServer.cs
    │   ├── Configuration/
    │   ├── Attributes/
    │   ├── Content/
    │   ├── Controllers/
    │   │   └── BaseController.cs
    │   ├── Handlers/
    │   │   ├── RequestHandler.cs
    │   │   ├── StaticFilesHandler.cs
    │   │   ├── ControllersHandler.cs
    │   │   └── NotFoundHandler.cs
    │   ├── Results/
    │   │   ├── IHttpResult.cs
    │   │   ├── HtmlResult.cs
    │   │   ├── JsonResult.cs
    │   │   └── PageResult.cs
    │   └── Routing/
    │
    └── MiniHttpServer.HtmlTemplating/
        ├── MiniHttpServer.HtmlTemplating.csproj
        ├── IHtmlTemplateRenderer.cs
        └── HtmlTemplateRenderer.cs
```

对于 11-507 组，用 `HTMLKnowledge` 替代 `Satisfactory` 目录，用 `Rockstar` 替代 `Steam`。

此前创建的所有页面和 HTTP 服务器组件都必须保留。

项目之间的依赖关系：

```
MiniHttpServer
      |
      v
MiniHttpServer.Framework
      |
      v
MiniHttpServer.HtmlTemplating
```

`HtmlTemplating` 库不得依赖 `Framework` 或控制台应用。

## ✅ 预期结果

完成作业后，学生应提交一个可工作的 HTTP 服务器，支持基于自有模板引擎动态生成 HTML 页面。

| 项目 | 要求 |
|------|------|
| 项目分离 | HTTP 框架和模板引擎已抽取为类库 |
| `IHtmlTemplateRenderer` | 实现接口的全部三个方法 |
| `RenderFromString` | 变量替换、条件和循环 |
| `RenderFromFile` | 从文件渲染模板 |
| `RenderToFile` | 渲染并将 HTML 保存到文件 |
| 嵌套属性 | 支持 `${Object.Property}` |
| 条件 | 支持 `$if`、`$else`、`$endif` |
| 循环 | 支持 `$foreach`、`$endfor` |
| 嵌套 | 循环与条件协同工作 |
| `PageResult` | 基于模板生成 HTTP 响应 |
| `BaseController` | 支持 `Page()` 方法 |
| `UserController` | 返回动态 HTML 页面 |

## 验证场景

1. 打开解决方案 `MiniHttpServer.sln`。
2. 确认解决方案包含三个项目。
3. 编译所有项目。
4. 启动 HTTP 服务器。
5. 打开 `/user/profile`。
6. 检查模型属性的替换。
7. 检查数据的条件显示。
8. 检查通过 `$foreach` 生成列表。
9. 检查嵌套结构。
10. 确认 HTML 页面在浏览器中正确显示。
11. 确认现有控制器和静态文件继续工作。

## 🔍 检查标准

检查作业时评估以下方面：

- **可工作性：** 所有项目均可编译并正确交互。
- **架构：** HTTP 框架和 HTML 模板引擎已抽取为独立的类库。
- **接口实现：** `HtmlTemplateRenderer` 正确实现 `IHtmlTemplateRenderer` 的所有方法。
- **数据替换：** 对象属性值被正确代入 HTML 模板。
- **条件结构：** `$if`、`$else`、`$endif` 正确执行。
- **循环：** `$foreach` 能处理集合和嵌套属性。
- **嵌套：** 支持条件与循环的协同工作。
- **集成：** `PageResult` 通过模板引擎正确生成 HTTP 响应。
- **代码质量：** 渲染逻辑在各方法之间没有重复，组件职责分离。
- **对实现的理解：** 学生能够解释反射、接口、模板引擎的工作原理以及各库之间的职责划分。

## 有用链接

- [什么是 HTML 模板引擎以及为什么需要它们](https://habr.com/ru/articles/147145/)
- [模板引擎与文档构造器](https://metanit.com/sharp/aspnet5/3.2.php)
- [MSTest 概览](https://learn.microsoft.com/ru-ru/dotnet/core/testing/unit-testing-with-mstest)
- [MSTest，一系列好文章](https://habr.com/ru/articles/591341/)
