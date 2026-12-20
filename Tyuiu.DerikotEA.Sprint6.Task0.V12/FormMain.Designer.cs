namespace Tyuiu.DerikotEA.Sprint6.Task0.V12
{
    partial class FormMain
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
            groupBoxTask_DEA = new GroupBox();
            labelCondition_DEA = new Label();
            groupBoxInput_DEA = new GroupBox();
            labelVarX_DEA = new Label();
            textBoxVarX_DEA = new TextBox();
            groupBoxOutput_DEA = new GroupBox();
            textBoxResult_DEA = new TextBox();
            buttonDone_DEA = new Button();
            buttonHelp_DEA = new Button();
            groupBoxTask_DEA.SuspendLayout();
            groupBoxInput_DEA.SuspendLayout();
            groupBoxOutput_DEA.SuspendLayout();
            SuspendLayout();

            groupBoxTask_DEA.Controls.Add(labelCondition_DEA);
            groupBoxTask_DEA.Location = new Point(12, 12);
            groupBoxTask_DEA.Name = "groupBoxTask_DEA";
            groupBoxTask_DEA.Size = new Size(460, 95);
            groupBoxTask_DEA.TabIndex = 0;
            groupBoxTask_DEA.TabStop = false;
            groupBoxTask_DEA.Text = "Условие";

            labelCondition_DEA.AutoSize = true;
            labelCondition_DEA.Location = new Point(15, 25);
            labelCondition_DEA.Name = "labelCondition_DEA";
            labelCondition_DEA.Size = new Size(420, 50);
            labelCondition_DEA.TabIndex = 0;
            labelCondition_DEA.Text = "Вычислить значение выражения y(x) = (x^2 + 1) / Sqrt(4x^2 - 3)\nпри x = 3. Результат округлить до трёх знаков после запятой.";

            groupBoxInput_DEA.Controls.Add(textBoxVarX_DEA);
            groupBoxInput_DEA.Controls.Add(labelVarX_DEA);
            groupBoxInput_DEA.Location = new Point(12, 115);
            groupBoxInput_DEA.Name = "groupBoxInput_DEA";
            groupBoxInput_DEA.Size = new Size(220, 95);
            groupBoxInput_DEA.TabIndex = 1;
            groupBoxInput_DEA.TabStop = false;
            groupBoxInput_DEA.Text = "Ввод данных";

            labelVarX_DEA.AutoSize = true;
            labelVarX_DEA.Location = new Point(15, 42);
            labelVarX_DEA.Name = "labelVarX_DEA";
            labelVarX_DEA.Size = new Size(78, 15);
            labelVarX_DEA.TabIndex = 0;
            labelVarX_DEA.Text = "Переменная X:";

            textBoxVarX_DEA.Location = new Point(110, 39);
            textBoxVarX_DEA.Name = "textBoxVarX_DEA";
            textBoxVarX_DEA.Size = new Size(90, 23);
            textBoxVarX_DEA.TabIndex = 1;
            textBoxVarX_DEA.Text = "3";
            textBoxVarX_DEA.KeyPress += textBoxVarX_DEA_KeyPress;

            groupBoxOutput_DEA.Controls.Add(textBoxResult_DEA);
            groupBoxOutput_DEA.Location = new Point(252, 115);
            groupBoxOutput_DEA.Name = "groupBoxOutput_DEA";
            groupBoxOutput_DEA.Size = new Size(220, 95);
            groupBoxOutput_DEA.TabIndex = 2;
            groupBoxOutput_DEA.TabStop = false;
            groupBoxOutput_DEA.Text = "Результат";

            textBoxResult_DEA.Location = new Point(15, 39);
            textBoxResult_DEA.Name = "textBoxResult_DEA";
            textBoxResult_DEA.ReadOnly = true;
            textBoxResult_DEA.Size = new Size(190, 23);
            textBoxResult_DEA.TabIndex = 0;

            buttonDone_DEA.Location = new Point(12, 222);
            buttonDone_DEA.Name = "buttonDone_DEA";
            buttonDone_DEA.Size = new Size(340, 35);
            buttonDone_DEA.TabIndex = 3;
            buttonDone_DEA.Text = "Выполнить";
            buttonDone_DEA.UseVisualStyleBackColor = true;
            buttonDone_DEA.Click += buttonDone_DEA_Click;

            buttonHelp_DEA.Location = new Point(362, 222);
            buttonHelp_DEA.Name = "buttonHelp_DEA";
            buttonHelp_DEA.Size = new Size(110, 35);
            buttonHelp_DEA.TabIndex = 4;
            buttonHelp_DEA.Text = "Справка";
            buttonHelp_DEA.UseVisualStyleBackColor = true;
            buttonHelp_DEA.Click += buttonHelp_DEA_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 271);
            Controls.Add(buttonHelp_DEA);
            Controls.Add(buttonDone_DEA);
            Controls.Add(groupBoxOutput_DEA);
            Controls.Add(groupBoxInput_DEA);
            Controls.Add(groupBoxTask_DEA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 0 | Вариант 12 | Дерикот Е. А.";
            groupBoxTask_DEA.ResumeLayout(false);
            groupBoxTask_DEA.PerformLayout();
            groupBoxInput_DEA.ResumeLayout(false);
            groupBoxInput_DEA.PerformLayout();
            groupBoxOutput_DEA.ResumeLayout(false);
            groupBoxOutput_DEA.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_DEA;
        private Label labelCondition_DEA;
        private GroupBox groupBoxInput_DEA;
        private Label labelVarX_DEA;
        private TextBox textBoxVarX_DEA;
        private GroupBox groupBoxOutput_DEA;
        private TextBox textBoxResult_DEA;
        private Button buttonDone_DEA;
        private Button buttonHelp_DEA;
    }
}
