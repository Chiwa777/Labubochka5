using System;
using System.Collections.Generic;

class GraphProgram
{
    static void Main()
    {
        Console.WriteLine("=== Анализ неориентированного графа ===");

        int[,] adjacencyMatrix = GenerateAdjacencyMatrix();

        Console.WriteLine("\n1. Матрица смежности графа:");
        PrintAdjacencyMatrix(adjacencyMatrix);

        Console.WriteLine("\n1.1. Размер графа (по матрице смежности):");
        int graphSizeFromAdjacency = GetGraphSizeFromAdjacency(adjacencyMatrix);
        Console.WriteLine($"Количество вершин: {adjacencyMatrix.GetLength(0)}");
        Console.WriteLine($"Количество ребер: {graphSizeFromAdjacency}");

        Console.WriteLine("\n1.2. Специальные вершины (по матрице смежности):");
        FindSpecialVerticesFromAdjacency(adjacencyMatrix);

        int[,] incidenceMatrix = CreateIncidenceMatrix(adjacencyMatrix);

        Console.WriteLine("\n2. Матрица инцидентности графа:");
        PrintIncidenceMatrix(incidenceMatrix);

        Console.WriteLine("\n2.1. Размер графа (по матрице инцидентности):");
        int graphSizeFromIncidence = GetGraphSizeFromIncidence(incidenceMatrix);
        Console.WriteLine($"Количество вершин: {incidenceMatrix.GetLength(0)}");
        Console.WriteLine($"Количество ребер: {graphSizeFromIncidence}");

        Console.WriteLine("\n2.2. Специальные вершины (по матрице инцидентности):");
        FindSpecialVerticesFromIncidence(incidenceMatrix);

        Console.WriteLine("\n=== Сравнение результатов ===");
        Console.WriteLine($"Количество ребер (матрица смежности): {graphSizeFromAdjacency}");
        Console.WriteLine($"Количество ребер (матрица инцидентности): {graphSizeFromIncidence}");
        Console.WriteLine($"Результаты {(graphSizeFromAdjacency == graphSizeFromIncidence ? "совпадают" : "не совпадают")}");
    }

    static int[,] GenerateAdjacencyMatrix()
    {
        Console.Write("Введите количество вершин графа: ");
        int vertices = Convert.ToInt32(Console.ReadLine());

        Random rand = new Random();
        int[,] matrix = new int[vertices, vertices];

        for (int i = 0; i < vertices; i++)
        {
            for (int j = 0; j < vertices; j++)
            {
                if (i == j)
                {
                    int hasLoop = rand.Next(0, 2);
                    matrix[i, j] = hasLoop;
                }
                else if (i < j)
                {
                    int hasEdge = rand.Next(0, 2);
                    matrix[i, j] = hasEdge;
                    matrix[j, i] = hasEdge;
                }
            }
        }

        return matrix;
    }

    static int[,] CreateIncidenceMatrix(int[,] adjacencyMatrix)
    {
        int vertices = adjacencyMatrix.GetLength(0);
        int edgesCount = GetGraphSizeFromAdjacency(adjacencyMatrix);
        int[,] incidenceMatrix = new int[vertices, edgesCount];

        int currentEdge = 0;

        for (int i = 0; i < vertices; i++)
        {
            for (int j = i; j < vertices; j++)
            {
                if (adjacencyMatrix[i, j] == 1)
                {
                    if (i == j)
                    {
                        incidenceMatrix[i, currentEdge] = 2;
                    }
                    else
                    {
                        incidenceMatrix[i, currentEdge] = 1;
                        incidenceMatrix[j, currentEdge] = 1;
                    }
                    currentEdge++;
                }
            }
        }

        return incidenceMatrix;
    }

