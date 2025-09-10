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
    public partial class Delete_comp : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Delete_comp()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Delete_comp_Load(object sender, EventArgs e)
        {
            DataSet table;
            string query;

            Call_DB.Open();

            query = "SELECT `компьютенрые комплектующие`.`id компелкующего` FROM `компьютенрые комплектующие`";
            table = Call_DB.Request(query);
            for (int i = 0; i < table.Tables[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(table.Tables[0].Rows[i][0]);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Call_DB.Open();
            string query = $"DELETE FROM `компьютенрые комплектующие` WHERE `компьютенрые комплектующие`.`id компелкующего` = {comboBox1.Text}";
            Call_DB.Request(query);

            Call_DB.Close();

            MessageBox.Show("Запись успешно удалена",
                           "Информация", MessageBoxButtons.OK,
                           MessageBoxIcon.Information,
                           MessageBoxDefaultButton.Button1);
            textBox1.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet table;
            string query;

            Call_DB.Open();

            query = $"SELECT * FROM `компьютенрые комплектующие` WHERE `компьютенрые комплектующие`.`id компелкующего` = {comboBox1.Text}";
            table = Call_DB.Request(query);
            textBox1.Text = table.Tables[0].Rows[0][1].ToString();
        }
    }
}
