using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SportPower
{
    public partial class Form2 : Form
    {
        public Button currentBtn;
        public Panel leftBorderBtn;
        public Form currentChildForm;
        public Form2()
        {
            InitializeComponent();
        }

        public void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        private void выходToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }


        private void menuStrip1_MouseDown_1(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void выходToolStripMenuItem_Click_2(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void спортинвентарьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SportInvent());
        }

        private void тренерToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Trener());
        }

        private void абонементToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Abonement());
        }

        private void клиентToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Klient());
        }

  

        private void учётToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Dostype.X == "user")
            {
                MessageBox.Show("У вас нет прав!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (Dostype.X == "admin")
            {
                OpenChildForm(new Yhet());
            }
        }

    }
}
