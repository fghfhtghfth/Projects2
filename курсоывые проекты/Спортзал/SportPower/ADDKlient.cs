using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SportPower
{
    public partial class ADDKlient : Form
    {
        public static string connectionString = "provider=Microsoft.Jet.OLEDB.4.0;Data Source=database.mdb";
        public OleDbConnection dbConnection;
        public ADDKlient()
        {
            InitializeComponent();
            dbConnection = new OleDbConnection(connectionString);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы точно хотите отменить добавление?", "Заполнение таблицы", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {

            }
        }

        private void ADDKlient_Load(object sender, EventArgs e)
        {

        }
    }
}
