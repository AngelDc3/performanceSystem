namespace performanceSystem
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Text = "MainForm";
            // layout: left panel and main panel
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();

            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblSession = new System.Windows.Forms.Label();

            this.grpMetricsLabel = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();

            this.grpOperationsLabel = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBalance = new System.Windows.Forms.Button();
            this.btnSprint = new System.Windows.Forms.Button();

            this.grpMaintenanceLabel = new System.Windows.Forms.Label();
            this.btnProjects = new System.Windows.Forms.Button();
            this.btnTasksCore = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnRoles = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnStates = new System.Windows.Forms.Button();

            this.btnLogout = new System.Windows.Forms.Button();

            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(220, 600);
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);

            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(220, 80);
            this.headerPanel.BackColor = System.Drawing.Color.WhiteSmoke;

            this.lblAppName.Text = "TaskDash";
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppName.Location = new System.Drawing.Point(12, 8);
            this.lblAppName.AutoSize = true;

            this.lblSession.Text = "Usuario: Ángel (Admin)";
            this.lblSession.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSession.Location = new System.Drawing.Point(12, 42);
            this.lblSession.AutoSize = true;

            this.headerPanel.Controls.Add(this.lblAppName);
            this.headerPanel.Controls.Add(this.lblSession);

            int leftX = 12;
            int curY = 90;

            this.grpMetricsLabel.Text = "Métricas";
            this.grpMetricsLabel.Location = new System.Drawing.Point(leftX, curY);
            this.grpMetricsLabel.AutoSize = true;
            this.grpMetricsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            curY += 24;

            this.btnDashboard.Location = new System.Drawing.Point(leftX, curY);
            this.btnDashboard.Size = new System.Drawing.Size(196, 32);
            this.btnDashboard.Text = "Dashboard Principal";
            this.btnDashboard.Click += new System.EventHandler(this.BtnDashboard_Click);
            curY += 40;

            this.grpOperationsLabel.Text = "Operaciones";
            this.grpOperationsLabel.Location = new System.Drawing.Point(leftX, curY);
            this.grpOperationsLabel.AutoSize = true;
            this.grpOperationsLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            curY += 24;

            this.btnRegister.Location = new System.Drawing.Point(leftX, curY);
            this.btnRegister.Size = new System.Drawing.Size(196, 28);
            this.btnRegister.Text = "Registrar Avance";
            curY += 34;

            this.btnBalance.Location = new System.Drawing.Point(leftX, curY);
            this.btnBalance.Size = new System.Drawing.Size(196, 28);
            this.btnBalance.Text = "Balancear Cargas";
            curY += 34;

            this.btnSprint.Location = new System.Drawing.Point(leftX, curY);
            this.btnSprint.Size = new System.Drawing.Size(196, 28);
            this.btnSprint.Text = "Cierre de Sprint / Reportes";
            curY += 40;

            this.grpMaintenanceLabel.Text = "Gestión";
            this.grpMaintenanceLabel.Location = new System.Drawing.Point(leftX, curY);
            this.grpMaintenanceLabel.AutoSize = true;
            this.grpMaintenanceLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            curY += 24;

            this.btnProjects.Location = new System.Drawing.Point(leftX, curY);
            this.btnProjects.Size = new System.Drawing.Size(96, 26);
            this.btnProjects.Text = "Proyectos";

            this.btnTasksCore.Location = new System.Drawing.Point(leftX + 100, curY);
            this.btnTasksCore.Size = new System.Drawing.Size(96, 26);
            this.btnTasksCore.Text = "Tareas";
            curY += 32;

            this.btnUsers.Location = new System.Drawing.Point(leftX, curY);
            this.btnUsers.Size = new System.Drawing.Size(96, 26);
            this.btnUsers.Text = "Miembros";

            this.btnRoles.Location = new System.Drawing.Point(leftX + 100, curY);
            this.btnRoles.Size = new System.Drawing.Size(96, 26);
            this.btnRoles.Text = "Roles";
            curY += 36;

            this.btnCategories.Location = new System.Drawing.Point(leftX, curY);
            this.btnCategories.Size = new System.Drawing.Size(96, 26);
            this.btnCategories.Text = "Categorías";

            this.btnStates.Location = new System.Drawing.Point(leftX + 100, curY);
            this.btnStates.Size = new System.Drawing.Size(96, 26);
            this.btnStates.Text = "Estados";

            this.btnLogout.Location = new System.Drawing.Point(12, 520);
            this.btnLogout.Size = new System.Drawing.Size(196, 30);
            this.btnLogout.Text = "Cerrar Sesión";

            this.panelLeft.Controls.Add(this.headerPanel);
            this.panelLeft.Controls.Add(this.grpMetricsLabel);
            this.panelLeft.Controls.Add(this.btnDashboard);
            this.panelLeft.Controls.Add(this.grpOperationsLabel);
            this.panelLeft.Controls.Add(this.btnRegister);
            this.panelLeft.Controls.Add(this.btnBalance);
            this.panelLeft.Controls.Add(this.btnSprint);
            this.panelLeft.Controls.Add(this.grpMaintenanceLabel);
            this.panelLeft.Controls.Add(this.btnProjects);
            this.panelLeft.Controls.Add(this.btnTasksCore);
            this.panelLeft.Controls.Add(this.btnUsers);
            this.panelLeft.Controls.Add(this.btnRoles);
            this.panelLeft.Controls.Add(this.btnCategories);
            this.panelLeft.Controls.Add(this.btnStates);
            this.panelLeft.Controls.Add(this.btnLogout);

            this.panelMain.Location = new System.Drawing.Point(220, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(760, 600);

            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelMain);
        }

        #endregion

        private System.Windows.Forms.Panel? panelLeft;
        private System.Windows.Forms.Panel? panelMain;
        private System.Windows.Forms.Panel? headerPanel;
        private System.Windows.Forms.Label? lblAppName;
        private System.Windows.Forms.Label? lblSession;
        private System.Windows.Forms.Label? grpMetricsLabel;
        private System.Windows.Forms.Button? btnDashboard;
        private System.Windows.Forms.Label? grpOperationsLabel;
        private System.Windows.Forms.Button? btnRegister;
        private System.Windows.Forms.Button? btnBalance;
        private System.Windows.Forms.Button? btnSprint;
        private System.Windows.Forms.Label? grpMaintenanceLabel;
        private System.Windows.Forms.Button? btnProjects;
        private System.Windows.Forms.Button? btnTasksCore;
        private System.Windows.Forms.Button? btnUsers;
        private System.Windows.Forms.Button? btnRoles;
        private System.Windows.Forms.Button? btnCategories;
        private System.Windows.Forms.Button? btnStates;
        private System.Windows.Forms.Button? btnLogout;
    }
}
