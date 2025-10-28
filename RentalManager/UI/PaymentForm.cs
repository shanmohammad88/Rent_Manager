using System;
using System.Linq;
using System.Windows.Forms;
using RentalManager.Services;
using RentalManager.Models;

namespace RentalManager.UI
{
 public partial class PaymentForm : Form
 {
 private readonly PaymentService _service;
 private readonly TenantService _tenantService;
 private readonly ContractService _contractService;

 private ComboBox cmbTenant;
 private Label lblUnit;
 private TextBox txtUnit;
 private Label lblContractRent;
 private TextBox txtRent;
 private Label lblDate;
 private DateTimePicker dtDate;
 private Label lblAmount;
 private TextBox txtAmount;
 private Label lblMode;
 private ComboBox cmbMode;
 private Button btnAddPayment;
 private DataGridView dgvPayments;

        private bool _isUpdatingTenantList;

        public PaymentForm()
        {
            InitializeComponent();
            _service = new PaymentService();
            _tenantService = new TenantService();
            _contractService = new ContractService();
            RefreshTenantLookup(autoSelectFirst: true);
        }

        private void InitializeComponent()
        {
            cmbTenant = new ComboBox();
            lblUnit = new Label();
            txtUnit = new TextBox();
            lblContractRent = new Label();
            txtRent = new TextBox();
            lblDate = new Label();
            dtDate = new DateTimePicker();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblMode = new Label();
            cmbMode = new ComboBox();
            btnAddPayment = new Button();
            dgvPayments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // cmbTenant
            // 
            cmbTenant.DropDownStyle = ComboBoxStyle.DropDown;
            cmbTenant.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbTenant.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbTenant.Location = new Point(20, 40);
            cmbTenant.Name = "cmbTenant";
            cmbTenant.Size = new Size(250, 23);
            cmbTenant.TabIndex = 0;
            cmbTenant.SelectedIndexChanged += CmbTenant_SelectedIndexChanged;
            cmbTenant.TextUpdate += CmbTenant_TextUpdate;
            cmbTenant.Leave += CmbTenant_Leave;
            // 
            // lblUnit
            // 
            lblUnit.Location = new Point(290, 40);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(34, 23);
            lblUnit.TabIndex = 1;
            lblUnit.Text = "Unit:";
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(330, 36);
            txtUnit.Name = "txtUnit";
            txtUnit.ReadOnly = true;
            txtUnit.Size = new Size(100, 23);
            txtUnit.TabIndex = 2;
            // 
            // lblContractRent
            // 
            lblContractRent.Location = new Point(20, 80);
            lblContractRent.Name = "lblContractRent";
            lblContractRent.Size = new Size(100, 23);
            lblContractRent.TabIndex = 3;
            lblContractRent.Text = "Monthly Rent:";
            // 
            // txtRent
            // 
            txtRent.Location = new Point(120, 76);
            txtRent.Name = "txtRent";
            txtRent.ReadOnly = true;
            txtRent.Size = new Size(100, 23);
            txtRent.TabIndex = 4;
            // 
            // lblDate
            // 
            lblDate.Location = new Point(20, 120);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(100, 23);
            lblDate.TabIndex = 5;
            lblDate.Text = "Payment Date:";
            // 
            // dtDate
            // 
            dtDate.Location = new Point(120, 116);
            dtDate.Name = "dtDate";
            dtDate.Size = new Size(200, 23);
            dtDate.TabIndex = 6;
            // 
            // lblAmount
            // 
            lblAmount.Location = new Point(20, 160);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(100, 23);
            lblAmount.TabIndex = 7;
            lblAmount.Text = "Amount:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(120, 156);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 23);
            txtAmount.TabIndex = 8;
            // 
            // lblMode
            // 
            lblMode.Location = new Point(297, 160);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(41, 23);
            lblMode.TabIndex = 9;
            lblMode.Text = "Mode:";
            // 
            // cmbMode
            // 
            cmbMode.Items.AddRange(new object[] { "Cash", "Card", "Online" });
            cmbMode.Location = new Point(340, 156);
            cmbMode.Name = "cmbMode";
            cmbMode.Size = new Size(121, 23);
            cmbMode.TabIndex = 10;
            // 
            // btnAddPayment
            // 
            btnAddPayment.Location = new Point(500, 156);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(75, 23);
            btnAddPayment.TabIndex = 11;
            btnAddPayment.Text = "Add Payment";
            btnAddPayment.Click += BtnAddPayment_Click;
            // 
            // dgvPayments
            // 
            dgvPayments.Location = new Point(20, 200);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(760, 260);
            dgvPayments.TabIndex = 12;
            // 
            // PaymentForm
            // 
            ClientSize = new Size(800, 480);
            Controls.Add(cmbTenant);
            Controls.Add(lblUnit);
            Controls.Add(txtUnit);
            Controls.Add(lblContractRent);
            Controls.Add(txtRent);
            Controls.Add(lblDate);
            Controls.Add(dtDate);
            Controls.Add(lblAmount);
            Controls.Add(txtAmount);
            Controls.Add(lblMode);
            Controls.Add(cmbMode);
            Controls.Add(btnAddPayment);
            Controls.Add(dgvPayments);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "PaymentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payments";
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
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

 private void CmbTenant_SelectedIndexChanged(object sender, EventArgs e)
 {
 if (cmbTenant.SelectedItem == null) return;
 var tenantId = ((ComboBoxItem)cmbTenant.SelectedItem).Id;
 // load latest active contract for tenant
 var contracts = _contractService.GetActiveContracts().Where(c => c.TenantId == tenantId).ToList();
 if (contracts.Any())
 {
 var c = contracts.First();
 txtUnit.Text = _contractService.GetUnitName(c.UnitId);
 txtRent.Text = c.MonthlyRent.ToString();
 dgvPayments.DataSource = _service.GetPaymentsByTenant(tenantId);
 }
 else
 {
 txtUnit.Text = string.Empty;
 txtRent.Text = string.Empty;
 dgvPayments.DataSource = null;
 }
 }

 private void BtnAddPayment_Click(object sender, EventArgs e)
 {
 if (cmbTenant.SelectedItem == null) return;
 var tenantId = ((ComboBoxItem)cmbTenant.SelectedItem).Id;
 if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount))
 {
 MessageBox.Show("Invalid amount", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }
 var contracts = _contractService.GetActiveContracts().Where(c => c.TenantId == tenantId).ToList();
 if (!contracts.Any())
 {
 MessageBox.Show("No active contract found for tenant", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }
 var c = contracts.First();
 var paymentMonth = dtDate.Value.ToString("yyyy-MM");
 _service.AddPayment(tenantId, c.Id, c.UnitId, dtDate.Value.Date, amount, cmbMode.Text, paymentMonth);
 MessageBox.Show("Payment recorded", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
 dgvPayments.DataSource = _service.GetPaymentsByTenant(tenantId);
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
