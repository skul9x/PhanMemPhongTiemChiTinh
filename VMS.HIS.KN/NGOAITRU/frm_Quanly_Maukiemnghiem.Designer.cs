namespace VMS.HIS.KN.NGOAITRU
{
	// Token: 0x0200000F RID: 15
	public partial class frm_Quanly_Maukiemnghiem : global::System.Windows.Forms.Form
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0001E770 File Offset: 0x0001C970
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0001E7A8 File Offset: 0x0001C9A8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KN.NGOAITRU.frm_Quanly_Maukiemnghiem));
			global::Janus.Windows.GridEX.GridEXLayout grdDetail_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoiBN = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSuaThongTinBN = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdThemLanKham = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdXoaBenhNhan = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator6 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdBangiao = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdInKQ = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdluumau = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator7 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdthanhlymau = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator8 = new global::System.Windows.Forms.ToolStripSeparator();
			this.grdDetail = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdPrintAssign = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXoaChiDinh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSuaChiDinh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemChiDinh = new global::Janus.Windows.EditControls.UIButton();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuMaDVu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboObjectType = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.Label7 = new global::System.Windows.Forms.Label();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtmTo = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtmFrom = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::System.Windows.Forms.CheckBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.toolStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoiBN,
				this.toolStripSeparator1,
				this.cmdSuaThongTinBN,
				this.toolStripSeparator5,
				this.cmdThemLanKham,
				this.toolStripSeparator3,
				this.cmdXoaBenhNhan,
				this.toolStripSeparator6,
				this.cmdBangiao,
				this.toolStripSeparator4,
				this.cmdInKQ,
				this.toolStripSeparator2,
				this.cmdluumau,
				this.toolStripSeparator7,
				this.cmdthanhlymau,
				this.toolStripSeparator8
			});
			this.toolStrip1.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1108, 39);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemMoiBN.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdThemMoiBN.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdThemMoiBN.Image = (global::System.Drawing.Image)resources.GetObject("cmdThemMoiBN.Image");
			this.cmdThemMoiBN.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoiBN.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoiBN.Name = "cmdThemMoiBN";
			this.cmdThemMoiBN.Size = new global::System.Drawing.Size(99, 36);
			this.cmdThemMoiBN.Text = "Thêm mới";
			this.cmdThemMoiBN.ToolTipText = "Nhấn vào đây để tiếp đón Bệnh nhân mới";
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdSuaThongTinBN.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdSuaThongTinBN.Image = (global::System.Drawing.Image)resources.GetObject("cmdSuaThongTinBN.Image");
			this.cmdSuaThongTinBN.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSuaThongTinBN.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSuaThongTinBN.Name = "cmdSuaThongTinBN";
			this.cmdSuaThongTinBN.Size = new global::System.Drawing.Size(140, 36);
			this.cmdSuaThongTinBN.Text = "Sửa khách hàng";
			this.cmdSuaThongTinBN.ToolTipText = "Nhấn vào nút này để sửa thông tin Bệnh nhân đang chọn trên lưới";
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new global::System.Drawing.Size(6, 39);
			this.cmdThemLanKham.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdThemLanKham.Image = (global::System.Drawing.Image)resources.GetObject("cmdThemLanKham.Image");
			this.cmdThemLanKham.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemLanKham.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemLanKham.Name = "cmdThemLanKham";
			this.cmdThemLanKham.Size = new global::System.Drawing.Size(126, 36);
			this.cmdThemLanKham.Text = "Thêm đăng ký";
			this.cmdThemLanKham.ToolTipText = "Nhấn nút này để thêm lần khám cho Bệnh nhân đang chọn trên lưới";
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(6, 39);
			this.cmdXoaBenhNhan.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdXoaBenhNhan.Image = (global::System.Drawing.Image)resources.GetObject("cmdXoaBenhNhan.Image");
			this.cmdXoaBenhNhan.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaBenhNhan.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaBenhNhan.Name = "cmdXoaBenhNhan";
			this.cmdXoaBenhNhan.Size = new global::System.Drawing.Size(114, 36);
			this.cmdXoaBenhNhan.Text = "Xóa đăng ký";
			this.cmdXoaBenhNhan.ToolTipText = "Nhấn nút này để xóa lần khám của Bệnh nhân đang chọn trên lưới";
			this.cmdXoaBenhNhan.Click += new global::System.EventHandler(this.cmdXoaBenhNhan_Click_1);
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			this.toolStripSeparator6.Size = new global::System.Drawing.Size(6, 39);
			this.cmdBangiao.Image = (global::System.Drawing.Image)resources.GetObject("cmdBangiao.Image");
			this.cmdBangiao.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdBangiao.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdBangiao.Name = "cmdBangiao";
			this.cmdBangiao.Size = new global::System.Drawing.Size(131, 36);
			this.cmdBangiao.Tag = "0";
			this.cmdBangiao.Text = "Bàn giao mẫu";
			this.cmdBangiao.Click += new global::System.EventHandler(this.cmdBangiao_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdInKQ.Image = (global::System.Drawing.Image)resources.GetObject("cmdInKQ.Image");
			this.cmdInKQ.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInKQ.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInKQ.Name = "cmdInKQ";
			this.cmdInKQ.Size = new global::System.Drawing.Size(107, 36);
			this.cmdInKQ.Text = "Trả kết quả";
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdluumau.Image = (global::System.Drawing.Image)resources.GetObject("cmdluumau.Image");
			this.cmdluumau.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdluumau.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdluumau.Name = "cmdluumau";
			this.cmdluumau.Size = new global::System.Drawing.Size(92, 36);
			this.cmdluumau.Text = "Lưu mẫu";
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			this.toolStripSeparator7.Size = new global::System.Drawing.Size(6, 39);
			this.cmdthanhlymau.Image = (global::System.Drawing.Image)resources.GetObject("cmdthanhlymau.Image");
			this.cmdthanhlymau.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdthanhlymau.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdthanhlymau.Name = "cmdthanhlymau";
			this.cmdthanhlymau.Size = new global::System.Drawing.Size(122, 36);
			this.cmdthanhlymau.Text = "Thanh lý mẫu";
			this.toolStripSeparator8.Name = "toolStripSeparator8";
			this.toolStripSeparator8.Size = new global::System.Drawing.Size(6, 39);
			this.grdDetail.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdDetail.BackColor = global::System.Drawing.Color.Silver;
			grdDetail_DesignTimeLayout.LayoutString = resources.GetString("grdDetail_DesignTimeLayout.LayoutString");
			this.grdDetail.DesignTimeLayout = grdDetail_DesignTimeLayout;
			this.grdDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdDetail.GroupByBoxVisible = false;
			this.grdDetail.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdDetail.Name = "grdDetail";
			this.grdDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDetail.Size = new global::System.Drawing.Size(447, 542);
			this.grdDetail.TabIndex = 0;
			this.grdDetail.TabStop = false;
			this.grdDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox3.Controls.Add(this.cmdPrintAssign);
			this.uiGroupBox3.Controls.Add(this.cmdXoaChiDinh);
			this.uiGroupBox3.Controls.Add(this.cmdSuaChiDinh);
			this.uiGroupBox3.Controls.Add(this.cmdThemChiDinh);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 542);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(447, 48);
			this.uiGroupBox3.TabIndex = 0;
			this.cmdPrintAssign.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintAssign.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrintAssign.Image = (global::System.Drawing.Image)resources.GetObject("cmdPrintAssign.Image");
			this.cmdPrintAssign.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrintAssign.Location = new global::System.Drawing.Point(341, 11);
			this.cmdPrintAssign.Name = "cmdPrintAssign";
			this.cmdPrintAssign.Size = new global::System.Drawing.Size(85, 28);
			this.cmdPrintAssign.TabIndex = 706;
			this.cmdPrintAssign.Text = "In";
			this.toolTip1.SetToolTip(this.cmdPrintAssign, "Nhấn vào đây để in phiếu CLS(Phím tắt Ctrl+P)");
			this.cmdPrintAssign.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdXoaChiDinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdXoaChiDinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoaChiDinh.Image = (global::System.Drawing.Image)resources.GetObject("cmdXoaChiDinh.Image");
			this.cmdXoaChiDinh.ImageSize = new global::System.Drawing.Size(18, 18);
			this.cmdXoaChiDinh.Location = new global::System.Drawing.Point(251, 11);
			this.cmdXoaChiDinh.Name = "cmdXoaChiDinh";
			this.cmdXoaChiDinh.Size = new global::System.Drawing.Size(85, 28);
			this.cmdXoaChiDinh.TabIndex = 702;
			this.cmdXoaChiDinh.TabStop = false;
			this.cmdXoaChiDinh.Text = "Xóa";
			this.cmdXoaChiDinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSuaChiDinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSuaChiDinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSuaChiDinh.Image = (global::System.Drawing.Image)resources.GetObject("cmdSuaChiDinh.Image");
			this.cmdSuaChiDinh.ImageSize = new global::System.Drawing.Size(18, 18);
			this.cmdSuaChiDinh.Location = new global::System.Drawing.Point(160, 11);
			this.cmdSuaChiDinh.Name = "cmdSuaChiDinh";
			this.cmdSuaChiDinh.Size = new global::System.Drawing.Size(85, 28);
			this.cmdSuaChiDinh.TabIndex = 701;
			this.cmdSuaChiDinh.TabStop = false;
			this.cmdSuaChiDinh.Text = "Sửa";
			this.cmdSuaChiDinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdThemChiDinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThemChiDinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemChiDinh.Image = (global::System.Drawing.Image)resources.GetObject("cmdThemChiDinh.Image");
			this.cmdThemChiDinh.ImageSize = new global::System.Drawing.Size(18, 18);
			this.cmdThemChiDinh.Location = new global::System.Drawing.Point(69, 11);
			this.cmdThemChiDinh.Name = "cmdThemChiDinh";
			this.cmdThemChiDinh.Size = new global::System.Drawing.Size(85, 28);
			this.cmdThemChiDinh.TabIndex = 700;
			this.cmdThemChiDinh.TabStop = false;
			this.cmdThemChiDinh.Text = "Thêm";
			this.cmdThemChiDinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuMaDVu
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(280, 26);
			this.mnuMaDVu.CheckOnClick = true;
			this.mnuMaDVu.Name = "mnuMaDVu";
			this.mnuMaDVu.Size = new global::System.Drawing.Size(279, 22);
			this.mnuMaDVu.Text = "Đăng ký dịch vụ KCB bằng cách gõ mã";
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 713);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uiStatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel.Key = "";
			uiStatusBarPanel.ProgressBarValue = 0;
			uiStatusBarPanel.Text = "Ctrl+N: Thêm mới";
			uiStatusBarPanel.Width = 113;
			uiStatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel2.Key = "";
			uiStatusBarPanel2.ProgressBarValue = 0;
			uiStatusBarPanel2.Text = "Ctrl+U: Cập nhật";
			uiStatusBarPanel2.Width = 106;
			uiStatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel3.Key = "";
			uiStatusBarPanel3.ProgressBarValue = 0;
			uiStatusBarPanel3.Text = "Ctrl+D: Xóa";
			uiStatusBarPanel3.Width = 77;
			uiStatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel4.Key = "";
			uiStatusBarPanel4.ProgressBarValue = 0;
			uiStatusBarPanel4.Text = "Ctrl+K: Thêm khám";
			uiStatusBarPanel4.Width = 121;
			uiStatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel5.Key = "";
			uiStatusBarPanel5.ProgressBarValue = 0;
			uiStatusBarPanel5.Text = "Esc: Thoát Form";
			uiStatusBarPanel5.Width = 105;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uiStatusBarPanel,
				uiStatusBarPanel2,
				uiStatusBarPanel3,
				uiStatusBarPanel4,
				uiStatusBarPanel5
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1108, 27);
			this.uiStatusBar1.TabIndex = 7;
			this.uiStatusBar1.TabStop = false;
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboObjectType);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtPatient_ID);
			this.uiGroupBox1.Controls.Add(this.Label7);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.dtmTo);
			this.uiGroupBox1.Controls.Add(this.dtmFrom);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.Label1);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1108, 84);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(1002, 64);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(10, 23);
			this.label5.TabIndex = 520;
			this.label5.Text = "Trạng thái";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Visible = false;
			this.cboObjectType.Location = new global::System.Drawing.Point(551, 40);
			this.cboObjectType.Name = "cboObjectType";
			this.cboObjectType.Size = new global::System.Drawing.Size(301, 21);
			this.cboObjectType.TabIndex = 5;
			this.cboObjectType.TabStop = false;
			this.cboObjectType.Text = "Đối tượng";
			this.cboObjectType.Visible = false;
			this.cboObjectType.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(640, 18);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(68, 15);
			this.label4.TabIndex = 518;
			this.label4.Text = "Mã đăng ký";
			this.txtPatientCode.BackColor = global::System.Drawing.Color.White;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(714, 14);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.Size = new global::System.Drawing.Size(138, 21);
			this.txtPatientCode.TabIndex = 3;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(457, 18);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(88, 15);
			this.label2.TabIndex = 516;
			this.label2.Text = "ID Khách hàng";
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(551, 14);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.Numeric = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(76, 21);
			this.txtPatient_ID.TabIndex = 2;
			this.txtPatient_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.Label7.AutoSize = true;
			this.Label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label7.Location = new global::System.Drawing.Point(483, 44);
			this.Label7.Name = "Label7";
			this.Label7.Size = new global::System.Drawing.Size(62, 15);
			this.Label7.TabIndex = 514;
			this.Label7.Text = "Đối tượng";
			this.Label7.Visible = false;
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(137, 40);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new global::System.Drawing.Size(313, 23);
			this.txtPatientName.TabIndex = 4;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Black;
			this.label3.Location = new global::System.Drawing.Point(23, 44);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(103, 15);
			this.label3.TabIndex = 511;
			this.label3.Text = "Tên Khách hàng :";
			this.dtmTo.CustomFormat = "dd/MM/yyyy";
			this.dtmTo.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmTo.DropDownCalendar.Name = "";
			this.dtmTo.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtmTo.Location = new global::System.Drawing.Point(320, 15);
			this.dtmTo.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmTo.Name = "dtmTo";
			this.dtmTo.ShowUpDown = true;
			this.dtmTo.Size = new global::System.Drawing.Size(130, 21);
			this.dtmTo.TabIndex = 1;
			this.dtmTo.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmTo.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtmFrom.CustomFormat = "dd/MM/yyyy";
			this.dtmFrom.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmFrom.DropDownCalendar.Name = "";
			this.dtmFrom.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtmFrom.Location = new global::System.Drawing.Point(137, 15);
			this.dtmFrom.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmFrom.Name = "dtmFrom";
			this.dtmFrom.ShowUpDown = true;
			this.dtmFrom.Size = new global::System.Drawing.Size(117, 21);
			this.dtmFrom.TabIndex = 0;
			this.dtmFrom.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmFrom.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.chkByDate.AutoSize = true;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(15, 15);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(116, 19);
			this.chkByDate.TabIndex = 241;
			this.chkByDate.Text = "Ngày nhận mẫu:";
			this.chkByDate.UseVisualStyleBackColor = true;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.Black;
			this.Label1.Location = new global::System.Drawing.Point(260, 20);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(59, 15);
			this.Label1.TabIndex = 240;
			this.Label1.Text = "Đến ngày";
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)resources.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(948, 12);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(148, 51);
			this.cmdTimKiem.TabIndex = 6;
			this.cmdTimKiem.Text = "Tìm kiếm (F3)";
			this.cmdTimKiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.errorProvider1.ContainerControl = this;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.panel2.Controls.Add(this.grdDetail);
			this.panel2.Controls.Add(this.uiGroupBox3);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(661, 123);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(447, 590);
			this.panel2.TabIndex = 548;
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 123);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(661, 590);
			this.panel1.TabIndex = 549;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.FrozenColumns = 4;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SkyBlue;
			this.grdList.Size = new global::System.Drawing.Size(661, 590);
			this.grdList.TabIndex = 0;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1108, 740);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Quanly_Maukiemnghiem";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý thông tin mẫu kiểm nghiệm";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel2.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400016D RID: 365
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400016E RID: 366
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400016F RID: 367
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000170 RID: 368
		private global::System.Windows.Forms.ToolStripButton cmdThemMoiBN;

		// Token: 0x04000171 RID: 369
		private global::System.Windows.Forms.ToolStripButton cmdSuaThongTinBN;

		// Token: 0x04000172 RID: 370
		private global::System.Windows.Forms.ToolStripButton cmdXoaBenhNhan;

		// Token: 0x04000173 RID: 371
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04000174 RID: 372
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmTo;

		// Token: 0x04000175 RID: 373
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmFrom;

		// Token: 0x04000176 RID: 374
		private global::System.Windows.Forms.CheckBox chkByDate;

		// Token: 0x04000177 RID: 375
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04000178 RID: 376
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04000179 RID: 377
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x0400017A RID: 378
		internal global::System.Windows.Forms.Label Label7;

		// Token: 0x0400017B RID: 379
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x0400017C RID: 380
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPatientCode;

		// Token: 0x0400017D RID: 381
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x0400017E RID: 382
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPatient_ID;

		// Token: 0x0400017F RID: 383
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType;

		// Token: 0x04000180 RID: 384
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000181 RID: 385
		private global::Janus.Windows.GridEX.GridEX grdDetail;

		// Token: 0x04000182 RID: 386
		private global::Janus.Windows.EditControls.UIButton cmdThemChiDinh;

		// Token: 0x04000183 RID: 387
		private global::Janus.Windows.EditControls.UIButton cmdSuaChiDinh;

		// Token: 0x04000184 RID: 388
		private global::Janus.Windows.EditControls.UIButton cmdXoaChiDinh;

		// Token: 0x04000185 RID: 389
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04000186 RID: 390
		private global::System.Windows.Forms.ToolStripButton cmdThemLanKham;

		// Token: 0x04000187 RID: 391
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000188 RID: 392
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000189 RID: 393
		private global::System.Windows.Forms.ToolStripMenuItem mnuMaDVu;

		// Token: 0x0400018A RID: 394
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400018B RID: 395
		private global::System.Windows.Forms.ToolStripButton cmdBangiao;

		// Token: 0x0400018C RID: 396
		private global::System.Windows.Forms.ToolStripButton cmdInKQ;

		// Token: 0x0400018D RID: 397
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400018E RID: 398
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400018F RID: 399
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000190 RID: 400
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000191 RID: 401
		private global::Janus.Windows.EditControls.UIButton cmdPrintAssign;

		// Token: 0x04000192 RID: 402
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000193 RID: 403
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator5;

		// Token: 0x04000194 RID: 404
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x04000195 RID: 405
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator6;

		// Token: 0x04000196 RID: 406
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04000197 RID: 407
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04000198 RID: 408
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator7;

		// Token: 0x04000199 RID: 409
		private global::System.Windows.Forms.ToolStripButton cmdluumau;

		// Token: 0x0400019A RID: 410
		private global::System.Windows.Forms.ToolStripButton cmdthanhlymau;

		// Token: 0x0400019B RID: 411
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
	}
}
