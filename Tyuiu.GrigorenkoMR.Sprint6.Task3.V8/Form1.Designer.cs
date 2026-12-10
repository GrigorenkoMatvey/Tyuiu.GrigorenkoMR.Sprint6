namespace Tyuiu.GrigorenkoMR.Sprint6.Task3.V8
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
            dataGridViewInput = new DataGridView();
            groupBoxOutput = new GroupBox();
            dataGridViewOutput = new DataGridView();
            buttonDone = new Button();
            buttonHelp = new Button();
            groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).BeginInit();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput).BeginInit();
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
            textBoxCondition.Size = new Size(680, 115);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в четвертой строке на 0.\r\nРезультат вывести в DataGridView.\r\nГрафический интерфейс оформить по шаблону из лекции.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(dataGridViewInput);
            groupBoxInput.Location = new Point(20, 150);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(260, 195);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Данные";
            // 
            // dataGridViewInput
            // 
            dataGridViewInput.AllowUserToAddRows = false;
            dataGridViewInput.AllowUserToDeleteRows = false;
            dataGridViewInput.AllowUserToResizeColumns = false;
            dataGridViewInput.AllowUserToResizeRows = false;
            dataGridViewInput.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput.Location = new Point(15, 25);
            dataGridViewInput.Name = "dataGridViewInput";
            dataGridViewInput.ReadOnly = true;
            dataGridViewInput.RowHeadersVisible = false;
            dataGridViewInput.Size = new Size(230, 155);
            dataGridViewInput.TabIndex = 0;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(dataGridViewOutput);
            groupBoxOutput.Location = new Point(300, 150);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(400, 195);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Результат";
            // 
            // dataGridViewOutput
            // 
            dataGridViewOutput.AllowUserToAddRows = false;
            dataGridViewOutput.AllowUserToDeleteRows = false;
            dataGridViewOutput.AllowUserToResizeColumns = false;
            dataGridViewOutput.AllowUserToResizeRows = false;
            dataGridViewOutput.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput.Location = new Point(20, 25);
            dataGridViewOutput.Name = "dataGridViewOutput";
            dataGridViewOutput.ReadOnly = true;
            dataGridViewOutput.RowHeadersVisible = false;
            dataGridViewOutput.Size = new Size(230, 155);
            dataGridViewOutput.TabIndex = 0;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(575, 365);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(20, 365);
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
            ClientSize = new Size(720, 420);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 8 | Григоренко М. Р.";
            Load += Form1_Load;
            groupBoxInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput).EndInit();
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxCondition;
        private GroupBox groupBoxInput;
        private DataGridView dataGridViewInput;
        private GroupBox groupBoxOutput;
        private DataGridView dataGridViewOutput;
        private Button buttonDone;
        private Button buttonHelp;
    }
}
