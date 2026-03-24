namespace App.WinForms.Views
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
            this.tblDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tblKPI = new System.Windows.Forms.TableLayoutPanel();
            this.pnlsales = new System.Windows.Forms.Panel();
            this.lblsalesT = new System.Windows.Forms.Label();
            this.Lblsalesvalue = new System.Windows.Forms.Label();
            this.panelorders = new System.Windows.Forms.Panel();
            this.LblorderV = new System.Windows.Forms.Label();
            this.LblorderT = new System.Windows.Forms.Label();
            this.panelRevenue = new System.Windows.Forms.Panel();
            this.LblRevenueV = new System.Windows.Forms.Label();
            this.LblRevenueT = new System.Windows.Forms.Label();
            this.pnlLowstock = new System.Windows.Forms.Panel();
            this.Lvlowstock = new System.Windows.Forms.ListView();
            this.clmproduct = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmstock = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblLowstock = new System.Windows.Forms.Label();
            this.pnlrecentorders = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.clmorder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmcostumer = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmtotal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmstatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblordersT = new System.Windows.Forms.Label();
            this.tblDashboard.SuspendLayout();
            this.tblKPI.SuspendLayout();
            this.pnlsales.SuspendLayout();
            this.panelorders.SuspendLayout();
            this.panelRevenue.SuspendLayout();
            this.pnlLowstock.SuspendLayout();
            this.pnlrecentorders.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblDashboard
            // 
            this.tblDashboard.BackColor = System.Drawing.Color.White;
            this.tblDashboard.ColumnCount = 1;
            this.tblDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblDashboard.Controls.Add(this.tblKPI, 0, 0);
            this.tblDashboard.Controls.Add(this.pnlLowstock, 0, 1);
            this.tblDashboard.Controls.Add(this.pnlrecentorders, 0, 2);
            this.tblDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblDashboard.Location = new System.Drawing.Point(0, 0);
            this.tblDashboard.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tblDashboard.Name = "tblDashboard";
            this.tblDashboard.Padding = new System.Windows.Forms.Padding(19, 18, 19, 18);
            this.tblDashboard.RowCount = 3;
            this.tblDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tblDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDashboard.Size = new System.Drawing.Size(1035, 608);
            this.tblDashboard.TabIndex = 0;
            this.tblDashboard.Paint += new System.Windows.Forms.PaintEventHandler(this.tblDashboard_Paint);
            // 
            // tblKPI
            // 
            this.tblKPI.ColumnCount = 3;
            this.tblKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tblKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tblKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tblKPI.Controls.Add(this.pnlsales, 0, 0);
            this.tblKPI.Controls.Add(this.panelorders, 1, 0);
            this.tblKPI.Controls.Add(this.panelRevenue, 2, 0);
            this.tblKPI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKPI.Location = new System.Drawing.Point(23, 21);
            this.tblKPI.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tblKPI.Name = "tblKPI";
            this.tblKPI.RowCount = 1;
            this.tblKPI.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKPI.Size = new System.Drawing.Size(989, 132);
            this.tblKPI.TabIndex = 0;
            // 
            // pnlsales
            // 
            this.pnlsales.Controls.Add(this.lblsalesT);
            this.pnlsales.Controls.Add(this.Lblsalesvalue);
            this.pnlsales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlsales.Location = new System.Drawing.Point(4, 3);
            this.pnlsales.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlsales.Name = "pnlsales";
            this.pnlsales.Size = new System.Drawing.Size(318, 126);
            this.pnlsales.TabIndex = 0;
            // 
            // lblsalesT
            // 
            this.lblsalesT.AutoSize = true;
            this.lblsalesT.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsalesT.Location = new System.Drawing.Point(43, 55);
            this.lblsalesT.Name = "lblsalesT";
            this.lblsalesT.Size = new System.Drawing.Size(47, 21);
            this.lblsalesT.TabIndex = 2;
            this.lblsalesT.Text = "Sales";
            this.lblsalesT.Click += new System.EventHandler(this.label1_Click);
            // 
            // Lblsalesvalue
            // 
            this.Lblsalesvalue.AutoSize = true;
            this.Lblsalesvalue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lblsalesvalue.Location = new System.Drawing.Point(186, 56);
            this.Lblsalesvalue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Lblsalesvalue.Name = "Lblsalesvalue";
            this.Lblsalesvalue.Size = new System.Drawing.Size(34, 21);
            this.Lblsalesvalue.TabIndex = 1;
            this.Lblsalesvalue.Text = "163";
            // 
            // panelorders
            // 
            this.panelorders.Controls.Add(this.LblorderV);
            this.panelorders.Controls.Add(this.LblorderT);
            this.panelorders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelorders.Location = new System.Drawing.Point(330, 3);
            this.panelorders.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelorders.Name = "panelorders";
            this.panelorders.Size = new System.Drawing.Size(318, 126);
            this.panelorders.TabIndex = 1;
            // 
            // LblorderV
            // 
            this.LblorderV.AutoSize = true;
            this.LblorderV.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblorderV.Location = new System.Drawing.Point(172, 60);
            this.LblorderV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblorderV.Name = "LblorderV";
            this.LblorderV.Size = new System.Drawing.Size(28, 21);
            this.LblorderV.TabIndex = 1;
            this.LblorderV.Text = "33";
            // 
            // LblorderT
            // 
            this.LblorderT.AutoSize = true;
            this.LblorderT.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblorderT.Location = new System.Drawing.Point(50, 60);
            this.LblorderT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblorderT.Name = "LblorderT";
            this.LblorderT.Size = new System.Drawing.Size(60, 21);
            this.LblorderT.TabIndex = 0;
            this.LblorderT.Text = "Orders";
            this.LblorderT.Click += new System.EventHandler(this.LblorderT_Click);
            // 
            // panelRevenue
            // 
            this.panelRevenue.Controls.Add(this.LblRevenueV);
            this.panelRevenue.Controls.Add(this.LblRevenueT);
            this.panelRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRevenue.Location = new System.Drawing.Point(656, 3);
            this.panelRevenue.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelRevenue.Name = "panelRevenue";
            this.panelRevenue.Size = new System.Drawing.Size(329, 126);
            this.panelRevenue.TabIndex = 2;
            // 
            // LblRevenueV
            // 
            this.LblRevenueV.AutoSize = true;
            this.LblRevenueV.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRevenueV.Location = new System.Drawing.Point(205, 61);
            this.LblRevenueV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblRevenueV.Name = "LblRevenueV";
            this.LblRevenueV.Size = new System.Drawing.Size(92, 21);
            this.LblRevenueV.TabIndex = 3;
            this.LblRevenueV.Text = "37,356 PKR";
            // 
            // LblRevenueT
            // 
            this.LblRevenueT.AutoSize = true;
            this.LblRevenueT.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRevenueT.Location = new System.Drawing.Point(59, 61);
            this.LblRevenueT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblRevenueT.Name = "LblRevenueT";
            this.LblRevenueT.Size = new System.Drawing.Size(73, 21);
            this.LblRevenueT.TabIndex = 2;
            this.LblRevenueT.Text = "Revenue";
            // 
            // pnlLowstock
            // 
            this.pnlLowstock.Controls.Add(this.Lvlowstock);
            this.pnlLowstock.Controls.Add(this.lblLowstock);
            this.pnlLowstock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLowstock.Location = new System.Drawing.Point(22, 159);
            this.pnlLowstock.Name = "pnlLowstock";
            this.pnlLowstock.Size = new System.Drawing.Size(991, 211);
            this.pnlLowstock.TabIndex = 1;
            // 
            // Lvlowstock
            // 
            this.Lvlowstock.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmproduct,
            this.clmstock});
            this.Lvlowstock.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Lvlowstock.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lvlowstock.FullRowSelect = true;
            this.Lvlowstock.GridLines = true;
            this.Lvlowstock.HideSelection = false;
            this.Lvlowstock.Location = new System.Drawing.Point(0, 28);
            this.Lvlowstock.Name = "Lvlowstock";
            this.Lvlowstock.Size = new System.Drawing.Size(991, 183);
            this.Lvlowstock.TabIndex = 1;
            this.Lvlowstock.UseCompatibleStateImageBehavior = false;
            this.Lvlowstock.View = System.Windows.Forms.View.Details;
            this.Lvlowstock.SelectedIndexChanged += new System.EventHandler(this.Lvlowstock_SelectedIndexChanged);
            // 
            // clmproduct
            // 
            this.clmproduct.Text = "Product";
            // 
            // clmstock
            // 
            this.clmstock.Text = "Stocks";
            // 
            // lblLowstock
            // 
            this.lblLowstock.AutoSize = true;
            this.lblLowstock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowstock.Location = new System.Drawing.Point(5, 4);
            this.lblLowstock.Name = "lblLowstock";
            this.lblLowstock.Size = new System.Drawing.Size(87, 21);
            this.lblLowstock.TabIndex = 0;
            this.lblLowstock.Text = "Low Stock";
            // 
            // pnlrecentorders
            // 
            this.pnlrecentorders.Controls.Add(this.listView1);
            this.pnlrecentorders.Controls.Add(this.lblordersT);
            this.pnlrecentorders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlrecentorders.Location = new System.Drawing.Point(22, 376);
            this.pnlrecentorders.Name = "pnlrecentorders";
            this.pnlrecentorders.Size = new System.Drawing.Size(991, 211);
            this.pnlrecentorders.TabIndex = 2;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmorder,
            this.clmcostumer,
            this.clmtotal,
            this.clmstatus});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listView1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 28);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(991, 183);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // clmorder
            // 
            this.clmorder.Text = "Order Id";
            // 
            // clmcostumer
            // 
            this.clmcostumer.Text = "costumer";
            // 
            // clmtotal
            // 
            this.clmtotal.Text = "Total";
            // 
            // clmstatus
            // 
            this.clmstatus.Text = "Status";
            // 
            // lblordersT
            // 
            this.lblordersT.AutoSize = true;
            this.lblordersT.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblordersT.Location = new System.Drawing.Point(9, 4);
            this.lblordersT.Name = "lblordersT";
            this.lblordersT.Size = new System.Drawing.Size(116, 21);
            this.lblordersT.TabIndex = 0;
            this.lblordersT.Text = "Recent Orders";
            // 
            // DashboardView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tblDashboard);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "DashboardView";
            this.Size = new System.Drawing.Size(1035, 608);
            this.tblDashboard.ResumeLayout(false);
            this.tblKPI.ResumeLayout(false);
            this.pnlsales.ResumeLayout(false);
            this.pnlsales.PerformLayout();
            this.panelorders.ResumeLayout(false);
            this.panelorders.PerformLayout();
            this.panelRevenue.ResumeLayout(false);
            this.panelRevenue.PerformLayout();
            this.pnlLowstock.ResumeLayout(false);
            this.pnlLowstock.PerformLayout();
            this.pnlrecentorders.ResumeLayout(false);
            this.pnlrecentorders.PerformLayout();
            this.ResumeLayout(false);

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
