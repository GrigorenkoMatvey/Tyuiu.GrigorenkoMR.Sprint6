using Tyuiu.GrigorenkoMR.Sprint6.Task2.V4.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task2.V4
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

            dataGridViewResult.Rows.Clear();
            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                dataGridViewResult.Rows.Add(x.ToString(), values[i].ToString("F2"));
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
