using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4_Builder_Var31
{
    public partial class Form1 : Form
    {
        private PlotBuilder currentBuilder;
        private PlotDirector director = new PlotDirector();
        private int currentStep = 0;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Лаб 4 — Патерн Будівельник (Графіки функцій, Варіант 31)";

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.AddRange(new string[]
            {
                "Лінійна функція (y = 2x + 1)",
                "Парабола (y = x² - 4)",
                "Синусоїда (y = sin(x))"
            });
            comboBox1.SelectedIndex = 0;

            InitBuilder();
        }

        private void InitBuilder()
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0: currentBuilder = new LinearPlotBuilder(); break;
                case 1: currentBuilder = new ParabolaPlotBuilder(); break;
                case 2: currentBuilder = new TrigPlotBuilder(); break;
            }
            currentBuilder.CreateNewPlot();
            currentStep = 0;
            listBox1.Items.Clear();
            listBox1.Items.Add("Обрано будівельника: " + currentBuilder.GetType().Name);
            DrawCurrentPlot();
        }

        private void DrawCurrentPlot()
        {
            if (pictureBox1.Width <= 0 || pictureBox1.Height <= 0) return;
            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                currentBuilder.GetPlot().Render(g, pictureBox1.Width, pictureBox1.Height);
            }
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = bmp;
        }

        // Кнопка 1: Покрокова побудова продукту
        private void button1_Click(object sender, EventArgs e)
        {
            if (currentStep >= 5)
            {
                MessageBox.Show("Усі 5 кроків побудови вже виконано! Натисніть «Скинути» або виберіть іншу функцію.");
                return;
            }

            currentStep++;
            string stepLog = "";

            switch (currentStep)
            {
                case 1: stepLog = currentBuilder.BuildTitleAndFormula(); break;
                case 2: stepLog = currentBuilder.BuildAxes(); break;
                case 3: stepLog = currentBuilder.BuildGrid(); break;
                case 4: stepLog = currentBuilder.BuildCurve(); break;
                case 5: stepLog = currentBuilder.BuildLegend(); break;
            }

            listBox1.Items.Add(stepLog);
            DrawCurrentPlot();
        }

        // Кнопка 2: Повна побудова через PlotDirector
        private void button2_Click(object sender, EventArgs e)
        {
            InitBuilder();
            director.SetBuilder(currentBuilder);
            director.ConstructFullPlot();
            currentStep = 5;

            listBox1.Items.Add("PlotDirector виконав усі 5 кроків автоматично.");
            DrawCurrentPlot();
        }

        // Кнопка 3: Скинути
        private void button3_Click(object sender, EventArgs e)
        {
            InitBuilder();
        }
    }
}
