namespace App.WinForms.Views
{
    partial class ProductsView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tblProductsView = new System.Windows.Forms.TableLayoutPanel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.tsproducts = new System.Windows.Forms.ToolStrip();
            this.tsbadd = new System.Windows.Forms.ToolStripButton();
            this.tsbEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbView = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.tblFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblsearch = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblStockstatus = new System.Windows.Forms.Label();
            this.cmbcategory = new System.Windows.Forms.ComboBox();
            this.cmbStockstatus = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlgridbox = new System.Windows.Forms.Panel();
            this.dgvproducts = new System.Windows.Forms.DataGridView();
            this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clmcategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clmprice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblProductsView.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.tsproducts.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.tblFilters.SuspendLayout();
            this.pnlgridbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproducts)).BeginInit();
            this.SuspendLayout();
            // 
            // tblProductsView
            // 
            this.tblProductsView.ColumnCount = 1;
            this.tblProductsView.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblProductsView.Controls.Add(this.pnlToolbar, 0, 0);
            this.tblProductsView.Controls.Add(this.pnlFilters, 0, 1);
            this.tblProductsView.Controls.Add(this.pnlgridbox, 0, 2);
            this.tblProductsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblProductsView.Location = new System.Drawing.Point(0, 0);
            this.tblProductsView.Margin = new System.Windows.Forms.Padding(4);
            this.tblProductsView.Name = "tblProductsView";
            this.tblProductsView.RowCount = 3;
            this.tblProductsView.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 73F));
            this.tblProductsView.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblProductsView.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblProductsView.Size = new System.Drawing.Size(1124, 779);
            this.tblProductsView.TabIndex = 0;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.tsproducts);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlToolbar.Location = new System.Drawing.Point(4, 4);
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1116, 65);
            this.pnlToolbar.TabIndex = 0;
            // 
            // tsproducts
            // 
            this.tsproducts.BackColor = System.Drawing.Color.White;
            this.tsproducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tsproducts.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsproducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbadd,
            this.tsbEdit,
            this.tsbView,
            this.tsbDelete,
            this.toolStripSeparator1,
            this.tsbRefresh});
            this.tsproducts.Location = new System.Drawing.Point(0, 0);
            this.tsproducts.Name = "tsproducts";
            this.tsproducts.Padding = new System.Windows.Forms.Padding(0);
            this.tsproducts.Size = new System.Drawing.Size(1116, 65);
            this.tsproducts.TabIndex = 0;
            this.tsproducts.Text = "toolStrip1";
            // 
            // tsbadd
            // 
            this.tsbadd.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this.tsbadd.Image = global::App.WinForms.Properties.Resources.square_plus;
            this.tsbadd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbadd.Name = "tsbadd";
            this.tsbadd.Size = new System.Drawing.Size(53, 62);
            this.tsbadd.Text = "Add";
            // 
            // tsbEdit
            // 
            this.tsbEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this.tsbEdit.Image = global::App.WinForms.Properties.Resources.edit;
            this.tsbEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEdit.Name = "tsbEdit";
            this.tsbEdit.Size = new System.Drawing.Size(51, 62);
            this.tsbEdit.Text = "Edit";
            // 
            // tsbView
            // 
            this.tsbView.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this.tsbView.Image = global::App.WinForms.Properties.Resources.eye__1_;
            this.tsbView.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbView.Name = "tsbView";
            this.tsbView.Size = new System.Drawing.Size(56, 62);
            this.tsbView.Text = "View";
            // 
            // tsbDelete
            // 
            this.tsbDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this.tsbDelete.Image = global::App.WinForms.Properties.Resources.square_minus;
            this.tsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Size = new System.Drawing.Size(66, 62);
            this.tsbDelete.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 65);
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this.tsbRefresh.Image = global::App.WinForms.Properties.Resources.reload;
            this.tsbRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(73, 62);
            this.tsbRefresh.Text = "Refresh";
            // 
            // pnlFilters
            // 
            this.pnlFilters.Controls.Add(this.tblFilters);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilters.Location = new System.Drawing.Point(4, 77);
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(4);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(14, 13, 14, 13);
            this.pnlFilters.Size = new System.Drawing.Size(1116, 102);
            this.pnlFilters.TabIndex = 1;
            // 
            // tblFilters
            // 
            this.tblFilters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblFilters.BackColor = System.Drawing.Color.White;
            this.tblFilters.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tblFilters.ColumnCount = 3;
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblFilters.Controls.Add(this.lblsearch, 0, 0);
            this.tblFilters.Controls.Add(this.lblCategory, 1, 0);
            this.tblFilters.Controls.Add(this.lblStockstatus, 2, 0);
            this.tblFilters.Controls.Add(this.cmbcategory, 1, 1);
            this.tblFilters.Controls.Add(this.cmbStockstatus, 2, 1);
            this.tblFilters.Controls.Add(this.txtSearch, 0, 1);
            this.tblFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblFilters.Location = new System.Drawing.Point(14, 13);
            this.tblFilters.Margin = new System.Windows.Forms.Padding(4);
            this.tblFilters.Name = "tblFilters";
            this.tblFilters.RowCount = 2;
            this.tblFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblFilters.Size = new System.Drawing.Size(1088, 76);
            this.tblFilters.TabIndex = 0;
            // 
            // lblsearch
            // 
            this.lblsearch.AutoSize = true;
            this.lblsearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(110)))));
            this.lblsearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblsearch.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsearch.Location = new System.Drawing.Point(5, 1);
            this.lblsearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsearch.Name = "lblsearch";
            this.lblsearch.Size = new System.Drawing.Size(425, 36);
            this.lblsearch.TabIndex = 0;
            this.lblsearch.Text = "Search";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(110)))));
            this.lblCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Location = new System.Drawing.Point(439, 1);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(317, 36);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Category";
            // 
            // lblStockstatus
            // 
            this.lblStockstatus.AutoSize = true;
            this.lblStockstatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(110)))));
            this.lblStockstatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStockstatus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStockstatus.Location = new System.Drawing.Point(765, 1);
            this.lblStockstatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStockstatus.Name = "lblStockstatus";
            this.lblStockstatus.Size = new System.Drawing.Size(318, 36);
            this.lblStockstatus.TabIndex = 2;
            this.lblStockstatus.Text = "Stock Status";
            // 
            // cmbcategory
            // 
            this.cmbcategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbcategory.FormattingEnabled = true;
            this.cmbcategory.Location = new System.Drawing.Point(439, 42);
            this.cmbcategory.Margin = new System.Windows.Forms.Padding(4);
            this.cmbcategory.Name = "cmbcategory";
            this.cmbcategory.Size = new System.Drawing.Size(317, 25);
            this.cmbcategory.TabIndex = 3;
            // 
            // cmbStockstatus
            // 
            this.cmbStockstatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStockstatus.FormattingEnabled = true;
            this.cmbStockstatus.Location = new System.Drawing.Point(765, 42);
            this.cmbStockstatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbStockstatus.Name = "cmbStockstatus";
            this.cmbStockstatus.Size = new System.Drawing.Size(318, 25);
            this.cmbStockstatus.TabIndex = 4;
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Location = new System.Drawing.Point(5, 42);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(425, 25);
            this.txtSearch.TabIndex = 5;
            // 
            // pnlgridbox
            // 
            this.pnlgridbox.Controls.Add(this.dgvproducts);
            this.pnlgridbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlgridbox.Location = new System.Drawing.Point(4, 187);
            this.pnlgridbox.Margin = new System.Windows.Forms.Padding(4);
            this.pnlgridbox.Name = "pnlgridbox";
            this.pnlgridbox.Size = new System.Drawing.Size(1116, 588);
            this.pnlgridbox.TabIndex = 2;
            // 
            // dgvproducts
            // 
            this.dgvproducts.AllowUserToAddRows = false;
            this.dgvproducts.AllowUserToDeleteRows = false;
            this.dgvproducts.AllowUserToResizeRows = false;
            this.dgvproducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvproducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvproducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvproducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvproducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvproducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmID,
            this.clmName,
            this.Clmcategory,
            this.Clmprice,
            this.clmStock,
            this.clmStatus});
            this.dgvproducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvproducts.EnableHeadersVisualStyles = false;
            this.dgvproducts.Location = new System.Drawing.Point(0, 0);
            this.dgvproducts.Margin = new System.Windows.Forms.Padding(4);
            this.dgvproducts.MultiSelect = false;
            this.dgvproducts.Name = "dgvproducts";
            this.dgvproducts.ReadOnly = true;
            this.dgvproducts.RowHeadersVisible = false;
            this.dgvproducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvproducts.Size = new System.Drawing.Size(1116, 588);
            this.dgvproducts.TabIndex = 0;
            // 
            // clmID
            // 
            this.clmID.HeaderText = "ID";
            this.clmID.Name = "clmID";
            this.clmID.ReadOnly = true;
            // 
            // clmName
            // 
            this.clmName.HeaderText = "Name";
            this.clmName.Name = "clmName";
            this.clmName.ReadOnly = true;
            // 
            // Clmcategory
            // 
            this.Clmcategory.HeaderText = "Category";
            this.Clmcategory.Name = "Clmcategory";
            this.Clmcategory.ReadOnly = true;
            // 
            // Clmprice
            // 
            this.Clmprice.HeaderText = "Price";
            this.Clmprice.Name = "Clmprice";
            this.Clmprice.ReadOnly = true;
            // 
            // clmStock
            // 
            this.clmStock.HeaderText = "Stock";
            this.clmStock.Name = "clmStock";
            this.clmStock.ReadOnly = true;
            // 
            // clmStatus
            // 
            this.clmStatus.HeaderText = "Status";
            this.clmStatus.Name = "clmStatus";
            this.clmStatus.ReadOnly = true;
            // 
            // ProductsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tblProductsView);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ProductsView";
            this.Size = new System.Drawing.Size(1124, 779);
            this.tblProductsView.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.tsproducts.ResumeLayout(false);
            this.tsproducts.PerformLayout();
            this.pnlFilters.ResumeLayout(false);
            this.tblFilters.ResumeLayout(false);
            this.tblFilters.PerformLayout();
            this.pnlgridbox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvproducts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblProductsView;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.ToolStrip tsproducts;
        private System.Windows.Forms.ToolStripButton tsbadd;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbView;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TableLayoutPanel tblFilters;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblStockstatus;
        private System.Windows.Forms.ComboBox cmbcategory;
        private System.Windows.Forms.ComboBox cmbStockstatus;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlgridbox;
        private System.Windows.Forms.DataGridView dgvproducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clmcategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clmprice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmStatus;
    }
}
