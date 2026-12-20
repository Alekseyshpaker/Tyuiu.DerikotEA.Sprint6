namespace Tyuiu.DerikotEA.Sprint6.Task3.V21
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
            dataGridViewInput_DEA = new DataGridView();
            groupBoxOutput_DEA = new GroupBox();
            dataGridViewResult_DEA = new DataGridView();
            buttonDone_DEA = new Button();
            buttonHelp_DEA = new Button();
            groupBoxTask_DEA.SuspendLayout();
            groupBoxInput_DEA.SuspendLayout();
            groupBoxOutput_DEA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_DEA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DEA).BeginInit();
            SuspendLayout();

            groupBoxTask_DEA.Controls.Add(labelCondition_DEA);
            groupBoxTask_DEA.Location = new Point(12, 12);
            groupBoxTask_DEA.Size = new Size(560, 75);
            groupBoxTask_DEA.Text = "Условие";

            labelCondition_DEA.AutoSize = true;
            labelCondition_DEA.Location = new Point(15, 25);
            labelCondition_DEA.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию в первом столбце.\nРезультат вывести в DataGridView.";

            groupBoxInput_DEA.Controls.Add(dataGridViewInput_DEA);
            groupBoxInput_DEA.Location = new Point(12, 95);
            groupBoxInput_DEA.Size = new Size(272, 200);
            groupBoxInput_DEA.Text = "Исходный массив";

            dataGridViewInput_DEA.AllowUserToAddRows = false;
            dataGridViewInput_DEA.ColumnHeadersVisible = false;
            dataGridViewInput_DEA.Location = new Point(12, 25);
            dataGridViewInput_DEA.ReadOnly = true;
            dataGridViewInput_DEA.RowHeadersVisible = false;
            dataGridViewInput_DEA.Size = new Size(248, 160);

            groupBoxOutput_DEA.Controls.Add(dataGridViewResult_DEA);
            groupBoxOutput_DEA.Location = new Point(300, 95);
            groupBoxOutput_DEA.Size = new Size(272, 200);
            groupBoxOutput_DEA.Text = "Результат";

            dataGridViewResult_DEA.AllowUserToAddRows = false;
            dataGridViewResult_DEA.ColumnHeadersVisible = false;
            dataGridViewResult_DEA.Location = new Point(12, 25);
            dataGridViewResult_DEA.ReadOnly = true;
            dataGridViewResult_DEA.RowHeadersVisible = false;
            dataGridViewResult_DEA.Size = new Size(248, 160);

            buttonDone_DEA.Location = new Point(12, 305);
            buttonDone_DEA.Size = new Size(430, 35);
            buttonDone_DEA.Text = "Выполнить";
            buttonDone_DEA.Click += buttonDone_DEA_Click;

            buttonHelp_DEA.Location = new Point(452, 305);
            buttonHelp_DEA.Size = new Size(120, 35);
            buttonHelp_DEA.Text = "Справка";
            buttonHelp_DEA.Click += buttonHelp_DEA_Click;

            ClientSize = new Size(584, 352);
            Controls.Add(buttonHelp_DEA);
            Controls.Add(buttonDone_DEA);
            Controls.Add(groupBoxOutput_DEA);
            Controls.Add(groupBoxInput_DEA);
            Controls.Add(groupBoxTask_DEA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 3 | Вариант 21 | Дерикот Е. А.";
            Load += FormMain_Load;
            groupBoxTask_DEA.ResumeLayout(false);
            groupBoxTask_DEA.PerformLayout();
            groupBoxInput_DEA.ResumeLayout(false);
            groupBoxOutput_DEA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_DEA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DEA).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_DEA;
        private Label labelCondition_DEA;
        private GroupBox groupBoxInput_DEA;
        private DataGridView dataGridViewInput_DEA;
        private GroupBox groupBoxOutput_DEA;
        private DataGridView dataGridViewResult_DEA;
        private Button buttonDone_DEA;
        private Button buttonHelp_DEA;
    }
}
