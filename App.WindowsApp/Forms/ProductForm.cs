using App.core.Models;
using App.core.Utilites;
using App.WindowsApp.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using App.core.Contracts;

namespace App.WindowsApp.Forms
{
    public partial class ProductForm : Form

    {

        ProductFormModeEnum _mode;
        private Product? _product;
        IproductService _service;


        public ProductForm(ProductFormModeEnum mode, Product? p, IproductService service)
        {
            InitializeComponent();

            Nuprice.Maximum = Decimal.MaxValue;
            NuStock.Maximum = Int32.MaxValue;

            cmbCategory.Items.Clear();

            cmbCategory.DataSource = Enum.GetValues(typeof(ProductcategoryEnum));
            cmbCategory.SelectedIndex = 0;

            cmbStatus.Items.Clear();

            cmbStatus.DataSource = Enum.GetValues(typeof(ProductStatusEnum));
            cmbStatus.SelectedIndex = 0;

            _mode = mode;
            _product = p;
            _service = service;

            if (mode == ProductFormModeEnum.Edit)
            {
                btnsave.Text = "Update";
            }
            else if (mode == ProductFormModeEnum.View)
            {
                btnsave.Visible = false;


            }



            if (mode == ProductFormModeEnum.Edit || mode == ProductFormModeEnum.View)
            {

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
            if (_mode == ProductFormModeEnum.Add)
            {
                Product newpr = new Product();
                newpr.name = txtNBox.Text;
                newpr.category = (ProductcategoryEnum)cmbCategory.SelectedItem;
                newpr.status = (ProductStatusEnum)cmbStatus.SelectedItem;
                newpr.price = Nuprice.Value;
                newpr.stock = (int)NuStock.Value;

                // _product= _service.add(newpr);
                // txtIdBOx.Text = _product.id;
                Product temp = _service.add(newpr);
                txtIdBOx.Text = temp.id ?? "";
            }
            else if (_mode == ProductFormModeEnum.Edit)
            {
                _product.name = txtNBox.Text;
                _product.category = (ProductcategoryEnum)cmbCategory.SelectedItem;
                _product.status = (ProductStatusEnum)cmbStatus.SelectedItem;
                _product.price = Nuprice.Value;
                _product.stock = (int)NuStock.Value;

                bool isupdated = _service.Update(_product);
            }
            this.Close();
        }

        private void btncencel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
