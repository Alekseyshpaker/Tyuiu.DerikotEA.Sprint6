namespace Tyuiu.DerikotEA.Sprint6.Task6.V22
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
            buttonOpenFile_DEA = new Button();
            buttonDone_DEA = new Button();
            buttonHelp_DEA = new Button();
            groupBoxIn_DEA = new GroupBox();
            textBoxIn_DEA = new TextBox();
            groupBoxOut_DEA = new GroupBox();
            textBoxOut_DEA = new TextBox();
            openFileDialogTask_DEA = new OpenFileDialog();
            groupBoxTask_DEA.SuspendLayout();
            groupBoxIn_DEA.SuspendLayout();
            groupBoxOut_DEA.SuspendLayout();
            SuspendLayout();

            groupBoxTask_DEA.Controls.Add(labelCondition_DEA);
            groupBoxTask_DEA.Location = new Point(12, 12);
            groupBoxTask_DEA.Size = new Size(640, 75);
            groupBoxTask_DEA.Text = "Условие";

            labelCondition_DEA.AutoSize = true;
            labelCondition_DEA.Location = new Point(15, 22);
            labelCondition_DEA.Text = "Загрузить файл InPutFileTask6V22.txt в textBoxIn через OpenFileDialog.\nВывести первое слово каждой строки в результирующую строку и вывести её в textBoxOut.";

            buttonOpenFile_DEA.Location = new Point(12, 95);
            buttonOpenFile_DEA.Size = new Size(140, 32);
            buttonOpenFile_DEA.Text = "Открыть файл";
            buttonOpenFile_DEA.Click += buttonOpenFile_DEA_Click;

            buttonDone_DEA.Enabled = false;
            buttonDone_DEA.Location = new Point(162, 95);
            buttonDone_DEA.Size = new Size(140, 32);
            buttonDone_DEA.Text = "Выполнить";
            buttonDone_DEA.Click += buttonDone_DEA_Click;

            buttonHelp_DEA.Location = new Point(512, 95);
            buttonHelp_DEA.Size = new Size(140, 32);
            buttonHelp_DEA.Text = "Справка";
            buttonHelp_DEA.Click += buttonHelp_DEA_Click;

            groupBoxIn_DEA.Controls.Add(textBoxIn_DEA);
            groupBoxIn_DEA.Location = new Point(12, 135);
            groupBoxIn_DEA.Size = new Size(312, 220);
            groupBoxIn_DEA.Text = "Ввод (textBoxIn)";

            textBoxIn_DEA.Location = new Point(12, 25);
            textBoxIn_DEA.Multiline = true;
            textBoxIn_DEA.ReadOnly = true;
            textBoxIn_DEA.ScrollBars = ScrollBars.Vertical;
            textBoxIn_DEA.Size = new Size(288, 180);

            groupBoxOut_DEA.Controls.Add(textBoxOut_DEA);
            groupBoxOut_DEA.Location = new Point(340, 135);
            groupBoxOut_DEA.Size = new Size(312, 220);
            groupBoxOut_DEA.Text = "Вывод (textBoxOut)";

            textBoxOut_DEA.Location = new Point(12, 25);
            textBoxOut_DEA.Multiline = true;
            textBoxOut_DEA.ReadOnly = true;
            textBoxOut_DEA.ScrollBars = ScrollBars.Vertical;
            textBoxOut_DEA.Size = new Size(288, 180);

            openFileDialogTask_DEA.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            ClientSize = new Size(664, 368);
            Controls.Add(groupBoxOut_DEA);
            Controls.Add(groupBoxIn_DEA);
            Controls.Add(buttonHelp_DEA);
            Controls.Add(buttonDone_DEA);
            Controls.Add(buttonOpenFile_DEA);
            Controls.Add(groupBoxTask_DEA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 6 | Вариант 22 | Дерикот Е. А.";
            groupBoxTask_DEA.ResumeLayout(false);
            groupBoxTask_DEA.PerformLayout();
            groupBoxIn_DEA.ResumeLayout(false);
            groupBoxIn_DEA.PerformLayout();
            groupBoxOut_DEA.ResumeLayout(false);
            groupBoxOut_DEA.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_DEA;
        private Label labelCondition_DEA;
        private Button buttonOpenFile_DEA;
        private Button buttonDone_DEA;
        private Button buttonHelp_DEA;
        private GroupBox groupBoxIn_DEA;
        private TextBox textBoxIn_DEA;
        private GroupBox groupBoxOut_DEA;
        private TextBox textBoxOut_DEA;
        private OpenFileDialog openFileDialogTask_DEA;
    }
}
