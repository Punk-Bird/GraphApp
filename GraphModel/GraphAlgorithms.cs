using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;

namespace GraphApp.GraphModel
{
    public static class GraphAlgorithms
    {
        public static List<Vertex> BFS(GraphStructure graph, Vertex start, Action<string> log = null)
        {
            var visited = new List<Vertex>();
            var queue = new Queue<Vertex>();
            var result = new List<Vertex>();

            queue.Enqueue(start);
            visited.Add(start);
            start.Color = Color.Green;
            log?.Invoke($"Начинаем обход BFS с вершины {start.Name}");

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                result.Add(current);
                log?.Invoke($"Обрабатываем вершину: {current.Name}");

                // Используем GetAllNeighbors вместо GetNeighbors
                var neighbors = graph.GetNeighbors(current)
                    .OrderBy(v => v.Id)
                    .ToList();

                foreach (var neighbor in neighbors)
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                        neighbor.Color = Color.Yellow;
                        log?.Invoke($"  Добавляем соседа в очередь: {neighbor.Name}");
                    }
                }

                current.Color = Color.Red;
            }

            return result;
        }

        public static List<Vertex> DFS(GraphStructure graph, Vertex start, Action<string> log = null)
        {
            var visited = new List<Vertex>();
            var result = new List<Vertex>();

            DFSRecursive(graph, start, visited, result, log);
            return result;
        }

        private static void DFSRecursive(GraphStructure graph, Vertex current, List<Vertex> visited,
            List<Vertex> result, Action<string> log = null)
        {
            visited.Add(current);
            result.Add(current);
            current.Color = Color.Green;
            log?.Invoke($"Посетили вершину: {current.Name}");

            var neighbors = graph.GetNeighbors(current)
                .OrderBy(v => v.Id)
                .ToList();

            foreach (var neighbor in neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    log?.Invoke($"  Переходим к соседу: {neighbor.Name}");
                    DFSRecursive(graph, neighbor, visited, result, log);
                }
            }

            current.Color = Color.Red;
        }

        public static GraphStructure FindMinimumSpanningTree(GraphStructure graph, Action<string> log = null)
        {
            var mst = new GraphStructure(false);
            if (graph.Vertices.Count == 0) return mst;

            var sortedEdges = graph.Edges
                .Where(e => !e.IsDirected)
                .OrderBy(e => e.Weight)
                .ToList();

            var parent = new Dictionary<Vertex, Vertex>();

            foreach (var vertex in graph.Vertices)
            {
                mst.AddVertex(vertex.Name, vertex.Position);
                parent[vertex] = vertex;
            }

            log?.Invoke("Начинаем построение MST (алгоритм Краскала)");

            foreach (var edge in sortedEdges)
            {
                var root1 = FindParent(edge.From, parent);
                var root2 = FindParent(edge.To, parent);

                if (root1 != root2)
                {
                    mst.AddEdge(
                        mst.Vertices.First(v => v.Id == edge.From.Id),
                        mst.Vertices.First(v => v.Id == edge.To.Id),
                        edge.Weight
                    );
                    parent[root2] = root1;
                    edge.Color = Color.Green;
                    log?.Invoke($"Добавили ребро: {edge.From.Name} - {edge.To.Name} (вес: {edge.Weight})");
                }
            }

            return mst;
        }

        private static Vertex FindParent(Vertex vertex, Dictionary<Vertex, Vertex> parent)
        {
            if (parent[vertex] != vertex)
                parent[vertex] = FindParent(parent[vertex], parent);
            return parent[vertex];
        }

        public static Dictionary<Vertex, int> Dijkstra(GraphStructure graph, Vertex start, Action<string> log = null)
        {
            var distances = new Dictionary<Vertex, int>();
            var visited = new HashSet<Vertex>();
            var previous = new Dictionary<Vertex, Vertex>();

            foreach (var vertex in graph.Vertices)
            {
                distances[vertex] = int.MaxValue;
            }
            distances[start] = 0;

            log?.Invoke($"Начинаем алгоритм Дейкстры из вершины {start.Name}");

            while (visited.Count < graph.Vertices.Count)
            {
                var current = graph.Vertices
                    .Where(v => !visited.Contains(v))
                    .OrderBy(v => distances[v])
                    .FirstOrDefault();

                if (current == null || distances[current] == int.MaxValue)
                    break;

                visited.Add(current);
                current.Color = Color.Yellow;
                log?.Invoke($"Обрабатываем вершину: {current.Name}, расстояние: {distances[current]}");

                foreach (var neighbor in graph.GetNeighbors(current))
                {
                    var edge = graph.GetEdge(current, neighbor);
                    if (edge != null)
                    {
                        int alt = distances[current] + edge.Weight;
                        if (alt < distances[neighbor])
                        {
                            distances[neighbor] = alt;
                            previous[neighbor] = current;
                            neighbor.Color = Color.Green;
                            log?.Invoke($"  Обновляем расстояние до {neighbor.Name}: {alt}");
                        }
                    }
                }

                current.Color = Color.Red;
            }

            return distances;
        }

        public static List<Vertex> GetShortestPath(GraphStructure graph, Vertex start, Vertex end,
            Action<string> log = null)
        {
            var distances = new Dictionary<Vertex, int>();
            var previous = new Dictionary<Vertex, Vertex>();
            var unvisited = new HashSet<Vertex>(graph.Vertices);

            foreach (var vertex in graph.Vertices)
            {
                distances[vertex] = int.MaxValue;
            }
            distances[start] = 0;

            while (unvisited.Count > 0)
            {
                var current = unvisited.OrderBy(v => distances[v]).First();
                unvisited.Remove(current);

                if (distances[current] == int.MaxValue)
                    break;

                foreach (var neighbor in graph.GetNeighbors(current))
                {
                    var edge = graph.GetEdge(current, neighbor);
                    if (edge != null)
                    {
                        int alt = distances[current] + edge.Weight;
                        if (alt < distances[neighbor])
                        {
                            distances[neighbor] = alt;
                            previous[neighbor] = current;
                        }
                    }
                }
            }

            if (!previous.ContainsKey(end))
            {
                log?.Invoke($"Путь из {start.Name} в {end.Name} не найден");
                return null;
            }

            var path = new List<Vertex>();
            var currentVertex = end;

            while (currentVertex != null)
            {
                path.Insert(0, currentVertex);
                previous.TryGetValue(currentVertex, out currentVertex);
            }

            log?.Invoke($"Найден кратчайший путь длиной {distances[end]}");
            foreach (var vertex in path)
            {
                log?.Invoke($"  {vertex.Name}");
            }

            return path;
        }
    }
}