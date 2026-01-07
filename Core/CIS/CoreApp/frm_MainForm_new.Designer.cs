namespace CIS.CoreApp
{
	// Token: 0x0200000A RID: 10
	public partial class frm_MainForm_new : global::System.Windows.Forms.Form
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000081B8 File Offset: 0x000063B8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000081F0 File Offset: 0x000063F0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Windows.Forms.TreeNode treeNode = new global::System.Windows.Forms.TreeNode("Node0");
			global::System.Windows.Forms.TreeNode treeNode2 = new global::System.Windows.Forms.TreeNode("Node1");
			global::System.Windows.Forms.TreeNode treeNode3 = new global::System.Windows.Forms.TreeNode("Node2");
			global::System.Windows.Forms.TreeNode treeNode4 = new global::System.Windows.Forms.TreeNode("Node3");
			global::System.Windows.Forms.TreeNode treeNode5 = new global::System.Windows.Forms.TreeNode("Node4");
			global::System.Windows.Forms.TreeNode treeNode6 = new global::System.Windows.Forms.TreeNode("Node5");
			global::System.Windows.Forms.TreeNode treeNode7 = new global::System.Windows.Forms.TreeNode("Node6");
			global::System.Windows.Forms.TreeNode treeNode8 = new global::System.Windows.Forms.TreeNode("Node7");
			global::System.Windows.Forms.TreeNode treeNode9 = new global::System.Windows.Forms.TreeNode("Node8");
			global::System.Windows.Forms.TreeNode treeNode10 = new global::System.Windows.Forms.TreeNode("Node10");
			global::System.Windows.Forms.TreeNode treeNode11 = new global::System.Windows.Forms.TreeNode("Node11");
			global::System.Windows.Forms.TreeNode treeNode12 = new global::System.Windows.Forms.TreeNode("Node12");
			global::System.Windows.Forms.TreeNode treeNode13 = new global::System.Windows.Forms.TreeNode("Node13");
			global::System.Windows.Forms.TreeNode treeNode14 = new global::System.Windows.Forms.TreeNode("Node14");
			global::System.Windows.Forms.TreeNode treeNode15 = new global::System.Windows.Forms.TreeNode("Node9", new global::System.Windows.Forms.TreeNode[]
			{
				treeNode10,
				treeNode11,
				treeNode12,
				treeNode13,
				treeNode14
			});
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CIS.CoreApp.frm_MainForm_new));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel7 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.treeView = new global::System.Windows.Forms.TreeView();
			this.pMainConent = new global::Janus.Windows.UI.Dock.UIPanelGroup();
			this.treeView1 = new global::System.Windows.Forms.TreeView();
			this.imageList = new global::System.Windows.Forms.ImageList(this.components);
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.ntfSystemInfo = new global::System.Windows.Forms.NotifyIcon(this.components);
			this.SystemLogin = new global::System.Windows.Forms.ImageList(this.components);
			this.pnlHeader = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHelp = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLoadSysparams = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChangePWD = new global::System.Windows.Forms.Button();
			this.cmdrelogin = new global::System.Windows.Forms.Button();
			this.cmdMainPanel = new global::System.Windows.Forms.Button();
			this.lblupdateVersion = new global::System.Windows.Forms.LinkLabel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnureLoad = new global::System.Windows.Forms.ToolStripMenuItem();
			this.v = new global::Janus.Windows.UI.Dock.UIPanelManager(this.components);
			this.pMain = new global::Janus.Windows.UI.Dock.UIPanelGroup();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.ctxCustom = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuSettings = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip = new global::System.Windows.Forms.MenuStrip();
			this.timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.statusStrip1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			((global::System.ComponentModel.ISupportInitialize)this.pMainConent).BeginInit();
			this.pnlHeader.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.v).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pMain).BeginInit();
			this.ctxCustom.SuspendLayout();
			base.SuspendLayout();
			this.treeView.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.treeView.LineColor = global::System.Drawing.Color.Empty;
			this.treeView.Location = new global::System.Drawing.Point(0, 0);
			this.treeView.Name = "treeView";
			treeNode.Name = "Node0";
			treeNode.Text = "Node0";
			treeNode2.Name = "Node1";
			treeNode2.Text = "Node1";
			treeNode3.Name = "Node2";
			treeNode3.Text = "Node2";
			treeNode4.Name = "Node3";
			treeNode4.Text = "Node3";
			treeNode5.Name = "Node4";
			treeNode5.Text = "Node4";
			treeNode6.Name = "Node5";
			treeNode6.Text = "Node5";
			treeNode7.Name = "Node6";
			treeNode7.Text = "Node6";
			treeNode8.Name = "Node7";
			treeNode8.Text = "Node7";
			treeNode9.Name = "Node8";
			treeNode9.Text = "Node8";
			treeNode10.Name = "Node10";
			treeNode10.Text = "Node10";
			treeNode11.Name = "Node11";
			treeNode11.Text = "Node11";
			treeNode12.Name = "Node12";
			treeNode12.Text = "Node12";
			treeNode13.Name = "Node13";
			treeNode13.Text = "Node13";
			treeNode14.Name = "Node14";
			treeNode14.Text = "Node14";
			treeNode15.Name = "Node9";
			treeNode15.Text = "Node9";
			this.treeView.Nodes.AddRange(new global::System.Windows.Forms.TreeNode[]
			{
				treeNode,
				treeNode2,
				treeNode3,
				treeNode4,
				treeNode5,
				treeNode6,
				treeNode7,
				treeNode8,
				treeNode9,
				treeNode15
			});
			this.treeView.Size = new global::System.Drawing.Size(196, 461);
			this.treeView.TabIndex = 0;
			this.pMainConent.GroupStyle = global::Janus.Windows.UI.Dock.PanelGroupStyle.Tab;
			this.pMainConent.Location = new global::System.Drawing.Point(203, 3);
			this.pMainConent.Name = "pMainConent";
			this.pMainConent.Size = new global::System.Drawing.Size(723, 531);
			this.pMainConent.TabIndex = 4;
			this.pMainConent.Text = "Panel 0";
			this.treeView1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.treeView1.LineColor = global::System.Drawing.Color.Empty;
			this.treeView1.Location = new global::System.Drawing.Point(0, 0);
			this.treeView1.Name = "treeView1";
			this.treeView1.Size = new global::System.Drawing.Size(261, 461);
			this.treeView1.TabIndex = 0;
			this.imageList.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList.ImageStream");
			this.imageList.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList.Images.SetKeyName(0, "arrow_left_1.ico");
			this.imageList.Images.SetKeyName(1, "UserFolderClosedLarge.png");
			this.imageList.Images.SetKeyName(2, "FolderClosedLarge.png");
			this.imageList.Images.SetKeyName(3, "FolderOpenLarge.png");
			this.imageList.Images.SetKeyName(4, "NextPageToolLarge.png");
			this.imageList.Images.SetKeyName(5, "next_color.png");
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "Folder.png");
			this.imageList1.Images.SetKeyName(1, "system_config_boot_gray.png");
			this.imageList1.Images.SetKeyName(2, "F1.jpg");
			this.imageList1.Images.SetKeyName(3, "1348021754_Folder.png");
			this.imageList1.Images.SetKeyName(4, "1373036916_dossier-blue-pictures.png");
			this.imageList1.Images.SetKeyName(5, "1348021754_Folder_gray3.png");
			this.imageList1.Images.SetKeyName(6, "NEXT.PNG");
			this.imageList1.Images.SetKeyName(7, "suport-F-offline.png");
			this.imageList1.Images.SetKeyName(8, "USER-ADD.PNG");
			this.imageList1.Images.SetKeyName(9, "Close_Gray.png");
			this.imageList1.Images.SetKeyName(10, "excel1.ico");
			this.imageList1.Images.SetKeyName(11, "FOLDER.PNG");
			this.imageList1.Images.SetKeyName(12, "next_gray1.png");
			this.imageList1.Images.SetKeyName(13, "set_smart_folder_gray.png");
			this.imageList1.Images.SetKeyName(14, "STOP_gray.PNG");
			this.imageList1.Images.SetKeyName(15, "PASTE.PNG");
			this.imageList1.Images.SetKeyName(16, "FOLDER.PNG");
			this.imageList1.Images.SetKeyName(17, "FolderClosedLarge.png");
			this.imageList1.Images.SetKeyName(18, "arrow_left_1.ico");
			this.ntfSystemInfo.BalloonTipIcon = global::System.Windows.Forms.ToolTipIcon.Info;
			this.ntfSystemInfo.BalloonTipText = "Hệ thống quản lý phòng khám";
			this.ntfSystemInfo.BalloonTipTitle = "Hệ thống quản lý phòng khám";
			this.ntfSystemInfo.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("ntfSystemInfo.Icon");
			this.ntfSystemInfo.Text = "Hệ thống quản lý bệnh viện";
			this.ntfSystemInfo.DoubleClick += new global::System.EventHandler(this.ntfSystemInfo_DoubleClick);
			this.SystemLogin.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("SystemLogin.ImageStream");
			this.SystemLogin.TransparentColor = global::System.Drawing.Color.Transparent;
			this.SystemLogin.Images.SetKeyName(0, "USER-ADD.PNG");
			this.SystemLogin.Images.SetKeyName(1, "user-remove.png");
			this.SystemLogin.Images.SetKeyName(2, "USERS.PNG");
			this.SystemLogin.Images.SetKeyName(3, "OPEN2.PNG");
			this.SystemLogin.Images.SetKeyName(4, "REDO.PNG");
			this.pnlHeader.BackColor = global::System.Drawing.Color.SteelBlue;
			this.pnlHeader.Controls.Add(this.label1);
			this.pnlHeader.Controls.Add(this.flowLayoutPanel1);
			this.pnlHeader.Controls.Add(this.panel1);
			this.pnlHeader.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new global::System.Drawing.Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new global::System.Drawing.Size(1008, 45);
			this.pnlHeader.TabIndex = 8;
			this.toolTip1.SetToolTip(this.pnlHeader, "Nhấn F12 để ẩn(hiện) tiêu đề");
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.White;
			this.label1.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Location = new global::System.Drawing.Point(57, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(361, 45);
			this.label1.TabIndex = 10;
			this.label1.Text = "HỆ THỐNG QUẢN LÝ THÔNG TIN BỆNH VIỆN - VMS HIS";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.toolTip1.SetToolTip(this.label1, "Nhấn F12 để ẩn(hiện) tiêu đề");
			this.flowLayoutPanel1.Controls.Add(this.cmdClose);
			this.flowLayoutPanel1.Controls.Add(this.cmdHelp);
			this.flowLayoutPanel1.Controls.Add(this.cmdLoadSysparams);
			this.flowLayoutPanel1.Controls.Add(this.cmdChangePWD);
			this.flowLayoutPanel1.Controls.Add(this.cmdrelogin);
			this.flowLayoutPanel1.Controls.Add(this.cmdMainPanel);
			this.flowLayoutPanel1.Controls.Add(this.lblupdateVersion);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(418, 0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(590, 45);
			this.flowLayoutPanel1.TabIndex = 9;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdClose.Location = new global::System.Drawing.Point(543, 3);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdClose.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdClose.Size = new global::System.Drawing.Size(44, 35);
			this.cmdClose.TabIndex = 374;
			this.toolTip1.SetToolTip(this.cmdClose, "Thoát khỏi chương trình");
			this.cmdClose.Visible = false;
			this.cmdClose.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdHelp.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdHelp.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHelp.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHelp.Image");
			this.cmdHelp.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdHelp.Location = new global::System.Drawing.Point(493, 3);
			this.cmdHelp.Name = "cmdHelp";
			this.cmdHelp.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdHelp.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdHelp.Size = new global::System.Drawing.Size(44, 35);
			this.cmdHelp.TabIndex = 373;
			this.toolTip1.SetToolTip(this.cmdHelp, "Trợ giúp");
			this.cmdHelp.Visible = false;
			this.cmdHelp.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdLoadSysparams.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdLoadSysparams.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLoadSysparams.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLoadSysparams.Image");
			this.cmdLoadSysparams.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdLoadSysparams.Location = new global::System.Drawing.Point(374, 3);
			this.cmdLoadSysparams.Name = "cmdLoadSysparams";
			this.cmdLoadSysparams.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLoadSysparams.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdLoadSysparams.Size = new global::System.Drawing.Size(113, 35);
			this.cmdLoadSysparams.TabIndex = 372;
			this.cmdLoadSysparams.Text = "Settings";
			this.toolTip1.SetToolTip(this.cmdLoadSysparams, "Cấu hình ứng dụng, nạp lại biến hệ thống,...");
			this.cmdLoadSysparams.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdChangePWD.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChangePWD.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.cmdChangePWD.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdChangePWD.ForeColor = global::System.Drawing.Color.White;
			this.cmdChangePWD.Location = new global::System.Drawing.Point(255, 3);
			this.cmdChangePWD.Name = "cmdChangePWD";
			this.cmdChangePWD.Size = new global::System.Drawing.Size(113, 35);
			this.cmdChangePWD.TabIndex = 1;
			this.cmdChangePWD.Text = "Đổi mật khẩu";
			this.cmdChangePWD.UseVisualStyleBackColor = true;
			this.cmdChangePWD.Click += new global::System.EventHandler(this.cmdChangePWD_Click);
			this.cmdrelogin.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdrelogin.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.cmdrelogin.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdrelogin.ForeColor = global::System.Drawing.Color.White;
			this.cmdrelogin.Location = new global::System.Drawing.Point(136, 3);
			this.cmdrelogin.Name = "cmdrelogin";
			this.cmdrelogin.Size = new global::System.Drawing.Size(113, 35);
			this.cmdrelogin.TabIndex = 8;
			this.cmdrelogin.Text = "Đăng nhập lại";
			this.cmdrelogin.UseVisualStyleBackColor = true;
			this.cmdrelogin.Click += new global::System.EventHandler(this.cmdrelogin_Click);
			this.cmdMainPanel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdMainPanel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.cmdMainPanel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdMainPanel.ForeColor = global::System.Drawing.Color.White;
			this.cmdMainPanel.Location = new global::System.Drawing.Point(5, 3);
			this.cmdMainPanel.Name = "cmdMainPanel";
			this.cmdMainPanel.Size = new global::System.Drawing.Size(125, 35);
			this.cmdMainPanel.TabIndex = 7;
			this.cmdMainPanel.Text = "Bảng điều khiển";
			this.cmdMainPanel.UseVisualStyleBackColor = true;
			this.cmdMainPanel.Visible = false;
			this.lblupdateVersion.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblupdateVersion.BackColor = global::System.Drawing.Color.LightBlue;
			this.lblupdateVersion.LinkColor = global::System.Drawing.Color.Blue;
			this.lblupdateVersion.Location = new global::System.Drawing.Point(577, 41);
			this.lblupdateVersion.Name = "lblupdateVersion";
			this.lblupdateVersion.Size = new global::System.Drawing.Size(10, 21);
			this.lblupdateVersion.TabIndex = 555;
			this.lblupdateVersion.TabStop = true;
			this.lblupdateVersion.Text = "Cập nhật phiên bản";
			this.lblupdateVersion.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblupdateVersion.Visible = false;
			this.lblupdateVersion.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblupdateVersion_LinkClicked);
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel1.BackgroundImage");
			this.panel1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel1.ContextMenuStrip = this.contextMenuStrip1;
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(57, 45);
			this.panel1.TabIndex = 4;
			this.toolTip1.SetToolTip(this.panel1, "Nhấn F12 để ẩn(hiện) tiêu đề");
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnureLoad
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(359, 26);
			this.mnureLoad.Name = "mnureLoad";
			this.mnureLoad.Size = new global::System.Drawing.Size(358, 22);
			this.mnureLoad.Text = "Nạp lại thông tin đơn vị làm việc và tham số hệ thống";
			this.v.AllowAutoHideAnimation = false;
			this.v.AllowPanelDrag = false;
			this.v.AllowPanelDrop = false;
			this.v.BackColorSplitter = global::System.Drawing.Color.Navy;
			this.v.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><AutoHidePanelToolTip>Tự động ẩn</AutoHidePanelToolTip><CloseMdiToolTip>Đóng Form hiện tại</CloseMdiToolTip></LocalizableData>";
			this.v.ContainerControl = this;
			this.v.DefaultPanelSettings.ActiveCaptionFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.v.DefaultPanelSettings.ActiveCaptionFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.v.DefaultPanelSettings.ActiveCaptionFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.v.DefaultPanelSettings.ActiveCaptionMode = global::Janus.Windows.UI.Dock.ActiveCaptionMode.ContainerCaptionFocus;
			this.v.DefaultPanelSettings.CaptionFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.v.DefaultPanelSettings.CaptionFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.v.DefaultPanelSettings.CloseButtonImage = (global::System.Drawing.Image)componentResourceManager.GetObject("v.DefaultPanelSettings.CloseButtonImage");
			this.v.DefaultPanelSettings.TabDisplay = global::Janus.Windows.UI.Dock.TabDisplayMode.ImageAndTextOnSelected;
			this.v.DefaultPanelSettings.TabStateStyles.PressedFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.v.DefaultPanelSettings.TabStateStyles.PressedFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.v.ImageList = this.imageList1;
			this.v.LargeImageList = this.imageList1;
			this.v.SplitterSize = 2;
			this.v.TabbedMdi = true;
			this.v.TabbedMdiSettings.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.VS2005;
			this.v.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.pMain.Id = new global::System.Guid("9b8ad153-3e99-4f09-a06e-6d569af67e03");
			this.pMain.StaticGroup = true;
			this.v.Panels.Add(this.pMain);
			this.v.BeginPanelInfo();
			this.v.AddDockPanelInfo(new global::System.Guid("9b8ad153-3e99-4f09-a06e-6d569af67e03"), global::Janus.Windows.UI.Dock.PanelGroupStyle.OutlookNavigator, global::Janus.Windows.UI.Dock.PanelDockStyle.Left, true, new global::System.Drawing.Size(268, 494), true);
			this.v.AddFloatingPanelInfo(new global::System.Guid("9b8ad153-3e99-4f09-a06e-6d569af67e03"), global::Janus.Windows.UI.Dock.PanelGroupStyle.OutlookNavigator, true, new global::System.Drawing.Point(-1, -1), new global::System.Drawing.Size(-1, -1), false);
			this.v.EndPanelInfo();
			this.pMain.AutoHide = true;
			this.pMain.CloseButtonVisible = global::Janus.Windows.UI.InheritableBoolean.False;
			this.pMain.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pMain.GroupStyle = global::Janus.Windows.UI.Dock.PanelGroupStyle.OutlookNavigator;
			this.pMain.Location = new global::System.Drawing.Point(3, 41);
			this.pMain.Name = "pMain";
			this.pMain.Size = new global::System.Drawing.Size(268, 494);
			this.pMain.TabIndex = 4;
			this.pMain.TabStop = false;
			this.pMain.Text = "Phân hệ";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.ctxCustom.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuSettings
			});
			this.ctxCustom.Name = "ctxCustom";
			this.ctxCustom.Size = new global::System.Drawing.Size(265, 26);
			this.mnuSettings.Name = "mnuSettings";
			this.mnuSettings.Size = new global::System.Drawing.Size(264, 22);
			this.mnuSettings.Text = "Cấu hình cho chức năng được chọn";
			this.menuStrip.BackColor = global::System.Drawing.SystemColors.GradientInactiveCaption;
			this.menuStrip.Location = new global::System.Drawing.Point(0, 45);
			this.menuStrip.Name = "menuStrip";
			this.menuStrip.Padding = new global::System.Windows.Forms.Padding(7, 2, 0, 2);
			this.menuStrip.Size = new global::System.Drawing.Size(1008, 24);
			this.menuStrip.TabIndex = 11;
			this.menuStrip.Text = "menuStrip1";
			this.timer1.Enabled = true;
			this.timer1.Interval = 1000;
			this.timer1.Tick += new global::System.EventHandler(this.timer1_Tick);
			this.statusStrip1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 707);
			this.statusStrip1.Name = "statusStrip1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "lblHospital";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Bệnh viện:";
			uistatusBarPanel.Width = 72;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "lblDepartment";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Khoa-phòng:";
			uistatusBarPanel2.Width = 86;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "lblUser";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Người dùng: ";
			uistatusBarPanel3.Width = 87;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "lblIP";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "IP:";
			uistatusBarPanel4.Width = 29;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "lblTime";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Time";
			uistatusBarPanel5.Width = 43;
			uistatusBarPanel6.Alignment = global::System.Windows.Forms.HorizontalAlignment.Right;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.Key = "lblCopyright";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "COPYRIGHT © Công ty cổ phần CNTT VMS Việt Nam";
			uistatusBarPanel6.Width = 544;
			uistatusBarPanel7.Alignment = global::System.Windows.Forms.HorizontalAlignment.Right;
			uistatusBarPanel7.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel7.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel7.Key = "lblUpdateVersion";
			uistatusBarPanel7.ProgressBarValue = 0;
			uistatusBarPanel7.Text = "SĐT: 0977994312";
			uistatusBarPanel7.Width = 114;
			this.statusStrip1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6,
				uistatusBarPanel7
			});
			this.statusStrip1.Size = new global::System.Drawing.Size(1008, 23);
			this.statusStrip1.TabIndex = 553;
			this.statusStrip1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.AutoSize = true;
			this.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.menuStrip);
			base.Controls.Add(this.pnlHeader);
			this.DoubleBuffered = true;
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.IsMdiContainer = true;
			base.KeyPreview = true;
			base.MainMenuStrip = this.menuStrip;
			base.Name = "frm_MainForm_new";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Hệ thống Quản lý thông tin Bệnh viện - VMS HIS";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.frm_MainForm_new_FormClosing);
			base.Load += new global::System.EventHandler(this.frm_MainForm_new_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pMainConent).EndInit();
			this.pnlHeader.ResumeLayout(false);
			this.flowLayoutPanel1.ResumeLayout(false);
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.v).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pMain).EndInit();
			this.ctxCustom.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000035 RID: 53
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000036 RID: 54
		private global::Janus.Windows.UI.Dock.UIPanelGroup pMainConent;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.TreeView treeView;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.TreeView treeView1;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.ImageList imageList;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x0400003B RID: 59
		public global::System.Windows.Forms.NotifyIcon ntfSystemInfo;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.ImageList SystemLogin;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.Panel pnlHeader;

		// Token: 0x0400003E RID: 62
		private global::Janus.Windows.UI.Dock.UIPanelManager v;

		// Token: 0x0400003F RID: 63
		private global::Janus.Windows.UI.Dock.UIPanelGroup pMain;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.Button cmdChangePWD;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.Button cmdMainPanel;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.Button cmdrelogin;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.ContextMenuStrip ctxCustom;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.ToolStripMenuItem mnuSettings;

		// Token: 0x04000048 RID: 72
		private global::Janus.Windows.EditControls.UIButton cmdLoadSysparams;

		// Token: 0x04000049 RID: 73
		private global::Janus.Windows.EditControls.UIButton cmdHelp;

		// Token: 0x0400004A RID: 74
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.MenuStrip menuStrip;

		// Token: 0x0400004C RID: 76
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.ToolStripMenuItem mnureLoad;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.Timer timer1;

		// Token: 0x04000050 RID: 80
		private global::Janus.Windows.UI.StatusBar.UIStatusBar statusStrip1;

		// Token: 0x04000051 RID: 81
		private global::System.Windows.Forms.LinkLabel lblupdateVersion;
	}
}
