using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GraphApp.Controls;
using GraphApp.GraphModel;

namespace GraphApp.Forms
{
    public partial class BfsDfsForm : AlgorithmStepForm
    {
        private Button startButton;
        private ComboBox startVertexCombo;
        private RadioButton bfsRadio;
        private RadioButton dfsRadio;

        private List<Vertex> traversalOrder;
        private Queue<Vertex> bfsQueue;
        private Stack<Vertex> dfsStack;
        private HashSet<Vertex> visited;

        public BfsDfsForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Text = "Обход графа (BFS/DFS) - Пошагово";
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
                Text = "Обход графа BFS/DFS",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(280, 30)
            };

            var algorithmGroup = new GroupBox
            {
                Text = "Алгоритм обхода",
                Location = new Point(10, 50),
                Size = new Size(280, 80)
            };

            bfsRadio = new RadioButton
            {
                Text = "Поиск в ширину (BFS)",
                Location = new Point(10, 20),
                Size = new Size(200, 25),
                Checked = true
            };

            dfsRadio = new RadioButton
            {
                Text = "Поиск в глубину (DFS)",
                Location = new Point(10, 45),
                Size = new Size(200, 25)
            };

            var vertexGroup = new GroupBox
            {
                Text = "Стартовая вершина",
                Location = new Point(10, 140),
                Size = new Size(280, 70)
            };

            startVertexCombo = new ComboBox
            {
                Location = new Point(10, 25),
                Size = new Size(200, 25)
            };

            startButton = new Button
            {
                Text = "Запустить обход",
                Location = new Point(10, 220),
                Size = new Size(200, 40),
                BackColor = Color.LightBlue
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
            algorithmGroup.Controls.Add(bfsRadio);
            algorithmGroup.Controls.Add(dfsRadio);

            vertexGroup.Controls.Add(startVertexCombo);

            controlPanel.Controls.Add(titleLabel);
            controlPanel.Controls.Add(algorithmGroup);
            controlPanel.Controls.Add(vertexGroup);
            controlPanel.Controls.Add(startButton);
            controlPanel.Controls.Add(loadButton);

            // Добавление на форму
            this.Controls.Add(graphCanvas);
            this.Controls.Add(logTextBox);
            this.Controls.Add(controlPanel);

            // Назначение событий
            startButton.Click += StartButton_Click;
            loadButton.Click += LoadButton_Click;
            graphCanvas.GraphChanged += (s, e) => UpdateVertexCombo();

            // Обновляем список вершин
            UpdateVertexCombo();
        }

        protected override void RunAlgorithm()
        {
            if (bfsRadio.Checked)
                RunBFS();
            else
                RunDFS();
        }

        private void RunBFS()
        {
            var startVertex = graphCanvas.Graph.Vertices.Find(v => v.Name == startVertexCombo.SelectedItem.ToString());
            if (startVertex == null) return;

            traversalOrder = new List<Vertex>();
            bfsQueue = new Queue<Vertex>();
            visited = new HashSet<Vertex>();

            // Шаг 1: Инициализация
            AddStep($"Инициализируем BFS. Начинаем с вершины {startVertex.Name}", () =>
            {
                startVertex.Color = Color.Green;
            });

            bfsQueue.Enqueue(startVertex);
            visited.Add(startVertex);

            // Шаг 2: Обработка очереди
            int step = 1;
            while (bfsQueue.Count > 0)
            {
                var current = bfsQueue.Dequeue();

                AddStep($"Шаг {step++}: Обрабатываем вершину {current.Name}. Удаляем из очереди", () =>
                {
                    current.Color = Color.Red;
                });

                traversalOrder.Add(current);

                // Получаем соседей в естественном порядке
                var neighbors = graphCanvas.Graph.GetNeighbors(current)
                    .OrderBy(v => v.Id)
                    .ToList();

                foreach (var neighbor in neighbors)
                {
                    if (!visited.Contains(neighbor))
                    {
                        AddStep($"  Нашли непосещённого соседа: {neighbor.Name}. Добавляем в конец очереди", () =>
                        {
                            neighbor.Color = Color.Yellow;
                        });

                        bfsQueue.Enqueue(neighbor);
                        visited.Add(neighbor);
                    }
                }
            }

            // Шаг 3: Завершение
            AddStep($"Обход BFS завершён. Всего шагов: {step - 1}", () =>
            {
                foreach (var vertex in traversalOrder)
                {
                    vertex.Color = Color.Purple;
                }
            });

            AddStep($"Порядок обхода BFS: {string.Join(" → ", traversalOrder.Select(v => v.Name))}");
        }

        private void RunDFS()
        {
            var startVertex = graphCanvas.Graph.Vertices.Find(v => v.Name == startVertexCombo.SelectedItem.ToString());
            if (startVertex == null) return;

            traversalOrder = new List<Vertex>();
            dfsStack = new Stack<Vertex>();
            visited = new HashSet<Vertex>();

            // Шаг 1: Инициализация
            AddStep($"Инициализируем DFS. Начинаем с вершины {startVertex.Name}", () =>
            {
                startVertex.Color = Color.Green;
            });

            dfsStack.Push(startVertex);

            int step = 1;
            while (dfsStack.Count > 0)
            {
                var current = dfsStack.Peek(); // Смотрим на верхушку стека

                if (!visited.Contains(current))
                {
                    AddStep($"Шаг {step++}: Посещаем вершину {current.Name}", () =>
                    {
                        current.Color = Color.Red;
                    });

                    visited.Add(current);
                    traversalOrder.Add(current);
                }

                // Находим первого непосещённого соседа
                var unvisitedNeighbor = graphCanvas.Graph.GetNeighbors(current)
                    .OrderBy(v => v.Id)
                    .FirstOrDefault(n => !visited.Contains(n));

                if (unvisitedNeighbor != null)
                {
                    AddStep($"  Нашли непосещённого соседа: {unvisitedNeighbor.Name}. Добавляем в стек", () =>
                    {
                        unvisitedNeighbor.Color = Color.Yellow;
                    });

                    dfsStack.Push(unvisitedNeighbor);
                }
                else
                {
                    // Все соседи посещены - возвращаемся
                    AddStep($"  Все соседи вершины {current.Name} посещены. Удаляем из стека", () =>
                    {
                        current.Color = Color.Orange;
                    });

                    dfsStack.Pop();
                }
            }

            // Шаг 3: Завершение
            AddStep($"Обход DFS завершён. Всего шагов: {step - 1}", () =>
            {
                foreach (var vertex in traversalOrder)
                {
                    vertex.Color = Color.Purple;
                }
            });

            AddStep($"Порядок обхода DFS: {string.Join(" → ", traversalOrder.Select(v => v.Name))}");
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (startVertexCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите стартовую вершину!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResetAlgorithm();

            string algorithmName = bfsRadio.Checked ? "BFS (поиск в ширину)" : "DFS (поиск в глубину)";

            logTextBox.AppendText($"=== Запуск {algorithmName} ===\r\n");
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
            traversalOrder?.Clear();
            bfsQueue?.Clear();
            dfsStack?.Clear();
            visited?.Clear();
        }

        private void UpdateVertexCombo()
        {
            startVertexCombo.Items.Clear();
            foreach (var vertex in graphCanvas.Graph.Vertices)
            {
                startVertexCombo.Items.Add(vertex.Name);
            }
            if (startVertexCombo.Items.Count > 0)
                startVertexCombo.SelectedIndex = 0;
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
                    UpdateVertexCombo();
                    logTextBox.AppendText($"Граф загружен из файла: {dialog.FileName}\r\n");
                }
            }
        }
    }
}