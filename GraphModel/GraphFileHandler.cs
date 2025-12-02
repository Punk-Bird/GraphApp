using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace GraphApp.GraphModel
{
    public static class GraphFileHandler
    {
        public static void SaveToFile(GraphStructure graph, string filename)
        {
            var lines = new List<string>();

            // Сохраняем вершины
            lines.Add("[Vertices]");
            foreach (var vertex in graph.Vertices)
            {
                lines.Add($"{vertex.Id},{vertex.Name},{vertex.Position.X},{vertex.Position.Y}");
            }

            // Сохраняем рёбра
            lines.Add("[Edges]");
            foreach (var edge in graph.Edges.Where(e => e.IsDirected || e.From.Id < e.To.Id))
            {
                lines.Add($"{edge.From.Id},{edge.To.Id},{edge.Weight},{edge.Capacity},{edge.IsDirected}");
            }

            File.WriteAllLines(filename, lines);
        }

        public static GraphStructure LoadFromFile(string filename)
        {
            if (!File.Exists(filename))
                return new GraphStructure();

            var lines = File.ReadAllLines(filename);
            var graph = new GraphStructure();
            var vertices = new Dictionary<int, Vertex>();

            bool readingVertices = false;
            bool readingEdges = false;

            foreach (var line in lines)
            {
                if (line == "[Vertices]")
                {
                    readingVertices = true;
                    readingEdges = false;
                    continue;
                }
                else if (line == "[Edges]")
                {
                    readingVertices = false;
                    readingEdges = true;
                    continue;
                }

                if (readingVertices)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 4)
                    {
                        int id = int.Parse(parts[0]);
                        string name = parts[1];
                        int x = int.Parse(parts[2]);
                        int y = int.Parse(parts[3]);
                        var vertex = new Vertex(id, name, new Point(x, y));
                        vertices[id] = vertex;
                        graph.Vertices.Add(vertex);
                    }
                }
                else if (readingEdges)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 5)
                    {
                        int fromId = int.Parse(parts[0]);
                        int toId = int.Parse(parts[1]);
                        int weight = int.Parse(parts[2]);
                        int capacity = int.Parse(parts[3]);
                        bool directed = bool.Parse(parts[4]);

                        if (vertices.ContainsKey(fromId) && vertices.ContainsKey(toId))
                        {
                            var edge = graph.AddEdge(vertices[fromId], vertices[toId], weight, capacity);
                            if (edge != null)
                                edge.IsDirected = directed;
                        }
                    }
                }
            }

            return graph;
        }

        public static void ExportToCsv(GraphStructure graph, string filename)
        {
            var matrix = graph.GetAdjacencyMatrix();
            var sb = new StringBuilder();

            // Заголовок с именами вершин
            sb.Append(";");
            foreach (var vertex in graph.Vertices.OrderBy(v => v.Id))
            {
                sb.Append($"{vertex.Name};");
            }
            sb.AppendLine();

            // Матрица смежности
            for (int i = 0; i < graph.Vertices.Count; i++)
            {
                var vertex = graph.Vertices.OrderBy(v => v.Id).ElementAt(i);
                sb.Append($"{vertex.Name};");
                for (int j = 0; j < graph.Vertices.Count; j++)
                {
                    sb.Append($"{matrix[i, j]};");
                }
                sb.AppendLine();
            }

            File.WriteAllText(filename, sb.ToString());
        }
    }
}