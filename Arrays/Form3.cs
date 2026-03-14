using System;
using System.Windows.Forms;

namespace Arrays
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label3.Text = "Type something above...";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Checker contains "hello"
            if (textBox1.Text.ToLower().Contains("hello"))
            {
                label3.Text = "The message contains 'hello'.";
                label3.ForeColor = System.Drawing.Color.LimeGreen;
            }
            else
            {
                label3.Text = "The message does not contain 'hello'.";
                label3.ForeColor = System.Drawing.Color.White;
            }
        }
    }
}