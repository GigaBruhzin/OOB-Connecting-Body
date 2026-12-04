using OliveBranchBakes.Branches.AlexanderCity.Services;

namespace OliveBranchBakes.Branches.AlexanderCity.Forms;

public partial class WelcomeForm : Form
{
    public WelcomeForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        btnOrder.Click += (_, _) => FormNavigator.Show<CustomerOrderingForm>();
        btnAccount.Click += (_, _) => FormNavigator.Show<CustomerAccountForm>();
        btnAdmin.Click += (_, _) => FormNavigator.Show<LoginAdmin>();
        btnExit.Click += (_, _) => Close();
    }

    // Called when the team admin console opens this branch: the title bar shows the
    // branch name and Exit becomes Back to Console (closing returns to the console).
    public void UseAsBranch()
    {
        Text = "Olive Branch Bakes – Alexander City";
        btnExit.Text = "Back to Console";
    }
}
