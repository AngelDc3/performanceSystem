using System;
using System.Windows.Forms;

namespace performanceSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadMainPage();
        }

        private void LoadMainPage()
        {
            panelMain.Controls.Clear();
            var main = new MainPage();
            main.Dock = DockStyle.Fill;
            panelMain.Controls.Add(main);
        }

        private void LoadTasksPage()
        {
            panelMain.Controls.Clear();
            var dao = new Data.TareaDao();
            var tasksPage = new TasksPage(dao);
            tasksPage.Dock = DockStyle.Fill;
            panelMain.Controls.Add(tasksPage);
        }

        private void BtnDashboard_Click(object? sender, EventArgs e)
        {
            LoadMainPage();
        }

        private void BtnTasks_Click(object? sender, EventArgs e)
        {
            LoadTasksPage();
        }
    }
}
