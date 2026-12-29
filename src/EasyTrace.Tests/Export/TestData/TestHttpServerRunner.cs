using System.Net;

namespace EasyTrace.Tests.Export.TestData;

public ref struct TestHttpServerRunner : IDisposable
{
    private TestHttpServer? _server;

    public TestHttpServerCache Cache { get; } = new();

    public TestHttpServerRunner(IPAddress address, int port)
    {
        var server = new TestHttpServer(address, port, Cache);
        Assert.That(server.Start(), Is.True);
        while (!server.IsStarted)
        {
            Thread.Yield();
        }

        _server = server;
    }

    public void Dispose()
    {
        // Stop HTTP-server.
        if (_server == null) return;

        Assert.That(_server.Stop(), Is.True);
        while (_server.IsStarted)
        {
            Thread.Yield();
        }

        _server.Dispose();
        _server = null;
    }
}