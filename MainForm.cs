using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraphApp
{
    public partial class MainForm : Form
    {
        private Panel mainPanel;

        public MainForm()
        {
            InitializeComponent();
            SetupInterface();
        }

        private void SetupInterface()
        {
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Graph Algorithms Application";

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(45, 45, 48)
            };

            var titleLabel = new Label
            {
                Text = "Графы",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(400, 50),
                Location = new Point(300, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnEditor = CreateButton("Редактор графов", 100);
            var btnBfsDfs = CreateButton("Обход графа (BFS/DFS)", 160);
            var btnMaxFlow = CreateButton("Максимальный поток", 220);
            var btnMST = CreateButton("Минимальное остовное дерево", 280);
            var btnShortestPath = CreateButton("Кратчайший путь", 340);

            btnEditor.Click += (s, e) => new Forms.GraphEditorForm().Show();
            btnBfsDfs.Click += (s, e) => new Forms.BfsDfsForm().Show();
            btnMaxFlow.Click += (s, e) => new Forms.MaxFlowForm().Show();
            btnMST.Click += (s, e) => new Forms.MinimumSpanningTreeForm().Show();
            btnShortestPath.Click += (s, e) => new Forms.ShortestPathForm().Show();

            mainPanel.Controls.Add(titleLabel);
            mainPanel.Controls.Add(btnEditor);
            mainPanel.Controls.Add(btnBfsDfs);
            mainPanel.Controls.Add(btnMaxFlow);
            mainPanel.Controls.Add(btnMST);
            mainPanel.Controls.Add(btnShortestPath);

            this.Controls.Add(mainPanel);
        }

        private Button CreateButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Size = new Size(250, 40),
                Location = new Point(375, top),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }
    }
}