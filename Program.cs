using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
public class Graph
{
    public enum enGraphDirectionType {Undirected = 0,
        Directed = 1
    }


    private Dictionary<string, List<Tuple<string, int>>> _adjacencyList;

    private Dictionary<string, int> _vertexDictionary;

    private int _numberOfVertices;

    private enGraphDirectionType _graphDirectionType= enGraphDirectionType.Undirected;

    public Graph(List<string>vertices,enGraphDirectionType GraphDirectionType)
    {
        _graphDirectionType = GraphDirectionType;
        _numberOfVertices = vertices.Count;
        _adjacencyList = new Dictionary<string, List<Tuple<string, int>>>();
        _vertexDictionary = new Dictionary<string, int>();

        for (int i = 0; i < _numberOfVertices; i++)
        {
            _vertexDictionary[vertices[i]] = i;
            _adjacencyList[vertices[i]] = new List<Tuple<string, int>>();
        }

    }

    public void AddEdge(string source, string destination, int weight = 1)
    {
       if(_vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
        {
            _adjacencyList[source].Add(new Tuple<string, int>(destination, weight));

            if (_graphDirectionType == enGraphDirectionType.Undirected)
            {
                _adjacencyList[destination].Add(new Tuple<string, int>(source, weight));
            }
        }
        else
        {
            throw new ArgumentException("One or both vertices do not exist in the graph.");
        }
    }

    public void RemoveEdge(string source, string destination)
    {
        if (_vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
        {
            _adjacencyList[source].RemoveAll(edge=>edge.Item1 == destination);

            if (_graphDirectionType == enGraphDirectionType.Undirected)
            {
                _adjacencyList[destination].RemoveAll(edge => edge.Item1 == source);
            }
        }
        else
        {
            throw new ArgumentException("One or both vertices do not exist in the graph.");
        }
    }
    public void DisplayGraph(string message)
    {
        Console.WriteLine(message);

        foreach(var vertex in _adjacencyList)
        {
            Console.Write(vertex.Key + " -> ");
            foreach (var edge in vertex.Value)
            {
                Console.Write($"({edge.Item1}, {edge.Item2}) ");
            }
            Console.WriteLine();
        }
    }
    public bool IsEdge(string sourse,string destination)
    {
        if (_vertexDictionary.ContainsKey(sourse) && _vertexDictionary.ContainsKey(destination))
        {
            return _adjacencyList[sourse].Exists(edge => edge.Item1 == destination);          
        }
        return false;
    }
    public int GetInDegree(string vertex)
    {
        int InDegree = 0;

        if (_vertexDictionary.ContainsKey(vertex))
        {
            foreach (var source in _adjacencyList)
            {
                foreach (var edge in source.Value)
                {
                    if (edge.Item1 == vertex)
                    {
                        InDegree++;
                    }
                }
            }

        }
       return InDegree; 

    }
    public int GetOutDegree(string vertex)
    {
        if (_vertexDictionary.ContainsKey(vertex))
        {
            return _adjacencyList[vertex].Count;
        }
        throw new ArgumentException("Vertex does not exist in the graph.");
    }
    public static void Main(string[] args)
    {
        List<string> vertices = new List<string> { "A", "B", "C", "D", "E" };


        Graph graph1 = new Graph(vertices, enGraphDirectionType.Undirected);

        graph1.AddEdge("A", "B", 1);
        graph1.AddEdge("A", "C", 1);
        graph1.AddEdge("B", "D", 1);
        graph1.AddEdge("C", "D", 1);
        graph1.AddEdge("B", "E", 1);
        graph1.AddEdge("D", "E", 1);



        graph1.DisplayGraph("Adjacency Matrix for Example1 (Undirected Graph):");

        Console.WriteLine("\n------------------------------\n");

        Graph graph2 = new Graph(vertices, enGraphDirectionType.Directed);

        graph2.AddEdge("A", "A", 1);
        graph2.AddEdge("A", "B", 1);
        graph2.AddEdge("A", "C", 1);
        graph2.AddEdge("B", "E", 1);
        graph2.AddEdge("D", "B", 1);
        graph2.AddEdge("D", "C", 1);
        graph2.AddEdge("D", "E", 1);

        graph2.DisplayGraph("Adjacency Matrix for Example2 (Directed Graph):");


        Console.WriteLine("\nInDegree of vertex D: " + graph2.GetInDegree("D"));

        Console.WriteLine("\nOutDegree of vertex D: " + graph2.GetOutDegree("D"));

        Console.WriteLine("\n------------------------------\n");

        Graph graph3 = new Graph(vertices, enGraphDirectionType.Undirected);

        graph3.AddEdge("A", "B", 5);
        graph3.AddEdge("A", "C", 3);
        graph3.AddEdge("B", "D", 12);
        graph3.AddEdge("C", "D", 10);
        graph3.AddEdge("B", "E", 2);
        graph3.AddEdge("D", "E", 7);

        graph3.DisplayGraph("Adjacency Matrix for Example3 (Weighted Graph):");


        Console.WriteLine("\nIs there an edge between A and B in Graph3? " + graph3.IsEdge("A", "B"));


        Console.WriteLine("\nIs there an edge between B and C in Graph3? " + graph3.IsEdge("B", "C"));


        Console.WriteLine("\nIs there an edge between E and D in Graph3? " + graph3.IsEdge("E", "D"));

        Console.WriteLine("\nIs there an edge between A and A in Graph3? " + graph3.IsEdge("A", "A"));


        Console.WriteLine("\nInDegree of vertex A: " + graph3.GetInDegree("A"));

        Console.WriteLine("\nOutDegree of vertex A: " + graph3.GetOutDegree("A"));

        Console.WriteLine("\n------------------------------\n");


        Console.WriteLine("\nRemoveing Edge between E and D:");
        graph3.RemoveEdge("E", "D");

        graph3.DisplayGraph("After Removeing Edge between E and D:");


        Console.WriteLine("\nIs there an edge between E and D in Graph3? " + graph3.IsEdge("E", "D"));


        Console.ReadKey();

    }

}