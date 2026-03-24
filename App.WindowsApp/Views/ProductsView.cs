using App.core.Contracts;
using App.core.Models;
using App.core.Utilites;
using App.WindowsApp.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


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
            //cmbcategory.Items.Clear();
            //cmbcategory.Items.Add("All");


            //cmbcategory.DataSource = Enum.GetValues(typeof(ProductcategoryEnum));
            //cmbcategory.SelectedIndex = 0;

            //cmbStockstatus.Items.Clear();

            //cmbStockstatus.DataSource = Enum.GetValues(typeof(ProductStatusEnum));
            //cmbStockstatus.SelectedIndex = 0;
            cmbcategory.Items.Clear();
            var categories = new List<object> { "All" };
            categories.AddRange(Enum.GetValues(typeof(ProductcategoryEnum)).Cast<object>());
            cmbcategory.DataSource = categories;
            cmbcategory.SelectedIndex = 0;

            cmbStockstatus.Items.Clear();
            var stockStaus = new List<object> { "All" };
            stockStaus.AddRange(Enum.GetValues(typeof(ProductStatusEnum)).Cast<object>());
            cmbStockstatus.DataSource = stockStaus;
            cmbStockstatus.SelectedIndex = 0;



            if (_service == null)

                return;

            // _service.GetAll();
            _dgvbindingSource.DataSource = _service.GetAll();


        }

        private void tsbadd_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm(ProductFormModeEnum.Add, null, _service);
            productForm.ShowDialog();
            RefreshGrid();
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            Product? selectedProduct = _dgvbindingSource.Current as Product;

            if (selectedProduct != null)
            {
                ProductForm productForm = new ProductForm(ProductFormModeEnum.Edit, selectedProduct, _service);
                productForm.ShowDialog();
                RefreshGrid();
            }
        }

        private void tsbView_Click(object sender, EventArgs e)
        {
            Product? selectedProduct = _dgvbindingSource.Current as Product;

            if (selectedProduct != null)
            {
                ProductForm productForm = new ProductForm(ProductFormModeEnum.View, selectedProduct, _service);
                productForm.ShowDialog();
            }
        }
        //private void RefreshGrid()
        //{
        //    string searchText = txtSearch.Text;
        //    ProductcategoryEnum? category = cmbcategory.SelectedItem != null ?(ProductcategoryEnum) cmbcategory.SelectedItem : null;
        //    ProductStatusEnum? status = cmbStockstatus.SelectedItem != null ? (ProductStatusEnum)cmbStockstatus.SelectedItem : null;

        //  _dgvbindingSource.DataSource = _service.Search(searchText, category, status);

        //}
        private void RefreshGrid()
        {

            //_dgvBindingSource.DataSource = _service.GetAll();
            string searchText = txtSearch.Text;
            //ProductCategoryEnum? category = cmbCategory.SelectedItem != null ? (ProductCategoryEnum)cmbCategory.SelectedItem : null;
            //ProductStatusEnum? status = cmbStockStatus.SelectedItem != null ? (ProductStatusEnum)cmbStockStatus.SelectedItem : null;

            ProductcategoryEnum? selectedCategory = null;
            if (cmbcategory.SelectedItem != null)
            {
                if (cmbcategory.SelectedItem.ToString().Equals("All"))
                {
                    selectedCategory = null;
                }
                else
                {
                    selectedCategory = (ProductcategoryEnum)cmbcategory.SelectedItem;
                }
            }

            ProductStatusEnum? selectedStatus = null;
            if (cmbStockstatus.SelectedItem != null)
            {
                if (cmbStockstatus.SelectedItem.ToString().Equals("All"))
                {
                    selectedStatus = null;
                }
                else
                {
                    selectedStatus = (ProductStatusEnum)cmbStockstatus.SelectedItem;
                }
            }


            _dgvbindingSource.DataSource = _service.Search(searchText, selectedCategory, selectedStatus);
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbcategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }
    }
}
