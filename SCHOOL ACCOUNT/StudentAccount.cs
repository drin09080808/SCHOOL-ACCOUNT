using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SCHOOL_ACCOUNT
{
    public partial class StudentAccount : UserControl
    {
        // Add the event declaration for BackButtonClicked
        public event EventHandler BackButtonClicked;

        public StudentAccount()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BackButtonClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
