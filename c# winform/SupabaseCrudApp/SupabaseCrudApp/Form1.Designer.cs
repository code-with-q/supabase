// Form1.Designer.cs
namespace SupabaseCrudApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Text = "Supabase CRUD App";

            // dgvUsers
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Location = new System.Drawing.Point(20, 60);
            this.dgvUsers.Size = new System.Drawing.Size(540, 250);
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));

            // Input Fields
            int inputY = 330;
            int labelX = 20;
            int inputX = 100;

            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(labelX, inputY + 3); this.lblId.Text = "ID:";
            this.txtId.Location = new System.Drawing.Point(inputX, inputY); this.txtId.Size = new System.Drawing.Size(100, 23);

            this.lblName.AutoSize = true; this.lblName.Location = new System.Drawing.Point(labelX, inputY + 33); this.lblName.Text = "Name:";
            this.txtName.Location = new System.Drawing.Point(inputX, inputY + 30); this.txtName.Size = new System.Drawing.Size(200, 23);

            this.lblEmail.AutoSize = true; this.lblEmail.Location = new System.Drawing.Point(labelX, inputY + 63); this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(inputX, inputY + 60); this.txtEmail.Size = new System.Drawing.Size(200, 23);

            // Buttons
            int btnY = 420;
            this.btnAdd.Location = new System.Drawing.Point(20, btnY); this.btnAdd.Size = new System.Drawing.Size(100, 30); this.btnAdd.Text = "Add";
            this.btnUpdate.Location = new System.Drawing.Point(130, btnY); this.btnUpdate.Size = new System.Drawing.Size(100, 30); this.btnUpdate.Text = "Update";
            this.btnDelete.Location = new System.Drawing.Point(240, btnY); this.btnDelete.Size = new System.Drawing.Size(100, 30); this.btnDelete.Text = "Delete";
            this.btnRefresh.Location = new System.Drawing.Point(460, btnY); this.btnRefresh.Size = new System.Drawing.Size(100, 30); this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));

            // Form1
            this.ClientSize = new System.Drawing.Size(580, 470);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.lblId); this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblName); this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblEmail); this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnAdd); this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete); this.Controls.Add(this.btnRefresh);
            this.Text = "Supabase CRUD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
    }
}