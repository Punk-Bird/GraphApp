using System.Drawing;

namespace GraphApp.GraphModel
{
    public class Edge
    {
        public Vertex From { get; set; }
        public Vertex To { get; set; }
        public int Weight { get; set; }
        public int Flow { get; set; }
        public int Capacity { get; set; }
        public Color Color { get; set; }
        public bool IsDirected { get; set; }

        public Edge(Vertex from, Vertex to, int weight = 1, int capacity = 0)
        {
            From = from;
            To = to;
            Weight = weight;
            Flow = 0;
            Capacity = capacity > 0 ? capacity : weight;
            Color = Color.Black;
            IsDirected = false;
        }

        // Метод для получения текстового представления ребра
        public string GetDisplayText()
        {
            if (Capacity > 0 && Flow > 0)
            {
                return $"{Flow}/{Capacity}";
            }
            else if (Flow > 0)
            {
                return $"{Weight} ({Flow})";
            }
            else
            {
                return Weight.ToString();
            }
        }
    }
}