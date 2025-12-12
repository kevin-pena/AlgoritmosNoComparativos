using System;
using System.Collections.Generic;

namespace AlgoritmosNoComparativos
{
    public static class BucketSort
    {
        // Métricas de diseño
        public static long SwapCount = 0;
        public static long ComparisonCount = 0;

        private static Random _rand = new Random();

        public static int[] DefaultArray() => new int[] { 4, 2, 3, 5, 5, 7, 1 };

        public static int[] GenerateRandomArray()
        {
            int size = _rand.Next(5, 10);
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = _rand.Next(0, 10);
            return arr;
        }

        public static void Sort(int[] array)
        {
            if (array == null || array.Length == 0) return;

            int max = array[0];
            foreach (var num in array)
            {
                ComparisonCount++; // Comparación para buscar el máximo
                if (num > max) max = num;
            }

            List<int>[] buckets = new List<int>[max + 1];
            for (int i = 0; i <= max; i++)
                buckets[i] = new List<int>();

            foreach (int num in array)
            {
                buckets[num].Add(num);
                SwapCount++; // Movimiento al bucket
            }

            int idx = 0;
            foreach (var bucket in buckets)
            {
                foreach (int num in bucket)
                {
                    array[idx++] = num;
                    SwapCount++; // Movimiento de regreso al array original
                }
            }
        }
    }
}