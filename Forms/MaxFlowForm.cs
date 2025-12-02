using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GraphApp.Controls;
using GraphApp.GraphModel;

namespace GraphApp.Forms
{
    public partial class MaxFlowForm : AlgorithmStepForm
    {
        private Button findFlowButton;
        private ComboBox sourceCombo;
        private ComboBox sinkCombo;
        private Label flowValueLabel;

        private int totalFlow;
        private Dictionary<Edge, int> flowValues;

        public MaxFlowForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Text = "Максимальный поток - Пошагово";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private void SetupUI()
        {
            // Панель управления
            var controlPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 300,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // Canvas для графа
            graphCanvas = new GraphCanvas
            {
                Dock = DockStyle.Fill,
                Graph = new GraphStructure(true)
            };

            // Текстовое поле для логов
            logTextBox = new TextBox
            {
                Dock = DockStyle.Bottom,
                Height = 150,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };

            // Элементы управления
            var titleLabel = new Label
            {
                Text = "Максимальный поток (Форд-Фалкерсон)",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(280, 30)
            };

            var verticesGroup = new GroupBox
            {
                Text = "Источник и сток",
                Location = new Point(10, 50),
                Size = new Size(280, 120)
            };

            var sourceLabel = new Label
            {
                Text = "Источник:",
                Location = new Point(10, 25),
                Size = new Size(70, 25)
            };

            sourceCombo = new ComboBox
            {
                Location = new Point(90, 25),
                Size = new Size(170, 25)
            };

            var sinkLabel = new Label
            {
                Text = "Сток:",
                Location = new Point(10, 60),
                Size = new Size(70, 25)
            };

            sinkCombo = new ComboBox
            {
                Location = new Point(90, 60),
                Size = new Size(170, 25)
            };

            findFlowButton = new Button
            {
                Text = "Найти максимальный поток",
                Location = new Point(10, 180),
                Size = new Size(200, 40),
                BackColor = Color.LightBlue
            };

            flowValueLabel = new Label
            {
                Text = "Максимальный поток: 0",
                Location = new Point(10, 230),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            var loadButton = new Button
            {
                Text = "Загрузить сеть",
                Location = new Point(10, 270),
                Size = new Size(200, 40)
            };

            // Инициализируем управление шагами
            InitializeStepControls(controlPanel);

            // Добавление элементов на панель
            verticesGroup.Controls.Add(sourceLabel);
            verticesGroup.Controls.Add(sourceCombo);
            verticesGroup.Controls.Add(sinkLabel);
            verticesGroup.Controls.Add(sinkCombo);

            controlPanel.Controls.Add(titleLabel);
            controlPanel.Controls.Add(verticesGroup);
            controlPanel.Controls.Add(findFlowButton);
            controlPanel.Controls.Add(flowValueLabel);
            controlPanel.Controls.Add(loadButton);

            // Добавление на форму
            this.Controls.Add(graphCanvas);
            this.Controls.Add(logTextBox);
            this.Controls.Add(controlPanel);

            // Назначение событий
            findFlowButton.Click += FindFlowButton_Click;
            loadButton.Click += LoadButton_Click;
            graphCanvas.GraphChanged += (s, e) => UpdateVertexCombos();

            UpdateVertexCombos();
        }

        protected override void RunAlgorithm()
        {
            var source = graphCanvas.Graph.Vertices.Find(v => v.Name == sourceCombo.SelectedItem.ToString());
            var sink = graphCanvas.Graph.Vertices.Find(v => v.Name == sinkCombo.SelectedItem.ToString());

            if (source == null || sink == null || source == sink)
            {
                AddStep("Ошибка: Источник и сток должны быть разными вершинами!");
                return;
            }

            AddStep($"Инициализация алгоритма Форда-Фалкерсона", () =>
            {
                source.Color = Color.Green;
                sink.Color = Color.Blue;
                foreach (var edge in graphCanvas.Graph.Edges)
                {
                    edge.Flow = 0;
                    edge.Color = Color.Black;
                }
            });

            // Инициализируем поток
            totalFlow = 0;
            flowValues = new Dictionary<Edge, int>();
            foreach (var edge in graphCanvas.Graph.Edges)
            {
                flowValues[edge] = 0;
            }

            int iteration = 1;
            bool foundPath = true;

            while (foundPath)
            {
                AddStep($"\n=== Итерация {iteration} ===");

                // Ищем увеличивающий путь в остаточной сети
                var path = FindAugmentingPath(source, sink);

                if (path == null || path.Count == 0)
                {
                    AddStep("Увеличивающий путь не найден. Алгоритм завершён.");
                    foundPath = false;
                    break;
                }

                AddStep($"Найден увеличивающий путь: {string.Join(" → ", path.Select(v => v.Name))}", () =>
                {
                    // Подсвечиваем путь
                    for (int i = 0; i < path.Count - 1; i++)
                    {
                        var edge = GetEdgeBetween(path[i], path[i + 1]);
                        if (edge != null)
                        {
                            edge.Color = Color.Orange;
                        }
                    }
                });

                // Находим минимальную остаточную пропускную способность на пути
                int minCapacity = int.MaxValue;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    var edge = GetEdgeBetween(path[i], path[i + 1]);
                    if (edge != null)
                    {
                        int residualCapacity = edge.Capacity - flowValues[edge];
                        if (residualCapacity < minCapacity)
                        {
                            minCapacity = residualCapacity;
                        }
                    }
                }

                AddStep($"Максимальный поток на этом пути: {minCapacity}", () =>
                {
                    // Подсвечиваем минимальное ребро
                    for (int i = 0; i < path.Count - 1; i++)
                    {
                        var edge = GetEdgeBetween(path[i], path[i + 1]);
                        if (edge != null && (edge.Capacity - flowValues[edge]) == minCapacity)
                        {
                            edge.Color = Color.Red;
                        }
                    }
                });

                // Увеличиваем поток вдоль пути
                for (int i = 0; i < path.Count - 1; i++)
                {
                    var edge = GetEdgeBetween(path[i], path[i + 1]);
                    if (edge != null)
                    {
                        flowValues[edge] += minCapacity;
                        edge.Flow = flowValues[edge];
                    }
                }

                totalFlow += minCapacity;

                AddStep($"Увеличиваем поток на {minCapacity}. Общий поток: {totalFlow}", () =>
                {
                    // Обновляем цвета рёбер
                    foreach (var edge in graphCanvas.Graph.Edges)
                    {
                        if (flowValues[edge] > 0)
                        {
                            if (flowValues[edge] == edge.Capacity)
                            {
                                edge.Color = Color.Green; // Насыщенное ребро
                            }
                            else
                            {
                                edge.Color = Color.Blue; // Частично насыщенное
                            }
                        }
                    }
                });

                iteration++;

                // Защита от бесконечного цикла
                if (iteration > 100)
                {
                    AddStep("Превышено максимальное количество итераций!");
                    break;
                }
            }

            AddStep($"\n=== РЕЗУЛЬТАТ ===");
            AddStep($"Максимальный поток: {totalFlow}", () =>
            {
                source.Color = Color.DarkGreen;
                sink.Color = Color.DarkBlue;

                // Показываем поток на каждом ребре
                foreach (var edge in graphCanvas.Graph.Edges)
                {
                    if (flowValues.ContainsKey(edge) && flowValues[edge] > 0)
                    {
                        edge.Color = Color.Purple;
                    }
                }
            });

            // Показываем итоговый поток на каждом ребре
            AddStep("Итоговый поток по рёбрам:");
            foreach (var edge in graphCanvas.Graph.Edges.Where(e => e.IsDirected))
            {
                int flow = flowValues.ContainsKey(edge) ? flowValues[edge] : 0;
                if (flow > 0)
                {
                    AddStep($"  {edge.From.Name} → {edge.To.Name}: {flow}/{edge.Capacity}");
                }
            }

            flowValueLabel.Text = $"Максимальный поток: {totalFlow}";
        }

