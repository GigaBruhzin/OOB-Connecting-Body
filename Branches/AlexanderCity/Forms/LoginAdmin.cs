using OliveBranchBakes.Branches.AlexanderCity.Services;

namespace OliveBranchBakes.Branches.AlexanderCity.Forms;

public partial class LoginAdmin : Form
{
    public LoginAdmin()
    {
        InitializeComponent();
        //David Adds a thingy
        this.FormClosing += AdminLoginForm_FormClosing;
        //alright Diego, Continue. 
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
        btnLogin.Click += (_, _) =>
        {
            MessageBox.Show(
                "Authentication is not implemented. Opening the admin console preview only.",
                "Prototype Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormNavigator.Show<AdminConsoleForm>();
        };
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();
    }

    //David back at it
    private void btnGLb_Click(object sender, EventArgs e)
    {
        this.Close();
    }
    private void AdminLoginForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            var result = MessageBox.Show("Return to the home screen?", "Confirm",
                                         MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
                e.Cancel = true;   
        }
    }
    
}
