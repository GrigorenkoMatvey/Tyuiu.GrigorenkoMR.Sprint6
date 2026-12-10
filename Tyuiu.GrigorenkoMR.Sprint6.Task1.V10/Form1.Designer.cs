namespace Tyuiu.GrigorenkoMR.Sprint6.Task1.V10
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
            textBoxResult = new TextBox();
            buttonDone = new Button();
            buttonHelp = new Button();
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
            textBoxCondition.Size = new Size(680, 125);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Написать программу, которая выводит таблицу значений функции\r\nF(x) = sin(x) + 2/(3x+0.5) – 2cos(x) * 2x\r\nна диапазоне [-5; 5] с шагом 1.\r\nПри делении на ноль вернуть значение 0.\r\nРезультат вывести в TextBox.\r\nЗначения округлить до двух знаков после запятой.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Location = new Point(20, 160);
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
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(255, 160);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(445, 285);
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
            textBoxResult.Size = new Size(415, 245);
            textBoxResult.TabIndex = 0;
            textBoxResult.WordWrap = false;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(575, 460);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(20, 460);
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
            ClientSize = new Size(720, 520);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 10 | Григоренко М. Р.";
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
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
        private Button buttonDone;
        private Button buttonHelp;
    }
}
