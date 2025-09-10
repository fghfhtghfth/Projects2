using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjOrders
{
    public partial class Insert_proj : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Insert_proj()
        {
            InitializeComponent();
        }

        private void Insert_proj_Load(object sender, EventArgs e)
        {
            DataSet table;
            string query;

            Call_DB.Open();

            query = "SELECT `Вид приложения`.`вид приложения` FROM `Вид приложения`";
            table = Call_DB.Request(query);
            for (int i = 0; i < table.Tables[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(table.Tables[0].Rows[i][0]);
            }

            query = "SELECT `тип приложения`.`тип приложения` FROM `тип приложения`";
            table = Call_DB.Request(query);
            for (int i = 0; i < table.Tables[0].Rows.Count; i++)
            {
                comboBox2.Items.Add(table.Tables[0].Rows[i][0]);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataSet table;
            string query;
            Call_DB.Open();
            query = "SELECT MAX(`id приложения`) FROM `приложения`";
            table = Call_DB.Request(query);
            int value = Convert.ToInt32(table.Tables[0].Rows[0][0]);
            value++;
            query = $"INSERT INTO `приложения` (" +
                $"`id приложения`," +
                $"`название приложения`," +
                $"`вид приложения`," +
                $"`тип приложения`," +
                $"`дата установки`," +
                $"`дата окончания лицензии`," +
                $"`количетсво`) " +
                $"VALUES (" +
                $"'{value}'," +
                $"'{textBox1.Text}'," +
                $"'{comboBox1.Text}'," +
                $"'{comboBox2.Text}'," +
                $"'{textBox2.Text}'," +
                $"'{textBox3.Text}'," +
                $"'{textBox4.Text}');";

            Call_DB.Request(query);

            Call_DB.Close();

            MessageBox.Show("Успешно добавлено", "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
