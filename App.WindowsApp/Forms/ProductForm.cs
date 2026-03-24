using App.core.Models;
using App.core.Utilites;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class ProductForm : Form
    {
        public ProductForm(ProductFormModeEnum mode, Product? p)
        {
            InitializeComponent();

            Nuprice.Maximum= Decimal.MaxValue;
            NuStock.Maximum= Int32.MaxValue;

           cmbCategory.Items.Clear();
            
            cmbCategory.DataSource=Enum.GetValues(typeof(ProductcategoryEnum));
            cmbCategory.SelectedIndex = 0;

            cmbStatus.Items.Clear();
           
            cmbStatus.Items.AddRange(Enum.GetNames(typeof(ProductStatusEnum)));
            cmbStatus.SelectedIndex = 0;



            if (mode== ProductFormModeEnum.Edit)
            {
                btnsave.Text = "Update";
            }
            else if (mode == ProductFormModeEnum.View)
            {
                btnsave.Visible = false;


            }



            if (mode== ProductFormModeEnum.Edit || mode == ProductFormModeEnum.View) {
               
                txtIdBOx.Text = p.id;
              txtNBox.Text = p.name;
                cmbCategory.SelectedItem = p.category;
                cmbStatus.SelectedItem = p.status;
                Nuprice.Value = p.price;
                NuStock.Value = p.stock;
            }
          
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {

        }
    }
}
