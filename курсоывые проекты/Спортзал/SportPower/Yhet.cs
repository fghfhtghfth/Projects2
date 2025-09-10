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
    public partial class Yhet : Form
    {
        public OleDbConnection myConnection;
        public Yhet()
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
        private void Ychet_Load(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ADDYhet add = new ADDYhet();
            add.Owner = this;
            add.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void Reloud()
        {
            textBox2.Text = "";
            textBox1.Text = "";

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

        private void Yhet_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "спортзалDataSet.Учёт". При необходимости она может быть перемещена или удалена.
            this.учётTableAdapter.Fill(this.спортзалDataSet.Учёт);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = conn();
            OleDbConnection dbConnection = new OleDbConnection(connectionString);
            try
            {
                dbConnection.Open();
                int kod = Convert.ToInt32(textBox2.Text);
                string query = "DELETE FROM Учёт WHERE [Код]=" + kod;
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
            this.учётTableAdapter.Fill(this.спортзалDataSet.Учёт);
            Reloud();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.учётTableAdapter.Fill(this.спортзалDataSet.Учёт);
        }
    }
    }

