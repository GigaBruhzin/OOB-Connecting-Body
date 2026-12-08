using OliveBranchBakes.Security;

namespace OliveBranchBakes
{
    public partial class frmBranchLogin : Form
    {
        private readonly BranchAccount branch;

        public frmBranchLogin(BranchAccount branch)
        {
            InitializeComponent();
            AppIcon.ApplyTo(this);

            this.branch = branch ?? throw new ArgumentNullException(nameof(branch));
            Text = "Branch Login – " + branch.BranchName;
            lblHeading.Text = branch.BranchName + " Branch Log In";
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                lblError.Text = "Please enter the branch username and password.";
                return;
            }

            if (branch.Matches(username, password))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            BranchAccount? otherBranch = LoginDirectory.FindBranch(username, password);
            lblError.Text = otherBranch is not null
                ? "That login is for " + otherBranch.BranchName + ", not " + branch.BranchName + "."
                : "Incorrect branch username or password.";

            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
