```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6456/22H2/2022Update)
AMD Ryzen 3 2200G with Radeon Vega Graphics 3.50GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.302
  [Host]     : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3


```
| Method                         | Async | Mean       | Error     | StdDev    | Median     | Ratio        | RatioSD | Gen0   | Socket.Send | Allocated | Alloc Ratio |
|------------------------------- |------ |-----------:|----------:|----------:|-----------:|-------------:|--------:|-------:|------------:|----------:|------------:|
| **System.Diagnostics.Activity**    | **False** | **1,261.5 ns** |  **25.03 ns** |  **43.84 ns** | **1,270.5 ns** |     **baseline** |        **** | **0.5875** |       **53003** |    **1233 B** |            **** |
| EasyTrace.Activity.ThreadLocal | False |   632.1 ns |   8.93 ns |   8.36 ns |   632.2 ns | 2.00x faster |   0.07x |      - |       67006 |         - |          NA |
| EasyTrace.Activity.AsyncLocal  | False |   896.3 ns |  17.46 ns |  45.39 ns |   885.6 ns | 1.41x faster |   0.08x | 0.1717 |      116418 |     360 B |  3.42x less |
| EasyTrace.Activity.AsyncState  | False | 2,398.2 ns |  83.19 ns | 245.28 ns | 2,415.4 ns | 1.90x slower |   0.20x | 0.0458 |      110579 |      96 B | 12.84x less |
|                                |       |            |           |           |            |              |         |        |             |           |             |
| **System.Diagnostics.Activity**    | **True**  | **5,160.0 ns** | **189.35 ns** | **546.31 ns** | **5,033.5 ns** |     **baseline** |        **** | **0.6409** |        **2021** |    **1328 B** |            **** |
| EasyTrace.Activity.ThreadLocal | True  |         NA |        NA |        NA |         NA |            ? |       ? |     NA |           0 |        NA |           ? |
| EasyTrace.Activity.AsyncLocal  | True  | 3,410.9 ns | 231.18 ns | 659.56 ns | 3,147.7 ns | 1.56x faster |   0.30x | 0.2747 |       32881 |     608 B |  2.18x less |
| EasyTrace.Activity.AsyncState  | True  | 4,130.3 ns | 193.10 ns | 554.03 ns | 3,979.1 ns | 1.27x faster |   0.21x | 0.1526 |       44324 |     344 B |  3.86x less |

Benchmarks with issues:
  OtlpExportBenchmark.EasyTrace.Activity.ThreadLocal: DefaultJob [Async=True]
