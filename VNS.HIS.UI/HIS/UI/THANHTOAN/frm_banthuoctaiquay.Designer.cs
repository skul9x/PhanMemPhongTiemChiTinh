namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000113 RID: 275
	public partial class frm_banthuoctaiquay : global::System.Windows.Forms.Form
	{
		// Token: 0x06001D00 RID: 7424 RVA: 0x00385C4C File Offset: 0x00383E4C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00385C84 File Offset: 0x00383E84
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_banthuoctaiquay));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference2 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference3 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column1.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.txtTenBenhNhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtIdBN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label32 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkCreateDate = new global::System.Windows.Forms.CheckBox();
			this.ctxBienlai = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.tsmSuaSoBienLai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmInLaiBienLai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tmsHuyHoaDon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuLayhoadondo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.mnuxoabenhnhan = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdxoabenhnhan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlTimkiem = new global::System.Windows.Forms.Panel();
			this.label15 = new global::System.Windows.Forms.Label();
			this.cboStock = new global::System.Windows.Forms.ComboBox();
			this.radPhongkham = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radTaiQuay = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radTatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.pnlThongtinBN = new global::System.Windows.Forms.Panel();
			this.cmdindonthuoc = new global::Janus.Windows.EditControls.UIButton();
			this.txtMaLankham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label42 = new global::System.Windows.Forms.Label();
			this.txtYear_Of_Birth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNew = new global::Janus.Windows.EditControls.UIButton();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.ctxUpdatePrice = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuUpdatePrice = new global::System.Windows.Forms.ToolStripMenuItem();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.tabThongTinCanThanhToan = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPageThongTinChiTietThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.ctxHuyChietkhau = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuHuyChietkhau = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlThongtintien = new global::System.Windows.Forms.Panel();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtsotiendathu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuyThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.label38 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDachietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTienChietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkChietkhauthem = new global::System.Windows.Forms.CheckBox();
			this.cmdThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.label12 = new global::System.Windows.Forms.Label();
			this.dtPaymentDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtSoTienCanNop = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.tabPageThanhtoan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdPayment = new global::Janus.Windows.GridEX.GridEX();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txttongtientralai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdInPhieuChi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLayThongTinDaThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdTraLaiTien = new global::Janus.Windows.EditControls.UIButton();
			this.grdThongTinDaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.TabpageCauhinh = new global::Janus.Windows.UI.Tab.UITabPage();
			this.chkAutoPayment = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiButton1 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintProperties = new global::Janus.Windows.EditControls.UIButton();
			this.chkPreviewHoadon = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkPreviewInBienlai = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHienthiDichvusaukhinhannutthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdSaveforNext = new global::Janus.Windows.EditControls.UIButton();
			this.vbLine4 = new global::VNS.UCs.VBLine();
			this.chkTudonginhoadonsauthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHoixacnhanthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHoixacnhanhuythanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkViewtruockhihuythanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			this.cbomayinphoiBHYT = new global::System.Windows.Forms.ComboBox();
			this.label49 = new global::System.Windows.Forms.Label();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.ctxBienlai.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.mnuxoabenhnhan.SuspendLayout();
			this.pnlTimkiem.SuspendLayout();
			this.pnlThongtinBN.SuspendLayout();
			this.ctxUpdatePrice.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinCanThanhToan).BeginInit();
			this.tabThongTinCanThanhToan.SuspendLayout();
			this.tabPageThongTinChiTietThanhToan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			this.ctxHuyChietkhau.SuspendLayout();
			this.pnlThongtintien.SuspendLayout();
			this.tabPageThanhtoan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPayment).BeginInit();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).BeginInit();
			this.TabpageCauhinh.SuspendLayout();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 713);
			this.uiStatusBar1.Name = "uiStatusBar1";
			this.uiStatusBar1.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+T: Thanh toán";
			uistatusBarPanel.Width = 115;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "F4:In phiếu";
			uistatusBarPanel2.Width = 76;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc:Thoát Form";
			uistatusBarPanel3.Width = 101;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F1: Chọn chi phí ";
			uistatusBarPanel4.Width = 106;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "F2: Thông tin thanh toán";
			uistatusBarPanel5.Width = 147;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar1.PanelsFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1234, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(77, 138);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSearch.Size = new global::System.Drawing.Size(283, 34);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Tìm kiếm thông tin bệnh nhân-Bạn có thể nhấn nút F3 hoặc Ctrl+F để thực hiện tìm kiếm");
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtTenBenhNhan.BackColor = global::System.Drawing.Color.White;
			this.txtTenBenhNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBenhNhan.Location = new global::System.Drawing.Point(77, 81);
			this.txtTenBenhNhan.Name = "txtTenBenhNhan";
			this.txtTenBenhNhan.Size = new global::System.Drawing.Size(283, 21);
			this.txtTenBenhNhan.TabIndex = 1;
			this.txtIdBN.BackColor = global::System.Drawing.Color.White;
			this.txtIdBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIdBN.Location = new global::System.Drawing.Point(77, 58);
			this.txtIdBN.Name = "txtIdBN";
			this.txtIdBN.Size = new global::System.Drawing.Size(283, 21);
			this.txtIdBN.TabIndex = 0;
			this.txtIdBN.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label32.AutoSize = true;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(202, 9);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(30, 15);
			this.label32.TabIndex = 3;
			this.label32.Text = "Đến";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(7, 81);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(70, 22);
			this.label3.TabIndex = 270;
			this.label3.Text = "Tên KH:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.Enabled = false;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(231, 6);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(129, 21);
			this.dtToDate.TabIndex = 266;
			this.dtToDate.Value = new global::System.DateTime(2011, 10, 19, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.Enabled = false;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(77, 6);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(124, 21);
			this.dtFromDate.TabIndex = 2;
			this.dtFromDate.Value = new global::System.DateTime(2011, 10, 19, 0, 0, 0, 0);
			this.chkCreateDate.Checked = true;
			this.chkCreateDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCreateDate.Location = new global::System.Drawing.Point(7, 8);
			this.chkCreateDate.Name = "chkCreateDate";
			this.chkCreateDate.Size = new global::System.Drawing.Size(70, 22);
			this.chkCreateDate.TabIndex = 267;
			this.chkCreateDate.Text = "Từ ngày";
			this.chkCreateDate.UseVisualStyleBackColor = true;
			this.ctxBienlai.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmSuaSoBienLai,
				this.tsmInLaiBienLai,
				this.tmsHuyHoaDon,
				this.toolStripMenuItem1,
				this.mnuLayhoadondo
			});
			this.ctxBienlai.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.ctxBienlai.Name = "contextMenuStrip1";
			this.ctxBienlai.Size = new global::System.Drawing.Size(320, 98);
			this.tsmSuaSoBienLai.Name = "tsmSuaSoBienLai";
			this.tsmSuaSoBienLai.Size = new global::System.Drawing.Size(319, 22);
			this.tsmSuaSoBienLai.Text = "Sửa số biên lai";
			this.tsmInLaiBienLai.Name = "tsmInLaiBienLai";
			this.tsmInLaiBienLai.Size = new global::System.Drawing.Size(319, 22);
			this.tsmInLaiBienLai.Text = "In lại hóa đơn";
			this.tmsHuyHoaDon.Name = "tmsHuyHoaDon";
			this.tmsHuyHoaDon.Size = new global::System.Drawing.Size(319, 22);
			this.tmsHuyHoaDon.Text = "Hủy serie hóa đơn đã in";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(316, 6);
			this.mnuLayhoadondo.Name = "mnuLayhoadondo";
			this.mnuLayhoadondo.Size = new global::System.Drawing.Size(319, 22);
			this.mnuLayhoadondo.Tag = "1";
			this.mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho lần thanh toán đang chọn";
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "ADD.PNG");
			this.imageList1.Images.SetKeyName(1, "OPEN2.PNG");
			this.imageList1.Images.SetKeyName(2, "OK.PNG");
			this.printDialog1.UseEXDialog = true;
			this.errorProvider1.ContainerControl = this;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(573, 327);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(161, 27);
			this.cmdCauHinh.TabIndex = 28;
			this.cmdCauHinh.Text = "Cấu hình quầy thuốc";
			this.toolTip1.SetToolTip(this.cmdCauHinh, "Cấu hình thông tin thanh toán (more...)");
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Controls.Add(this.pnlTimkiem);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(431, 713);
			this.panel1.TabIndex = 29;
			this.grdList.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.LightGray;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = componentResourceManager.GetString("grdList.BuiltInTextsData");
			this.grdList.ContextMenuStrip = this.mnuxoabenhnhan;
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdList_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FilterRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.FrozenColumns = 2;
			this.grdList.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 189);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.ScrollBars = global::Janus.Windows.GridEX.ScrollBars.Both;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(431, 524);
			this.grdList.TabIndex = 287;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.mnuxoabenhnhan.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdxoabenhnhan
			});
			this.mnuxoabenhnhan.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.mnuxoabenhnhan.Name = "contextMenuStrip1";
			this.mnuxoabenhnhan.Size = new global::System.Drawing.Size(207, 26);
			this.mnuxoabenhnhan.Opening += new global::System.ComponentModel.CancelEventHandler(this.mnuxoabenhnhan_Opening);
			this.cmdxoabenhnhan.Name = "cmdxoabenhnhan";
			this.cmdxoabenhnhan.Size = new global::System.Drawing.Size(206, 22);
			this.cmdxoabenhnhan.Text = "Xóa thông tin bệnh nhân";
			this.cmdxoabenhnhan.Click += new global::System.EventHandler(this.cmdxoabenhnhan_Click);
			this.pnlTimkiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlTimkiem.Controls.Add(this.label15);
			this.pnlTimkiem.Controls.Add(this.cboStock);
			this.pnlTimkiem.Controls.Add(this.radPhongkham);
			this.pnlTimkiem.Controls.Add(this.radTaiQuay);
			this.pnlTimkiem.Controls.Add(this.radTatca);
			this.pnlTimkiem.Controls.Add(this.cmdSearch);
			this.pnlTimkiem.Controls.Add(this.chkCreateDate);
			this.pnlTimkiem.Controls.Add(this.txtTenBenhNhan);
			this.pnlTimkiem.Controls.Add(this.dtFromDate);
			this.pnlTimkiem.Controls.Add(this.txtIdBN);
			this.pnlTimkiem.Controls.Add(this.dtToDate);
			this.pnlTimkiem.Controls.Add(this.label1);
			this.pnlTimkiem.Controls.Add(this.label3);
			this.pnlTimkiem.Controls.Add(this.label32);
			this.pnlTimkiem.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlTimkiem.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTimkiem.Name = "pnlTimkiem";
			this.pnlTimkiem.Size = new global::System.Drawing.Size(431, 189);
			this.pnlTimkiem.TabIndex = 30;
			this.label15.BackColor = global::System.Drawing.Color.Transparent;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.Black;
			this.label15.Location = new global::System.Drawing.Point(7, 31);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(70, 22);
			this.label15.TabIndex = 541;
			this.label15.Text = "Kho thuốc:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboStock.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStock.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboStock.FormattingEnabled = true;
			this.cboStock.Location = new global::System.Drawing.Point(77, 31);
			this.cboStock.Name = "cboStock";
			this.cboStock.Size = new global::System.Drawing.Size(283, 23);
			this.cboStock.TabIndex = 540;
			this.radPhongkham.Location = new global::System.Drawing.Point(242, 108);
			this.radPhongkham.Name = "radPhongkham";
			this.radPhongkham.Size = new global::System.Drawing.Size(104, 23);
			this.radPhongkham.TabIndex = 273;
			this.radPhongkham.Text = "Phòng khám";
			this.radTaiQuay.Location = new global::System.Drawing.Point(159, 108);
			this.radTaiQuay.Name = "radTaiQuay";
			this.radTaiQuay.Size = new global::System.Drawing.Size(67, 23);
			this.radTaiQuay.TabIndex = 272;
			this.radTaiQuay.Text = "Tại quầy";
			this.radTatca.Checked = true;
			this.radTatca.Location = new global::System.Drawing.Point(79, 108);
			this.radTatca.Name = "radTatca";
			this.radTatca.Size = new global::System.Drawing.Size(61, 23);
			this.radTatca.TabIndex = 271;
			this.radTatca.TabStop = true;
			this.radTatca.Text = "Tất cả";
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(7, 59);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(70, 22);
			this.label1.TabIndex = 49;
			this.label1.Text = "Mã KH:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlThongtinBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlThongtinBN.Controls.Add(this.cmdindonthuoc);
			this.pnlThongtinBN.Controls.Add(this.txtMaLankham);
			this.pnlThongtinBN.Controls.Add(this.label42);
			this.pnlThongtinBN.Controls.Add(this.txtYear_Of_Birth);
			this.pnlThongtinBN.Controls.Add(this.cmdDelete);
			this.pnlThongtinBN.Controls.Add(this.cmdUpdate);
			this.pnlThongtinBN.Controls.Add(this.cmdNew);
			this.pnlThongtinBN.Controls.Add(this.txtDiaChi);
			this.pnlThongtinBN.Controls.Add(this.label19);
			this.pnlThongtinBN.Controls.Add(this.label4);
			this.pnlThongtinBN.Controls.Add(this.label20);
			this.pnlThongtinBN.Controls.Add(this.txtPatient_ID);
			this.pnlThongtinBN.Controls.Add(this.dtInput_Date);
			this.pnlThongtinBN.Controls.Add(this.label30);
			this.pnlThongtinBN.Controls.Add(this.txtPatientName);
			this.pnlThongtinBN.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlThongtinBN.Location = new global::System.Drawing.Point(0, 0);
			this.pnlThongtinBN.Name = "pnlThongtinBN";
			this.pnlThongtinBN.Size = new global::System.Drawing.Size(803, 122);
			this.pnlThongtinBN.TabIndex = 31;
			this.cmdindonthuoc.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdindonthuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdindonthuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdindonthuoc.Image");
			this.cmdindonthuoc.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdindonthuoc.Location = new global::System.Drawing.Point(527, 85);
			this.cmdindonthuoc.Name = "cmdindonthuoc";
			this.cmdindonthuoc.Size = new global::System.Drawing.Size(125, 30);
			this.cmdindonthuoc.TabIndex = 382;
			this.cmdindonthuoc.Text = "In đơn thuốc";
			this.toolTip1.SetToolTip(this.cmdindonthuoc, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdindonthuoc.Click += new global::System.EventHandler(this.cmdindonthuoc_Click);
			this.txtMaLankham.BackColor = global::System.Drawing.Color.MintCream;
			this.txtMaLankham.Font = new global::System.Drawing.Font("Arial", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLankham.ForeColor = global::System.Drawing.Color.Red;
			this.txtMaLankham.Location = new global::System.Drawing.Point(295, 7);
			this.txtMaLankham.Name = "txtMaLankham";
			this.txtMaLankham.ReadOnly = true;
			this.txtMaLankham.Size = new global::System.Drawing.Size(120, 24);
			this.txtMaLankham.TabIndex = 583;
			this.txtMaLankham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLankham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.ForeColor = global::System.Drawing.Color.Black;
			this.label42.Location = new global::System.Drawing.Point(207, 11);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(85, 15);
			this.label42.TabIndex = 582;
			this.label42.Text = "Mã lượt khám:";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtYear_Of_Birth.BackColor = global::System.Drawing.Color.White;
			this.txtYear_Of_Birth.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtYear_Of_Birth.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYear_Of_Birth.Location = new global::System.Drawing.Point(674, 7);
			this.txtYear_Of_Birth.Name = "txtYear_Of_Birth";
			this.txtYear_Of_Birth.ReadOnly = true;
			this.txtYear_Of_Birth.Size = new global::System.Drawing.Size(47, 21);
			this.txtYear_Of_Birth.TabIndex = 370;
			this.txtYear_Of_Birth.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtYear_Of_Birth.Visible = false;
			this.cmdDelete.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(391, 85);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdDelete.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdDelete.Size = new global::System.Drawing.Size(125, 30);
			this.cmdDelete.TabIndex = 24;
			this.cmdDelete.Text = "Xóa đơn thuốc";
			this.toolTip1.SetToolTip(this.cmdDelete, "Xóa đơn thuốc");
			this.cmdUpdate.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdUpdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdUpdate.Location = new global::System.Drawing.Point(255, 85);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdUpdate.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdUpdate.Size = new global::System.Drawing.Size(125, 30);
			this.cmdUpdate.TabIndex = 23;
			this.cmdUpdate.Text = "Cập nhật";
			this.toolTip1.SetToolTip(this.cmdUpdate, "Sửa đơn thuốc và thông tin bệnh nhân");
			this.cmdNew.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdNew.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdNew.Location = new global::System.Drawing.Point(119, 85);
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdNew.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdNew.Size = new global::System.Drawing.Size(125, 30);
			this.cmdNew.TabIndex = 22;
			this.cmdNew.Text = "Thêm mới";
			this.toolTip1.SetToolTip(this.cmdNew, "Thêm mới đơn thuốc");
			this.txtDiaChi.BackColor = global::System.Drawing.Color.White;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(105, 58);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(553, 21);
			this.txtDiaChi.TabIndex = 368;
			this.txtDiaChi.TabStop = false;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(3, 6);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(98, 24);
			this.label19.TabIndex = 7;
			this.label19.Text = "Mã bệnh nhân:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(-1, 58);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(102, 21);
			this.label4.TabIndex = 369;
			this.label4.Text = "Địa chỉ BN:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(1, 34);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(98, 24);
			this.label20.TabIndex = 5;
			this.label20.Text = "Tên bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(107, 9);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(95, 21);
			this.txtPatient_ID.TabIndex = 6;
			this.txtPatient_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.dtInput_Date.BackColor = global::System.Drawing.Color.White;
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DisabledBackColor = global::System.Drawing.Color.WhiteSmoke;
			this.dtInput_Date.DisabledForeColor = global::System.Drawing.Color.Black;
			this.dtInput_Date.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.Enabled = false;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInput_Date.Location = new global::System.Drawing.Point(509, 9);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(149, 21);
			this.dtInput_Date.TabIndex = 36;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new global::System.Drawing.Point(421, 7);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(90, 24);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày tiếp đón:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(105, 34);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(553, 21);
			this.txtPatientName.TabIndex = 334;
			this.txtPatientName.Text = "Nguyễn Thanh Hải";
			this.txtPatientName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.ctxUpdatePrice.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuUpdatePrice
			});
			this.ctxUpdatePrice.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.ctxUpdatePrice.Name = "contextMenuStrip1";
			this.ctxUpdatePrice.Size = new global::System.Drawing.Size(275, 26);
			this.mnuUpdatePrice.Name = "mnuUpdatePrice";
			this.mnuUpdatePrice.Size = new global::System.Drawing.Size(274, 22);
			this.mnuUpdatePrice.Text = "Cập nhật lại giá theo phần trăm BHYT";
			this.panel2.Controls.Add(this.tabThongTinCanThanhToan);
			this.panel2.Controls.Add(this.pnlThongtinBN);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(431, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(803, 713);
			this.panel2.TabIndex = 30;
			this.tabThongTinCanThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabThongTinCanThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinCanThanhToan.Location = new global::System.Drawing.Point(0, 122);
			this.tabThongTinCanThanhToan.Name = "tabThongTinCanThanhToan";
			this.tabThongTinCanThanhToan.Size = new global::System.Drawing.Size(803, 591);
			this.tabThongTinCanThanhToan.TabIndex = 115;
			this.tabThongTinCanThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPageThongTinChiTietThanhToan,
				this.tabPageThanhtoan,
				this.TabpageCauhinh
			});
			this.tabThongTinCanThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.tabThongTinCanThanhToan.SelectedTabChanged += new global::Janus.Windows.UI.Tab.TabEventHandler(this.tabThongTinCanThanhToan_SelectedTabChanged);
			this.tabPageThongTinChiTietThanhToan.Controls.Add(this.grdChitiet);
			this.tabPageThongTinChiTietThanhToan.Controls.Add(this.pnlThongtintien);
			this.tabPageThongTinChiTietThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinChiTietThanhToan.Name = "tabPageThongTinChiTietThanhToan";
			this.tabPageThongTinChiTietThanhToan.Size = new global::System.Drawing.Size(801, 567);
			this.tabPageThongTinChiTietThanhToan.TabStop = true;
			this.tabPageThongTinChiTietThanhToan.Text = "Thông tin Chi tiết";
			this.grdChitiet.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdChitiet.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			this.grdChitiet.ContextMenuStrip = this.ctxHuyChietkhau;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout2;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChitiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdChitiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.FrozenColumns = 10;
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdChitiet.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdChitiet.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdChitiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdChitiet.Size = new global::System.Drawing.Size(801, 411);
			this.grdChitiet.TabIndex = 365;
			this.grdChitiet.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdChitiet.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.ctxHuyChietkhau.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuHuyChietkhau
			});
			this.ctxHuyChietkhau.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.ctxHuyChietkhau.Name = "contextMenuStrip1";
			this.ctxHuyChietkhau.Size = new global::System.Drawing.Size(217, 26);
			this.mnuHuyChietkhau.Name = "mnuHuyChietkhau";
			this.mnuHuyChietkhau.Size = new global::System.Drawing.Size(216, 22);
			this.mnuHuyChietkhau.Text = "Hủy tiền chiết khấu chi tiết";
			this.pnlThongtintien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlThongtintien.Controls.Add(this.label9);
			this.pnlThongtintien.Controls.Add(this.txtsotiendathu);
			this.pnlThongtintien.Controls.Add(this.cmdInhoadon);
			this.pnlThongtintien.Controls.Add(this.cmdHuyThanhToan);
			this.pnlThongtintien.Controls.Add(this.cmdInBienlai);
			this.pnlThongtintien.Controls.Add(this.label38);
			this.pnlThongtintien.Controls.Add(this.label2);
			this.pnlThongtintien.Controls.Add(this.txtDachietkhau);
			this.pnlThongtintien.Controls.Add(this.txtTienChietkhau);
			this.pnlThongtintien.Controls.Add(this.chkChietkhauthem);
			this.pnlThongtintien.Controls.Add(this.cmdThanhToan);
			this.pnlThongtintien.Controls.Add(this.label12);
			this.pnlThongtintien.Controls.Add(this.dtPaymentDate);
			this.pnlThongtintien.Controls.Add(this.label5);
			this.pnlThongtintien.Controls.Add(this.txtSoTienCanNop);
			this.pnlThongtintien.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlThongtintien.Location = new global::System.Drawing.Point(0, 411);
			this.pnlThongtintien.Name = "pnlThongtintien";
			this.pnlThongtintien.Size = new global::System.Drawing.Size(801, 156);
			this.pnlThongtintien.TabIndex = 362;
			this.label9.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label9.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label9.Location = new global::System.Drawing.Point(158, 10);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 24);
			this.label9.TabIndex = 380;
			this.label9.Text = "Đã thu:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtsotiendathu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsotiendathu.BackColor = global::System.Drawing.Color.White;
			this.txtsotiendathu.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtsotiendathu.Location = new global::System.Drawing.Point(307, 7);
			this.txtsotiendathu.Name = "txtsotiendathu";
			this.txtsotiendathu.ReadOnly = true;
			this.txtsotiendathu.Size = new global::System.Drawing.Size(167, 29);
			this.txtsotiendathu.TabIndex = 379;
			this.txtsotiendathu.Tag = "NO";
			this.txtsotiendathu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtsotiendathu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInhoadon.Location = new global::System.Drawing.Point(329, 115);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Size = new global::System.Drawing.Size(123, 35);
			this.cmdInhoadon.TabIndex = 19;
			this.cmdInhoadon.Text = "In biên lai";
			this.toolTip1.SetToolTip(this.cmdInhoadon, "Nhấn vào đây để in hóa đơn");
			this.cmdHuyThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdHuyThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyThanhToan.Image");
			this.cmdHuyThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyThanhToan.Location = new global::System.Drawing.Point(461, 115);
			this.cmdHuyThanhToan.Name = "cmdHuyThanhToan";
			this.cmdHuyThanhToan.Size = new global::System.Drawing.Size(123, 35);
			this.cmdHuyThanhToan.TabIndex = 18;
			this.cmdHuyThanhToan.Text = "Hủy thanh toán";
			this.toolTip1.SetToolTip(this.cmdHuyThanhToan, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlai.Location = new global::System.Drawing.Point(197, 115);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Size = new global::System.Drawing.Size(123, 35);
			this.cmdInBienlai.TabIndex = 21;
			this.cmdInBienlai.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInBienlai, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.label38.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label38.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label38.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label38.Location = new global::System.Drawing.Point(480, 13);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(119, 24);
			this.label38.TabIndex = 378;
			this.label38.Text = "Chiết khấu:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label2.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = global::System.Drawing.Color.Green;
			this.label2.Location = new global::System.Drawing.Point(159, 43);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(142, 24);
			this.label2.TabIndex = 375;
			this.label2.Text = "Sẽ chiết khấu:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDachietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDachietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtDachietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtDachietkhau.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDachietkhau.Location = new global::System.Drawing.Point(605, 7);
			this.txtDachietkhau.Name = "txtDachietkhau";
			this.txtDachietkhau.ReadOnly = true;
			this.txtDachietkhau.Size = new global::System.Drawing.Size(179, 29);
			this.txtDachietkhau.TabIndex = 377;
			this.txtDachietkhau.Tag = "NO";
			this.txtDachietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtDachietkhau, "Tổng tiền chiết khấu");
			this.txtDachietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTienChietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTienChietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtTienChietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtTienChietkhau.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtTienChietkhau.Location = new global::System.Drawing.Point(307, 39);
			this.txtTienChietkhau.Name = "txtTienChietkhau";
			this.txtTienChietkhau.ReadOnly = true;
			this.txtTienChietkhau.Size = new global::System.Drawing.Size(167, 29);
			this.txtTienChietkhau.TabIndex = 374;
			this.txtTienChietkhau.Tag = "NO";
			this.txtTienChietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtTienChietkhau, "Tổng tiền chiết khấu");
			this.txtTienChietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.chkChietkhauthem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkChietkhauthem.AutoSize = true;
			this.chkChietkhauthem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChietkhauthem.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkChietkhauthem.Location = new global::System.Drawing.Point(307, 74);
			this.chkChietkhauthem.Name = "chkChietkhauthem";
			this.chkChietkhauthem.Size = new global::System.Drawing.Size(139, 20);
			this.chkChietkhauthem.TabIndex = 376;
			this.chkChietkhauthem.Text = "&Chiết khấu thêm?";
			this.toolTip1.SetToolTip(this.chkChietkhauthem, "Nhấn vào đây nếu muốn chiết khấu theo toàn hóa đơn");
			this.chkChietkhauthem.UseVisualStyleBackColor = true;
			this.cmdThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThanhToan.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdThanhToan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThanhToan.Image");
			this.cmdThanhToan.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThanhToan.Location = new global::System.Drawing.Point(605, 108);
			this.cmdThanhToan.Name = "cmdThanhToan";
			this.cmdThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdThanhToan.Office2007CustomColor = global::System.Drawing.Color.Red;
			this.cmdThanhToan.Size = new global::System.Drawing.Size(179, 43);
			this.cmdThanhToan.TabIndex = 369;
			this.cmdThanhToan.Text = "&Thanh toán";
			this.cmdThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label12.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Navy;
			this.label12.Location = new global::System.Drawing.Point(493, 74);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(106, 24);
			this.label12.TabIndex = 27;
			this.label12.Text = "Ngày thanh toán:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtPaymentDate.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtPaymentDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtPaymentDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtPaymentDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtPaymentDate.DropDownCalendar.Name = "";
			this.dtPaymentDate.Enabled = false;
			this.dtPaymentDate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtPaymentDate.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.dtPaymentDate.Location = new global::System.Drawing.Point(605, 73);
			this.dtPaymentDate.Name = "dtPaymentDate";
			this.dtPaymentDate.ShowUpDown = true;
			this.dtPaymentDate.Size = new global::System.Drawing.Size(179, 22);
			this.dtPaymentDate.TabIndex = 363;
			this.dtPaymentDate.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label5.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(484, 43);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(115, 24);
			this.label5.TabIndex = 353;
			this.label5.Text = "Tổng tiền";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoTienCanNop.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoTienCanNop.BackColor = global::System.Drawing.Color.White;
			this.txtSoTienCanNop.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoTienCanNop.ForeColor = global::System.Drawing.Color.Red;
			this.txtSoTienCanNop.Location = new global::System.Drawing.Point(605, 39);
			this.txtSoTienCanNop.Name = "txtSoTienCanNop";
			this.txtSoTienCanNop.ReadOnly = true;
			this.txtSoTienCanNop.Size = new global::System.Drawing.Size(179, 29);
			this.txtSoTienCanNop.TabIndex = 351;
			this.txtSoTienCanNop.Tag = "NO";
			this.txtSoTienCanNop.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSoTienCanNop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.tabPageThanhtoan.Controls.Add(this.grdPayment);
			this.tabPageThanhtoan.Controls.Add(this.panel3);
			this.tabPageThanhtoan.Controls.Add(this.grdThongTinDaThanhToan);
			this.tabPageThanhtoan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThanhtoan.Name = "tabPageThanhtoan";
			this.tabPageThanhtoan.Size = new global::System.Drawing.Size(801, 567);
			this.tabPageThanhtoan.TabStop = true;
			this.tabPageThanhtoan.Text = "Thông tin thanh toán";
			this.grdPayment.AlternatingColors = true;
			this.grdPayment.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdPayment.ContextMenuStrip = this.ctxBienlai;
			janusLayoutReference2.Instance = componentResourceManager.GetObject("grdPayment_DesignTimeLayout_Reference_0.Instance");
			janusLayoutReference3.Instance = componentResourceManager.GetObject("grdPayment_DesignTimeLayout_Reference_1.Instance");
			gridEXLayout3.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference2,
				janusLayoutReference3
			});
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdPayment_DesignTimeLayout.LayoutString");
			this.grdPayment.DesignTimeLayout = gridEXLayout3;
			this.grdPayment.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPayment.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPayment.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPayment.GroupByBoxVisible = false;
			this.grdPayment.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPayment.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPayment.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPayment.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPayment.Location = new global::System.Drawing.Point(0, 403);
			this.grdPayment.Name = "grdPayment";
			this.grdPayment.RecordNavigator = true;
			this.grdPayment.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPayment.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPayment.Size = new global::System.Drawing.Size(801, 164);
			this.grdPayment.TabIndex = 367;
			this.grdPayment.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPayment.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPayment.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel3.Controls.Add(this.label6);
			this.panel3.Controls.Add(this.txttongtientralai);
			this.panel3.Controls.Add(this.cmdInPhieuChi);
			this.panel3.Controls.Add(this.cmdLayThongTinDaThanhToan);
			this.panel3.Controls.Add(this.cmdTraLaiTien);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(0, 344);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(801, 59);
			this.panel3.TabIndex = 366;
			this.label6.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label6.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label6.ForeColor = global::System.Drawing.Color.Green;
			this.label6.Location = new global::System.Drawing.Point(197, 20);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(189, 24);
			this.label6.TabIndex = 377;
			this.label6.Text = "Tổng tiền trả lại:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txttongtientralai.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txttongtientralai.BackColor = global::System.Drawing.Color.White;
			this.txttongtientralai.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txttongtientralai.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txttongtientralai.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txttongtientralai.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txttongtientralai.Location = new global::System.Drawing.Point(391, 16);
			this.txttongtientralai.Name = "txttongtientralai";
			this.txttongtientralai.ReadOnly = true;
			this.txttongtientralai.Size = new global::System.Drawing.Size(167, 29);
			this.txttongtientralai.TabIndex = 376;
			this.txttongtientralai.Tag = "NO";
			this.txttongtientralai.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txttongtientralai, "Tổng tiền trả lại");
			this.txttongtientralai.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdInPhieuChi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuChi.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInPhieuChi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuChi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuChi.Image");
			this.cmdInPhieuChi.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuChi.Location = new global::System.Drawing.Point(683, 16);
			this.cmdInPhieuChi.Name = "cmdInPhieuChi";
			this.cmdInPhieuChi.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInPhieuChi.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInPhieuChi.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInPhieuChi.TabIndex = 25;
			this.cmdInPhieuChi.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInPhieuChi, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInPhieuChi.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdLayThongTinDaThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdLayThongTinDaThanhToan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLayThongTinDaThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLayThongTinDaThanhToan.Image");
			this.cmdLayThongTinDaThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLayThongTinDaThanhToan.Location = new global::System.Drawing.Point(6, 16);
			this.cmdLayThongTinDaThanhToan.Name = "cmdLayThongTinDaThanhToan";
			this.cmdLayThongTinDaThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLayThongTinDaThanhToan.Office2007CustomColor = global::System.Drawing.Color.LightGreen;
			this.cmdLayThongTinDaThanhToan.Size = new global::System.Drawing.Size(107, 27);
			this.cmdLayThongTinDaThanhToan.TabIndex = 24;
			this.cmdLayThongTinDaThanhToan.Text = "Refresh";
			this.cmdLayThongTinDaThanhToan.Visible = false;
			this.cmdLayThongTinDaThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdTraLaiTien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTraLaiTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTraLaiTien.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTraLaiTien.Image");
			this.cmdTraLaiTien.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTraLaiTien.Location = new global::System.Drawing.Point(570, 16);
			this.cmdTraLaiTien.Name = "cmdTraLaiTien";
			this.cmdTraLaiTien.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdTraLaiTien.Size = new global::System.Drawing.Size(107, 27);
			this.cmdTraLaiTien.TabIndex = 23;
			this.cmdTraLaiTien.Text = "Trả lại tiền";
			this.cmdTraLaiTien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdTraLaiTien.Click += new global::System.EventHandler(this.cmdTraLaiTien_Click);
			this.grdThongTinDaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdThongTinDaThanhToan.BackColor = global::System.Drawing.SystemColors.Control;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdThongTinDaThanhToan_DesignTimeLayout.LayoutString");
			this.grdThongTinDaThanhToan.DesignTimeLayout = gridEXLayout4;
			this.grdThongTinDaThanhToan.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdThongTinDaThanhToan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdThongTinDaThanhToan.FrozenColumns = 4;
			this.grdThongTinDaThanhToan.GroupByBoxVisible = false;
			this.grdThongTinDaThanhToan.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdThongTinDaThanhToan.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdThongTinDaThanhToan.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongTinDaThanhToan.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdThongTinDaThanhToan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThongTinDaThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.grdThongTinDaThanhToan.Name = "grdThongTinDaThanhToan";
			this.grdThongTinDaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.Size = new global::System.Drawing.Size(801, 344);
			this.grdThongTinDaThanhToan.TabIndex = 365;
			this.grdThongTinDaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinDaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinDaThanhToan.UseGroupRowSelector = true;
			this.grdThongTinDaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdThongTinDaThanhToan.UpdatingCell += new global::Janus.Windows.GridEX.UpdatingCellEventHandler(this.grdThongTinDaThanhToan_UpdatingCell);
			this.TabpageCauhinh.Controls.Add(this.chkAutoPayment);
			this.TabpageCauhinh.Controls.Add(this.uiButton1);
			this.TabpageCauhinh.Controls.Add(this.cmdPrintProperties);
			this.TabpageCauhinh.Controls.Add(this.cmdCauHinh);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewHoadon);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewInBienlai);
			this.TabpageCauhinh.Controls.Add(this.chkHienthiDichvusaukhinhannutthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.cmdSaveforNext);
			this.TabpageCauhinh.Controls.Add(this.vbLine4);
			this.TabpageCauhinh.Controls.Add(this.chkTudonginhoadonsauthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkHoixacnhanthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkHoixacnhanhuythanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkViewtruockhihuythanhtoan);
			this.TabpageCauhinh.Controls.Add(this.vbLine3);
			this.TabpageCauhinh.Controls.Add(this.cbomayinphoiBHYT);
			this.TabpageCauhinh.Controls.Add(this.label49);
			this.TabpageCauhinh.Controls.Add(this.vbLine2);
			this.TabpageCauhinh.Location = new global::System.Drawing.Point(1, 23);
			this.TabpageCauhinh.Name = "TabpageCauhinh";
			this.TabpageCauhinh.Size = new global::System.Drawing.Size(867, 567);
			this.TabpageCauhinh.TabStop = true;
			this.TabpageCauhinh.Text = "Cấu hình";
			this.chkAutoPayment.BackColor = global::System.Drawing.Color.Transparent;
			this.chkAutoPayment.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkAutoPayment.Location = new global::System.Drawing.Point(121, 68);
			this.chkAutoPayment.Name = "chkAutoPayment";
			this.chkAutoPayment.Size = new global::System.Drawing.Size(489, 23);
			this.chkAutoPayment.TabIndex = 390;
			this.chkAutoPayment.Text = "Tự động thanh toán ngay sau khi nhấn nút Lưu đơn thuốc khi thêm mới?";
			this.toolTip1.SetToolTip(this.chkAutoPayment, "Chọn mục này nếu muốn sau khi nhấn nút thanh toán, hệ thống sẽ hiển thị danh sách các dịch vụ vừa được thanh toán");
			this.uiButton1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiButton1.Image");
			this.uiButton1.ImageSize = new global::System.Drawing.Size(20, 20);
			this.uiButton1.Location = new global::System.Drawing.Point(416, 327);
			this.uiButton1.Name = "uiButton1";
			this.uiButton1.Size = new global::System.Drawing.Size(151, 27);
			this.uiButton1.TabIndex = 389;
			this.uiButton1.Text = "Cấu hình thanh toán";
			this.toolTip1.SetToolTip(this.uiButton1, "Cấu hình thông tin thanh toán (more...)");
			this.cmdPrintProperties.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintProperties.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintProperties.Image");
			this.cmdPrintProperties.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrintProperties.Location = new global::System.Drawing.Point(740, 327);
			this.cmdPrintProperties.Name = "cmdPrintProperties";
			this.cmdPrintProperties.Size = new global::System.Drawing.Size(116, 27);
			this.cmdPrintProperties.TabIndex = 388;
			this.cmdPrintProperties.Text = "Cấu hình in";
			this.chkPreviewHoadon.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewHoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewHoadon.Location = new global::System.Drawing.Point(121, 97);
			this.chkPreviewHoadon.Name = "chkPreviewHoadon";
			this.chkPreviewHoadon.Size = new global::System.Drawing.Size(174, 23);
			this.chkPreviewHoadon.TabIndex = 357;
			this.chkPreviewHoadon.Text = "Xem trước khi in hóa đơn?";
			this.chkPreviewInBienlai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInBienlai.Location = new global::System.Drawing.Point(324, 97);
			this.chkPreviewInBienlai.Name = "chkPreviewInBienlai";
			this.chkPreviewInBienlai.Size = new global::System.Drawing.Size(155, 23);
			this.chkPreviewInBienlai.TabIndex = 374;
			this.chkPreviewInBienlai.Text = "Xem trước khi in biên lai?";
			this.chkHienthiDichvusaukhinhannutthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Location = new global::System.Drawing.Point(119, 149);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Name = "chkHienthiDichvusaukhinhannutthanhtoan";
			this.chkHienthiDichvusaukhinhannutthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHienthiDichvusaukhinhannutthanhtoan.TabIndex = 373;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Text = "Hiển thị danh sách các dịch vụ vừa được thanh toán?";
			this.toolTip1.SetToolTip(this.chkHienthiDichvusaukhinhannutthanhtoan, "Chọn mục này nếu muốn sau khi nhấn nút thanh toán, hệ thống sẽ hiển thị danh sách các dịch vụ vừa được thanh toán");
			this.cmdSaveforNext.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaveforNext.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveforNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveforNext.Image");
			this.cmdSaveforNext.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveforNext.Location = new global::System.Drawing.Point(339, 327);
			this.cmdSaveforNext.Name = "cmdSaveforNext";
			this.cmdSaveforNext.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSaveforNext.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSaveforNext.Size = new global::System.Drawing.Size(10, 27);
			this.cmdSaveforNext.TabIndex = 372;
			this.cmdSaveforNext.Text = "Lưu cấu hình";
			this.cmdSaveforNext.Visible = false;
			this.cmdSaveforNext.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.vbLine4._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine4.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new global::System.Drawing.Point(5, 257);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(863, 21);
			this.vbLine4.TabIndex = 355;
			this.vbLine4.TabStop = false;
			this.vbLine4.YourText = "Cấu hình hủy thanh toán";
			this.chkTudonginhoadonsauthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTudonginhoadonsauthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudonginhoadonsauthanhtoan.Location = new global::System.Drawing.Point(119, 197);
			this.chkTudonginhoadonsauthanhtoan.Name = "chkTudonginhoadonsauthanhtoan";
			this.chkTudonginhoadonsauthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkTudonginhoadonsauthanhtoan.TabIndex = 354;
			this.chkTudonginhoadonsauthanhtoan.Text = "Tự động in Hóa đơn(Biên lai thu tiền) ngay sau khi thực hiện thanh toán?";
			this.chkHoixacnhanthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanthanhtoan.Location = new global::System.Drawing.Point(119, 174);
			this.chkHoixacnhanthanhtoan.Name = "chkHoixacnhanthanhtoan";
			this.chkHoixacnhanthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHoixacnhanthanhtoan.TabIndex = 351;
			this.chkHoixacnhanthanhtoan.Text = "Hỏi xác nhận trước khi thực hiện thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanthanhtoan, "Nếu chọn mục này, hệ thống sẽ hiển thị hỏi xác nhận khi bạn nhấn nút thanh toán");
			this.chkHoixacnhanhuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanhuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanhuythanhtoan.Location = new global::System.Drawing.Point(384, 285);
			this.chkHoixacnhanhuythanhtoan.Name = "chkHoixacnhanhuythanhtoan";
			this.chkHoixacnhanhuythanhtoan.Size = new global::System.Drawing.Size(245, 23);
			this.chkHoixacnhanhuythanhtoan.TabIndex = 350;
			this.chkHoixacnhanhuythanhtoan.Text = "Hỏi xác nhận trước khi hủy thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanhuythanhtoan, "Nếu chọn mục này, hệ thống luôn hiển thị bước hỏi xác nhận khi bạn thực hiện tính năng hủy thanh toán");
			this.chkViewtruockhihuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkViewtruockhihuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkViewtruockhihuythanhtoan.Location = new global::System.Drawing.Point(119, 285);
			this.chkViewtruockhihuythanhtoan.Name = "chkViewtruockhihuythanhtoan";
			this.chkViewtruockhihuythanhtoan.Size = new global::System.Drawing.Size(259, 23);
			this.chkViewtruockhihuythanhtoan.TabIndex = 349;
			this.chkViewtruockhihuythanhtoan.Text = "Hiển thị thông tin thanh toán trước khi hủy?";
			this.toolTip1.SetToolTip(this.chkViewtruockhihuythanhtoan, "Khi chọn mục này, nếu bạn hủy thanh toán. Hệ thống sẽ hiển thị màn hình chi tiết của lần thanh toán đó cho bạn xem");
			this.vbLine3._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine3.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new global::System.Drawing.Point(3, 126);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(863, 21);
			this.vbLine3.TabIndex = 348;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "Cấu hình thanh toán";
			this.cbomayinphoiBHYT.FormattingEnabled = true;
			this.cbomayinphoiBHYT.Location = new global::System.Drawing.Point(121, 41);
			this.cbomayinphoiBHYT.Name = "cbomayinphoiBHYT";
			this.cbomayinphoiBHYT.Size = new global::System.Drawing.Size(197, 23);
			this.cbomayinphoiBHYT.TabIndex = 340;
			this.label49.BackColor = global::System.Drawing.Color.Transparent;
			this.label49.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label49.Location = new global::System.Drawing.Point(5, 42);
			this.label49.Name = "label49";
			this.label49.Size = new global::System.Drawing.Size(110, 23);
			this.label49.TabIndex = 341;
			this.label49.Text = "Máy in đơn thuốc";
			this.label49.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(6, 15);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(863, 21);
			this.vbLine2.TabIndex = 347;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Cấu hình in ấn";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1234, 736);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_banthuoctaiquay";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Bán thuốc tại quầy";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.ctxBienlai.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.mnuxoabenhnhan.ResumeLayout(false);
			this.pnlTimkiem.ResumeLayout(false);
			this.pnlTimkiem.PerformLayout();
			this.pnlThongtinBN.ResumeLayout(false);
			this.pnlThongtinBN.PerformLayout();
			this.ctxUpdatePrice.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinCanThanhToan).EndInit();
			this.tabThongTinCanThanhToan.ResumeLayout(false);
			this.tabPageThongTinChiTietThanhToan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			this.ctxHuyChietkhau.ResumeLayout(false);
			this.pnlThongtintien.ResumeLayout(false);
			this.pnlThongtintien.PerformLayout();
			this.tabPageThanhtoan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPayment).EndInit();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).EndInit();
			this.TabpageCauhinh.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04002EE5 RID: 12005
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002EE6 RID: 12006
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04002EE7 RID: 12007
		internal global::System.Windows.Forms.Label label32;

		// Token: 0x04002EE8 RID: 12008
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04002EE9 RID: 12009
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04002EEA RID: 12010
		private global::System.Windows.Forms.CheckBox chkCreateDate;

		// Token: 0x04002EEB RID: 12011
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002EEC RID: 12012
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIdBN;

		// Token: 0x04002EED RID: 12013
		public global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04002EEE RID: 12014
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhNhan;

		// Token: 0x04002EEF RID: 12015
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x04002EF0 RID: 12016
		private global::System.Windows.Forms.ContextMenuStrip ctxBienlai;

		// Token: 0x04002EF1 RID: 12017
		private global::System.Windows.Forms.ToolStripMenuItem tsmSuaSoBienLai;

		// Token: 0x04002EF2 RID: 12018
		private global::System.Windows.Forms.ToolStripMenuItem tsmInLaiBienLai;

		// Token: 0x04002EF3 RID: 12019
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04002EF4 RID: 12020
		private global::System.Windows.Forms.ToolStripMenuItem tmsHuyHoaDon;

		// Token: 0x04002EF5 RID: 12021
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002EF6 RID: 12022
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04002EF7 RID: 12023
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002EF8 RID: 12024
		private global::System.Windows.Forms.Panel pnlTimkiem;

		// Token: 0x04002EF9 RID: 12025
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002EFA RID: 12026
		private global::System.Windows.Forms.Panel pnlThongtinBN;

		// Token: 0x04002EFB RID: 12027
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04002EFC RID: 12028
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002EFD RID: 12029
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;

		// Token: 0x04002EFE RID: 12030
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04002EFF RID: 12031
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04002F00 RID: 12032
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04002F01 RID: 12033
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x04002F02 RID: 12034
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04002F03 RID: 12035
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04002F04 RID: 12036
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04002F05 RID: 12037
		private global::Janus.Windows.UI.Tab.UITab tabThongTinCanThanhToan;

		// Token: 0x04002F06 RID: 12038
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x04002F07 RID: 12039
		private global::Janus.Windows.EditControls.UIButton cmdHuyThanhToan;

		// Token: 0x04002F08 RID: 12040
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinChiTietThanhToan;

		// Token: 0x04002F09 RID: 12041
		private global::Janus.Windows.UI.Tab.UITabPage TabpageCauhinh;

		// Token: 0x04002F0A RID: 12042
		private global::System.Windows.Forms.ComboBox cbomayinphoiBHYT;

		// Token: 0x04002F0B RID: 12043
		private global::System.Windows.Forms.Label label49;

		// Token: 0x04002F0C RID: 12044
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002F0D RID: 12045
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoTienCanNop;

		// Token: 0x04002F0E RID: 12046
		private global::System.Windows.Forms.Panel pnlThongtintien;

		// Token: 0x04002F0F RID: 12047
		private global::Janus.Windows.EditControls.UIButton cmdThanhToan;

		// Token: 0x04002F10 RID: 12048
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002F11 RID: 12049
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04002F12 RID: 12050
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x04002F13 RID: 12051
		private global::Janus.Windows.EditControls.UICheckBox chkViewtruockhihuythanhtoan;

		// Token: 0x04002F14 RID: 12052
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanthanhtoan;

		// Token: 0x04002F15 RID: 12053
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanhuythanhtoan;

		// Token: 0x04002F16 RID: 12054
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x04002F17 RID: 12055
		private global::Janus.Windows.EditControls.UICheckBox chkTudonginhoadonsauthanhtoan;

		// Token: 0x04002F18 RID: 12056
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewHoadon;

		// Token: 0x04002F19 RID: 12057
		private global::Janus.Windows.EditControls.UIButton cmdSaveforNext;

		// Token: 0x04002F1A RID: 12058
		private global::Janus.Windows.EditControls.UICheckBox chkHienthiDichvusaukhinhannutthanhtoan;

		// Token: 0x04002F1B RID: 12059
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x04002F1C RID: 12060
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInBienlai;

		// Token: 0x04002F1D RID: 12061
		private global::System.Windows.Forms.ContextMenuStrip ctxUpdatePrice;

		// Token: 0x04002F1E RID: 12062
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdatePrice;

		// Token: 0x04002F1F RID: 12063
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002F20 RID: 12064
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienChietkhau;

		// Token: 0x04002F21 RID: 12065
		private global::System.Windows.Forms.CheckBox chkChietkhauthem;

		// Token: 0x04002F22 RID: 12066
		private global::System.Windows.Forms.ContextMenuStrip ctxHuyChietkhau;

		// Token: 0x04002F23 RID: 12067
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyChietkhau;

		// Token: 0x04002F24 RID: 12068
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04002F25 RID: 12069
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDachietkhau;

		// Token: 0x04002F26 RID: 12070
		private global::Janus.Windows.EditControls.UIButton cmdPrintProperties;

		// Token: 0x04002F27 RID: 12071
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04002F28 RID: 12072
		private global::System.Windows.Forms.ToolStripMenuItem mnuLayhoadondo;

		// Token: 0x04002F29 RID: 12073
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002F2A RID: 12074
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsotiendathu;

		// Token: 0x04002F2B RID: 12075
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002F2C RID: 12076
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04002F2D RID: 12077
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04002F2E RID: 12078
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x04002F2F RID: 12079
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04002F30 RID: 12080
		private global::Janus.Windows.GridEX.EditControls.EditBox txtYear_Of_Birth;

		// Token: 0x04002F31 RID: 12081
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002F32 RID: 12082
		private global::Janus.Windows.EditControls.UIButton uiButton1;

		// Token: 0x04002F33 RID: 12083
		private global::Janus.Windows.EditControls.UICheckBox chkAutoPayment;

		// Token: 0x04002F34 RID: 12084
		private global::Janus.Windows.EditControls.UIButton cmdindonthuoc;

		// Token: 0x04002F35 RID: 12085
		private global::Janus.Windows.EditControls.UIRadioButton radPhongkham;

		// Token: 0x04002F36 RID: 12086
		private global::Janus.Windows.EditControls.UIRadioButton radTaiQuay;

		// Token: 0x04002F37 RID: 12087
		private global::Janus.Windows.EditControls.UIRadioButton radTatca;

		// Token: 0x04002F38 RID: 12088
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaLankham;

		// Token: 0x04002F39 RID: 12089
		internal global::System.Windows.Forms.Label label42;

		// Token: 0x04002F3A RID: 12090
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x04002F3B RID: 12091
		private global::System.Windows.Forms.ComboBox cboStock;

		// Token: 0x04002F3C RID: 12092
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThanhtoan;

		// Token: 0x04002F3D RID: 12093
		private global::System.Windows.Forms.ContextMenuStrip mnuxoabenhnhan;

		// Token: 0x04002F3E RID: 12094
		private global::System.Windows.Forms.ToolStripMenuItem cmdxoabenhnhan;

		// Token: 0x04002F3F RID: 12095
		private global::Janus.Windows.GridEX.GridEX grdPayment;

		// Token: 0x04002F40 RID: 12096
		private global::Janus.Windows.GridEX.GridEX grdThongTinDaThanhToan;

		// Token: 0x04002F41 RID: 12097
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04002F42 RID: 12098
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuChi;

		// Token: 0x04002F43 RID: 12099
		private global::Janus.Windows.EditControls.UIButton cmdLayThongTinDaThanhToan;

		// Token: 0x04002F44 RID: 12100
		private global::Janus.Windows.EditControls.UIButton cmdTraLaiTien;

		// Token: 0x04002F45 RID: 12101
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002F46 RID: 12102
		private global::Janus.Windows.GridEX.EditControls.EditBox txttongtientralai;
	}
}
