using System;

namespace AlgoritmosNoComparativos
{
    public static class CountSort
    {
        // Agregamos las métricas para seguir el diseño de la clase Order
        public static long SwapCount = 0;
        public static long ComparisonCount = 0;

        private const int RangeSize = 10;
        private static Random _rand = new Random();

        public static int[] DefaultArray() => new int[] { 1, 4, 1, 2, 7, 5, 2 };

        public static int[] GenerateRandomArray()
        {
            int[] arr = new int[10];
            for (int i = 0; i < arr.Length; i++)
                arr[i] = _rand.Next(0, RangeSize);
            return arr;
        }

        public static int[] Sort(int[] arr)
        {
            // Reiniciamos contadores al iniciar (opcional, si no lo haces en el Main)
            // SwapCount = 0; 
            // ComparisonCount = 0;

            int[] output = new int[arr.Length];
            int[] count = new int[RangeSize];

            // Conteo de ocurrencias
            foreach (int num in arr)
            {
                count[num]++;
                ComparisonCount++; // Contamos la iteración como una operación de lectura/comparación
            }

            // Acumulación
            for (int i = 1; i < RangeSize; i++)
            {
                count[i] += count[i - 1];
                ComparisonCount++;
            }

            // Construcción del array de salida
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                output[count[arr[i]] - 1] = arr[i];
                count[arr[i]]--;
                SwapCount++; // Consideramos la asignación al array final como un "movimiento"
            }

            return output;
        }
    }
}