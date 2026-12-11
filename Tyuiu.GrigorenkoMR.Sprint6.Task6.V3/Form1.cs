using System.IO;
using Tyuiu.GrigorenkoMR.Sprint6.Task6.V3.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task6.V3
{
    public partial class Form1 : Form
    {
        DataService ds = new DataService();
        string path = "";

        public Form1()
        {
            InitializeComponent();
            buttonDone.Enabled = false;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask.FileName;
                textBoxInput.Text = File.ReadAllText(path);
                textBoxOutput.Text = "";
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = ds.CollectTextFromFile(path);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
