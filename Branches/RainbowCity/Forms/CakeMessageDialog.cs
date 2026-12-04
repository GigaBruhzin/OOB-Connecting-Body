using System.ComponentModel;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Small window that asks for the message on a custom decorated cake (O4).
    // The 40-character rule is checked by SchedulingService, not by this form.
    [DesignerCategory("Code")]
    public class CakeMessageDialog : Form
    {
        private readonly SchedulingService scheduling;
        private readonly int maxLength;

        private TextBox txtMessage;
        private Label lblCount;

        public CakeMessageDialog(SchedulingService scheduling, int maxLength)
        {
            this.scheduling = scheduling ?? throw new ArgumentNullException(nameof(scheduling));
            this.maxLength = maxLength;
            BuildLayout();
        }

        public string CakeMessage => txtMessage.Text.Trim();

        private void BuildLayout()
        {
            Text = "Custom Cake Message";
            Font = new Font("Segoe UI", 12F);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 230);

            var lblPrompt = new Label
            {
                Text = $"What should we write on the cake? ({maxLength} characters or less)",
                Location = new Point(20, 20),
                Size = new Size(520, 30)
            };

            txtMessage = new TextBox
            {
                Location = new Point(20, 60),
                Size = new Size(520, 29),
                TabIndex = 0
            };

            lblCount = new Label
            {
                Location = new Point(20, 98),
                Size = new Size(520, 25)
            };

            var btnOk = new Button
            {
                Text = "&Add Cake",
                Location = new Point(220, 150),
                Size = new Size(150, 55),
                TabIndex = 1,
                UseVisualStyleBackColor = true
            };

            var btnCancel = new Button
            {
                Text = "&Cancel",
                Location = new Point(390, 150),
                Size = new Size(150, 55),
                TabIndex = 2,
                DialogResult = DialogResult.Cancel,
                UseVisualStyleBackColor = true
            };

            txtMessage.TextChanged += (s, e) => UpdateCount();
            btnOk.Click += btnOk_Click;

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] { lblPrompt, txtMessage, lblCount, btnOk, btnCancel });
            UpdateCount();
        }

        private void UpdateCount()
        {
            int length = CakeMessage.Length;
            lblCount.Text = $"{length} of {maxLength} characters";
            lblCount.ForeColor = length > maxLength ? Color.Firebrick : SystemColors.ControlText;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (CakeMessage.Length == 0)
            {
                MessageBox.Show("Please type the message for the cake, or choose Cancel.",
                    "Olive Branch Bakes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string problem = scheduling.CheckCakeMessage(CakeMessage);
            if (problem != null)
            {
                MessageBox.Show(problem, "Olive Branch Bakes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
