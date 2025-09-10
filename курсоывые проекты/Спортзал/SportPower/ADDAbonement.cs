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
    public partial class ADDAbonement : Form
    {
        public static string connectionString = "provider=Microsoft.Jet.OLEDB.4.0;Data Source=Спортзал.mdb";
        public OleDbConnection dbConnection;
        public ADDAbonement()
        {
            InitializeComponent();
            dbConnection = new OleDbConnection(connectionString);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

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

        private void ADDAbonement_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "спортзалDataSet.Абонемент". При необходимости она может быть перемещена или удалена.
            this.абонементTableAdapter.Fill(this.спортзалDataSet.Абонемент);
            OleDbCommand oldbcom = new OleDbCommand("SELECT * FROM Клиент", dbConnection);
            dbConnection.Open();
            OleDbDataAdapter sda = new OleDbDataAdapter(oldbcom);
            DataSet nam = new DataSet();
            sda.Fill(nam);
            for (int i = 0; i < nam.Tables[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(nam.Tables[0].Rows[i][0] + " " + "|" + " " + nam.Tables[0].Rows[i][1]);

            }
            dbConnection.Close();
            OleDbCommand oldbcomm = new OleDbCommand("SELECT * FROM Тренер", dbConnection);
            dbConnection.Open();
            OleDbDataAdapter sdaa = new OleDbDataAdapter(oldbcomm);
            DataSet surn = new DataSet();
            sdaa.Fill(surn);
            for (int i = 0; i < surn.Tables[0].Rows.Count; i++)
            {
                comboBox2.Items.Add(surn.Tables[0].Rows[i][0] + " " + "|" + " " + surn.Tables[0].Rows[i][1]);

            }
            dbConnection.Close();
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int kod = Convert.ToInt32(textBox10.Text);
                string fiokl = comboBox1.Text;
                string fiotren = comboBox2.Text;
                string nomer = textBox3.Text;
                string opicanie = textBox4.Text ;
                string kolvo = textBox5.Text;
                string dataprio = textBox6.Text;
                string dataokonch = textBox7.Text;
                string sena = textBox9.Text;
                OleDbCommand oldcom = new OleDbCommand("SELECT * FROM Клиент", dbConnection);
                dbConnection.Open();
                OleDbDataAdapter sa = new OleDbDataAdapter(oldcom);
                DataSet nm = new DataSet();
                sa.Fill(nm);
                for (int i = 0; i < nm.Tables[0].Rows.Count; i++)
                {
                    comboBox1.Items.Add(nm.Tables[0].Rows[i][0] + " " + "|" + " " + nm.Tables[0].Rows[i][1]);
                    if (comboBox1.Text == nm.Tables[0].Rows[i][0] + " " + "|" + " " + nm.Tables[0].Rows[i][1])
                    {
                        fiokl = Convert.ToString(nm.Tables[0].Rows[i][1]);

                    }
                }
                dbConnection.Close();

                OleDbCommand oldbcomm = new OleDbCommand("SELECT * FROM Тренер", dbConnection);
                dbConnection.Open();
                OleDbDataAdapter sdaa = new OleDbDataAdapter(oldbcomm);
                DataSet surn = new DataSet();
                sdaa.Fill(surn);
                for (int i = 0; i < surn.Tables[0].Rows.Count; i++)
                {
                    comboBox2.Items.Add(surn.Tables[0].Rows[i][0] + " " + "|" + " " + surn.Tables[0].Rows[i][1]);
                    if (comboBox2.Text == surn.Tables[0].Rows[i][0] + " " + "|" + " " + surn.Tables[0].Rows[i][1])
                    {
                        fiotren = Convert.ToString(surn.Tables[0].Rows[i][1]);

                    }
                }


               
                
                string query = "INSERT INTO Абонемент VALUES (" + kod + ", '" + fiokl + "', ' " + fiotren + "', '" + nomer + "','" + opicanie + "','" + kolvo + "','" + dataprio + "','" + dataokonch + "','" + sena + "')";
                OleDbCommand command = new OleDbCommand(query, dbConnection);
                if (command.ExecuteNonQuery() != 1)
                    MessageBox.Show("Ошибка выполнения запроса!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Клиент добавлен!", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();


            }
            catch (Exception ex)
            {
                //throw ex;
                MessageBox.Show($"Сообщение: {ex.Message}", "Вызвано исключение!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                // Закрываем соеденение с БД
                dbConnection.Close();
            }

        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
    }
    }
    

