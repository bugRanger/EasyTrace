```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6456/22H2/2022Update)
AMD Ryzen 3 2200G with Radeon Vega Graphics 3.50GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.302
  [Host]     : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.14 (9.0.14, 9.0.1426.11910), X64 RyuJIT x86-64-v3


```
| Method                         | Async | ActivityCount | Mean       | Error     | StdDev    | Ratio        | RatioSD | Gen0    | Socket.Send | Allocated | Alloc Ratio   |
|------------------------------- |------ |-------------- |-----------:|----------:|----------:|-------------:|--------:|--------:|------------:|----------:|--------------:|
| **System.Diagnostics.Activity**    | **False** | **5**             |   **4.250 μs** | **0.0845 μs** | **0.1943 μs** |     **baseline** |        **** |  **1.9531** |       **54215** |    **4101 B** |              **** |
| EasyTrace.Activity.ThreadLocal | False | 5             |   2.245 μs | 0.0434 μs | 0.0595 μs | 1.89x faster |   0.10x |       - |      168218 |       6 B | 683.500x less |
| EasyTrace.Activity.AsyncLocal  | False | 5             |   2.843 μs | 0.0539 μs | 0.0554 μs | 1.50x faster |   0.07x |  0.5188 |       58582 |    1087 B |   3.773x less |
| EasyTrace.Activity.AsyncState  | False | 5             |   4.174 μs | 0.0803 μs | 0.1566 μs | 1.02x faster |   0.06x |  0.2365 |      264588 |     493 B |   8.318x less |
|                                |       |               |            |           |           |              |         |         |             |           |               |
| **System.Diagnostics.Activity**    | **False** | **25**            |  **21.260 μs** | **0.4184 μs** | **0.7859 μs** |     **baseline** |        **** |  **9.7656** |       **56600** |   **20632 B** |              **** |
| EasyTrace.Activity.ThreadLocal | False | 25            |  10.609 μs | 0.0614 μs | 0.0480 μs | 2.00x faster |   0.07x |       - |       67271 |         - |            NA |
| EasyTrace.Activity.AsyncLocal  | False | 25            |  15.959 μs | 0.3145 μs | 0.4090 μs | 1.33x faster |   0.06x |  2.5940 |      186556 |    5446 B |    3.79x less |
| EasyTrace.Activity.AsyncState  | False | 25            |  18.280 μs | 0.0463 μs | 0.0708 μs | 1.16x faster |   0.04x |  0.9766 |       47204 |    2400 B |    8.60x less |
|                                |       |               |            |           |           |              |         |         |             |           |               |
| **System.Diagnostics.Activity**    | **False** | **100**           |  **84.687 μs** | **1.6884 μs** | **3.7061 μs** |     **baseline** |        **** | **39.5508** |       **72624** |   **82587 B** |              **** |
| EasyTrace.Activity.ThreadLocal | False | 100           |  48.397 μs | 0.9556 μs | 1.0621 μs | 1.75x faster |   0.08x |       - |      206058 |      92 B | 897.685x less |
| EasyTrace.Activity.AsyncLocal  | False | 100           |  56.096 μs | 1.1146 μs | 1.4493 μs | 1.51x faster |   0.08x | 10.3149 |       38908 |   21600 B |   3.823x less |
| EasyTrace.Activity.AsyncState  | False | 100           |  77.814 μs | 0.7191 μs | 0.5614 μs | 1.09x faster |   0.05x |  4.6387 |      121106 |    9858 B |   8.378x less |
|                                |       |               |            |           |           |              |         |         |             |           |               |
| **System.Diagnostics.Activity**    | **True**  | **5**             |  **16.445 μs** | **0.1863 μs** | **0.1742 μs** |     **baseline** |        **** |  **2.0142** |        **1990** |    **4193 B** |              **** |
| EasyTrace.Activity.ThreadLocal | True  | 5             |         NA |        NA |        NA |            ? |       ? |      NA |           0 |        NA |             ? |
| EasyTrace.Activity.AsyncLocal  | True  | 5             |  14.946 μs | 0.2915 μs | 0.3357 μs | 1.10x faster |   0.03x |  0.6409 |       13075 |    1330 B |    3.15x less |
| EasyTrace.Activity.AsyncState  | True  | 5             |  15.430 μs | 0.2953 μs | 0.2763 μs | 1.07x faster |   0.02x |  0.3357 |       15288 |     731 B |    5.74x less |
|                                |       |               |            |           |           |              |         |         |             |           |               |
| **System.Diagnostics.Activity**    | **True**  | **25**            |  **35.734 μs** | **0.2826 μs** | **0.2360 μs** |     **baseline** |        **** |  **9.8877** |         **978** |   **20584 B** |              **** |
| EasyTrace.Activity.ThreadLocal | True  | 25            |         NA |        NA |        NA |            ? |       ? |      NA |           0 |        NA |             ? |
| EasyTrace.Activity.AsyncLocal  | True  | 25            |  30.317 μs | 0.4118 μs | 0.3852 μs | 1.18x faster |   0.02x |  2.6855 |       12199 |    5653 B |    3.64x less |
| EasyTrace.Activity.AsyncState  | True  | 25            |  35.051 μs | 0.6815 μs | 1.3611 μs | 1.02x faster |   0.04x |  1.2207 |       18308 |    2648 B |    7.77x less |
|                                |       |               |            |           |           |              |         |         |             |           |               |
| **System.Diagnostics.Activity**    | **True**  | **100**           | **126.566 μs** | **1.6747 μs** | **1.5665 μs** |     **baseline** |        **** | **39.0625** |          **34** |   **82742 B** |              **** |
| EasyTrace.Activity.ThreadLocal | True  | 100           |         NA |        NA |        NA |            ? |       ? |      NA |           0 |        NA |             ? |
| EasyTrace.Activity.AsyncLocal  | True  | 100           |  94.654 μs | 1.1627 μs | 1.0876 μs | 1.34x faster |   0.02x | 10.2539 |       13015 |   21851 B |    3.79x less |
| EasyTrace.Activity.AsyncState  | True  | 100           | 115.259 μs | 2.1858 μs | 2.1467 μs | 1.10x faster |   0.02x |  4.6387 |       35891 |    9961 B |    8.31x less |

Benchmarks with issues:
  OtlpExportBenchmark.EasyTrace.Activity.ThreadLocal: DefaultJob [Async=True, ActivityCount=5]
  OtlpExportBenchmark.EasyTrace.Activity.ThreadLocal: DefaultJob [Async=True, ActivityCount=25]
  OtlpExportBenchmark.EasyTrace.Activity.ThreadLocal: DefaultJob [Async=True, ActivityCount=100]
