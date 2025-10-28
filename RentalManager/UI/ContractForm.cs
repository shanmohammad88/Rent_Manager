using System;
using System.Linq;
using System.Windows.Forms;
using RentalManager.Services;
using RentalManager.Models;

namespace RentalManager.UI
{
 public partial class ContractForm : Form
 {
 private readonly ContractService _service;
 private readonly TenantService _tenantService;
 private readonly UnitService _unitService;
 private bool _isUpdatingTenantList;
 private bool _isUpdatingUnitList;

 private Label lblTitle;
 private Label lblTenant;
 private ComboBox cmbTenant;
 private Label lblUnit;
 private ComboBox cmbUnit;
 private Label lblStart;
 private DateTimePicker dtStart;
 private Label lblEnd;
 private DateTimePicker dtEnd;
 private Label lblRent;
 private TextBox txtRent;
 private Label lblDue;
 private NumericUpDown numDue;
 private Button btnAddContract;
 private Button btnDeleteContract;
 private DataGridView dgvContracts;

        public ContractForm()
        {
            InitializeComponent();
            _service = new ContractService();
            _tenantService = new TenantService();
            _unitService = new UnitService();
            RefreshTenantLookup(autoSelectFirst: true);
            RefreshUnitLookup(autoSelectFirst: true);
            RefreshGrid();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTenant = new Label();
            cmbTenant = new ComboBox();
            lblUnit = new Label();
            cmbUnit = new ComboBox();
            lblStart = new Label();
            dtStart = new DateTimePicker();
            lblEnd = new Label();
            dtEnd = new DateTimePicker();
            lblRent = new Label();
            txtRent = new TextBox();
            lblDue = new Label();
            numDue = new NumericUpDown();
            btnAddContract = new Button();
            btnDeleteContract = new Button();
            dgvContracts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numDue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Contracts";
            // 
            // lblTenant
            // 
            lblTenant.Location = new Point(20, 70);
            lblTenant.Name = "lblTenant";
            lblTenant.Size = new Size(100, 23);
            lblTenant.TabIndex = 1;
            lblTenant.Text = "Tenant:";
            // 
            // cmbTenant
            // 
            cmbTenant.DropDownStyle = ComboBoxStyle.DropDown;
            cmbTenant.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbTenant.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbTenant.Location = new Point(130, 66);
            cmbTenant.Name = "cmbTenant";
            cmbTenant.Size = new Size(200, 23);
            cmbTenant.TabIndex = 2;
            cmbTenant.TextUpdate += CmbTenant_TextUpdate;
            cmbTenant.Leave += CmbTenant_Leave;
            // 
            // lblUnit
            // 
            lblUnit.Location = new Point(350, 70);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(80, 23);
            lblUnit.TabIndex = 3;
            lblUnit.Text = "Unit:";
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDown;
            cmbUnit.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbUnit.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbUnit.Location = new Point(430, 66);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(180, 23);
            cmbUnit.TabIndex = 4;
            cmbUnit.TextUpdate += CmbUnit_TextUpdate;
            cmbUnit.Leave += CmbUnit_Leave;
            // 
            // lblStart
            // 
            lblStart.Location = new Point(20, 110);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(100, 23);
            lblStart.TabIndex = 5;
            lblStart.Text = "Start:";
            // 
            // dtStart
            // 
            dtStart.Location = new Point(130, 106);
            dtStart.Name = "dtStart";
            dtStart.Size = new Size(200, 23);
            dtStart.TabIndex = 6;
            // 
            // lblEnd
            // 
            lblEnd.Location = new Point(350, 110);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(80, 23);
            lblEnd.TabIndex = 7;
            lblEnd.Text = "End:";
            // 
            // dtEnd
            // 
            dtEnd.Location = new Point(430, 106);
            dtEnd.Name = "dtEnd";
            dtEnd.Size = new Size(200, 23);
            dtEnd.TabIndex = 8;
            // 
            // lblRent
            // 
            lblRent.Location = new Point(20, 150);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(100, 23);
            lblRent.TabIndex = 9;
            lblRent.Text = "Monthly Rent:";
            // 
            // txtRent
            // 
            txtRent.Location = new Point(130, 146);
            txtRent.Name = "txtRent";
            txtRent.Size = new Size(100, 23);
            txtRent.TabIndex = 10;
            // 
            // lblDue
            // 
            lblDue.Location = new Point(250, 150);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(54, 23);
            lblDue.TabIndex = 11;
            lblDue.Text = "Due Day:";
            // 
            // numDue
            // 
            numDue.Location = new Point(310, 146);
            numDue.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numDue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDue.Name = "numDue";
            numDue.Size = new Size(120, 23);
            numDue.TabIndex = 12;
            numDue.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddContract
            // 
            btnAddContract.Location = new Point(430, 146);
            btnAddContract.Name = "btnAddContract";
            btnAddContract.Size = new Size(75, 23);
            btnAddContract.TabIndex = 13;
            btnAddContract.Text = "Add Contract";
            btnAddContract.Click += BtnAddContract_Click;
            // 
            // btnDeleteContract
            // 
            btnDeleteContract.Location = new Point(540, 146);
            btnDeleteContract.Name = "btnDeleteContract";
            btnDeleteContract.Size = new Size(75, 23);
            btnDeleteContract.TabIndex = 14;
            btnDeleteContract.Text = "Delete";
            btnDeleteContract.Click += BtnDeleteContract_Click;
            // 
            // dgvContracts
            // 
            dgvContracts.Location = new Point(20, 190);
            dgvContracts.Name = "dgvContracts";
            dgvContracts.ReadOnly = true;
            dgvContracts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.Size = new Size(760, 260);
            dgvContracts.TabIndex = 15;
            // 
            // ContractForm
            // 
            ClientSize = new Size(800, 480);
            Controls.Add(lblTitle);
            Controls.Add(lblTenant);
            Controls.Add(cmbTenant);
            Controls.Add(lblUnit);
            Controls.Add(cmbUnit);
            Controls.Add(lblStart);
            Controls.Add(dtStart);
            Controls.Add(lblEnd);
            Controls.Add(dtEnd);
            Controls.Add(lblRent);
            Controls.Add(txtRent);
            Controls.Add(lblDue);
            Controls.Add(numDue);
            Controls.Add(btnAddContract);
            Controls.Add(btnDeleteContract);
            Controls.Add(dgvContracts);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ContractForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Contracts";
            ((System.ComponentModel.ISupportInitialize)numDue).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void RefreshTenantLookup(string? term = null, bool autoSelectFirst = false, bool preserveText = false)
        {
            if (_isUpdatingTenantList)
                return;

            var lookup = _tenantService.SearchTenants(term, 50).ToList();
            var previousSelection = (cmbTenant.SelectedItem as ComboBoxItem)?.Id;
            var textToRestore = preserveText ? cmbTenant.Text : null;

            _isUpdatingTenantList = true;
            cmbTenant.BeginUpdate();
            cmbTenant.Items.Clear();
            foreach (var tenant in lookup)
            {
                cmbTenant.Items.Add(new ComboBoxItem(tenant.Id, tenant.Name));
            }
            cmbTenant.EndUpdate();

            ComboBoxItem? selectedItem = null;
            if (previousSelection.HasValue)
            {
                selectedItem = cmbTenant.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Id == previousSelection.Value);
            }

            if (selectedItem != null)
            {
                cmbTenant.SelectedItem = selectedItem;
            }
            else if (autoSelectFirst && cmbTenant.Items.Count > 0)
            {
                cmbTenant.SelectedIndex = 0;
            }
            else
            {
                cmbTenant.SelectedItem = null;
            }

            if (textToRestore != null)
            {
                cmbTenant.Text = textToRestore;
                cmbTenant.SelectionStart = textToRestore.Length;
                cmbTenant.SelectionLength = 0;
            }

            _isUpdatingTenantList = false;

            if (!string.IsNullOrWhiteSpace(term) && lookup.Count > 0)
            {
                cmbTenant.DroppedDown = true;
            }
        }

