using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GraphApp.Controls;
using GraphApp.GraphModel;

namespace GraphApp.Forms
{
    public partial class MinimumSpanningTreeForm : AlgorithmStepForm
    {
        private GraphCanvas mstCanvas;
        private Button findMSTButton;
        private Button saveMSTButton;
        private TabControl tabControl;

        private List<Edge> sortedEdges;
        private Dictionary<Vertex, Vertex> parent;
        private int edgesAdded;

        public MinimumSpanningTreeForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Text = "Минимальное остовное дерево - Пошагово";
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

            // TabControl для отображения исходного графа и MST
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            var originalTab = new TabPage("Исходный граф");
            var mstTab = new TabPage("Минимальное остовное дерево");

            // Canvas для исходного графа
            graphCanvas = new GraphCanvas
            {
                Dock = DockStyle.Fill,
                Graph = new GraphStructure(false)
            };

            // Canvas для MST
            mstCanvas = new GraphCanvas
            {
                Dock = DockStyle.Fill,
                Graph = new GraphStructure(false)
            };

            originalTab.Controls.Add(graphCanvas);
            mstTab.Controls.Add(mstCanvas);
            tabControl.TabPages.Add(originalTab);
            tabControl.TabPages.Add(mstTab);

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
                Text = "Минимальное остовное дерево (Краскал)",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(280, 30)
            };

            findMSTButton = new Button
            {
                Text = "Построить MST",
                Location = new Point(10, 50),
                Size = new Size(200, 40),
                BackColor = Color.LightBlue
            };

            saveMSTButton = new Button
            {
                Text = "Сохранить MST",
                Location = new Point(10, 100),
                Size = new Size(200, 40)
            };

            var loadButton = new Button
            {
                Text = "Загрузить граф",
                Location = new Point(10, 150),
                Size = new Size(200, 40)
            };

            // Инициализируем управление шагами
            InitializeStepControls(controlPanel);

            // Добавление элементов на панель
            controlPanel.Controls.Add(titleLabel);
            controlPanel.Controls.Add(findMSTButton);
            controlPanel.Controls.Add(saveMSTButton);
            controlPanel.Controls.Add(loadButton);

            // Добавление на форму
            this.Controls.Add(tabControl);
            this.Controls.Add(logTextBox);
            this.Controls.Add(controlPanel);

