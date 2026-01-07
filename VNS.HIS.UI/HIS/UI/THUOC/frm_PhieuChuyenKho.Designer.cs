namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A9 RID: 169
	public partial class frm_PhieuChuyenKho : global::System.Windows.Forms.Form
	{
		// Token: 0x06000DAE RID: 3502 RVA: 0x001AFB98 File Offset: 0x001ADD98
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x001AFBD0 File Offset: 0x001ADDD0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuChuyenKho));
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
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtKhoXuat = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKhoNhap = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
			this.label5 = new global::System.Windows.Forms.Label();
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
			this.cmdinphieulinh = new global::System.Windows.Forms.ToolStripButton();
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
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 676);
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
			uistatusBarPanel2.Text = "Ctr+U: Sửa phiếu";
			uistatusBarPanel2.Width = 110;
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
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 26);
			this.uiStatusBar2.TabIndex = 4;
			this.toolStrip1.BackColor = global::System.Drawing.Color.AliceBlue;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 10f);
			this.toolStrip1.ImageScalingSize = new global::System.Drawing.Size(24, 24);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemPhieuNhap,
				this.cmdUpdatePhieuNhap,
				this.cmdXoaPhieuNhap,
				this.cmdNhapKho,
				this.cmdHuychuyenkho,
				this.cmdInPhieuNhapKho,
				this.cmdinphieulinh,
				this.cmdCauhinh,
				this.cmdExit
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1008, 31);
			this.toolStrip1.TabIndex = 5;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(111, 28);
			this.cmdThemPhieuNhap.Text = "Thêm phiếu";
			this.cmdThemPhieuNhap.Click += new global::System.EventHandler(this.cmdThemPhieuNhap_Click);
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(101, 28);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu";
			this.cmdUpdatePhieuNhap.Click += new global::System.EventHandler(this.cmdUpdatePhieuNhap_Click);
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(99, 28);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdXoaPhieuNhap.Click += new global::System.EventHandler(this.cmdXoaPhieuNhap_Click);
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(95, 28);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdNhapKho.Click += new global::System.EventHandler(this.cmdNhapKho_Click);
			this.cmdHuychuyenkho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkho.Image");
			this.cmdHuychuyenkho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuychuyenkho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkho.Name = "cmdHuychuyenkho";
			this.cmdHuychuyenkho.Size = new global::System.Drawing.Size(121, 28);
			this.cmdHuychuyenkho.Text = "Hủy xác nhận";
			this.cmdHuychuyenkho.Click += new global::System.EventHandler(this.cmdHuychuyenkho_Click);
			this.cmdInPhieuNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhapKho.Image");
			this.cmdInPhieuNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInPhieuNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInPhieuNhapKho.Name = "cmdInPhieuNhapKho";
			this.cmdInPhieuNhapKho.Size = new global::System.Drawing.Size(116, 28);
			this.cmdInPhieuNhapKho.Text = "In phiếu xuất";
			this.cmdInPhieuNhapKho.Click += new global::System.EventHandler(this.cmdInPhieuNhapKho_Click);
			this.cmdCauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinh.Image");
			this.cmdCauhinh.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdCauhinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinh.Name = "cmdCauhinh";
			this.cmdCauhinh.Size = new global::System.Drawing.Size(94, 28);
			this.cmdCauhinh.Text = "Cấu hình";
			this.cmdCauhinh.Visible = false;
			this.cmdCauhinh.Click += new global::System.EventHandler(this.cmdCauhinh_Click);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(106, 28);
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
			this.uiGroupBox1.Controls.Add(this.txtTenthuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.txtKhoXuat);
			this.uiGroupBox1.Controls.Add(this.txtKhoNhap);
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.label5);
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
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 31);
			this.uiGroupBox1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 139);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Tìm kiếm thông tin ";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(259, 80);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(126, 21);
			this.dtToDate.TabIndex = 134;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.DropDownCalendar.Name = "";
			this.dtFromdate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromdate.Location = new global::System.Drawing.Point(94, 80);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.ShowUpDown = true;
			this.dtFromdate.Size = new global::System.Drawing.Size(126, 21);
			this.dtFromdate.TabIndex = 133;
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
			this.txtTenthuoc.FillValueAfterSelect = false;
			this.txtTenthuoc.Location = new global::System.Drawing.Point(94, 108);
			this.txtTenthuoc.MaxHeight = -1;
			this.txtTenthuoc.MinTypedCharacters = 2;
			this.txtTenthuoc.MyCode = "-1";
			this.txtTenthuoc.MyID = "-1";
			this.txtTenthuoc.MyText = "";
			this.txtTenthuoc.Name = "txtTenthuoc";
			this.txtTenthuoc.RaiseEvent = false;
			this.txtTenthuoc.RaiseEventEnter = false;
			this.txtTenthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtTenthuoc.SelectedIndex = -1;
			this.txtTenthuoc.Size = new global::System.Drawing.Size(454, 21);
			this.txtTenthuoc.splitChar = '@';
			this.txtTenthuoc.splitCharIDAndCode = '#';
			this.txtTenthuoc.TabIndex = 132;
			this.txtTenthuoc.TakeCode = false;
			this.txtTenthuoc.txtMyCode = null;
			this.txtTenthuoc.txtMyCode_Edit = null;
			this.txtTenthuoc.txtMyID = null;
			this.txtTenthuoc.txtMyID_Edit = null;
			this.txtTenthuoc.txtMyName = null;
			this.txtTenthuoc.txtMyName_Edit = null;
			this.txtTenthuoc.txtNext = null;
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(29, 111);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(64, 15);
			this.label6.TabIndex = 131;
			this.label6.Text = "Tên thuốc:";
			this.txtKhoXuat._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKhoXuat._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoXuat._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoXuat.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoXuat.AutoCompleteList");
			this.txtKhoXuat.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoXuat.CaseSensitive = false;
			this.txtKhoXuat.CompareNoID = true;
			this.txtKhoXuat.DefaultCode = "-1";
			this.txtKhoXuat.DefaultID = "-1";
			this.txtKhoXuat.Drug_ID = null;
			this.txtKhoXuat.ExtraWidth = 0;
			this.txtKhoXuat.FillValueAfterSelect = false;
			this.txtKhoXuat.Location = new global::System.Drawing.Point(470, 51);
			this.txtKhoXuat.MaxHeight = -1;
			this.txtKhoXuat.MinTypedCharacters = 2;
			this.txtKhoXuat.MyCode = "-1";
			this.txtKhoXuat.MyID = "-1";
			this.txtKhoXuat.MyText = "";
			this.txtKhoXuat.Name = "txtKhoXuat";
			this.txtKhoXuat.RaiseEvent = false;
			this.txtKhoXuat.RaiseEventEnter = false;
			this.txtKhoXuat.RaiseEventEnterWhenEmpty = false;
			this.txtKhoXuat.SelectedIndex = -1;
			this.txtKhoXuat.Size = new global::System.Drawing.Size(367, 21);
			this.txtKhoXuat.splitChar = '@';
			this.txtKhoXuat.splitCharIDAndCode = '#';
			this.txtKhoXuat.TabIndex = 20;
			this.txtKhoXuat.TakeCode = false;
			this.txtKhoXuat.txtMyCode = null;
			this.txtKhoXuat.txtMyCode_Edit = null;
			this.txtKhoXuat.txtMyID = null;
			this.txtKhoXuat.txtMyID_Edit = null;
			this.txtKhoXuat.txtMyName = null;
			this.txtKhoXuat.txtMyName_Edit = null;
			this.txtKhoXuat.txtNext = null;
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
			this.txtKhoNhap.Location = new global::System.Drawing.Point(94, 52);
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
			this.txtKhoNhap.Size = new global::System.Drawing.Size(291, 21);
			this.txtKhoNhap.splitChar = '@';
			this.txtKhoNhap.splitCharIDAndCode = '#';
			this.txtKhoNhap.TabIndex = 19;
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
			this.txtNhanvien.Location = new global::System.Drawing.Point(470, 23);
			this.txtNhanvien.MaxHeight = 200;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = false;
			this.txtNhanvien.RaiseEventEnter = false;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(367, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 18;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.label5.Location = new global::System.Drawing.Point(392, 83);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(10, 10);
			this.label5.TabIndex = 15;
			this.label5.Text = "Trạng thái";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Visible = false;
			this.label4.Location = new global::System.Drawing.Point(400, 57);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(70, 14);
			this.label4.TabIndex = 14;
			this.label4.Text = "Kho xuất:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoXuat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoXuat.Location = new global::System.Drawing.Point(827, 51);
			this.cboKhoXuat.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhoXuat.MaxDropDownItems = 15;
			this.cboKhoXuat.Name = "cboKhoXuat";
			this.cboKhoXuat.Size = new global::System.Drawing.Size(10, 21);
			this.cboKhoXuat.TabIndex = 13;
			this.cboKhoXuat.Text = "Kho thuốc";
			this.cboKhoXuat.Visible = false;
			this.label3.Location = new global::System.Drawing.Point(14, 53);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(78, 19);
			this.label3.TabIndex = 12;
			this.label3.Text = "Kho nhập:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoNhap.Location = new global::System.Drawing.Point(395, 53);
			this.cboKhoNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhoNhap.MaxDropDownItems = 15;
			this.cboKhoNhap.Name = "cboKhoNhap";
			this.cboKhoNhap.Size = new global::System.Drawing.Size(10, 21);
			this.cboKhoNhap.TabIndex = 11;
			this.cboKhoNhap.Text = "Kho thuốc";
			this.cboKhoNhap.Visible = false;
			this.radChuaNhapKho.Location = new global::System.Drawing.Point(694, 79);
			this.radChuaNhapKho.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radChuaNhapKho.Name = "radChuaNhapKho";
			this.radChuaNhapKho.Size = new global::System.Drawing.Size(143, 26);
			this.radChuaNhapKho.TabIndex = 10;
			this.radChuaNhapKho.Text = "Chưa chuyển kho";
			this.radChuaNhapKho.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDaNhap.Location = new global::System.Drawing.Point(565, 80);
			this.radDaNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radDaNhap.Name = "radDaNhap";
			this.radDaNhap.Size = new global::System.Drawing.Size(124, 26);
			this.radDaNhap.TabIndex = 9;
			this.radDaNhap.Text = "Đã chuyển kho";
			this.radDaNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radTatCa.Checked = true;
			this.radTatCa.Location = new global::System.Drawing.Point(470, 79);
			this.radTatCa.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(89, 26);
			this.radTatCa.TabIndex = 8;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.radTatCa.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.Location = new global::System.Drawing.Point(400, 27);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(70, 14);
			this.label2.TabIndex = 7;
			this.label2.Text = "Nhân viên:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboNhanVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboNhanVien.Location = new global::System.Drawing.Point(827, 24);
			this.cboNhanVien.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboNhanVien.MaxDropDownItems = 15;
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(10, 21);
			this.cboNhanVien.TabIndex = 6;
			this.cboNhanVien.Text = "Nhân viên";
			this.cboNhanVien.Visible = false;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(844, 20);
			this.cmdSearch.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(153, 56);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(26, 77);
			this.chkByDate.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(68, 26);
			this.chkByDate.TabIndex = 3;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.txtSoPhieu.BackColor = global::System.Drawing.Color.White;
			this.txtSoPhieu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhieu.Location = new global::System.Drawing.Point(94, 23);
			this.txtSoPhieu.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(291, 21);
			this.txtSoPhieu.TabIndex = 1;
			this.txtSoPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoPhieu.TextChanged += new global::System.EventHandler(this.txtSoPhieu_TextChanged);
			this.txtSoPhieu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
			this.label1.Location = new global::System.Drawing.Point(13, 25);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(78, 19);
			this.label1.TabIndex = 0;
			this.label1.Text = "Số phiếu:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 170);
			this.splitContainer1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 506);
			this.splitContainer1.SplitterDistance = 549;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 7;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(547, 504);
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
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(541, 484);
			this.grdList.TabIndex = 2;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(452, 504);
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
			this.grdPhieuNhapChiTiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuNhapChiTiet.GroupByBoxVisible = false;
			this.grdPhieuNhapChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuNhapChiTiet.Location = new global::System.Drawing.Point(3, 17);
			this.grdPhieuNhapChiTiet.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdPhieuNhapChiTiet.Name = "grdPhieuNhapChiTiet";
			this.grdPhieuNhapChiTiet.RecordNavigator = true;
			this.grdPhieuNhapChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(446, 484);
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
			this.cmdinphieulinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdinphieulinh.Image");
			this.cmdinphieulinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdinphieulinh.Name = "cmdinphieulinh";
			this.cmdinphieulinh.Size = new global::System.Drawing.Size(112, 28);
			this.cmdinphieulinh.Text = "In phiếu lĩnh";
			this.cmdinphieulinh.Click += new global::System.EventHandler(this.cmdinphieulinh_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 702);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.uiStatusBar2);
			this.Font = new global::System.Drawing.Font("Arial", 9f);
			base.KeyPreview = true;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_PhieuChuyenKho";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu chuyển kho";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieuChuyenKho_Load);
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

		// Token: 0x04001758 RID: 5976
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001759 RID: 5977
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400175A RID: 5978
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400175B RID: 5979
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x0400175C RID: 5980
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x0400175D RID: 5981
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x0400175E RID: 5982
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x0400175F RID: 5983
		private global::System.Windows.Forms.ToolStripButton cmdInPhieuNhapKho;

		// Token: 0x04001760 RID: 5984
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001761 RID: 5985
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001762 RID: 5986
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001763 RID: 5987
		private global::Janus.Windows.EditControls.UIComboBox cboKhoXuat;

		// Token: 0x04001764 RID: 5988
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001765 RID: 5989
		private global::Janus.Windows.EditControls.UIComboBox cboKhoNhap;

		// Token: 0x04001766 RID: 5990
		private global::Janus.Windows.EditControls.UIRadioButton radChuaNhapKho;

		// Token: 0x04001767 RID: 5991
		private global::Janus.Windows.EditControls.UIRadioButton radDaNhap;

		// Token: 0x04001768 RID: 5992
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x04001769 RID: 5993
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400176A RID: 5994
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x0400176B RID: 5995
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x0400176C RID: 5996
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400176D RID: 5997
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x0400176E RID: 5998
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400176F RID: 5999
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001770 RID: 6000
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001771 RID: 6001
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001772 RID: 6002
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkho;

		// Token: 0x04001773 RID: 6003
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04001774 RID: 6004
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001775 RID: 6005
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;

		// Token: 0x04001776 RID: 6006
		private global::System.Windows.Forms.ToolStripButton cmdCauhinh;

		// Token: 0x04001777 RID: 6007
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001778 RID: 6008
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001779 RID: 6009
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien txtNhanvien;

		// Token: 0x0400177A RID: 6010
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoXuat;

		// Token: 0x0400177B RID: 6011
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoNhap;

		// Token: 0x0400177C RID: 6012
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtTenthuoc;

		// Token: 0x0400177D RID: 6013
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400177E RID: 6014
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400177F RID: 6015
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromdate;

		// Token: 0x04001780 RID: 6016
		private global::System.Windows.Forms.ToolStripButton cmdinphieulinh;
	}
}
