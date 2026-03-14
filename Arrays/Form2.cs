using System;
using System.Windows.Forms;

namespace Arrays
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Initialization if needed
        }

        // This is the "Next" button logic
        private void button1_Click(object sender, EventArgs e)
        {
            Form3 finalForm = new Form3();
            this.Hide();
            finalForm.ShowDialog();
            this.Close();
        }

        // This is the "Previous" button logic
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

            arrayResultText.Text = alphabet[0, 0] + ", " + alphabet[0, 1] + ", " + alphabet[0, 2] + "\n" +
                                   alphabet[1, 0] + ", " + alphabet[1, 1] + ", " + alphabet[1, 2];
        }

        // Empty handler from designer - keep it to avoid errors or delete from designer
        private void button1_Click_1(object sender, EventArgs e)
        {
            button1_Click(sender, e); // Redirects to the main logic
        }
    }
}