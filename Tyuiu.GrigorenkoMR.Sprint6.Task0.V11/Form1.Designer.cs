namespace Tyuiu.GrigorenkoMR.Sprint6.Task0.V11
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
            labelX = new Label();
            textBoxX = new TextBox();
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
            textBoxCondition.Font = new Font("Segoe UI", 10F);
            textBoxCondition.Location = new Point(20, 20);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.ReadOnly = true;
            textBoxCondition.Size = new Size(560, 110);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Дано выражение F(x) = 1.6x³ – 2.1x² + 7x.\r\nВычислить его значение при x = 2.\r\nРезультат вывести в TextBox.\r\nОкруглить до трёх знаков после запятой.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelX);
            groupBoxInput.Controls.Add(textBoxX);
            groupBoxInput.Location = new Point(20, 145);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(180, 80);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Исходные данные";
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Location = new Point(15, 35);
            labelX.Name = "labelX";
            labelX.Size = new Size(20, 15);
            labelX.TabIndex = 0;
            labelX.Text = "x =";
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(45, 32);
            textBoxX.Name = "textBoxX";
            textBoxX.ReadOnly = true;
            textBoxX.Size = new Size(115, 23);
            textBoxX.TabIndex = 1;
            textBoxX.Text = "2";
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(220, 145);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(360, 80);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Результат";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(15, 32);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(330, 23);
            textBoxResult.TabIndex = 0;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(455, 245);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 35);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(20, 245);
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
            ClientSize = new Size(600, 300);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(textBoxCondition);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 11 | Григоренко М. Р.";
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxCondition;
        private GroupBox groupBoxInput;
        private Label labelX;
        private TextBox textBoxX;
        private GroupBox groupBoxOutput;
        private TextBox textBoxResult;
        private Button buttonDone;
        private Button buttonHelp;
    }
}
