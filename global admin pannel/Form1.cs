using OliveBranchBakes.Forms;


namespace global_admin_pannel
{
    public partial class ADMIN : Form
    {
        public ADMIN()
        {
            InitializeComponent();
        }

        private void brh1_Click(object sender, EventArgs e)
        {
            //send to login page
        }

        private void brh2_Click(object sender, EventArgs e)
        {
            
            AdminLoginForm RNBWCity = new AdminLoginForm();
            RNBWCity.Show();
            this.Hide();
            
        }

        private void brh3_Click(object sender, EventArgs e)
        {
            //surely I don't need to repeat this.
        }
    }
}
