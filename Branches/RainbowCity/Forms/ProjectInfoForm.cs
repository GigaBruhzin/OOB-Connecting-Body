namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    public partial class ProjectInfoForm : Form
    {
        public ProjectInfoForm()
        {
            InitializeComponent();
        }

        private void ProjectInfoForm_Load(object sender, EventArgs e)
        {
            lblDateValue.Text = DateTime.Today.ToShortDateString();
        }

        private void btnDataCheck_Click(object sender, EventArgs e)
        {
            using (DataCheckForm dataForm = new DataCheckForm())
            {
                dataForm.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
