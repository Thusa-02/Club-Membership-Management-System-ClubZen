using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Access_Form
{
    public partial class AdminOperational : Form
    {
        public AdminOperational()
        {
            InitializeComponent();
        }

        private void AdminOperational_Load(object sender, EventArgs e)
        {
            dashboard d= new dashboard();  // Default form
            OpenChildForm(d);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            dashboard cf = new  dashboard();
            OpenChildForm(cf);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            membership m = new membership();
            OpenChildForm(m);

        }

        private void button4_Click(object sender, EventArgs e)
        {

            annoucement a = new annoucement();
            OpenChildForm(a);


        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelAnnouncements_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }


        private void OpenChildForm(Form newForm)
        {

            // Clear any existing controls in the panel
            panel1.Controls.Clear();

            // Make the form a non-top-level control
            newForm.TopLevel = false;
            newForm.FormBorderStyle = FormBorderStyle.None;
            newForm.Dock = DockStyle.Fill; // Makes the form fill the panel

            // Add form to the panel
            panel1.Controls.Add(newForm);
            panel1.Tag = newForm;

            // Show the form
            newForm.Show();
        }

    }

}


