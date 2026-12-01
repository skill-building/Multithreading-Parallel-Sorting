# SortingComparison — Laboratory Work No. 6

WPF application demonstrating parallel sorting using:
- Bubble Sort
- Quick Sort
- Insertion Sort
- One background `Thread` per algorithm
- `lock` for the shared comparison counter
- `SynchronizationContext` for UI updates
- MVVM with CommunityToolkit.Mvvm source generators

## Requirements
- Visual Studio 2019/2022 with .NET desktop development workload
- .NET Framework 4.8 Developer Pack
- NuGet package restore enabled

## Run
1. Open `SortingComparison.sln`.
2. Restore NuGet packages when prompted.
3. Build the solution.
4. Press F5.

Enter an array size (for example, 10000), click Generate array, then start one or more sorting algorithms. The algorithms work on separate copies of the generated array so they can run concurrently without corrupting one another.

The result labels show a shortened view of the sorted array, elapsed milliseconds, and comparisons. The shared total counter is protected by `lock`.
