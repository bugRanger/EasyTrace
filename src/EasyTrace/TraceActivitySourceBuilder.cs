using System.Reflection;
using EasyTrace.Activity;
using EasyTrace.Activity.Context;
using EasyTrace.Export;
using EasyTrace.Export.Batch;
using EasyTrace.Export.Otlp.Http;
using EasyTrace.Identifier;
using EasyTrace.Identifier.Generator;
using EasyTrace.Interceptor;
using EasyTrace.Time;

namespace EasyTrace;

// Маркеры состояний
public readonly struct Unset;

public readonly struct Set;

public readonly struct Unbuilt;

public readonly struct Built;

// Типы-маркеры режимов контекста
public readonly struct LocalMode;

public readonly struct AsyncMode;

// Удобная точка входа для передачи режима в SetContextMode(...)
public static class ContextMode
{
    public static LocalMode Local => default;
    public static AsyncMode Async => default;
}

internal sealed class BuilderState
{
    public readonly List<ITraceActivityInterceptor> Interceptors = [];
    public readonly List<ITraceActivityExporter> Exporters = [];
    public BatchExportOptions? BatchExportOptions;
    public BatchExporter? BatchExporter;
    public Dictionary<string, string>? Resources;
    public TraceActivityFactory? Factory;
    public IClockProvider? ClockProvider;
    public TimeSpan? ClockSyncInterval;
    public ITraceActivityContext? Context;
    public TraceActivityLimits? Limits;
    public ITraceTimeProvider? TimeProvider;
    public ITraceIdentifierGenerator? IdentifierGenerator;
    public bool UseAsyncState = true;
}

public static class TraceActivitySourceBuilder
{
    public static TraceActivitySourceBuilder<Unset, Unset, Unset, Unset, Unset, Unset, Unbuilt> Create() =>
        new(new BuilderState());
}

public readonly struct TraceActivitySourceBuilder<
    TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, TBuildState>
{
    internal BuilderState State { get; }

    internal TraceActivitySourceBuilder(BuilderState state) => State = state;

    internal TraceActivitySourceBuilder<
            TNewLimits, TNewClock, TNewIdGen, TNewBatchOpts, TNewResources, TNewContext, TNewBuildState>
        With<TNewLimits, TNewClock, TNewIdGen, TNewBatchOpts, TNewResources, TNewContext, TNewBuildState>() =>
        new(State);

    internal TraceActivitySource BuildCore(string name, Version? version)
    {
        Prepare();

        return new TraceActivitySource
        {
            Name = name,
            Version = version?.ToString(),
            TimeProvider = State.TimeProvider!,
            IdentifierGenerator = State.IdentifierGenerator!,
            Resources = [.. State.Resources!],
            BatchExporter = State.BatchExporter,
            GroupInterceptor = new GroupInterceptor([.. State.Interceptors]),
        };
    }

    private void Prepare()
    {
        State.Resources ??= GetResourceDefault();
        State.ClockProvider ??= new SystemClockProvider();
        State.TimeProvider ??= new SyncTimeProvider(State.ClockProvider, State.ClockSyncInterval);
        State.IdentifierGenerator ??= Xoshiro256PlusPlusShared.Instance;

        State.Factory ??= new TraceActivityFactory(State.Limits ?? new TraceActivityLimits());
        State.BatchExportOptions ??= new BatchExportOptions();
        State.BatchExporter ??= new BatchExporter(
            new GroupExporter([.. State.Exporters]), State.Factory, State.BatchExportOptions);
    }

    private static Dictionary<string, string> GetResourceDefault()
    {
        var entryAssemblyName = Assembly.GetEntryAssembly()?.GetName();
        var executingAssemblyName = Assembly.GetExecutingAssembly().GetName();
        return new Dictionary<string, string>
        {
            ["telemetry.sdk.name"] = executingAssemblyName.Name!.ToLower(),
            ["telemetry.sdk.language"] = "dotnet",
            ["telemetry.sdk.version"] = executingAssemblyName.Version!.ToString(),
            ["service.name"] = entryAssemblyName?.Name?.ToLower() ?? "unknown",
        };
    }
}

public static class TraceActivitySourceBuilderExtensions
{
    // --- КОНФИГУРАЦИЯ (только в состоянии TBuildState == Unbuilt) ---

    public static TraceActivitySourceBuilder<Set, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>
        SetLimits<TClock, TIdGen, TBatchOpts, TResources, TContext>(
            this TraceActivitySourceBuilder<Unset, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt> builder,
            TraceActivityLimits limits)
    {
        builder.State.Limits = limits;
        return builder.With<Set, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>();
    }

