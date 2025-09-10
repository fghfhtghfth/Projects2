using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SportPower
{
    public partial class SportInvent : Form
    {
        public OleDbConnection myConnection;
        public SportInvent()
        {
            InitializeComponent();
            string connectionString = conn();
            OleDbConnection dbConnection = new OleDbConnection(connectionString);
            myConnection = new OleDbConnection(connectionString);
        }
        public static string conn()
        {
            return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Спортзал.mdb";
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ADDSportivent add = new ADDSportivent();
            add.Owner = this;
            add.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        private void button1_Click(object sender, EventArgs e)
        {
            for (int col = 0; col < dataGridView1.ColumnCount; col++)
                for (int row = 0; row < dataGridView1.RowCount - 1; row++)
                {
                    dataGridView1[col, row].Style.BackColor = Color.White;
                    if (dataGridView1[col, row].Value.ToString().IndexOf(textBox1.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                        dataGridView1[col, row].Style.BackColor = Color.DarkTurquoise;

                }
            Reloud();
        }
        public void Reloud()
        {
            textBox2.Text = "";
            textBox1.Text = "";
        }

        private void SportInvent_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "спортзалDataSet._Спорт_инвентарь". При необходимости она может быть перемещена или удалена.
            this.спорт_инвентарьTableAdapter.Fill(this.спортзалDataSet._Спорт_инвентарь);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = conn();
            OleDbConnection dbConnection = new OleDbConnection(connectionString);
            try
            {
                dbConnection.Open();
                int kod = Convert.ToInt32(textBox2.Text);
                string query = "DELETE FROM [Спорт-инвентарь] WHERE [Код]=" + kod;
                OleDbCommand command = new OleDbCommand(query, dbConnection);

                if (command.ExecuteNonQuery() != 1)
                    MessageBox.Show("Ошибка выполнения запроса!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Запись удалёна!", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            catch (Exception ex)
            {
                //throw ex;
                MessageBox.Show($"Сообщение: {ex.Message}", "Вызвано исключение!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                // Закрываем соеденение с БД
                myConnection.Close();
            }
            this.спорт_инвентарьTableAdapter.Fill(this.спортзалDataSet._Спорт_инвентарь);
            Reloud();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.спорт_инвентарьTableAdapter.Fill(this.спортзалDataSet._Спорт_инвентарь);
        }
    }
}
