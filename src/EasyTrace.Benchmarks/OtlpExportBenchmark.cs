using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using EasyTrace.Benchmarks.Metrics;
using EasyTrace.Benchmarks.TestData;
using EasyTrace.Export.Batch;
using EasyTrace.Export.Otlp.Http;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace EasyTrace.Benchmarks;

/// <summary>
/// Comparative analysis of export to a running process with export via OTLP.
/// </summary>
/// <remarks>
/// This benchmark does NOT start the process that will receive data via OTLP.
/// This process must be running before running the benchmark.  
/// </remarks>
[MemoryDiagnoser]
[JsonExporterAttribute.Full]
[JsonExporterAttribute.FullCompressed]
public class OtlpExportBenchmark
{
    public static void Run() =>
        BenchmarkRunner.Run<OtlpExportBenchmark>(SocketDiagnoser.AddColumns);

    private static ActivitySource? _activitySource;
    private static FakeProcessor? _activityProcessor;

    private static FakeInterceptor? _threadLocalInterceptor;
    private static FakeInterceptor? _asyncLocalInterceptor;
    private static FakeInterceptor? _asyncStateInterceptor;
    private static TraceActivitySourceLocal? _activitySourceThreadLocal;
    private static TraceActivitySourceAsync? _activitySourceAsyncLocal;
    private static TraceActivitySourceAsync? _activitySourceAsyncState;

    private static SocketDiagnoser? _socketDiagnoser;

    private const int ExportBatchSize = 3;
    private const int ExportQueueSize = ExportBatchSize * 4;

    [Params(true, false)] public bool Async { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        SetupSocketDiagnoser();
        SetupActivitySource();
        SetupTraceActivityThreadLocal();
        SetupTraceActivityAsyncLocal();
        SetupTraceActivityAsyncState();
    }

    [GlobalCleanup]
    public void GlobalCleanup()
    {
        _socketDiagnoser!.Report();
    }

    [Benchmark(Baseline = true, Description = "System.Diagnostics.Activity")]
    public uint Diagnostic_ActivitySource()
    {
        Process(_activitySource!, Async).GetAwaiter().GetResult();
        return _activityProcessor!.TotalEvents;
    }

    [Benchmark(Description = "EasyTrace.Activity.ThreadLocal")]
    public uint TraceActivity_ThreadLocal()
    {
        ProcessLocal(_activitySourceThreadLocal!, Async);
        return _threadLocalInterceptor!.TotalEvents;
    }

    [Benchmark(Description = "EasyTrace.Activity.AsyncLocal")]
    public uint TraceActivity_AsyncLocal()
    {
        ProcessAsync(_activitySourceAsyncLocal!, Async).GetAwaiter().GetResult();
        return _asyncLocalInterceptor!.TotalEvents;
    }

    [Benchmark(Description = "EasyTrace.Activity.AsyncState")]
    public uint TraceActivity_AsyncState()
    {
        ProcessAsync(_activitySourceAsyncState!, Async).GetAwaiter().GetResult();
        return _asyncStateInterceptor!.TotalEvents;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task Process(ActivitySource activitySource, bool async)
    {
        using var activity1 = activitySource.StartActivity();
        if (async) await Task.Yield();
        using var activity2 = activitySource.StartActivity();
        using var activity3 = activitySource.StartActivity();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task ProcessAsync(TraceActivitySourceAsync traceActivitySource, bool async)
    {
        using var activity1 = traceActivitySource.Start();
        if (async) await Task.Yield();
        using var activity2 = traceActivitySource.Start();
        using var activity3 = traceActivitySource.Start();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ProcessLocal(TraceActivitySourceLocal traceActivitySource, bool async)
    {
        // if (async) throw new NotImplementedException();
        using var activity1 = traceActivitySource.Start();
        using var activity2 = traceActivitySource.Start();
        using var activity3 = traceActivitySource.Start();
    }

    private static void SetupSocketDiagnoser()
    {
        _socketDiagnoser = SocketPatch.Initialize();
    }

    private static void SetupActivitySource()
    {
        _activityProcessor = new FakeProcessor();
        _activitySource = new ActivitySource(nameof(OtlpExportBenchmark));
        _ = Sdk.CreateTracerProviderBuilder()
            .SetResourceBuilder(ResourceBuilder.CreateDefault())
            .AddSource(_activitySource.Name)
            .AddProcessor(_activityProcessor)
            .AddOtlpExporter(options =>
            {
                options.Protocol = OtlpExportProtocol.HttpProtobuf;
                options.BatchExportProcessorOptions.MaxQueueSize = ExportQueueSize;
                options.BatchExportProcessorOptions.MaxExportBatchSize = ExportBatchSize;
            })
            .Build();
    }

    private static void SetupTraceActivityThreadLocal()
    {
        _threadLocalInterceptor = new FakeInterceptor();
        _activitySourceThreadLocal = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .AddOtlpExporter(new HttpExportParameters())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxQueueSize = ExportQueueSize,
                MaxExportSize = ExportBatchSize,
            })
            .AddInterceptor(_threadLocalInterceptor)
            .Build(nameof(OtlpExportBenchmark));
    }

    private static void SetupTraceActivityAsyncLocal()
    {
        _asyncLocalInterceptor = new FakeInterceptor();
        _activitySourceAsyncLocal = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Async, false)
            .AddOtlpExporter(new HttpExportParameters())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxQueueSize = ExportQueueSize,
                MaxExportSize = ExportBatchSize,
            })
            .AddInterceptor(_asyncLocalInterceptor)
            .Build(nameof(OtlpExportBenchmark));
    }

    private static void SetupTraceActivityAsyncState()
    {
        _asyncStateInterceptor = new FakeInterceptor();
        _activitySourceAsyncState = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Async, true)
            .AddOtlpExporter(new HttpExportParameters())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxQueueSize = ExportQueueSize,
                MaxExportSize = ExportBatchSize,
            })
            .AddInterceptor(_asyncStateInterceptor)
            .Build(nameof(OtlpExportBenchmark));
    }
}