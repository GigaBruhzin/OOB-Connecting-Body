using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OliveBranchBakes
{
    public partial class frmAdminLogin : Form
    {
        public frmAdminLogin()
        {
            InitializeComponent();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtAdUser.Text == "admin1")
            {
                if (txtAdPass.Text == "admin1")
                {
                    frmAdminConsole Admin = new frmAdminConsole();
                    Admin.Show();
                    this.Hide();
                }
            }
        }
    }
}