    static void PrintAdjacencyMatrix(int[,] matrix)
    {
        int n = matrix.GetLength(0);

        Console.Write("   ");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"V{i} ");
        }
        Console.WriteLine();

        for (int i = 0; i < n; i++)
        {
            Console.Write($"V{i} ");
            for (int j = 0; j < n; j++)
            {
                Console.Write($" {matrix[i, j]} ");
            }
            Console.WriteLine();
        }
    }

    static void PrintIncidenceMatrix(int[,] matrix)
    {
        int vertices = matrix.GetLength(0);
        int edges = matrix.GetLength(1);

        Console.Write("   ");
        for (int j = 0; j < edges; j++)
        {
            Console.Write($"E{j} ");
        }
        Console.WriteLine();

        for (int i = 0; i < vertices; i++)
        {
            Console.Write($"V{i} ");
            for (int j = 0; j < edges; j++)
            {
                Console.Write($" {matrix[i, j]} ");
            }
            Console.WriteLine();
        }
    }

    static int GetGraphSizeFromAdjacency(int[,] matrix)
    {
        int edges = 0;
        int n = matrix.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = i; j < n; j++)
            {
                if (matrix[i, j] == 1)
                {
                    edges++;
                }
            }
        }

        return edges;
    }

    static int GetGraphSizeFromIncidence(int[,] incidenceMatrix)
    {
        return incidenceMatrix.GetLength(1);
    }

    static void FindSpecialVerticesFromAdjacency(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        List<int> isolated = new List<int>();
        List<int> pendant = new List<int>();
        List<int> dominant = new List<int>();

        for (int i = 0; i < n; i++)
        {
            int degree = 0;

            for (int j = 0; j < n; j++)
            {
                if (matrix[i, j] == 1)
                {
                    if (i == j)
                        degree += 2;
                    else
                        degree++;
                }
            }

            ClassifyVertex(i, degree, n, isolated, pendant, dominant);
        }

        PrintSpecialVertices(isolated, pendant, dominant);
        PrintVertexDegrees(matrix, "матрица смежности");
    }

    static void FindSpecialVerticesFromIncidence(int[,] incidenceMatrix)
    {
        int vertices = incidenceMatrix.GetLength(0);
        List<int> isolated = new List<int>();
        List<int> pendant = new List<int>();
        List<int> dominant = new List<int>();

        for (int i = 0; i < vertices; i++)
        {
            int degree = 0;

            for (int j = 0; j < incidenceMatrix.GetLength(1); j++)
            {
                if (incidenceMatrix[i, j] == 2)
                    degree += 2;
                else if (incidenceMatrix[i, j] == 1)
                    degree++;
            }

            ClassifyVertex(i, degree, vertices, isolated, pendant, dominant);
        }

        PrintSpecialVertices(isolated, pendant, dominant);
        PrintVertexDegreesFromIncidence(incidenceMatrix, "матрица инцидентности");
    }

    static void ClassifyVertex(int vertex, int degree, int totalVertices,
                              List<int> isolated, List<int> pendant, List<int> dominant)
    {
        if (degree == 0)
        {
            isolated.Add(vertex);
        }
        else if (degree == 1)
        {
            pendant.Add(vertex);
        }
        else if (degree == totalVertices - 1)
        {
            dominant.Add(vertex);
        }
    }

    static void PrintSpecialVertices(List<int> isolated, List<int> pendant, List<int> dominant)
    {
        Console.WriteLine($"Изолированные вершины (степень 0): {FormatList(isolated)}");
        Console.WriteLine($"Концевые вершины (степень 1): {FormatList(pendant)}");
        Console.WriteLine($"Доминирующие вершины (степень n-1): {FormatList(dominant)}");
    }

    static void PrintVertexDegrees(int[,] matrix, string matrixType)
    {
        int n = matrix.GetLength(0);
        Console.WriteLine($"\nСтепени вершин ({matrixType}):");
        for (int i = 0; i < n; i++)
        {
            int degree = 0;
            for (int j = 0; j < n; j++)
            {
                if (matrix[i, j] == 1)
                {
                    if (i == j)
                        degree += 2;
                    else
                        degree++;
                }
            }
            Console.WriteLine($"Вершина V{i}: степень {degree}");
        }
    }

    static void PrintVertexDegreesFromIncidence(int[,] incidenceMatrix, string matrixType)
    {
        int vertices = incidenceMatrix.GetLength(0);
        Console.WriteLine($"\nСтепени вершин ({matrixType}):");
        for (int i = 0; i < vertices; i++)
        {
            int degree = 0;
            for (int j = 0; j < incidenceMatrix.GetLength(1); j++)
            {
                if (incidenceMatrix[i, j] == 2)
                    degree += 2;
                else if (incidenceMatrix[i, j] == 1)
                    degree++;
            }
            Console.WriteLine($"Вершина V{i}: степень {degree}");
        }
    }

    static string FormatList(List<int> vertices)
    {
        if (vertices.Count == 0) return "нет";

        List<string> result = new List<string>();
        foreach (int v in vertices)
        {
            result.Add($"V{v}");
        }
        return string.Join(", ", result);
    }
}