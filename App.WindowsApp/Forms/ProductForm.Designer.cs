namespace App.WindowsApp.Forms
{
    partial class ProductForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            flpProductBottom = new FlowLayoutPanel();
            btnsave = new Button();
            btncencel = new Button();
            flpProductTop = new FlowLayoutPanel();
            tblProductForm = new TableLayoutPanel();
            lblName = new Label();
            lblCategory = new Label();
            lblPrice = new Label();
            lblStock = new Label();
            lblStatus = new Label();
            lblID = new Label();
            txtNBox = new TextBox();
            cmbCategory = new ComboBox();
            Nuprice = new NumericUpDown();
            cmbStatus = new ComboBox();
            txtIdBOx = new TextBox();
            NuStock = new NumericUpDown();
            panel1.SuspendLayout();
            flpProductBottom.SuspendLayout();
            flpProductTop.SuspendLayout();
            tblProductForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Nuprice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NuStock).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(flpProductBottom);
            panel1.Controls.Add(flpProductTop);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 0;
            // 
            // flpProductBottom
            // 
            flpProductBottom.Controls.Add(btnsave);
            flpProductBottom.Controls.Add(btncencel);
            flpProductBottom.Dock = DockStyle.Bottom;
            flpProductBottom.FlowDirection = FlowDirection.RightToLeft;
            flpProductBottom.Location = new Point(0, 350);
            flpProductBottom.Name = "flpProductBottom";
            flpProductBottom.Size = new Size(800, 100);
            flpProductBottom.TabIndex = 0;
            // 
            // btnsave
            // 
            btnsave.AutoSize = true;
            btnsave.Image = Properties.Resources.save_24dp_1F1F1F_FILL0_wght400_GRAD0_opsz24;
            btnsave.Location = new Point(695, 30);
            btnsave.Margin = new Padding(30);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(75, 31);
            btnsave.TabIndex = 1;
            btnsave.Text = "Save";
            btnsave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsave.UseVisualStyleBackColor = true;
            btnsave.Click += btnsave_Click;
            // 
            // btncencel
            // 
            btncencel.Image = Properties.Resources.block_24dp_1F1F1F_FILL0_wght400_GRAD0_opsz24;
            btncencel.Location = new Point(560, 30);
            btncencel.Margin = new Padding(30);
            btncencel.Name = "btncencel";
            btncencel.Size = new Size(75, 31);
            btncencel.TabIndex = 1;
            btncencel.Text = "Cencel";
            btncencel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btncencel.UseVisualStyleBackColor = true;
            btncencel.Click += btncencel_Click;
            // 
            // flpProductTop
            // 
            flpProductTop.Controls.Add(tblProductForm);
            flpProductTop.Dock = DockStyle.Fill;
            flpProductTop.Location = new Point(0, 0);
            flpProductTop.Name = "flpProductTop";
            flpProductTop.Size = new Size(800, 450);
            flpProductTop.TabIndex = 0;
            // 
            // tblProductForm
            // 
            tblProductForm.ColumnCount = 2;
            tblProductForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblProductForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tblProductForm.Controls.Add(lblName, 0, 0);
            tblProductForm.Controls.Add(lblCategory, 0, 1);
            tblProductForm.Controls.Add(lblPrice, 0, 2);
            tblProductForm.Controls.Add(lblStock, 0, 3);
            tblProductForm.Controls.Add(lblStatus, 0, 4);
            tblProductForm.Controls.Add(lblID, 0, 5);
            tblProductForm.Controls.Add(txtNBox, 1, 0);
            tblProductForm.Controls.Add(cmbCategory, 1, 1);
            tblProductForm.Controls.Add(Nuprice, 1, 2);
            tblProductForm.Controls.Add(cmbStatus, 1, 4);
            tblProductForm.Controls.Add(txtIdBOx, 1, 5);
            tblProductForm.Controls.Add(NuStock, 1, 3);
            tblProductForm.Location = new Point(3, 3);
            tblProductForm.Name = "tblProductForm";
            tblProductForm.RowCount = 7;
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tblProductForm.Size = new Size(794, 341);
            tblProductForm.TabIndex = 0;
            tblProductForm.Paint += tableLayoutPanel1_Paint;
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.None;
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F);
            lblName.Location = new Point(53, 9);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 21);
            lblName.TabIndex = 6;
            lblName.Text = "Name";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCategory
            // 
            lblCategory.Anchor = AnchorStyles.None;
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 12F);
            lblCategory.Location = new Point(42, 49);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(73, 21);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Category";
            lblCategory.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.None;
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 12F);
            lblPrice.Location = new Point(57, 89);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(44, 21);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price";
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStock
            // 
            lblStock.Anchor = AnchorStyles.None;
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 12F);
            lblStock.Location = new Point(55, 129);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(47, 21);
            lblStock.TabIndex = 9;
            lblStock.Text = "Stock";
            lblStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.None;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.Location = new Point(53, 169);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 21);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Click += label5_Click;
            // 
            // lblID
            // 
            lblID.Anchor = AnchorStyles.None;
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 12F);
            lblID.Location = new Point(66, 209);
            lblID.Name = "lblID";
            lblID.Size = new Size(25, 21);
            lblID.TabIndex = 11;
            lblID.Text = "ID";
            lblID.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNBox
            // 
            txtNBox.Dock = DockStyle.Fill;
            txtNBox.Location = new Point(161, 3);
            txtNBox.Name = "txtNBox";
            txtNBox.Size = new Size(630, 23);
            txtNBox.TabIndex = 0;
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(161, 43);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(630, 23);
            cmbCategory.TabIndex = 1;
            // 
            // Nuprice
            // 
            Nuprice.Dock = DockStyle.Fill;
            Nuprice.Location = new Point(161, 83);
            Nuprice.Name = "Nuprice";
            Nuprice.Size = new Size(630, 23);
            Nuprice.TabIndex = 2;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(161, 163);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(630, 23);
            cmbStatus.TabIndex = 4;
            // 
            // txtIdBOx
            // 
            txtIdBOx.Dock = DockStyle.Fill;
            txtIdBOx.Location = new Point(161, 203);
            txtIdBOx.Name = "txtIdBOx";
            txtIdBOx.ReadOnly = true;
            txtIdBOx.Size = new Size(630, 23);
            txtIdBOx.TabIndex = 5;
            // 
            // NuStock
            // 
            NuStock.Dock = DockStyle.Fill;
            NuStock.Location = new Point(161, 123);
            NuStock.Name = "NuStock";
            NuStock.Size = new Size(630, 23);
            NuStock.TabIndex = 3;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProductForm";
            panel1.ResumeLayout(false);
            flpProductBottom.ResumeLayout(false);
            flpProductBottom.PerformLayout();
            flpProductTop.ResumeLayout(false);
            tblProductForm.ResumeLayout(false);
            tblProductForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Nuprice).EndInit();
            ((System.ComponentModel.ISupportInitialize)NuStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flpProductBottom;
        private FlowLayoutPanel flpProductTop;
        private TableLayoutPanel tblProductForm;
        private Label lblName;
        private Label lblCategory;
        private Label lblPrice;
        private Label lblStock;
        private Label lblStatus;
        private Label lblID;
        private TextBox txtNBox;
        private ComboBox cmbCategory;
        private NumericUpDown Nuprice;
        private ComboBox cmbStatus;
        private TextBox txtIdBOx;
        private NumericUpDown NuStock;
        private Button btnsave;
        private Button btncencel;
    }
}