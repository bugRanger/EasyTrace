```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6456/22H2/2022Update)
AMD Ryzen 3 2200G with Radeon Vega Graphics 3.50GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.302
  [Host]     : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3


```
| Method                         | Async | Mean       | Error     | StdDev      | Median     | Ratio        | RatioSD | Gen0   | Socket.Send | Allocated | Alloc Ratio   |
|------------------------------- |------ |-----------:|----------:|------------:|-----------:|-------------:|--------:|-------:|------------:|----------:|--------------:|
| **System.Diagnostics.Activity**    | **False** | **1,560.1 ns** |  **31.20 ns** |    **61.58 ns** | **1,547.6 ns** |     **baseline** |        **** | **0.5798** |       **18289** |    **1230 B** |              **** |
| EasyTrace.Activity.ThreadLocal | False |   858.0 ns |  17.11 ns |    28.11 ns |   859.7 ns | 1.82x faster |   0.09x |      - |      130670 |       2 B | 615.000x less |
| EasyTrace.Activity.AsyncLocal  | False | 1,118.3 ns |  28.25 ns |    83.30 ns | 1,076.4 ns | 1.40x faster |   0.11x | 0.1678 |       93702 |     360 B |   3.417x less |
| EasyTrace.Activity.AsyncState  | False | 1,724.1 ns |  34.25 ns |    84.01 ns | 1,723.5 ns | 1.11x slower |   0.07x | 0.0458 |       52624 |      96 B |  12.812x less |
|                                |       |            |           |             |            |              |         |        |             |           |               |
| **System.Diagnostics.Activity**    | **True**  | **7,850.0 ns** | **178.98 ns** |   **519.25 ns** | **7,852.5 ns** |     **baseline** |        **** | **0.6409** |         **193** |    **1360 B** |              **** |
| EasyTrace.Activity.ThreadLocal | True  |   979.5 ns |  19.66 ns |    28.19 ns |   984.4 ns | 8.02x faster |   0.58x |      - |       41386 |         - |            NA |
| EasyTrace.Activity.AsyncLocal  | True  | 4,938.0 ns | 111.35 ns |   319.49 ns | 4,873.2 ns | 1.60x faster |   0.14x | 0.2136 |       33318 |     496 B |    2.74x less |
| EasyTrace.Activity.AsyncState  | True  | 7,998.9 ns | 521.53 ns | 1,529.55 ns | 8,062.4 ns | 1.02x slower |   0.21x | 0.1068 |       32745 |     232 B |    5.86x less |
