using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arrays
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            // Ensure the button click is wired up
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // Ensure the Load event is wired up
            this.Load += new System.EventHandler(this.Form2_Load);
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 finalForm = new Form3();
            finalForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            char[,] alphabet = new char[2, 3]
            {
                { 'A', 'B', 'C' },
                { 'D', 'E', 'F' }
            };


            arrayResultText.Text = alphabet[0,0] + ", " + alphabet[0, 1] + ", " + alphabet[0, 2] + "\n" +
                                    alphabet[1, 0] + ", " + alphabet[1, 1] + ", " + alphabet[1, 2];
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}