    namespace App.WindowsApp.Forms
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
            panelheader = new Panel();
            flpleft = new FlowLayoutPanel();
            pblogo = new PictureBox();
            logolbl = new Label();
            flpright = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            adminlbl = new Label();
            panelleft = new Panel();
            flpnav = new FlowLayoutPanel();
            btnDashbord = new Button();
            btnproducts = new Button();
            btnorders = new Button();
            btnreports = new Button();
            btnsync = new Button();
            btnlogs = new Button();
            btnsettings = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            panelcontent = new Panel();
            panelheader.SuspendLayout();
            flpleft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pblogo).BeginInit();
            flpright.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelleft.SuspendLayout();
            flpnav.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panelheader
            // 
            panelheader.Controls.Add(flpleft);
            panelheader.Controls.Add(flpright);
            panelheader.Dock = DockStyle.Top;
            panelheader.Location = new Point(0, 0);
            panelheader.Margin = new Padding(4, 3, 4, 3);
            panelheader.Name = "panelheader";
            panelheader.Size = new Size(1147, 40);
            panelheader.TabIndex = 0;
            panelheader.Paint += panelheader_Paint;
            // 
            // flpleft
            // 
            flpleft.Controls.Add(pblogo);
            flpleft.Controls.Add(logolbl);
            flpleft.Dock = DockStyle.Left;
            flpleft.Location = new Point(0, 0);
            flpleft.Margin = new Padding(4, 3, 4, 3);
            flpleft.Name = "flpleft";
            flpleft.Size = new Size(173, 40);
            flpleft.TabIndex = 1;
            // 
            // pblogo
            // 
            pblogo.Image = Properties.Resources.building_store;
            pblogo.Location = new Point(3, 3);
            pblogo.Name = "pblogo";
            pblogo.Padding = new Padding(10, 0, 0, 0);
            pblogo.Size = new Size(47, 37);
            pblogo.SizeMode = PictureBoxSizeMode.Zoom;
            pblogo.TabIndex = 0;
            pblogo.TabStop = false;
            pblogo.Click += pblogo_Click;
            // 
            // logolbl
            // 
            logolbl.Anchor = AnchorStyles.None;
            logolbl.AutoSize = true;
            logolbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logolbl.Location = new Point(56, 11);
            logolbl.Name = "logolbl";
            logolbl.Size = new Size(91, 21);
            logolbl.TabIndex = 1;
            logolbl.Text = "Mini-Store";
            // 
            // flpright
            // 
            flpright.Controls.Add(pictureBox1);
            flpright.Controls.Add(adminlbl);
            flpright.Dock = DockStyle.Right;
            flpright.Location = new Point(959, 0);
            flpright.Margin = new Padding(4, 3, 4, 3);
            flpright.Name = "flpright";
            flpright.Size = new Size(188, 40);
            flpright.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.user__1_;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(47, 37);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // adminlbl
            // 
            adminlbl.Anchor = AnchorStyles.None;
            adminlbl.AutoSize = true;
            adminlbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            adminlbl.Location = new Point(56, 11);
            adminlbl.Name = "adminlbl";
            adminlbl.Size = new Size(61, 21);
            adminlbl.TabIndex = 1;
            adminlbl.Text = "Admin";
            adminlbl.TextAlign = ContentAlignment.MiddleCenter;
            adminlbl.Click += label1_Click;
            // 
            // panelleft
            // 
            panelleft.Controls.Add(flpnav);
            panelleft.Dock = DockStyle.Left;
            panelleft.Location = new Point(0, 40);
            panelleft.Margin = new Padding(4, 3, 4, 3);
            panelleft.Name = "panelleft";
            panelleft.Size = new Size(233, 596);
            panelleft.TabIndex = 1;
            // 
            // flpnav
            // 
            flpnav.Controls.Add(btnDashbord);
            flpnav.Controls.Add(btnproducts);
            flpnav.Controls.Add(btnorders);
            flpnav.Controls.Add(btnreports);
            flpnav.Controls.Add(btnsync);
            flpnav.Controls.Add(btnlogs);
            flpnav.Controls.Add(btnsettings);
            flpnav.Dock = DockStyle.Fill;
            flpnav.FlowDirection = FlowDirection.TopDown;
            flpnav.Location = new Point(0, 0);
            flpnav.Margin = new Padding(4, 3, 4, 3);
            flpnav.Name = "flpnav";
            flpnav.Size = new Size(233, 596);
            flpnav.TabIndex = 3;
            flpnav.Paint += flpnav_Paint;
            // 
            // btnDashbord
            // 
            btnDashbord.FlatAppearance.BorderSize = 0;
            btnDashbord.FlatStyle = FlatStyle.Flat;
            btnDashbord.Image = Properties.Resources.dashbord_icon;
            btnDashbord.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashbord.Location = new Point(3, 3);
            btnDashbord.Name = "btnDashbord";
            btnDashbord.Padding = new Padding(10, 0, 0, 0);
            btnDashbord.Size = new Size(200, 40);
            btnDashbord.TabIndex = 0;
            btnDashbord.Text = "Dashbord";
            btnDashbord.TextAlign = ContentAlignment.MiddleLeft;
            btnDashbord.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashbord.UseVisualStyleBackColor = true;
            btnDashbord.Click += btnDashbord_Click;
            // 
            // btnproducts
            // 
            btnproducts.FlatAppearance.BorderSize = 0;
            btnproducts.FlatStyle = FlatStyle.Flat;
            btnproducts.Image = Properties.Resources.product_icon;
            btnproducts.ImageAlign = ContentAlignment.MiddleLeft;
            btnproducts.Location = new Point(3, 49);
            btnproducts.Name = "btnproducts";
            btnproducts.Padding = new Padding(10, 0, 0, 0);
            btnproducts.Size = new Size(200, 40);
            btnproducts.TabIndex = 1;
            btnproducts.Text = "Products";
            btnproducts.TextAlign = ContentAlignment.MiddleLeft;
            btnproducts.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnproducts.UseVisualStyleBackColor = true;
            btnproducts.Click += btnProducts_Click;
            // 
            // btnorders
            // 
            btnorders.FlatAppearance.BorderSize = 0;
            btnorders.FlatStyle = FlatStyle.Flat;
            btnorders.Image = Properties.Resources.order_icon;
            btnorders.ImageAlign = ContentAlignment.MiddleLeft;
            btnorders.Location = new Point(3, 95);
            btnorders.Name = "btnorders";
            btnorders.Padding = new Padding(10, 0, 0, 0);
            btnorders.Size = new Size(200, 40);
            btnorders.TabIndex = 2;
            btnorders.Text = "Orders";
            btnorders.TextAlign = ContentAlignment.MiddleLeft;
            btnorders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnorders.UseVisualStyleBackColor = true;
            // 
            // btnreports
            // 
            btnreports.FlatAppearance.BorderSize = 0;
            btnreports.FlatStyle = FlatStyle.Flat;
            btnreports.Image = Properties.Resources.report_analytics;
            btnreports.ImageAlign = ContentAlignment.MiddleLeft;
            btnreports.Location = new Point(3, 141);
            btnreports.Name = "btnreports";
            btnreports.Padding = new Padding(10, 0, 0, 0);
            btnreports.Size = new Size(200, 40);
            btnreports.TabIndex = 3;
            btnreports.Text = "Reports";
            btnreports.TextAlign = ContentAlignment.MiddleLeft;
            btnreports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnreports.UseVisualStyleBackColor = true;
            // 
            // btnsync
            // 
            btnsync.FlatAppearance.BorderSize = 0;
            btnsync.FlatStyle = FlatStyle.Flat;
            btnsync.Image = Properties.Resources.sync_icon;
            btnsync.ImageAlign = ContentAlignment.MiddleLeft;
            btnsync.Location = new Point(3, 187);
            btnsync.Name = "btnsync";
            btnsync.Padding = new Padding(10, 0, 0, 0);
            btnsync.Size = new Size(200, 40);
            btnsync.TabIndex = 4;
            btnsync.Text = "Sync";
            btnsync.TextAlign = ContentAlignment.MiddleLeft;
            btnsync.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsync.UseVisualStyleBackColor = true;
            btnsync.Click += button5_Click;
            // 
            // btnlogs
            // 
            btnlogs.FlatAppearance.BorderSize = 0;
            btnlogs.FlatStyle = FlatStyle.Flat;
            btnlogs.Image = Properties.Resources.logs__1_;
            btnlogs.ImageAlign = ContentAlignment.MiddleLeft;
            btnlogs.Location = new Point(3, 233);
            btnlogs.Name = "btnlogs";
            btnlogs.Padding = new Padding(10, 0, 0, 0);
            btnlogs.Size = new Size(200, 40);
            btnlogs.TabIndex = 5;
            btnlogs.Text = "Logs";
            btnlogs.TextAlign = ContentAlignment.MiddleLeft;
            btnlogs.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnlogs.UseVisualStyleBackColor = true;
            // 
            // btnsettings
            // 
            btnsettings.FlatAppearance.BorderSize = 0;
            btnsettings.FlatStyle = FlatStyle.Flat;
            btnsettings.Image = Properties.Resources.setting_icon;
            btnsettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnsettings.Location = new Point(3, 279);
            btnsettings.Name = "btnsettings";
            btnsettings.Padding = new Padding(10, 0, 0, 0);
            btnsettings.Size = new Size(200, 40);
            btnsettings.TabIndex = 6;
            btnsettings.Text = "Settings";
            btnsettings.TextAlign = ContentAlignment.MiddleLeft;
            btnsettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsettings.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 636);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(1147, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(39, 17);
            toolStripStatusLabel1.Text = "Ready";
            // 
            // panelcontent
            // 
            panelcontent.Dock = DockStyle.Fill;
            panelcontent.Location = new Point(233, 40);
            panelcontent.Name = "panelcontent";
            panelcontent.Size = new Size(914, 596);
            panelcontent.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1147, 658);
            Controls.Add(panelcontent);
            Controls.Add(panelleft);
            Controls.Add(statusStrip1);
            Controls.Add(panelheader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            panelheader.ResumeLayout(false);
            flpleft.ResumeLayout(false);
            flpleft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pblogo).EndInit();
            flpright.ResumeLayout(false);
            flpright.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelleft.ResumeLayout(false);
            flpnav.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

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