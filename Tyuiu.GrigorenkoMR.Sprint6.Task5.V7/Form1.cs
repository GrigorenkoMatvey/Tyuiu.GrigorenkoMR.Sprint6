using System.IO;
using Tyuiu.GrigorenkoMR.Sprint6.Task5.V7.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task5.V7
{
    public partial class Form1 : Form
    {
        string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask5V7.txt");

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден: " + path, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataService ds = new DataService();
            double[] values = ds.LoadFromDataFile(path);

            dataGridViewResult.Rows.Clear();
            chartOutput.Series[0].Points.Clear();

            for (int i = 0; i < values.Length; i++)
            {
                dataGridViewResult.Rows.Add((i + 1).ToString(), values[i].ToString("F3"));
                chartOutput.Series[0].Points.AddXY(i + 1, values[i]);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
