using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Road_Management_System
{

    public partial class Form1 : Form
    {
       

        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.ShowDialog();
            
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton2.Checked==true)
                {
                    Form4 form4 = new Form4();
                    this.Hide();
                    form4.ShowDialog();
                    this.Close();
                    this.Dispose();
                }
            if (radioButton1.Checked == true)
            {
                Form5 form5 = new Form5();
                this.Hide();
                form5.ShowDialog();
                this.Close();
                this.Dispose();
            }
        }

    }
}
