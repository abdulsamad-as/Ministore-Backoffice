namespace App.WindowsApp.Views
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
            tblProductsView = new TableLayoutPanel();
            pnlToolbar = new Panel();
            tsproducts = new ToolStrip();
            tsbadd = new ToolStripButton();
            tsbEdit = new ToolStripButton();
            tsbView = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            tsbRefresh = new ToolStripButton();
            pnlFilters = new Panel();
            tblFilters = new TableLayoutPanel();
            lblsearch = new Label();
            lblCategory = new Label();
            lblStockstatus = new Label();
            cmbcategory = new ComboBox();
            cmbStockstatus = new ComboBox();
            txtSearch = new TextBox();
            pnlgridbox = new Panel();
            dgvproducts = new DataGridView();
            clmID = new DataGridViewTextBoxColumn();
            clmName = new DataGridViewTextBoxColumn();
            Clmcategory = new DataGridViewTextBoxColumn();
            Clmprice = new DataGridViewTextBoxColumn();
            clmStock = new DataGridViewTextBoxColumn();
            clmStatus = new DataGridViewTextBoxColumn();
            tblProductsView.SuspendLayout();
            pnlToolbar.SuspendLayout();
            tsproducts.SuspendLayout();
            pnlFilters.SuspendLayout();
            tblFilters.SuspendLayout();
            pnlgridbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvproducts).BeginInit();
            SuspendLayout();
            // 
            // tblProductsView
            // 
            tblProductsView.ColumnCount = 1;
            tblProductsView.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblProductsView.Controls.Add(pnlToolbar, 0, 0);
            tblProductsView.Controls.Add(pnlFilters, 0, 1);
            tblProductsView.Controls.Add(pnlgridbox, 0, 2);
            tblProductsView.Dock = DockStyle.Fill;
            tblProductsView.Location = new Point(0, 0);
            tblProductsView.Margin = new Padding(4);
            tblProductsView.Name = "tblProductsView";
            tblProductsView.RowCount = 3;
            tblProductsView.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
            tblProductsView.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tblProductsView.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblProductsView.Size = new Size(1124, 779);
            tblProductsView.TabIndex = 0;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(tsproducts);
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Location = new Point(4, 4);
            pnlToolbar.Margin = new Padding(4);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1116, 65);
            pnlToolbar.TabIndex = 0;
            // 
            // tsproducts
            // 
            tsproducts.BackColor = Color.White;
            tsproducts.Dock = DockStyle.Fill;
            tsproducts.GripStyle = ToolStripGripStyle.Hidden;
            tsproducts.Items.AddRange(new ToolStripItem[] { tsbadd, tsbEdit, tsbView, tsbDelete, toolStripSeparator1, tsbRefresh });
            tsproducts.Location = new Point(0, 0);
            tsproducts.Name = "tsproducts";
            tsproducts.Padding = new Padding(0);
            tsproducts.Size = new Size(1116, 65);
            tsproducts.TabIndex = 0;
            tsproducts.Text = "toolStrip1";
            // 
            // tsbadd
            // 
            tsbadd.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsbadd.Image = Properties.Resources.square_plus;
            tsbadd.ImageTransparentColor = Color.Magenta;
            tsbadd.Name = "tsbadd";
            tsbadd.Size = new Size(53, 62);
            tsbadd.Text = "Add";
            tsbadd.Click += tsbadd_Click;
            // 
            // tsbEdit
            // 
            tsbEdit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsbEdit.Image = Properties.Resources.edit;
            tsbEdit.ImageTransparentColor = Color.Magenta;
            tsbEdit.Name = "tsbEdit";
            tsbEdit.Size = new Size(51, 62);
            tsbEdit.Text = "Edit";
            tsbEdit.Click += tsbEdit_Click;
            // 
            // tsbView
            // 
            tsbView.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsbView.Image = Properties.Resources.eye__1_;
            tsbView.ImageTransparentColor = Color.Magenta;
            tsbView.Name = "tsbView";
            tsbView.Size = new Size(56, 62);
            tsbView.Text = "View";
            tsbView.Click += tsbView_Click;
            // 
            // tsbDelete
            // 
            tsbDelete.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsbDelete.Image = Properties.Resources.square_minus;
            tsbDelete.ImageTransparentColor = Color.Magenta;
            tsbDelete.Name = "tsbDelete";
            tsbDelete.Size = new Size(66, 62);
            tsbDelete.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 65);
            // 
            // tsbRefresh
            // 
            tsbRefresh.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsbRefresh.Image = Properties.Resources.reload;
            tsbRefresh.ImageTransparentColor = Color.Magenta;
            tsbRefresh.Name = "tsbRefresh";
            tsbRefresh.Size = new Size(73, 62);
            tsbRefresh.Text = "Refresh";
            // 
            // pnlFilters
            // 
            pnlFilters.Controls.Add(tblFilters);
            pnlFilters.Dock = DockStyle.Fill;
            pnlFilters.Location = new Point(4, 77);
            pnlFilters.Margin = new Padding(4);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(14, 13, 14, 13);
            pnlFilters.Size = new Size(1116, 102);
            pnlFilters.TabIndex = 1;
            // 
            // tblFilters
            // 
            tblFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblFilters.BackColor = Color.White;
            tblFilters.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tblFilters.ColumnCount = 3;
            tblFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblFilters.Controls.Add(lblsearch, 0, 0);
            tblFilters.Controls.Add(lblCategory, 1, 0);
            tblFilters.Controls.Add(lblStockstatus, 2, 0);
            tblFilters.Controls.Add(cmbcategory, 1, 1);
            tblFilters.Controls.Add(cmbStockstatus, 2, 1);
            tblFilters.Controls.Add(txtSearch, 0, 1);
            tblFilters.Dock = DockStyle.Fill;
            tblFilters.Location = new Point(14, 13);
            tblFilters.Margin = new Padding(4);
            tblFilters.Name = "tblFilters";
            tblFilters.RowCount = 2;
            tblFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblFilters.Size = new Size(1088, 76);
            tblFilters.TabIndex = 0;
            // 
            // lblsearch
            // 
            lblsearch.AutoSize = true;
            lblsearch.BackColor = Color.FromArgb(102, 102, 110);
            lblsearch.Dock = DockStyle.Fill;
            lblsearch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsearch.Location = new Point(5, 1);
            lblsearch.Margin = new Padding(4, 0, 4, 0);
            lblsearch.Name = "lblsearch";
            lblsearch.Size = new Size(425, 36);
            lblsearch.TabIndex = 0;
            lblsearch.Text = "Search";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.FromArgb(102, 102, 110);
            lblCategory.Dock = DockStyle.Fill;
            lblCategory.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(439, 1);
            lblCategory.Margin = new Padding(4, 0, 4, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(317, 36);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Category";
            // 
            // lblStockstatus
            // 
            lblStockstatus.AutoSize = true;
            lblStockstatus.BackColor = Color.FromArgb(102, 102, 110);
            lblStockstatus.Dock = DockStyle.Fill;
            lblStockstatus.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStockstatus.Location = new Point(765, 1);
            lblStockstatus.Margin = new Padding(4, 0, 4, 0);
            lblStockstatus.Name = "lblStockstatus";
            lblStockstatus.Size = new Size(318, 36);
            lblStockstatus.TabIndex = 2;
            lblStockstatus.Text = "Stock Status";
            // 
            // cmbcategory
            // 
            cmbcategory.Dock = DockStyle.Fill;
            cmbcategory.FormattingEnabled = true;
            cmbcategory.Location = new Point(439, 42);
            cmbcategory.Margin = new Padding(4);
            cmbcategory.Name = "cmbcategory";
            cmbcategory.Size = new Size(317, 25);
            cmbcategory.TabIndex = 3;
            cmbcategory.SelectedIndexChanged += cmbcategory_SelectedIndexChanged;
            // 
            // cmbStockstatus
            // 
            cmbStockstatus.Dock = DockStyle.Fill;
            cmbStockstatus.FormattingEnabled = true;
            cmbStockstatus.Location = new Point(765, 42);
            cmbStockstatus.Margin = new Padding(4);
            cmbStockstatus.Name = "cmbStockstatus";
            cmbStockstatus.Size = new Size(318, 25);
            cmbStockstatus.TabIndex = 4;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Location = new Point(5, 42);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(425, 25);
            txtSearch.TabIndex = 5;
            txtSearch.Click += txtSearch_Click;
            // 
            // pnlgridbox
            // 
            pnlgridbox.Controls.Add(dgvproducts);
            pnlgridbox.Dock = DockStyle.Fill;
            pnlgridbox.Location = new Point(4, 187);
            pnlgridbox.Margin = new Padding(4);
            pnlgridbox.Name = "pnlgridbox";
            pnlgridbox.Size = new Size(1116, 588);
            pnlgridbox.TabIndex = 2;
            // 
            // dgvproducts
            // 
            dgvproducts.AllowUserToAddRows = false;
            dgvproducts.AllowUserToDeleteRows = false;
            dgvproducts.AllowUserToResizeRows = false;
            dgvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvproducts.BackgroundColor = Color.White;
            dgvproducts.BorderStyle = BorderStyle.None;
            dgvproducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvproducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvproducts.Columns.AddRange(new DataGridViewColumn[] { clmID, clmName, Clmcategory, Clmprice, clmStock, clmStatus });
            dgvproducts.Dock = DockStyle.Fill;
            dgvproducts.EnableHeadersVisualStyles = false;
            dgvproducts.Location = new Point(0, 0);
            dgvproducts.Margin = new Padding(4);
            dgvproducts.MultiSelect = false;
            dgvproducts.Name = "dgvproducts";
            dgvproducts.ReadOnly = true;
            dgvproducts.RowHeadersVisible = false;
            dgvproducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvproducts.Size = new Size(1116, 588);
            dgvproducts.TabIndex = 0;
            dgvproducts.CellContentClick += dgvproducts_CellContentClick;
            // 
            // clmID
            // 
            clmID.DataPropertyName = "Id";
            clmID.HeaderText = "ID";
            clmID.Name = "clmID";
            clmID.ReadOnly = true;
            // 
            // clmName
            // 
            clmName.DataPropertyName = "Name";
            clmName.HeaderText = "Name";
            clmName.Name = "clmName";
            clmName.ReadOnly = true;
            // 
            // Clmcategory
            // 
            Clmcategory.DataPropertyName = "Category";
            Clmcategory.HeaderText = "Category";
            Clmcategory.Name = "Clmcategory";
            Clmcategory.ReadOnly = true;
            // 
            // Clmprice
            // 
            Clmprice.DataPropertyName = "Price";
            Clmprice.HeaderText = "Price";
            Clmprice.Name = "Clmprice";
            Clmprice.ReadOnly = true;
            // 
            // clmStock
            // 
            clmStock.DataPropertyName = "Stock";
            clmStock.HeaderText = "Stock";
            clmStock.Name = "clmStock";
            clmStock.ReadOnly = true;
            // 
            // clmStatus
            // 
            clmStatus.DataPropertyName = "Status";
            clmStatus.HeaderText = "Status";
            clmStatus.Name = "clmStatus";
            clmStatus.ReadOnly = true;
            // 
            // ProductsView
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblProductsView);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ProductsView";
            Size = new Size(1124, 779);
            Load += ProductsView_Load;
            tblProductsView.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            tsproducts.ResumeLayout(false);
            tsproducts.PerformLayout();
            pnlFilters.ResumeLayout(false);
            tblFilters.ResumeLayout(false);
            tblFilters.PerformLayout();
            pnlgridbox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvproducts).EndInit();
            ResumeLayout(false);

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
        private DataGridViewTextBoxColumn clmID;
        private DataGridViewTextBoxColumn clmName;
        private DataGridViewTextBoxColumn Clmcategory;
        private DataGridViewTextBoxColumn Clmprice;
        private DataGridViewTextBoxColumn clmStock;
        private DataGridViewTextBoxColumn clmStatus;
    }
}
