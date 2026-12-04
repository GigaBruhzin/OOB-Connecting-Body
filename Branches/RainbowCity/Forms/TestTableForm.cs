using System.ComponentModel;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Runs the rows of Docs/TestTable.md through the real services and shows
    // Expected next to Actual with Pass/Fail. Used in the weekly video.
    // It never saves an order.
    [DesignerCategory("Code")]
    public class TestTableForm : Form
    {
        private Label lblSummary;
        private DataGridView grid;

        public TestTableForm()
        {
            BuildLayout();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RunTests();
        }

        private void BuildLayout()
        {
            Text = "Olive Branch Bakes - Test Table (Checkpoint 3C)";
            Font = new Font("Segoe UI", 11F);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1300, 760);
            MinimumSize = new Size(1000, 500);

            var lblTitle = new Label
            {
                Text = "Test Table: Expected (hand-calculated) vs. Actual (from the services)",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(20, 12),
                AutoSize = true
            };

            lblSummary = new Label
            {
                Location = new Point(22, 52),
                Size = new Size(1256, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            grid = new DataGridView
            {
                Location = new Point(20, 85),
                Size = new Size(1260, 595),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = SystemColors.Window
            };
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DataBindingComplete += (s, e) => FormatGrid();

            var btnRun = new Button
            {
                Text = "&Run Again",
                Location = new Point(20, 690),
                Size = new Size(180, 55),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                UseVisualStyleBackColor = true
            };
            var btnClose = new Button
            {
                Text = "&Close",
                Location = new Point(1100, 690),
                Size = new Size(180, 55),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                UseVisualStyleBackColor = true
            };

            btnRun.Click += (s, e) => RunTests();
            btnClose.Click += (s, e) => Close();
            CancelButton = btnClose;

            Controls.AddRange(new Control[] { lblTitle, lblSummary, grid, btnRun, btnClose });
        }

        private void RunTests()
        {
            List<TestResult> results = new TestTableRunner().RunAll();

            grid.DataSource = results
                .Select(r => new { ID = r.Id, r.Purpose, r.Expected, r.Actual, Result = r.PassFail })
                .ToList();

            int passed = results.Count(r => r.Passed);
            lblSummary.Text = $"{passed} of {results.Count} rows passed. Run at {DateTime.Now:h:mm:ss tt}.";
            lblSummary.ForeColor = passed == results.Count ? Color.DarkGreen : Color.Firebrick;
        }

        private void FormatGrid()
        {
            if (grid.Columns.Count < 5)
            {
                return;
            }

            grid.Columns["ID"].FillWeight = 6;
            grid.Columns["Purpose"].FillWeight = 22;
            grid.Columns["Expected"].FillWeight = 32;
            grid.Columns["Actual"].FillWeight = 32;
            grid.Columns["Result"].FillWeight = 8;

            foreach (DataGridViewRow row in grid.Rows)
            {
                bool passed = (string)row.Cells["Result"].Value == "Pass";
                row.DefaultCellStyle.BackColor = passed ? Color.Honeydew : Color.MistyRose;
            }
        }
    }
}
