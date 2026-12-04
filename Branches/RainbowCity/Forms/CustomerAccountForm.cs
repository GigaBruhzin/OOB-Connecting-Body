using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Sign in or create an account, then order. The rules (password check, duplicate
    // accounts, hashing) live in AccountService; this form only collects input.
    public partial class CustomerAccountForm : Form
    {
        private readonly AccountService accountService;

        public CustomerAccountForm()
        {
            InitializeComponent();
            accountService = new AccountService();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                AccountCustomer account = accountService.SignIn(txtSignInPhone.Text, txtSignInPassword.Text);
                txtSignInPassword.Clear();
                OpenOrderForm(account);
            }
            catch (ArgumentException ex)
            {
                txtSignInPassword.Clear();
                txtSignInPassword.Focus();
                ShowFriendly(ex.Message);
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            try
            {
                AccountCustomer account = accountService.CreateAccount(
                    txtNewFirstName.Text, txtNewLastName.Text, txtNewPhone.Text, txtNewEmail.Text, txtNewPassword.Text);
                txtNewPassword.Clear();

                ShowFriendly($"Welcome, {account.FirstName}! Your account was created. " +
                    "Next time, sign in with your phone number or email and your password.");
                OpenOrderForm(account);
            }
            catch (ArgumentException ex)
            {
                ShowFriendly(ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Your account could not be saved. Please try again." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Save Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenOrderForm(AccountCustomer account)
        {
            CustomerOrderForm orderForm = new CustomerOrderForm(account);
            this.Hide();
            orderForm.ShowDialog();
            this.Close();
        }

        private static void ShowFriendly(string message)
        {
            MessageBox.Show(message, "Olive Branch Bakes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
