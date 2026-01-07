namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E2 RID: 226
	public partial class frm_dmuc_buonggiuong : global::System.Windows.Forms.Form
	{
		// Token: 0x060014F7 RID: 5367 RVA: 0x00297EC8 File Offset: 0x002960C8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x00297F00 File Offset: 0x00296100
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_dmuc_buonggiuong));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.tabBuonGiuong = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPagePhong = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdRoom = new global::Janus.Windows.GridEX.GridEX();
			this.toolStrip = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoi = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSua = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdXoa = new global::System.Windows.Forms.ToolStripButton();
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.tabPageGiuong = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdBed = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtBed_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtBedCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cboPhongNoiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboKhoaNoiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdSearchGiuong = new global::Janus.Windows.EditControls.UIButton();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemGiuong = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSuaGiuong = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdXoaGiuong = new global::System.Windows.Forms.ToolStripButton();
			this.cmdThoatGiuong = new global::System.Windows.Forms.ToolStripButton();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			((global::System.ComponentModel.ISupportInitialize)this.tabBuonGiuong).BeginInit();
			this.tabBuonGiuong.SuspendLayout();
			this.tabPagePhong.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdRoom).BeginInit();
			this.toolStrip.SuspendLayout();
			this.tabPageGiuong.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdBed).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.tabBuonGiuong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabBuonGiuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabBuonGiuong.Location = new global::System.Drawing.Point(0, 0);
			this.tabBuonGiuong.Name = "tabBuonGiuong";
			this.tabBuonGiuong.Size = new global::System.Drawing.Size(1008, 707);
			this.tabBuonGiuong.TabIndex = 0;
			this.tabBuonGiuong.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPagePhong,
				this.tabPageGiuong
			});
			this.tabPagePhong.Controls.Add(this.uiGroupBox1);
			this.tabPagePhong.Controls.Add(this.toolStrip);
			this.tabPagePhong.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePhong.Name = "tabPagePhong";
			this.tabPagePhong.Size = new global::System.Drawing.Size(1004, 681);
			this.tabPagePhong.TabStop = true;
			this.tabPagePhong.Text = "Thông tin phòng nội trú";
			this.uiGroupBox1.Controls.Add(this.grdRoom);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1004, 642);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Danh sách buồng nội trú";
			this.grdRoom.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin phòng bệnh</FilterRowInfoText></LocalizableData>";
			this.grdRoom.ColumnAutoResize = true;
			this.grdRoom.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdRoom_DesignTimeLayout.LayoutString");
			this.grdRoom.DesignTimeLayout = gridEXLayout;
			this.grdRoom.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdRoom.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdRoom.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdRoom.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdRoom.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdRoom.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdRoom.GroupByBoxVisible = false;
			this.grdRoom.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdRoom.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Red;
			this.grdRoom.GroupRowVisualStyle = global::Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
			this.grdRoom.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdRoom.Location = new global::System.Drawing.Point(3, 18);
			this.grdRoom.Name = "grdRoom";
			this.grdRoom.RecordNavigator = true;
			this.grdRoom.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdRoom.Size = new global::System.Drawing.Size(998, 621);
			this.grdRoom.TabIndex = 1;
			this.grdRoom.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdRoom.SelectionChanged += new global::System.EventHandler(this.grdRoom_SelectionChanged);
			this.grdRoom.ApplyingFilter += new global::System.ComponentModel.CancelEventHandler(this.grdRoom_ApplyingFilter);
			this.toolStrip.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoi,
				this.toolStripSeparator1,
				this.cmdSua,
				this.toolStripSeparator2,
				this.cmdXoa,
				this.cmdThoat
			});
			this.toolStrip.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip.Name = "toolStrip";
			this.toolStrip.Size = new global::System.Drawing.Size(1004, 39);
			this.toolStrip.TabIndex = 4;
			this.toolStrip.Text = "toolStrip1";
			this.cmdThemMoi.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdThemMoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoi.Image");
			this.cmdThemMoi.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoi.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoi.Name = "cmdThemMoi";
			this.cmdThemMoi.Size = new global::System.Drawing.Size(114, 36);
			this.cmdThemMoi.Text = "Thêm buồng";
			this.cmdThemMoi.Click += new global::System.EventHandler(this.cmdThemMoi_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdSua.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdSua.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSua.Image");
			this.cmdSua.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSua.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSua.Name = "cmdSua";
			this.cmdSua.Size = new global::System.Drawing.Size(103, 36);
			this.cmdSua.Text = "Sửa buồng";
			this.cmdSua.Click += new global::System.EventHandler(this.cmdSua_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdXoa.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdXoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoa.Image");
			this.cmdXoa.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoa.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoa.Name = "cmdXoa";
			this.cmdXoa.Size = new global::System.Drawing.Size(102, 36);
			this.cmdXoa.Text = "Xóa buồng";
			this.cmdXoa.Click += new global::System.EventHandler(this.cmdXoa_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThoat.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(99, 36);
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.tabPageGiuong.Controls.Add(this.uiGroupBox2);
			this.tabPageGiuong.Controls.Add(this.uiGroupBox3);
			this.tabPageGiuong.Controls.Add(this.toolStrip1);
			this.tabPageGiuong.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageGiuong.Name = "tabPageGiuong";
			this.tabPageGiuong.Size = new global::System.Drawing.Size(1004, 681);
			this.tabPageGiuong.TabStop = true;
			this.tabPageGiuong.Text = "Thông tin giường nội trú";
			this.uiGroupBox2.Controls.Add(this.grdBed);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 114);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1004, 567);
			this.uiGroupBox2.TabIndex = 7;
			this.uiGroupBox2.Text = "Danh sách giường nội trú";
			this.grdBed.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin giường</FilterRowInfoText></LocalizableData>";
			this.grdBed.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdBed_DesignTimeLayout.LayoutString");
			this.grdBed.DesignTimeLayout = gridEXLayout2;
			this.grdBed.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdBed.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdBed.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdBed.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdBed.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdBed.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdBed.GroupByBoxVisible = false;
			this.grdBed.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdBed.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Red;
			this.grdBed.GroupRowVisualStyle = global::Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
			this.grdBed.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdBed.Location = new global::System.Drawing.Point(3, 18);
			this.grdBed.Name = "grdBed";
			this.grdBed.RecordNavigator = true;
			this.grdBed.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdBed.Size = new global::System.Drawing.Size(998, 546);
			this.grdBed.TabIndex = 0;
			this.grdBed.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdBed.SelectionChanged += new global::System.EventHandler(this.grdBed_SelectionChanged);
			this.grdBed.ApplyingFilter += new global::System.ComponentModel.CancelEventHandler(this.grdBed_ApplyingFilter);
			this.uiGroupBox3.Controls.Add(this.label4);
			this.uiGroupBox3.Controls.Add(this.txtBed_Name);
			this.uiGroupBox3.Controls.Add(this.label3);
			this.uiGroupBox3.Controls.Add(this.txtBedCode);
			this.uiGroupBox3.Controls.Add(this.label2);
			this.uiGroupBox3.Controls.Add(this.cboPhongNoiTru);
			this.uiGroupBox3.Controls.Add(this.label1);
			this.uiGroupBox3.Controls.Add(this.cboKhoaNoiTru);
			this.uiGroupBox3.Controls.Add(this.cmdSearchGiuong);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(1004, 75);
			this.uiGroupBox3.TabIndex = 8;
			this.uiGroupBox3.Text = "Tìm kiếm thông tin ";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(209, 55);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(71, 15);
			this.label4.TabIndex = 8;
			this.label4.Text = "Tên giường";
			this.txtBed_Name.Location = new global::System.Drawing.Point(303, 51);
			this.txtBed_Name.Name = "txtBed_Name";
			this.txtBed_Name.Size = new global::System.Drawing.Size(385, 21);
			this.txtBed_Name.TabIndex = 7;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(6, 55);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(66, 15);
			this.label3.TabIndex = 6;
			this.label3.Text = "Mã giường";
			this.txtBedCode.Location = new global::System.Drawing.Point(89, 51);
			this.txtBedCode.Name = "txtBedCode";
			this.txtBedCode.Size = new global::System.Drawing.Size(100, 21);
			this.txtBedCode.TabIndex = 5;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(339, 30);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(80, 15);
			this.label2.TabIndex = 4;
			this.label2.Text = "Buồng nội trú";
			this.cboPhongNoiTru.Location = new global::System.Drawing.Point(447, 25);
			this.cboPhongNoiTru.Name = "cboPhongNoiTru";
			this.cboPhongNoiTru.Size = new global::System.Drawing.Size(241, 21);
			this.cboPhongNoiTru.TabIndex = 3;
			this.cboPhongNoiTru.Text = "uiComboBox1";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(10, 26);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(73, 15);
			this.label1.TabIndex = 2;
			this.label1.Text = "Khoa nội trú";
			this.cboKhoaNoiTru.Location = new global::System.Drawing.Point(89, 25);
			this.cboKhoaNoiTru.Name = "cboKhoaNoiTru";
			this.cboKhoaNoiTru.Size = new global::System.Drawing.Size(233, 21);
			this.cboKhoaNoiTru.TabIndex = 1;
			this.cboKhoaNoiTru.Text = "uiComboBox1";
			this.cboKhoaNoiTru.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoaNoiTru_SelectedIndexChanged);
			this.cmdSearchGiuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearchGiuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearchGiuong.Location = new global::System.Drawing.Point(889, 19);
			this.cmdSearchGiuong.Name = "cmdSearchGiuong";
			this.cmdSearchGiuong.Size = new global::System.Drawing.Size(109, 49);
			this.cmdSearchGiuong.TabIndex = 0;
			this.cmdSearchGiuong.Text = "Tìm kiếm";
			this.cmdSearchGiuong.Click += new global::System.EventHandler(this.cmdSearchGiuong_Click);
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemGiuong,
				this.toolStripSeparator3,
				this.cmdSuaGiuong,
				this.toolStripSeparator4,
				this.cmdXoaGiuong,
				this.cmdThoatGiuong
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1004, 39);
			this.toolStrip1.TabIndex = 5;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemGiuong.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdThemGiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemGiuong.Image");
			this.cmdThemGiuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemGiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemGiuong.Name = "cmdThemGiuong";
			this.cmdThemGiuong.Size = new global::System.Drawing.Size(117, 36);
			this.cmdThemGiuong.Text = "Thêm giường";
			this.cmdThemGiuong.Click += new global::System.EventHandler(this.cmdThemGiuong_Click);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(6, 39);
			this.cmdSuaGiuong.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdSuaGiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSuaGiuong.Image");
			this.cmdSuaGiuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSuaGiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSuaGiuong.Name = "cmdSuaGiuong";
			this.cmdSuaGiuong.Size = new global::System.Drawing.Size(106, 36);
			this.cmdSuaGiuong.Text = "Sửa giường";
			this.cmdSuaGiuong.Click += new global::System.EventHandler(this.cmdSuaGiuong_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdXoaGiuong.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdXoaGiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaGiuong.Image");
			this.cmdXoaGiuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaGiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaGiuong.Name = "cmdXoaGiuong";
			this.cmdXoaGiuong.Size = new global::System.Drawing.Size(105, 36);
			this.cmdXoaGiuong.Text = "Xóa giường";
			this.cmdXoaGiuong.Click += new global::System.EventHandler(this.cmdXoaGiuong_Click);
			this.cmdThoatGiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoatGiuong.Image");
			this.cmdThoatGiuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThoatGiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThoatGiuong.Name = "cmdThoatGiuong";
			this.cmdThoatGiuong.Size = new global::System.Drawing.Size(99, 36);
			this.cmdThoatGiuong.Text = "Thoát(Esc)";
			this.cmdThoatGiuong.Click += new global::System.EventHandler(this.cmdThoatGiuong_Click);
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 707);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N:Thêm mới";
			uistatusBarPanel.Width = 108;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+E:Sửa thông tin ";
			uistatusBarPanel2.Width = 126;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D:Xóa thông tin chọn";
			uistatusBarPanel3.Width = 154;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F9: Lấy lại dữ liệu";
			uistatusBarPanel4.Width = 110;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc:Thoát";
			uistatusBarPanel5.Width = 69;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1008, 23);
			this.uiStatusBar1.TabIndex = 5;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.tabBuonGiuong);
			base.Controls.Add(this.uiStatusBar1);
			base.KeyPreview = true;
			base.Name = "frm_dmuc_buonggiuong";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin buồng giường";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_buonggiuong_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_buonggiuong_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.tabBuonGiuong).EndInit();
			this.tabBuonGiuong.ResumeLayout(false);
			this.tabPagePhong.ResumeLayout(false);
			this.tabPagePhong.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdRoom).EndInit();
			this.toolStrip.ResumeLayout(false);
			this.toolStrip.PerformLayout();
			this.tabPageGiuong.ResumeLayout(false);
			this.tabPageGiuong.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdBed).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.uiGroupBox3.PerformLayout();
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04002395 RID: 9109
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002396 RID: 9110
		private global::Janus.Windows.UI.Tab.UITab tabBuonGiuong;

		// Token: 0x04002397 RID: 9111
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePhong;

		// Token: 0x04002398 RID: 9112
		private global::Janus.Windows.UI.Tab.UITabPage tabPageGiuong;

		// Token: 0x04002399 RID: 9113
		private global::System.Windows.Forms.ToolStrip toolStrip;

		// Token: 0x0400239A RID: 9114
		private global::System.Windows.Forms.ToolStripButton cmdThemMoi;

		// Token: 0x0400239B RID: 9115
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400239C RID: 9116
		private global::System.Windows.Forms.ToolStripButton cmdSua;

		// Token: 0x0400239D RID: 9117
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x0400239E RID: 9118
		private global::System.Windows.Forms.ToolStripButton cmdXoa;

		// Token: 0x0400239F RID: 9119
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x040023A0 RID: 9120
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040023A1 RID: 9121
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040023A2 RID: 9122
		private global::Janus.Windows.GridEX.GridEX grdBed;

		// Token: 0x040023A3 RID: 9123
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x040023A4 RID: 9124
		private global::System.Windows.Forms.ToolStripButton cmdThemGiuong;

		// Token: 0x040023A5 RID: 9125
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x040023A6 RID: 9126
		private global::System.Windows.Forms.ToolStripButton cmdSuaGiuong;

		// Token: 0x040023A7 RID: 9127
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x040023A8 RID: 9128
		private global::System.Windows.Forms.ToolStripButton cmdXoaGiuong;

		// Token: 0x040023A9 RID: 9129
		private global::System.Windows.Forms.ToolStripButton cmdThoatGiuong;

		// Token: 0x040023AA RID: 9130
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040023AB RID: 9131
		private global::Janus.Windows.GridEX.GridEX grdRoom;

		// Token: 0x040023AC RID: 9132
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x040023AD RID: 9133
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040023AE RID: 9134
		private global::Janus.Windows.EditControls.UIComboBox cboPhongNoiTru;

		// Token: 0x040023AF RID: 9135
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040023B0 RID: 9136
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaNoiTru;

		// Token: 0x040023B1 RID: 9137
		private global::Janus.Windows.EditControls.UIButton cmdSearchGiuong;

		// Token: 0x040023B2 RID: 9138
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040023B3 RID: 9139
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBedCode;

		// Token: 0x040023B4 RID: 9140
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040023B5 RID: 9141
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBed_Name;
	}
}
