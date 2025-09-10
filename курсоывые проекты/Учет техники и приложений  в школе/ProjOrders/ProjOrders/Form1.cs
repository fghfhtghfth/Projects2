using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProjOrders
{
    public partial class Form1 : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "admin";
            textBox2.Text = "12345678";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            if (login != "" && password != "")
            {
                Call_DB.Open();
                bool checkEd = Call_DB.Select_admin(login, password);
                Call_DB.Close();
                if (checkEd)
                {
                    Menu menu = new Menu();
                    menu.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Не удалось найти указанного пользователя!", "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1);
                }
            }
            else
            {
                MessageBox.Show("Выполнен пустой запрос на вход", "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}