using System;
using System.Windows.Forms;
// Add this using directive to access Properties.Settings
using SCHOOL_ACCOUNT.Properties;

namespace SCHOOL_ACCOUNT
{
    public partial class StudentControl : UserControl
    {
        public event EventHandler BackButtonClicked;

        public StudentControl()
        {
            InitializeComponent();
        }

        // Add this method to handle going back to main
        private void GoBackToMain()
        {
            BackButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        // Only one button1_Click method should exist.
        private void button1_Click(object sender, EventArgs e)
        {
            BackButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        // LOGIN (ENTER) button
            private void button2_Click(object sender, EventArgs e)
        {
            string enteredId = textBox1.Text.Trim();
            string enteredPassword = textBox2.Text;

            if (string.IsNullOrEmpty(enteredId) || string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show("Please enter both ID and password.", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var savedId = Settings.Default.StudentId;
            var savedPassword = Settings.Default.StudentPassword;

            // If no account exists, require creation first (do NOT auto-register)
            if (string.IsNullOrEmpty(savedId) || string.IsNullOrEmpty(savedPassword))
            {
                MessageBox.Show("No account found. Please create an account first.", "Account required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate credentials
            if (enteredId == savedId && enteredPassword == savedPassword)
            {
                NavigateToStudentAccount();
            }
            else
            {
                MessageBox.Show("Invalid ID or password.", "Authentication failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SIGN IN / Create account button
        private void button3_Click(object sender, EventArgs e)
        {
            string newId = textBox1.Text.Trim();
            string newPassword = textBox2.Text;

            if (string.IsNullOrEmpty(newId) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please enter both ID and password to create an account.", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Save credentials to Settings (replace with secure storage for production)
            Settings.Default.StudentId = newId;
            Settings.Default.StudentPassword = newPassword;
            // Optionally store a display name; existing TextChanged saves StudentName already
            Settings.Default.StudentName = newId;
            Settings.Default.Save();

            MessageBox.Show("Account created. Use ENTER to log in.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void NavigateToStudentAccount()
        {
            panel1.Controls.Clear();
            StudentAccount studentAccount = new StudentAccount();
            studentAccount.Dock = DockStyle.Fill;
            studentAccount.BackButtonClicked += (s, e) => GoBackToMain();
            panel1.Controls.Add(studentAccount);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Settings.Default.StudentName = textBox1.Text;
            Settings.Default.Save();
        }
    }
}