        private void RefreshUnitLookup(string? term = null, bool autoSelectFirst = false, bool preserveText = false)
        {
            if (_isUpdatingUnitList)
                return;

            var lookup = _unitService.SearchVacantUnits(term, 50).ToList();
            var previousSelection = (cmbUnit.SelectedItem as ComboBoxItem)?.Id;
            var textToRestore = preserveText ? cmbUnit.Text : null;

            _isUpdatingUnitList = true;
            cmbUnit.BeginUpdate();
            cmbUnit.Items.Clear();
            foreach (var unit in lookup)
            {
                cmbUnit.Items.Add(new ComboBoxItem(unit.Id, unit.Name));
            }
            cmbUnit.EndUpdate();

            ComboBoxItem? selectedItem = null;
            if (previousSelection.HasValue)
            {
                selectedItem = cmbUnit.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Id == previousSelection.Value);
            }

            if (selectedItem != null)
            {
                cmbUnit.SelectedItem = selectedItem;
            }
            else if (autoSelectFirst && cmbUnit.Items.Count > 0)
            {
                cmbUnit.SelectedIndex = 0;
            }
            else
            {
                cmbUnit.SelectedItem = null;
            }

            if (textToRestore != null)
            {
                cmbUnit.Text = textToRestore;
                cmbUnit.SelectionStart = textToRestore.Length;
                cmbUnit.SelectionLength = 0;
            }

