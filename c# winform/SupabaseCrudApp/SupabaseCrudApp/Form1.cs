// Form1.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Supabase;
using Supabase.Postgrest;

namespace SupabaseCrudApp
{
    public partial class Form1 : Form
    {
        // --- CONFIGURATION ---
        private const string SupabaseUrl = "https://mownqplvwwkcwafbavzr.supabase.co";
        private const string SupabaseAnonKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im1vd25xcGx2d3drY3dhZmJhdnpyIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODc1MTQ2NzMsImV4cCI6MjEwMzA5MDY3M30.a5otb_nn_1bfhXRN2JQN0RvhzKW_6h6BMgKT_J9keoI";
        // ---------------------

        private Supabase.Client _supabase;

        public Form1()
        {
            InitializeComponent();
            InitializeSupabase();

            // Wire up button clicks
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            // Double click grid to populate textboxes
            dgvUsers.CellDoubleClick += DgvUsers_CellDoubleClick;

            LoadData();
        }

        private void InitializeSupabase()
        {
            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };

            _supabase = new Supabase.Client(SupabaseUrl, SupabaseAnonKey, options);
        }

        private async void LoadData()
        {
            try
            {
                btnRefresh.Enabled = false;
                btnRefresh.Text = "Loading...";

                // READ: Fetch all users
                var response = await _supabase.From<User>().Get();

                dgvUsers.DataSource = null;
                dgvUsers.DataSource = response.Models;

                // Format columns
                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns["Id"].HeaderText = "ID";
                    dgvUsers.Columns["Name"].HeaderText = "Name";
                    dgvUsers.Columns["Email"].HeaderText = "Email";
                    //dgvUsers.Columns["CreatedAt"].Visible = false; // Hide timestamp for cleaner UI
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;
                btnRefresh.Text = "Refresh";
            }
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Name and Email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newUser = new User
                {
                    Name = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                // CREATE: Insert new user
                await _supabase.From<User>().Insert(newUser);

                ClearInputs();
                LoadData();
                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!long.TryParse(txtId.Text, out long userId))
            {
                MessageBox.Show("Please select a valid user to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updatedUser = new User
                {
                    Id = userId,
                    Name = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                // UPDATE: Filter by ID and update
                await _supabase.From<User>()
                    .Filter("id", Constants.Operator.Equals, userId)
                    .Update(updatedUser);

                ClearInputs();
                LoadData();
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!long.TryParse(txtId.Text, out long userId))
            {
                MessageBox.Show("Please select a valid user to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // DELETE: Filter by ID and delete
                    await _supabase.From<User>()
                        .Filter("id", Constants.Operator.Equals, userId)
                        .Delete();

                    ClearInputs();
                    LoadData();
                    MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvUsers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtEmail.Clear();
            txtName.Focus();
        }
    }
}