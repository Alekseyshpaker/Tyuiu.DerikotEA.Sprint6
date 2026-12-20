using Tyuiu.DerikotEA.Sprint6.Task6.V22.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task6.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath = "";
        DataService ds = new DataService();

        private void buttonOpenFile_DEA_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_DEA.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_DEA.FileName;
                textBoxIn_DEA.Text = File.ReadAllText(openFilePath);
                buttonDone_DEA.Enabled = true;
            }
        }

        private void buttonDone_DEA_Click(object sender, EventArgs e)
        {
            textBoxOut_DEA.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_DEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИБКСб-26-1 Дерикот Е. А.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
