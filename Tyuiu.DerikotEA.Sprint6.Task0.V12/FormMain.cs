using Tyuiu.DerikotEA.Sprint6.Task0.V12.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task0.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonRez_KVS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxRez_KVS.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxZnac_KVS.Text)));
            }
            catch 
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxZnac_KVS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 ||  e.KeyChar >= 58) && (e.KeyChar != '.') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_KVS_Click (object sender, EventArgs e)
        {
            MessageBox.Show("выполнил Дерикот Егор из группы ИБКСБ-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