    public static TraceActivitySourceBuilder<TLimits, Set, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>
        SetClockProvider<TLimits, TIdGen, TBatchOpts, TResources, TContext>(
            this TraceActivitySourceBuilder<TLimits, Unset, TIdGen, TBatchOpts, TResources, TContext, Unbuilt> builder,
            IClockProvider clockProvider,
            TimeSpan? syncInterval = null)
    {
        builder.State.ClockProvider = clockProvider;
        builder.State.ClockSyncInterval = syncInterval;
        return builder.With<TLimits, Set, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>();
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, Set, TBatchOpts, TResources, TContext, Unbuilt>
        SetIdentifierGenerator<TLimits, TClock, TBatchOpts, TResources, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, Unset, TBatchOpts, TResources, TContext, Unbuilt> builder,
            ITraceIdentifierGenerator identifierGenerator)
    {
        builder.State.IdentifierGenerator = identifierGenerator;
        return builder.With<TLimits, TClock, Set, TBatchOpts, TResources, TContext, Unbuilt>();
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, Set, TResources, TContext, Unbuilt>
        SetBatchExportOptions<TLimits, TClock, TIdGen, TResources, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, Unset, TResources, TContext, Unbuilt> builder,
            BatchExportOptions batchExportOptions)
    {
        batchExportOptions.Validate();
        builder.State.BatchExportOptions = batchExportOptions;
        return builder.With<TLimits, TClock, TIdGen, Set, TResources, TContext, Unbuilt>();
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, Set, TContext, Unbuilt>
        SetResources<TLimits, TClock, TIdGen, TBatchOpts, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, Unset, TContext, Unbuilt> builder,
            IEnumerable<KeyValuePair<string, string>> resources)
    {
        builder.State.Resources = new Dictionary<string, string>(resources);
        return builder.With<TLimits, TClock, TIdGen, TBatchOpts, Set, TContext, Unbuilt>();
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, Set, TContext, Unbuilt>
        AddResources<TLimits, TClock, TIdGen, TBatchOpts, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, Set, TContext, Unbuilt> builder,
            IEnumerable<KeyValuePair<string, string>> resources)
    {
        foreach (var (key, value) in resources)
        {
            builder.State.Resources!.Add(key, value);
        }

        return builder;
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>
        AddExporter<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt> builder,
            ITraceActivityExporter exporter)
    {
        builder.State.Exporters.Add(exporter);
        return builder;
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>
        AddOtlpExporter<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt> builder,
            HttpExportParameters parameters)
    {
        parameters.Validate();
        var exporter = new HttpExporter(parameters);
        exporter.WarmUp();
        return builder.AddExporter(exporter);
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt>
        AddInterceptor<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, TContext, Unbuilt> builder,
            ITraceActivityInterceptor interceptor)
    {
        builder.State.Interceptors.Add(interceptor);
        return builder;
    }

    // --- ВЫБОР РЕЖИМА КОНТЕКСТА (однократно и только до Build) ---

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, LocalMode, Unbuilt>
        SetContextMode<TLimits, TClock, TIdGen, TBatchOpts, TResources>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, Unset, Unbuilt> builder,
            LocalMode _) =>
        builder.With<TLimits, TClock, TIdGen, TBatchOpts, TResources, LocalMode, Unbuilt>();

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, AsyncMode, Unbuilt>
        SetContextMode<TLimits, TClock, TIdGen, TBatchOpts, TResources>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, Unset, Unbuilt> builder,
            AsyncMode _,
            bool useState = true)
    {
        builder.State.UseAsyncState = useState;
        return builder.With<TLimits, TClock, TIdGen, TBatchOpts, TResources, AsyncMode, Unbuilt>();
    }

    // --- ЕДИНЫЙ BUILD (возвращает тип в зависимости от TContext) ---
    // 1. Для LocalMode -> возвращает TraceActivitySourceLocal
    public static TraceActivitySourceLocal Build<
        TLimits, TClock, TIdGen, TBatchOpts, TResources, TBuildState>(
        this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, LocalMode, TBuildState>
            builder,
        string name,
        Version? version = null)
    {
        var source = builder.BuildCore(name, version);
        var context = builder.State.Context as ContextLocal ?? new ContextLocal(builder.State.Factory!);
        builder.State.Context = context;
        return new TraceActivitySourceLocal(context, source);
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, LocalMode, Built>
        Build<TLimits, TClock, TIdGen, TBatchOpts, TResources, TBuildState>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, LocalMode, TBuildState>
                builder,
            string name,
            out TraceActivitySourceLocal source,
            Version? version = null)
    {
        source = builder.Build(name, version);
        return builder.With<TLimits, TClock, TIdGen, TBatchOpts, TResources, LocalMode, Built>();
    }

    // 2. Для AsyncMode -> возвращает TraceActivitySourceAsync
    public static TraceActivitySourceAsync Build<
        TLimits, TClock, TIdGen, TBatchOpts, TResources, TBuildState>(
        this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, AsyncMode, TBuildState>
            builder,
        string name,
        Version? version = null)
    {
        var source = builder.BuildCore(name, version);
        var context = builder.State.Context as ContextAsync ??
                      new ContextAsync(builder.State.Factory!, builder.State.UseAsyncState);
        builder.State.Context = context;
        return new TraceActivitySourceAsync(context, source);
    }

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, AsyncMode, Built>
        Build<TLimits, TClock, TIdGen, TBatchOpts, TResources, TBuildState>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, AsyncMode, TBuildState>
                builder,
            string name,
            out TraceActivitySourceAsync source,
            Version? version = null)
    {
        source = builder.Build(name, version);
        return builder.With<TLimits, TClock, TIdGen, TBatchOpts, TResources, AsyncMode, Built>();
    }

    // 3. Для Unset -> возвращает базовый TraceActivitySource
    public static TraceActivitySource Build<
        TLimits, TClock, TIdGen, TBatchOpts, TResources, TBuildState>(
        this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, Unset, TBuildState> builder,
        string name,
        Version? version = null) =>
        builder.BuildCore(name, version);

    public static TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, Unset, Built>
        Build<TLimits, TClock, TIdGen, TBatchOpts, TResources, TBuildState>(
            this TraceActivitySourceBuilder<TLimits, TClock, TIdGen, TBatchOpts, TResources, Unset, TBuildState>
                builder,
            string name,
            out TraceActivitySource source,
            Version? version = null)
    {
        source = builder.BuildCore(name, version);
        return builder.With<TLimits, TClock, TIdGen, TBatchOpts, TResources, Unset, Built>();
    }
}