            _isUpdatingUnitList = false;

            if (!string.IsNullOrWhiteSpace(term) && lookup.Count > 0)
            {
                cmbUnit.DroppedDown = true;
            }
        }

        private void CmbTenant_TextUpdate(object sender, EventArgs e)
        {
            if (_isUpdatingTenantList)
                return;

            var typed = cmbTenant.Text.Trim();
            if (typed.Length < 2)
            {
                cmbTenant.DroppedDown = false;
                return;
            }

            RefreshTenantLookup(typed, autoSelectFirst: false, preserveText: true);
        }

        private void CmbTenant_Leave(object sender, EventArgs e)
        {
            if (cmbTenant.SelectedItem != null || string.IsNullOrWhiteSpace(cmbTenant.Text))
                return;

            var match = cmbTenant.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Name, cmbTenant.Text, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                cmbTenant.SelectedItem = match;
            }
            else
            {
                cmbTenant.SelectedItem = null;
            }
        }

        private void CmbUnit_TextUpdate(object sender, EventArgs e)
        {
            if (_isUpdatingUnitList)
                return;

            var typed = cmbUnit.Text.Trim();
            if (typed.Length < 1)
            {
                cmbUnit.DroppedDown = false;
                return;
            }

            RefreshUnitLookup(typed, autoSelectFirst: false, preserveText: true);
        }

        private void CmbUnit_Leave(object sender, EventArgs e)
        {
            if (cmbUnit.SelectedItem != null || string.IsNullOrWhiteSpace(cmbUnit.Text))
                return;

            var match = cmbUnit.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Name, cmbUnit.Text, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                cmbUnit.SelectedItem = match;
            }
            else
            {
                cmbUnit.SelectedItem = null;
            }
        }

 private void RefreshGrid()
 {
 dgvContracts.DataSource = null;
 dgvContracts.DataSource = _service.GetActiveContracts();
 }

 private void BtnAddContract_Click(object sender, EventArgs e)
 {
 if (cmbTenant.SelectedItem == null || cmbUnit.SelectedItem == null)
 {
 MessageBox.Show("Select tenant and unit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }
 var tenantId = ((ComboBoxItem)cmbTenant.SelectedItem).Id;
 var unitId = ((ComboBoxItem)cmbUnit.SelectedItem).Id;
 if (!decimal.TryParse(txtRent.Text.Trim(), out decimal rent))
 {
 MessageBox.Show("Invalid rent.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }
 var c = new Contract
 {
 TenantId = tenantId,
 UnitId = unitId,
 StartDate = dtStart.Value.Date,
 EndDate = dtEnd.Value.Date,
 MonthlyRent = rent,
 DueDay = (int)numDue.Value
 };
            _service.AddContract(c);
            RefreshGrid();
            RefreshUnitLookup(autoSelectFirst: true);
 }

 private void BtnDeleteContract_Click(object sender, EventArgs e)
 {
 if (dgvContracts.CurrentRow == null) return;
 int id = (int)dgvContracts.CurrentRow.Cells["Id"].Value;
 if (MessageBox.Show("Delete contract?","Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
 {
            _service.DeleteContract(id);
            RefreshGrid();
            RefreshUnitLookup(autoSelectFirst: true);
 }
 }

 private class ComboBoxItem
 {
 public int Id { get; }
 public string Name { get; }
 public ComboBoxItem(int id, string name) { Id = id; Name = name; }
 public override string ToString() => Name;
 }
 }
}