namespace App.WindowsApp.Views
{
    partial class DashboardView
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
            tblDashboard = new TableLayoutPanel();
            tblKPI = new TableLayoutPanel();
            pnlsales = new Panel();
            lblsalesT = new Label();
            Lblsalesvalue = new Label();
            panelorders = new Panel();
            LblorderV = new Label();
            LblorderT = new Label();
            panelRevenue = new Panel();
            LblRevenueV = new Label();
            LblRevenueT = new Label();
            pnlLowstock = new Panel();
            Lvlowstock = new ListView();
            clmproduct = new ColumnHeader();
            clmstock = new ColumnHeader();
            lblLowstock = new Label();
            pnlrecentorders = new Panel();
            listView1 = new ListView();
            clmorder = new ColumnHeader();
            clmcostumer = new ColumnHeader();
            clmtotal = new ColumnHeader();
            clmstatus = new ColumnHeader();
            lblordersT = new Label();
            tblDashboard.SuspendLayout();
            tblKPI.SuspendLayout();
            pnlsales.SuspendLayout();
            panelorders.SuspendLayout();
            panelRevenue.SuspendLayout();
            pnlLowstock.SuspendLayout();
            pnlrecentorders.SuspendLayout();
            SuspendLayout();
            // 
            // tblDashboard
            // 
            tblDashboard.BackColor = Color.White;
            tblDashboard.ColumnCount = 1;
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDashboard.Controls.Add(tblKPI, 0, 0);
            tblDashboard.Controls.Add(pnlLowstock, 0, 1);
            tblDashboard.Controls.Add(pnlrecentorders, 0, 2);
            tblDashboard.Dock = DockStyle.Fill;
            tblDashboard.Location = new Point(0, 0);
            tblDashboard.Margin = new Padding(4, 3, 4, 3);
            tblDashboard.Name = "tblDashboard";
            tblDashboard.Padding = new Padding(19, 18, 19, 18);
            tblDashboard.RowCount = 3;
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.Size = new Size(1035, 608);
            tblDashboard.TabIndex = 0;
            tblDashboard.Paint += tblDashboard_Paint;
            // 
            // tblKPI
            // 
            tblKPI.ColumnCount = 3;
            tblKPI.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblKPI.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblKPI.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tblKPI.Controls.Add(pnlsales, 0, 0);
            tblKPI.Controls.Add(panelorders, 1, 0);
            tblKPI.Controls.Add(panelRevenue, 2, 0);
            tblKPI.Dock = DockStyle.Fill;
            tblKPI.Location = new Point(23, 21);
            tblKPI.Margin = new Padding(4, 3, 4, 3);
            tblKPI.Name = "tblKPI";
            tblKPI.RowCount = 1;
            tblKPI.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKPI.Size = new Size(989, 132);
            tblKPI.TabIndex = 0;
            // 
            // pnlsales
            // 
            pnlsales.Controls.Add(lblsalesT);
            pnlsales.Controls.Add(Lblsalesvalue);
            pnlsales.Dock = DockStyle.Fill;
            pnlsales.Location = new Point(4, 3);
            pnlsales.Margin = new Padding(4, 3, 4, 3);
            pnlsales.Name = "pnlsales";
            pnlsales.Size = new Size(318, 126);
            pnlsales.TabIndex = 0;
            // 
            // lblsalesT
            // 
            lblsalesT.AutoSize = true;
            lblsalesT.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsalesT.Location = new Point(43, 55);
            lblsalesT.Name = "lblsalesT";
            lblsalesT.Size = new Size(47, 21);
            lblsalesT.TabIndex = 2;
            lblsalesT.Text = "Sales";
            lblsalesT.Click += label1_Click;
            // 
            // Lblsalesvalue
            // 
            Lblsalesvalue.AutoSize = true;
            Lblsalesvalue.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lblsalesvalue.Location = new Point(186, 56);
            Lblsalesvalue.Margin = new Padding(4, 0, 4, 0);
            Lblsalesvalue.Name = "Lblsalesvalue";
            Lblsalesvalue.Size = new Size(34, 21);
            Lblsalesvalue.TabIndex = 1;
            Lblsalesvalue.Text = "163";
            // 
            // panelorders
            // 
            panelorders.Controls.Add(LblorderV);
            panelorders.Controls.Add(LblorderT);
            panelorders.Dock = DockStyle.Fill;
            panelorders.Location = new Point(330, 3);
            panelorders.Margin = new Padding(4, 3, 4, 3);
            panelorders.Name = "panelorders";
            panelorders.Size = new Size(318, 126);
            panelorders.TabIndex = 1;
            // 
            // LblorderV
            // 
            LblorderV.AutoSize = true;
            LblorderV.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblorderV.Location = new Point(172, 60);
            LblorderV.Margin = new Padding(4, 0, 4, 0);
            LblorderV.Name = "LblorderV";
            LblorderV.Size = new Size(28, 21);
            LblorderV.TabIndex = 1;
            LblorderV.Text = "33";
            // 
            // LblorderT
            // 
            LblorderT.AutoSize = true;
            LblorderT.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblorderT.Location = new Point(50, 60);
            LblorderT.Margin = new Padding(4, 0, 4, 0);
            LblorderT.Name = "LblorderT";
            LblorderT.Size = new Size(60, 21);
            LblorderT.TabIndex = 0;
            LblorderT.Text = "Orders";
            LblorderT.Click += LblorderT_Click;
            // 
            // panelRevenue
            // 
            panelRevenue.Controls.Add(LblRevenueV);
            panelRevenue.Controls.Add(LblRevenueT);
            panelRevenue.Dock = DockStyle.Fill;
            panelRevenue.Location = new Point(656, 3);
            panelRevenue.Margin = new Padding(4, 3, 4, 3);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(329, 126);
            panelRevenue.TabIndex = 2;
            // 
            // LblRevenueV
            // 
            LblRevenueV.AutoSize = true;
            LblRevenueV.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblRevenueV.Location = new Point(205, 61);
            LblRevenueV.Margin = new Padding(4, 0, 4, 0);
            LblRevenueV.Name = "LblRevenueV";
            LblRevenueV.Size = new Size(92, 21);
            LblRevenueV.TabIndex = 3;
            LblRevenueV.Text = "37,356 PKR";
            // 
            // LblRevenueT
            // 
            LblRevenueT.AutoSize = true;
            LblRevenueT.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblRevenueT.Location = new Point(59, 61);
            LblRevenueT.Margin = new Padding(4, 0, 4, 0);
            LblRevenueT.Name = "LblRevenueT";
            LblRevenueT.Size = new Size(73, 21);
            LblRevenueT.TabIndex = 2;
            LblRevenueT.Text = "Revenue";
            // 
            // pnlLowstock
            // 
            pnlLowstock.Controls.Add(Lvlowstock);
            pnlLowstock.Controls.Add(lblLowstock);
            pnlLowstock.Dock = DockStyle.Fill;
            pnlLowstock.Location = new Point(22, 159);
            pnlLowstock.Name = "pnlLowstock";
            pnlLowstock.Size = new Size(991, 211);
            pnlLowstock.TabIndex = 1;
            // 
            // Lvlowstock
            // 
            Lvlowstock.Columns.AddRange(new ColumnHeader[] { clmproduct, clmstock });
            Lvlowstock.Dock = DockStyle.Fill;
            Lvlowstock.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lvlowstock.FullRowSelect = true;
            Lvlowstock.GridLines = true;
            Lvlowstock.Location = new Point(0, 21);
            Lvlowstock.Name = "Lvlowstock";
            Lvlowstock.Size = new Size(991, 190);
            Lvlowstock.TabIndex = 1;
            Lvlowstock.UseCompatibleStateImageBehavior = false;
            Lvlowstock.View = View.Details;
            Lvlowstock.SelectedIndexChanged += Lvlowstock_SelectedIndexChanged;
            // 
            // clmproduct
            // 
            clmproduct.Text = "Product";
            // 
            // clmstock
            // 
            clmstock.Text = "Stocks";
            // 
            // lblLowstock
            // 
            lblLowstock.AutoSize = true;
            lblLowstock.Dock = DockStyle.Top;
            lblLowstock.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowstock.Location = new Point(0, 0);
            lblLowstock.Name = "lblLowstock";
            lblLowstock.Size = new Size(87, 21);
            lblLowstock.TabIndex = 0;
            lblLowstock.Text = "Low Stock";
            // 
            // pnlrecentorders
            // 
            pnlrecentorders.Controls.Add(listView1);
            pnlrecentorders.Controls.Add(lblordersT);
            pnlrecentorders.Dock = DockStyle.Fill;
            pnlrecentorders.Location = new Point(22, 376);
            pnlrecentorders.Name = "pnlrecentorders";
            pnlrecentorders.Size = new Size(991, 211);
            pnlrecentorders.TabIndex = 2;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { clmorder, clmcostumer, clmtotal, clmstatus });
            listView1.Dock = DockStyle.Fill;
            listView1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(0, 21);
            listView1.Name = "listView1";
            listView1.Size = new Size(991, 190);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // clmorder
            // 
            clmorder.Text = "Order Id";
            // 
            // clmcostumer
            // 
            clmcostumer.Text = "costumer";
            // 
            // clmtotal
            // 
            clmtotal.Text = "Total";
            // 
            // clmstatus
            // 
            clmstatus.Text = "Status";
            // 
            // lblordersT
            // 
            lblordersT.AutoSize = true;
            lblordersT.Dock = DockStyle.Top;
            lblordersT.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblordersT.Location = new Point(0, 0);
            lblordersT.Name = "lblordersT";
            lblordersT.Size = new Size(116, 21);
            lblordersT.TabIndex = 0;
            lblordersT.Text = "Recent Orders";
            // 
            // DashboardView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblDashboard);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "DashboardView";
            Size = new Size(1035, 608);
            tblDashboard.ResumeLayout(false);
            tblKPI.ResumeLayout(false);
            pnlsales.ResumeLayout(false);
            pnlsales.PerformLayout();
            panelorders.ResumeLayout(false);
            panelorders.PerformLayout();
            panelRevenue.ResumeLayout(false);
            panelRevenue.PerformLayout();
            pnlLowstock.ResumeLayout(false);
            pnlLowstock.PerformLayout();
            pnlrecentorders.ResumeLayout(false);
            pnlrecentorders.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblDashboard;
        private System.Windows.Forms.TableLayoutPanel tblKPI;
        private System.Windows.Forms.Panel pnlsales;
        private System.Windows.Forms.Panel panelorders;
        private System.Windows.Forms.Panel panelRevenue;
        private System.Windows.Forms.Label Lblsalesvalue;
        private System.Windows.Forms.Label LblorderV;
        private System.Windows.Forms.Label LblorderT;
        private System.Windows.Forms.Label LblRevenueV;
        private System.Windows.Forms.Label LblRevenueT;
        private System.Windows.Forms.Label lblsalesT;
        private System.Windows.Forms.Panel pnlLowstock;
        private System.Windows.Forms.ListView Lvlowstock;
        private System.Windows.Forms.ColumnHeader clmproduct;
        private System.Windows.Forms.ColumnHeader clmstock;
        private System.Windows.Forms.Label lblLowstock;
        private System.Windows.Forms.Panel pnlrecentorders;
        private System.Windows.Forms.Label lblordersT;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader clmorder;
        private System.Windows.Forms.ColumnHeader clmcostumer;
        private System.Windows.Forms.ColumnHeader clmtotal;
        private System.Windows.Forms.ColumnHeader clmstatus;
    }
}
