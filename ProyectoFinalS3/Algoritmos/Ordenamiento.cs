using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalS3.Algoritmos
{
    internal class Ordenamiento
    {
        private const int UmbralInsercion = 16;

        public static void QuickSort<T>(T[] arreglo, Comparison<T> comparador)
        {
            if (arreglo == null)
                throw new ArgumentNullException(nameof(arreglo));
            if (comparador == null)
                throw new ArgumentNullException(nameof(comparador));

            QuickSortRango(arreglo, 0, arreglo.Length - 1, comparador);
        }

        private static void QuickSortRango<T>(T[] a, int bajo, int alto, Comparison<T> comparador)
        {
            while (alto - bajo >= UmbralInsercion)
            {
                int medio = bajo + (alto - bajo) / 2;
                T pivote = MedianaDeTres(a[bajo], a[medio], a[alto], comparador);

                int i = bajo;
                int j = alto;
                while (i <= j)
                {
                    while (comparador(a[i], pivote) < 0)
                        i++;
                    while (comparador(a[j], pivote) > 0)
                        j--;
                    if (i <= j)
                    {
                        Intercambiar(a, i, j);
                        i++;
                        j--;
                    }
                }

                // se recurre en la mitad más corta y se itera sobre la otra para acotar la pila
                if (j - bajo < alto - i)
                {
                    QuickSortRango(a, bajo, j, comparador);
                    bajo = i;
                }
                else
                {
                    QuickSortRango(a, i, alto, comparador);
                    alto = j;
                }
            }

            InsercionEnRango(a, bajo, alto, comparador);
        }

        private static T MedianaDeTres<T>(T x, T y, T z, Comparison<T> comparador)
        {
            if (comparador(x, y) < 0)
            {
                if (comparador(y, z) < 0)
                    return y;
                return comparador(x, z) < 0 ? z : x;
            }

            if (comparador(x, z) < 0)
                return x;
            return comparador(y, z) < 0 ? z : y;
        }

        public static void MergeSort<T>(T[] arreglo, Comparison<T> comparador)
        {
            if (arreglo == null)
                throw new ArgumentNullException(nameof(arreglo));
            if (comparador == null)
                throw new ArgumentNullException(nameof(comparador));
            if (arreglo.Length < 2)
                return;

            var auxiliar = new T[arreglo.Length];
            MergeSortRango(arreglo, auxiliar, 0, arreglo.Length - 1, comparador);
        }

        private static void MergeSortRango<T>(T[] a, T[] auxiliar, int bajo, int alto, Comparison<T> comparador)
        {
            if (bajo >= alto)
                return;

            int medio = bajo + (alto - bajo) / 2;
            MergeSortRango(a, auxiliar, bajo, medio, comparador);
            MergeSortRango(a, auxiliar, medio + 1, alto, comparador);

            int i = bajo;
            int j = medio + 1;
            int k = bajo;
            while (i <= medio && j <= alto)
            {
                if (comparador(a[j], a[i]) < 0)
                    auxiliar[k++] = a[j++];
                else
                    auxiliar[k++] = a[i++];
            }
            while (i <= medio)
                auxiliar[k++] = a[i++];
            while (j <= alto)
                auxiliar[k++] = a[j++];

            Array.Copy(auxiliar, bajo, a, bajo, alto - bajo + 1);
        }

        public static void InsertionSort<T>(T[] arreglo, Comparison<T> comparador)
        {
            if (arreglo == null)
                throw new ArgumentNullException(nameof(arreglo));
            if (comparador == null)
                throw new ArgumentNullException(nameof(comparador));

            InsercionEnRango(arreglo, 0, arreglo.Length - 1, comparador);
        }

        private static void InsercionEnRango<T>(T[] a, int bajo, int alto, Comparison<T> comparador)
        {
            for (int i = bajo + 1; i <= alto; i++)
            {
                T clave = a[i];
                int j = i - 1;
                while (j >= bajo && comparador(a[j], clave) > 0)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = clave;
            }
        }

        private static void Intercambiar<T>(T[] a, int i, int j)
        {
            T auxiliar = a[i];
            a[i] = a[j];
            a[j] = auxiliar;
        }
    }

}
