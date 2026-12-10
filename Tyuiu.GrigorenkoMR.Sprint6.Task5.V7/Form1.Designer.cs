using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task5.V7
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ChartArea chartArea = new ChartArea();
            Series series = new Series("Значения");
            DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
            textBoxCondition = new TextBox();
            groupBoxTable = new GroupBox();
            dataGridViewResult = new DataGridView();
            columnNumber = new DataGridViewTextBoxColumn();
            columnValue = new DataGridViewTextBoxColumn();
            groupBoxChart = new GroupBox();
            chartOutput = new Chart();
            buttonDone = new Button();
            buttonHelp = new Button();
            groupBoxTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            groupBoxChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartOutput).BeginInit();
            SuspendLayout();
            // 
            // textBoxCondition
            // 
            textBoxCondition.BorderStyle = BorderStyle.FixedSingle;
            textBoxCondition.Font = new Font("Segoe UI", 9.5F);
            textBoxCondition.Location = new Point(20, 20);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.ReadOnly = true;
            textBoxCondition.Size = new Size(860, 100);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Прочитать данные из файла InPutDataFileTask5V7.txt.\r\nВывести в DataGridView все числа, больше 5.\r\nПостроить диаграмму по этим значениям.\r\nУ вещественных значений округлить до трёх знаков после запятой.\r\nГрафический интерфейс оформить по примеру из лекции.";
            // 
            // groupBoxTable
            // 
            groupBoxTable.Controls.Add(dataGridViewResult);
            groupBoxTable.Location = new Point(20, 135);
            groupBoxTable.Name = "groupBoxTable";
            groupBoxTable.Size = new Size(330, 320);
            groupBoxTable.TabIndex = 1;
            groupBoxTable.TabStop = false;
            groupBoxTable.Text = "Результат";
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Columns.AddRange(new DataGridViewColumn[] { columnNumber, columnValue });
            dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewResult.DefaultCellStyle = dataGridViewCellStyle;
            dataGridViewResult.Location = new Point(15, 25);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.RowTemplate.Height = 25;
            dataGridViewResult.Size = new Size(300, 280);
            dataGridViewResult.TabIndex = 0;
            // 
            // columnNumber
            // 
            columnNumber.HeaderText = "Номер";
            columnNumber.Name = "columnNumber";
            columnNumber.ReadOnly = true;
            // 
            // columnValue
            // 
            columnValue.HeaderText = "Значение";
            columnValue.Name = "columnValue";
            columnValue.ReadOnly = true;
            // 
            // groupBoxChart
            // 
            groupBoxChart.Controls.Add(chartOutput);
            groupBoxChart.Location = new Point(365, 135);
            groupBoxChart.Name = "groupBoxChart";
            groupBoxChart.Size = new Size(515, 320);
            groupBoxChart.TabIndex = 2;
            groupBoxChart.TabStop = false;
            groupBoxChart.Text = "Диаграмма";
            // 
            // chartOutput
            // 
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.Title = "Номер";
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.Title = "Значение";
            chartArea.Name = "chartArea";
            chartOutput.ChartAreas.Add(chartArea);
            chartOutput.Dock = DockStyle.Fill;
            chartOutput.Location = new Point(3, 19);
            chartOutput.Name = "chartOutput";
            chartOutput.Size = new Size(509, 298);
            chartOutput.TabIndex = 0;
            series.ChartType = SeriesChartType.Column;
            chartOutput.Series.Add(series);
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(755, 470);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(20, 470);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(125, 35);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 525);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxChart);
            Controls.Add(groupBoxTable);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 7 | Григоренко М. Р.";
            groupBoxTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            groupBoxChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartOutput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxCondition;
        private GroupBox groupBoxTable;
        private DataGridView dataGridViewResult;
        private DataGridViewTextBoxColumn columnNumber;
        private DataGridViewTextBoxColumn columnValue;
        private GroupBox groupBoxChart;
        private Chart chartOutput;
        private Button buttonDone;
        private Button buttonHelp;
    }
}
