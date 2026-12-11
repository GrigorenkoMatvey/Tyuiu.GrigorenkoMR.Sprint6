using System.IO;
using Tyuiu.GrigorenkoMR.Sprint6.Task7.V24.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task7.V24
{
    public partial class Form1 : Form
    {
        DataService ds = new DataService();
        string path = "";
        int[,] outputMatrix = new int[0, 0];

        public Form1()
        {
            InitializeComponent();
            buttonDone.Enabled = false;
            buttonSave.Enabled = false;
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask.FileName;
                int[,] matrix = ds.ReadSourceMatrix(path);
                DisplayMatrix(matrix, dataGridViewIn);
                dataGridViewOut.Rows.Clear();
                dataGridViewOut.Columns.Clear();
                buttonDone.Enabled = true;
                buttonSave.Enabled = false;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            outputMatrix = ds.GetMatrix(path);
            DisplayMatrix(outputMatrix, dataGridViewOut);
            buttonSave.Enabled = true;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (saveFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                string[] lines = new string[outputMatrix.GetLength(0)];

                for (int i = 0; i < outputMatrix.GetLength(0); i++)
                {
                    string line = "";
                    for (int j = 0; j < outputMatrix.GetLength(1); j++)
                    {
                        if (j > 0)
                        {
                            line = line + ";";
                        }
                        line = line + outputMatrix[i, j];
                    }
                    lines[i] = line;
                }

                File.WriteAllLines(saveFileDialogTask.FileName, lines);
                MessageBox.Show("Файл сохранён: " + saveFileDialogTask.FileName, "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DisplayMatrix(int[,] matrix, DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersVisible = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnCount = matrix.GetLength(1);
            dgv.RowCount = matrix.GetLength(0);

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                dgv.Columns[j].Width = 40;
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                dgv.Rows[i].Height = 25;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dgv.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
