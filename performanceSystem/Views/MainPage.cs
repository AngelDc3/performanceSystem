using System.Drawing;
using System.Windows.Forms;

namespace performanceSystem
{
    public class MainPage : UserControl
    {
        private Label lblTitle;

        public MainPage()
        {
            Initialize();
        }

        private void Initialize()
        {
            this.lblTitle = new Label();
            this.lblTitle.Text = "Dashboard (gráficos) - espacio reservado";
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(this.lblTitle);
        }
    }
}
