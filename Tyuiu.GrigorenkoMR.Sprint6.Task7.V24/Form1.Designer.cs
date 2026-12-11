namespace Tyuiu.GrigorenkoMR.Sprint6.Task7.V24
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
            dataGridViewIn = new DataGridView();
            groupBoxOutput = new GroupBox();
            dataGridViewOut = new DataGridView();
            buttonOpen = new Button();
            buttonHelp = new Button();
            buttonDone = new Button();
            buttonSave = new Button();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogTask = new SaveFileDialog();
            groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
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
            textBoxCondition.Size = new Size(940, 100);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Дан файл InPutFileTask7V24.csv, в котором хранится матрица целочисленных значений.\r\nЗагрузить файл через openFileDialog в объект dataGridViewIn.\r\nИзменить во второй строке четные элементы на 1.\r\nРезультат вывести в объект dataGridViewOut.\r\nСохранить результат в файл OutPutFileTask7.csv через saveFileDialog.\r\nГрафический интерфейс пользователя оформить по образцу как в лекции.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(dataGridViewIn);
            groupBoxInput.Location = new Point(20, 135);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(470, 330);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Исходная матрица";
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.AllowUserToDeleteRows = false;
            dataGridViewIn.AllowUserToResizeColumns = false;
            dataGridViewIn.AllowUserToResizeRows = false;
            dataGridViewIn.BackgroundColor = Color.White;
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.ColumnHeadersVisible = false;
            dataGridViewIn.GridColor = Color.Gray;
            dataGridViewIn.Location = new Point(15, 25);
            dataGridViewIn.MultiSelect = false;
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.ReadOnly = true;
            dataGridViewIn.RowHeadersVisible = false;
            dataGridViewIn.ScrollBars = ScrollBars.Both;
            dataGridViewIn.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewIn.Size = new Size(440, 290);
            dataGridViewIn.TabIndex = 0;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(dataGridViewOut);
            groupBoxOutput.Location = new Point(510, 135);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(470, 330);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Результат";
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.AllowUserToDeleteRows = false;
            dataGridViewOut.AllowUserToResizeColumns = false;
            dataGridViewOut.AllowUserToResizeRows = false;
            dataGridViewOut.BackgroundColor = Color.White;
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.ColumnHeadersVisible = false;
            dataGridViewOut.GridColor = Color.Gray;
            dataGridViewOut.Location = new Point(15, 25);
            dataGridViewOut.MultiSelect = false;
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.ReadOnly = true;
            dataGridViewOut.RowHeadersVisible = false;
            dataGridViewOut.ScrollBars = ScrollBars.Both;
            dataGridViewOut.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewOut.Size = new Size(440, 290);
            dataGridViewOut.TabIndex = 0;
            // 
            // buttonOpen
            // 
            buttonOpen.Location = new Point(20, 485);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(150, 35);
            buttonOpen.TabIndex = 3;
            buttonOpen.Text = "Загрузить файл";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(185, 485);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(125, 35);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonSave
            // 
            buttonSave.Enabled = false;
            buttonSave.Location = new Point(680, 485);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(130, 35);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonDone
            // 
            buttonDone.Enabled = false;
            buttonDone.Location = new Point(830, 485);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(130, 35);
            buttonDone.TabIndex = 6;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            openFileDialogTask.Title = "Выберите файл";
            // 
            // saveFileDialogTask
            // 
            saveFileDialogTask.AddExtension = true;
            saveFileDialogTask.DefaultExt = "csv";
            saveFileDialogTask.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            saveFileDialogTask.Title = "Сохранить файл";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 540);
            Controls.Add(buttonDone);
            Controls.Add(buttonSave);
            Controls.Add(buttonHelp);
            Controls.Add(buttonOpen);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 24 | Григоренко М. Р.";
            groupBoxInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxCondition;
        private GroupBox groupBoxInput;
        private DataGridView dataGridViewIn;
        private GroupBox groupBoxOutput;
        private DataGridView dataGridViewOut;
        private Button buttonOpen;
        private Button buttonHelp;
        private Button buttonDone;
        private Button buttonSave;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogTask;
    }
}
