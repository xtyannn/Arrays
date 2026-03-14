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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Manually wire the click event to ensure it triggers
            this.button1.Click += new System.EventHandler(this.button1_Click);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] classmates = new string[6];
            classmates[0] = textBox1.Text;
            classmates[1] = textBox2.Text;
            classmates[2] = textBox3.Text;
            classmates[3] = textBox4.Text;
            classmates[4] = textBox5.Text;
            classmates[5] = textBox6.Text;

            panel2.Controls.Clear();
            int yOffset = 10;

            foreach (string name in classmates)
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    Label nameLabel = new Label();
                    nameLabel.Text = "• " + name;
                    nameLabel.ForeColor = Color.White;
                    nameLabel.AutoSize = true;
                    nameLabel.Location = new Point(10, yOffset);
                    panel2.Controls.Add(nameLabel);
                    yOffset += 22;
                }
            }

            Form2 nextForm = new Form2();
            nextForm.Show();
            this.Hide(); // Hides Form1 while Form2 opens
        }
    }
}