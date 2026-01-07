namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009A RID: 154
	public partial class frm_PhieuHuythuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00176CA0 File Offset: 0x00174EA0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00176CD8 File Offset: 0x00174ED8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuHuythuoc));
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
			this.cmdCauhinh = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKhohuy = new global::Janus.Windows.EditControls.UIComboBox();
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
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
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
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 702);
			this.uiStatusBar2.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: Thêm mới";
			uistatusBarPanel.Width = 113;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+U: Sửa phiếu";
			uistatusBarPanel2.Width = 113;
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
			uistatusBarPanel4.Width = 73;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel5.FormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			uistatusBarPanel5.Key = "MSG";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Thông báo";
			uistatusBarPanel5.Width = 74;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 28);
			this.uiStatusBar2.TabIndex = 4;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.ImageScalingSize = new global::System.Drawing.Size(24, 24);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemPhieuNhap,
				this.cmdUpdatePhieuNhap,
				this.cmdXoaPhieuNhap,
				this.cmdNhapKho,
				this.cmdHuychuyenkho,
				this.cmdInPhieuNhapKho,
				this.cmdCauhinh,
				this.cmdExit
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1008, 39);
			this.toolStrip1.TabIndex = 5;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(103, 36);
			this.cmdThemPhieuNhap.Text = "Thêm phiếu";
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(96, 36);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu";
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(92, 36);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(97, 36);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdHuychuyenkho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkho.Image");
			this.cmdHuychuyenkho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuychuyenkho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkho.Name = "cmdHuychuyenkho";
			this.cmdHuychuyenkho.Size = new global::System.Drawing.Size(116, 36);
			this.cmdHuychuyenkho.Text = "Hủy xác nhận";
			this.cmdInPhieuNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhapKho.Image");
			this.cmdInPhieuNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInPhieuNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInPhieuNhapKho.Name = "cmdInPhieuNhapKho";
			this.cmdInPhieuNhapKho.Size = new global::System.Drawing.Size(89, 36);
			this.cmdInPhieuNhapKho.Text = "In phiếu";
			this.cmdCauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinh.Image");
			this.cmdCauhinh.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdCauhinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinh.Name = "cmdCauhinh";
			this.cmdCauhinh.Size = new global::System.Drawing.Size(95, 36);
			this.cmdCauhinh.Text = "Cấu hình";
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(99, 36);
			this.cmdExit.Text = "&Thoát(Esc)";
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboKhohuy);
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
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 118);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Tìm kiếm thông tin ";
			this.txtthuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 150;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(460, 50);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(377, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 16;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(391, 55);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(68, 16);
			this.label3.TabIndex = 15;
			this.label3.Text = "Thuốc hủy";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(12, 55);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(56, 16);
			this.label4.TabIndex = 14;
			this.label4.Text = "Kho hủy";
			this.cboKhohuy.Location = new global::System.Drawing.Point(94, 49);
			this.cboKhohuy.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhohuy.MaxDropDownItems = 15;
			this.cboKhohuy.Name = "cboKhohuy";
			this.cboKhohuy.Size = new global::System.Drawing.Size(291, 22);
			this.cboKhohuy.TabIndex = 13;
			this.cboKhohuy.Text = "Kho hủy";
			this.radChuaNhapKho.Location = new global::System.Drawing.Point(684, 80);
			this.radChuaNhapKho.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radChuaNhapKho.Name = "radChuaNhapKho";
			this.radChuaNhapKho.Size = new global::System.Drawing.Size(153, 28);
			this.radChuaNhapKho.TabIndex = 10;
			this.radChuaNhapKho.Text = "Chưa xác nhận";
			this.radDaNhap.Location = new global::System.Drawing.Point(555, 81);
			this.radDaNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radDaNhap.Name = "radDaNhap";
			this.radDaNhap.Size = new global::System.Drawing.Size(124, 28);
			this.radDaNhap.TabIndex = 9;
			this.radDaNhap.Text = "Đã xác nhận";
			this.radTatCa.Checked = true;
			this.radTatCa.Location = new global::System.Drawing.Point(460, 80);
			this.radTatCa.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(89, 28);
			this.radTatCa.TabIndex = 8;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(390, 29);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(66, 16);
			this.label2.TabIndex = 7;
			this.label2.Text = "Người lập";
			this.cboNhanVien.Location = new global::System.Drawing.Point(460, 26);
			this.cboNhanVien.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboNhanVien.MaxDropDownItems = 15;
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(377, 22);
			this.cboNhanVien.TabIndex = 6;
			this.cboNhanVien.Text = "Nhân viên";
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(844, 21);
			this.cmdSearch.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(153, 60);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.dtToDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtToDate.Location = new global::System.Drawing.Point(241, 86);
			this.dtToDate.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.Size = new global::System.Drawing.Size(144, 22);
			this.dtToDate.TabIndex = 4;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(8, 82);
			this.chkByDate.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(79, 28);
			this.chkByDate.TabIndex = 3;
			this.chkByDate.Text = "Từ ngày";
			this.dtFromdate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtFromdate.Location = new global::System.Drawing.Point(94, 85);
			this.dtFromdate.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.Size = new global::System.Drawing.Size(141, 22);
			this.dtFromdate.TabIndex = 2;
			this.txtSoPhieu.BackColor = global::System.Drawing.Color.White;
			this.txtSoPhieu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhieu.Location = new global::System.Drawing.Point(94, 25);
			this.txtSoPhieu.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(291, 21);
			this.txtSoPhieu.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(11, 27);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Số phiếu";
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 157);
			this.splitContainer1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 545);
			this.splitContainer1.SplitterDistance = 549;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 7;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(547, 543);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin phiếu hủy thuốc";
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
			this.grdList.Location = new global::System.Drawing.Point(3, 18);
			this.grdList.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(541, 522);
			this.grdList.TabIndex = 2;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(452, 543);
			this.uiGroupBox4.TabIndex = 2;
			this.uiGroupBox4.Text = "Chi tiết phiếu hủy đang chọn";
			this.grdPhieuNhapChiTiet.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuNhapChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuNhapChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuNhapChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuNhapChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuNhapChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuNhapChiTiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPhieuNhapChiTiet.GroupByBoxVisible = false;
			this.grdPhieuNhapChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuNhapChiTiet.Location = new global::System.Drawing.Point(3, 18);
			this.grdPhieuNhapChiTiet.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdPhieuNhapChiTiet.Name = "grdPhieuNhapChiTiet";
			this.grdPhieuNhapChiTiet.RecordNavigator = true;
			this.grdPhieuNhapChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(446, 522);
			this.grdPhieuNhapChiTiet.TabIndex = 2;
			this.grdPhieuNhapChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuNhapChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.Location = new global::System.Drawing.Point(970, 3);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(39, 33);
			this.cmdConfig.TabIndex = 460;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.uiStatusBar2);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_PhieuHuythuoc";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu hủy thuốc";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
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

		// Token: 0x0400145E RID: 5214
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400145F RID: 5215
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04001460 RID: 5216
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04001461 RID: 5217
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x04001462 RID: 5218
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x04001463 RID: 5219
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x04001464 RID: 5220
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x04001465 RID: 5221
		private global::System.Windows.Forms.ToolStripButton cmdInPhieuNhapKho;

		// Token: 0x04001466 RID: 5222
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001467 RID: 5223
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001468 RID: 5224
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001469 RID: 5225
		private global::Janus.Windows.EditControls.UIComboBox cboKhohuy;

		// Token: 0x0400146A RID: 5226
		private global::Janus.Windows.EditControls.UIRadioButton radChuaNhapKho;

		// Token: 0x0400146B RID: 5227
		private global::Janus.Windows.EditControls.UIRadioButton radDaNhap;

		// Token: 0x0400146C RID: 5228
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x0400146D RID: 5229
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400146E RID: 5230
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x0400146F RID: 5231
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001470 RID: 5232
		private global::System.Windows.Forms.DateTimePicker dtToDate;

		// Token: 0x04001471 RID: 5233
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001472 RID: 5234
		private global::System.Windows.Forms.DateTimePicker dtFromdate;

		// Token: 0x04001473 RID: 5235
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x04001474 RID: 5236
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001475 RID: 5237
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001476 RID: 5238
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001477 RID: 5239
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001478 RID: 5240
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkho;

		// Token: 0x04001479 RID: 5241
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x0400147A RID: 5242
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400147B RID: 5243
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;

		// Token: 0x0400147C RID: 5244
		private global::System.Windows.Forms.ToolStripButton cmdCauhinh;

		// Token: 0x0400147D RID: 5245
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400147E RID: 5246
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400147F RID: 5247
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;
	}
}
