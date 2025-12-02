using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GraphApp.GraphModel;

namespace GraphApp.Controls
{
    public class GraphCanvas : Control
    {
        public GraphStructure Graph { get; set; }
        public Vertex SelectedVertex { get; private set; }
        public Edge SelectedEdge { get; private set; }
        public Vertex FirstSelectedVertex { get; private set; }

        public event Action<Vertex> VertexClicked;
        public event Action<Edge> EdgeClicked;
        public event Action CanvasClicked;
        public event EventHandler GraphChanged;

        private const int VertexRadius = 20;
        private const int EdgeWidth = 2;

        public GraphCanvas()
        {
            Graph = new GraphStructure();
            DoubleBuffered = true;
            BackColor = Color.White;

            this.MouseClick += GraphCanvas_MouseClick;
            this.Paint += GraphCanvas_Paint;
        }

        private void GraphCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            bool vertexClicked = false;
            bool edgeClicked = false;

            // Проверяем, кликнули ли на вершину
            foreach (var vertex in Graph.Vertices)
            {
                var distance = Math.Sqrt(Math.Pow(e.X - vertex.Position.X, 2) + Math.Pow(e.Y - vertex.Position.Y, 2));
                if (distance <= VertexRadius)
                {
                    SelectedVertex = vertex;
                    VertexClicked?.Invoke(vertex);
                    vertexClicked = true;
                    break;
                }
            }

            // Проверяем, кликнули ли на ребро
            if (!vertexClicked)
            {
                foreach (var edge in Graph.Edges)
                {
                    if (IsPointOnEdge(e.Location, edge))
                    {
                        SelectedEdge = edge;
                        EdgeClicked?.Invoke(edge);
                        edgeClicked = true;
                        break;
                    }
                }
            }

            if (!vertexClicked && !edgeClicked)
            {
                SelectedVertex = null;
                SelectedEdge = null;
                CanvasClicked?.Invoke();
            }

            Invalidate();
        }

        private bool IsPointOnEdge(Point point, Edge edge)
        {
            var fromVertex = edge.From;
            var toVertex = edge.To;
            var from = fromVertex.Position;
            var to = toVertex.Position;

            // Для направленных рёбер всегда рисуем прямыми линиями
            // Для ненаправленных - смотрим, есть ли параллельные рёбра
            if (edge.IsDirected)
            {
                // Для направленных - всегда прямая линия
                float distance = PointToLineDistance(point, from, to);
                return distance <= 5;
            }
            else
            {
                // Для ненаправленных - смотрим, сколько рёбер между вершинами
                var edgesBetween = Graph.Edges
                    .Where(e => !e.IsDirected &&
                           ((e.From == fromVertex && e.To == toVertex) ||
                            (e.From == toVertex && e.To == fromVertex)))
                    .ToList();

                int edgeIndex = edgesBetween.IndexOf(edge);
                int totalEdges = edgesBetween.Count;

                if (totalEdges == 1)
                {
                    // Одно ребро - прямая линия
                    float distance = PointToLineDistance(point, from, to);
                    return distance <= 5;
                }
                else
                {
                    // Несколько рёбер - дуги
                    float distance = PointToBezierDistance(point, from, to, edgeIndex, totalEdges);
                    return distance <= 5;
                }
            }
        }

        private float PointToBezierDistance(Point point, Point from, Point to, int edgeIndex, int totalEdges)
        {
            PointF control1, control2;
            CalculateBezierControlPoints(from, to, edgeIndex, totalEdges, out control1, out control2);

            // Аппроксимируем кривую Безье и находим минимальное расстояние
            float minDistance = float.MaxValue;
            int steps = 50;

            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                PointF bezierPoint = CalculateBezierPoint(from, control1, control2, to, t);

                float distance = DistanceBetweenPoints(point, bezierPoint);
                if (distance < minDistance)
                    minDistance = distance;
            }

