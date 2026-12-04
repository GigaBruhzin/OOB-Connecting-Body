using OliveBranchBakes.Forms;
using Phase2;

//using Ruthie Namespace
using Phase2.forms;


namespace global_admin_pannel
{
    public partial class ADMIN : Form
    {
        public ADMIN()
        {
            InitializeComponent();
        }


        private void brh2_Click(object sender, EventArgs e)
        {

            AdminLoginForm RNBWCity = new AdminLoginForm();
            RNBWCity.Show();
            this.Hide();
            RNBWCity.FormClosed += (s, args) => this.Show();

        }

        private void brh3_Click(object sender, EventArgs e)
        {
            //surely I don't need to repeat this.
        }

        private void brh1_Click_1(object sender, EventArgs e)
        {
            Login MBLBay = new Login();
            MBLBay.Show();
            this.Hide();

            MBLBay.FormClosed += (s, args) => this.Show();
        }
    }
}
