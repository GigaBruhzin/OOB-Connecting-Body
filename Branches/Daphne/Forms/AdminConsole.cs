using OliveBranchBakes.Branches.Daphne.Models;
using OliveBranchBakes.Branches.Daphne.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace OliveBranchBakes.Branches.Daphne.Forms
{
    public partial class AdminConsole : Form
    {
        public AdminConsole()
        {
            InitializeComponent();
        }
        private void AdminConsole_Load(object sender, EventArgs e)
        {
            txtAdminInfo.Text = "This is the admin console, it will eventually allow menu items to be added and removed, prices to be adjusted, check the status of ongoing orders, as well as all orders currently not complete";

            // The grid shows the shared menu, so edits here are the same objects MenuItems reads.
            dataMenu.DataSource = MenuStore.Items;
            dataMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dataMenu.Columns["Price"] is DataGridViewColumn priceColumn)
            {
                priceColumn.DefaultCellStyle.Format = "C2";
            }

            RefreshFoodTypes();

            if (MenuStore.LoadError != null)
            {
                MessageBox.Show($"Could not read {Path.GetFileName(MenuStore.FilePath)}: {MenuStore.LoadError}\nThe default menu is loaded instead, and saving will overwrite the file.", "Admin Console");
            }
        }

        // Food type dropdown lists the types already on the menu, but a new one can be typed in.
        private void RefreshFoodTypes()
        {
            string current = cmbType.Text;
            cmbType.Items.Clear();
            foreach (string type in MenuStore.Items.Select(i => i.FoodType).Where(t => t != "").Distinct().OrderBy(t => t))
            {
                cmbType.Items.Add(type);
            }
            cmbType.Text = current;
        }

        // Every change is written to products.txt straight away.
        private void SaveMenu()
        {
            try
            {
                MenuStore.Save();
                lblStatus.Text = $"Saved to {Path.GetFileName(MenuStore.FilePath)} at {DateTime.Now:t}";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                lblStatus.Text = "Not saved";
                MessageBox.Show($"Could not save the menu: {ex.Message}", "Admin Console");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtFood.Text.Trim();
            string foodType = cmbType.Text.Trim();

            if (name == "" || foodType == "")
            {
                MessageBox.Show("Name and food type are required.", "Admin Console");
                return;
            }

            MenuStore.Items.Add(new FullMenu
            {
                FoodName = name,
                FoodType = foodType,
                AllergyTags = cmbAllergy.Text.Trim(),
                Price = double.Parse(txtPrice.Text)
            });

            txtFood.Clear();
            cmbAllergy.Text = "";
            txtPrice.Clear();
            cmbType.Text = "";
            RefreshFoodTypes();
            SaveMenu();
            txtFood.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataMenu.CurrentRow?.DataBoundItem is not FullMenu item)
            {
                MessageBox.Show("Select a menu item to remove.", "Admin Console");
                return;
            }

            if (MessageBox.Show($"Remove \"{item.FoodName}\" from the menu?", "Admin Console",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            MenuStore.Items.Remove(item);
            RefreshFoodTypes();
            SaveMenu();
        }

        // Name, food type, tags and price can all be edited in the grid; save once the edit is finished.
        private void dataMenu_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            RefreshFoodTypes();
            SaveMenu();
        }

        // A bad value (for example text in the Price cell) shows a message instead of an error dialog.
        private void dataMenu_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("That value isn't valid for this column. Prices must be numbers.", "Admin Console");
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Login HomePage = new Login();
            HomePage.Show();
            this.Hide();
        }

        private void btnCompleteAdmin_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnCustomer_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Womp. :(");
        }

    }
}
