using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class DashboardForm : Form
    {
        private readonly AgContext _context;

        public DashboardForm(AgContext context)
        {
            InitializeComponent();
            _context = context;
            LoadDashboardDataAsync();
        }

        private async void LoadDashboardDataAsync()
        {
            try
            {
                // 1. Total Open Incidents
                int openIncidents = await _context.Incidents
                    .CountAsync(i => i.Status == IncidentStatus.Open || i.Status == IncidentStatus.Investigating);
                lblOpenIncidentsVal.Text = openIncidents.ToString();

                // 2. Critical Assets (Score >= 8)
                int criticalAssets = await _context.Assets
                    .CountAsync(a => a.CriticalityScore >= 8);
                lblCriticalAssetsVal.Text = criticalAssets.ToString();

                // 3. Recent Alerts (Last 10)
                var recentIncidents = await _context.Incidents
                    .OrderByDescending(i => i.ReportedDate)
                    .Take(10)
                    .Select(i => new
                    {
                        i.Id,
                        i.Title,
                        i.Severity,
                        i.Status,
                        Reported = i.ReportedDate.ToShortDateString(),
                        Analyst = i.Analyst != null ? i.Analyst.CallSign : "Unassigned"
                    })
                    .ToListAsync();

                dataGridViewRecent.DataSource = recentIncidents;
                
                // Style Grid
                dataGridViewRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIncidents_Click(object sender, EventArgs e)
        {
            // Open Incident Management Form
            var incidentForm = new IncidentForm(new AgContext()); // Create new context or use DI factory if available
            incidentForm.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var reportForm = new ReportForm();
            reportForm.Show();
        }
    }
}
