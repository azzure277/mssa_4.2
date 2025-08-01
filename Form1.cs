using System;
using System.Windows.Forms;

namespace mssa_4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Simple hardcoded login for demonstration
            if (txtUsername.Text == "teacher" && txtPassword.Text == "password")
            {
                this.Hide();
                var mainForm = new MainForm();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid credentials.");
            }
        }
    }
}
