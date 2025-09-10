using System;
using System.Collections;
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
    public partial class Menu : Form
    {
        Call_DB Call_DB = new Call_DB();
        public Menu()
        {
            InitializeComponent();
        }

        private void комплектующиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            inputTables("SELECT * FROM `компьютенрые комплектующие`");
        }
        private void элТехникаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            inputTables("SELECT * FROM `Техника`");
        }
        private void приложенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            inputTables("SELECT * FROM `приложения`");
        }
        public void inputTables(string query)
        {
            dataGridView1.DataSource = "";
            dataGridView1.Columns.Clear();
            Call_DB.Open();
            DataSet tables = Call_DB.Request(query);
            Call_DB.Close();
            dataGridView1.DataSource = tables.Tables[0].DefaultView;
        }

        private void комплектующиеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Select_comp select_Comp = new Select_comp();
            select_Comp.ShowDialog();
        }
        private void элТехникаToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Select_tehn select_Tehn = new Select_tehn();
            select_Tehn.ShowDialog();
        }
        private void приложенияToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Select_proj select_Proj = new Select_proj();
            select_Proj.ShowDialog();
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void комплектующиеToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Insert_comp insert_Comp = new Insert_comp();
            insert_Comp.ShowDialog();
        }
        private void элТехникаToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Insert_tehn insert_Tehn = new Insert_tehn();
            insert_Tehn.ShowDialog();
        }
        private void приложенияToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Insert_proj insert_Proj = new Insert_proj();
            insert_Proj.ShowDialog();
        }
        private void комплектующиеToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Delete_comp delete_Comp = new Delete_comp();
            delete_Comp.ShowDialog();
        }
        private void элТехникаToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Delete_tehn delete_Tehn = new Delete_tehn();
            delete_Tehn.ShowDialog();
        }
        private void приложенияToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Delete_proj delete_Proj = new Delete_proj();
            delete_Proj.ShowDialog();
        }
    }
}
