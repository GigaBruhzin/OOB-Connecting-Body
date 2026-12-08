 using OliveBranchBakes.Branches.Daphne.Forms;
using OliveBranchBakes.Branches.Daphne.Services;


namespace OliveBranchBakes.Branches.Daphne
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.FormClosing += Login_FormClosing;
        }

        private void btnHome_Click(object sender, EventArgs e)
        { 
            Login HomePage = new Login();
            HomePage.Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == "MBLAdmin")
            {
                if (txtPass.Text == "Laissez")
                {
                    AdminConsole Admin = new AdminConsole();
                    Admin.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect Login");
                }
            }
            else
            {
                MessageBox.Show("Incorrect AdminID");
            }

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            CustomerProfile Profile = new CustomerProfile();
            Profile.Show();
            this.Hide();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Just click on the login button they do the same thing for right now");
        }

        private void Login_Load(object sender, EventArgs e)
        {
            label3.Text = "help";
            label3.Text = "This is a Placeholder Logo";
        }

        private void btnGLB_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("Return to the home screen?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                    e.Cancel = true;
            }
            // login heads to menu, option to move to profile always available






        }



    }
}