            // Назначение событий
            findMSTButton.Click += FindMSTButton_Click;
            saveMSTButton.Click += SaveMSTButton_Click;
            loadButton.Click += LoadButton_Click;
        }

        protected override void RunAlgorithm()
        {
            if (graphCanvas.Graph.Vertices.Count == 0)
            {
                MessageBox.Show("Граф пуст!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddStep("Инициализация алгоритма Краскала для построения MST", () =>
            {
                graphCanvas.Graph.ClearColors();
            });

            // Инициализируем MST
            mstCanvas.Graph = new GraphStructure(false);
            edgesAdded = 0;
            int totalWeight = 0;

            // Копируем вершины в MST
            AddStep("Добавляем все вершины в MST (без рёбер)", () =>
            {
                foreach (var vertex in graphCanvas.Graph.Vertices)
                {
                    mstCanvas.Graph.AddVertex(vertex.Name, vertex.Position);
                    vertex.Color = Color.LightBlue;
                }
                mstCanvas.UpdateGraph();
            });

            // Сортируем рёбра по весу
            sortedEdges = graphCanvas.Graph.Edges
                .Where(e => !e.IsDirected)
                .OrderBy(e => e.Weight)
                .ToList();

            AddStep($"Сортируем рёбра по возрастанию веса. Всего рёбер: {sortedEdges.Count}", () =>
            {
                foreach (var edge in sortedEdges)
                {
                    edge.Color = Color.LightGray;
                }
            });

            // Инициализируем структуру Union-Find
            parent = new Dictionary<Vertex, Vertex>();
            foreach (var vertex in graphCanvas.Graph.Vertices)
            {
                parent[vertex] = vertex;
            }

            AddStep("Инициализируем систему непересекающихся множеств (Union-Find)", () =>
            {
                foreach (var vertex in graphCanvas.Graph.Vertices)
                {
                    vertex.Color = Color.Yellow;
                }
            });

            // Основной цикл алгоритма Краскала
            int edgeIndex = 0;
            foreach (var edge in sortedEdges)
            {
                edgeIndex++;

                AddStep($"\nРассматриваем ребро {edgeIndex}: {edge.From.Name} - {edge.To.Name} (вес: {edge.Weight})", () =>
                {
                    edge.Color = Color.Orange;
                    edge.From.Color = Color.Orange;
                    edge.To.Color = Color.Orange;
                });

                var root1 = FindParent(edge.From);
                var root2 = FindParent(edge.To);

                AddStep($"Находим корни множеств: {edge.From.Name} ∈ {root1.Name}, {edge.To.Name} ∈ {root2.Name}", () =>
                {
                    root1.Color = Color.Green;
                    root2.Color = Color.Green;
                });

                if (root1 != root2)
                {
                    AddStep($"Корни разные - рёбра в разных компонентах. Добавляем ребро в MST", () =>
                    {
                        edge.Color = Color.Green;

                        // Добавляем ребро в MST
                        var mstFrom = mstCanvas.Graph.Vertices.First(v => v.Id == edge.From.Id);
                        var mstTo = mstCanvas.Graph.Vertices.First(v => v.Id == edge.To.Id);
                        mstCanvas.Graph.AddEdge(mstFrom, mstTo, edge.Weight);

                        // Обновляем позиции в MST
                        mstFrom.Position = edge.From.Position;
                        mstTo.Position = edge.To.Position;

                        mstCanvas.UpdateGraph();
                    });

                    parent[root2] = root1;
                    edgesAdded++;
                    totalWeight += edge.Weight;

                    AddStep($"Объединяем множества. Теперь в MST {edgesAdded} рёбер, общий вес: {totalWeight}", () =>
                    {
                        edge.From.Color = Color.Blue;
                        edge.To.Color = Color.Blue;
                    });
                }
                else
                {
                    AddStep($"Корни одинаковые - рёбра в одной компоненте. Пропускаем ребро (образовало бы цикл)", () =>
                    {
                        edge.Color = Color.Red;
                        edge.From.Color = Color.LightBlue;
                        edge.To.Color = Color.LightBlue;
                    });
                }
            }

            AddStep($"\nАлгоритм завершён! Построено MST с {edgesAdded} рёбрами, общий вес: {totalWeight}", () =>
            {
                // Подсвечиваем все рёбра MST в исходном графе
                foreach (var edge in sortedEdges.Where(e => e.Color == Color.Green))
                {
                    edge.Color = Color.Purple;
                }

                tabControl.SelectedIndex = 1; // Переключаем на вкладку с MST
            });
        }

        private Vertex FindParent(Vertex vertex)
        {
            if (parent[vertex] != vertex)
                parent[vertex] = FindParent(parent[vertex]);
            return parent[vertex];
        }

        private void FindMSTButton_Click(object sender, EventArgs e)
        {
            ResetAlgorithm();
            logTextBox.AppendText($"=== Алгоритм Краскала для построения MST ===\r\n");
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
            sortedEdges?.Clear();
            parent?.Clear();
            edgesAdded = 0;

            mstCanvas.Graph = new GraphStructure(false);
            mstCanvas.UpdateGraph();
            tabControl.SelectedIndex = 0;
        }

        private void SaveMSTButton_Click(object sender, EventArgs e)
        {
            if (mstCanvas.Graph.Vertices.Count == 0)
            {
                MessageBox.Show("MST не построено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Graph files (*.graph)|*.graph|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GraphFileHandler.SaveToFile(mstCanvas.Graph, dialog.FileName);
                    logTextBox.AppendText($"MST сохранено в файл: {dialog.FileName}\r\n");
                }
            }
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Graph files (*.graph)|*.graph|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    graphCanvas.Graph = GraphFileHandler.LoadFromFile(dialog.FileName);
                    mstCanvas.Graph = new GraphStructure(false);
                    graphCanvas.UpdateGraph();
                    mstCanvas.UpdateGraph();
                    tabControl.SelectedIndex = 0;
                    logTextBox.AppendText($"Граф загружен из файла: {dialog.FileName}\r\n");
                }
            }
        }
    }
}