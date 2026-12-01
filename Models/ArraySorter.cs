using System;
using System.Diagnostics;

namespace SortingComparison.Models
{
    public class ArraySorter
    {
        private long _totalComparisons;
        private readonly object _locker = new object();

        public delegate void SortCompletedHandler(int[] sortedArray, long comparisons, double elapsedMilliseconds);

        public event SortCompletedHandler BubbleSortCompleted;
        public event SortCompletedHandler QuickSortCompleted;
        public event SortCompletedHandler InsertionSortCompleted;

        public long TotalComparisons
        {
            get
            {
                lock (_locker) return _totalComparisons;
            }
        }

        public void ResetTotalComparisons()
        {
            lock (_locker) _totalComparisons = 0;
        }

        public int[] GenerateRandomArray(int size)
        {
            var random = new Random();
            var array = new int[size];
            for (int i = 0; i < size; i++)
                array[i] = random.Next(1000);
            return array;
        }

        private int[] CopyArray(int[] source)
        {
            var copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }

        public void BubbleSort(int[] originalArray)
        {
            int[] array = CopyArray(originalArray);
            long comparisons = 0;
            Stopwatch watch = Stopwatch.StartNew();

            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    comparisons++;
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }

            watch.Stop();
            lock (_locker) _totalComparisons += comparisons;
            var handler = BubbleSortCompleted;
            if (handler != null) handler(array, comparisons, watch.Elapsed.TotalMilliseconds);
        }

        public void QuickSort(int[] originalArray)
        {
            int[] array = CopyArray(originalArray);
            long comparisons = 0;
            Stopwatch watch = Stopwatch.StartNew();

            QuickSortRecursive(array, 0, array.Length - 1, ref comparisons);

            watch.Stop();
            lock (_locker) _totalComparisons += comparisons;
            var handler = QuickSortCompleted;
            if (handler != null) handler(array, comparisons, watch.Elapsed.TotalMilliseconds);
        }

        private void QuickSortRecursive(int[] array, int left, int right, ref long comparisons)
        {
            if (left < right)
            {
                int pivotIndex = Partition(array, left, right, ref comparisons);
                QuickSortRecursive(array, left, pivotIndex - 1, ref comparisons);
                QuickSortRecursive(array, pivotIndex + 1, right, ref comparisons);
            }
        }

        private int Partition(int[] array, int left, int right, ref long comparisons)
        {
            int pivot = array[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                comparisons++;
                if (array[j] < pivot)
                {
                    i++;
                    int temp = array[i];
                    array[i] = array[j];
                    array[j] = temp;
                }
            }

            int swap = array[i + 1];
            array[i + 1] = array[right];
            array[right] = swap;
            return i + 1;
        }

        public void InsertionSort(int[] originalArray)
        {
            int[] array = CopyArray(originalArray);
            long comparisons = 0;
            Stopwatch watch = Stopwatch.StartNew();

            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= 0)
                {
                    comparisons++;
                    if (array[j] > key)
                    {
                        array[j + 1] = array[j];
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }

                array[j + 1] = key;
            }

            watch.Stop();
            lock (_locker) _totalComparisons += comparisons;
            var handler = InsertionSortCompleted;
            if (handler != null) handler(array, comparisons, watch.Elapsed.TotalMilliseconds);
        }
    }
}
