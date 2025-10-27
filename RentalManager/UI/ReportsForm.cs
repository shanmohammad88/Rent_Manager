using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using RentalManager.Services;
using System.IO;
using System.Diagnostics;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace RentalManager.UI
{
 public partial class ReportsForm : Form
 {
 private readonly PaymentService _paymentService;
 private readonly ContractService _contractService;

 private ComboBox cmbMonth;
 private Button btnDueList;
 private Button btnPaidSummary;
 private DataGridView dgvReport;
 private Button btnExportPdf;

 public ReportsForm()
 {
 InitializeComponent();
 _paymentService = new PaymentService();
 _contractService = new ContractService();
 }

 private void InitializeComponent()
 {
 this.cmbMonth = new ComboBox();
 this.btnDueList = new Button();
 this.btnPaidSummary = new Button();
 this.dgvReport = new DataGridView();
 this.btnExportPdf = new Button();
 ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
 this.SuspendLayout();
 //
 this.cmbMonth.Location = new System.Drawing.Point(20,20);
 this.cmbMonth.Size = new System.Drawing.Size(150,23);
 // populate months
 for (int i =0; i <12; i++) this.cmbMonth.Items.Add(DateTime.Now.AddMonths(i).ToString("yyyy-MM"));
 this.cmbMonth.SelectedIndex =0;
 //
 this.btnDueList.Location = new System.Drawing.Point(200,20);
 this.btnDueList.Text = "Rent Due List";
 this.btnDueList.Click += BtnDueList_Click;
 //
 this.btnPaidSummary.Location = new System.Drawing.Point(320,20);
 this.btnPaidSummary.Text = "Paid Summary";
 this.btnPaidSummary.Click += BtnPaidSummary_Click;
 //
 this.btnExportPdf.Location = new System.Drawing.Point(460,20);
 this.btnExportPdf.Text = "Export PDF";
 this.btnExportPdf.Click += BtnExportPdf_Click;
 //
 this.dgvReport.Location = new System.Drawing.Point(20,60);
 this.dgvReport.Size = new System.Drawing.Size(760,360);
 this.dgvReport.ReadOnly = true;
 this.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
 //
 this.ClientSize = new System.Drawing.Size(800,480);
 this.Controls.Add(this.cmbMonth);
 this.Controls.Add(this.btnDueList);
 this.Controls.Add(this.btnPaidSummary);
 this.Controls.Add(this.btnExportPdf);
 this.Controls.Add(this.dgvReport);
 this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
 this.MaximizeBox = false;
 this.StartPosition = FormStartPosition.CenterScreen;
 this.Text = "Reports";
 ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
 this.ResumeLayout(false);
 this.PerformLayout();
 }

 private void BtnDueList_Click(object sender, EventArgs e)
 {
 var month = cmbMonth.Text; // format yyyy-MM
 var monthStart = DateTime.ParseExact(month + "-01", "yyyy-MM-dd", null);
 var monthEnd = monthStart.AddMonths(1).AddDays(-1);
 var contracts = _contractService.GetActiveContracts();
 var due = contracts.Where(c => c.StartDate <= monthEnd && c.EndDate >= monthStart)
 .Select(c => new { c.Id, c.TenantId, c.UnitId, c.MonthlyRent, c.DueDay }).ToList();
 var paid = _paymentService.GetPaymentsByMonth(month).Select(p => (int)p.TenantId).Distinct().ToList();
 var dueList = due.Where(d => !paid.Contains(d.TenantId)).ToList();
 dgvReport.DataSource = dueList;
 }

 private void BtnPaidSummary_Click(object sender, EventArgs e)
 {
 var month = cmbMonth.Text;
 var payments = _paymentService.GetPaymentsByMonth(month);
 dgvReport.DataSource = payments;
 }

 private void BtnExportPdf_Click(object sender, EventArgs e)
 {
 try
 {
 if (dgvReport.DataSource == null)
 {
 MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
 return;
 }

 var headers = new List<string>();
 foreach (DataGridViewColumn col in dgvReport.Columns)
 {
 headers.Add(string.IsNullOrWhiteSpace(col.HeaderText) ? col.Name : col.HeaderText);
 }

 var rows = new List<string[]>();
 foreach (DataGridViewRow row in dgvReport.Rows)
 {
 if (row.IsNewRow) continue;
 var cells = new string[headers.Count];
 for (int i =0; i < headers.Count; i++)
 {
 var val = row.Cells[i].Value;
 cells[i] = val?.ToString() ?? string.Empty;
 }
 rows.Add(cells);
 }

 var title = this.Text + " - " + (cmbMonth?.Text ?? DateTime.Now.ToString("yyyy-MM"));
 var doc = new SimpleTableDocument(title, headers.ToArray(), rows);
 var fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
 doc.GeneratePdf(fileName);
 Process.Start(new ProcessStartInfo(fileName) { UseShellExecute = true });
 }
 catch (Exception ex)
 {
 MessageBox.Show("Export failed: " + ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }
 }

 // Simple QuestPDF document to render a header and a table
 internal class SimpleTableDocument : IDocument
 {
 private readonly string _title;
 private readonly string[] _headers;
 private readonly List<string[]> _rows;

 public SimpleTableDocument(string title, string[] headers, List<string[]> rows)
 {
 _title = title;
 _headers = headers;
 _rows = rows;
 }

 public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

 public void Compose(IDocumentContainer container)
 {
 container.Page(page =>
 {
 page.Margin(20);
 // Use default page size
 page.PageColor(Colors.White);
 page.DefaultTextStyle(x => x.FontSize(11));

 page.Header().Element(h => h.Text(_title).FontSize(16).SemiBold());

 page.Content().PaddingVertical(5).Element(c => BuildTable(c));

 page.Footer().AlignCenter().Text(t =>
 {
 t.Span("Generated: ").SemiBold();
 t.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
 });
 });
 }

 private void BuildTable(IContainer container)
 {
 container.Table(table =>
 {
 table.ColumnsDefinition(columns =>
 {
 for (int i =0; i < _headers.Length; i++)
 columns.RelativeColumn();
 });

 table.Header(header =>
 {
 for (int i =0; i < _headers.Length; i++)
 {
 header.Cell().Element(cell => cell.Padding(4).Text(_headers[i]).SemiBold());
 }
 });

 foreach (var row in _rows)
 {
 for (int i =0; i < _headers.Length; i++)
 {
 var text = i < row.Length ? row[i] : string.Empty;
 table.Cell().Element(cell => cell.Padding(3).Text(text));
 }
 }
 });
 }
 }
}
