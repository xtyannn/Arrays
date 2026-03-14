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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form3_Load);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string myMessage = "Hello class! Today we are learning about C# Arrays.";

            Label displayMsg = new Label();
            displayMsg.Text = "Message: \"" + myMessage + "\"";
            displayMsg.ForeColor = Color.White;
            displayMsg.AutoSize = true;
            displayMsg.Location = new Point(10, 20);
            panel1.Controls.Add(displayMsg);

            bool containsHello = myMessage.ToLower().Contains("hello");

            Label resultLabel = new Label();
            resultLabel.Text = containsHello ? "Result: Found 'hello'!" : "Result: 'hello' not found.";
            resultLabel.ForeColor = containsHello ? Color.SpringGreen : Color.LightCoral;
            resultLabel.Font = new Font("Comic Sans MS", 12, FontStyle.Bold);
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(10, 15);
            panel2.Controls.Add(resultLabel);
        }

        // CRITICAL: This closes the whole app when you exit the last form
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }
    }
}