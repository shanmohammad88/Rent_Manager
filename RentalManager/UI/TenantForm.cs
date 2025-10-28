using System;
using System.Linq;
using System.Windows.Forms;
using RentalManager.Services;
using RentalManager.Models;

namespace RentalManager.UI
{
    public partial class TenantForm : Form
    {
        private readonly TenantService _service;
        private readonly BuildingService _buildingService;
        private readonly UnitService _unitService;
        private bool _isUpdatingUnits;

        private Label lblTitle;
        private Label lblTenantName;
        private TextBox txtTenantName;
        private Label lblMobile;
        private TextBox txtMobile;
        private Label lblIDProof;
        private TextBox txtIDProof;
        private Label lblUnit;
        private ComboBox cmbUnits;
        private Button btnAddTenant;
        private Button btnDeleteTenant;
        private DataGridView dgvTenants;

        public TenantForm()
        {
            InitializeComponent();
            _service = new TenantService();
            _buildingService = new BuildingService();
            _unitService = new UnitService();
            RefreshVacantUnits(autoSelectFirst: true);
            RefreshGrid();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTenantName = new Label();
            txtTenantName = new TextBox();
            lblMobile = new Label();
            txtMobile = new TextBox();
            lblIDProof = new Label();
            txtIDProof = new TextBox();
            lblUnit = new Label();
            cmbUnits = new ComboBox();
            btnAddTenant = new Button();
            btnDeleteTenant = new Button();
            dgvTenants = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTenants).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Tenants";
            // 
            // lblTenantName
            // 
            lblTenantName.Location = new Point(20, 70);
            lblTenantName.Name = "lblTenantName";
            lblTenantName.Size = new Size(100, 23);
            lblTenantName.TabIndex = 1;
            lblTenantName.Text = "Tenant Name:";
            // 
            // txtTenantName
            // 
            txtTenantName.Location = new Point(130, 66);
            txtTenantName.Name = "txtTenantName";
            txtTenantName.Size = new Size(180, 23);
            txtTenantName.TabIndex = 2;
            // 
            // lblMobile
            // 
            lblMobile.Location = new Point(20, 110);
            lblMobile.Name = "lblMobile";
            lblMobile.Size = new Size(100, 23);
            lblMobile.TabIndex = 3;
            lblMobile.Text = "Mobile:";
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(130, 106);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(180, 23);
            txtMobile.TabIndex = 4;
            // 
            // lblIDProof
            // 
            lblIDProof.Location = new Point(20, 150);
            lblIDProof.Name = "lblIDProof";
            lblIDProof.Size = new Size(100, 23);
            lblIDProof.TabIndex = 5;
            lblIDProof.Text = "ID Proof No:";
            // 
            // txtIDProof
            // 
            txtIDProof.Location = new Point(130, 146);
            txtIDProof.Name = "txtIDProof";
            txtIDProof.Size = new Size(180, 23);
            txtIDProof.TabIndex = 6;
            // 
            // lblUnit
            // 
            lblUnit.Location = new Point(330, 70);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(100, 23);
            lblUnit.TabIndex = 7;
            lblUnit.Text = "Vacant Units:";
            // 
            // cmbUnits
            // 
            cmbUnits.DropDownStyle = ComboBoxStyle.DropDown;
            cmbUnits.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbUnits.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbUnits.Location = new Point(430, 66);
            cmbUnits.Name = "cmbUnits";
            cmbUnits.Size = new Size(180, 23);
            cmbUnits.TabIndex = 8;
            cmbUnits.TextUpdate += CmbUnits_TextUpdate;
            cmbUnits.Leave += CmbUnits_Leave;
            // 
            // btnAddTenant
            // 
            btnAddTenant.Location = new Point(430, 106);
            btnAddTenant.Name = "btnAddTenant";
            btnAddTenant.Size = new Size(75, 23);
            btnAddTenant.TabIndex = 9;
            btnAddTenant.Text = "Add Tenant";
            btnAddTenant.Click += BtnAddTenant_Click;
            // 
            // btnDeleteTenant
            // 
            btnDeleteTenant.Location = new Point(530, 106);
            btnDeleteTenant.Name = "btnDeleteTenant";
            btnDeleteTenant.Size = new Size(75, 23);
            btnDeleteTenant.TabIndex = 10;
            btnDeleteTenant.Text = "Delete";
            btnDeleteTenant.Click += BtnDeleteTenant_Click;
            // 
            // dgvTenants
            // 
            dgvTenants.Location = new Point(20, 190);
            dgvTenants.MultiSelect = false;
            dgvTenants.Name = "dgvTenants";
            dgvTenants.ReadOnly = true;
            dgvTenants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTenants.Size = new Size(720, 260);
            dgvTenants.TabIndex = 11;
            // 
            // TenantForm
            // 
            ClientSize = new Size(760, 480);
            Controls.Add(lblTitle);
            Controls.Add(lblTenantName);
            Controls.Add(txtTenantName);
            Controls.Add(lblMobile);
            Controls.Add(txtMobile);
            Controls.Add(lblIDProof);
            Controls.Add(txtIDProof);
            Controls.Add(lblUnit);
            Controls.Add(cmbUnits);
            Controls.Add(btnAddTenant);
            Controls.Add(btnDeleteTenant);
            Controls.Add(dgvTenants);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "TenantForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tenants";
            Load += TenantForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTenants).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void RefreshVacantUnits(string? term = null, bool autoSelectFirst = false, bool preserveText = false)
        {
            if (_isUpdatingUnits)
                return;

            var lookup = _unitService.SearchVacantUnits(term, 50).ToList();
            var previousSelection = (cmbUnits.SelectedItem as ComboBoxItem)?.Id;
            var textToRestore = preserveText ? cmbUnits.Text : null;

            _isUpdatingUnits = true;
            cmbUnits.BeginUpdate();
            cmbUnits.Items.Clear();
            foreach (var unit in lookup)
            {
                cmbUnits.Items.Add(new ComboBoxItem(unit.Id, unit.Name));
            }
            cmbUnits.EndUpdate();

            ComboBoxItem? selectedItem = null;
            if (previousSelection.HasValue)
            {
                selectedItem = cmbUnits.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Id == previousSelection.Value);
            }

