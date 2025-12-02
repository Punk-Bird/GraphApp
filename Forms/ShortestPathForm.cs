using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GraphApp.Controls;
using GraphApp.GraphModel;

namespace GraphApp.Forms
{
    public partial class ShortestPathForm : AlgorithmStepForm
    {
        private Button findPathButton;
        private ComboBox startVertexCombo;
        private ComboBox endVertexCombo;
        private Label pathLengthLabel;

        private Dictionary<Vertex, int> distances;
        private Dictionary<Vertex, Vertex> previous;
        private HashSet<Vertex> unvisited;
        private Vertex startVertex;
        private Vertex endVertex;

        public ShortestPathForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Text = "Кратчайший путь - Пошагово";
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
                Graph = new GraphStructure()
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
                Text = "Кратчайший путь (Дейкстра)",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(280, 30)
            };

            var verticesGroup = new GroupBox
            {
                Text = "Вершины",
                Location = new Point(10, 50),
                Size = new Size(280, 120)
            };

            var startLabel = new Label
            {
                Text = "Начальная:",
                Location = new Point(10, 25),
                Size = new Size(70, 25)
            };

            startVertexCombo = new ComboBox
            {
                Location = new Point(90, 25),
                Size = new Size(170, 25)
            };

            var endLabel = new Label
            {
                Text = "Конечная:",
                Location = new Point(10, 60),
                Size = new Size(70, 25)
            };

            endVertexCombo = new ComboBox
            {
                Location = new Point(90, 60),
                Size = new Size(170, 25)
            };

            findPathButton = new Button
            {
                Text = "Найти кратчайший путь",
                Location = new Point(10, 180),
                Size = new Size(200, 40),
                BackColor = Color.LightBlue
            };

            pathLengthLabel = new Label
            {
                Text = "Длина пути: не найден",
                Location = new Point(10, 230),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            var loadButton = new Button
            {
                Text = "Загрузить граф",
                Location = new Point(10, 270),
                Size = new Size(200, 40)
            };

            // Инициализируем управление шагами
            InitializeStepControls(controlPanel);

            // Добавление элементов на панель
            verticesGroup.Controls.Add(startLabel);
            verticesGroup.Controls.Add(startVertexCombo);
            verticesGroup.Controls.Add(endLabel);
            verticesGroup.Controls.Add(endVertexCombo);

            controlPanel.Controls.Add(titleLabel);
            controlPanel.Controls.Add(verticesGroup);
            controlPanel.Controls.Add(findPathButton);
            controlPanel.Controls.Add(pathLengthLabel);
            controlPanel.Controls.Add(loadButton);

            // Добавление на форму
            this.Controls.Add(graphCanvas);
            this.Controls.Add(logTextBox);
            this.Controls.Add(controlPanel);

            // Назначение событий
            findPathButton.Click += FindPathButton_Click;
            loadButton.Click += LoadButton_Click;
            graphCanvas.GraphChanged += (s, e) => UpdateVertexCombos();

            UpdateVertexCombos();
        }

