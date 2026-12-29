![Alt text](./images/logo.png)

[![build](https://github.com/bugRanger/EasyTrace/actions/workflows/ci.yml/badge.svg)](https://github.com/bugRanger/EasyTrace/actions/workflows/ci.yml)

# EasyTrace

A lightweight project for tracing high-load systems.

## Description

The goal of the repository is to offer an
alternative [System.Diagnostics.Activity](https://learn.microsoft.com/ru-ru/dotnet/api/system.diagnostics.activity?view=net-9.0)
that is less expensive in terms of RAM and garbage collection load.

## 🔥 Benchmarks

### Generation activity
```
BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6456/22H2/2022Update)
AMD Ryzen 3 2200G with Radeon Vega Graphics 3.50GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.302
  [Host]     : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3

Categories=AllowOnCI  
```
| Method                          | AttributeType  | IsExporter  |             Ratio |       Gen0 |   Allocated |
| ------------------------------- | -------------- | ----------- | ----------------: | ---------: | ----------: |
| **System.Diagnostics.Activity** | **-**          | **False**   |      **baseline** | **0.5798** |  **1216 B** |
| EasyTrace.Activity              | -              | False       |     67.87x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **-**          | **True**    |      **baseline** | **0.5798** |  **1216 B** |
| EasyTrace.Activity              | -              | True        |      2.05x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **Double**     | **False**   |      **baseline** | **1.5564** |  **3256 B** |
| EasyTrace.Activity              | Double         | False       |   170.162x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **Double**     | **True**    |      **baseline** | **1.5564** |  **3256 B** |
| EasyTrace.Activity              | Double         | True        |      1.96x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **Int32**      | **False**   |      **baseline** | **1.5564** |  **3256 B** |
| EasyTrace.Activity              | Int32          | False       |   171.556x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **Int32**      | **True**    |      **baseline** | **1.5564** |  **3256 B** |
| EasyTrace.Activity              | Int32          | True        |      2.04x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **String**     | **False**   |      **baseline** | **1.2093** |  **2536 B** |
| EasyTrace.Activity              | String         | False       |   157.187x faster |          - |           - |
|                                 |                |             |                   |            |             |
| **System.Diagnostics.Activity** | **String**     | **True**    |      **baseline** | **1.2093** |  **2536 B** |
| EasyTrace.Activity              | String         | True        |      1.76x faster |          - |           - |

Full version [here](src/EasyTrace.Benchmarks/bin/Release/net9.0/results/EasyTrace.Benchmarks.MemoryBenchmark-report-github.md)

### Generation and export activity (via [.NET OpenTelemetry](https://github.com/open-telemetry/opentelemetry-dotnet))
```
BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6456/22H2/2022Update)
AMD Ryzen 3 2200G with Radeon Vega Graphics 3.50GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.302
  [Host]     : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3
```
| Method                      |        Ratio |   Gen0 | Socket.Send | Allocated |
| --------------------------- | -----------: | -----: | ----------: | --------: |
| System.Diagnostics.Activity |     baseline | 0.5798 |       29306 |    1234 B |
| EasyTrace.Activity          | 2.34x faster |      - |       40390 |         - |

Full version [here](src/EasyTrace.Benchmarks/bin/Release/net9.0/results/EasyTrace.Benchmarks.OtlpExportBenchmark-report-github.md)

## 💡 Usage

Provide a quick example of how to use your code or run the application:

```csharp
var source = new TraceActivitySourceBuilder()
    // set your resources.
    .SetResources(new MyDefaultResources())
    // add your resources.
    .AddResources(new MyAdditionalResources())
    // add intercept in your impl.
    .AddInterceptor(new MyInterceptor())
    // set batch processing for all exporters. 
    .SetBatchExportOptions(new BatchExportOptions 
    {
        MaxExportSize = 500,
        MaxQueueSize = 2048,
        ScheduledDelay = TimeSpan.FromSeconds(1),
        ShutdownDelay = TimeSpan.FromSeconds(5),
    })
    // add export in OTLP (HTTP/1.1 + Protobuf)
    .AddOtlpExporter(new HttpExportParameters())
    // add export in your impl.
    .AddExporter(new MyExport())
    .Build("MySource");

using (var scope = source.Start()) 
{
    scope?.SetAttribute("tag_string", AttributeSymbols);
    scope?.SetAttribute("tag_double", 1.123456789);
    scope?.SetAttribute("tag_long", 123456789);
    // your section for measurement.
}
```

## Authors

Contributors names and contact info

[@bugRanger](https://github.com/bugRanger)

## 🤝 Contributing

Contributions are welcome. Please fork the repository, create a feature branch, and submit a pull request.

## 💖 Acknowledgments

* A huge thanks to **[NetCoreServer](https://github.com/chronoxor/NetCoreServer)**, their library helped me achieve 
  maximum export efficiency 👍

## 📄 License

This project is licensed under the [MIT License](LICENSE)


