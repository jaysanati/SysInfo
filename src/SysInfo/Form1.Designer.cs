namespace SysInfo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitle = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lblHostName = new Label();
            lblOSVersion = new Label();
            lblMemory = new Label();
            lblUsername = new Label();
            trayIcon = new NotifyIcon(components);
            cmsNotifIconMenu = new ContextMenuStrip(components);
            positionToolStripMenuItem = new ToolStripMenuItem();
            miTopLeft = new ToolStripMenuItem();
            miTopRight = new ToolStripMenuItem();
            miBottomRight = new ToolStripMenuItem();
            miBottomLeft = new ToolStripMenuItem();
            miExitMenuItem = new ToolStripMenuItem();
            lblIP = new Label();
            lblDNS = new Label();
            lblGateway = new Label();
            lblServerUpTime = new Label();
            cmsNotifIconMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(14, 11);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(287, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SharePoint Server";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblHostName
            // 
            lblHostName.AutoSize = true;
            lblHostName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblHostName.Location = new Point(14, 85);
            lblHostName.Margin = new Padding(4, 0, 4, 0);
            lblHostName.Name = "lblHostName";
            lblHostName.Size = new Size(292, 38);
            lblHostName.TabIndex = 0;
            lblHostName.Text = "Host Name: PACMAN";
            // 
            // lblOSVersion
            // 
            lblOSVersion.AutoSize = true;
            lblOSVersion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblOSVersion.Location = new Point(14, 149);
            lblOSVersion.Margin = new Padding(4, 0, 4, 0);
            lblOSVersion.Name = "lblOSVersion";
            lblOSVersion.Size = new Size(441, 38);
            lblOSVersion.TabIndex = 0;
            lblOSVersion.Text = "OS Version: Windows Server 2019";
            // 
            // lblMemory
            // 
            lblMemory.AutoSize = true;
            lblMemory.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblMemory.Location = new Point(14, 286);
            lblMemory.Margin = new Padding(4, 0, 4, 0);
            lblMemory.Name = "lblMemory";
            lblMemory.Size = new Size(212, 38);
            lblMemory.TabIndex = 1;
            lblMemory.Text = "Memory: 16 GB";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblUsername.Location = new Point(14, 219);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(293, 38);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "User Name: ZION\\Joe";
            // 
            // trayIcon
            // 
            trayIcon.ContextMenuStrip = cmsNotifIconMenu;
            trayIcon.Icon = (Icon)resources.GetObject("trayIcon.Icon");
            trayIcon.Text = "Host Info";
            // 
            // cmsNotifIconMenu
            // 
            cmsNotifIconMenu.ImageScalingSize = new Size(24, 24);
            cmsNotifIconMenu.Items.AddRange(new ToolStripItem[] { positionToolStripMenuItem, miExitMenuItem });
            cmsNotifIconMenu.Name = "cmsNotifIconMenu";
            cmsNotifIconMenu.Size = new Size(160, 76);
            // 
            // positionToolStripMenuItem
            // 
            positionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miTopLeft, miTopRight, miBottomRight, miBottomLeft });
            positionToolStripMenuItem.Name = "positionToolStripMenuItem";
            positionToolStripMenuItem.Size = new Size(159, 36);
            positionToolStripMenuItem.Text = "Position";
            // 
            // miTopLeft
            // 
            miTopLeft.CheckOnClick = true;
            miTopLeft.Name = "miTopLeft";
            miTopLeft.Size = new Size(256, 40);
            miTopLeft.Text = "Top-Left";
            miTopLeft.Click += miTopLeft_Click;
            // 
            // miTopRight
            // 
            miTopRight.CheckOnClick = true;
            miTopRight.Name = "miTopRight";
            miTopRight.Size = new Size(256, 40);
            miTopRight.Text = "Top-Right";
            miTopRight.Click += miTopRight_Click;
            // 
            // miBottomRight
            // 
            miBottomRight.Checked = true;
            miBottomRight.CheckOnClick = true;
            miBottomRight.CheckState = CheckState.Checked;
            miBottomRight.Name = "miBottomRight";
            miBottomRight.Size = new Size(256, 40);
            miBottomRight.Text = "Bottom-Right";
            miBottomRight.Click += miBottomRight_Click;
            // 
            // miBottomLeft
            // 
            miBottomLeft.CheckOnClick = true;
            miBottomLeft.Name = "miBottomLeft";
            miBottomLeft.Size = new Size(256, 40);
            miBottomLeft.Text = "Bottom-Left";
            miBottomLeft.Click += miBottomLeft_Click;
            // 
            // miExitMenuItem
            // 
            miExitMenuItem.Name = "miExitMenuItem";
            miExitMenuItem.Size = new Size(159, 36);
            miExitMenuItem.Text = "Exit";
            miExitMenuItem.Click += miExitMenuItem_Click;
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblIP.Location = new Point(14, 353);
            lblIP.Margin = new Padding(4, 0, 4, 0);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(158, 38);
            lblIP.TabIndex = 2;
            lblIP.Text = "IP Address:";
            // 
            // lblDNS
            // 
            lblDNS.AutoSize = true;
            lblDNS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblDNS.Location = new Point(14, 420);
            lblDNS.Margin = new Padding(4, 0, 4, 0);
            lblDNS.Name = "lblDNS";
            lblDNS.Size = new Size(180, 38);
            lblDNS.TabIndex = 2;
            lblDNS.Text = "DNS Servers:";
            // 
            // lblGateway
            // 
            lblGateway.AutoSize = true;
            lblGateway.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblGateway.Location = new Point(14, 487);
            lblGateway.Margin = new Padding(4, 0, 4, 0);
            lblGateway.Name = "lblGateway";
            lblGateway.Size = new Size(235, 38);
            lblGateway.TabIndex = 2;
            lblGateway.Text = "Default Gateway:";
            // 
            // lblServerUpTime
            // 
            lblServerUpTime.AutoSize = true;
            lblServerUpTime.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblServerUpTime.Location = new Point(387, 85);
            lblServerUpTime.Margin = new Padding(4, 0, 4, 0);
            lblServerUpTime.Name = "lblServerUpTime";
            lblServerUpTime.Size = new Size(204, 38);
            lblServerUpTime.TabIndex = 0;
            lblServerUpTime.Text = "Server UpTime";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1003, 581);
            Controls.Add(lblGateway);
            Controls.Add(lblDNS);
            Controls.Add(lblIP);
            Controls.Add(lblUsername);
            Controls.Add(lblMemory);
            Controls.Add(lblServerUpTime);
            Controls.Add(lblOSVersion);
            Controls.Add(lblHostName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            Shown += Form1_Shown;
            cmsNotifIconMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private System.Windows.Forms.Timer timer1;
        private Label lblHostName;
        private Label lblOSVersion;
        private Label lblMemory;
        private Label lblUsername;
        private NotifyIcon trayIcon;
        private ContextMenuStrip cmsNotifIconMenu;
        private ToolStripMenuItem miExitMenuItem;
        private Label lblIP;
        private Label lblDNS;
        private Label lblGateway;
        private ToolStripMenuItem positionToolStripMenuItem;
        private ToolStripMenuItem miTopLeft;
        private ToolStripMenuItem miTopRight;
        private ToolStripMenuItem miBottomRight;
        private ToolStripMenuItem miBottomLeft;
        private Label lblServerUpTime;
    }
}