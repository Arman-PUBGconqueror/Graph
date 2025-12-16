using System;
using System.Collections.Generic;

class Graph
{
    protected Dictionary<string, List<string>> adjList = new();

    public void AddVertex(string vertex)
    {
        if (!adjList.ContainsKey(vertex))
            adjList[vertex] = new List<string>();
    }

    public virtual void AddEdge(string v1, string v2)
    {
        if (adjList.ContainsKey(v1) && adjList.ContainsKey(v2) && !adjList[v1].Contains(v2))
            adjList[v1].Add(v2);
    }

    public virtual void RemoveEdge(string v1, string v2)
    {
        if (adjList.ContainsKey(v1))
            adjList[v1].Remove(v2);
    }

    public void RemoveVertex(string vertex)
    {
        if (!adjList.ContainsKey(vertex)) return;
        adjList.Remove(vertex);
        foreach (var kvp in adjList.Values)
            kvp.Remove(vertex);
    }

    public void PrintGraph()
    {
        Console.WriteLine("Graph adjacency list:");
        foreach (var vertex in adjList)
        {
            Console.Write(vertex.Key + " -> ");
            Console.WriteLine(string.Join(", ", vertex.Value));
        }
    }

    public void RemoveEdge()
    {
        adjList.Clear();
    }
}

class UndirectedGraph : Graph
{
    public override void AddEdge(string v1, string v2)
    {
        base.AddEdge(v1, v2);
        if (adjList.ContainsKey(v2) && !adjList[v2].Contains(v1))
            adjList[v2].Add(v1);
    }

    public override void RemoveEdge(string v1, string v2)
    {
        base.RemoveEdge(v1, v2);
        if (adjList.ContainsKey(v2))
            adjList[v2].Remove(v1);
    }
}

class Program
{
    static void Main()
    {
        string? type;
        do
        {
            Console.Write("Do you want a directed or undirected graph? (d/u): ");
            type = Console.ReadLine()?.Trim().ToLower();

            if (type != "d" && type != "u")
                Console.WriteLine("Invalid input. Please enter 'd' or 'u'.");
        } 
        while (type != "d" && type != "u");

        Graph g = (type == "u") ? new UndirectedGraph() : new Graph();

        Console.WriteLine("Graph editor ready.");
        Console.WriteLine("Commands: addv X, adde X Y, rmv X, rme X Y, print, clear, exit");

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;

            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var cmd = parts[0].ToLower();

            if (cmd == "exit") break;
            else if (cmd == "addv" && parts.Length == 2) g.AddVertex(parts[1]);
            else if (cmd == "adde" && parts.Length == 3) g.AddEdge(parts[1], parts[2]);
            else if (cmd == "rmv" && parts.Length == 2) g.RemoveVertex(parts[1]);
            else if (cmd == "rme" && parts.Length == 3) g.RemoveEdge(parts[1], parts[2]);
            else if (cmd == "print") g.PrintGraph();
            else if (cmd == "clear") g.RemoveEdge();
            else Console.WriteLine("Invalid command.");
        }
    }
}
