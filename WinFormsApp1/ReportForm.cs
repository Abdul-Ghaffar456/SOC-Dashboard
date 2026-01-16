using Microsoft.Reporting.WinForms;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

namespace WinFormsApp1
{
    public partial class ReportForm : Form
    {
        private readonly AgContext _context;

        public ReportForm()
        {
            InitializeComponent();
            _context = new AgContext(); // Using direct instantiation for simplicity, could inject via ctor
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Fetch Data
                var incidents = _context.Incidents
                    .Select(i => new 
                    {
                        i.Title,
                        Severity = i.Severity.ToString(),
                        Status = i.Status.ToString(),
                        i.ReportedDate
                    })
                    .ToList();

                // 2. Setup Report
                this.reportViewer1.LocalReport.ReportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BasicReport.rdlc");
                
                // 3. Clear and Add Data Source
                this.reportViewer1.LocalReport.DataSources.Clear();
                // "IncidentDataSet" must match the <DataSet Name="..."> in the RDLC XML
                this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("IncidentDataSet", incidents));

                // 4. Update
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading report: {ex.Message} - {ex.InnerException?.Message}", "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
