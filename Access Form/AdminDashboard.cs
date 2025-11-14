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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           AdminOperational ao=new AdminOperational();
            ao.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Executive ex=new Executive();
            ex.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Members me=new Members();
            me.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
