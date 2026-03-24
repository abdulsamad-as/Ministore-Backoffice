namespace App.WinForms.Forms
{
    partial class MainForm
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
            this.panelheader = new System.Windows.Forms.Panel();
            this.flpleft = new System.Windows.Forms.FlowLayoutPanel();
            this.pblogo = new System.Windows.Forms.PictureBox();
            this.flpright = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.adminlbl = new System.Windows.Forms.Label();
            this.panelleft = new System.Windows.Forms.Panel();
            this.flpnav = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDashbord = new System.Windows.Forms.Button();
            this.btnproducts = new System.Windows.Forms.Button();
            this.btnorders = new System.Windows.Forms.Button();
            this.btnreports = new System.Windows.Forms.Button();
            this.btnsync = new System.Windows.Forms.Button();
            this.btnlogs = new System.Windows.Forms.Button();
            this.btnsettings = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelcontent = new System.Windows.Forms.Panel();
            this.logolbl = new System.Windows.Forms.Label();
            this.panelheader.SuspendLayout();
            this.flpleft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pblogo)).BeginInit();
            this.flpright.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelleft.SuspendLayout();
            this.flpnav.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelheader
            // 
            this.panelheader.Controls.Add(this.flpleft);
            this.panelheader.Controls.Add(this.flpright);
            this.panelheader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelheader.Location = new System.Drawing.Point(0, 0);
            this.panelheader.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelheader.Name = "panelheader";
            this.panelheader.Size = new System.Drawing.Size(1147, 40);
            this.panelheader.TabIndex = 0;
            this.panelheader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelheader_Paint);
            // 
            // flpleft
            // 
            this.flpleft.Controls.Add(this.pblogo);
            this.flpleft.Controls.Add(this.logolbl);
            this.flpleft.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpleft.Location = new System.Drawing.Point(0, 0);
            this.flpleft.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.flpleft.Name = "flpleft";
            this.flpleft.Size = new System.Drawing.Size(173, 40);
            this.flpleft.TabIndex = 1;
            // 
            // pblogo
            // 
            //this.pblogo.Image = global::App.WinForms.Properties.Resources.building_store;
            this.pblogo.Location = new System.Drawing.Point(3, 3);
            this.pblogo.Name = "pblogo";
            this.pblogo.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pblogo.Size = new System.Drawing.Size(47, 37);
            this.pblogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pblogo.TabIndex = 0;
            this.pblogo.TabStop = false;
            this.pblogo.Click += new System.EventHandler(this.pblogo_Click);
            // 
            // flpright
            // 
            this.flpright.Controls.Add(this.pictureBox1);
            this.flpright.Controls.Add(this.adminlbl);
            this.flpright.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpright.Location = new System.Drawing.Point(959, 0);
            this.flpright.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.flpright.Name = "flpright";
            this.flpright.Size = new System.Drawing.Size(188, 40);
            this.flpright.TabIndex = 0;
            // 
            // pictureBox1
            // 
            //this.pictureBox1.Image = global::App.WinForms.Properties.Resources.user__1_;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(47, 37);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // adminlbl
            // 
            this.adminlbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.adminlbl.AutoSize = true;
            this.adminlbl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminlbl.Location = new System.Drawing.Point(56, 11);
            this.adminlbl.Name = "adminlbl";
            this.adminlbl.Size = new System.Drawing.Size(61, 21);
            this.adminlbl.TabIndex = 1;
            this.adminlbl.Text = "Admin";
            this.adminlbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.adminlbl.Click += new System.EventHandler(this.label1_Click);
            // 
            // panelleft
            // 
            this.panelleft.Controls.Add(this.flpnav);
            this.panelleft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelleft.Location = new System.Drawing.Point(0, 40);
            this.panelleft.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelleft.Name = "panelleft";
            this.panelleft.Size = new System.Drawing.Size(233, 596);
            this.panelleft.TabIndex = 1;
            // 
            // flpnav
            // 
            this.flpnav.Controls.Add(this.btnDashbord);
            this.flpnav.Controls.Add(this.btnproducts);
            this.flpnav.Controls.Add(this.btnorders);
            this.flpnav.Controls.Add(this.btnreports);
            this.flpnav.Controls.Add(this.btnsync);
            this.flpnav.Controls.Add(this.btnlogs);
            this.flpnav.Controls.Add(this.btnsettings);
            this.flpnav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpnav.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpnav.Location = new System.Drawing.Point(0, 0);
            this.flpnav.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.flpnav.Name = "flpnav";
            this.flpnav.Size = new System.Drawing.Size(233, 596);
            this.flpnav.TabIndex = 3;
            this.flpnav.Paint += new System.Windows.Forms.PaintEventHandler(this.flpnav_Paint);
            // 
            // btnDashbord
            // 
            this.btnDashbord.FlatAppearance.BorderSize = 0;
            this.btnDashbord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnDashbord.Image = global::App.WinForms.Properties.Resources.dashbord_icon;
            this.btnDashbord.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashbord.Location = new System.Drawing.Point(3, 3);
            this.btnDashbord.Name = "btnDashbord";
            this.btnDashbord.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDashbord.Size = new System.Drawing.Size(200, 40);
            this.btnDashbord.TabIndex = 0;
            this.btnDashbord.Text = "Dashbord";
            this.btnDashbord.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashbord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashbord.UseVisualStyleBackColor = true;
            this.btnDashbord.Click += new System.EventHandler(this.btnDashbord_Click);
            // 
            // btnproducts
            // 
            this.btnproducts.FlatAppearance.BorderSize = 0;
            this.btnproducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnproducts.Image = global::App.WinForms.Properties.Resources.product_icon;
            this.btnproducts.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnproducts.Location = new System.Drawing.Point(3, 49);
            this.btnproducts.Name = "btnproducts";
            this.btnproducts.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnproducts.Size = new System.Drawing.Size(200, 40);
            this.btnproducts.TabIndex = 1;
            this.btnproducts.Text = "Products";
            this.btnproducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnproducts.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnproducts.UseVisualStyleBackColor = true;
            this.btnproducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnorders
            // 
            this.btnorders.FlatAppearance.BorderSize = 0;
            this.btnorders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnorders.Image = global::App.WinForms.Properties.Resources.order_icon;
            this.btnorders.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnorders.Location = new System.Drawing.Point(3, 95);
            this.btnorders.Name = "btnorders";
            this.btnorders.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnorders.Size = new System.Drawing.Size(200, 40);
            this.btnorders.TabIndex = 2;
            this.btnorders.Text = "Orders";
            this.btnorders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnorders.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnorders.UseVisualStyleBackColor = true;
            // 
            // btnreports
            // 
            this.btnreports.FlatAppearance.BorderSize = 0;
            this.btnreports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnreports.Image = global::App.WinForms.Properties.Resources.report_analytics;
            this.btnreports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnreports.Location = new System.Drawing.Point(3, 141);
            this.btnreports.Name = "btnreports";
            this.btnreports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnreports.Size = new System.Drawing.Size(200, 40);
            this.btnreports.TabIndex = 3;
            this.btnreports.Text = "Reports";
            this.btnreports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnreports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnreports.UseVisualStyleBackColor = true;
            // 
            // btnsync
            // 
            this.btnsync.FlatAppearance.BorderSize = 0;
            this.btnsync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnsync.Image = global::App.WinForms.Properties.Resources.sync_icon;
            this.btnsync.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsync.Location = new System.Drawing.Point(3, 187);
            this.btnsync.Name = "btnsync";
            this.btnsync.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnsync.Size = new System.Drawing.Size(200, 40);
            this.btnsync.TabIndex = 4;
            this.btnsync.Text = "Sync";
            this.btnsync.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsync.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnsync.UseVisualStyleBackColor = true;
            this.btnsync.Click += new System.EventHandler(this.button5_Click);
            // 
            // btnlogs
            // 
            this.btnlogs.FlatAppearance.BorderSize = 0;
            this.btnlogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnlogs.Image = global::App.WinForms.Properties.Resources.logs__1_;
            this.btnlogs.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnlogs.Location = new System.Drawing.Point(3, 233);
            this.btnlogs.Name = "btnlogs";
            this.btnlogs.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnlogs.Size = new System.Drawing.Size(200, 40);
            this.btnlogs.TabIndex = 5;
            this.btnlogs.Text = "Logs";
            this.btnlogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnlogs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnlogs.UseVisualStyleBackColor = true;
            // 
            // btnsettings
            // 
            this.btnsettings.FlatAppearance.BorderSize = 0;
            this.btnsettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //this.btnsettings.Image = global::App.WinForms.Properties.Resources.setting_icon;
            this.btnsettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsettings.Location = new System.Drawing.Point(3, 279);
            this.btnsettings.Name = "btnsettings";
            this.btnsettings.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnsettings.Size = new System.Drawing.Size(200, 40);
            this.btnsettings.TabIndex = 6;
            this.btnsettings.Text = "Settings";
            this.btnsettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnsettings.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 636);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1147, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel1.Text = "Ready";
            // 
            // panelcontent
            // 
            this.panelcontent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelcontent.Location = new System.Drawing.Point(233, 40);
            this.panelcontent.Name = "panelcontent";
            this.panelcontent.Size = new System.Drawing.Size(914, 596);
            this.panelcontent.TabIndex = 4;
            // 
            // logolbl
            // 
            this.logolbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.logolbl.AutoSize = true;
            this.logolbl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logolbl.Location = new System.Drawing.Point(56, 11);
            this.logolbl.Name = "logolbl";
            this.logolbl.Size = new System.Drawing.Size(91, 21);
            this.logolbl.TabIndex = 1;
            this.logolbl.Text = "Mini-Store";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 658);
            this.Controls.Add(this.panelcontent);
            this.Controls.Add(this.panelleft);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelheader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelheader.ResumeLayout(false);
            this.flpleft.ResumeLayout(false);
            this.flpleft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pblogo)).EndInit();
            this.flpright.ResumeLayout(false);
            this.flpright.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelleft.ResumeLayout(false);
            this.flpnav.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelheader;
        private System.Windows.Forms.Panel panelleft;
        private System.Windows.Forms.FlowLayoutPanel flpright;
        private System.Windows.Forms.FlowLayoutPanel flpleft;
        private System.Windows.Forms.FlowLayoutPanel flpnav;
        private System.Windows.Forms.Button btnDashbord;
        private System.Windows.Forms.Button btnproducts;
        private System.Windows.Forms.Button btnorders;
        private System.Windows.Forms.Button btnreports;
        private System.Windows.Forms.Button btnsync;
        private System.Windows.Forms.Button btnlogs;
        private System.Windows.Forms.Button btnsettings;
        private System.Windows.Forms.PictureBox pblogo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label adminlbl;
       private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Panel panelcontent;
        private System.Windows.Forms.Label logolbl;
    }
}