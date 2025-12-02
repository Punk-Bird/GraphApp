using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GraphApp.Controls;
using GraphApp.GraphModel;

namespace GraphApp.Forms
{
    public abstract class AlgorithmStepForm : Form
    {
        protected GraphCanvas graphCanvas;
        protected TextBox logTextBox;
        protected Button nextStepButton;
        protected Button previousStepButton;
        protected Button autoStepButton;
        protected Button resetButton;
        protected System.Windows.Forms.Timer autoStepTimer;

        protected List<AlgorithmStep> steps = new List<AlgorithmStep>();
        protected int currentStepIndex = -1;
        protected bool isAlgorithmRunning = false;

        public AlgorithmStepForm()
        {
            autoStepTimer = new System.Windows.Forms.Timer();
            autoStepTimer.Interval = 1500; // 1.5 секунды между шагами
            autoStepTimer.Tick += AutoStepTimer_Tick;
        }

        protected abstract void RunAlgorithm();

        protected void InitializeStepControls(Panel controlPanel)
        {
            var stepGroup = new GroupBox
            {
                Text = "Управление шагами",
                Location = new Point(10, 400),
                Size = new Size(280, 150)
            };

            previousStepButton = new Button
            {
                Text = "← Предыдущий шаг",
                Location = new Point(10, 25),
                Size = new Size(120, 35),
                Enabled = false
            };

            nextStepButton = new Button
            {
                Text = "Следующий шаг →",
                Location = new Point(140, 25),
                Size = new Size(120, 35),
                Enabled = false
            };

            autoStepButton = new Button
            {
                Text = "Авто-шаг",
                Location = new Point(10, 70),
                Size = new Size(120, 35),
                BackColor = Color.LightGreen
            };

            var stepDelayLabel = new Label
            {
                Text = "Задержка (мс):",
                Location = new Point(140, 75),
                Size = new Size(70, 25)
            };

            var stepDelayNumeric = new NumericUpDown
            {
                Location = new Point(220, 75),
                Size = new Size(50, 25),
                Minimum = 500,
                Maximum = 3000,
                Value = 1500,
                Increment = 100
            };

            resetButton = new Button
            {
                Text = "Сбросить",
                Location = new Point(10, 110),
                Size = new Size(250, 35),
                BackColor = Color.LightCoral
            };

            previousStepButton.Click += PreviousStepButton_Click;
            nextStepButton.Click += NextStepButton_Click;
            autoStepButton.Click += AutoStepButton_Click;
            resetButton.Click += ResetButton_Click;
            stepDelayNumeric.ValueChanged += (s, e) =>
            {
                autoStepTimer.Interval = (int)stepDelayNumeric.Value;
            };

            stepGroup.Controls.Add(previousStepButton);
            stepGroup.Controls.Add(nextStepButton);
            stepGroup.Controls.Add(autoStepButton);
            stepGroup.Controls.Add(stepDelayLabel);
            stepGroup.Controls.Add(stepDelayNumeric);
            stepGroup.Controls.Add(resetButton);

            controlPanel.Controls.Add(stepGroup);
        }

        protected void AddStep(string description, Action visualAction = null)
        {
            var step = new AlgorithmStep
            {
                Description = description,
                VisualAction = visualAction,
                VertexColors = new Dictionary<Vertex, Color>(),
                EdgeColors = new Dictionary<Edge, Color>()
            };

            // Сохраняем текущие цвета
            foreach (var vertex in graphCanvas.Graph.Vertices)
            {
                step.VertexColors[vertex] = vertex.Color;
            }

            foreach (var edge in graphCanvas.Graph.Edges)
            {
                step.EdgeColors[edge] = edge.Color;
            }

            steps.Add(step);
        }

        protected void ApplyStep(int stepIndex)
        {
            if (stepIndex < 0 || stepIndex >= steps.Count)
                return;

            var step = steps[stepIndex];

            // Применяем сохранённые цвета
            foreach (var kvp in step.VertexColors)
            {
                kvp.Key.Color = kvp.Value;
            }

            foreach (var kvp in step.EdgeColors)
            {
                kvp.Key.Color = kvp.Value;
            }

            // Выполняем визуальное действие если есть
            step.VisualAction?.Invoke();

            // Обновляем графику
            graphCanvas.UpdateGraph();

            // Добавляем описание в лог
            logTextBox.AppendText($"[Шаг {stepIndex + 1}] {step.Description}\r\n");
            logTextBox.ScrollToCaret();

            // Обновляем состояние кнопок
            previousStepButton.Enabled = stepIndex > 0;
            nextStepButton.Enabled = stepIndex < steps.Count - 1;
            autoStepButton.Text = isAlgorithmRunning ? "Стоп" : "Авто-шаг";
            autoStepButton.BackColor = isAlgorithmRunning ? Color.LightCoral : Color.LightGreen;
        }

        private void PreviousStepButton_Click(object sender, EventArgs e)
        {
            if (currentStepIndex > 0)
            {
                currentStepIndex--;
                ApplyStep(currentStepIndex);
            }
        }

        private void NextStepButton_Click(object sender, EventArgs e)
        {
            if (currentStepIndex < steps.Count - 1)
            {
                currentStepIndex++;
                ApplyStep(currentStepIndex);
            }
        }

        private void AutoStepButton_Click(object sender, EventArgs e)
        {
            if (isAlgorithmRunning)
            {
                StopAutoStep();
            }
            else
            {
                StartAutoStep();
            }
        }

        private void StartAutoStep()
        {
            isAlgorithmRunning = true;
            autoStepButton.Text = "Стоп";
            autoStepButton.BackColor = Color.LightCoral;
            autoStepTimer.Start();
        }

        private void StopAutoStep()
        {
            isAlgorithmRunning = false;
            autoStepButton.Text = "Авто-шаг";
            autoStepButton.BackColor = Color.LightGreen;
            autoStepTimer.Stop();
        }

        private void AutoStepTimer_Tick(object sender, EventArgs e)
        {
            if (currentStepIndex < steps.Count - 1)
            {
                currentStepIndex++;
                ApplyStep(currentStepIndex);
            }
            else
            {
                StopAutoStep();
            }
        }

        protected void ResetButton_Click(object sender, EventArgs e)
        {
            ResetAlgorithm();
        }

        protected virtual void ResetAlgorithm()
        {
            StopAutoStep();
            steps.Clear();
            currentStepIndex = -1;
            graphCanvas.Graph.ClearColors();
            graphCanvas.UpdateGraph();
            logTextBox.Clear();
            previousStepButton.Enabled = false;
            nextStepButton.Enabled = false;
            autoStepButton.Text = "Авто-шаг";
            autoStepButton.BackColor = Color.LightGreen;
        }

        protected class AlgorithmStep
        {
            public string Description { get; set; }
            public Action VisualAction { get; set; }
            public Dictionary<Vertex, Color> VertexColors { get; set; }
            public Dictionary<Edge, Color> EdgeColors { get; set; }
        }
    }
}