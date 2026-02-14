using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flores_ChristianJohn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String firstName = textBox1.Text;
            String lastName = textBox2.Text;

            //outputlabel1.Text = firstName;
            //outputlabel2.Text = lastName;

            //MessageBox.Show("First Name: " + firstName + "\nLast Name: " + lastName, "LOG IN DETAILS");

            Form2 form2 = new Form2();
            this.Hide();
            form2.ShowDialog();
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
