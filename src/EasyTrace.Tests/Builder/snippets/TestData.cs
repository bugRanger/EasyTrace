using EasyTrace.Activity;
using EasyTrace.Export;
using EasyTrace.Interceptor;

namespace EasyTrace.Tests.Builder.snippets;

public class DummyExporter : ITraceActivityExporter
{
    public void Export(scoped in TraceActivityRef activityRef)
    {
    }

    public void Flush()
    {
    }
}

public class DummyInterceptor : ITraceActivityInterceptor
{
    public void Start(scoped in TraceActivityRef activityRef)
    {
    }

    public void Stop(scoped in TraceActivityRef activityRef)
    {
    }
}