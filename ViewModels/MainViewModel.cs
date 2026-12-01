using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SortingComparison.Models;
using System;
using System.Linq;
using System.Threading;
using System.Windows;

namespace SortingComparison.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ArraySorter _sorter;
        private readonly SynchronizationContext _uiContext;
        private int[] _originalArray = Array.Empty<int>();
        private bool _hasGeneratedArray;
        private int _runningSorts;

        [ObservableProperty]
        private int arraySize = 1000;

        [ObservableProperty]
        private string originalArrayString = "Generate an array to begin.";

        [ObservableProperty]
        private string bubbleSortResult = "Bubble sort: not started";

        [ObservableProperty]
        private string quickSortResult = "Quick sort: not started";

        [ObservableProperty]
        private string insertionSortResult = "Insertion sort: not started";

        [ObservableProperty]
        private string totalComparisons = "Total comparisons: 0";

        [ObservableProperty]
        private string statusMessage = "Ready";

        public MainViewModel()
        {
            _sorter = new ArraySorter();

            // Capture the WPF UI synchronization context.
            _uiContext = SynchronizationContext.Current
                ?? new SynchronizationContext();

            _sorter.BubbleSortCompleted += OnBubbleSortCompleted;
            _sorter.QuickSortCompleted += OnQuickSortCompleted;
            _sorter.InsertionSortCompleted += OnInsertionSortCompleted;
        }

        public bool CanGenerate
        {
            get { return _runningSorts == 0; }
        }

        [RelayCommand]
        private void GenerateArray()
        {
            if (ArraySize < 1 || ArraySize > 100000)
            {
                StatusMessage = "Enter an array size between 1 and 100000.";
                return;
            }

            if (_runningSorts > 0)
            {
                StatusMessage = "Wait until the running sorts finish before generating a new array.";
                return;
            }

            // GenerateRandomArray returns a new, initialized array.
            int[] generated = _sorter.GenerateRandomArray(ArraySize);

            if (generated == null)
            {
                _hasGeneratedArray = false;
                _originalArray = Array.Empty<int>();
                OriginalArrayString = "Array generation failed.";
                StatusMessage = "Could not generate the array.";
                RefreshCommandStates();
                return;
            }

            _originalArray = generated;
            _hasGeneratedArray = true;

            OriginalArrayString =
                "Original array (first 20 values): " +
                string.Join(", ", _originalArray.Take(Math.Min(20, _originalArray.Length))) +
                (ArraySize > 20 ? ", ..." : "");

            BubbleSortResult = "Bubble sort: not started";
            QuickSortResult = "Quick sort: not started";
            InsertionSortResult = "Insertion sort: not started";

            _sorter.ResetTotalComparisons();
            TotalComparisons = "Total comparisons: 0";
            StatusMessage = "Array generated. Choose one or more sorting algorithms.";

            RefreshCommandStates();
        }

        [RelayCommand(CanExecute = nameof(CanSortBubble))]
        private void BubbleSort()
        {
            if (!_hasGeneratedArray || _runningSorts > 0 && BubbleSortResult == "Bubble sort: running...")
                return;

            BubbleSortResult = "Bubble sort: running...";
            _runningSorts++;
            OnPropertyChanged(nameof(CanGenerate));
            BubbleSortCommand.NotifyCanExecuteChanged();

            int[] data = (int[])_originalArray.Clone();

            var thread = new Thread(() => _sorter.BubbleSort(data));
            thread.IsBackground = true;
            thread.Start();
        }

        private bool CanSortBubble()
        {
            return _hasGeneratedArray && BubbleSortResult != "Bubble sort: running...";
        }

        [RelayCommand(CanExecute = nameof(CanSortQuick))]
        private void QuickSort()
        {
            if (!_hasGeneratedArray || QuickSortResult == "Quick sort: running...")
                return;

            QuickSortResult = "Quick sort: running...";
            _runningSorts++;
            OnPropertyChanged(nameof(CanGenerate));
            QuickSortCommand.NotifyCanExecuteChanged();

            int[] data = (int[])_originalArray.Clone();

            var thread = new Thread(() => _sorter.QuickSort(data));
            thread.IsBackground = true;
            thread.Start();
        }

        private bool CanSortQuick()
        {
            return _hasGeneratedArray && QuickSortResult != "Quick sort: running...";
        }

        [RelayCommand(CanExecute = nameof(CanSortInsertion))]
        private void InsertionSort()
        {
            if (!_hasGeneratedArray || InsertionSortResult == "Insertion sort: running...")
                return;

            InsertionSortResult = "Insertion sort: running...";
            _runningSorts++;
            OnPropertyChanged(nameof(CanGenerate));
            InsertionSortCommand.NotifyCanExecuteChanged();

            int[] data = (int[])_originalArray.Clone();

            var thread = new Thread(() => _sorter.InsertionSort(data));
            thread.IsBackground = true;
            thread.Start();
        }

        private bool CanSortInsertion()
        {
            return _hasGeneratedArray && InsertionSortResult != "Insertion sort: running...";
        }

        private void OnBubbleSortCompleted(int[] sortedArray, long comparisons, double elapsedMs)
        {
            _uiContext.Post(_ =>
            {
                BubbleSortResult =
                    "Bubble sort: " + FormatArray(sortedArray) +
                    " | Time: " + elapsedMs.ToString("F2") +
                    " ms | Comparisons: " + comparisons;

                FinishOneSort();
                BubbleSortCommand.NotifyCanExecuteChanged();
            }, null);
        }

        private void OnQuickSortCompleted(int[] sortedArray, long comparisons, double elapsedMs)
        {
            _uiContext.Post(_ =>
            {
                QuickSortResult =
                    "Quick sort: " + FormatArray(sortedArray) +
                    " | Time: " + elapsedMs.ToString("F2") +
                    " ms | Comparisons: " + comparisons;

                FinishOneSort();
                QuickSortCommand.NotifyCanExecuteChanged();
            }, null);
        }

        private void OnInsertionSortCompleted(int[] sortedArray, long comparisons, double elapsedMs)
        {
            _uiContext.Post(_ =>
            {
                InsertionSortResult =
                    "Insertion sort: " + FormatArray(sortedArray) +
                    " | Time: " + elapsedMs.ToString("F2") +
                    " ms | Comparisons: " + comparisons;

                FinishOneSort();
                InsertionSortCommand.NotifyCanExecuteChanged();
            }, null);
        }

        private void FinishOneSort()
        {
            if (_runningSorts > 0)
                _runningSorts--;

            TotalComparisons = "Total comparisons: " + _sorter.TotalComparisons;

            StatusMessage = _runningSorts == 0
                ? "All selected sorting operations completed."
                : _runningSorts + " sorting operation(s) still running.";

            OnPropertyChanged(nameof(CanGenerate));
            RefreshCommandStates();
        }

        private void RefreshCommandStates()
        {
            GenerateArrayCommand.NotifyCanExecuteChanged();
            BubbleSortCommand.NotifyCanExecuteChanged();
            QuickSortCommand.NotifyCanExecuteChanged();
            InsertionSortCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(CanGenerate));
        }

        private string FormatArray(int[] array)
        {
            if (array == null || array.Length == 0)
                return "(empty array)";

            if (array.Length <= 10)
                return string.Join(", ", array);

            return string.Join(", ", array.Take(5)) + ", ...";
        }
    }
}
