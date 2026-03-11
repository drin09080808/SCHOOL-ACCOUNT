namespace SCHOOL_ACCOUNT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            StudentControl studentControl = new StudentControl();
            studentControl.Dock = DockStyle.Fill;
            studentControl.BackButtonClicked += (s, e) => GoBackToMain();
            panelMain.Controls.Add(studentControl);
        }

        private void GoBackToMain()
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(button1);
            panelMain.Controls.Add(button2);
            panelMain.Controls.Add(button3);
        }
    }
}