        protected override void RunAlgorithm()
        {
            startVertex = graphCanvas.Graph.Vertices.Find(v => v.Name == startVertexCombo.SelectedItem.ToString());
            endVertex = graphCanvas.Graph.Vertices.Find(v => v.Name == endVertexCombo.SelectedItem.ToString());

            if (startVertex == null || endVertex == null)
            {
                AddStep("Ошибка: Вершины не найдены!");
                return;
            }

            if (startVertex == endVertex)
            {
                AddStep("Начальная и конечная вершины совпадают! Длина пути: 0", () =>
                {
                    startVertex.Color = Color.Purple;
                });
                pathLengthLabel.Text = "Длина пути: 0";
                return;
            }

            // Инициализация алгоритма Дейкстры
            distances = new Dictionary<Vertex, int>();
            previous = new Dictionary<Vertex, Vertex>();
            unvisited = new HashSet<Vertex>(graphCanvas.Graph.Vertices);

            // Шаг 1: Инициализация
            AddStep($"Инициализируем алгоритм Дейкстры. Начальная вершина: {startVertex.Name}, Конечная: {endVertex.Name}", () =>
            {
                startVertex.Color = Color.Green;
                endVertex.Color = Color.Blue;
            });

            foreach (var vertex in graphCanvas.Graph.Vertices)
            {
                distances[vertex] = int.MaxValue;
            }
            distances[startVertex] = 0;

            AddStep($"Устанавливаем расстояние до {startVertex.Name} = 0, до остальных вершин = ∞");

            // Шаг 2: Основной цикл алгоритма
            int stepCount = 1;
            while (unvisited.Count > 0)
            {
                // Выбираем вершину с минимальным расстоянием из непосещённых
                Vertex current = null;
                int minDistance = int.MaxValue;

                foreach (var vertex in unvisited)
                {
                    if (distances[vertex] < minDistance)
                    {
                        minDistance = distances[vertex];
                        current = vertex;
                    }
                }

                if (current == null || distances[current] == int.MaxValue)
                {
                    AddStep("Больше нет достижимых вершин. Завершаем алгоритм.");
                    break;
                }

                AddStep($"Шаг {stepCount++}: Выбираем вершину с минимальным расстоянием: {current.Name} (расстояние = {distances[current]})", () =>
                {
                    current.Color = Color.Orange;
                });

                unvisited.Remove(current);

                AddStep($"  Удаляем {current.Name} из непосещённых вершин. Обрабатываем соседей:", () =>
                {
                    current.Color = Color.Red;
                });

                // Обработка соседей текущей вершины
                var neighbors = graphCanvas.Graph.GetNeighbors(current)
                    .Where(n => unvisited.Contains(n)) // Только непосещённые соседи
                    .ToList();

                foreach (var neighbor in neighbors)
                {
                    var edge = graphCanvas.Graph.GetEdge(current, neighbor);
                    if (edge != null)
                    {
                        int alt = distances[current] + edge.Weight;

                        AddStep($"    Рассматриваем соседа {neighbor.Name} через ребро весом {edge.Weight}", () =>
                        {
                            edge.Color = Color.Yellow;
                            neighbor.Color = Color.Yellow;
                        });

                        if (alt < distances[neighbor])
                        {
                            AddStep($"    Новый путь короче! Обновляем расстояние до {neighbor.Name}: {alt} (было {distances[neighbor]})", () =>
                            {
                                edge.Color = Color.Green;
                                neighbor.Color = Color.Green;
                            });

                            distances[neighbor] = alt;
                            previous[neighbor] = current;
                        }
                        else
                        {
                            AddStep($"    Текущий путь не короче существующего. Оставляем расстояние {distances[neighbor]}", () =>
                            {
                                edge.Color = Color.Gray;
                                neighbor.Color = Color.LightBlue;
                            });
                        }
                    }
                }

                // Если дошли до конечной вершины, можно остановиться
                if (current == endVertex)
                {
                    AddStep($"Достигли конечной вершины {endVertex.Name}! Прекращаем поиск.");
                    break;
                }
            }

            // Шаг 3: Восстановление пути
            if (distances[endVertex] == int.MaxValue)
            {
                AddStep($"Путь из {startVertex.Name} в {endVertex.Name} не найден!", () =>
                {
                    endVertex.Color = Color.Red;
                });
                pathLengthLabel.Text = "Длина пути: не найден";
                return;
            }

            // Восстанавливаем путь от конца к началу
            var path = new List<Vertex>();
            var currentVertex = endVertex;

            while (currentVertex != null)
            {
                path.Insert(0, currentVertex);
                previous.TryGetValue(currentVertex, out currentVertex);
            }

            // Проверяем, что путь начинается с правильной вершины
            if (path.Count == 0 || path[0] != startVertex)
            {
                AddStep("Ошибка: Не удалось восстановить путь от начала до конца!");
                pathLengthLabel.Text = "Длина пути: ошибка";
                return;
            }

            int totalLength = distances[endVertex];

            AddStep($"Найден кратчайший путь! Длина: {totalLength}", () =>
            {
                // Подсвечиваем все вершины пути
                foreach (var vertex in path)
                {
                    vertex.Color = Color.Purple;
                }
            });

            // Визуализация рёбер пути
            for (int i = 0; i < path.Count - 1; i++)
            {
                var from = path[i];
                var to = path[i + 1];
                var edge = graphCanvas.Graph.GetEdge(from, to);

                if (edge != null)
                {
                    AddStep($"  {from.Name} → {to.Name} (вес: {edge.Weight})", () =>
                    {
                        edge.Color = Color.Red;
                        edge.From.Color = Color.Purple;
                        edge.To.Color = Color.Purple;
                    });
                }
            }

            AddStep($"Полный путь: {string.Join(" → ", path.Select(v => v.Name))}");

            pathLengthLabel.Text = $"Длина пути: {totalLength}";
        }

        private void FindPathButton_Click(object sender, EventArgs e)
        {
            if (startVertexCombo.SelectedItem == null || endVertexCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите начальную и конечную вершины!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем выбранные вершины
            string startName = startVertexCombo.SelectedItem.ToString();
            string endName = endVertexCombo.SelectedItem.ToString();

            startVertex = graphCanvas.Graph.Vertices.Find(v => v.Name == startName);
            endVertex = graphCanvas.Graph.Vertices.Find(v => v.Name == endName);

            if (startVertex == null || endVertex == null)
            {
                MessageBox.Show("Выбранные вершины не найдены в графе!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResetAlgorithm();
            logTextBox.AppendText($"=== Поиск кратчайшего пути из {startName} в {endName} ===\r\n");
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
            distances?.Clear();
            previous?.Clear();
            unvisited?.Clear();
            pathLengthLabel.Text = "Длина пути: не найден";
            startVertex = null;
            endVertex = null;
        }

        private void UpdateVertexCombos()
        {
            string selectedStart = startVertexCombo.SelectedItem?.ToString();
            string selectedEnd = endVertexCombo.SelectedItem?.ToString();

            startVertexCombo.Items.Clear();
            endVertexCombo.Items.Clear();

            foreach (var vertex in graphCanvas.Graph.Vertices)
            {
                startVertexCombo.Items.Add(vertex.Name);
                endVertexCombo.Items.Add(vertex.Name);
            }

            // Восстанавливаем выбранные значения, если они всё ещё существуют
            if (!string.IsNullOrEmpty(selectedStart) && startVertexCombo.Items.Contains(selectedStart))
                startVertexCombo.SelectedItem = selectedStart;
            else if (startVertexCombo.Items.Count > 0)
                startVertexCombo.SelectedIndex = 0;

            if (!string.IsNullOrEmpty(selectedEnd) && endVertexCombo.Items.Contains(selectedEnd))
                endVertexCombo.SelectedItem = selectedEnd;
            else if (endVertexCombo.Items.Count > 1)
                endVertexCombo.SelectedIndex = 1;
            else if (endVertexCombo.Items.Count > 0)
                endVertexCombo.SelectedIndex = 0;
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
                    logTextBox.AppendText($"Граф загружен из файла: {dialog.FileName}\r\n");
                }
            }
        }
    }
}