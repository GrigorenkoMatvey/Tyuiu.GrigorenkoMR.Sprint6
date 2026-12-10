using Tyuiu.GrigorenkoMR.Sprint6.Task0.V11.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task0.V11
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
            int x = 2;

            double result = ds.Calculate(x);

            textBoxResult.Text = result.ToString("F3");
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