        private List<Vertex> FindAugmentingPath(Vertex source, Vertex sink)
        {
            var visited = new HashSet<Vertex>();
            var parent = new Dictionary<Vertex, Vertex>();
            var queue = new Queue<Vertex>();

            queue.Enqueue(source);
            visited.Add(source);
            parent[source] = null;

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current == sink)
                {
                    // Восстанавливаем путь
                    var path = new List<Vertex>();
                    var vertex = sink;
                    while (vertex != null)
                    {
                        path.Insert(0, vertex);
                        parent.TryGetValue(vertex, out vertex);
                    }
                    return path;
                }

                // Ищем соседей в остаточной сети
                foreach (var neighbor in graphCanvas.Graph.GetNeighbors(current))
                {
                    var edge = GetEdgeBetween(current, neighbor);
                    if (edge != null && !visited.Contains(neighbor))
                    {
                        int residualCapacity = edge.Capacity - (flowValues.ContainsKey(edge) ? flowValues[edge] : 0);
                        if (residualCapacity > 0) // Есть остаточная пропускная способность
                        {
                            visited.Add(neighbor);
                            parent[neighbor] = current;
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                // Также проверяем обратные рёбра (для отмены потока)
                foreach (var edge in graphCanvas.Graph.Edges.Where(e => e.To == current))
                {
                    if (!visited.Contains(edge.From) && flowValues.ContainsKey(edge) && flowValues[edge] > 0)
                    {
                        visited.Add(edge.From);
                        parent[edge.From] = current;
                        queue.Enqueue(edge.From);
                    }
                }
            }

            return null; // Путь не найден
        }

        private Edge GetEdgeBetween(Vertex from, Vertex to)
        {
            return graphCanvas.Graph.Edges.FirstOrDefault(e => e.From == from && e.To == to && e.IsDirected);
        }

        private void FindFlowButton_Click(object sender, EventArgs e)
        {
            if (sourceCombo.SelectedItem == null || sinkCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите источник и сток!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var source = graphCanvas.Graph.Vertices.Find(v => v.Name == sourceCombo.SelectedItem.ToString());
            var sink = graphCanvas.Graph.Vertices.Find(v => v.Name == sinkCombo.SelectedItem.ToString());

            if (source == sink)
            {
                MessageBox.Show("Источник и сток должны быть разными вершинами!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResetAlgorithm();
            logTextBox.AppendText($"=== Алгоритм Форда-Фалкерсона ===\r\n");
            RunAlgorithm();

            if (steps.Count > 0)
            {
                currentStepIndex = 0;
                ApplyStep(currentStepIndex);
                nextStepButton.Enabled = true;
            }
        }

        protected override void ResetAlgorithm()
        {
            base.ResetAlgorithm();
            totalFlow = 0;
            flowValues?.Clear();
            flowValueLabel.Text = "Максимальный поток: 0";

            // Сбрасываем поток на рёбрах
            foreach (var edge in graphCanvas.Graph.Edges)
            {
                edge.Flow = 0;
                edge.Color = Color.Black;
            }
            graphCanvas.UpdateGraph();
        }

        private void UpdateVertexCombos()
        {
            sourceCombo.Items.Clear();
            sinkCombo.Items.Clear();

            foreach (var vertex in graphCanvas.Graph.Vertices)
            {
                sourceCombo.Items.Add(vertex.Name);
                sinkCombo.Items.Add(vertex.Name);
            }

            if (sourceCombo.Items.Count > 0) sourceCombo.SelectedIndex = 0;
            if (sinkCombo.Items.Count > 1) sinkCombo.SelectedIndex = sinkCombo.Items.Count - 1;
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Graph files (*.graph)|*.graph|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    graphCanvas.Graph = GraphFileHandler.LoadFromFile(dialog.FileName);
                    graphCanvas.UpdateGraph();
                    UpdateVertexCombos();
                    logTextBox.AppendText($"Транспортная сеть загружена из файла: {dialog.FileName}\r\n");
                }
            }
        }
    }
}