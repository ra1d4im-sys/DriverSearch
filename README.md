Выполнил Зарипов Радим Глюсович гр. 8241117

Программа для поиска ближайших водителей.

Структура файлов:
DriverSearch/
├── .gitignore
├── README.md
├── DriverSearch.sln
│
├── DriverSearch/
│   ├── DriverSearch.csproj
│   ├── Program.cs
│   │
│   ├── Models/
│   │   ├── Driver.cs
│   │   └── SearchResult.cs
│   │
│   └── Algorithms/
│       ├── IDriverSearchAlgorithm.cs
│       ├── FullScanAlgorithm.cs
│       ├── PriorityQueueAlgorithm.cs
│       └── GridBasedAlgorithm.cs
│
├── DriverSearch.Tests/
│   ├── DriverSearch.Tests.csproj
│   └── SearchAlgorithmTests.cs
│
└── DriverSearch.Benchmarks/
    ├── DriverSearch.Benchmarks.csproj
    └── SearchAlgorithmBenchmarks.cs

Выводы:
1. Grid Based алгоритм показывает наилучшую производительность при большом количестве водителей
2. Priority Queue эффективнее полного перебора при поиске малого количества ближайших
3. Full Scan прост в реализации, но неэффективен при масштабировании

Скриншот Benchmark:
![Бенчмарк](Benchmark.png)

Приколы