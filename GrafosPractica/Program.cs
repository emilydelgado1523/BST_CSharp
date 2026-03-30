using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Seleccione el grafo:");
        Console.WriteLine("1. Grafo 1");
        Console.WriteLine("2. Grafo 2");
        string opcion = Console.ReadLine();

        string archivo = opcion == "2" ? "graph2.txt" : "graph1.txt";

        var graph = new Dictionary<string, List<string>>();
        var stopwatch = Stopwatch.StartNew();

        string[] lines = File.ReadAllLines(archivo);

        foreach (var line in lines)
        {
            var parts = line.Split('-');
            string from = parts[0];
            string to = parts[1];

            if (!graph.ContainsKey(from))
                graph[from] = new List<string>();

            if (!graph.ContainsKey(to))
                graph[to] = new List<string>();

            graph[from].Add(to);
            graph[to].Add(from);
        }

        stopwatch.Stop();

        Console.WriteLine("\n=== REPORTE DEL GRAFO ===\n");

        Console.WriteLine("Lista de adyacencia:");
        foreach (var node in graph)
        {
            Console.Write(node.Key + ": ");
            Console.WriteLine(string.Join(", ", node.Value));
        }

        Console.WriteLine("\nNúmero de nodos: " + graph.Count);

        int edges = 0;
        foreach (var node in graph)
        {
            edges += node.Value.Count;
        }

        Console.WriteLine("Número de aristas: " + edges / 2);

        Console.WriteLine("Tiempo de ejecución: " + stopwatch.ElapsedMilliseconds + " ms");
    }
}