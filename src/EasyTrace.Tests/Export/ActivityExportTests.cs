using System.Diagnostics;
using EasyTrace.Activity;
using EasyTrace.Export.Batch;
using EasyTrace.Tests.TestData;

namespace EasyTrace.Tests.Export;

[TestFixture]
public class ActivityExportTests
{
    private static readonly VerifySettings Settings;

    static ActivityExportTests()
    {
        Settings = new VerifySettings();
        Settings.UseDirectory("snapshots");
    }

    [Test]
    [TestCase(ActivityKind.Server)]
    [TestCase(ActivityKind.Client)]
    [TestCase(ActivityKind.Consumer)]
    [TestCase(ActivityKind.Internal)]
    [TestCase(ActivityKind.Producer)]
    public Task SingleActivity(ActivityKind kind)
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Set(
                ActivityTraceId.CreateFromString("0af7651916cd43dd8448eb211c80319c"),
                ActivitySpanId.CreateFromString("b7ad6b7169203331")))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 1,
                ScheduledDelay = TimeSpan.FromMicroseconds(100),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var _ = source.Start("TestName", kind);
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task GroupActivity()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Set(
                ActivityTraceId.CreateFromString("0af7651916cd43dd8448eb211c80319c"),
                ActivitySpanId.CreateFromString("b7ad6b7169203331"),
                ActivitySpanId.CreateFromString("b8ad6b7169203331"),
                ActivitySpanId.CreateFromString("b9ad6b7169203331")
            ))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 3,
                ScheduledDelay = TimeSpan.FromMicroseconds(100),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var _ = source.Start("Parent");
            using var __ = source.Start("Child1");
            using var ___ = source.Start("Child2");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task SingleBatchActivity()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(2))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 2,
                ScheduledDelay = TimeSpan.FromMicroseconds(100),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var _ = source.Start("Parent");
            using var __ = source.Start("Child1");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task MultiBatchActivity()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(20))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 2,
                ScheduledDelay = TimeSpan.FromMicroseconds(100),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        for (var i = 0; i < 10; i++)
        {
            using var _ = source.Start("Parent");
            using var __ = source.Start("Child1");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task ScheduledBatchDisable()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(2))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 4,
                ScheduledDelay = TimeSpan.Zero,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var _ = source.Start("Parent");
            using var __ = source.Start("Child1");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task ScheduledBatchEnable()
    {
        // Arrange
        var scheduledDelayMilliseconds = TimeSpan.FromMilliseconds(500);

        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(2))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 4,
                ScheduledDelay = scheduledDelayMilliseconds,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var _ = source.Start("Parent");
            using var __ = source.Start("Child1");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(scheduledDelayMilliseconds.Multiply(2)).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task SingleActivityWithAttributes()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetLimits(new TraceActivityLimits
            {
                AttributeCount = 3,
                AttributeNameLen = 255,
                AttributeValueLen = AttributeSymbols.Length,
            })
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Set(
                ActivityTraceId.CreateFromString("0af7651916cd43dd8448eb211c80319c"),
                ActivitySpanId.CreateFromString("b7ad6b7169203331")))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 1,
                ScheduledDelay = TimeSpan.FromMicroseconds(100),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var scope = source.Start("TestName");
            scope.SetAttribute("tag_string", AttributeSymbols);
            scope.SetAttribute("tag_double", 1.123456789);
            scope.SetAttribute("tag_int", 123456789);
            // > dropped: 2
            scope.SetAttribute("tag_drop1", "dropped");
            scope.SetAttribute("tag_drop2", "dropped");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task GroupActivityWithAttributes()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetLimits(new TraceActivityLimits
            {
                AttributeCount = 3,
                AttributeNameLen = 255,
                AttributeValueLen = AttributeSymbols.Length,
            })
            .SetClockProvider(new MoqClockProvider())
            .SetIdentifierGenerator(MoqIdentGenerator.Set(
                ActivityTraceId.CreateFromString("0af7651916cd43dd8448eb211c80319c"),
                ActivitySpanId.CreateFromString("b7ad6b7169203331"),
                ActivitySpanId.CreateFromString("b8ad6b7169203331"),
                ActivitySpanId.CreateFromString("b9ad6b7169203331")
            ))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 3,
                ScheduledDelay = TimeSpan.FromMicroseconds(100),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            using var parentScope = source.Start("Parent");
            // > A string equal to the established limit
            parentScope.SetAttribute("tag_string", AttributeSymbols);
            parentScope.SetAttribute("tag_double", 1.123456789);
            parentScope.SetAttribute("tag_int", 123456789);
            // > dropped: 1
            parentScope.SetAttribute("tag_drop1", "dropped");
            using var childScope1 = source.Start("Child1");
            // > A string is shorter than the limit.
            childScope1.SetAttribute("tag_string", $"{AttributeSymbols.AsMemory(0, AttributeSymbols.Length / 2)}");
            childScope1.SetAttribute("tag_double", 2.123456789);
            childScope1.SetAttribute("tag_int", 213456789);
            // > dropped: 2
            childScope1.SetAttribute("tag_drop1", "dropped");
            childScope1.SetAttribute("tag_drop2", "dropped");
            using var childScope2 = source.Start("Child2");
            // > A string exceeds the established limit
            childScope2.SetAttribute("tag_string",
                $"{AttributeSymbols.AsMemory(AttributeSymbols.Length / 2)}{AttributeSymbols}");
            childScope2.SetAttribute("tag_double", 3.123456789);
            childScope2.SetAttribute("tag_int", 312456789);
            // > dropped: 3
            childScope2.SetAttribute("tag_drop1", "dropped");
            childScope2.SetAttribute("tag_drop2", "dropped");
            childScope2.SetAttribute("tag_drop2", "dropped");
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task GracefulShutdown()
    {
        // Arrange
        const int countActivities = 1_001;

        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(countActivities))
            .SetClockProvider(new MoqClockProvider())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 500,
                ScheduledDelay = TimeSpan.FromSeconds(5),
                ShutdownDelay = TimeSpan.FromSeconds(5),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        // @formatter:off
        for (var i = 0; i < countActivities; i++) using (source.Start()) {}
        source.Dispose();
        // @formatter:on

        // Assert
        return Verify(inMemoryExporter.Items, Settings);
    }

    [Test]
    public Task GracefulShutdownByTimeout()
    {
        // Arrange
        const int countActivities = 1_001;

        var flushDelay = TimeSpan.FromSeconds(1);
        var inMemoryExporter = new InMemoryExport(flushDelay);
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(countActivities))
            .SetClockProvider(new MoqClockProvider())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 500,
                ScheduledDelay = TimeSpan.FromSeconds(5),
                ShutdownDelay = flushDelay.Divide(2),
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        // @formatter:off
        for (var i = 0; i < countActivities; i++) using (source.Start()) {}
        source.Dispose();
        // @formatter:on

        // Assert
        return Verify(inMemoryExporter.Batches, Settings);
    }

    [Test]
    public Task ReuseActivityScope()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(1))
            .SetClockProvider(new MoqClockProvider())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 1,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        var scope = source.Start();

        // Act
        {
            // @formatter:off
            using (scope) { }
            using (scope) { }
            // @formatter:on
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Batches, Settings);
    }

    [Test]
    public Task DriftTimeForward()
    {
        // Arrange
        var clockSyncInterval = TimeSpan.FromSeconds(1);
        var moqClock = new MoqClockProvider(frozen: true);
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(moqClock, clockSyncInterval)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(1))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 1,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            moqClock.Unfrozen();
            using var _ = source.Start();
            moqClock.AdvanceTick(TimeSpan.FromTicks(100));
            moqClock.AdvanceTime(TimeSpan.FromHours(1));
            moqClock.Frozen();
            Task.Delay(clockSyncInterval * 2).Wait();
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Batches, Settings);
    }

    [Test]
    public Task DriftTimeBackward()
    {
        // Arrange
        var clockSyncInterval = TimeSpan.FromSeconds(1);
        var moqClock = new MoqClockProvider(frozen: true);
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(moqClock, clockSyncInterval)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(1))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 1,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            moqClock.Unfrozen();
            using var _ = source.Start();
            moqClock.AdvanceTick(TimeSpan.FromTicks(100));
            moqClock.AdvanceTime(TimeSpan.FromHours(-1));
            moqClock.Frozen();
            Task.Delay(clockSyncInterval * 2).Wait();
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Batches, Settings);
    }

    [Test]
    public Task DriftTimeWithParent()
    {
        // Arrange
        var clockSyncInterval = TimeSpan.FromSeconds(1);
        var moqClock = new MoqClockProvider(frozen: true);
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Local)
            .SetClockProvider(moqClock, clockSyncInterval)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(2))
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 2,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            moqClock.Unfrozen();
            using var _ = source.Start();
            moqClock.AdvanceTick(TimeSpan.FromTicks(100));
            moqClock.AdvanceTime(TimeSpan.FromHours(1));
            moqClock.Frozen();
            Task.Delay(clockSyncInterval * 2).Wait();
            using var __ = source.Start();
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        return Verify(inMemoryExporter.Batches, Settings);
    }

    [Test]
    public async Task AsyncActivityScope()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Async)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(2))
            .SetClockProvider(new MoqClockProvider())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 2,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            // @formatter:off
            using var _ = source.Start("parent");
            await Task.Yield();
            using var __ = source.Start("child");
            await Task.Yield();
            // @formatter:on
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        await Verify(inMemoryExporter.Batches, Settings);
    }

    [Test]
    public async Task AsyncActivityScopeAsParents()
    {
        // Arrange
        var inMemoryExporter = new InMemoryExport();
        var source = TraceActivitySourceBuilder.Create()
            .SetContextMode(ContextMode.Async)
            .SetIdentifierGenerator(MoqIdentGenerator.Sequence(2))
            .SetClockProvider(new MoqClockProvider())
            .SetBatchExportOptions(new BatchExportOptions
            {
                MaxExportSize = 2,
            })
            .AddExporter(inMemoryExporter)
            .Build(nameof(ActivityExportTests));

        // Act
        {
            // @formatter:off
            using (var _ = source.Start("parent1")) { }
            await Task.Yield();
            using (var _ = source.Start("parent2")) { }
            await Task.Yield();
            // @formatter:on
        }

        // Assert
        // - wait for batch processing from another thread to complete.
        Task.Delay(500).Wait();
        await Verify(inMemoryExporter.Batches, Settings);
    }

    // TODO: Add tests with validate build cases.
    // public void Builder()
    // {
    //     var configured = TraceActivitySourceBuilder.Create()
    //         .SetContextMode(ContextMode.Async)
    //         .SetResources([new("service.name", "orders")]);
    //
    //     // 1. Выбираем ветку Async (и фиксируем Built + AsyncMode)
    //     var asyncBuilder = configured.Build("Orders.Api", out var apiSource);
    //
    //     // 2. Повторная сборка в той же ветке разрешена (параметр useState больше не запрашивается, т.к. контекст уже создан)
    //     var workerSource = asyncBuilder.Build("Orders.Worker");
    //     var rawSource = asyncBuilder.Build("Orders.Raw");
    //
    //     // Ошибки компиляции:
    //     // asyncBuilder.SetLimits(...);         // Нельзя: состояние Built
    //     // asyncBuilder.AddResources(...);      // Нельзя: состояние Built
    //     // asyncBuilder.BuildLocal("Test");     // Нельзя: билдер зафиксирован в AsyncMode
    // }

    private const string AttributeSymbols =
        " !\"#$%&'()*+,-./0123456789:;<=>?@" +
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
        "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрствуфхцчшщъыьэюя" +
        "₽$€¥©®™№★✔❌" +
        "😀😃😄😁😆😅😂🤣";
}