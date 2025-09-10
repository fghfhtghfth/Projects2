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
    public partial class Insert_tehn : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Insert_tehn()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Insert_tehn_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataSet table;
            string query;
            Call_DB.Open();
            query = "SELECT MAX(`id техники`) FROM `Техника`";
            table = Call_DB.Request(query);
            int value = Convert.ToInt32(table.Tables[0].Rows[0][0]);
            value++;
            query = $"INSERT INTO `Техника` (" +
                $"`id техники`," +
                $"`название техники`," +
                $"`дата приобретения`," +
                $"`дата эксплуатации`," +
                $"`количество`) " +
                $"VALUES (" +
                $"'{value}'," +
                $"'{textBox1.Text}'," +
                $"'{textBox2.Text}'," +
                $"'{textBox3.Text}'," +
                $"'{textBox4.Text}');";

            Call_DB.Request(query);

            Call_DB.Close();

            MessageBox.Show("Успешно добавлено", "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }
    }
}
