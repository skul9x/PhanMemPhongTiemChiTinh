namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008F RID: 143
	public partial class frm_PhieuTrathuoc_KhoLeVeKhoChan : global::System.Windows.Forms.Form
	{
		// Token: 0x060009FE RID: 2558 RVA: 0x0014154C File Offset: 0x0013F74C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00141584 File Offset: 0x0013F784
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuTrathuoc_KhoLeVeKhoChan));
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
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromdate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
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
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 28);
			this.uiStatusBar2.TabIndex = 4;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.toolStrip1.BackColor = global::System.Drawing.Color.AliceBlue;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 11f);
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
			this.toolStrip1.Size = new global::System.Drawing.Size(1008, 31);
			this.toolStrip1.TabIndex = 5;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(113, 28);
			this.cmdThemPhieuNhap.Text = "Thêm phiếu";
			this.cmdThemPhieuNhap.Click += new global::System.EventHandler(this.cmdThemPhieuNhap_Click);
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(103, 28);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu";
			this.cmdUpdatePhieuNhap.Click += new global::System.EventHandler(this.cmdUpdatePhieuNhap_Click);
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(100, 28);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdXoaPhieuNhap.Click += new global::System.EventHandler(this.cmdXoaPhieuNhap_Click);
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(97, 28);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdNhapKho.Click += new global::System.EventHandler(this.cmdNhapKho_Click);
			this.cmdHuychuyenkho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkho.Image");
			this.cmdHuychuyenkho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuychuyenkho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkho.Name = "cmdHuychuyenkho";
			this.cmdHuychuyenkho.Size = new global::System.Drawing.Size(124, 28);
			this.cmdHuychuyenkho.Text = "Hủy xác nhận";
			this.cmdHuychuyenkho.Click += new global::System.EventHandler(this.cmdHuychuyenkho_Click);
			this.cmdInPhieuNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhapKho.Image");
			this.cmdInPhieuNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInPhieuNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInPhieuNhapKho.Name = "cmdInPhieuNhapKho";
			this.cmdInPhieuNhapKho.Size = new global::System.Drawing.Size(86, 28);
			this.cmdInPhieuNhapKho.Text = "In phiếu";
			this.cmdInPhieuNhapKho.Click += new global::System.EventHandler(this.cmdInPhieuNhapKho_Click);
			this.cmdCauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinh.Image");
			this.cmdCauhinh.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdCauhinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinh.Name = "cmdCauhinh";
			this.cmdCauhinh.Size = new global::System.Drawing.Size(94, 28);
			this.cmdCauhinh.Text = "Cấu hình";
			this.cmdCauhinh.Click += new global::System.EventHandler(this.cmdCauhinh_Click);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(109, 28);
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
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
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 118);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Tìm kiếm thông tin ";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label5.Location = new global::System.Drawing.Point(392, 87);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(76, 16);
			this.label5.TabIndex = 15;
			this.label5.Text = "Trạng thái";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Location = new global::System.Drawing.Point(392, 59);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(76, 16);
			this.label4.TabIndex = 14;
			this.label4.Text = "Kho trả";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoXuat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoXuat.Location = new global::System.Drawing.Point(487, 54);
			this.cboKhoXuat.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhoXuat.MaxDropDownItems = 15;
			this.cboKhoXuat.Name = "cboKhoXuat";
			this.cboKhoXuat.Size = new global::System.Drawing.Size(350, 21);
			this.cboKhoXuat.TabIndex = 13;
			this.cboKhoXuat.Text = "Kho thuốc";
			this.cboKhoXuat.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label3.Location = new global::System.Drawing.Point(9, 57);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(78, 16);
			this.label3.TabIndex = 12;
			this.label3.Text = "Kho nhận";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoNhap.Location = new global::System.Drawing.Point(94, 54);
			this.cboKhoNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboKhoNhap.MaxDropDownItems = 15;
			this.cboKhoNhap.Name = "cboKhoNhap";
			this.cboKhoNhap.Size = new global::System.Drawing.Size(291, 21);
			this.cboKhoNhap.TabIndex = 11;
			this.cboKhoNhap.Text = "Kho thuốc";
			this.cboKhoNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.radChuaNhapKho.Location = new global::System.Drawing.Point(712, 86);
			this.radChuaNhapKho.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radChuaNhapKho.Name = "radChuaNhapKho";
			this.radChuaNhapKho.Size = new global::System.Drawing.Size(125, 21);
			this.radChuaNhapKho.TabIndex = 10;
			this.radChuaNhapKho.Text = "Chưa xác nhận";
			this.radChuaNhapKho.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDaNhap.Location = new global::System.Drawing.Point(583, 86);
			this.radDaNhap.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radDaNhap.Name = "radDaNhap";
			this.radDaNhap.Size = new global::System.Drawing.Size(102, 21);
			this.radDaNhap.TabIndex = 9;
			this.radDaNhap.Text = "Đã xác nhận";
			this.radDaNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radTatCa.Checked = true;
			this.radTatCa.Location = new global::System.Drawing.Point(488, 86);
			this.radTatCa.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(89, 21);
			this.radTatCa.TabIndex = 8;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.radTatCa.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.Location = new global::System.Drawing.Point(392, 29);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(76, 16);
			this.label2.TabIndex = 7;
			this.label2.Text = "Nhân viên";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboNhanVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboNhanVien.Location = new global::System.Drawing.Point(488, 26);
			this.cboNhanVien.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cboNhanVien.MaxDropDownItems = 15;
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(349, 21);
			this.cboNhanVien.TabIndex = 6;
			this.cboNhanVien.Text = "Nhân viên";
			this.cboNhanVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(844, 21);
			this.cmdSearch.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(153, 60);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.txtSoPhieu.Location = new global::System.Drawing.Point(94, 25);
			this.txtSoPhieu.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(291, 21);
			this.txtSoPhieu.TabIndex = 1;
			this.txtSoPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoPhieu.TextChanged += new global::System.EventHandler(this.txtSoPhieu_TextChanged);
			this.txtSoPhieu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
			this.label1.Location = new global::System.Drawing.Point(9, 27);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(78, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Số phiếu";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 149);
			this.splitContainer1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 553);
			this.splitContainer1.SplitterDistance = 549;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 7;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(547, 551);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Danh sách phiếu trả";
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
			this.grdList.Size = new global::System.Drawing.Size(541, 531);
			this.grdList.TabIndex = 2;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(452, 551);
			this.uiGroupBox4.TabIndex = 2;
			this.uiGroupBox4.Text = "Chi tiết phiếu trả";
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
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(446, 531);
			this.grdPhieuNhapChiTiet.TabIndex = 2;
			this.grdPhieuNhapChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuNhapChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.Location = new global::System.Drawing.Point(970, 3);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(39, 33);
			this.cmdConfig.TabIndex = 460;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(252, 82);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(134, 21);
			this.dtToDate.TabIndex = 132;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.DropDownCalendar.Name = "";
			this.dtFromdate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromdate.Location = new global::System.Drawing.Point(94, 82);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.ShowUpDown = true;
			this.dtFromdate.Size = new global::System.Drawing.Size(141, 21);
			this.dtFromdate.TabIndex = 131;
			this.dtFromdate.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtFromdate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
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
			base.Name = "frm_PhieuTrathuoc_KhoLeVeKhoChan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý phiếu trả thuốc kho Lẻ về kho Chẵn";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieuTrathuoc_KhoLeVeKhoChan_Load);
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

		// Token: 0x0400120E RID: 4622
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400120F RID: 4623
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04001210 RID: 4624
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04001211 RID: 4625
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x04001212 RID: 4626
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x04001213 RID: 4627
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x04001214 RID: 4628
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x04001215 RID: 4629
		private global::System.Windows.Forms.ToolStripButton cmdInPhieuNhapKho;

		// Token: 0x04001216 RID: 4630
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001217 RID: 4631
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001218 RID: 4632
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001219 RID: 4633
		private global::Janus.Windows.EditControls.UIComboBox cboKhoXuat;

		// Token: 0x0400121A RID: 4634
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400121B RID: 4635
		private global::Janus.Windows.EditControls.UIComboBox cboKhoNhap;

		// Token: 0x0400121C RID: 4636
		private global::Janus.Windows.EditControls.UIRadioButton radChuaNhapKho;

		// Token: 0x0400121D RID: 4637
		private global::Janus.Windows.EditControls.UIRadioButton radDaNhap;

		// Token: 0x0400121E RID: 4638
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x0400121F RID: 4639
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001220 RID: 4640
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x04001221 RID: 4641
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001222 RID: 4642
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001223 RID: 4643
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x04001224 RID: 4644
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001225 RID: 4645
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001226 RID: 4646
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001227 RID: 4647
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001228 RID: 4648
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkho;

		// Token: 0x04001229 RID: 4649
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x0400122A RID: 4650
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400122B RID: 4651
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;

		// Token: 0x0400122C RID: 4652
		private global::System.Windows.Forms.ToolStripButton cmdCauhinh;

		// Token: 0x0400122D RID: 4653
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400122E RID: 4654
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400122F RID: 4655
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04001230 RID: 4656
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromdate;
	}
}
