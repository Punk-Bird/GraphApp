using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GraphApp.GraphModel
{
    public class GraphStructure
    {
        public List<Vertex> Vertices { get; private set; }
        public List<Edge> Edges { get; private set; }
        public bool IsDirected { get; set; }

        public GraphStructure(bool directed = false)
        {
            Vertices = new List<Vertex>();
            Edges = new List<Edge>();
            IsDirected = directed;
        }

        public Vertex AddVertex(string name, Point position)
        {
            int id = Vertices.Count > 0 ? Vertices.Max(v => v.Id) + 1 : 1;
            var vertex = new Vertex(id, name, position);
            Vertices.Add(vertex);
            return vertex;
        }

        public void RemoveVertex(Vertex vertex)
        {
            Vertices.Remove(vertex);
            Edges.RemoveAll(e => e.From == vertex || e.To == vertex);
        }

        public Edge AddEdge(Vertex from, Vertex to, int weight = 1, int capacity = 0)
        {
            if (from == to) return null;

            // Проверяем, существует ли уже ребро между этими вершинами
            if (GetEdge(from, to) != null)
            {
                // Уже есть ребро, можно добавить параллельное
                // (Это нормально для мультиграфов)
            }

            var edge = new Edge(from, to, weight, capacity);
            edge.IsDirected = IsDirected; // Направленность зависит от типа графа
            Edges.Add(edge);

            // Для ненаправленных графов добавляем обратное ребро
            if (!IsDirected)
            {
                var reverseEdge = new Edge(to, from, weight, capacity);
                reverseEdge.IsDirected = false;
                Edges.Add(reverseEdge);
            }

            return edge;
        }

        public void RemoveEdge(Edge edge)
        {
            Edges.Remove(edge);

            // Для ненаправленных графов удаляем и обратное ребро
            if (!IsDirected)
            {
                var reverse = Edges.FirstOrDefault(e =>
                    e.From == edge.To &&
                    e.To == edge.From &&
                    e.Weight == edge.Weight);
                if (reverse != null)
                    Edges.Remove(reverse);
            }
        }

        public Edge GetEdge(Vertex from, Vertex to)
        {
            return Edges.FirstOrDefault(e => e.From == from && e.To == to);
        }

        public List<Edge> GetAllEdgesBetween(Vertex v1, Vertex v2)
        {
            return Edges.Where(e =>
                (e.From == v1 && e.To == v2) ||
                (e.From == v2 && e.To == v1))
                .ToList();
        }

        public List<Vertex> GetNeighbors(Vertex vertex)
        {
            if (IsDirected)
            {
                // Для направленных графов - только исходящие соседи
                return Edges
                    .Where(e => e.From == vertex)
                    .Select(e => e.To)
                    .Distinct()
                    .ToList();
            }
            else
            {
                // Для ненаправленных графов - все соседи
                return Edges
                    .Where(e => e.From == vertex || e.To == vertex)
                    .Select(e => e.From == vertex ? e.To : e.From)
                    .Distinct()
                    .ToList();
            }
        }

        public int[,] GetAdjacencyMatrix()
        {
            int n = Vertices.Count;
            int[,] matrix = new int[n, n];

            var sortedVertices = Vertices.OrderBy(v => v.Id).ToList();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        matrix[i, j] = 0;
                    }
                    else
                    {
                        var from = sortedVertices[i];
                        var to = sortedVertices[j];
                        var edges = GetAllEdgesBetween(from, to);

                        if (edges.Count > 0)
                        {
                            // Для матрицы смежности используем вес первого ребра
                            matrix[i, j] = edges.First().Weight;
                        }
                        else
                        {
                            matrix[i, j] = 0;
                        }
                    }
                }
            }

            return matrix;
        }

        public void ClearColors()
        {
            foreach (var vertex in Vertices)
                vertex.Color = Color.LightBlue;

            foreach (var edge in Edges)
                edge.Color = Color.Black;
        }
    }
}