
namespace WinFormsApp1
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            btnReports = new Button();
            btnIncidents = new Button();
            btnDashboard = new Button();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelContent = new Panel();
            lblRecentAlerts = new Label();
            dataGridViewRecent = new DataGridView();
            panelCard2 = new Panel();
            lblCriticalAssetsVal = new Label();
            lblCriticalAssets = new Label();
            panelCard1 = new Panel();
            lblOpenIncidentsVal = new Label();
            lblOpenIncidents = new Label();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecent).BeginInit();
            panelCard2.SuspendLayout();
            panelCard1.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(30, 30, 45);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnIncidents);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Margin = new Padding(3, 4, 3, 4);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(229, 800);
            panelSidebar.TabIndex = 0;
            // 
            // btnReports
            // 
            btnReports.Dock = DockStyle.Top;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10F);
            btnReports.ForeColor = Color.Gainsboro;
            btnReports.Location = new Point(0, 117);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(229, 50);
            btnReports.TabIndex = 2;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnIncidents
            // 
            btnIncidents.Dock = DockStyle.Top;
            btnIncidents.FlatAppearance.BorderSize = 0;
            btnIncidents.FlatStyle = FlatStyle.Flat;
            btnIncidents.Font = new Font("Segoe UI", 10F);
            btnIncidents.ForeColor = Color.Gainsboro;
            btnIncidents.Location = new Point(0, 67);
            btnIncidents.Name = "btnIncidents";
            btnIncidents.Size = new Size(229, 50);
            btnIncidents.TabIndex = 1;
            btnIncidents.Text = "Incident Management";
            btnIncidents.UseVisualStyleBackColor = true;
            btnIncidents.Click += btnIncidents_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.Gainsboro;
            btnDashboard.Location = new Point(0, 0);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(229, 67);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(45, 45, 45);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(229, 0);
            panelHeader.Margin = new Padding(3, 4, 3, 4);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(914, 80);
            panelHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(23, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(321, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Abdul Ghaffar SOC Platform";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(240, 240, 240);
            panelContent.Controls.Add(lblRecentAlerts);
            panelContent.Controls.Add(dataGridViewRecent);
            panelContent.Controls.Add(panelCard2);
            panelContent.Controls.Add(panelCard1);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(229, 80);
            panelContent.Margin = new Padding(3, 4, 3, 4);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(914, 720);
            panelContent.TabIndex = 2;
            // 
            // lblRecentAlerts
            // 
            lblRecentAlerts.AutoSize = true;
            lblRecentAlerts.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblRecentAlerts.Location = new Point(29, 187);
            lblRecentAlerts.Name = "lblRecentAlerts";
            lblRecentAlerts.Size = new Size(132, 28);
            lblRecentAlerts.TabIndex = 3;
            lblRecentAlerts.Text = "Recent Alerts";
            // 
            // dataGridViewRecent
            // 
            dataGridViewRecent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewRecent.BackgroundColor = Color.White;
            dataGridViewRecent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRecent.Location = new Point(29, 227);
            dataGridViewRecent.Margin = new Padding(3, 4, 3, 4);
            dataGridViewRecent.Name = "dataGridViewRecent";
            dataGridViewRecent.RowHeadersWidth = 51;
            dataGridViewRecent.RowTemplate.Height = 25;
            dataGridViewRecent.Size = new Size(857, 453);
            dataGridViewRecent.TabIndex = 2;
            // 
            // panelCard2
            // 
            panelCard2.BackColor = Color.White;
            panelCard2.Controls.Add(lblCriticalAssetsVal);
            panelCard2.Controls.Add(lblCriticalAssets);
            panelCard2.Location = new Point(331, 33);
            panelCard2.Margin = new Padding(3, 4, 3, 4);
            panelCard2.Name = "panelCard2";
            panelCard2.Size = new Size(274, 133);
            panelCard2.TabIndex = 1;
            // 
            // lblCriticalAssetsVal
            // 
            lblCriticalAssetsVal.AutoSize = true;
            lblCriticalAssetsVal.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCriticalAssetsVal.ForeColor = Color.Firebrick;
            lblCriticalAssetsVal.Location = new Point(17, 53);
            lblCriticalAssetsVal.Name = "lblCriticalAssetsVal";
            lblCriticalAssetsVal.Size = new Size(46, 54);
            lblCriticalAssetsVal.TabIndex = 1;
            lblCriticalAssetsVal.Text = "0";
            // 
            // lblCriticalAssets
            // 
            lblCriticalAssets.AutoSize = true;
            lblCriticalAssets.Font = new Font("Segoe UI", 10F);
            lblCriticalAssets.ForeColor = Color.DimGray;
            lblCriticalAssets.Location = new Point(17, 20);
            lblCriticalAssets.Name = "lblCriticalAssets";
            lblCriticalAssets.Size = new Size(114, 23);
            lblCriticalAssets.TabIndex = 0;
            lblCriticalAssets.Text = "Critical Assets";
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.White;
            panelCard1.Controls.Add(lblOpenIncidentsVal);
            panelCard1.Controls.Add(lblOpenIncidents);
            panelCard1.Location = new Point(29, 33);
            panelCard1.Margin = new Padding(3, 4, 3, 4);
            panelCard1.Name = "panelCard1";
            panelCard1.Size = new Size(274, 133);
            panelCard1.TabIndex = 0;
            // 
            // lblOpenIncidentsVal
            // 
            lblOpenIncidentsVal.AutoSize = true;
            lblOpenIncidentsVal.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblOpenIncidentsVal.ForeColor = Color.DarkSlateBlue;
            lblOpenIncidentsVal.Location = new Point(17, 53);
            lblOpenIncidentsVal.Name = "lblOpenIncidentsVal";
            lblOpenIncidentsVal.Size = new Size(46, 54);
            lblOpenIncidentsVal.TabIndex = 1;
            lblOpenIncidentsVal.Text = "0";
            // 
            // lblOpenIncidents
            // 
            lblOpenIncidents.AutoSize = true;
            lblOpenIncidents.Font = new Font("Segoe UI", 10F);
            lblOpenIncidents.ForeColor = Color.DimGray;
            lblOpenIncidents.Location = new Point(17, 20);
            lblOpenIncidents.Name = "lblOpenIncidents";
            lblOpenIncidents.Size = new Size(167, 23);
            lblOpenIncidents.TabIndex = 0;
            lblOpenIncidents.Text = "Total Open Incidents";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 800);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashboardForm";
            Text = "Abdul Ghaffar SOC Analyst Dashboard";
            panelSidebar.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecent).EndInit();
            panelCard2.ResumeLayout(false);
            panelCard2.PerformLayout();
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnIncidents;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelCard1;
        private System.Windows.Forms.Label lblOpenIncidents;
        private System.Windows.Forms.Label lblOpenIncidentsVal;
        private System.Windows.Forms.Panel panelCard2;
        private System.Windows.Forms.Label lblCriticalAssetsVal;
        private System.Windows.Forms.Label lblCriticalAssets;
        private System.Windows.Forms.DataGridView dataGridViewRecent;
        private System.Windows.Forms.Label lblRecentAlerts;
    }
}
