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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = @"C:\Users\pakeesan\Pictures\ClubZen\welcome1.mp4";
            axWindowsMediaPlayer1.uiMode = "none";
           // axWindowsMediaPlayer1.Dock = DockStyle.Fill;
            axWindowsMediaPlayer1.settings.setMode("loop", true);
            axWindowsMediaPlayer1.settings.rate = 0.5;
            axWindowsMediaPlayer1.Ctlcontrols.play();

            // Re-apply stretch after play starts
            axWindowsMediaPlayer1.stretchToFit = true;

            axWindowsMediaPlayer1.Dock = DockStyle.None;
            axWindowsMediaPlayer1.Left = -10;
            axWindowsMediaPlayer1.Top = -10;
            axWindowsMediaPlayer1.Width = this.Width + 20;
            axWindowsMediaPlayer1.Height = this.Height + 20;
        }

        

        

        

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                Admin ad = new Admin();  // create Form2 object
                ad.Show();
            }

            if (radioButton2.Checked)
            {
                Members me = new Members();
                me.Show();
            }

            if (radioButton3.Checked)
            {
                Executive ex = new Executive();
                ex.Show();
            }



            if (radioButton4.Checked)
            {
                payment p1 = new payment();
                p1.Show();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
