namespace Tyuiu.GrigorenkoMR.Sprint6.Task6.V3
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
            textBoxIn = new TextBox();
            groupBoxOutput = new GroupBox();
            textBoxOut = new TextBox();
            buttonOpenFile = new Button();
            buttonHelp = new Button();
            buttonDone = new Button();
            openFileDialogTask = new OpenFileDialog();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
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
            textBoxCondition.Size = new Size(860, 95);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Дан файл InPutFileTask6V3.txt, который может находиться в любом месте на диске.\r\nЗагрузить файл в textBoxIn через openFileDialog.\r\nВывести слова, в которых встречается r, в результирующую строку.\r\nГрафический интерфейс пользователя оформить по образцу как в лекции.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(textBoxIn);
            groupBoxInput.Location = new Point(20, 130);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(430, 250);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Исходный файл";
            // 
            // textBoxIn
            // 
            textBoxIn.Font = new Font("Consolas", 9F);
            textBoxIn.Location = new Point(15, 25);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ReadOnly = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(400, 210);
            textBoxIn.TabIndex = 0;
            textBoxIn.WordWrap = false;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxOut);
            groupBoxOutput.Location = new Point(465, 130);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(415, 250);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Результат";
            // 
            // textBoxOut
            // 
            textBoxOut.Font = new Font("Consolas", 9F);
            textBoxOut.Location = new Point(15, 25);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(385, 210);
            textBoxOut.TabIndex = 0;
            textBoxOut.WordWrap = false;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(20, 395);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(150, 35);
            buttonOpenFile.TabIndex = 3;
            buttonOpenFile.Text = "Загрузить файл";
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(185, 395);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(125, 35);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(755, 395);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 5;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialogTask.Title = "Выберите файл";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 450);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(buttonOpenFile);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 3 | Григоренко М. Р.";
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxCondition;
        private GroupBox groupBoxInput;
        private TextBox textBoxIn;
        private GroupBox groupBoxOutput;
        private TextBox textBoxOut;
        private Button buttonOpenFile;
        private Button buttonHelp;
        private Button buttonDone;
        private OpenFileDialog openFileDialogTask;
    }
}
