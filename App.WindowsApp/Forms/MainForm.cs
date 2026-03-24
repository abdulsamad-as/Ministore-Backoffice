using App.core.Services;
using App.WindowsApp.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class MainForm : Form

    {
        private Button _activeNavButton;

        private readonly Color NavNormalBack = Color.FromArgb(244, 244, 255);
        private readonly Color NavActiveBack = Color.FromArgb(153, 153, 161);

        private readonly Color NavNormalFore = Color.Black;
        private readonly Color NavactiveFore= Color.Black;

        InMemoryProductService _productService= new InMemoryProductService();


        private readonly Dictionary<Type, UserControl> _views = new Dictionary<Type, UserControl>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void SetActiveNavButton(Button btn)
        {
            if (btn == null) return;
            if(_activeNavButton != null)
            {
                _activeNavButton.BackColor = NavNormalBack;
                _activeNavButton.ForeColor = NavNormalFore;
                _activeNavButton.Font = new Font(_activeNavButton.Font,FontStyle.Regular);
            }
            _activeNavButton = btn;
            _activeNavButton.BackColor=NavActiveBack;
            _activeNavButton.ForeColor=NavNormalFore;
            _activeNavButton.Font = new Font(_activeNavButton.Font, FontStyle.Bold);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void flpleft_Paint(object sender, PaintEventArgs e)
        {

        }

       /*rivate void button2_Click(object sender, EventArgs e)
        {
            SetActiveNavButton((Button)sender);
        }*/

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void flpnav_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelheader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pblogo_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelcontent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashbord_Click(object sender, EventArgs e)
        {
            SetActiveNavButton((Button)sender);
         //  panelcontent.Controls.Clear();
          //  panelcontent.Controls.Add(new DashboardView());
            ShowView(() => new DashboardView());



        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            SetActiveNavButton((Button)sender);
            // panelcontent.Controls.Clear();
            //  panelcontent.Controls.Add(new ProductsView());
            ShowView(() => new ProductsView(_productService));


        }
        private void ShowView<T>(Func<T> factory) where T : UserControl
        

            {
                var key = typeof(T);
                if (!_views.TryGetValue(key, out var view))
                {
                    view = factory();
                    _views[key] = view;
                    view.Dock = DockStyle.Fill;

                }
                panelcontent.Controls.Clear();
                panelcontent.Controls.Add(view);
            }
        }
}
