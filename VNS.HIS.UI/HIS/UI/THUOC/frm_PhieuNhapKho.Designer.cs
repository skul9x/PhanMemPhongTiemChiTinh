namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AC RID: 172
	public partial class frm_PhieuNhapKho : global::System.Windows.Forms.Form
	{
		// Token: 0x06000E24 RID: 3620 RVA: 0x001BCD44 File Offset: 0x001BAF44
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x001BCD7C File Offset: 0x001BAF7C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuNhapKho));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemPhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdUpdatePhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdXoaPhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdNhapKho = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdHuyXacnhan = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdInPhieuNhapKho = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator6 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator7 = new global::System.Windows.Forms.ToolStripSeparator();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromdate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtTenthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtkhonhap = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
			this.txtNhacungcap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKhoThuoc = new global::Janus.Windows.EditControls.UIComboBox();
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
			this.cmdthanhphankiemnhap = new global::Janus.Windows.EditControls.UIButton();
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
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 675);
			this.uiStatusBar1.Name = "uiStatusBar1";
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
			uistatusBarPanel3.Text = "Ctrl+D: Xóa phiếu";
			uistatusBarPanel3.Width = 111;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc: Thoát";
			uistatusBarPanel4.Width = 73;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.FormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			uistatusBarPanel5.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel5.FormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			uistatusBarPanel5.Key = "MSG";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Thông báo";
			uistatusBarPanel5.Width = 74;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1018, 27);
			this.uiStatusBar1.TabIndex = 0;
			this.toolStrip1.BackColor = global::System.Drawing.Color.AliceBlue;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemPhieuNhap,
				this.toolStripSeparator4,
				this.cmdUpdatePhieuNhap,
				this.toolStripSeparator3,
				this.cmdXoaPhieuNhap,
				this.toolStripSeparator2,
				this.cmdNhapKho,
				this.toolStripSeparator5,
				this.cmdHuyXacnhan,
				this.toolStripSeparator1,
				this.cmdInPhieuNhapKho,
				this.toolStripSeparator6,
				this.cmdExit,
				this.toolStripSeparator7
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1018, 39);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(101, 36);
			this.cmdThemPhieuNhap.Text = "Thêm phiếu";
			this.cmdThemPhieuNhap.ToolTipText = "Thêm mới phiếu nhập kho(Ctrl+N)";
			this.cmdThemPhieuNhap.Click += new global::System.EventHandler(this.cmdThemPhieuNhap_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(92, 36);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu";
			this.cmdUpdatePhieuNhap.ToolTipText = "Sửa phiếu nhập kho(Ctrl+E)";
			this.cmdUpdatePhieuNhap.Click += new global::System.EventHandler(this.cmdUpdatePhieuNhap_Click);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(6, 39);
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(90, 36);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdXoaPhieuNhap.ToolTipText = "Xóa phiếu nhập kho(Ctrl+D)";
			this.cmdXoaPhieuNhap.Click += new global::System.EventHandler(this.cmdXoaPhieuNhap_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(94, 36);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdNhapKho.ToolTipText = "Ctrl+X: Xác nhận nhập vào kho(Thuốc được cộng vào trong kho nhập)";
			this.cmdNhapKho.Click += new global::System.EventHandler(this.cmdNhapKho_Click);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new global::System.Drawing.Size(6, 39);
			this.cmdHuyXacnhan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyXacnhan.Image");
			this.cmdHuyXacnhan.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuyXacnhan.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuyXacnhan.Name = "cmdHuyXacnhan";
			this.cmdHuyXacnhan.Size = new global::System.Drawing.Size(108, 36);
			this.cmdHuyXacnhan.Text = "Hủy xác nhận";
			this.cmdHuyXacnhan.ToolTipText = "Ctrl+Z: Hủy xác nhận phiếu nhập kho(Thuốc bị trừ khỏi kho nhập)";
			this.cmdHuyXacnhan.Click += new global::System.EventHandler(this.cmdHuyXacnhan_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdInPhieuNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhapKho.Image");
			this.cmdInPhieuNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInPhieuNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInPhieuNhapKho.Name = "cmdInPhieuNhapKho";
			this.cmdInPhieuNhapKho.Size = new global::System.Drawing.Size(87, 36);
			this.cmdInPhieuNhapKho.Text = "In phiếu";
			this.cmdInPhieuNhapKho.ToolTipText = "In phiếu nhập kho(Ctrl+P)";
			this.cmdInPhieuNhapKho.Click += new global::System.EventHandler(this.cmdInPhieuNhapKho_Click);
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			this.toolStripSeparator6.Size = new global::System.Drawing.Size(6, 39);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(106, 36);
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.ToolTipText = "Thoát khỏi chức năng (Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			this.toolStripSeparator7.Size = new global::System.Drawing.Size(6, 39);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
			this.uiGroupBox1.Controls.Add(this.txtTenthuoc);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtkhonhap);
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.txtNhacungcap);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKhoThuoc);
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
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1018, 133);
			this.uiGroupBox1.TabIndex = 2;
			this.uiGroupBox1.Text = "Tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(262, 79);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(134, 21);
			this.dtToDate.TabIndex = 130;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.DropDownCalendar.Name = "";
			this.dtFromdate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromdate.Location = new global::System.Drawing.Point(94, 79);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.ShowUpDown = true;
			this.dtFromdate.Size = new global::System.Drawing.Size(141, 21);
			this.dtFromdate.TabIndex = 129;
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
			this.txtTenthuoc.Location = new global::System.Drawing.Point(94, 106);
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
			this.txtTenthuoc.Size = new global::System.Drawing.Size(391, 21);
			this.txtTenthuoc.splitChar = '@';
			this.txtTenthuoc.splitCharIDAndCode = '#';
			this.txtTenthuoc.TabIndex = 128;
			this.txtTenthuoc.TakeCode = false;
			this.txtTenthuoc.txtMyCode = null;
			this.txtTenthuoc.txtMyCode_Edit = null;
			this.txtTenthuoc.txtMyID = null;
			this.txtTenthuoc.txtMyID_Edit = null;
			this.txtTenthuoc.txtMyName = null;
			this.txtTenthuoc.txtMyName_Edit = null;
			this.txtTenthuoc.txtNext = null;
			this.label5.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(24, 109);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(64, 15);
			this.label5.TabIndex = 127;
			this.label5.Text = "Tên thuốc:";
			this.txtkhonhap._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtkhonhap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtkhonhap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtkhonhap.AutoCompleteList = null;
			this.txtkhonhap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtkhonhap.CaseSensitive = false;
			this.txtkhonhap.CompareNoID = true;
			this.txtkhonhap.DefaultCode = "-1";
			this.txtkhonhap.DefaultID = "-1";
			this.txtkhonhap.Drug_ID = null;
			this.txtkhonhap.ExtraWidth = 0;
			this.txtkhonhap.FillValueAfterSelect = false;
			this.txtkhonhap.Location = new global::System.Drawing.Point(94, 52);
			this.txtkhonhap.MaxHeight = 289;
			this.txtkhonhap.MinTypedCharacters = 2;
			this.txtkhonhap.MyCode = "-1";
			this.txtkhonhap.MyID = "-1";
			this.txtkhonhap.MyText = "";
			this.txtkhonhap.Name = "txtkhonhap";
			this.txtkhonhap.RaiseEvent = false;
			this.txtkhonhap.RaiseEventEnter = false;
			this.txtkhonhap.RaiseEventEnterWhenEmpty = false;
			this.txtkhonhap.SelectedIndex = -1;
			this.txtkhonhap.Size = new global::System.Drawing.Size(302, 21);
			this.txtkhonhap.splitChar = '@';
			this.txtkhonhap.splitCharIDAndCode = '#';
			this.txtkhonhap.TabIndex = 125;
			this.txtkhonhap.TakeCode = false;
			this.txtkhonhap.txtMyCode = null;
			this.txtkhonhap.txtMyCode_Edit = null;
			this.txtkhonhap.txtMyID = null;
			this.txtkhonhap.txtMyID_Edit = null;
			this.txtkhonhap.txtMyName = null;
			this.txtkhonhap.txtMyName_Edit = null;
			this.txtkhonhap.txtNext = null;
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
			this.txtNhanvien.Location = new global::System.Drawing.Point(488, 23);
			this.txtNhanvien.MaxHeight = 289;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = false;
			this.txtNhanvien.RaiseEventEnter = false;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(366, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 124;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.txtNhacungcap._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhacungcap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhacungcap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhacungcap.AddValues = true;
			this.txtNhacungcap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhacungcap.AutoCompleteList");
			this.txtNhacungcap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhacungcap.CaseSensitive = false;
			this.txtNhacungcap.CompareNoID = true;
			this.txtNhacungcap.DefaultCode = "-1";
			this.txtNhacungcap.DefaultID = "-1";
			this.txtNhacungcap.Drug_ID = null;
			this.txtNhacungcap.ExtraWidth = 0;
			this.txtNhacungcap.FillValueAfterSelect = false;
			this.txtNhacungcap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhacungcap.LOAI_DANHMUC = "NHACUNGCAP";
			this.txtNhacungcap.Location = new global::System.Drawing.Point(488, 52);
			this.txtNhacungcap.MaxHeight = -1;
			this.txtNhacungcap.MinTypedCharacters = 2;
			this.txtNhacungcap.MyCode = "-1";
			this.txtNhacungcap.MyID = "-1";
			this.txtNhacungcap.Name = "txtNhacungcap";
			this.txtNhacungcap.RaiseEvent = false;
			this.txtNhacungcap.RaiseEventEnter = false;
			this.txtNhacungcap.RaiseEventEnterWhenEmpty = false;
			this.txtNhacungcap.SelectedIndex = -1;
			this.txtNhacungcap.Size = new global::System.Drawing.Size(366, 21);
			this.txtNhacungcap.splitChar = '@';
			this.txtNhacungcap.splitCharIDAndCode = '#';
			this.txtNhacungcap.TabIndex = 122;
			this.txtNhacungcap.TakeCode = false;
			this.txtNhacungcap.txtMyCode = null;
			this.txtNhacungcap.txtMyCode_Edit = null;
			this.txtNhacungcap.txtMyID = null;
			this.txtNhacungcap.txtMyID_Edit = null;
			this.txtNhacungcap.txtMyName = null;
			this.txtNhacungcap.txtMyName_Edit = null;
			this.txtNhacungcap.txtNext = null;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(402, 55);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(86, 15);
			this.label4.TabIndex = 14;
			this.label4.Text = "Nhà cung cấp:";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(10, 53);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(78, 20);
			this.label3.TabIndex = 12;
			this.label3.Text = "Kho nhập:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoThuoc.Location = new global::System.Drawing.Point(386, 51);
			this.cboKhoThuoc.MaxDropDownItems = 15;
			this.cboKhoThuoc.Name = "cboKhoThuoc";
			this.cboKhoThuoc.Size = new global::System.Drawing.Size(10, 21);
			this.cboKhoThuoc.TabIndex = 11;
			this.cboKhoThuoc.Text = "Kho thuốc";
			this.cboKhoThuoc.Visible = false;
			this.radChuaNhapKho.Location = new global::System.Drawing.Point(708, 77);
			this.radChuaNhapKho.Name = "radChuaNhapKho";
			this.radChuaNhapKho.Size = new global::System.Drawing.Size(104, 23);
			this.radChuaNhapKho.TabIndex = 131;
			this.radChuaNhapKho.Text = "Chưa nhập kho";
			this.radDaNhap.Location = new global::System.Drawing.Point(598, 77);
			this.radDaNhap.Name = "radDaNhap";
			this.radDaNhap.Size = new global::System.Drawing.Size(104, 23);
			this.radDaNhap.TabIndex = 132;
			this.radDaNhap.Text = "Đã nhập kho";
			this.radTatCa.Location = new global::System.Drawing.Point(488, 77);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(104, 23);
			this.radTatCa.TabIndex = 133;
			this.radTatCa.Text = "Tất cả";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(423, 26);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(65, 15);
			this.label2.TabIndex = 7;
			this.label2.Text = "Nhân viên:";
			this.cboNhanVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboNhanVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboNhanVien.Location = new global::System.Drawing.Point(844, 24);
			this.cboNhanVien.MaxDropDownItems = 15;
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(10, 21);
			this.cboNhanVien.TabIndex = 6;
			this.cboNhanVien.Text = "Nhân viên";
			this.cboNhanVien.Visible = false;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(860, 23);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(152, 57);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkByDate.Location = new global::System.Drawing.Point(23, 77);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(65, 27);
			this.chkByDate.TabIndex = 3;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.txtSoPhieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhieu.Location = new global::System.Drawing.Point(94, 23);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(302, 21);
			this.txtSoPhieu.TabIndex = 1;
			this.txtSoPhieu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(17, 25);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(71, 20);
			this.label1.TabIndex = 0;
			this.label1.Text = "Số phiếu:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 172);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1018, 503);
			this.splitContainer1.SplitterDistance = 491;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 3;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(489, 501);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Danh sách phiếu nhập";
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
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(483, 481);
			this.grdList.TabIndex = 1;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdList.SelectionChanged += new global::System.EventHandler(this.grdList_SelectionChanged);
			this.grdList.ApplyingFilter += new global::System.ComponentModel.CancelEventHandler(this.grdList_ApplyingFilter);
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(520, 501);
			this.uiGroupBox4.TabIndex = 1;
			this.uiGroupBox4.Text = "Chi tiết phiếu nhập";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdPhieuNhapChiTiet.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuNhapChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuNhapChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuNhapChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuNhapChiTiet.DynamicFiltering = true;
			this.grdPhieuNhapChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuNhapChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuNhapChiTiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPhieuNhapChiTiet.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPhieuNhapChiTiet.FrozenColumns = 2;
			this.grdPhieuNhapChiTiet.GroupByBoxVisible = false;
			this.grdPhieuNhapChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuNhapChiTiet.Location = new global::System.Drawing.Point(3, 17);
			this.grdPhieuNhapChiTiet.Name = "grdPhieuNhapChiTiet";
			this.grdPhieuNhapChiTiet.RecordNavigator = true;
			this.grdPhieuNhapChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(514, 481);
			this.grdPhieuNhapChiTiet.TabIndex = 1;
			this.grdPhieuNhapChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPhieuNhapChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuNhapChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(972, 0);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(45, 38);
			this.cmdConfig.TabIndex = 460;
			this.cmdConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipIcon = global::System.Windows.Forms.ToolTipIcon.Info;
			this.toolTip1.ToolTipTitle = "Trợ giúp:";
			this.cmdthanhphankiemnhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdthanhphankiemnhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdthanhphankiemnhap.Image");
			this.cmdthanhphankiemnhap.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdthanhphankiemnhap.Location = new global::System.Drawing.Point(926, 0);
			this.cmdthanhphankiemnhap.Name = "cmdthanhphankiemnhap";
			this.cmdthanhphankiemnhap.Size = new global::System.Drawing.Size(45, 38);
			this.cmdthanhphankiemnhap.TabIndex = 461;
			this.cmdthanhphankiemnhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdthanhphankiemnhap.Click += new global::System.EventHandler(this.cmdthanhphankiemnhap_Click);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1018, 702);
			base.Controls.Add(this.cmdthanhphankiemnhap);
			base.Controls.Add(this.cmdConfig);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "frm_PhieuNhapKho";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu nhập kho thuốc";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieuNhapKho_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_PhieuNhapKho_KeyDown);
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

		// Token: 0x04001800 RID: 6144
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001801 RID: 6145
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001802 RID: 6146
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04001803 RID: 6147
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x04001804 RID: 6148
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x04001805 RID: 6149
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x04001806 RID: 6150
		private global::System.Windows.Forms.ToolStripButton cmdInPhieuNhapKho;

		// Token: 0x04001807 RID: 6151
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001808 RID: 6152
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001809 RID: 6153
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400180A RID: 6154
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400180B RID: 6155
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x0400180C RID: 6156
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400180D RID: 6157
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x0400180E RID: 6158
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400180F RID: 6159
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x04001810 RID: 6160
		private global::Janus.Windows.EditControls.UIRadioButton radChuaNhapKho;

		// Token: 0x04001811 RID: 6161
		private global::Janus.Windows.EditControls.UIRadioButton radDaNhap;

		// Token: 0x04001812 RID: 6162
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x04001813 RID: 6163
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001814 RID: 6164
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001815 RID: 6165
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x04001816 RID: 6166
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001817 RID: 6167
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001818 RID: 6168
		private global::Janus.Windows.EditControls.UIComboBox cboKhoThuoc;

		// Token: 0x04001819 RID: 6169
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x0400181A RID: 6170
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;

		// Token: 0x0400181B RID: 6171
		private global::System.Windows.Forms.ToolStripButton cmdHuyXacnhan;

		// Token: 0x0400181C RID: 6172
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x0400181D RID: 6173
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhacungcap;

		// Token: 0x0400181E RID: 6174
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400181F RID: 6175
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien txtNhanvien;

		// Token: 0x04001820 RID: 6176
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtkhonhap;

		// Token: 0x04001821 RID: 6177
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001822 RID: 6178
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtTenthuoc;

		// Token: 0x04001823 RID: 6179
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04001824 RID: 6180
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromdate;

		// Token: 0x04001825 RID: 6181
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04001826 RID: 6182
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x04001827 RID: 6183
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04001828 RID: 6184
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator5;

		// Token: 0x04001829 RID: 6185
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400182A RID: 6186
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator6;

		// Token: 0x0400182B RID: 6187
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator7;

		// Token: 0x0400182C RID: 6188
		private global::Janus.Windows.EditControls.UIButton cmdthanhphankiemnhap;
	}
}