            if (selectedItem != null)
            {
                cmbUnits.SelectedItem = selectedItem;
            }
            else if (autoSelectFirst && cmbUnits.Items.Count > 0)
            {
                cmbUnits.SelectedIndex = 0;
            }
            else
            {
                cmbUnits.SelectedItem = null;
            }

            if (textToRestore != null)
            {
                cmbUnits.Text = textToRestore;
                cmbUnits.SelectionStart = textToRestore.Length;
                cmbUnits.SelectionLength = 0;
            }

            _isUpdatingUnits = false;

            if (!string.IsNullOrWhiteSpace(term) && lookup.Count > 0)
            {
                cmbUnits.DroppedDown = true;
            }
        }

        private void CmbUnits_TextUpdate(object sender, EventArgs e)
        {
            if (_isUpdatingUnits)
                return;

            var typed = cmbUnits.Text.Trim();
            if (typed.Length < 1)
            {
                cmbUnits.DroppedDown = false;
                return;
            }

            RefreshVacantUnits(typed, autoSelectFirst: false, preserveText: true);
        }

        private void CmbUnits_Leave(object sender, EventArgs e)
        {
            if (cmbUnits.SelectedItem != null || string.IsNullOrWhiteSpace(cmbUnits.Text))
                return;

            var match = cmbUnits.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Name, cmbUnits.Text, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                cmbUnits.SelectedItem = match;
            }
            else
            {
                cmbUnits.SelectedItem = null;
            }
        }

        private void RefreshGrid()
        {
            dgvTenants.DataSource = null;
            dgvTenants.DataSource = _service.GetAll();
        }

        private void BtnAddTenant_Click(object sender, EventArgs e)
        {
            string name = txtTenantName.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string idp = txtIDProof.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Tenant name required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? unitId = null;
            if (cmbUnits.SelectedItem != null)
                unitId = ((ComboBoxItem)cmbUnits.SelectedItem).Id;

            var t = new Tenant { Name = name, Mobile = mobile, IDProof = idp, UnitId = unitId };
            _service.Add(t);

            RefreshGrid();
            RefreshVacantUnits(autoSelectFirst: true);

            txtTenantName.Clear();
            txtMobile.Clear();
            txtIDProof.Clear();
        }

        private void BtnDeleteTenant_Click(object sender, EventArgs e)
        {
            if (dgvTenants.CurrentRow == null)
            {
                MessageBox.Show("Select tenant first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvTenants.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("Delete tenant?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _service.Delete(id);
                RefreshGrid();
                RefreshVacantUnits(autoSelectFirst: true);
            }
        }

        private class ComboBoxItem
        {
            public int Id { get; }
            public string Name { get; }
            public ComboBoxItem(int id, string name)
            {
                Id = id;
                Name = name;
            }
            public override string ToString() => Name;
        }

        private void TenantForm_Load(object sender, EventArgs e)
        {

        }
    }
}
