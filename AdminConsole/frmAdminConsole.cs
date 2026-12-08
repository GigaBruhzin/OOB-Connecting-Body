using OliveBranchBakes.Security;

namespace OliveBranchBakes
{
    /// <summary>
    /// Admin console for Olive Branch Bakes (team Short, Sweet & Simple).
    /// One button per branch opens that member's branch form; the console
    /// comes back when the branch closes or returns to the console.
    /// </summary>
    public partial class frmAdminConsole : Form
    {
        public frmAdminConsole()
        {
            InitializeComponent();
            AppIcon.ApplyTo(this);
            Application.Idle += ReturnToConsoleWhenBranchIsDone;
        }

        public bool LoggedOut { get; private set; }

        // Opens a branch form and hides the console while the branch is in use.
        private void OpenBranch(BranchAccount branch)
        {
            using (frmBranchLogin branchLogin = new frmBranchLogin(branch))
            {
                if (branchLogin.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            Form branchForm = branch.CreateStartForm();
            branchForm.Show();
            Hide();
        }


        // When no branch window is visible any more (the user clicked Back to Console,
        // closed the branch, or the branch hid its last form), show the console again.
        private void ReturnToConsoleWhenBranchIsDone(object? sender, EventArgs e)
        {
            if (Visible || IsDisposed)
                return;

            bool branchStillOpen = Application.OpenForms
                .Cast<Form>()
                .Any(f => !ReferenceEquals(f, this) && f.Visible);

            if (!branchStillOpen)
            {
                Show();
                Activate();
            }
        }

        private void btnDaphne_Click(object sender, EventArgs e)
        {
            OpenBranch(LoginDirectory.Daphne);
        }

        private void btnRainbowCity_Click(object sender, EventArgs e)
        {
            OpenBranch(LoginDirectory.RainbowCity);
        }

        private void btnAlexanderCity_Click(object sender, EventArgs e)
        {
            OpenBranch(LoginDirectory.AlexanderCity);
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            frmAdminLogin Admin = new frmAdminLogin();
            Admin.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Draws the olive border around each branch card.
        private void BranchCard_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel card)
                return;

            using var pen = new Pen(Color.FromArgb(74, 93, 78), 2);
            e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 2, card.Height - 2);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Application.Idle -= ReturnToConsoleWhenBranchIsDone;
            base.OnFormClosed(e);
        }

        private void brh3_Click(object sender, EventArgs e)
        {

        }
    }
}
