namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();

            Icon branchIcon = BranchIcon.Load();
            if (branchIcon != null)
            {
                this.Icon = branchIcon;
            }
        }

        // Called when the team admin console opens this branch: the title bar shows the
        // branch name and the Exit button becomes Back to Console (closing returns to the console).
        public void UseAsBranch()
        {
            this.Text = "Olive Branch Bakes – Rainbow City";
            btnExit.Text = "&Back to Console";
            btnExit.Left -= 60;
            btnExit.Width += 60;
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            string logoPath = Path.Combine(Application.StartupPath, "Assets", "olive-branch-logo.png");
            if (File.Exists(logoPath))
            {
                picLogo.Image = Image.FromFile(logoPath);
            }
        }

        private void btnStartOrder_Click(object sender, EventArgs e)
        {
            CustomerOrderForm orderForm = new CustomerOrderForm();
            orderForm.ShowDialog();
        }

        private void btnMyAccount_Click(object sender, EventArgs e)
        {
            CustomerAccountForm accountForm = new CustomerAccountForm();
            accountForm.ShowDialog();
        }

        private void btnBakerLogin_Click(object sender, EventArgs e)
        {
            // Phase 3: the administrator console is built by teams in Phase 4.
            MessageBox.Show("The baker's administrator console is coming in Phase 4.",
                "Coming in Phase 4", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            ProjectInfoForm infoForm = new ProjectInfoForm();
            infoForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
