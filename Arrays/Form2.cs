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
            char[,] alphabet = new char[2, 3]
            {
                { 'A', 'B', 'C' },
                { 'D', 'E', 'F' }
            };

            panel1.Controls.Clear();

            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    Label letterLabel = new Label();
                    letterLabel.Text = alphabet[r, c].ToString();
                    letterLabel.ForeColor = Color.White;
                    letterLabel.Font = new Font("Comic Sans MS", 14, FontStyle.Bold);
                    letterLabel.Size = new Size(40, 40);
                    letterLabel.Location = new Point(30 + (c * 60), 30 + (r * 60));
                    panel1.Controls.Add(letterLabel);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 finalForm = new Form3();
            finalForm.Show();
            this.Hide();
        }
    }
}