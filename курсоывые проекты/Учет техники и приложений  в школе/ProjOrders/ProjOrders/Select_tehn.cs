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
    public partial class Select_tehn : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Select_tehn()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = $"SELECT * FROM `Техника` WHERE `Техника`.`количество` > {numericUpDown1.Value}";
            DataSet table = Call_DB.Request(query);
            dataGridView1.DataSource = table.Tables[0].DefaultView;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
