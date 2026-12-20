namespace Tyuiu.DerikotEA.Sprint6.Task2.V27
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxTask_DEA = new GroupBox();
            labelCondition_DEA = new Label();
            groupBoxInput_DEA = new GroupBox();
            labelStart_DEA = new Label();
            textBoxStart_DEA = new TextBox();
            labelStop_DEA = new Label();
            textBoxStop_DEA = new TextBox();
            groupBoxOutput_DEA = new GroupBox();
            dataGridViewResult_DEA = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnY = new DataGridViewTextBoxColumn();
            buttonDone_DEA = new Button();
            buttonHelp_DEA = new Button();
            groupBoxTask_DEA.SuspendLayout();
            groupBoxInput_DEA.SuspendLayout();
            groupBoxOutput_DEA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DEA).BeginInit();
            SuspendLayout();

            groupBoxTask_DEA.Controls.Add(labelCondition_DEA);
            groupBoxTask_DEA.Location = new Point(12, 12);
            groupBoxTask_DEA.Size = new Size(520, 85);
            groupBoxTask_DEA.Text = "Условие";

            labelCondition_DEA.AutoSize = true;
            labelCondition_DEA.Location = new Point(15, 22);
            labelCondition_DEA.Text = "Вывести таблицу значений функции F(x) = (2x - 3) / (cos(x) - 2x) + 5x - sin(x)\nна диапазоне [-5; 5] с шагом 1 в DataGridView. При делении на ноль вернуть 0.";

            groupBoxInput_DEA.Controls.Add(textBoxStop_DEA);
            groupBoxInput_DEA.Controls.Add(labelStop_DEA);
            groupBoxInput_DEA.Controls.Add(textBoxStart_DEA);
            groupBoxInput_DEA.Controls.Add(labelStart_DEA);
            groupBoxInput_DEA.Location = new Point(12, 105);
            groupBoxInput_DEA.Size = new Size(210, 140);
            groupBoxInput_DEA.Text = "Ввод данных";

            labelStart_DEA.AutoSize = true;
            labelStart_DEA.Location = new Point(15, 35);
            labelStart_DEA.Text = "Старт шага:";

            textBoxStart_DEA.Location = new Point(110, 32);
            textBoxStart_DEA.Size = new Size(80, 23);
            textBoxStart_DEA.Text = "-5";

            labelStop_DEA.AutoSize = true;
            labelStop_DEA.Location = new Point(15, 80);
            labelStop_DEA.Text = "Конец шага:";

            textBoxStop_DEA.Location = new Point(110, 77);
            textBoxStop_DEA.Size = new Size(80, 23);
            textBoxStop_DEA.Text = "5";

            groupBoxOutput_DEA.Controls.Add(dataGridViewResult_DEA);
            groupBoxOutput_DEA.Location = new Point(232, 105);
            groupBoxOutput_DEA.Size = new Size(300, 220);
            groupBoxOutput_DEA.Text = "Результат";

            dataGridViewResult_DEA.AllowUserToAddRows = false;
            dataGridViewResult_DEA.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnY });
            dataGridViewResult_DEA.Location = new Point(15, 25);
            dataGridViewResult_DEA.ReadOnly = true;
            dataGridViewResult_DEA.RowHeadersVisible = false;
            dataGridViewResult_DEA.Size = new Size(270, 180);

            ColumnX.HeaderText = "X";
            ColumnX.Width = 110;
            ColumnY.HeaderText = "f(x)";
            ColumnY.Width = 130;

            buttonDone_DEA.Location = new Point(12, 255);
            buttonDone_DEA.Size = new Size(210, 32);
            buttonDone_DEA.Text = "Выполнить";
            buttonDone_DEA.Click += buttonDone_DEA_Click;

            buttonHelp_DEA.Location = new Point(12, 293);
            buttonHelp_DEA.Size = new Size(210, 32);
            buttonHelp_DEA.Text = "Справка";
            buttonHelp_DEA.Click += buttonHelp_DEA_Click;

            ClientSize = new Size(544, 338);
            Controls.Add(buttonHelp_DEA);
            Controls.Add(buttonDone_DEA);
            Controls.Add(groupBoxOutput_DEA);
            Controls.Add(groupBoxInput_DEA);
            Controls.Add(groupBoxTask_DEA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 2 | Вариант 27 | Дерикот Е. А.";
            groupBoxTask_DEA.ResumeLayout(false);
            groupBoxTask_DEA.PerformLayout();
            groupBoxInput_DEA.ResumeLayout(false);
            groupBoxInput_DEA.PerformLayout();
            groupBoxOutput_DEA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DEA).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_DEA;
        private Label labelCondition_DEA;
        private GroupBox groupBoxInput_DEA;
        private Label labelStart_DEA;
        private TextBox textBoxStart_DEA;
        private Label labelStop_DEA;
        private TextBox textBoxStop_DEA;
        private GroupBox groupBoxOutput_DEA;
        private DataGridView dataGridViewResult_DEA;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnY;
        private Button buttonDone_DEA;
        private Button buttonHelp_DEA;
    }
}
