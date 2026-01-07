namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E5 RID: 229
	public partial class frm_Quanlyphanbuonggiuong : global::VNS.Libs.BaseForm
	{
		// Token: 0x06001610 RID: 5648 RVA: 0x002BA68C File Offset: 0x002B888C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x002BA6C4 File Offset: 0x002B88C4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Quanlyphanbuonggiuong));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoiBN = new global::System.Windows.Forms.ToolStripButton();
			this.cmdSuaThongTinBN = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXoaBN = new global::System.Windows.Forms.ToolStripButton();
			this.cmdNhapvien = new global::System.Windows.Forms.ToolStripButton();
			this.cmdPhanGiuong = new global::System.Windows.Forms.ToolStripButton();
			this.cmdsuabuonggiuong = new global::System.Windows.Forms.ToolStripButton();
			this.cmdHuyphangiuong = new global::System.Windows.Forms.ToolStripButton();
			this.cmdChuyenGiuong = new global::System.Windows.Forms.ToolStripButton();
			this.cmdChuyenKhoa = new global::System.Windows.Forms.ToolStripButton();
			this.cmdHuychuyenkhoa = new global::System.Windows.Forms.ToolStripButton();
			this.cmdConfig = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radAll = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radRaVien = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radChuyenKhoa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDangDtri = new global::Janus.Windows.EditControls.UIRadioButton();
			this.chkCapcuu = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.cboKhoaChuyenDen = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtpNgayin = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.mnuSuaBuongGiuong = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdsuagiuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdxoagiuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.ctxMauPhieu = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdInPhieuVaoVien = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdInCamKet = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdBienBanHoiChan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdconfig2 = new global::Janus.Windows.EditControls.UIButton();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.grdBuongGiuong = new global::Janus.Windows.GridEX.GridEX();
			this.toolStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.mnuSuaBuongGiuong.SuspendLayout();
			this.ctxMauPhieu.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuongGiuong).BeginInit();
			base.SuspendLayout();
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.InactiveBorder;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.ImageScalingSize = new global::System.Drawing.Size(24, 24);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoiBN,
				this.cmdSuaThongTinBN,
				this.cmdXoaBN,
				this.cmdNhapvien,
				this.cmdPhanGiuong,
				this.cmdsuabuonggiuong,
				this.cmdHuyphangiuong,
				this.cmdChuyenGiuong,
				this.cmdChuyenKhoa,
				this.cmdHuychuyenkhoa,
				this.cmdConfig,
				this.cmdExit
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1009, 39);
			this.toolStrip1.TabIndex = 3;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemMoiBN.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdThemMoiBN.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdThemMoiBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoiBN.Image");
			this.cmdThemMoiBN.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoiBN.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoiBN.Name = "cmdThemMoiBN";
			this.cmdThemMoiBN.Size = new global::System.Drawing.Size(94, 36);
			this.cmdThemMoiBN.Text = "Thêm BN";
			this.cmdThemMoiBN.ToolTipText = "Thêm mới Bệnh nhân cấp cứu";
			this.cmdSuaThongTinBN.Enabled = false;
			this.cmdSuaThongTinBN.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdSuaThongTinBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSuaThongTinBN.Image");
			this.cmdSuaThongTinBN.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSuaThongTinBN.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSuaThongTinBN.Name = "cmdSuaThongTinBN";
			this.cmdSuaThongTinBN.Size = new global::System.Drawing.Size(84, 36);
			this.cmdSuaThongTinBN.Text = "Sửa BN";
			this.cmdSuaThongTinBN.ToolTipText = "Sửa thông tin Bệnh nhân cấp cứu(Điều kiện sửa là BN cấp cứu chưa chuyển khoa-buồng giường và chưa lập phiếu điều trị)";
			this.cmdXoaBN.Enabled = false;
			this.cmdXoaBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaBN.Image");
			this.cmdXoaBN.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaBN.Name = "cmdXoaBN";
			this.cmdXoaBN.Size = new global::System.Drawing.Size(82, 36);
			this.cmdXoaBN.Text = "Xóa BN";
			this.cmdXoaBN.ToolTipText = "Nhập viện cho Bệnh nhân cấp cứu";
			this.cmdNhapvien.Enabled = false;
			this.cmdNhapvien.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdNhapvien.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapvien.Image");
			this.cmdNhapvien.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapvien.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapvien.Name = "cmdNhapvien";
			this.cmdNhapvien.Size = new global::System.Drawing.Size(107, 36);
			this.cmdNhapvien.Text = "Nhập viện";
			this.cmdNhapvien.Visible = false;
			this.cmdPhanGiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPhanGiuong.Image");
			this.cmdPhanGiuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdPhanGiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPhanGiuong.Name = "cmdPhanGiuong";
			this.cmdPhanGiuong.Size = new global::System.Drawing.Size(118, 36);
			this.cmdPhanGiuong.Text = "Phân giường";
			this.cmdPhanGiuong.ToolTipText = "Phân giường nằm cho Bệnh nhân vừa nhập viện hoặc vừa chuyển Khoa nội trú";
			this.cmdsuabuonggiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdsuabuonggiuong.Image");
			this.cmdsuabuonggiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdsuabuonggiuong.Name = "cmdsuabuonggiuong";
			this.cmdsuabuonggiuong.Size = new global::System.Drawing.Size(155, 36);
			this.cmdsuabuonggiuong.Text = "Sửa buồng giường";
			this.cmdsuabuonggiuong.Click += new global::System.EventHandler(this.cmdsuabuonggiuong_Click);
			this.cmdHuyphangiuong.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdHuyphangiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyphangiuong.Image");
			this.cmdHuyphangiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuyphangiuong.Name = "cmdHuyphangiuong";
			this.cmdHuyphangiuong.Size = new global::System.Drawing.Size(145, 36);
			this.cmdHuyphangiuong.Text = "Hủy phân giường";
			this.cmdHuyphangiuong.ToolTipText = "Hủy phân buồng giường";
			this.cmdChuyenGiuong.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdChuyenGiuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenGiuong.Image");
			this.cmdChuyenGiuong.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdChuyenGiuong.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdChuyenGiuong.Name = "cmdChuyenGiuong";
			this.cmdChuyenGiuong.Size = new global::System.Drawing.Size(142, 36);
			this.cmdChuyenGiuong.Text = "Chuyển giường";
			this.cmdChuyenGiuong.ToolTipText = "Chuyển giường cùng khoa nội trú";
			this.cmdChuyenKhoa.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdChuyenKhoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenKhoa.Image");
			this.cmdChuyenKhoa.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdChuyenKhoa.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdChuyenKhoa.Name = "cmdChuyenKhoa";
			this.cmdChuyenKhoa.Size = new global::System.Drawing.Size(128, 36);
			this.cmdChuyenKhoa.Text = "Chuyển khoa";
			this.cmdChuyenKhoa.ToolTipText = "Chuyển khoa cho các Bệnh nhân đang nằm ở khoa khác";
			this.cmdHuychuyenkhoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkhoa.Image");
			this.cmdHuychuyenkhoa.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkhoa.Name = "cmdHuychuyenkhoa";
			this.cmdHuychuyenkhoa.Size = new global::System.Drawing.Size(145, 28);
			this.cmdHuychuyenkhoa.Text = "Hủy chuyển khoa";
			this.cmdHuychuyenkhoa.ToolTipText = "Hủy chuyển khoa nội trú để quay về khoa cũ";
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(94, 28);
			this.cmdConfig.Text = "Cấu hình";
			this.cmdConfig.Visible = false;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(81, 36);
			this.cmdExit.Text = "Thoát";
			this.cmdExit.Visible = false;
			this.uiGroupBox1.Controls.Add(this.radAll);
			this.uiGroupBox1.Controls.Add(this.radRaVien);
			this.uiGroupBox1.Controls.Add(this.radChuyenKhoa);
			this.uiGroupBox1.Controls.Add(this.radDangDtri);
			this.uiGroupBox1.Controls.Add(this.chkCapcuu);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Controls.Add(this.cboKhoaChuyenDen);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1009, 93);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.radAll.Location = new global::System.Drawing.Point(498, 57);
			this.radAll.Name = "radAll";
			this.radAll.Size = new global::System.Drawing.Size(65, 23);
			this.radAll.TabIndex = 23;
			this.radAll.Text = "Tất cả";
			this.radAll.Visible = false;
			this.radAll.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radRaVien.Location = new global::System.Drawing.Point(770, 57);
			this.radRaVien.Name = "radRaVien";
			this.radRaVien.Size = new global::System.Drawing.Size(65, 23);
			this.radRaVien.TabIndex = 22;
			this.radRaVien.Text = "Ra viện";
			this.radRaVien.Visible = false;
			this.radRaVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radChuyenKhoa.Location = new global::System.Drawing.Point(669, 57);
			this.radChuyenKhoa.Name = "radChuyenKhoa";
			this.radChuyenKhoa.Size = new global::System.Drawing.Size(95, 23);
			this.radChuyenKhoa.TabIndex = 21;
			this.radChuyenKhoa.Text = "Chuyển khoa";
			this.radChuyenKhoa.Visible = false;
			this.radChuyenKhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDangDtri.Location = new global::System.Drawing.Point(569, 57);
			this.radDangDtri.Name = "radDangDtri";
			this.radDangDtri.Size = new global::System.Drawing.Size(94, 23);
			this.radDangDtri.TabIndex = 20;
			this.radDangDtri.Text = "Đang điều trị";
			this.radDangDtri.Visible = false;
			this.radDangDtri.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkCapcuu.Location = new global::System.Drawing.Point(378, 57);
			this.chkCapcuu.Name = "chkCapcuu";
			this.chkCapcuu.Size = new global::System.Drawing.Size(95, 27);
			this.chkCapcuu.TabIndex = 19;
			this.chkCapcuu.TabStop = false;
			this.chkCapcuu.Text = "BN cấp cứu?";
			this.chkCapcuu.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.Location = new global::System.Drawing.Point(849, 22);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(153, 59);
			this.cmdTimKiem.TabIndex = 18;
			this.cmdTimKiem.Text = "Tìm kiếm(F3)";
			this.cmdTimKiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cboKhoaChuyenDen.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoaChuyenDen.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoaChuyenDen.Location = new global::System.Drawing.Point(596, 25);
			this.cboKhoaChuyenDen.Name = "cboKhoaChuyenDen";
			this.cboKhoaChuyenDen.Size = new global::System.Drawing.Size(239, 23);
			this.cboKhoaChuyenDen.TabIndex = 16;
			this.cboKhoaChuyenDen.Text = "Khoa nội trú";
			this.cboKhoaChuyenDen.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(235, 30);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(93, 15);
			this.label2.TabIndex = 6;
			this.label2.Text = "Tên bệnh nhân:";
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(328, 25);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new global::System.Drawing.Size(191, 23);
			this.txtPatientName.TabIndex = 5;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientCode.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtPatientCode.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtPatientCode.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtPatientCode.Location = new global::System.Drawing.Point(99, 23);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.Size = new global::System.Drawing.Size(133, 26);
			this.txtPatientCode.TabIndex = 3;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Enabled = false;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(239, 58);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(133, 23);
			this.dtToDate.TabIndex = 2;
			this.dtToDate.Value = new global::System.DateTime(2015, 6, 12, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.Location = new global::System.Drawing.Point(30, 55);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(67, 27);
			this.chkByDate.TabIndex = 1;
			this.chkByDate.Text = "Từ ngày:";
			this.chkByDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Enabled = false;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(99, 58);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(133, 23);
			this.dtFromDate.TabIndex = 0;
			this.dtFromDate.Value = new global::System.DateTime(2015, 6, 12, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(7, 28);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(90, 15);
			this.label1.TabIndex = 4;
			this.label1.Text = "Mã lượt khám:";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(521, 30);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(76, 15);
			this.label11.TabIndex = 17;
			this.label11.Text = "Khoa nội trú:";
			this.dtpNgayin.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtpNgayin.BackColor = global::System.Drawing.SystemColors.GradientInactiveCaption;
			this.dtpNgayin.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayin.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayin.DropDownCalendar.Name = "";
			this.dtpNgayin.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayin.Enabled = false;
			this.dtpNgayin.Location = new global::System.Drawing.Point(845, 587);
			this.dtpNgayin.Name = "dtpNgayin";
			this.dtpNgayin.ShowUpDown = true;
			this.dtpNgayin.Size = new global::System.Drawing.Size(115, 21);
			this.dtpNgayin.TabIndex = 20;
			this.dtpNgayin.Value = new global::System.DateTime(2015, 6, 12, 0, 0, 0, 0);
			this.dtpNgayin.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.mnuSuaBuongGiuong.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdsuagiuong,
				this.cmdxoagiuong
			});
			this.mnuSuaBuongGiuong.Name = "mnuSuaBuongGiuong";
			this.mnuSuaBuongGiuong.Size = new global::System.Drawing.Size(136, 48);
			this.mnuSuaBuongGiuong.Text = "Sửa buồng giường";
			this.cmdsuagiuong.Name = "cmdsuagiuong";
			this.cmdsuagiuong.Size = new global::System.Drawing.Size(135, 22);
			this.cmdsuagiuong.Text = "Sửa giường";
			this.cmdsuagiuong.Click += new global::System.EventHandler(this.cmdsuagiuong_Click);
			this.cmdxoagiuong.Name = "cmdxoagiuong";
			this.cmdxoagiuong.Size = new global::System.Drawing.Size(135, 22);
			this.cmdxoagiuong.Text = "Xóa giường";
			this.cmdxoagiuong.Click += new global::System.EventHandler(this.cmdxoagiuong_Click);
			this.ctxMauPhieu.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdInPhieuVaoVien,
				this.cmdInCamKet,
				this.cmdBienBanHoiChan
			});
			this.ctxMauPhieu.Name = "ctxMauPhieu";
			this.ctxMauPhieu.Size = new global::System.Drawing.Size(182, 92);
			this.cmdInPhieuVaoVien.Name = "cmdInPhieuVaoVien";
			this.cmdInPhieuVaoVien.Size = new global::System.Drawing.Size(181, 22);
			this.cmdInPhieuVaoVien.Text = "1. Phiếu vào viện";
			this.cmdInPhieuVaoVien.Click += new global::System.EventHandler(this.cmdInPhieuVaoVien_Click);
			this.cmdInCamKet.Name = "cmdInCamKet";
			this.cmdInCamKet.Size = new global::System.Drawing.Size(181, 22);
			this.cmdInCamKet.Text = "2. Giấy cam kết";
			this.cmdInCamKet.Click += new global::System.EventHandler(this.cmdInCamKet_Click);
			this.cmdBienBanHoiChan.Name = "cmdBienBanHoiChan";
			this.cmdBienBanHoiChan.Size = new global::System.Drawing.Size(181, 22);
			this.cmdBienBanHoiChan.Text = "3. Biên bản hội chẩn";
			this.cmdBienBanHoiChan.Click += new global::System.EventHandler(this.cmdBienBanHoiChan_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdconfig2.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdconfig2.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdconfig2.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdconfig2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdconfig2.Image");
			this.cmdconfig2.Location = new global::System.Drawing.Point(974, 586);
			this.cmdconfig2.Name = "cmdconfig2";
			this.cmdconfig2.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdconfig2.Size = new global::System.Drawing.Size(35, 23);
			this.cmdconfig2.TabIndex = 358;
			this.toolTip1.SetToolTip(this.cmdconfig2, "Nhấn vào đây để lưu lại thông tin ngày in phôi BHYT");
			this.cmdconfig2.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdconfig2.Click += new global::System.EventHandler(this.cmdconfig2_Click);
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 586);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "F3: Tìm kiếm ";
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Esc: Thoát";
			uistatusBarPanel3.Alignment = global::System.Windows.Forms.HorizontalAlignment.Right;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ngày in:                                        ";
			uistatusBarPanel3.Width = 799;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1009, 23);
			this.uiStatusBar1.TabIndex = 359;
			this.uiGroupBox2.Controls.Add(this.splitContainer1);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 132);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1009, 454);
			this.uiGroupBox2.TabIndex = 360;
			this.uiGroupBox2.Text = "Danh sách bệnh nhân";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(3, 17);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.grdList);
			this.splitContainer1.Panel2.Controls.Add(this.grdBuongGiuong);
			this.splitContainer1.Size = new global::System.Drawing.Size(1003, 434);
			this.splitContainer1.SplitterDistance = 605;
			this.splitContainer1.TabIndex = 0;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			this.grdList.ContextMenuStrip = this.ctxMauPhieu;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.PaleTurquoise;
			this.grdList.Size = new global::System.Drawing.Size(605, 434);
			this.grdList.TabIndex = 553;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdBuongGiuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdBuongGiuong.BackColor = global::System.Drawing.Color.Silver;
			this.grdBuongGiuong.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			this.grdBuongGiuong.ContextMenuStrip = this.mnuSuaBuongGiuong;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdBuongGiuong_DesignTimeLayout.LayoutString");
			this.grdBuongGiuong.DesignTimeLayout = gridEXLayout2;
			this.grdBuongGiuong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdBuongGiuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdBuongGiuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdBuongGiuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdBuongGiuong.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdBuongGiuong.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdBuongGiuong.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdBuongGiuong.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdBuongGiuong.Font = new global::System.Drawing.Font("Arial", 8.5f);
			this.grdBuongGiuong.GroupByBoxVisible = false;
			this.grdBuongGiuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdBuongGiuong.Location = new global::System.Drawing.Point(0, 0);
			this.grdBuongGiuong.Name = "grdBuongGiuong";
			this.grdBuongGiuong.RecordNavigator = true;
			this.grdBuongGiuong.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdBuongGiuong.SelectedFormatStyle.BackColor = global::System.Drawing.Color.PaleTurquoise;
			this.grdBuongGiuong.Size = new global::System.Drawing.Size(394, 434);
			this.grdBuongGiuong.TabIndex = 552;
			this.grdBuongGiuong.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdBuongGiuong.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdBuongGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1009, 609);
			base.Controls.Add(this.dtpNgayin);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.cmdconfig2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Quanlyphanbuonggiuong";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý thông tin phân buồng giường";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.mnuSuaBuongGiuong.ResumeLayout(false);
			this.ctxMauPhieu.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuongGiuong).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002535 RID: 9525
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002536 RID: 9526
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04002537 RID: 9527
		private global::System.Windows.Forms.ToolStripButton cmdThemMoiBN;

		// Token: 0x04002538 RID: 9528
		private global::System.Windows.Forms.ToolStripButton cmdSuaThongTinBN;

		// Token: 0x04002539 RID: 9529
		private global::System.Windows.Forms.ToolStripButton cmdHuyphangiuong;

		// Token: 0x0400253A RID: 9530
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x0400253B RID: 9531
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400253C RID: 9532
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400253D RID: 9533
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400253E RID: 9534
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400253F RID: 9535
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002540 RID: 9536
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04002541 RID: 9537
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002542 RID: 9538
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;

		// Token: 0x04002543 RID: 9539
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04002544 RID: 9540
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaChuyenDen;

		// Token: 0x04002545 RID: 9541
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04002546 RID: 9542
		private global::System.Windows.Forms.ToolStripButton cmdChuyenKhoa;

		// Token: 0x04002547 RID: 9543
		private global::System.Windows.Forms.ToolStripButton cmdChuyenGiuong;

		// Token: 0x04002548 RID: 9544
		private global::System.Windows.Forms.ToolStripButton cmdPhanGiuong;

		// Token: 0x04002549 RID: 9545
		private global::System.Windows.Forms.ToolStripButton cmdNhapvien;

		// Token: 0x0400254A RID: 9546
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkhoa;

		// Token: 0x0400254B RID: 9547
		private global::System.Windows.Forms.ToolStripButton cmdXoaBN;

		// Token: 0x0400254C RID: 9548
		private global::System.Windows.Forms.ToolStripButton cmdConfig;

		// Token: 0x0400254D RID: 9549
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400254E RID: 9550
		private global::Janus.Windows.EditControls.UICheckBox chkCapcuu;

		// Token: 0x0400254F RID: 9551
		private global::System.Windows.Forms.ContextMenuStrip mnuSuaBuongGiuong;

		// Token: 0x04002550 RID: 9552
		private global::System.Windows.Forms.ToolStripMenuItem cmdsuagiuong;

		// Token: 0x04002551 RID: 9553
		private global::System.Windows.Forms.ToolStripMenuItem cmdxoagiuong;

		// Token: 0x04002552 RID: 9554
		private global::System.Windows.Forms.ToolStripButton cmdsuabuonggiuong;

		// Token: 0x04002553 RID: 9555
		private global::Janus.Windows.EditControls.UIButton cmdconfig2;

		// Token: 0x04002554 RID: 9556
		private global::System.Windows.Forms.ContextMenuStrip ctxMauPhieu;

		// Token: 0x04002555 RID: 9557
		private global::System.Windows.Forms.ToolStripMenuItem cmdInPhieuVaoVien;

		// Token: 0x04002556 RID: 9558
		private global::System.Windows.Forms.ToolStripMenuItem cmdInCamKet;

		// Token: 0x04002557 RID: 9559
		private global::System.Windows.Forms.ToolStripMenuItem cmdBienBanHoiChan;

		// Token: 0x04002558 RID: 9560
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayin;

		// Token: 0x04002559 RID: 9561
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x0400255A RID: 9562
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400255B RID: 9563
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400255C RID: 9564
		private global::Janus.Windows.GridEX.GridEX grdBuongGiuong;

		// Token: 0x0400255D RID: 9565
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400255E RID: 9566
		private global::Janus.Windows.EditControls.UIRadioButton radRaVien;

		// Token: 0x0400255F RID: 9567
		private global::Janus.Windows.EditControls.UIRadioButton radChuyenKhoa;

		// Token: 0x04002560 RID: 9568
		private global::Janus.Windows.EditControls.UIRadioButton radDangDtri;

		// Token: 0x04002561 RID: 9569
		private global::Janus.Windows.EditControls.UIRadioButton radAll;
	}
}
