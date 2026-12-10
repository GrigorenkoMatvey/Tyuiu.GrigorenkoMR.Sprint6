namespace Tyuiu.GrigorenkoMR.Sprint6.Task2.V4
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
            textBoxCondition = new TextBox();
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            groupBoxOutput = new GroupBox();
            dataGridViewResult = new DataGridView();
            columnX = new DataGridViewTextBoxColumn();
            columnF = new DataGridViewTextBoxColumn();
            buttonDone = new Button();
            buttonHelp = new Button();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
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
            textBoxCondition.Size = new Size(680, 135);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Написать программу, которая выводит таблицу значений функции\r\nF(x) = (5x + 2.5) / (sin(x) + 2) + 2x + 2\r\nна диапазоне [-5; 5] с шагом 1.\r\nПри делении на ноль вернуть значение 0.\r\nЗначения занести в DataGridView.\r\nЗначения округлить до двух знаков после запятой.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Location = new Point(20, 170);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(220, 90);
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
            textBoxStart.Size = new Size(110, 23);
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
            textBoxStop.Size = new Size(110, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(dataGridViewResult);
            groupBoxOutput.Location = new Point(255, 170);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(445, 320);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Результат";
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Columns.AddRange(new DataGridViewColumn[] { columnX, columnF });
            dataGridViewResult.Location = new Point(15, 25);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.RowTemplate.Height = 25;
            dataGridViewResult.Size = new Size(415, 280);
            dataGridViewResult.TabIndex = 0;
            // 
            // columnX
            // 
            columnX.HeaderText = "x";
            columnX.Name = "columnX";
            columnX.ReadOnly = true;
            // 
            // columnF
            // 
            columnF.HeaderText = "F(x)";
            columnF.Name = "columnF";
            columnF.ReadOnly = true;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(575, 505);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(20, 505);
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
            ClientSize = new Size(720, 565);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 4 | Григоренко М. Р.";
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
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
        private DataGridView dataGridViewResult;
        private DataGridViewTextBoxColumn columnX;
        private DataGridViewTextBoxColumn columnF;
        private Button buttonDone;
        private Button buttonHelp;
    }
}
