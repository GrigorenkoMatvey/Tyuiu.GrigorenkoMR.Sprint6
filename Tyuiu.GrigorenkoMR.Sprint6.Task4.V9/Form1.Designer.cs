using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task4.V9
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
            textBoxCondition = new TextBox();
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            groupBoxOutput = new GroupBox();
            textBoxResult = new TextBox();
            groupBoxChart = new GroupBox();
            chartOutput = new Chart();
            buttonDone = new Button();
            buttonSave = new Button();
            buttonHelp = new Button();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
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
            textBoxCondition.Size = new Size(860, 115);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Написать программу, которая выводит таблицу значений функции\r\nF(x) = (2x - 3) / (cos(x) - 2x) + 5x - sin(x)\r\nна диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть значение 0.\r\nЗначения округлить до двух знаков после запятой.\r\nРезультат вывести в TextBox, построить график функции и сохранить в файл OutPutFileTask4V9.txt по нажатию кнопки.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Location = new Point(20, 150);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(255, 90);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Исходные данные";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(15, 25);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(58, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Начало:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(90, 22);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(150, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Location = new Point(15, 55);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(44, 15);
            labelStop.TabIndex = 2;
            labelStop.Text = "Конец:";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(90, 52);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(150, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(287, 150);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(300, 310);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Результат";
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Consolas", 9F);
            textBoxResult.Location = new Point(15, 25);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(270, 270);
            textBoxResult.TabIndex = 0;
            textBoxResult.WordWrap = false;
            // 
            // groupBoxChart
            // 
            groupBoxChart.Controls.Add(chartOutput);
            groupBoxChart.Location = new Point(600, 150);
            groupBoxChart.Name = "groupBoxChart";
            groupBoxChart.Size = new Size(280, 310);
            groupBoxChart.TabIndex = 3;
            groupBoxChart.TabStop = false;
            groupBoxChart.Text = "График";
            // 
            // chartOutput
            // 
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.Title = "x";
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.Title = "F(x)";
            chartArea.Name = "chartArea";
            chartOutput.ChartAreas.Add(chartArea);
            chartOutput.Dock = DockStyle.Fill;
            chartOutput.Location = new Point(3, 19);
            chartOutput.Name = "chartOutput";
            chartOutput.Size = new Size(274, 288);
            chartOutput.TabIndex = 0;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(755, 475);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(160, 475);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(125, 35);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(20, 475);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(125, 35);
            buttonHelp.TabIndex = 6;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 530);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSave);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxChart);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 9 | Григоренко М. Р.";
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            groupBoxChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartOutput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxCondition;
        private GroupBox groupBoxInput;
        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelStop;
        private TextBox textBoxStop;
        private GroupBox groupBoxOutput;
        private TextBox textBoxResult;
        private GroupBox groupBoxChart;
        private Chart chartOutput;
        private Button buttonDone;
        private Button buttonSave;
        private Button buttonHelp;
    }
}
