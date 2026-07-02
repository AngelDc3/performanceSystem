using System.Collections.Generic;
using System.Windows.Forms;
using performanceSystem.Data;
using performanceSystem.Models;

namespace performanceSystem
{
    public class TasksPage : UserControl
    {
        private DataGridView dgv;
        private Button btnLoad;
        private ITareaDao _tareaDao;

        public TasksPage(ITareaDao tareaDao)
        {
            _tareaDao = tareaDao;
            Initialize();
        }

        private void Initialize()
        {
            this.dgv = new DataGridView();
            this.btnLoad = new Button();
            this.btnLoad.Text = "Cargar tareas";
            this.btnLoad.Dock = DockStyle.Top;
            this.btnLoad.Click += BtnLoad_Click;

            this.dgv.Dock = DockStyle.Fill;
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btnLoad);
        }

        private void BtnLoad_Click(object? sender, System.EventArgs e)
        {
            IEnumerable<Tarea> tareas = _tareaDao.GetAll();
            dgv.DataSource = new List<Tarea>(tareas);
        }
    }
}