            return minDistance;
        }

        private void CalculateBezierControlPoints(Point from, Point to, int edgeIndex, int totalEdges,
            out PointF control1, out PointF control2)
        {
            // Вычисляем базовые векторы
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);

            // Нормализуем вектор направления
            dx /= length;
            dy /= length;

            // Перпендикулярный вектор (для смещения)
            float perpX = -dy;
            float perpY = dx;

            // Высота дуги зависит от количества рёбер и индекса текущего ребра
            float baseHeight = length * 0.3f;
            float height = baseHeight * ((edgeIndex + 1) - (totalEdges + 1) / 2.0f);

            // Смещаем контрольные точки
            float midX = (from.X + to.X) / 2.0f;
            float midY = (from.Y + to.Y) / 2.0f;

            // Контрольные точки для кривой Безье
            control1 = new PointF(
                midX + perpX * height * 0.5f,
                midY + perpY * height * 0.5f
            );

            control2 = new PointF(
                midX + perpX * height * 0.5f,
                midY + perpY * height * 0.5f
            );
        }

        private PointF CalculateBezierPoint(PointF p0, PointF p1, PointF p2, PointF p3, float t)
        {
            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;
            float uuu = uu * u;
            float ttt = tt * t;

            PointF point = new PointF(
                uuu * p0.X +
                3 * uu * t * p1.X +
                3 * u * tt * p2.X +
                ttt * p3.X,
                uuu * p0.Y +
                3 * uu * t * p1.Y +
                3 * u * tt * p2.Y +
                ttt * p3.Y
            );

            return point;
        }

        private float DistanceBetweenPoints(Point p1, PointF p2)
        {
            float dx = p1.X - p2.X;
            float dy = p1.Y - p2.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private float PointToLineDistance(Point point, Point lineStart, Point lineEnd)
        {
            float lineLength = (float)Math.Sqrt(Math.Pow(lineEnd.X - lineStart.X, 2) + Math.Pow(lineEnd.Y - lineStart.Y, 2));
            if (lineLength == 0) return (float)Math.Sqrt(Math.Pow(point.X - lineStart.X, 2) + Math.Pow(point.Y - lineStart.Y, 2));

            float t = Math.Max(0, Math.Min(1,
                ((point.X - lineStart.X) * (lineEnd.X - lineStart.X) +
                 (point.Y - lineStart.Y) * (lineEnd.Y - lineStart.Y)) / (lineLength * lineLength)));

            float projectionX = lineStart.X + t * (lineEnd.X - lineStart.X);
            float projectionY = lineStart.Y + t * (lineEnd.Y - lineStart.Y);

            return (float)Math.Sqrt(Math.Pow(point.X - projectionX, 2) + Math.Pow(point.Y - projectionY, 2));
        }

        private void GraphCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Сначала рисуем все рёбра
            DrawAllEdges(e.Graphics);

            // Затем рисуем все вершины (поверх рёбер)
            DrawAllVertices(e.Graphics);
        }

        private void DrawAllEdges(Graphics g)
        {
            // Группируем рёбра по парам вершин и направленности
            var edgeGroups = Graph.Edges
                .GroupBy(e => new { From = e.From, To = e.To, IsDirected = e.IsDirected })
                .ToList();

            foreach (var group in edgeGroups)
            {
                var fromVertex = group.Key.From;
                var toVertex = group.Key.To;
                bool isDirected = group.Key.IsDirected;
                var edges = group.ToList();

                for (int i = 0; i < edges.Count; i++)
                {
                    var edge = edges[i];
                    DrawEdge(g, edge, fromVertex, toVertex, i, edges.Count, isDirected);
                }
            }
        }

        private void DrawEdge(Graphics g, Edge edge, Vertex fromVertex, Vertex toVertex,
                            int edgeIndex, int totalEdges, bool isDirected)
        {
            var pen = new Pen(edge.Color, EdgeWidth);
            if (edge == SelectedEdge)
            {
                pen.Color = Color.Red;
                pen.Width = 3;
            }

            Point start = fromVertex.Position;
            Point end = toVertex.Position;

            // Отступаем от вершин, чтобы не перекрывать их
            float dx = end.X - start.X;
            float dy = end.Y - start.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);

            if (length == 0) return;

            // Нормализуем вектор
            dx /= length;
            dy /= length;

            // Отступаем от вершин
            PointF adjustedStart = new PointF(
                start.X + dx * VertexRadius,
                start.Y + dy * VertexRadius
            );

            PointF adjustedEnd = new PointF(
                end.X - dx * VertexRadius,
                end.Y - dy * VertexRadius
            );

            if (isDirected || totalEdges == 1)
            {
                // Для направленных рёбер или одного ребра - прямая линия
                g.DrawLine(pen, adjustedStart, adjustedEnd);

                // Рисуем вес ребра (только одно число)
                DrawEdgeWeight(g, edge, adjustedStart, adjustedEnd);

                // Рисуем стрелку для направленного ребра
                if (isDirected)
                {
                    DrawArrow(g, adjustedStart, adjustedEnd, pen);
                }
            }
            else
            {
                // Для нескольких ненаправленных рёбер - кривые Безье (дуги)
                PointF control1, control2;
                CalculateBezierControlPoints(start, end, edgeIndex, totalEdges, out control1, out control2);

                // Смещаем контрольные точки от вершин
                control1 = new PointF(
                    control1.X + dx * VertexRadius * 0.5f,
                    control1.Y + dy * VertexRadius * 0.5f
                );

                control2 = new PointF(
                    control2.X - dx * VertexRadius * 0.5f,
                    control2.Y - dy * VertexRadius * 0.5f
                );

                g.DrawBezier(pen, adjustedStart, control1, control2, adjustedEnd);

                // Рисуем вес ребра на середине кривой (только одно число)
                PointF midPoint = CalculateBezierPoint(adjustedStart, control1, control2, adjustedEnd, 0.5f);
                DrawEdgeWeight(g, edge, adjustedStart, adjustedEnd, midPoint);
            }
        }

        private void DrawEdgeWeight(Graphics g, Edge edge, PointF start, PointF end, PointF? position = null)
        {
            string weightText;

            if (edge.Flow > 0 && edge.Capacity > 0)
            {
                // Для транспортных сетей показываем поток/ёмкость
                weightText = $"{edge.Flow}/{edge.Capacity}";
            }
            else
            {
                // Обычный вес ребра
                weightText = edge.Weight.ToString();
            }

            var textSize = g.MeasureString(weightText, Font);

            PointF textPosition;
            if (position.HasValue)
            {
                textPosition = position.Value;
            }
            else
            {
                // По умолчанию - середина отрезка
                textPosition = new PointF((start.X + end.X) / 2, (start.Y + end.Y) / 2);
            }

            // Смещаем текст немного в сторону от линии
            float dx = end.X - start.X;
            float dy = end.Y - start.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length > 0)
            {
                float perpX = -dy / length * 10;
                float perpY = dx / length * 10;
                textPosition.X += perpX;
                textPosition.Y += perpY;
            }

            // Рисуем фон для текста
            g.FillRectangle(Brushes.White,
                textPosition.X - textSize.Width / 2 - 2,
                textPosition.Y - textSize.Height / 2 - 2,
                textSize.Width + 4, textSize.Height + 4);

            // Рисуем текст
            g.DrawString(weightText, Font, Brushes.Black,
                textPosition.X - textSize.Width / 2,
                textPosition.Y - textSize.Height / 2);
        }

        private void DrawArrow(Graphics g, PointF from, PointF to, Pen pen)
        {
            // Рассчитываем вектор направления
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);

            if (length < 5) return; // Слишком короткая стрелка

            // Нормализуем вектор
            dx /= length;
            dy /= length;

            // Параметры стрелки
            float arrowLength = Math.Min(15f, length * 0.3f);
            float arrowWidth = 8f;

            // Угол стрелки
            float angle = (float)Math.Atan2(dy, dx);
            float arrowAngle = (float)(Math.PI / 5); // 36 градусов

            // Точки стрелки
            PointF arrowTip = to;
            PointF arrowLeft = new PointF(
                to.X - arrowLength * (float)Math.Cos(angle - arrowAngle),
                to.Y - arrowLength * (float)Math.Sin(angle - arrowAngle)
            );
            PointF arrowRight = new PointF(
                to.X - arrowLength * (float)Math.Cos(angle + arrowAngle),
                to.Y - arrowLength * (float)Math.Sin(angle + arrowAngle)
            );

            // Рисуем стрелку
            g.DrawLine(pen, arrowTip, arrowLeft);
            g.DrawLine(pen, arrowTip, arrowRight);

            // Заливаем стрелку
            using (SolidBrush arrowBrush = new SolidBrush(pen.Color))
            {
                PointF[] arrowPoints = { arrowTip, arrowLeft, arrowRight };
                g.FillPolygon(arrowBrush, arrowPoints);
            }
        }

        private void DrawAllVertices(Graphics g)
        {
            foreach (var vertex in Graph.Vertices)
            {
                var brush = new SolidBrush(vertex.Color);
                if (vertex == SelectedVertex)
                    brush.Color = Color.Orange;

                g.FillEllipse(brush,
                    vertex.Position.X - VertexRadius,
                    vertex.Position.Y - VertexRadius,
                    VertexRadius * 2, VertexRadius * 2);

                g.DrawEllipse(Pens.Black,
                    vertex.Position.X - VertexRadius,
                    vertex.Position.Y - VertexRadius,
                    VertexRadius * 2, VertexRadius * 2);

                // Рисуем текст вершины
                var textSize = g.MeasureString(vertex.Name, Font);
                g.DrawString(vertex.Name, Font, Brushes.Black,
                    vertex.Position.X - textSize.Width / 2,
                    vertex.Position.Y - textSize.Height / 2);
            }
        }

        public void ClearSelection()
        {
            SelectedVertex = null;
            SelectedEdge = null;
            FirstSelectedVertex = null;
            Invalidate();
        }

        public void UpdateGraph()
        {
            Invalidate();
            GraphChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}