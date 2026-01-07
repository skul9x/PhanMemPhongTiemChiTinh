namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000090 RID: 144
	public partial class frm_PhieuXuatKho_XaHuyen : global::System.Windows.Forms.Form
	{
		// Token: 0x06000A1C RID: 2588 RVA: 0x00144794 File Offset: 0x00142994
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x001447CC File Offset: 0x001429CC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuXuatKho_XaHuyen));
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
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromdate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtTenthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtKhoxuat = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKhoNhap = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKhoXuat = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKhoNhap = new global::Janus.Windows.EditControls.UIComboBox();
			this.radChuaNhapKho = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDaNhap = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radTatCa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cboNhanVien = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtSoPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuNhapChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtLyDoXuat = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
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
			uistatusBarPanel.Text = "Ctrl+N: Thêm phiếu nhập";
			uistatusBarPanel.Width = 153;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Sửa phiếu nhập";
			uistatusBarPanel2.Width = 103;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D:Xóa phiếu nhập";
			uistatusBarPanel3.Width = 139;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc: Thoát Form hiện tại";
			uistatusBarPanel4.Width = 148;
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
			this.toolStrip1.BackColor = global::System.Drawing.Color.AliceBlue;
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
			this.cmdThemPhieuNhap.Click += new global::System.EventHandler(this.cmdThemPhieuNhap_Click);
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(96, 36);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu";
			this.cmdUpdatePhieuNhap.Click += new global::System.EventHandler(this.cmdUpdatePhieuNhap_Click);
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(92, 36);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdXoaPhieuNhap.Click += new global::System.EventHandler(this.cmdXoaPhieuNhap_Click);
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(89, 36);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdNhapKho.Click += new global::System.EventHandler(this.cmdNhapKho_Click);
			this.cmdHuychuyenkho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkho.Image");
			this.cmdHuychuyenkho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuychuyenkho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkho.Name = "cmdHuychuyenkho";
			this.cmdHuychuyenkho.Size = new global::System.Drawing.Size(116, 36);
			this.cmdHuychuyenkho.Text = "Hủy xác nhận";
			this.cmdHuychuyenkho.Click += new global::System.EventHandler(this.cmdHuychuyenkho_Click);
			this.cmdInPhieuNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhapKho.Image");
			this.cmdInPhieuNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInPhieuNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInPhieuNhapKho.Name = "cmdInPhieuNhapKho";
			this.cmdInPhieuNhapKho.Size = new global::System.Drawing.Size(89, 36);
			this.cmdInPhieuNhapKho.Text = "In phiếu";
			this.cmdInPhieuNhapKho.Click += new global::System.EventHandler(this.cmdInPhieuNhapKho_Click);
			this.cmdCauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinh.Image");
			this.cmdCauhinh.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdCauhinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinh.Name = "cmdCauhinh";
			this.cmdCauhinh.Size = new global::System.Drawing.Size(95, 36);
			this.cmdCauhinh.Text = "Cấu hình";
			this.cmdCauhinh.Click += new global::System.EventHandler(this.cmdCauhinh_Click);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(99, 36);
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.uiGroupBox1.Controls.Add(this.txtLyDoXuat);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
			this.uiGroupBox1.Controls.Add(this.txtTenthuoc);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtKhoxuat);
			this.uiGroupBox1.Controls.Add(this.txtKhoNhap);
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboKhoXuat);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKhoNhap);
			this.uiGroupBox1.Controls.Add(this.radChuaNhapKho);
			this.uiGroupBox1.Controls.Add(this.radDaNhap);
			this.uiGroupBox1.Controls.Add(this.radTatCa);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.cboNhanVien);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.txtSoPhieu);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 143);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Tìm kiếm thông tin ";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(251, 85);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(134, 21);
			this.dtToDate.TabIndex = 132;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.DropDownCalendar.Name = "";
			this.dtFromdate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromdate.Location = new global::System.Drawing.Point(94, 85);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.ShowUpDown = true;
			this.dtFromdate.Size = new global::System.Drawing.Size(141, 21);
			this.dtFromdate.TabIndex = 131;
			this.dtFromdate.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtFromdate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtTenthuoc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtTenthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenthuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTenthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTenthuoc.AutoCompleteList");
			this.txtTenthuoc.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtTenthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenthuoc.CaseSensitive = false;
			this.txtTenthuoc.CompareNoID = true;
			this.txtTenthuoc.DefaultCode = "-1";
			this.txtTenthuoc.DefaultID = "-1";
			this.txtTenthuoc.Drug_ID = null;
			this.txtTenthuoc.ExtraWidth = 0;
			this.txtTenthuoc.FillValueAfterSelect = true;
			this.txtTenthuoc.Location = new global::System.Drawing.Point(94, 115);
			this.txtTenthuoc.MaxHeight = -1;
			this.txtTenthuoc.MinTypedCharacters = 2;
			this.txtTenthuoc.MyCode = "-1";
			this.txtTenthuoc.MyID = "-1";
			this.txtTenthuoc.MyText = "";
			this.txtTenthuoc.Name = "txtTenthuoc";
			this.txtTenthuoc.RaiseEvent = false;
			this.txtTenthuoc.RaiseEventEnter = true;
			this.txtTenthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtTenthuoc.SelectedIndex = -1;
			this.txtTenthuoc.Size = new global::System.Drawing.Size(454, 22);
			this.txtTenthuoc.splitChar = '@';
			this.txtTenthuoc.splitCharIDAndCode = '#';
			this.txtTenthuoc.TabIndex = 130;
			this.txtTenthuoc.TakeCode = false;
			this.txtTenthuoc.txtMyCode = null;
			this.txtTenthuoc.txtMyCode_Edit = null;
			this.txtTenthuoc.txtMyID = null;
			this.txtTenthuoc.txtMyID_Edit = null;
			this.txtTenthuoc.txtMyName = null;
			this.txtTenthuoc.txtMyName_Edit = null;
			this.txtTenthuoc.txtNext = null;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(12, 119);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(64, 15);
			this.label5.TabIndex = 129;
			this.label5.Text = "Tên thuốc:";
			this.txtKhoxuat._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKhoxuat._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoxuat._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoxuat.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoxuat.AutoCompleteList");
			this.txtKhoxuat.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoxuat.CaseSensitive = false;
			this.txtKhoxuat.CompareNoID = true;
			this.txtKhoxuat.DefaultCode = "-1";
			this.txtKhoxuat.DefaultID = "-1";
			this.txtKhoxuat.Drug_ID = null;
			this.txtKhoxuat.ExtraWidth = 0;
			this.txtKhoxuat.FillValueAfterSelect = false;
			this.txtKhoxuat.Location = new global::System.Drawing.Point(455, 55);
			this.txtKhoxuat.MaxHeight = -1;
			this.txtKhoxuat.MinTypedCharacters = 2;
			this.txtKhoxuat.MyCode = "-1";
			this.txtKhoxuat.MyID = "-1";
			this.txtKhoxuat.MyText = "";
			this.txtKhoxuat.Name = "txtKhoxuat";
			this.txtKhoxuat.RaiseEvent = false;
			this.txtKhoxuat.RaiseEventEnter = false;
			this.txtKhoxuat.RaiseEventEnterWhenEmpty = false;
			this.txtKhoxuat.SelectedIndex = -1;
			this.txtKhoxuat.Size = new global::System.Drawing.Size(366, 22);
			this.txtKhoxuat.splitChar = '@';
			this.txtKhoxuat.splitCharIDAndCode = '#';
			this.txtKhoxuat.TabIndex = 128;
			this.txtKhoxuat.TakeCode = false;
			this.txtKhoxuat.txtMyCode = null;
			this.txtKhoxuat.txtMyCode_Edit = null;
			this.txtKhoxuat.txtMyID = null;
			this.txtKhoxuat.txtMyID_Edit = null;
			this.txtKhoxuat.txtMyName = null;
			this.txtKhoxuat.txtMyName_Edit = null;
			this.txtKhoxuat.txtNext = null;
			this.txtKhoNhap._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKhoNhap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoNhap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoNhap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoNhap.AutoCompleteList");
			this.txtKhoNhap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoNhap.CaseSensitive = false;
			this.txtKhoNhap.CompareNoID = true;
			this.txtKhoNhap.DefaultCode = "-1";
			this.txtKhoNhap.DefaultID = "-1";
			this.txtKhoNhap.Drug_ID = null;
			this.txtKhoNhap.ExtraWidth = 0;
			this.txtKhoNhap.FillValueAfterSelect = false;
			this.txtKhoNhap.Location = new global::System.Drawing.Point(94, 55);
			this.txtKhoNhap.MaxHeight = -1;
			this.txtKhoNhap.MinTypedCharacters = 2;
			this.txtKhoNhap.MyCode = "-1";
			this.txtKhoNhap.MyID = "-1";
			this.txtKhoNhap.MyText = "";
			this.txtKhoNhap.Name = "txtKhoNhap";
			this.txtKhoNhap.RaiseEvent = false;
			this.txtKhoNhap.RaiseEventEnter = false;
			this.txtKhoNhap.RaiseEventEnterWhenEmpty = false;
			this.txtKhoNhap.SelectedIndex = -1;
			this.txtKhoNhap.Size = new global::System.Drawing.Size(291, 22);
			this.txtKhoNhap.splitChar = '@';
			this.txtKhoNhap.splitCharIDAndCode = '#';
			this.txtKhoNhap.TabIndex = 127;
			this.txtKhoNhap.TakeCode = false;
			this.txtKhoNhap.txtMyCode = null;
			this.txtKhoNhap.txtMyCode_Edit = null;
			this.txtKhoNhap.txtMyID = null;
			this.txtKhoNhap.txtMyID_Edit = null;
			this.txtKhoNhap.txtMyName = null;
			this.txtKhoNhap.txtMyName_Edit = null;
			this.txtKhoNhap.txtNext = null;
			this.txtNhanvien._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.LOAI_NHANVIEN = null;
			this.txtNhanvien.Location = new global::System.Drawing.Point(455, 26);
			this.txtNhanvien.MaxHeight = -1;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = false;
			this.txtNhanvien.RaiseEventEnter = false;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(366, 22);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 126;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(392, 58);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(60, 16);
			this.label4.TabIndex = 14;
			this.label4.Text = "Kho xuất";
			this.cboKhoXuat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoXuat.Location = new global::System.Drawing.Point(827, 54);
			this.cboKhoXuat.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhoXuat.MaxDropDownItems = 15;
			this.cboKhoXuat.Name = "cboKhoXuat";
			this.cboKhoXuat.Size = new global::System.Drawing.Size(10, 22);
			this.cboKhoXuat.TabIndex = 13;
			this.cboKhoXuat.Text = "Kho thuốc";
			this.cboKhoXuat.Visible = false;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(9, 58);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(63, 16);
			this.label3.TabIndex = 12;
			this.label3.Text = "Kho nhập";
			this.cboKhoNhap.Location = new global::System.Drawing.Point(77, 51);
			this.cboKhoNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhoNhap.MaxDropDownItems = 15;
			this.cboKhoNhap.Name = "cboKhoNhap";
			this.cboKhoNhap.Size = new global::System.Drawing.Size(10, 22);
			this.cboKhoNhap.TabIndex = 11;
			this.cboKhoNhap.Text = "Kho thuốc";
			this.cboKhoNhap.Visible = false;
			this.radChuaNhapKho.Location = new global::System.Drawing.Point(712, 82);
			this.radChuaNhapKho.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radChuaNhapKho.Name = "radChuaNhapKho";
			this.radChuaNhapKho.Size = new global::System.Drawing.Size(159, 28);
			this.radChuaNhapKho.TabIndex = 10;
			this.radChuaNhapKho.Text = "Chưa chuyển kho";
			this.radChuaNhapKho.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDaNhap.Location = new global::System.Drawing.Point(583, 82);
			this.radDaNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radDaNhap.Name = "radDaNhap";
			this.radDaNhap.Size = new global::System.Drawing.Size(124, 28);
			this.radDaNhap.TabIndex = 9;
			this.radDaNhap.Text = "Đã chuyển kho";
			this.radDaNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radTatCa.Checked = true;
			this.radTatCa.Location = new global::System.Drawing.Point(488, 82);
			this.radTatCa.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(89, 28);
			this.radTatCa.TabIndex = 8;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.radTatCa.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(390, 29);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(64, 16);
			this.label2.TabIndex = 7;
			this.label2.Text = "Nhân viên";
			this.cboNhanVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboNhanVien.Location = new global::System.Drawing.Point(827, 26);
			this.cboNhanVien.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboNhanVien.MaxDropDownItems = 15;
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(10, 22);
			this.cboNhanVien.TabIndex = 6;
			this.cboNhanVien.Text = "Nhân viên";
			this.cboNhanVien.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Far;
			this.cboNhanVien.Visible = false;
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
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(8, 82);
			this.chkByDate.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(79, 28);
			this.chkByDate.TabIndex = 3;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.txtSoPhieu.BackColor = global::System.Drawing.Color.White;
			this.txtSoPhieu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhieu.Location = new global::System.Drawing.Point(94, 27);
			this.txtSoPhieu.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(291, 21);
			this.txtSoPhieu.TabIndex = 1;
			this.txtSoPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoPhieu.TextChanged += new global::System.EventHandler(this.txtSoPhieu_TextChanged);
			this.txtSoPhieu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(9, 29);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Số phiếu";
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 182);
			this.splitContainer1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 520);
			this.splitContainer1.SplitterDistance = 549;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 7;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(547, 518);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin phiếu chuyển kho";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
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
			this.grdList.Size = new global::System.Drawing.Size(541, 497);
			this.grdList.TabIndex = 2;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(452, 518);
			this.uiGroupBox4.TabIndex = 2;
			this.uiGroupBox4.Text = "Chi tiết phiếu chuyển kho đang chọn";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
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
			this.grdPhieuNhapChiTiet.Location = new global::System.Drawing.Point(3, 18);
			this.grdPhieuNhapChiTiet.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdPhieuNhapChiTiet.Name = "grdPhieuNhapChiTiet";
			this.grdPhieuNhapChiTiet.RecordNavigator = true;
			this.grdPhieuNhapChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(446, 497);
			this.grdPhieuNhapChiTiet.TabIndex = 2;
			this.grdPhieuNhapChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuNhapChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.Location = new global::System.Drawing.Point(970, 3);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(39, 33);
			this.cmdConfig.TabIndex = 460;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.txtLyDoXuat._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLyDoXuat._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLyDoXuat._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLyDoXuat.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLyDoXuat.AutoCompleteList");
			this.txtLyDoXuat.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLyDoXuat.CaseSensitive = false;
			this.txtLyDoXuat.CompareNoID = true;
			this.txtLyDoXuat.DefaultCode = "-1";
			this.txtLyDoXuat.DefaultID = "-1";
			this.txtLyDoXuat.Drug_ID = null;
			this.txtLyDoXuat.ExtraWidth = 0;
			this.txtLyDoXuat.FillValueAfterSelect = false;
			this.txtLyDoXuat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLyDoXuat.LOAI_DANHMUC = "LYDOXUAT";
			this.txtLyDoXuat.Location = new global::System.Drawing.Point(598, 115);
			this.txtLyDoXuat.MaxHeight = 300;
			this.txtLyDoXuat.MinTypedCharacters = 2;
			this.txtLyDoXuat.MyCode = "-1";
			this.txtLyDoXuat.MyID = "-1";
			this.txtLyDoXuat.Name = "txtLyDoXuat";
			this.txtLyDoXuat.RaiseEvent = false;
			this.txtLyDoXuat.RaiseEventEnter = false;
			this.txtLyDoXuat.RaiseEventEnterWhenEmpty = false;
			this.txtLyDoXuat.SelectedIndex = -1;
			this.txtLyDoXuat.Size = new global::System.Drawing.Size(223, 21);
			this.txtLyDoXuat.splitChar = '@';
			this.txtLyDoXuat.splitCharIDAndCode = '#';
			this.txtLyDoXuat.TabIndex = 133;
			this.txtLyDoXuat.TakeCode = false;
			this.txtLyDoXuat.txtMyCode = null;
			this.txtLyDoXuat.txtMyCode_Edit = null;
			this.txtLyDoXuat.txtMyID = null;
			this.txtLyDoXuat.txtMyID_Edit = null;
			this.txtLyDoXuat.txtMyName = null;
			this.txtLyDoXuat.txtMyName_Edit = null;
			this.txtLyDoXuat.txtNext = null;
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
			base.Name = "frm_PhieuXuatKho_XaHuyen";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu chuyển kho";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieuXuatKho_XaHuyen_Load);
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

		// Token: 0x0400123C RID: 4668
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400123D RID: 4669
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400123E RID: 4670
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400123F RID: 4671
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x04001240 RID: 4672
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x04001241 RID: 4673
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x04001242 RID: 4674
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x04001243 RID: 4675
		private global::System.Windows.Forms.ToolStripButton cmdInPhieuNhapKho;

		// Token: 0x04001244 RID: 4676
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001245 RID: 4677
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001246 RID: 4678
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001247 RID: 4679
		private global::Janus.Windows.EditControls.UIComboBox cboKhoXuat;

		// Token: 0x04001248 RID: 4680
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001249 RID: 4681
		private global::Janus.Windows.EditControls.UIComboBox cboKhoNhap;

		// Token: 0x0400124A RID: 4682
		private global::Janus.Windows.EditControls.UIRadioButton radChuaNhapKho;

		// Token: 0x0400124B RID: 4683
		private global::Janus.Windows.EditControls.UIRadioButton radDaNhap;

		// Token: 0x0400124C RID: 4684
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x0400124D RID: 4685
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400124E RID: 4686
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x0400124F RID: 4687
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001250 RID: 4688
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001251 RID: 4689
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x04001252 RID: 4690
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001253 RID: 4691
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001254 RID: 4692
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001255 RID: 4693
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001256 RID: 4694
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkho;

		// Token: 0x04001257 RID: 4695
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04001258 RID: 4696
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001259 RID: 4697
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;

		// Token: 0x0400125A RID: 4698
		private global::System.Windows.Forms.ToolStripButton cmdCauhinh;

		// Token: 0x0400125B RID: 4699
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400125C RID: 4700
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien txtNhanvien;

		// Token: 0x0400125D RID: 4701
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoNhap;

		// Token: 0x0400125E RID: 4702
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoxuat;

		// Token: 0x0400125F RID: 4703
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtTenthuoc;

		// Token: 0x04001260 RID: 4704
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001261 RID: 4705
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04001262 RID: 4706
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromdate;

		// Token: 0x04001263 RID: 4707
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLyDoXuat;
	}
}
