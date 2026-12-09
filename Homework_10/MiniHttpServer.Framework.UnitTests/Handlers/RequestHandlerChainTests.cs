using System.Net;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[TestClass]
public class RequestHandlerChainTests
{
    private sealed class RecordingHandler : RequestHandler
    {
        public int CallCount { get; private set; }

        public override Task HandleAsync(HttpListenerContext context)
        {
            CallCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class ForwardingHandler : RequestHandler
    {
        public int CallCount { get; private set; }

        public override async Task HandleAsync(HttpListenerContext context)
        {
            CallCount++;

            if (Next is not null)
                await Next.HandleAsync(context);
        }
    }

    [TestMethod]
    public async Task HandleAsync_NextIsSet_InvokesNextHandler()
    {
        // Arrange
        var first = new ForwardingHandler();
        var second = new RecordingHandler();
        first.SetNext(second);

        // Act
        await first.HandleAsync(null!);

        // Assert
        Assert.AreEqual(1, first.CallCount);
        Assert.AreEqual(1, second.CallCount);
    }

    [TestMethod]
    public async Task HandleAsync_NoNext_DoesNotThrow()
    {
        // Arrange
        var handler = new ForwardingHandler();

        // Act
        await handler.HandleAsync(null!);

        // Assert
        Assert.AreEqual(1, handler.CallCount);
    }
}