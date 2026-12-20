namespace Tyuiu.DerikotEA.Sprint6.Task5.V15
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
            groupBoxControl_DEA = new GroupBox();
            buttonDone_DEA = new Button();
            buttonOpen_DEA = new Button();
            buttonHelp_DEA = new Button();
            groupBoxOutput_DEA = new GroupBox();
            dataGridViewResult_DEA = new DataGridView();
            ColumnIndex = new DataGridViewTextBoxColumn();
            ColumnValue = new DataGridViewTextBoxColumn();
            groupBoxChart_DEA = new GroupBox();
            pictureBoxChart_DEA = new PictureBox();
            groupBoxTask_DEA.SuspendLayout();
            groupBoxControl_DEA.SuspendLayout();
            groupBoxOutput_DEA.SuspendLayout();
            groupBoxChart_DEA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DEA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_DEA).BeginInit();
            SuspendLayout();

            groupBoxTask_DEA.Controls.Add(labelCondition_DEA);
            groupBoxTask_DEA.Location = new Point(12, 12);
            groupBoxTask_DEA.Size = new Size(760, 75);
            groupBoxTask_DEA.Text = "Условие";

            labelCondition_DEA.AutoSize = true;
            labelCondition_DEA.Location = new Point(15, 22);
            labelCondition_DEA.Text = "Прочитать данные из файла InPutFileTask5V15.txt. Вывести в DataGridView все числа от 2 до 7.\nПостроить диаграмму по этим значениям. Округлить до трёх знаков после запятой.";

            groupBoxControl_DEA.Controls.Add(buttonHelp_DEA);
            groupBoxControl_DEA.Controls.Add(buttonOpen_DEA);
            groupBoxControl_DEA.Controls.Add(buttonDone_DEA);
            groupBoxControl_DEA.Location = new Point(12, 95);
            groupBoxControl_DEA.Size = new Size(200, 260);
            groupBoxControl_DEA.Text = "Управление";

            buttonDone_DEA.Location = new Point(15, 35);
            buttonDone_DEA.Size = new Size(170, 40);
            buttonDone_DEA.Text = "Выполнить";
            buttonDone_DEA.Click += buttonDone_DEA_Click;

            buttonOpen_DEA.Location = new Point(15, 95);
            buttonOpen_DEA.Size = new Size(170, 40);
            buttonOpen_DEA.Text = "Открыть файл";
            buttonOpen_DEA.Click += buttonOpen_DEA_Click;

            buttonHelp_DEA.Location = new Point(15, 155);
            buttonHelp_DEA.Size = new Size(170, 40);
            buttonHelp_DEA.Text = "Справка";
            buttonHelp_DEA.Click += buttonHelp_DEA_Click;

            groupBoxOutput_DEA.Controls.Add(dataGridViewResult_DEA);
            groupBoxOutput_DEA.Location = new Point(222, 95);
            groupBoxOutput_DEA.Size = new Size(240, 260);
            groupBoxOutput_DEA.Text = "Результат";

            dataGridViewResult_DEA.AllowUserToAddRows = false;
            dataGridViewResult_DEA.Columns.AddRange(new DataGridViewColumn[] { ColumnIndex, ColumnValue });
            dataGridViewResult_DEA.Location = new Point(12, 25);
            dataGridViewResult_DEA.ReadOnly = true;
            dataGridViewResult_DEA.RowHeadersVisible = false;
            dataGridViewResult_DEA.Size = new Size(216, 220);

            ColumnIndex.HeaderText = "№";
            ColumnIndex.Width = 60;
            ColumnValue.HeaderText = "Значение";
            ColumnValue.Width = 135;

            groupBoxChart_DEA.Controls.Add(pictureBoxChart_DEA);
            groupBoxChart_DEA.Location = new Point(472, 95);
            groupBoxChart_DEA.Size = new Size(300, 260);
            groupBoxChart_DEA.Text = "Диаграмма";

            pictureBoxChart_DEA.BackColor = Color.White;
            pictureBoxChart_DEA.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChart_DEA.Location = new Point(12, 25);
            pictureBoxChart_DEA.Size = new Size(276, 220);
            pictureBoxChart_DEA.Paint += pictureBoxChart_DEA_Paint;

            ClientSize = new Size(784, 368);
            Controls.Add(groupBoxChart_DEA);
            Controls.Add(groupBoxOutput_DEA);
            Controls.Add(groupBoxControl_DEA);
            Controls.Add(groupBoxTask_DEA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 5 | Вариант 15 | Дерикот Е. А.";
            groupBoxTask_DEA.ResumeLayout(false);
            groupBoxTask_DEA.PerformLayout();
            groupBoxControl_DEA.ResumeLayout(false);
            groupBoxOutput_DEA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DEA).EndInit();
            groupBoxChart_DEA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_DEA).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_DEA;
        private Label labelCondition_DEA;
        private GroupBox groupBoxControl_DEA;
        private Button buttonDone_DEA;
        private Button buttonOpen_DEA;
        private Button buttonHelp_DEA;
        private GroupBox groupBoxOutput_DEA;
        private DataGridView dataGridViewResult_DEA;
        private DataGridViewTextBoxColumn ColumnIndex;
        private DataGridViewTextBoxColumn ColumnValue;
        private GroupBox groupBoxChart_DEA;
        private PictureBox pictureBoxChart_DEA;
    }
}
