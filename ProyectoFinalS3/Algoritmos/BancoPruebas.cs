using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ProyectoFinalS3.Algoritmos
{
    public class MedicionOrdenamiento
    {
        public string Algoritmo { get; set; }
        public int N { get; set; }
        public double TiempoMs { get; set; }
        public double CpuMs { get; set; }
        public string Complejidad { get; set; }
    }

    public class MedicionBusqueda
    {
        public string Estructura { get; set; }
        public int N { get; set; }
        public int Busquedas { get; set; }
        public double TiempoTotalMs { get; set; }
        public double MicrosPorBusqueda { get; set; }
        public double ComparacionesPromedio { get; set; }
        public string Complejidad { get; set; }
    }

    internal class BancoPruebas
    {
        public const string NombreQuick = "QuickSort";
        public const string NombreMerge = "MergeSort";
        public const string NombreInsercion = "Inserción";

        public static int[] GenerarAleatorios(int cantidad, int semilla)
        {
            var azar = new Random(semilla);
            var datos = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
                datos[i] = azar.Next();
            return datos;
        }

        public static List<MedicionOrdenamiento> EjecutarOrdenamientos(
            int[] tamanos, bool quick, bool merge, bool insercion, IProgress<string> progreso)
        {
            var resultados = new List<MedicionOrdenamiento>();
            foreach (int tamano in tamanos)
            {
                int[] original = GenerarAleatorios(tamano, 12345 + tamano);

                if (quick)
                    resultados.Add(Medir(NombreQuick, "O(n log n) promedio, O(n²) peor caso", original,
                        a => Ordenamiento.QuickSort(a, (x, y) => x.CompareTo(y)), progreso));
                if (merge)
                    resultados.Add(Medir(NombreMerge, "O(n log n)", original,
                        a => Ordenamiento.MergeSort(a, (x, y) => x.CompareTo(y)), progreso));
                if (insercion)
                    resultados.Add(Medir(NombreInsercion, "O(n²)", original,
                        a => Ordenamiento.InsertionSort(a, (x, y) => x.CompareTo(y)), progreso));
            }
            return resultados;

        }

        private static MedicionOrdenamiento Medir(
           string nombre, string complejidad, int[] original, Action<int[]> ordenar, IProgress<string> progreso)
        {
            if (progreso != null)
                progreso.Report("Ordenando " + original.Length.ToString("N0") + " elementos con " + nombre + "...");

            int[] copia = (int[])original.Clone();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            TimeSpan cpuInicial = TiempoCpu();
            Stopwatch reloj = Stopwatch.StartNew();
            ordenar(copia);
            reloj.Stop();
            TimeSpan cpuFinal = TiempoCpu();

            if (!EstaOrdenado(copia))
                throw new InvalidOperationException("El algoritmo " + nombre + " no dejó el arreglo ordenado.");

            return new MedicionOrdenamiento
            {
                Algoritmo = nombre,
                N = original.Length,
                TiempoMs = reloj.Elapsed.TotalMilliseconds,
                CpuMs = (cpuFinal - cpuInicial).TotalMilliseconds,
                Complejidad = complejidad
            };

        }

        private static TimeSpan TiempoCpu()
        {
            using (Process proceso = Process.GetCurrentProcess())
            {
                return proceso.TotalProcessorTime;
            }
        }

        private static bool EstaOrdenado(int[] datos)
        {
            for (int i = 1; i < datos.Length; i++)
            {
                if (datos[i - 1] > datos[i])
                    return false;
            }
            return true;
        }

        public static List<MedicionBusqueda> CompararBusquedas(int n, int busquedas, out int alturaArbol)
        {
            var azar = new Random(2024);

            // claves únicas barajadas para que el ABB no degenere en una lista
            var claves = new int[n];
            for (int i = 0; i < n; i++)
                claves[i] = 100000 + i * 3;
            for (int i = n - 1; i > 0; i--)
            {
                int j = azar.Next(i + 1);
                int auxiliar = claves[i];
                claves[i] = claves[j];
                claves[j] = auxiliar;
            }

            var arbol = new ArbolBinarioBusqueda<int>();
            var tabla = new TablaHash<int>();
            for (int i = 0; i < n; i++)
            {
                arbol.Insertar(claves[i], i);
                tabla.Insertar(claves[i], i);
            }
            alturaArbol = arbol.Altura();

            var consultas = new int[busquedas];
            for (int i = 0; i < busquedas; i++)
                consultas[i] = claves[azar.Next(n)];

            var resultados = new List<MedicionBusqueda>();

            long comparacionesSecuencial = 0;
            Stopwatch reloj = Stopwatch.StartNew();
            for (int q = 0; q < busquedas; q++)
            {
                for (int i = 0; i < n; i++)
                {
                    comparacionesSecuencial++;
                    if (claves[i] == consultas[q])
                        break;
                }
            }
            reloj.Stop();
            resultados.Add(Crear("Búsqueda secuencial", n, busquedas, reloj, comparacionesSecuencial, "O(n)"));

            long comparacionesArbol = 0;
            reloj = Stopwatch.StartNew();
            for (int q = 0; q < busquedas; q++)
            {
                int valor;
                int pasos;
                arbol.TryBuscar(consultas[q], out valor, out pasos);
                comparacionesArbol += pasos;
            }
            reloj.Stop();
            resultados.Add(Crear("Árbol binario de búsqueda", n, busquedas, reloj, comparacionesArbol, "O(log n) promedio"));

            long comparacionesHash = 0;
            reloj = Stopwatch.StartNew();
            for (int q = 0; q < busquedas; q++)
            {
                int valor;
                int pasos;
                tabla.TryBuscar(consultas[q], out valor, out pasos);
                comparacionesHash += pasos;
            }
            reloj.Stop();
            resultados.Add(Crear("Tabla hash (encadenamiento)", n, busquedas, reloj, comparacionesHash, "O(1) promedio"));

            return resultados;
        }

        private static MedicionBusqueda Crear(string estructura, int n, int busquedas, Stopwatch reloj, long comparaciones, string complejidad)
        {
            double milisegundos = reloj.Elapsed.TotalMilliseconds;
            return new MedicionBusqueda
            {
                Estructura = estructura,
                N = n,
                Busquedas = busquedas,
                TiempoTotalMs = milisegundos,
                MicrosPorBusqueda = milisegundos * 1000.0 / busquedas,
                ComparacionesPromedio = (double)comparaciones / busquedas,
                Complejidad = complejidad
            };
        }

    }
}
