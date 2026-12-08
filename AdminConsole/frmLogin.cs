using OliveBranchBakes.Security;

namespace OliveBranchBakes
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            AppIcon.ApplyTo(this);
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                ShowError("Please enter your username and password.");
                return;
            }

            if (!LoginDirectory.Admin.Matches(username, password))
            {
                ShowError("Incorrect username or password. Please try again.");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            OpenConsole();
        }

        private void OpenConsole()
        {
            frmAdminConsole console = new frmAdminConsole();
            console.FormClosed += Console_FormClosed;

            ClearFields();
            Hide();
            console.Show();
        }

        private void Console_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (sender is frmAdminConsole console && console.LoggedOut)
            {
                Show();
                Activate();
                txtUsername.Focus();
            }
            else
            {
                Close();
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblError.Text = string.Empty;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
