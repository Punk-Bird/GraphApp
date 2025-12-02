using System.Drawing;

namespace GraphApp.GraphModel
{
    public class Vertex
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Point Position { get; set; }
        public Color Color { get; set; }

        public Vertex(int id, string name, Point position)
        {
            Id = id;
            Name = name;
            Position = position;
            Color = Color.LightBlue;
        }

        public override string ToString() => $"{Name} ({Id})";
    }
}