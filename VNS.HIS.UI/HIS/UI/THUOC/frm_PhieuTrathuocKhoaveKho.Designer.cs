namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A0 RID: 160
	public partial class frm_PhieuTrathuocKhoaveKho : global::System.Windows.Forms.Form
	{
		// Token: 0x06000C82 RID: 3202 RVA: 0x0018C8EC File Offset: 0x0018AAEC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0018C924 File Offset: 0x0018AB24
		private void InitializeComponent()
		{
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuTrathuocKhoaveKho));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemPhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdUpdatePhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXoaPhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdNhapKho = new global::System.Windows.Forms.ToolStripButton();
			this.cmdHuychuyenkho = new global::System.Windows.Forms.ToolStripButton();
			this.cmdInPhieuNhapKho = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboKhoaLinh = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKhoTra = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKhoNhan = new global::Janus.Windows.EditControls.UIComboBox();
			this.radChuaNhapKho = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDaNhap = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radTatCa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cboNhanVien = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.dtToDate = new global::System.Windows.Forms.DateTimePicker();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtFromdate = new global::System.Windows.Forms.DateTimePicker();
			this.txtSoPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuNhapChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.toolStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuNhapChiTiet).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 606);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: Thêm phiếu";
			uistatusBarPanel.Width = 121;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+U: Sửa phiếu";
			uistatusBarPanel2.Width = 111;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D:Xóa phiếu";
			uistatusBarPanel3.Width = 108;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc: Thoát";
			uistatusBarPanel4.Width = 72;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel5.FormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			uistatusBarPanel5.Key = "MSG";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Thông báo:";
			uistatusBarPanel5.Width = 87;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1016, 23);
			this.uiStatusBar2.TabIndex = 4;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Font = new global::System.Drawing.Font("Segoe UI", 9f);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemPhieuNhap,
				this.cmdUpdatePhieuNhap,
				this.cmdXoaPhieuNhap,
				this.cmdNhapKho,
				this.cmdHuychuyenkho,
				this.cmdInPhieuNhapKho,
				this.cmdExit
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1016, 39);
			this.toolStrip1.TabIndex = 5;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(107, 36);
			this.cmdThemPhieuNhap.Text = "Thêm phiếu";
			this.cmdThemPhieuNhap.Click += new global::System.EventHandler(this.cmdThemPhieuNhap_Click);
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(98, 36);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu ";
			this.cmdUpdatePhieuNhap.Click += new global::System.EventHandler(this.cmdUpdatePhieuNhap_Click);
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(96, 36);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdXoaPhieuNhap.Click += new global::System.EventHandler(this.cmdXoaPhieuNhap_Click);
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(92, 36);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdNhapKho.Click += new global::System.EventHandler(this.cmdNhapKho_Click);
			this.cmdHuychuyenkho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkho.Image");
			this.cmdHuychuyenkho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuychuyenkho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkho.Name = "cmdHuychuyenkho";
			this.cmdHuychuyenkho.Size = new global::System.Drawing.Size(115, 36);
			this.cmdHuychuyenkho.Text = "Hủy xác nhận";
			this.cmdHuychuyenkho.Click += new global::System.EventHandler(this.cmdHuychuyenkho_Click);
			this.cmdInPhieuNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhapKho.Image");
			this.cmdInPhieuNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInPhieuNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInPhieuNhapKho.Name = "cmdInPhieuNhapKho";
			this.cmdInPhieuNhapKho.Size = new global::System.Drawing.Size(109, 36);
			this.cmdInPhieuNhapKho.Text = "In phiếu (F4)";
			this.cmdInPhieuNhapKho.Click += new global::System.EventHandler(this.cmdInPhieuNhapKho_Click);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(99, 36);
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboKhoaLinh);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboKhoTra);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKhoNhan);
			this.uiGroupBox1.Controls.Add(this.radChuaNhapKho);
			this.uiGroupBox1.Controls.Add(this.radDaNhap);
			this.uiGroupBox1.Controls.Add(this.radTatCa);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.cboNhanVien);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
			this.uiGroupBox1.Controls.Add(this.txtSoPhieu);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1016, 99);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Tìm kiếm thông tin ";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(242, 48);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(53, 15);
			this.label5.TabIndex = 16;
			this.label5.Text = "Khoa trả";
			this.cboKhoaLinh.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoaLinh.Location = new global::System.Drawing.Point(308, 45);
			this.cboKhoaLinh.MaxDropDownItems = 15;
			this.cboKhoaLinh.Name = "cboKhoaLinh";
			this.cboKhoaLinh.Size = new global::System.Drawing.Size(152, 21);
			this.cboKhoaLinh.TabIndex = 15;
			this.cboKhoaLinh.Text = "Khoa KCB";
			this.cboKhoaLinh.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoaLinh_SelectedIndexChanged);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(475, 48);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(54, 15);
			this.label4.TabIndex = 14;
			this.label4.Text = "Tủ thuốc";
			this.cboKhoTra.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoTra.Location = new global::System.Drawing.Point(536, 46);
			this.cboKhoTra.MaxDropDownItems = 15;
			this.cboKhoTra.Name = "cboKhoTra";
			this.cboKhoTra.Size = new global::System.Drawing.Size(188, 21);
			this.cboKhoTra.TabIndex = 13;
			this.cboKhoTra.Text = "Kho thuốc";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(8, 49);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(60, 15);
			this.label3.TabIndex = 12;
			this.label3.Text = "Kho nhận";
			this.cboKhoNhan.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoNhan.Location = new global::System.Drawing.Point(80, 45);
			this.cboKhoNhan.MaxDropDownItems = 15;
			this.cboKhoNhan.Name = "cboKhoNhan";
			this.cboKhoNhan.Size = new global::System.Drawing.Size(153, 21);
			this.cboKhoNhan.TabIndex = 11;
			this.cboKhoNhan.Text = "Kho thuốc";
			this.radChuaNhapKho.Location = new global::System.Drawing.Point(616, 70);
			this.radChuaNhapKho.Name = "radChuaNhapKho";
			this.radChuaNhapKho.Size = new global::System.Drawing.Size(108, 23);
			this.radChuaNhapKho.TabIndex = 10;
			this.radChuaNhapKho.Text = "Chưa cấp phát";
			this.radDaNhap.Location = new global::System.Drawing.Point(506, 71);
			this.radDaNhap.Name = "radDaNhap";
			this.radDaNhap.Size = new global::System.Drawing.Size(104, 23);
			this.radDaNhap.TabIndex = 9;
			this.radDaNhap.Text = "Đã cấp phát";
			this.radTatCa.Checked = true;
			this.radTatCa.Location = new global::System.Drawing.Point(418, 70);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(76, 23);
			this.radTatCa.TabIndex = 8;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(240, 22);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(62, 15);
			this.label2.TabIndex = 7;
			this.label2.Text = "Nhân viên";
			this.cboNhanVien.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboNhanVien.Location = new global::System.Drawing.Point(308, 20);
			this.cboNhanVien.MaxDropDownItems = 15;
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(416, 21);
			this.cboNhanVien.TabIndex = 6;
			this.cboNhanVien.Text = "Nhân viên";
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(827, 20);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(181, 49);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtToDate.Location = new global::System.Drawing.Point(239, 71);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.Size = new global::System.Drawing.Size(156, 21);
			this.dtToDate.TabIndex = 4;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(7, 69);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(68, 23);
			this.chkByDate.TabIndex = 3;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.dtFromdate.CustomFormat = "dd/MM/yyyy";
			this.dtFromdate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtFromdate.Location = new global::System.Drawing.Point(81, 71);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.Size = new global::System.Drawing.Size(152, 21);
			this.dtFromdate.TabIndex = 2;
			this.txtSoPhieu.BackColor = global::System.Drawing.Color.White;
			this.txtSoPhieu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhieu.Location = new global::System.Drawing.Point(80, 19);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(152, 21);
			this.txtSoPhieu.TabIndex = 1;
			this.txtSoPhieu.TextChanged += new global::System.EventHandler(this.txtSoPhieu_TextChanged);
			this.txtSoPhieu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(8, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(56, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "Số phiếu";
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 138);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1016, 468);
			this.splitContainer1.SplitterDistance = 554;
			this.splitContainer1.TabIndex = 7;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(552, 466);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin phiếu xuất thuốc tủ trực";
			this.grdList.AlternatingColors = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin phiếu nhập khoa</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(546, 446);
			this.grdList.TabIndex = 3;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(456, 466);
			this.uiGroupBox4.TabIndex = 2;
			this.uiGroupBox4.Text = "Chi tiết phiếu";
			this.grdPhieuNhapChiTiet.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuNhapChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuNhapChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuNhapChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuNhapChiTiet.DynamicFiltering = true;
			this.grdPhieuNhapChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuNhapChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuNhapChiTiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPhieuNhapChiTiet.GroupByBoxVisible = false;
			this.grdPhieuNhapChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuNhapChiTiet.Location = new global::System.Drawing.Point(3, 17);
			this.grdPhieuNhapChiTiet.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdPhieuNhapChiTiet.Name = "grdPhieuNhapChiTiet";
			this.grdPhieuNhapChiTiet.RecordNavigator = true;
			this.grdPhieuNhapChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(450, 446);
			this.grdPhieuNhapChiTiet.TabIndex = 3;
			this.grdPhieuNhapChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuNhapChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.Location = new global::System.Drawing.Point(986, 607);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(30, 22);
			this.cmdConfig.TabIndex = 463;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1016, 629);
			base.Controls.Add(this.cmdConfig);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.uiStatusBar2);
			base.KeyPreview = true;
			base.Name = "frm_PhieuTrathuocKhoaveKho";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cấp phát thuốc tổng hợp";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieuCapphatThuocTonghop_Load);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuNhapChiTiet).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001589 RID: 5513
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400158A RID: 5514
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400158B RID: 5515
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400158C RID: 5516
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x0400158D RID: 5517
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x0400158E RID: 5518
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x0400158F RID: 5519
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x04001590 RID: 5520
		private global::System.Windows.Forms.ToolStripButton cmdInPhieuNhapKho;

		// Token: 0x04001591 RID: 5521
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001592 RID: 5522
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001593 RID: 5523
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001594 RID: 5524
		private global::Janus.Windows.EditControls.UIComboBox cboKhoTra;

		// Token: 0x04001595 RID: 5525
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001596 RID: 5526
		private global::Janus.Windows.EditControls.UIComboBox cboKhoNhan;

		// Token: 0x04001597 RID: 5527
		private global::Janus.Windows.EditControls.UIRadioButton radChuaNhapKho;

		// Token: 0x04001598 RID: 5528
		private global::Janus.Windows.EditControls.UIRadioButton radDaNhap;

		// Token: 0x04001599 RID: 5529
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x0400159A RID: 5530
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400159B RID: 5531
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x0400159C RID: 5532
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x0400159D RID: 5533
		private global::System.Windows.Forms.DateTimePicker dtToDate;

		// Token: 0x0400159E RID: 5534
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400159F RID: 5535
		private global::System.Windows.Forms.DateTimePicker dtFromdate;

		// Token: 0x040015A0 RID: 5536
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x040015A1 RID: 5537
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040015A2 RID: 5538
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040015A3 RID: 5539
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040015A4 RID: 5540
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040015A5 RID: 5541
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkho;

		// Token: 0x040015A6 RID: 5542
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040015A7 RID: 5543
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaLinh;

		// Token: 0x040015A8 RID: 5544
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x040015A9 RID: 5545
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040015AA RID: 5546
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;
	}
}
