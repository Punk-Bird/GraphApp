using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GraphApp.Controls;
using GraphApp.GraphModel;

namespace GraphApp.Forms
{
    public partial class GraphEditorForm : Form
    {
        private GraphCanvas graphCanvas;
        private TextBox logTextBox;
        private TextBox vertexNameTextBox;
        private NumericUpDown weightNumeric;
        private RadioButton undirectedRadio;
        private RadioButton directedRadio;
        private Button addVertexButton;
        private Button addEdgeButton;
        private Button removeButton;
        private Button saveButton;
        private Button loadButton;
        private Button exportMatrixButton;
        private CheckBox arcEdgesCheckBox;

        private bool addingVertex = false;
        private bool addingEdge = false;
        private Vertex firstVertexForEdge = null;

        public GraphEditorForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Text = "Редактор графов";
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
                Graph = new GraphStructure(false)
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
                Text = "Редактор графов",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(280, 30)
            };

            // Выбор типа графа
            var graphTypeGroup = new GroupBox
            {
                Text = "Тип графа",
                Location = new Point(10, 50),
                Size = new Size(280, 80)
            };

            undirectedRadio = new RadioButton
            {
                Text = "Ненаправленный граф",
                Location = new Point(10, 20),
                Size = new Size(200, 25),
                Checked = true
            };

            directedRadio = new RadioButton
            {
                Text = "Направленный граф",
                Location = new Point(10, 45),
                Size = new Size(200, 25)
            };

            // Управление вершинами
            var vertexGroup = new GroupBox
            {
                Text = "Вершины",
                Location = new Point(10, 140),
                Size = new Size(280, 100)
            };

            vertexNameTextBox = new TextBox
            {
                Location = new Point(10, 25),
                Size = new Size(150, 25),
                Text = "V1"
            };

            addVertexButton = new Button
            {
                Text = "Добавить вершину",
                Location = new Point(10, 55),
                Size = new Size(150, 30)
            };

            // Управление рёбрами
            var edgeGroup = new GroupBox
            {
                Text = "Рёбра",
                Location = new Point(10, 250),
                Size = new Size(280, 100) // Уменьшаем высоту
            };

            weightNumeric = new NumericUpDown
            {
                Location = new Point(10, 25),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };

            addEdgeButton = new Button
            {
                Text = "Добавить ребро",
                Location = new Point(10, 60),
                Size = new Size(150, 30)
            };

            // Кнопки управления
            removeButton = new Button
            {
                Text = "Удалить выбранное",
                Location = new Point(10, 380),
                Size = new Size(150, 30),
                BackColor = Color.LightCoral
            };

            saveButton = new Button
            {
                Text = "Сохранить граф",
                Location = new Point(10, 420),
                Size = new Size(150, 30)
            };

            loadButton = new Button
            {
                Text = "Загрузить граф",
                Location = new Point(10, 460),
                Size = new Size(150, 30)
            };

            exportMatrixButton = new Button
            {
                Text = "Экспорт матрицы",
                Location = new Point(10, 500),
                Size = new Size(150, 30)
            };

            // Добавление элементов на панель
            graphTypeGroup.Controls.Add(undirectedRadio);
            graphTypeGroup.Controls.Add(directedRadio);

            vertexGroup.Controls.Add(vertexNameTextBox);
            vertexGroup.Controls.Add(addVertexButton);

            edgeGroup.Controls.Add(new Label { Text = "- вес", Location = new Point(115, 28) });
            edgeGroup.Controls.Add(weightNumeric);
            edgeGroup.Controls.Add(addEdgeButton);
            edgeGroup.Controls.Add(arcEdgesCheckBox);

            controlPanel.Controls.Add(titleLabel);
            controlPanel.Controls.Add(graphTypeGroup);
            controlPanel.Controls.Add(vertexGroup);
            controlPanel.Controls.Add(edgeGroup);
            controlPanel.Controls.Add(removeButton);
            controlPanel.Controls.Add(saveButton);
            controlPanel.Controls.Add(loadButton);
            controlPanel.Controls.Add(exportMatrixButton);

            // Добавление на форму
            this.Controls.Add(graphCanvas);
            this.Controls.Add(logTextBox);
            this.Controls.Add(controlPanel);

