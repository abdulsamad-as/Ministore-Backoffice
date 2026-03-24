using App.core.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.core.Utilites;
using App.WindowsApp.Forms;
using App.core.Models;


namespace App.WindowsApp.Views
{
    public partial class ProductsView : UserControl
    {
        // Change the field type to match the interface from App.core.Contracts
        IproductService _service;
        BindingSource _dgvbindingSource = new BindingSource();

        public ProductsView(IproductService _ser)
        {
            _service = _ser; // data binding google it
            InitializeComponent();
            dgvproducts.DataSource = _dgvbindingSource;
        }


        private void dgvproducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ProductsView_Load(object sender, EventArgs e)
        {
            cmbcategory.Items.Clear();
            cmbcategory.Items.Add("All");
            cmbcategory.Items.AddRange(Enum.GetNames(typeof(ProductcategoryEnum)));
            cmbcategory.SelectedIndex = 0;

            cmbStockstatus.Items.Clear();
            cmbStockstatus.Items.Add("All");
            cmbStockstatus.Items.AddRange(Enum.GetNames(typeof(ProductStatusEnum)));
            cmbStockstatus.SelectedIndex = 0;

            if (_service == null)

                return;

            _service.GetAll();
            _dgvbindingSource.DataSource = _service.GetAll();


        }

        private void tsbadd_Click(object sender, EventArgs e)
        {
            ProductForm  productForm = new ProductForm(ProductFormModeEnum.Add, null);
            productForm.ShowDialog();
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            Product? selectedProduct = _dgvbindingSource.Current as Product;

            if (selectedProduct != null)
            {
                ProductForm productForm = new ProductForm(ProductFormModeEnum.Edit, selectedProduct);
                productForm.ShowDialog();
            }
        }

        private void tsbView_Click(object sender, EventArgs e)
        {
            Product? selectedProduct = _dgvbindingSource.Current as Product;

            if (selectedProduct != null)
            {
                ProductForm productForm = new ProductForm(ProductFormModeEnum.View, selectedProduct);
                productForm.ShowDialog();
            }
        }
    }
}
