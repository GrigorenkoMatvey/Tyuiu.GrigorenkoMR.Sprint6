using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.GrigorenkoMR.Sprint6.Task4.V9.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task4.V9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int startValue = Convert.ToInt32(textBoxStart.Text);
            int stopValue = Convert.ToInt32(textBoxStop.Text);

            double[] values = ds.GetMassFunction(startValue, stopValue);

            string text = "  x        F(x)" + Environment.NewLine;
            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                text = text + $"{x,3}   {values[i],8:F2}" + Environment.NewLine;
            }

            textBoxResult.Text = text;

            chartOutput.Series.Clear();
            Series series = new Series("F(x)");
            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 2;

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                series.Points.AddXY(x, values[i]);
            }

            chartOutput.Series.Add(series);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V9.txt");
            File.WriteAllText(path, textBoxResult.Text);
            MessageBox.Show("Файл сохранён: " + path, "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
