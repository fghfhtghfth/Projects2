using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProjOrders
{
    public partial class Insert_comp : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Insert_comp()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Insert_comp_Load(object sender, EventArgs e)
        {
            DataSet table;
            string query;

            Call_DB.Open();

            query = "SELECT `Вид комплектующих`.`вид комплектующих` FROM `Вид комплектующих`";
            table = Call_DB.Request(query);
            for (int i = 0; i < table.Tables[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(table.Tables[0].Rows[i][0]);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataSet table;
            string query;
            Call_DB.Open();
            query = "SELECT MAX(`id компелкующего`) FROM `компьютенрые комплектующие`";
            table = Call_DB.Request(query);
            int value = Convert.ToInt32(table.Tables[0].Rows[0][0]);
            value++;
            query = $"INSERT INTO `компьютенрые комплектующие` (" +
                $"`id компелкующего`," +
                $"`вид комплектующего`," +
                $"`дата приобретеения`," +
                $"`количество`) " +
                $"VALUES (" +
            $"'{value}'," +
                $"'{comboBox1.Text}'," +
                $"'{textBox1.Text}'," +
                $"'{textBox2.Text}');";

            Call_DB.Request(query);

            Call_DB.Close();

            MessageBox.Show("Успешно добавлено", "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
    }
}
