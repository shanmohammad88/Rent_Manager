using System;
using System.Drawing;
using System.Windows.Forms;
using RentalManager.Services;

namespace RentalManager.UI
{
    public partial class BuildingsForm : Form
    {
        private readonly BuildingService _service;

        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView gridBuildings;

        public BuildingsForm()
        {
            InitializeComponent();

            // Use parameterless constructor that reads connection string from DbHelper
            _service = new BuildingService();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            gridBuildings = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridBuildings).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Buildings";
            // 
            // lblName
            // 
            lblName.Location = new Point(20, 70);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 23);
            lblName.TabIndex = 1;
            lblName.Text = "Building Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 66);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 2;
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(20, 110);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(100, 23);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(150, 106);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(200, 60);
            txtAddress.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(370, 66);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 23);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add Building";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(370, 106);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 23);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete Selected";
            btnDelete.Click += btnDelete_Click;
            // 
            // gridBuildings
            // 
            gridBuildings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridBuildings.Location = new Point(20, 190);
            gridBuildings.Name = "gridBuildings";
            gridBuildings.ReadOnly = true;
            gridBuildings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridBuildings.Size = new Size(540, 200);
            gridBuildings.TabIndex = 7;
            // 
            // BuildingsForm
            // 
            ClientSize = new Size(584, 411);
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(gridBuildings);
            Name = "BuildingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Buildings";
            Load += BuildingsForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridBuildings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void BuildingsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            gridBuildings.DataSource = _service.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a building name.");
                return;
            }

            _service.Add(txtName.Text, txtAddress.Text);
            txtName.Clear();
            txtAddress.Clear();
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridBuildings.CurrentRow == null) return;

            int id = Convert.ToInt32(gridBuildings.CurrentRow.Cells["Id"].Value);
            _service.Delete(id);

            LoadData();
        }
    }
}
