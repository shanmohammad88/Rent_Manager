using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RentalManager.Services;
using RentalManager.Models;

namespace RentalManager.UI
{
    public partial class UnitsForm : Form
    {
        private readonly UnitService _service;
        private readonly BuildingService _buildingService;

        private Label lblTitle;
        private Label lblUnitNumber;
        private TextBox txtUnitNumber;
        private Label lblFloor;
        private TextBox txtFloor;
        private Label lblBuilding;
        private ComboBox cmbBuilding;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView dgvUnits;

        public UnitsForm()
        {
            InitializeComponent();
            _service = new UnitService();
            _buildingService = new BuildingService();
            RefreshGrid();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUnitNumber = new Label();
            txtUnitNumber = new TextBox();
            lblFloor = new Label();
            txtFloor = new TextBox();
            lblBuilding = new Label();
            cmbBuilding = new ComboBox();
            cmbStatus = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            dgvUnits = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUnits).BeginInit();
            SuspendLayout();

            // Title
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(200, 25);
            lblTitle.Text = "Manage Units";

            // Unit Number
            lblUnitNumber.Location = new Point(20, 70);
            lblUnitNumber.Size = new Size(100, 23);
            lblUnitNumber.Text = "Unit Number:";
            txtUnitNumber.Location = new Point(130, 66);
            txtUnitNumber.Size = new Size(180, 23);

            // Floor
            lblFloor.Location = new Point(20, 110);
            lblFloor.Size = new Size(100, 23);
            lblFloor.Text = "Floor Number:";
            txtFloor.Location = new Point(130, 106);
            txtFloor.Size = new Size(60, 23);

            // Building ComboBox
            lblBuilding.Location = new Point(20, 150);
            lblBuilding.Size = new Size(100, 23);
            lblBuilding.Text = "Building:";
            cmbBuilding.Location = new Point(130, 146);
            cmbBuilding.Size = new Size(180, 23);
            cmbBuilding.DropDownStyle = ComboBoxStyle.DropDown;
            cmbBuilding.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbBuilding.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cmbBuilding.TextChanged += CmbBuilding_TextChanged;

            // Status ComboBox
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Vacant", "Occupied" });
            cmbStatus.Location = new Point(330, 66);
            cmbStatus.Size = new Size(120, 23);
            cmbStatus.SelectedIndex = 0;

            // Buttons
            btnAdd.Location = new Point(330, 106);
            btnAdd.Size = new Size(75, 23);
            btnAdd.Text = "Add";
            btnAdd.Click += BtnAdd_Click;

            btnDelete.Location = new Point(420, 106);
            btnDelete.Size = new Size(75, 23);
            btnDelete.Text = "Delete";
            btnDelete.Click += BtnDelete_Click;

            // DataGridView
            dgvUnits.Location = new Point(20, 190);
            dgvUnits.MultiSelect = false;
            dgvUnits.ReadOnly = true;
            dgvUnits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUnits.Size = new Size(560, 260);

            // Form
            ClientSize = new Size(600, 480);
            Controls.Add(lblTitle);
            Controls.Add(lblUnitNumber);
            Controls.Add(txtUnitNumber);
            Controls.Add(lblFloor);
            Controls.Add(txtFloor);
            Controls.Add(lblBuilding);
            Controls.Add(cmbBuilding);
            Controls.Add(cmbStatus);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(dgvUnits);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Units";

            ((System.ComponentModel.ISupportInitialize)dgvUnits).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // Dynamic search for buildings
        private void CmbBuilding_TextChanged(object sender, EventArgs e)
        {
            string typed = cmbBuilding.Text.Trim();
            if (typed.Length < 2) return; // only start after 2 letters

            var matches = _buildingService.GetAll()
                .Where(b => b.Name.StartsWith(typed, StringComparison.OrdinalIgnoreCase))
                .Take(50) // limit to top 50 matches
                .Select(b => new ComboBoxItem((int)b.Id, b.Name))
                .ToArray();

            cmbBuilding.Items.Clear();
            cmbBuilding.Items.AddRange(matches);

            cmbBuilding.DroppedDown = true; // show dropdown
            cmbBuilding.SelectionStart = cmbBuilding.Text.Length;
            cmbBuilding.SelectionLength = 0;
        }

        private void RefreshGrid()
        {
            dgvUnits.DataSource = null;
            dgvUnits.DataSource = _service.GetAll();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbBuilding.SelectedItem == null)
            {
                MessageBox.Show("Please select a building.", "Validation");
                return;
            }

            string unitNumber = txtUnitNumber.Text.Trim();
            if (string.IsNullOrEmpty(unitNumber))
            {
                MessageBox.Show("Please enter unit number.", "Validation");
                return;
            }

            if (!int.TryParse(txtFloor.Text.Trim(), out int floor))
            {
                MessageBox.Show("Floor must be a number.", "Validation");
                return;
            }

            var cb = (ComboBoxItem)cmbBuilding.SelectedItem;
            var unit = new Unit
            {
                BuildingId = cb.Id,
                UnitNumber = unitNumber,
                FloorNumber = floor,
                Status = (string)cmbStatus.SelectedItem
            };

            _service.Add(unit);
            RefreshGrid();

            txtUnitNumber.Clear();
            txtFloor.Clear();
            cmbStatus.SelectedIndex = 0;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUnits.CurrentRow == null)
            {
                MessageBox.Show("Please select a unit.");
                return;
            }

            int id = (int)dgvUnits.CurrentRow.Cells["Id"].Value;
            if (MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.Delete(id);
                RefreshGrid();
            }
        }

        private class ComboBoxItem
        {
            public int Id { get; }
            public string Name { get; }
            public ComboBoxItem(int id, string name)
            {
                Id = id; Name = name;
            }
            public override string ToString() => Name;
        }
    }
}
