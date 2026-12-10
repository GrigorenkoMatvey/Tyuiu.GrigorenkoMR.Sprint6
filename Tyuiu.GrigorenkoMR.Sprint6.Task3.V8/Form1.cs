using Tyuiu.GrigorenkoMR.Sprint6.Task3.V8.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task3.V8
{
    public partial class Form1 : Form
    {
        int[,] matrix =
        {
            { -10, 10, -7, 19, 6 },
            { 15, -13, -19, 9, 1 },
            { -20, -15, -6, 8, -4 },
            { 10, 18, -5, 9, -6 },
            { 16, -10, 4, 15, 16 }
        };
        int size = 5;
        DataService ds = new DataService();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupDataGridView(dataGridViewInput);
            SetupDataGridView(dataGridViewOutput);
            DisplayMatrix(matrix, dataGridViewInput);
        }

        private void SetupDataGridView(DataGridView dgv)
        {
            dgv.ColumnCount = size;
            dgv.RowCount = size;
            dgv.AllowUserToAddRows = false;
            dgv.ColumnHeadersVisible = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;

            for (int i = 0; i < size; i++)
            {
                dgv.Columns[i].Width = 40;
            }

            for (int i = 0; i < size; i++)
            {
                dgv.Rows[i].Height = 30;
            }
        }

        private void DisplayMatrix(int[,] matrix, DataGridView dgv)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    dgv.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] result = ds.Calculate(matrix);
            DisplayMatrix(result, dataGridViewOutput);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИСПб - 26 - 1 Григоренко Матвей Романович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