            // Назначение событий
            addVertexButton.Click += AddVertexButton_Click;
            addEdgeButton.Click += AddEdgeButton_Click;
            removeButton.Click += RemoveButton_Click;
            saveButton.Click += SaveButton_Click;
            loadButton.Click += LoadButton_Click;
            exportMatrixButton.Click += ExportMatrixButton_Click;
            graphCanvas.VertexClicked += GraphCanvas_VertexClicked;
            graphCanvas.CanvasClicked += GraphCanvas_CanvasClicked;
            graphCanvas.EdgeClicked += GraphCanvas_EdgeClicked;
            undirectedRadio.CheckedChanged += GraphTypeChanged;
            directedRadio.CheckedChanged += GraphTypeChanged;
        }

        private void AddVertexButton_Click(object sender, EventArgs e)
        {
            addingVertex = true;
            addingEdge = false;
            firstVertexForEdge = null;
            Log("Режим добавления вершин. Кликните на холст для добавления вершины.");
        }

        private void AddEdgeButton_Click(object sender, EventArgs e)
        {
            addingVertex = false;
            addingEdge = true;
            firstVertexForEdge = null;
            Log("Режим добавления рёбер. Выберите первую вершину.");
        }

        private void GraphCanvas_VertexClicked(Vertex vertex)
        {
            if (addingVertex)
            {
                // Режим добавления вершин не требует клика на существующие вершины
                return;
            }

            if (addingEdge)
            {
                if (firstVertexForEdge == null)
                {
                    firstVertexForEdge = vertex;
                    vertex.Color = Color.Yellow;
                    Log($"Выбрана первая вершина: {vertex.Name}. Выберите вторую вершину.");
                }
                else
                {
                    if (firstVertexForEdge == vertex)
                    {
                        Log("Нельзя создать ребро из вершины в саму себя.");
                        firstVertexForEdge.Color = Color.LightBlue;
                        firstVertexForEdge = null;
                    }
                    else
                    {
                        // Проверяем, существует ли уже ребро между этими вершинами
                        var existingEdge = graphCanvas.Graph.GetEdge(firstVertexForEdge, vertex);
                        if (existingEdge != null)
                        {
                            Log($"Между вершинами {firstVertexForEdge.Name} и {vertex.Name} уже есть ребро.");
                        }

                        // Добавляем ребро
                        var edge = graphCanvas.Graph.AddEdge(firstVertexForEdge, vertex, (int)weightNumeric.Value);
                        if (edge != null)
                        {
                            Log($"Добавлено ребро: {firstVertexForEdge.Name} - {(graphCanvas.Graph.IsDirected ? ">" : "-")} {vertex.Name} (вес: {weightNumeric.Value})");
                        }

                        firstVertexForEdge.Color = Color.LightBlue;
                        firstVertexForEdge = null;
                    }
                }
                graphCanvas.UpdateGraph();
            }
            else
            {
                Log($"Выбрана вершина: {vertex.Name}");
            }
        }

        private void GraphCanvas_EdgeClicked(Edge edge)
        {
            Log($"Выбрано ребро: {edge.From.Name} - {(edge.IsDirected ? ">" : "-")} {edge.To.Name} (вес: {edge.Weight})");
        }

        private void GraphCanvas_CanvasClicked()
        {
            if (addingVertex)
            {
                var mousePos = graphCanvas.PointToClient(Cursor.Position);
                var vertexName = vertexNameTextBox.Text;
                if (string.IsNullOrEmpty(vertexName))
                    vertexName = $"V{graphCanvas.Graph.Vertices.Count + 1}";

                var vertex = graphCanvas.Graph.AddVertex(vertexName, mousePos);
                Log($"Добавлена вершина: {vertex.Name} в позиции ({mousePos.X}, {mousePos.Y})");
                graphCanvas.UpdateGraph();

                // Автоматически обновляем имя для следующей вершины
                vertexNameTextBox.Text = $"V{graphCanvas.Graph.Vertices.Count + 1}";
            }
            else
            {
                if (firstVertexForEdge != null)
                {
                    firstVertexForEdge.Color = Color.LightBlue;
                    firstVertexForEdge = null;
                    Log("Отмена выбора вершины для ребра.");
                    graphCanvas.UpdateGraph();
                }
            }
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (graphCanvas.SelectedVertex != null)
            {
                Log($"Удалена вершина: {graphCanvas.SelectedVertex.Name}");
                graphCanvas.Graph.RemoveVertex(graphCanvas.SelectedVertex);
                graphCanvas.ClearSelection();
                graphCanvas.UpdateGraph();
            }
            else if (graphCanvas.SelectedEdge != null)
            {
                Log($"Удалено ребро: {graphCanvas.SelectedEdge.From.Name} - {(graphCanvas.SelectedEdge.IsDirected ? ">" : "-")} {graphCanvas.SelectedEdge.To.Name}");
                graphCanvas.Graph.RemoveEdge(graphCanvas.SelectedEdge);
                graphCanvas.ClearSelection();
                graphCanvas.UpdateGraph();
            }
            else
            {
                Log("Ничего не выбрано для удаления.");
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Graph files (*.graph)|*.graph|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GraphFileHandler.SaveToFile(graphCanvas.Graph, dialog.FileName);
                    Log($"Граф сохранён в файл: {dialog.FileName}");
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
                    graphCanvas.UpdateGraph();
                    // Обновляем радиокнопки в соответствии с загруженным графом
                    if (graphCanvas.Graph.IsDirected)
                    {
                        directedRadio.Checked = true;
                    }
                    else
                    {
                        undirectedRadio.Checked = true;
                    }
                    Log($"Граф загружен из файла: {dialog.FileName}");
                }
            }
        }

        private void ExportMatrixButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GraphFileHandler.ExportToCsv(graphCanvas.Graph, dialog.FileName);
                    Log($"Матрица смежности экспортирована в файл: {dialog.FileName}");
                }
            }
        }

        private void GraphTypeChanged(object sender, EventArgs e)
        {
            bool wasDirected = graphCanvas.Graph.IsDirected;
            graphCanvas.Graph.IsDirected = directedRadio.Checked;

            if (wasDirected != graphCanvas.Graph.IsDirected)
            {
                // При смене типа графа очищаем все рёбра
                graphCanvas.Graph.Edges.Clear();
                Log($"Тип графа изменён: {(directedRadio.Checked ? "Направленный" : "Ненаправленный")}. Все рёбра удалены.");
            }
            else
            {
                Log($"Тип графа: {(directedRadio.Checked ? "Направленный" : "Ненаправленный")}");
            }

            graphCanvas.UpdateGraph();
        }

        private void Log(string message)
        {
            logTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            logTextBox.ScrollToCaret();
        }
    }
}