using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjOrders
{
    public partial class Select_comp : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Select_comp()
        {
            InitializeComponent();
        }

        private void Select_comp_Load(object sender, EventArgs e)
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = $"SELECT * FROM `компьютенрые комплектующие` WHERE `компьютенрые комплектующие`.`вид комплектующего` = '{comboBox1.Text}'";
            DataSet table = Call_DB.Request(query);
            dataGridView1.DataSource = table.Tables[0].DefaultView;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
