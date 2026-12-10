using Tyuiu.GrigorenkoMR.Sprint6.Task1.V10.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task1.V10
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
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
