namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200012B RID: 299
	public partial class frm_THANHTOAN_NGOAITRU_TRONVIEN : global::System.Windows.Forms.Form
	{
		// Token: 0x060020F0 RID: 8432 RVA: 0x003FBD8C File Offset: 0x003F9F8C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x003FBDC4 File Offset: 0x003F9FC4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_THANHTOAN_NGOAITRU_TRONVIEN));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference2 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column1.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout6 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout7 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.txtTenBenhNhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaLanKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboObjectType_ID = new global::Janus.Windows.EditControls.UIComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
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
			this.pnlTimkiem = new global::System.Windows.Forms.Panel();
			this.uiComboBox1 = new global::Janus.Windows.EditControls.UIComboBox();
			this.label39 = new global::System.Windows.Forms.Label();
			this.pnlThongtinBN = new global::System.Windows.Forms.Panel();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.cmdLaylaiThongTin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCapnhatngayBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.txtDTTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpBHYTFfromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtChanDoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtYear_Of_Birth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.dtpBHYTToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtClinic_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.txtClinic_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtICD = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.ctxUpdatePrice = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuUpdatePrice = new global::System.Windows.Forms.ToolStripMenuItem();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectType_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblBHYT = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.tabThongTinThanhToan = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPagePayment = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdPayment = new global::Janus.Windows.GridEX.GridEX();
			this.tabPagePhieuChi = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdPhieuChi = new global::Janus.Windows.GridEX.GridEX();
			this.tabThongTinCanThanhToan = new global::Janus.Windows.UI.Tab.UITab();
			this.tabpageThongTinThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.uiTabHoadon_chiphi = new global::Janus.Windows.UI.Tab.UITab();
			this.tabpageKCB = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdDSKCB = new global::Janus.Windows.GridEX.GridEX();
			this.pnlSeri = new global::System.Windows.Forms.Panel();
			this.txtSerie = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label44 = new global::System.Windows.Forms.Label();
			this.tabpageHoaDon = new global::Janus.Windows.UI.Tab.UITabPage();
			this.gpThongTinHoaDon = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.cmdDungChuyenCLS = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyenCLS = new global::Janus.Windows.EditControls.UIButton();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtSerieCuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSerieDau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaQuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label43 = new global::System.Windows.Forms.Label();
			this.txtKiHieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label42 = new global::System.Windows.Forms.Label();
			this.txtMauHD = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label41 = new global::System.Windows.Forms.Label();
			this.grdHoaDonCapPhat = new global::Janus.Windows.GridEX.GridEX();
			this.panel5 = new global::System.Windows.Forms.Panel();
			this.pnlBHYT = new global::System.Windows.Forms.Panel();
			this.pnlSuangayinphoi = new global::System.Windows.Forms.Panel();
			this.label17 = new global::System.Windows.Forms.Label();
			this.cmdHuyInPhoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhoi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdCapnhatngayinphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.cmdChuyenDT = new global::Janus.Windows.EditControls.UIButton();
			this.pnlThongtintien = new global::System.Windows.Forms.Panel();
			this.chkTronvien = new global::System.Windows.Forms.CheckBox();
			this.chkLayHoadon = new global::System.Windows.Forms.CheckBox();
			this.cmdHuyThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.label38 = new global::System.Windows.Forms.Label();
			this.cmdInphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDachietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.ctxHuyChietkhau = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuHuyChietkhau = new global::System.Windows.Forms.ToolStripMenuItem();
			this.txtTienChietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkChietkhauthem = new global::System.Windows.Forms.CheckBox();
			this.txtTongtienDCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label37 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtsotiendathu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.txtPtramBHChiTra = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.dtPaymentDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtTongChiPhi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuTuc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoTienCanNop = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtBNPhaiTra = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPhuThu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtBHCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBNCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.grpChucNangThanhToan = new global::Janus.Windows.EditControls.UIGroupBox();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlaiTonghop = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphieuDCT = new global::Janus.Windows.EditControls.UIButton();
			this.tabPageThongTinChiTietThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdThongTinChuaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.tabPageThongTinDaThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdThongTinDaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox7 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdLayThongTinDaThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdTraLaiTien = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInPhieuChi = new global::Janus.Windows.EditControls.UIButton();
			this.TabpageCauhinh = new global::Janus.Windows.UI.Tab.UITabPage();
			this.cmdPrintProperties = new global::Janus.Windows.EditControls.UIButton();
			this.chkPreviewHoadon = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkPreviewInBienlai = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHienthiDichvusaukhinhannutthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdSaveforNext = new global::Janus.Windows.EditControls.UIButton();
			this.chkPreviewInphoiBHYT = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine4 = new global::VNS.UCs.VBLine();
			this.chkTudonginhoadonsauthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cbomayinhoadon = new global::System.Windows.Forms.ComboBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.chkHoixacnhanthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHoixacnhanhuythanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkViewtruockhihuythanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.cmdLuuLai = new global::Janus.Windows.EditControls.UIButton();
			this.chkChanBenhNhan = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblwarningMsg = new global::System.Windows.Forms.Label();
			this.cmdxoa = new global::System.Windows.Forms.Button();
			this.cbomayinphoiBHYT = new global::System.Windows.Forms.ComboBox();
			this.label48 = new global::System.Windows.Forms.Label();
			this.label49 = new global::System.Windows.Forms.Label();
			this.cmdsave = new global::System.Windows.Forms.Button();
			this.txtCanhbao = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.ctxBienlai.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.pnlTimkiem.SuspendLayout();
			this.pnlThongtinBN.SuspendLayout();
			this.ctxUpdatePrice.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinThanhToan).BeginInit();
			this.tabThongTinThanhToan.SuspendLayout();
			this.tabPagePayment.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPayment).BeginInit();
			this.tabPagePhieuChi.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuChi).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinCanThanhToan).BeginInit();
			this.tabThongTinCanThanhToan.SuspendLayout();
			this.tabpageThongTinThanhToan.SuspendLayout();
			this.panel4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTabHoadon_chiphi).BeginInit();
			this.uiTabHoadon_chiphi.SuspendLayout();
			this.tabpageKCB.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDSKCB).BeginInit();
			this.pnlSeri.SuspendLayout();
			this.tabpageHoaDon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.gpThongTinHoaDon).BeginInit();
			this.gpThongTinHoaDon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdHoaDonCapPhat).BeginInit();
			this.panel5.SuspendLayout();
			this.pnlBHYT.SuspendLayout();
			this.pnlSuangayinphoi.SuspendLayout();
			this.pnlThongtintien.SuspendLayout();
			this.ctxHuyChietkhau.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpChucNangThanhToan).BeginInit();
			this.grpChucNangThanhToan.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			this.tabPageThongTinChiTietThanhToan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinChuaThanhToan).BeginInit();
			this.tabPageThongTinDaThanhToan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).BeginInit();
			this.uiGroupBox7.SuspendLayout();
			this.TabpageCauhinh.SuspendLayout();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 703);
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
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1004, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(270, 30);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSearch.Size = new global::System.Drawing.Size(86, 66);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Tìm kiếm thông tin bệnh nhân-Bạn có thể nhấn nút F3 hoặc Ctrl+F để thực hiện tìm kiếm");
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtTenBenhNhan.BackColor = global::System.Drawing.Color.White;
			this.txtTenBenhNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBenhNhan.Location = new global::System.Drawing.Point(89, 75);
			this.txtTenBenhNhan.Name = "txtTenBenhNhan";
			this.txtTenBenhNhan.Size = new global::System.Drawing.Size(177, 21);
			this.txtTenBenhNhan.TabIndex = 1;
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.White;
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(89, 52);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(177, 21);
			this.txtMaLanKham.TabIndex = 0;
			this.txtMaLanKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 53);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(80, 23);
			this.label1.TabIndex = 49;
			this.label1.Text = "Mã lần khám";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboObjectType_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboObjectType_ID.Location = new global::System.Drawing.Point(89, 29);
			this.cboObjectType_ID.Name = "cboObjectType_ID";
			this.cboObjectType_ID.Size = new global::System.Drawing.Size(177, 21);
			this.cboObjectType_ID.TabIndex = 279;
			this.cboObjectType_ID.Text = "Đối tượng";
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(3, 29);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(80, 23);
			this.label6.TabIndex = 272;
			this.label6.Text = "Đối tượng";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label32.AutoSize = true;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(209, 8);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(30, 15);
			this.label32.TabIndex = 3;
			this.label32.Text = "Đến";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(3, 75);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(80, 23);
			this.label3.TabIndex = 270;
			this.label3.Text = "Tên BN:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.Enabled = false;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(244, 6);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 266;
			this.dtToDate.Value = new global::System.DateTime(2011, 10, 19, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.Enabled = false;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(89, 6);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(110, 21);
			this.dtFromDate.TabIndex = 2;
			this.dtFromDate.Value = new global::System.DateTime(2011, 10, 19, 0, 0, 0, 0);
			this.chkCreateDate.Checked = true;
			this.chkCreateDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCreateDate.Location = new global::System.Drawing.Point(3, 8);
			this.chkCreateDate.Name = "chkCreateDate";
			this.chkCreateDate.Size = new global::System.Drawing.Size(80, 22);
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
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(392, 495);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(117, 27);
			this.cmdCauHinh.TabIndex = 28;
			this.cmdCauHinh.Text = "Cấu hình...";
			this.toolTip1.SetToolTip(this.cmdCauHinh, "Cấu hình thông tin thanh toán (more...)");
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Controls.Add(this.pnlTimkiem);
			this.panel1.Controls.Add(this.pnlThongtinBN);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(365, 703);
			this.panel1.TabIndex = 29;
			this.grdList.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.LightGray;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = componentResourceManager.GetString("grdList.BuiltInTextsData");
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
			this.grdList.Location = new global::System.Drawing.Point(0, 102);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.ScrollBars = global::Janus.Windows.GridEX.ScrollBars.Both;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(365, 278);
			this.grdList.TabIndex = 285;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlTimkiem.Controls.Add(this.uiComboBox1);
			this.pnlTimkiem.Controls.Add(this.label39);
			this.pnlTimkiem.Controls.Add(this.cmdSearch);
			this.pnlTimkiem.Controls.Add(this.chkCreateDate);
			this.pnlTimkiem.Controls.Add(this.txtTenBenhNhan);
			this.pnlTimkiem.Controls.Add(this.dtFromDate);
			this.pnlTimkiem.Controls.Add(this.txtMaLanKham);
			this.pnlTimkiem.Controls.Add(this.dtToDate);
			this.pnlTimkiem.Controls.Add(this.label1);
			this.pnlTimkiem.Controls.Add(this.label3);
			this.pnlTimkiem.Controls.Add(this.cboObjectType_ID);
			this.pnlTimkiem.Controls.Add(this.label32);
			this.pnlTimkiem.Controls.Add(this.label6);
			this.pnlTimkiem.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlTimkiem.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTimkiem.Name = "pnlTimkiem";
			this.pnlTimkiem.Size = new global::System.Drawing.Size(365, 102);
			this.pnlTimkiem.TabIndex = 30;
			this.uiComboBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = "-1";
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Chưa thanh toán";
			uicomboBoxItem2.Value = "0";
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Đã thanh toán";
			uicomboBoxItem3.Value = "1";
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Chưa thanh toán hết";
			uicomboBoxItem4.Value = "2";
			this.uiComboBox1.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.uiComboBox1.Location = new global::System.Drawing.Point(89, 99);
			this.uiComboBox1.Name = "uiComboBox1";
			this.uiComboBox1.SelectedIndex = 0;
			this.uiComboBox1.Size = new global::System.Drawing.Size(177, 21);
			this.uiComboBox1.TabIndex = 281;
			this.uiComboBox1.Text = "Tất cả";
			this.uiComboBox1.Visible = false;
			this.label39.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label39.Location = new global::System.Drawing.Point(9, 99);
			this.label39.Name = "label39";
			this.label39.Size = new global::System.Drawing.Size(80, 23);
			this.label39.TabIndex = 280;
			this.label39.Text = "Trạng thái:";
			this.label39.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label39.Visible = false;
			this.pnlThongtinBN.Controls.Add(this.lblMsg);
			this.pnlThongtinBN.Controls.Add(this.label16);
			this.pnlThongtinBN.Controls.Add(this.cmdLaylaiThongTin);
			this.pnlThongtinBN.Controls.Add(this.cmdCapnhatngayBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtDTTT);
			this.pnlThongtinBN.Controls.Add(this.txtDiachiBHYT);
			this.pnlThongtinBN.Controls.Add(this.dtpBHYTFfromDate);
			this.pnlThongtinBN.Controls.Add(this.txtChanDoan);
			this.pnlThongtinBN.Controls.Add(this.txtYear_Of_Birth);
			this.pnlThongtinBN.Controls.Add(this.label23);
			this.pnlThongtinBN.Controls.Add(this.dtpBHYTToDate);
			this.pnlThongtinBN.Controls.Add(this.txtDiaChi);
			this.pnlThongtinBN.Controls.Add(this.label19);
			this.pnlThongtinBN.Controls.Add(this.txtClinic_Name);
			this.pnlThongtinBN.Controls.Add(this.label28);
			this.pnlThongtinBN.Controls.Add(this.label26);
			this.pnlThongtinBN.Controls.Add(this.txtClinic_Code);
			this.pnlThongtinBN.Controls.Add(this.label4);
			this.pnlThongtinBN.Controls.Add(this.label20);
			this.pnlThongtinBN.Controls.Add(this.txtICD);
			this.pnlThongtinBN.Controls.Add(this.txtPtramBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtPatient_ID);
			this.pnlThongtinBN.Controls.Add(this.txtPatient_Code);
			this.pnlThongtinBN.Controls.Add(this.txtObjectType_Name);
			this.pnlThongtinBN.Controls.Add(this.txtObjectType_Code);
			this.pnlThongtinBN.Controls.Add(this.dtInput_Date);
			this.pnlThongtinBN.Controls.Add(this.lblBHYT);
			this.pnlThongtinBN.Controls.Add(this.label30);
			this.pnlThongtinBN.Controls.Add(this.txtSoBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtPatientName);
			this.pnlThongtinBN.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlThongtinBN.Location = new global::System.Drawing.Point(0, 380);
			this.pnlThongtinBN.Name = "pnlThongtinBN";
			this.pnlThongtinBN.Size = new global::System.Drawing.Size(365, 323);
			this.pnlThongtinBN.TabIndex = 31;
			this.lblMsg.BackColor = global::System.Drawing.Color.LightYellow;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Navy;
			this.lblMsg.Location = new global::System.Drawing.Point(0, 299);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(365, 24);
			this.lblMsg.TabIndex = 376;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(5, 159);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(98, 24);
			this.label16.TabIndex = 372;
			this.label16.Text = "Hiệu lực BHYT:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdLaylaiThongTin.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdLaylaiThongTin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLaylaiThongTin.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLaylaiThongTin.Image");
			this.cmdLaylaiThongTin.Location = new global::System.Drawing.Point(-277, 244);
			this.cmdLaylaiThongTin.Name = "cmdLaylaiThongTin";
			this.cmdLaylaiThongTin.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLaylaiThongTin.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdLaylaiThongTin.Size = new global::System.Drawing.Size(39, 27);
			this.cmdLaylaiThongTin.TabIndex = 28;
			this.cmdLaylaiThongTin.Text = "&Lấy  thông tin (F5)";
			this.cmdLaylaiThongTin.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdCapnhatngayBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCapnhatngayBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCapnhatngayBHYT.Image");
			this.cmdCapnhatngayBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCapnhatngayBHYT.Location = new global::System.Drawing.Point(319, 158);
			this.cmdCapnhatngayBHYT.Name = "cmdCapnhatngayBHYT";
			this.cmdCapnhatngayBHYT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdCapnhatngayBHYT.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdCapnhatngayBHYT.Size = new global::System.Drawing.Size(38, 27);
			this.cmdCapnhatngayBHYT.TabIndex = 371;
			this.cmdCapnhatngayBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.txtDTTT.BackColor = global::System.Drawing.Color.White;
			this.txtDTTT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtDTTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDTTT.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDTTT.Location = new global::System.Drawing.Point(4, 134);
			this.txtDTTT.Name = "txtDTTT";
			this.txtDTTT.ReadOnly = true;
			this.txtDTTT.Size = new global::System.Drawing.Size(99, 22);
			this.txtDTTT.TabIndex = 360;
			this.txtDTTT.Text = "Đúng Tuyến";
			this.txtDTTT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(105, 134);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(252, 21);
			this.txtDiachiBHYT.TabIndex = 370;
			this.txtDiachiBHYT.TabStop = false;
			this.txtDiachiBHYT.Text = "Địa chỉ thẻ BHYT";
			this.dtpBHYTFfromDate.Cursor = global::System.Windows.Forms.Cursors.Default;
			this.dtpBHYTFfromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpBHYTFfromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBHYTFfromDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtpBHYTFfromDate.DropDownCalendar.Name = "";
			this.dtpBHYTFfromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBHYTFfromDate.Location = new global::System.Drawing.Point(105, 161);
			this.dtpBHYTFfromDate.Name = "dtpBHYTFfromDate";
			this.dtpBHYTFfromDate.Size = new global::System.Drawing.Size(101, 21);
			this.dtpBHYTFfromDate.TabIndex = 361;
			this.dtpBHYTFfromDate.Tag = "NO";
			this.dtpBHYTFfromDate.Value = new global::System.DateTime(2014, 4, 29, 0, 0, 0, 0);
			this.txtChanDoan.BackColor = global::System.Drawing.Color.White;
			this.txtChanDoan.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtChanDoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan.Location = new global::System.Drawing.Point(109, 250);
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.ReadOnly = true;
			this.txtChanDoan.Size = new global::System.Drawing.Size(319, 21);
			this.txtChanDoan.TabIndex = 25;
			this.txtYear_Of_Birth.BackColor = global::System.Drawing.Color.White;
			this.txtYear_Of_Birth.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtYear_Of_Birth.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYear_Of_Birth.Location = new global::System.Drawing.Point(415, 221);
			this.txtYear_Of_Birth.Name = "txtYear_Of_Birth";
			this.txtYear_Of_Birth.ReadOnly = true;
			this.txtYear_Of_Birth.Size = new global::System.Drawing.Size(47, 21);
			this.txtYear_Of_Birth.TabIndex = 10;
			this.txtYear_Of_Birth.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtYear_Of_Birth.Visible = false;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.Location = new global::System.Drawing.Point(37, 253);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(66, 13);
			this.label23.TabIndex = 26;
			this.label23.Text = "&Chẩn đoán :";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpBHYTToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpBHYTToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBHYTToDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtpBHYTToDate.DropDownCalendar.Name = "";
			this.dtpBHYTToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBHYTToDate.Location = new global::System.Drawing.Point(212, 161);
			this.dtpBHYTToDate.Name = "dtpBHYTToDate";
			this.dtpBHYTToDate.Size = new global::System.Drawing.Size(101, 21);
			this.dtpBHYTToDate.TabIndex = 362;
			this.dtpBHYTToDate.Tag = "NO";
			this.dtpBHYTToDate.Value = new global::System.DateTime(2014, 4, 29, 0, 0, 0, 0);
			this.txtDiaChi.BackColor = global::System.Drawing.Color.White;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(105, 86);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(252, 21);
			this.txtDiaChi.TabIndex = 368;
			this.txtDiaChi.TabStop = false;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(3, 6);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(98, 24);
			this.label19.TabIndex = 7;
			this.label19.Text = "Mã bệnh nhân:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtClinic_Name.BackColor = global::System.Drawing.Color.White;
			this.txtClinic_Name.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtClinic_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtClinic_Name.Location = new global::System.Drawing.Point(161, 223);
			this.txtClinic_Name.Name = "txtClinic_Name";
			this.txtClinic_Name.ReadOnly = true;
			this.txtClinic_Name.Size = new global::System.Drawing.Size(248, 21);
			this.txtClinic_Name.TabIndex = 345;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.Location = new global::System.Drawing.Point(5, 221);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(98, 26);
			this.label28.TabIndex = 342;
			this.label28.Text = "&Nơi KCBBĐ";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.ForeColor = global::System.Drawing.Color.Red;
			this.label26.Location = new global::System.Drawing.Point(9, 188);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(88, 24);
			this.label26.TabIndex = 27;
			this.label26.Text = "ICD-10";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtClinic_Code.BackColor = global::System.Drawing.Color.White;
			this.txtClinic_Code.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtClinic_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtClinic_Code.Location = new global::System.Drawing.Point(109, 223);
			this.txtClinic_Code.Name = "txtClinic_Code";
			this.txtClinic_Code.ReadOnly = true;
			this.txtClinic_Code.Size = new global::System.Drawing.Size(47, 21);
			this.txtClinic_Code.TabIndex = 343;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(-1, 86);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(102, 21);
			this.label4.TabIndex = 369;
			this.label4.Text = "Địa chỉ BN:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(1, 62);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(98, 24);
			this.label20.TabIndex = 5;
			this.label20.Text = "Tên bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtICD.BackColor = global::System.Drawing.Color.White;
			this.txtICD.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtICD.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtICD.ForeColor = global::System.Drawing.Color.Red;
			this.txtICD.Location = new global::System.Drawing.Point(105, 188);
			this.txtICD.Name = "txtICD";
			this.txtICD.ReadOnly = true;
			this.txtICD.Size = new global::System.Drawing.Size(123, 22);
			this.txtICD.TabIndex = 28;
			this.txtPtramBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPtramBHYT.ContextMenuStrip = this.ctxUpdatePrice;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(267, 111);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(90, 21);
			this.txtPtramBHYT.TabIndex = 367;
			this.txtPtramBHYT.Text = "80%";
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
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
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(107, 9);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(123, 21);
			this.txtPatient_ID.TabIndex = 6;
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_Code.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(230, 9);
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.ReadOnly = true;
			this.txtPatient_Code.Size = new global::System.Drawing.Size(127, 21);
			this.txtPatient_Code.TabIndex = 8;
			this.txtObjectType_Name.BackColor = global::System.Drawing.Color.White;
			this.txtObjectType_Name.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(236, 36);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(121, 21);
			this.txtObjectType_Name.TabIndex = 335;
			this.txtObjectType_Name.Text = "BHYT";
			this.txtObjectType_Code.BackColor = global::System.Drawing.Color.White;
			this.txtObjectType_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Code.Location = new global::System.Drawing.Point(234, 188);
			this.txtObjectType_Code.Name = "txtObjectType_Code";
			this.txtObjectType_Code.Size = new global::System.Drawing.Size(47, 21);
			this.txtObjectType_Code.TabIndex = 346;
			this.txtObjectType_Code.Visible = false;
			this.dtInput_Date.BackColor = global::System.Drawing.Color.White;
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DisabledBackColor = global::System.Drawing.Color.WhiteSmoke;
			this.dtInput_Date.DisabledForeColor = global::System.Drawing.Color.Black;
			this.dtInput_Date.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.Enabled = false;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInput_Date.Location = new global::System.Drawing.Point(107, 36);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(123, 21);
			this.dtInput_Date.TabIndex = 36;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.lblBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBHYT.Location = new global::System.Drawing.Point(0, 109);
			this.lblBHYT.Name = "lblBHYT";
			this.lblBHYT.Size = new global::System.Drawing.Size(98, 24);
			this.lblBHYT.TabIndex = 337;
			this.lblBHYT.Text = "Thông tin BHYT:";
			this.lblBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new global::System.Drawing.Point(8, 34);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(90, 24);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày tiếp đón:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtSoBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.Location = new global::System.Drawing.Point(105, 111);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(161, 21);
			this.txtSoBHYT.TabIndex = 336;
			this.txtSoBHYT.Text = "HT3010100100009";
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(105, 62);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(252, 21);
			this.txtPatientName.TabIndex = 334;
			this.txtPatientName.Text = "Nguyễn Thanh Hải";
			this.txtPatientName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.panel2.Controls.Add(this.tabThongTinThanhToan);
			this.panel2.Controls.Add(this.tabThongTinCanThanhToan);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(365, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(639, 703);
			this.panel2.TabIndex = 30;
			this.tabThongTinThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabThongTinThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinThanhToan.Location = new global::System.Drawing.Point(0, 549);
			this.tabThongTinThanhToan.Name = "tabThongTinThanhToan";
			this.tabThongTinThanhToan.Size = new global::System.Drawing.Size(639, 154);
			this.tabThongTinThanhToan.TabIndex = 116;
			this.tabThongTinThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPagePayment,
				this.tabPagePhieuChi
			});
			this.tabThongTinThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Flat;
			this.tabPagePayment.Controls.Add(this.grdPayment);
			this.tabPagePayment.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePayment.Name = "tabPagePayment";
			this.tabPagePayment.Size = new global::System.Drawing.Size(635, 128);
			this.tabPagePayment.TabStop = true;
			this.tabPagePayment.Text = "Thông tin thanh toán (Alt +1)";
			this.grdPayment.AlternatingColors = true;
			this.grdPayment.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdPayment.ContextMenuStrip = this.ctxBienlai;
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdPayment_DesignTimeLayout_Reference_0.Instance");
			janusLayoutReference2.Instance = componentResourceManager.GetObject("grdPayment_DesignTimeLayout_Reference_1.Instance");
			gridEXLayout2.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference,
				janusLayoutReference2
			});
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPayment_DesignTimeLayout.LayoutString");
			this.grdPayment.DesignTimeLayout = gridEXLayout2;
			this.grdPayment.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPayment.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPayment.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPayment.GroupByBoxVisible = false;
			this.grdPayment.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPayment.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPayment.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPayment.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPayment.Location = new global::System.Drawing.Point(0, 0);
			this.grdPayment.Name = "grdPayment";
			this.grdPayment.RecordNavigator = true;
			this.grdPayment.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPayment.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPayment.Size = new global::System.Drawing.Size(635, 128);
			this.grdPayment.TabIndex = 8;
			this.grdPayment.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPayment.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPayment.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPagePhieuChi.Controls.Add(this.grdPhieuChi);
			this.tabPagePhieuChi.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePhieuChi.Name = "tabPagePhieuChi";
			this.tabPagePhieuChi.Size = new global::System.Drawing.Size(646, 142);
			this.tabPagePhieuChi.TabStop = true;
			this.tabPagePhieuChi.TabVisible = false;
			this.tabPagePhieuChi.Text = "Trả lại tiền (Phiếu chi)  (Alt + 2)";
			this.grdPhieuChi.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdPhieuChi.AlternatingColors = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdPhieuChi_DesignTimeLayout.LayoutString");
			this.grdPhieuChi.DesignTimeLayout = gridEXLayout3;
			this.grdPhieuChi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuChi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdPhieuChi.GroupByBoxVisible = false;
			this.grdPhieuChi.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieuChi.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPhieuChi.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPhieuChi.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuChi.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuChi.Location = new global::System.Drawing.Point(0, 0);
			this.grdPhieuChi.Name = "grdPhieuChi";
			this.grdPhieuChi.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuChi.Size = new global::System.Drawing.Size(646, 142);
			this.grdPhieuChi.TabIndex = 9;
			this.grdPhieuChi.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.grdPhieuChi.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieuChi.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabThongTinCanThanhToan.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.tabThongTinCanThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinCanThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.tabThongTinCanThanhToan.Name = "tabThongTinCanThanhToan";
			this.tabThongTinCanThanhToan.Size = new global::System.Drawing.Size(639, 549);
			this.tabThongTinCanThanhToan.TabIndex = 115;
			this.tabThongTinCanThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabpageThongTinThanhToan,
				this.tabPageThongTinChiTietThanhToan,
				this.tabPageThongTinDaThanhToan,
				this.TabpageCauhinh
			});
			this.tabThongTinCanThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.tabpageThongTinThanhToan.Controls.Add(this.panel4);
			this.tabpageThongTinThanhToan.Controls.Add(this.pnlThongtintien);
			this.tabpageThongTinThanhToan.Controls.Add(this.grpChucNangThanhToan);
			this.tabpageThongTinThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageThongTinThanhToan.Name = "tabpageThongTinThanhToan";
			this.tabpageThongTinThanhToan.Size = new global::System.Drawing.Size(637, 525);
			this.tabpageThongTinThanhToan.TabStop = true;
			this.tabpageThongTinThanhToan.Text = "Thông tin tổng hợp";
			this.panel4.Controls.Add(this.uiTabHoadon_chiphi);
			this.panel4.Controls.Add(this.panel5);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(307, 525);
			this.panel4.TabIndex = 363;
			this.uiTabHoadon_chiphi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTabHoadon_chiphi.Location = new global::System.Drawing.Point(0, 0);
			this.uiTabHoadon_chiphi.Name = "uiTabHoadon_chiphi";
			this.uiTabHoadon_chiphi.Size = new global::System.Drawing.Size(307, 380);
			this.uiTabHoadon_chiphi.TabIndex = 363;
			this.uiTabHoadon_chiphi.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabpageKCB,
				this.tabpageHoaDon
			});
			this.uiTabHoadon_chiphi.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Flat;
			this.tabpageKCB.Controls.Add(this.grdDSKCB);
			this.tabpageKCB.Controls.Add(this.pnlSeri);
			this.tabpageKCB.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageKCB.Name = "tabpageKCB";
			this.tabpageKCB.Size = new global::System.Drawing.Size(303, 354);
			this.tabpageKCB.TabStop = true;
			this.tabpageKCB.Text = "Chi phí";
			this.tabpageKCB.ToolTipText = "Nhấn phím tắt F8 để chọn Thông tin Khám chữa bệnh";
			this.grdDSKCB.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdDSKCB.ColumnAutoResize = true;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdDSKCB_DesignTimeLayout.LayoutString");
			this.grdDSKCB.DesignTimeLayout = gridEXLayout4;
			this.grdDSKCB.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDSKCB.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdDSKCB.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdDSKCB.GroupByBoxVisible = false;
			this.grdDSKCB.Location = new global::System.Drawing.Point(0, 0);
			this.grdDSKCB.Name = "grdDSKCB";
			this.grdDSKCB.Size = new global::System.Drawing.Size(303, 305);
			this.grdDSKCB.TabIndex = 2;
			this.toolTip1.SetToolTip(this.grdDSKCB, "Danh sách các loại chi phí khám chữa bệnh. Có thể nhấn F2 để xem chi tiết");
			this.grdDSKCB.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDSKCB.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdDSKCB.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDSKCB.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlSeri.Controls.Add(this.txtSerie);
			this.pnlSeri.Controls.Add(this.label44);
			this.pnlSeri.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlSeri.Location = new global::System.Drawing.Point(0, 305);
			this.pnlSeri.Name = "pnlSeri";
			this.pnlSeri.Size = new global::System.Drawing.Size(303, 49);
			this.pnlSeri.TabIndex = 1;
			this.txtSerie.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSerie.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSerie.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtSerie.Location = new global::System.Drawing.Point(80, 14);
			this.txtSerie.Name = "txtSerie";
			this.txtSerie.Size = new global::System.Drawing.Size(211, 29);
			this.txtSerie.TabIndex = 41;
			this.txtSerie.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerie.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label44.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label44.AutoSize = true;
			this.label44.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label44.Location = new global::System.Drawing.Point(4, 16);
			this.label44.Name = "label44";
			this.label44.Size = new global::System.Drawing.Size(58, 22);
			this.label44.TabIndex = 40;
			this.label44.Text = "Serie";
			this.tabpageHoaDon.Controls.Add(this.gpThongTinHoaDon);
			this.tabpageHoaDon.Controls.Add(this.grdHoaDonCapPhat);
			this.tabpageHoaDon.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageHoaDon.Name = "tabpageHoaDon";
			this.tabpageHoaDon.Size = new global::System.Drawing.Size(313, 312);
			this.tabpageHoaDon.TabStop = true;
			this.tabpageHoaDon.Text = "Hóa đơn đỏ";
			this.tabpageHoaDon.ToolTipText = "Nhấn phím tắt F7 để chọn Thông tin hóa đơn";
			this.gpThongTinHoaDon.AutoScroll = true;
			this.gpThongTinHoaDon.Controls.Add(this.label18);
			this.gpThongTinHoaDon.Controls.Add(this.cmdDungChuyenCLS);
			this.gpThongTinHoaDon.Controls.Add(this.cmdChuyenCLS);
			this.gpThongTinHoaDon.Controls.Add(this.label22);
			this.gpThongTinHoaDon.Controls.Add(this.txtSerieCuoi);
			this.gpThongTinHoaDon.Controls.Add(this.txtSerieDau);
			this.gpThongTinHoaDon.Controls.Add(this.txtMaQuyen);
			this.gpThongTinHoaDon.Controls.Add(this.label43);
			this.gpThongTinHoaDon.Controls.Add(this.txtKiHieu);
			this.gpThongTinHoaDon.Controls.Add(this.label42);
			this.gpThongTinHoaDon.Controls.Add(this.txtMauHD);
			this.gpThongTinHoaDon.Controls.Add(this.label41);
			this.gpThongTinHoaDon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gpThongTinHoaDon.Location = new global::System.Drawing.Point(0, 124);
			this.gpThongTinHoaDon.Name = "gpThongTinHoaDon";
			this.gpThongTinHoaDon.Size = new global::System.Drawing.Size(313, 188);
			this.gpThongTinHoaDon.TabIndex = 360;
			this.gpThongTinHoaDon.Text = "Thông tin hóa đơn";
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(10, 129);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(79, 15);
			this.label18.TabIndex = 55;
			this.label18.Text = "Serie cuối";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdDungChuyenCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDungChuyenCLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDungChuyenCLS.Image");
			this.cmdDungChuyenCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDungChuyenCLS.Location = new global::System.Drawing.Point(265, 120);
			this.cmdDungChuyenCLS.Name = "cmdDungChuyenCLS";
			this.cmdDungChuyenCLS.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdDungChuyenCLS.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdDungChuyenCLS.Size = new global::System.Drawing.Size(10, 26);
			this.cmdDungChuyenCLS.TabIndex = 54;
			this.cmdDungChuyenCLS.Text = "Dừng chuyển";
			this.cmdDungChuyenCLS.TextVerticalAlignment = global::Janus.Windows.EditControls.TextAlignment.Near;
			this.cmdDungChuyenCLS.Visible = false;
			this.cmdDungChuyenCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdChuyenCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenCLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenCLS.Image");
			this.cmdChuyenCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdChuyenCLS.Location = new global::System.Drawing.Point(253, 120);
			this.cmdChuyenCLS.Name = "cmdChuyenCLS";
			this.cmdChuyenCLS.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdChuyenCLS.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdChuyenCLS.Size = new global::System.Drawing.Size(10, 26);
			this.cmdChuyenCLS.TabIndex = 53;
			this.cmdChuyenCLS.Text = "&Chuyển CLS";
			this.cmdChuyenCLS.ToolTipText = "Phím tắt Ctrl + T";
			this.cmdChuyenCLS.Visible = false;
			this.cmdChuyenCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(10, 100);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(79, 15);
			this.label22.TabIndex = 50;
			this.label22.Text = "Serie Đầu";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSerieCuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerieCuoi.Location = new global::System.Drawing.Point(96, 123);
			this.txtSerieCuoi.Name = "txtSerieCuoi";
			this.txtSerieCuoi.ReadOnly = true;
			this.txtSerieCuoi.Size = new global::System.Drawing.Size(206, 21);
			this.txtSerieCuoi.TabIndex = 49;
			this.txtSerieDau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerieDau.Location = new global::System.Drawing.Point(96, 97);
			this.txtSerieDau.Name = "txtSerieDau";
			this.txtSerieDau.ReadOnly = true;
			this.txtSerieDau.Size = new global::System.Drawing.Size(206, 21);
			this.txtSerieDau.TabIndex = 48;
			this.txtMaQuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQuyen.Location = new global::System.Drawing.Point(96, 71);
			this.txtMaQuyen.Name = "txtMaQuyen";
			this.txtMaQuyen.ReadOnly = true;
			this.txtMaQuyen.Size = new global::System.Drawing.Size(207, 21);
			this.txtMaQuyen.TabIndex = 39;
			this.label43.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label43.Location = new global::System.Drawing.Point(10, 74);
			this.label43.Name = "label43";
			this.label43.Size = new global::System.Drawing.Size(79, 15);
			this.label43.TabIndex = 38;
			this.label43.Text = "Mã quyển";
			this.label43.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKiHieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKiHieu.Location = new global::System.Drawing.Point(96, 45);
			this.txtKiHieu.Name = "txtKiHieu";
			this.txtKiHieu.ReadOnly = true;
			this.txtKiHieu.Size = new global::System.Drawing.Size(207, 21);
			this.txtKiHieu.TabIndex = 37;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.Location = new global::System.Drawing.Point(10, 48);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(79, 15);
			this.label42.TabIndex = 36;
			this.label42.Text = "Ký hiệu";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMauHD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauHD.Location = new global::System.Drawing.Point(96, 19);
			this.txtMauHD.Name = "txtMauHD";
			this.txtMauHD.ReadOnly = true;
			this.txtMauHD.Size = new global::System.Drawing.Size(207, 21);
			this.txtMauHD.TabIndex = 35;
			this.label41.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label41.Location = new global::System.Drawing.Point(10, 22);
			this.label41.Name = "label41";
			this.label41.Size = new global::System.Drawing.Size(79, 15);
			this.label41.TabIndex = 34;
			this.label41.Text = "Mẫu hóa đơn";
			this.label41.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grdHoaDonCapPhat.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdHoaDonCapPhat.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			gridEXLayout5.LayoutString = componentResourceManager.GetString("grdHoaDonCapPhat_DesignTimeLayout.LayoutString");
			this.grdHoaDonCapPhat.DesignTimeLayout = gridEXLayout5;
			this.grdHoaDonCapPhat.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdHoaDonCapPhat.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdHoaDonCapPhat.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdHoaDonCapPhat.GroupByBoxVisible = false;
			this.grdHoaDonCapPhat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdHoaDonCapPhat.Location = new global::System.Drawing.Point(0, 0);
			this.grdHoaDonCapPhat.Name = "grdHoaDonCapPhat";
			this.grdHoaDonCapPhat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdHoaDonCapPhat.Size = new global::System.Drawing.Size(313, 124);
			this.grdHoaDonCapPhat.TabIndex = 49;
			this.grdHoaDonCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel5.Controls.Add(this.pnlBHYT);
			this.panel5.Controls.Add(this.cmdChuyenDT);
			this.panel5.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel5.Location = new global::System.Drawing.Point(0, 380);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(307, 145);
			this.panel5.TabIndex = 362;
			this.pnlBHYT.Controls.Add(this.pnlSuangayinphoi);
			this.pnlBHYT.Controls.Add(this.lblMessage);
			this.pnlBHYT.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBHYT.Location = new global::System.Drawing.Point(0, 42);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new global::System.Drawing.Size(307, 103);
			this.pnlBHYT.TabIndex = 367;
			this.pnlSuangayinphoi.Controls.Add(this.label17);
			this.pnlSuangayinphoi.Controls.Add(this.cmdHuyInPhoiBHYT);
			this.pnlSuangayinphoi.Controls.Add(this.dtNgayInPhoi);
			this.pnlSuangayinphoi.Controls.Add(this.cmdCapnhatngayinphoiBHYT);
			this.pnlSuangayinphoi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlSuangayinphoi.Location = new global::System.Drawing.Point(0, 0);
			this.pnlSuangayinphoi.Name = "pnlSuangayinphoi";
			this.pnlSuangayinphoi.Size = new global::System.Drawing.Size(307, 67);
			this.pnlSuangayinphoi.TabIndex = 368;
			this.label17.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(4, 38);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(97, 24);
			this.label17.TabIndex = 358;
			this.label17.Text = "Ngày in phôi:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdHuyInPhoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuyInPhoiBHYT.Enabled = false;
			this.cmdHuyInPhoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyInPhoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyInPhoiBHYT.Image");
			this.cmdHuyInPhoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyInPhoiBHYT.Location = new global::System.Drawing.Point(226, 36);
			this.cmdHuyInPhoiBHYT.Name = "cmdHuyInPhoiBHYT";
			this.cmdHuyInPhoiBHYT.Size = new global::System.Drawing.Size(38, 27);
			this.cmdHuyInPhoiBHYT.TabIndex = 356;
			this.toolTip1.SetToolTip(this.cmdHuyInPhoiBHYT, "Nhấn vào đây để hủy thông tin in phôi BHYT");
			this.dtNgayInPhoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhoi.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhoi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhoi.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtNgayInPhoi.DropDownCalendar.Name = "";
			this.dtNgayInPhoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayInPhoi.IsNullDate = true;
			this.dtNgayInPhoi.Location = new global::System.Drawing.Point(107, 39);
			this.dtNgayInPhoi.Name = "dtNgayInPhoi";
			this.dtNgayInPhoi.Size = new global::System.Drawing.Size(109, 21);
			this.dtNgayInPhoi.TabIndex = 355;
			this.cmdCapnhatngayinphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdCapnhatngayinphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdCapnhatngayinphoiBHYT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCapnhatngayinphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCapnhatngayinphoiBHYT.Image");
			this.cmdCapnhatngayinphoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCapnhatngayinphoiBHYT.Location = new global::System.Drawing.Point(266, 36);
			this.cmdCapnhatngayinphoiBHYT.Name = "cmdCapnhatngayinphoiBHYT";
			this.cmdCapnhatngayinphoiBHYT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdCapnhatngayinphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdCapnhatngayinphoiBHYT.Size = new global::System.Drawing.Size(38, 27);
			this.cmdCapnhatngayinphoiBHYT.TabIndex = 357;
			this.toolTip1.SetToolTip(this.cmdCapnhatngayinphoiBHYT, "Nhấn vào đây để lưu lại thông tin ngày in phôi BHYT");
			this.cmdCapnhatngayinphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.lblMessage.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.lblMessage.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.Location = new global::System.Drawing.Point(0, 67);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(307, 36);
			this.lblMessage.TabIndex = 21;
			this.lblMessage.Text = "In phôi BHYT bởi Nguyễn Thu Hằng lúc 01/01/2050 19:17:26";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblMessage.Visible = false;
			this.cmdChuyenDT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdChuyenDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenDT.Location = new global::System.Drawing.Point(7, 4);
			this.cmdChuyenDT.Name = "cmdChuyenDT";
			this.cmdChuyenDT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdChuyenDT.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdChuyenDT.Size = new global::System.Drawing.Size(112, 37);
			this.cmdChuyenDT.TabIndex = 359;
			this.cmdChuyenDT.Text = "Chuyển đối tượng";
			this.cmdChuyenDT.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.pnlThongtintien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlThongtintien.Controls.Add(this.chkTronvien);
			this.pnlThongtintien.Controls.Add(this.chkLayHoadon);
			this.pnlThongtintien.Controls.Add(this.cmdHuyThanhToan);
			this.pnlThongtintien.Controls.Add(this.label38);
			this.pnlThongtintien.Controls.Add(this.cmdInphoiBHYT);
			this.pnlThongtintien.Controls.Add(this.label2);
			this.pnlThongtintien.Controls.Add(this.txtDachietkhau);
			this.pnlThongtintien.Controls.Add(this.txtTienChietkhau);
			this.pnlThongtintien.Controls.Add(this.chkChietkhauthem);
			this.pnlThongtintien.Controls.Add(this.txtTongtienDCT);
			this.pnlThongtintien.Controls.Add(this.label37);
			this.pnlThongtintien.Controls.Add(this.label9);
			this.pnlThongtintien.Controls.Add(this.txtsotiendathu);
			this.pnlThongtintien.Controls.Add(this.cmdThanhToan);
			this.pnlThongtintien.Controls.Add(this.txtPtramBHChiTra);
			this.pnlThongtintien.Controls.Add(this.label12);
			this.pnlThongtintien.Controls.Add(this.dtPaymentDate);
			this.pnlThongtintien.Controls.Add(this.label8);
			this.pnlThongtintien.Controls.Add(this.label5);
			this.pnlThongtintien.Controls.Add(this.txtTongChiPhi);
			this.pnlThongtintien.Controls.Add(this.txtTuTuc);
			this.pnlThongtintien.Controls.Add(this.txtSoTienCanNop);
			this.pnlThongtintien.Controls.Add(this.label11);
			this.pnlThongtintien.Controls.Add(this.label10);
			this.pnlThongtintien.Controls.Add(this.txtBNPhaiTra);
			this.pnlThongtintien.Controls.Add(this.txtPhuThu);
			this.pnlThongtintien.Controls.Add(this.label14);
			this.pnlThongtintien.Controls.Add(this.label13);
			this.pnlThongtintien.Controls.Add(this.txtBHCT);
			this.pnlThongtintien.Controls.Add(this.txtBNCT);
			this.pnlThongtintien.Controls.Add(this.label15);
			this.pnlThongtintien.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.pnlThongtintien.Location = new global::System.Drawing.Point(307, 0);
			this.pnlThongtintien.Name = "pnlThongtintien";
			this.pnlThongtintien.Size = new global::System.Drawing.Size(330, 525);
			this.pnlThongtintien.TabIndex = 362;
			this.chkTronvien.Enabled = false;
			this.chkTronvien.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTronvien.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.chkTronvien.Location = new global::System.Drawing.Point(154, 370);
			this.chkTronvien.Name = "chkTronvien";
			this.chkTronvien.Size = new global::System.Drawing.Size(164, 42);
			this.chkTronvien.TabIndex = 380;
			this.chkTronvien.Text = "Bỏ viện?";
			this.toolTip1.SetToolTip(this.chkTronvien, "Check vào đây để đánh dấu Bệnh nhân bỏ viện. Bỏ check để đánh dấu Bệnh nhân quay lại viện thanh toán");
			this.chkTronvien.UseVisualStyleBackColor = true;
			this.chkLayHoadon.Enabled = false;
			this.chkLayHoadon.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLayHoadon.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.chkLayHoadon.Location = new global::System.Drawing.Point(17, 392);
			this.chkLayHoadon.Name = "chkLayHoadon";
			this.chkLayHoadon.Size = new global::System.Drawing.Size(14, 20);
			this.chkLayHoadon.TabIndex = 379;
			this.chkLayHoadon.Text = "Lấy &hóa đơn đỏ?";
			this.toolTip1.SetToolTip(this.chkLayHoadon, "Nhấn vào đây nếu muốn lấy seri hóa đơn đỏ hiện tại cho lần thanh toán này");
			this.chkLayHoadon.UseVisualStyleBackColor = true;
			this.cmdHuyThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuyThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyThanhToan.Image");
			this.cmdHuyThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyThanhToan.Location = new global::System.Drawing.Point(5, 485);
			this.cmdHuyThanhToan.Name = "cmdHuyThanhToan";
			this.cmdHuyThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdHuyThanhToan.Office2007CustomColor = global::System.Drawing.Color.Yellow;
			this.cmdHuyThanhToan.Size = new global::System.Drawing.Size(10, 35);
			this.cmdHuyThanhToan.TabIndex = 18;
			this.cmdHuyThanhToan.Text = "Hủy thanh toán";
			this.toolTip1.SetToolTip(this.cmdHuyThanhToan, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.label38.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label38.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label38.Location = new global::System.Drawing.Point(0, 274);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(143, 24);
			this.label38.TabIndex = 378;
			this.label38.Text = "Đã chiết khấu:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdInphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphoiBHYT.Image");
			this.cmdInphoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphoiBHYT.Location = new global::System.Drawing.Point(55, 485);
			this.cmdInphoiBHYT.Name = "cmdInphoiBHYT";
			this.cmdInphoiBHYT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphoiBHYT.Size = new global::System.Drawing.Size(130, 35);
			this.cmdInphoiBHYT.TabIndex = 13;
			this.cmdInphoiBHYT.Text = "In phôi BHYT";
			this.toolTip1.SetToolTip(this.cmdInphoiBHYT, "Nhấn vào đây để in phôi BHYT");
			this.label2.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = global::System.Drawing.Color.Green;
			this.label2.Location = new global::System.Drawing.Point(0, 307);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(143, 24);
			this.label2.TabIndex = 375;
			this.label2.Text = "Sẽ chiết khấu:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDachietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDachietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtDachietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtDachietkhau.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDachietkhau.Location = new global::System.Drawing.Point(154, 270);
			this.txtDachietkhau.Name = "txtDachietkhau";
			this.txtDachietkhau.ReadOnly = true;
			this.txtDachietkhau.Size = new global::System.Drawing.Size(167, 29);
			this.txtDachietkhau.TabIndex = 377;
			this.txtDachietkhau.Tag = "NO";
			this.txtDachietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtDachietkhau, "Tổng tiền chiết khấu");
			this.txtDachietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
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
			this.txtTienChietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTienChietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtTienChietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtTienChietkhau.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtTienChietkhau.Location = new global::System.Drawing.Point(154, 303);
			this.txtTienChietkhau.Name = "txtTienChietkhau";
			this.txtTienChietkhau.ReadOnly = true;
			this.txtTienChietkhau.Size = new global::System.Drawing.Size(167, 29);
			this.txtTienChietkhau.TabIndex = 374;
			this.txtTienChietkhau.Tag = "NO";
			this.txtTienChietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtTienChietkhau, "Tổng tiền chiết khấu");
			this.txtTienChietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.chkChietkhauthem.Enabled = false;
			this.chkChietkhauthem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChietkhauthem.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkChietkhauthem.Location = new global::System.Drawing.Point(17, 366);
			this.chkChietkhauthem.Name = "chkChietkhauthem";
			this.chkChietkhauthem.Size = new global::System.Drawing.Size(18, 20);
			this.chkChietkhauthem.TabIndex = 376;
			this.chkChietkhauthem.Text = "&Chiết khấu thêm?";
			this.toolTip1.SetToolTip(this.chkChietkhauthem, "Nhấn vào đây nếu muốn chiết khấu theo toàn hóa đơn");
			this.chkChietkhauthem.UseVisualStyleBackColor = true;
			this.txtTongtienDCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongtienDCT.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTongtienDCT.Location = new global::System.Drawing.Point(154, 55);
			this.txtTongtienDCT.Name = "txtTongtienDCT";
			this.txtTongtienDCT.Size = new global::System.Drawing.Size(167, 23);
			this.txtTongtienDCT.TabIndex = 373;
			this.txtTongtienDCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.Location = new global::System.Drawing.Point(0, 52);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(143, 24);
			this.label37.TabIndex = 372;
			this.label37.Text = "Tổng tiền Đồng chi trả";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label9.Location = new global::System.Drawing.Point(0, 243);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 24);
			this.label9.TabIndex = 371;
			this.label9.Text = "Đã thu:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtsotiendathu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsotiendathu.BackColor = global::System.Drawing.Color.White;
			this.txtsotiendathu.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtsotiendathu.Location = new global::System.Drawing.Point(154, 238);
			this.txtsotiendathu.Name = "txtsotiendathu";
			this.txtsotiendathu.ReadOnly = true;
			this.txtsotiendathu.Size = new global::System.Drawing.Size(167, 29);
			this.txtsotiendathu.TabIndex = 370;
			this.txtsotiendathu.Tag = "NO";
			this.txtsotiendathu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtsotiendathu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThanhToan.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdThanhToan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThanhToan.Image");
			this.cmdThanhToan.Location = new global::System.Drawing.Point(191, 485);
			this.cmdThanhToan.Name = "cmdThanhToan";
			this.cmdThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdThanhToan.Office2007CustomColor = global::System.Drawing.Color.Red;
			this.cmdThanhToan.Size = new global::System.Drawing.Size(130, 35);
			this.cmdThanhToan.TabIndex = 369;
			this.cmdThanhToan.Text = "Cập nhật";
			this.cmdThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtPtramBHChiTra.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPtramBHChiTra.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHChiTra.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPtramBHChiTra.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtPtramBHChiTra.Location = new global::System.Drawing.Point(154, 80);
			this.txtPtramBHChiTra.Name = "txtPtramBHChiTra";
			this.txtPtramBHChiTra.ReadOnly = true;
			this.txtPtramBHChiTra.Size = new global::System.Drawing.Size(56, 23);
			this.txtPtramBHChiTra.TabIndex = 368;
			this.txtPtramBHChiTra.Text = "100%";
			this.txtPtramBHChiTra.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Navy;
			this.label12.Location = new global::System.Drawing.Point(0, 5);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(143, 24);
			this.label12.TabIndex = 27;
			this.label12.Text = "Ngày thanh toán:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtPaymentDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtPaymentDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtPaymentDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtPaymentDate.DropDownCalendar.Name = "";
			this.dtPaymentDate.Enabled = false;
			this.dtPaymentDate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtPaymentDate.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.dtPaymentDate.Location = new global::System.Drawing.Point(154, 6);
			this.dtPaymentDate.Name = "dtPaymentDate";
			this.dtPaymentDate.ShowUpDown = true;
			this.dtPaymentDate.Size = new global::System.Drawing.Size(168, 22);
			this.dtPaymentDate.TabIndex = 363;
			this.dtPaymentDate.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(0, 27);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(143, 24);
			this.label8.TabIndex = 0;
			this.label8.Text = "Tổng tiền ";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(0, 339);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(143, 24);
			this.label5.TabIndex = 353;
			this.label5.Text = "BN Nộp tiền:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTongChiPhi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongChiPhi.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTongChiPhi.Location = new global::System.Drawing.Point(154, 30);
			this.txtTongChiPhi.Name = "txtTongChiPhi";
			this.txtTongChiPhi.Size = new global::System.Drawing.Size(167, 23);
			this.txtTongChiPhi.TabIndex = 337;
			this.txtTongChiPhi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTuTuc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTuTuc.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtTuTuc.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuTuc.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTuTuc.Location = new global::System.Drawing.Point(154, 172);
			this.txtTuTuc.Name = "txtTuTuc";
			this.txtTuTuc.Size = new global::System.Drawing.Size(167, 29);
			this.txtTuTuc.TabIndex = 343;
			this.txtTuTuc.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSoTienCanNop.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoTienCanNop.BackColor = global::System.Drawing.Color.White;
			this.txtSoTienCanNop.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoTienCanNop.ForeColor = global::System.Drawing.Color.Red;
			this.txtSoTienCanNop.Location = new global::System.Drawing.Point(154, 335);
			this.txtSoTienCanNop.Name = "txtSoTienCanNop";
			this.txtSoTienCanNop.ReadOnly = true;
			this.txtSoTienCanNop.Size = new global::System.Drawing.Size(167, 29);
			this.txtSoTienCanNop.TabIndex = 351;
			this.txtSoTienCanNop.Tag = "NO";
			this.txtSoTienCanNop.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSoTienCanNop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(0, 174);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(143, 24);
			this.label11.TabIndex = 342;
			this.label11.Text = "Tự túc (3):";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(0, 144);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(143, 24);
			this.label10.TabIndex = 340;
			this.label10.Text = "Phụ thu (2):";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBNPhaiTra.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBNPhaiTra.BackColor = global::System.Drawing.Color.White;
			this.txtBNPhaiTra.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNPhaiTra.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNPhaiTra.Location = new global::System.Drawing.Point(154, 206);
			this.txtBNPhaiTra.Name = "txtBNPhaiTra";
			this.txtBNPhaiTra.Size = new global::System.Drawing.Size(167, 29);
			this.txtBNPhaiTra.TabIndex = 347;
			this.txtBNPhaiTra.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBNPhaiTra.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPhuThu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPhuThu.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtPhuThu.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuThu.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtPhuThu.Location = new global::System.Drawing.Point(154, 141);
			this.txtPhuThu.Name = "txtPhuThu";
			this.txtPhuThu.Size = new global::System.Drawing.Size(167, 29);
			this.txtPhuThu.TabIndex = 341;
			this.txtPhuThu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label14.Location = new global::System.Drawing.Point(0, 206);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(143, 31);
			this.label14.TabIndex = 346;
			this.label14.Text = "Tổng bệnh nhân trả (1+2+3):";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(0, 113);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(143, 24);
			this.label13.TabIndex = 344;
			this.label13.Text = "Bệnh nhân chi trả (1):";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBHCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBHCT.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBHCT.Location = new global::System.Drawing.Point(216, 80);
			this.txtBHCT.Name = "txtBHCT";
			this.txtBHCT.Size = new global::System.Drawing.Size(105, 23);
			this.txtBHCT.TabIndex = 349;
			this.txtBHCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBNCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBNCT.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtBNCT.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBNCT.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNCT.Location = new global::System.Drawing.Point(154, 111);
			this.txtBNCT.Name = "txtBNCT";
			this.txtBNCT.Size = new global::System.Drawing.Size(167, 29);
			this.txtBNCT.TabIndex = 345;
			this.txtBNCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(0, 78);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(143, 24);
			this.label15.TabIndex = 348;
			this.label15.Text = "BHYT chi trả :";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grpChucNangThanhToan.Controls.Add(this.flowLayoutPanel1);
			this.grpChucNangThanhToan.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grpChucNangThanhToan.Location = new global::System.Drawing.Point(0, 525);
			this.grpChucNangThanhToan.Name = "grpChucNangThanhToan";
			this.grpChucNangThanhToan.Size = new global::System.Drawing.Size(637, 0);
			this.grpChucNangThanhToan.TabIndex = 355;
			this.grpChucNangThanhToan.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.flowLayoutPanel1.Controls.Add(this.cmdInhoadon);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlai);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlaiTonghop);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphieuDCT);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(45, 8);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(589, 0);
			this.flowLayoutPanel1.TabIndex = 22;
			this.flowLayoutPanel1.Visible = false;
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInhoadon.Location = new global::System.Drawing.Point(479, 3);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInhoadon.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInhoadon.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInhoadon.TabIndex = 19;
			this.cmdInhoadon.Text = "In hóa đơn";
			this.toolTip1.SetToolTip(this.cmdInhoadon, "Nhấn vào đây để in hóa đơn");
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlai.Location = new global::System.Drawing.Point(366, 3);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlai.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlai.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInBienlai.TabIndex = 21;
			this.cmdInBienlai.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInBienlai, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInBienlaiTonghop.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlaiTonghop.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlaiTonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlaiTonghop.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlaiTonghop.Image");
			this.cmdInBienlaiTonghop.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlaiTonghop.Location = new global::System.Drawing.Point(253, 3);
			this.cmdInBienlaiTonghop.Name = "cmdInBienlaiTonghop";
			this.cmdInBienlaiTonghop.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlaiTonghop.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlaiTonghop.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInBienlaiTonghop.TabIndex = 20;
			this.cmdInBienlaiTonghop.Text = "In tổng hợp";
			this.toolTip1.SetToolTip(this.cmdInBienlaiTonghop, "Nhấn vào đây để in biên lai tổng hợp của tất cả các lần thanh toán");
			this.cmdInphieuDCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphieuDCT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphieuDCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphieuDCT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieuDCT.Image");
			this.cmdInphieuDCT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphieuDCT.Location = new global::System.Drawing.Point(130, 3);
			this.cmdInphieuDCT.Name = "cmdInphieuDCT";
			this.cmdInphieuDCT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInphieuDCT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphieuDCT.Size = new global::System.Drawing.Size(117, 27);
			this.cmdInphieuDCT.TabIndex = 22;
			this.cmdInphieuDCT.Text = "In phiếu ĐCT";
			this.toolTip1.SetToolTip(this.cmdInphieuDCT, "Nhấn vào đây để in phiếu Đồng chi trả cho Bệnh nhân");
			this.tabPageThongTinChiTietThanhToan.Controls.Add(this.grdThongTinChuaThanhToan);
			this.tabPageThongTinChiTietThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinChiTietThanhToan.Name = "tabPageThongTinChiTietThanhToan";
			this.tabPageThongTinChiTietThanhToan.Size = new global::System.Drawing.Size(637, 525);
			this.tabPageThongTinChiTietThanhToan.TabStop = true;
			this.tabPageThongTinChiTietThanhToan.Text = "Thông tin Chi tiết";
			this.grdThongTinChuaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdThongTinChuaThanhToan.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			this.grdThongTinChuaThanhToan.ContextMenuStrip = this.ctxHuyChietkhau;
			gridEXLayout6.LayoutString = componentResourceManager.GetString("grdThongTinChuaThanhToan_DesignTimeLayout.LayoutString");
			this.grdThongTinChuaThanhToan.DesignTimeLayout = gridEXLayout6;
			this.grdThongTinChuaThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThongTinChuaThanhToan.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdThongTinChuaThanhToan.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdThongTinChuaThanhToan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdThongTinChuaThanhToan.FrozenColumns = 10;
			this.grdThongTinChuaThanhToan.GroupByBoxVisible = false;
			this.grdThongTinChuaThanhToan.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdThongTinChuaThanhToan.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdThongTinChuaThanhToan.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongTinChuaThanhToan.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdThongTinChuaThanhToan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThongTinChuaThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.grdThongTinChuaThanhToan.Name = "grdThongTinChuaThanhToan";
			this.grdThongTinChuaThanhToan.RecordNavigator = true;
			this.grdThongTinChuaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdThongTinChuaThanhToan.Size = new global::System.Drawing.Size(637, 525);
			this.grdThongTinChuaThanhToan.TabIndex = 115;
			this.grdThongTinChuaThanhToan.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdThongTinChuaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinChuaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinChuaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPageThongTinDaThanhToan.Controls.Add(this.grdThongTinDaThanhToan);
			this.tabPageThongTinDaThanhToan.Controls.Add(this.uiGroupBox7);
			this.tabPageThongTinDaThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinDaThanhToan.Name = "tabPageThongTinDaThanhToan";
			this.tabPageThongTinDaThanhToan.Size = new global::System.Drawing.Size(647, 525);
			this.tabPageThongTinDaThanhToan.TabStop = true;
			this.tabPageThongTinDaThanhToan.Text = "Thông tin đã thanh toán (F3)";
			this.grdThongTinDaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			gridEXLayout7.LayoutString = componentResourceManager.GetString("grdThongTinDaThanhToan_DesignTimeLayout.LayoutString");
			this.grdThongTinDaThanhToan.DesignTimeLayout = gridEXLayout7;
			this.grdThongTinDaThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThongTinDaThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdThongTinDaThanhToan.GroupByBoxVisible = false;
			this.grdThongTinDaThanhToan.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdThongTinDaThanhToan.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdThongTinDaThanhToan.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongTinDaThanhToan.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdThongTinDaThanhToan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThongTinDaThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.grdThongTinDaThanhToan.Name = "grdThongTinDaThanhToan";
			this.grdThongTinDaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdThongTinDaThanhToan.Size = new global::System.Drawing.Size(647, 488);
			this.grdThongTinDaThanhToan.TabIndex = 116;
			this.grdThongTinDaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinDaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinDaThanhToan.UseGroupRowSelector = true;
			this.grdThongTinDaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox7.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.uiGroupBox7.Controls.Add(this.cmdLayThongTinDaThanhToan);
			this.uiGroupBox7.Controls.Add(this.cmdTraLaiTien);
			this.uiGroupBox7.Controls.Add(this.cmdInPhieuChi);
			this.uiGroupBox7.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox7.Location = new global::System.Drawing.Point(0, 488);
			this.uiGroupBox7.Name = "uiGroupBox7";
			this.uiGroupBox7.Size = new global::System.Drawing.Size(647, 37);
			this.uiGroupBox7.TabIndex = 115;
			this.cmdLayThongTinDaThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdLayThongTinDaThanhToan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLayThongTinDaThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLayThongTinDaThanhToan.Image");
			this.cmdLayThongTinDaThanhToan.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdLayThongTinDaThanhToan.Location = new global::System.Drawing.Point(3, 4);
			this.cmdLayThongTinDaThanhToan.Name = "cmdLayThongTinDaThanhToan";
			this.cmdLayThongTinDaThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLayThongTinDaThanhToan.Office2007CustomColor = global::System.Drawing.Color.LightGreen;
			this.cmdLayThongTinDaThanhToan.Size = new global::System.Drawing.Size(124, 27);
			this.cmdLayThongTinDaThanhToan.TabIndex = 16;
			this.cmdLayThongTinDaThanhToan.Text = "&Lấy lại thông tin ";
			this.cmdLayThongTinDaThanhToan.Visible = false;
			this.cmdTraLaiTien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTraLaiTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTraLaiTien.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTraLaiTien.Image");
			this.cmdTraLaiTien.Location = new global::System.Drawing.Point(377, 5);
			this.cmdTraLaiTien.Name = "cmdTraLaiTien";
			this.cmdTraLaiTien.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdTraLaiTien.Size = new global::System.Drawing.Size(142, 27);
			this.cmdTraLaiTien.TabIndex = 15;
			this.cmdTraLaiTien.Text = "&Trả lại tiền";
			this.cmdInPhieuChi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuChi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuChi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuChi.Image");
			this.cmdInPhieuChi.Location = new global::System.Drawing.Point(523, 5);
			this.cmdInPhieuChi.Name = "cmdInPhieuChi";
			this.cmdInPhieuChi.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInPhieuChi.Size = new global::System.Drawing.Size(124, 27);
			this.cmdInPhieuChi.TabIndex = 13;
			this.cmdInPhieuChi.Text = "&In phiếu chi";
			this.TabpageCauhinh.Controls.Add(this.cmdPrintProperties);
			this.TabpageCauhinh.Controls.Add(this.cmdCauHinh);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewHoadon);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewInBienlai);
			this.TabpageCauhinh.Controls.Add(this.chkHienthiDichvusaukhinhannutthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.cmdSaveforNext);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewInphoiBHYT);
			this.TabpageCauhinh.Controls.Add(this.vbLine4);
			this.TabpageCauhinh.Controls.Add(this.chkTudonginhoadonsauthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.cbomayinhoadon);
			this.TabpageCauhinh.Controls.Add(this.label21);
			this.TabpageCauhinh.Controls.Add(this.chkHoixacnhanthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkHoixacnhanhuythanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkViewtruockhihuythanhtoan);
			this.TabpageCauhinh.Controls.Add(this.vbLine3);
			this.TabpageCauhinh.Controls.Add(this.vbLine1);
			this.TabpageCauhinh.Controls.Add(this.cmdLuuLai);
			this.TabpageCauhinh.Controls.Add(this.chkChanBenhNhan);
			this.TabpageCauhinh.Controls.Add(this.lblwarningMsg);
			this.TabpageCauhinh.Controls.Add(this.cmdxoa);
			this.TabpageCauhinh.Controls.Add(this.cbomayinphoiBHYT);
			this.TabpageCauhinh.Controls.Add(this.label48);
			this.TabpageCauhinh.Controls.Add(this.label49);
			this.TabpageCauhinh.Controls.Add(this.cmdsave);
			this.TabpageCauhinh.Controls.Add(this.txtCanhbao);
			this.TabpageCauhinh.Controls.Add(this.vbLine2);
			this.TabpageCauhinh.Location = new global::System.Drawing.Point(1, 23);
			this.TabpageCauhinh.Name = "TabpageCauhinh";
			this.TabpageCauhinh.Size = new global::System.Drawing.Size(637, 525);
			this.TabpageCauhinh.TabStop = true;
			this.TabpageCauhinh.Text = "Cấu hình";
			this.cmdPrintProperties.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintProperties.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintProperties.Image");
			this.cmdPrintProperties.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrintProperties.Location = new global::System.Drawing.Point(515, 495);
			this.cmdPrintProperties.Name = "cmdPrintProperties";
			this.cmdPrintProperties.Size = new global::System.Drawing.Size(113, 27);
			this.cmdPrintProperties.TabIndex = 388;
			this.cmdPrintProperties.Text = "Cấu hình in";
			this.chkPreviewHoadon.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewHoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewHoadon.Location = new global::System.Drawing.Point(301, 113);
			this.chkPreviewHoadon.Name = "chkPreviewHoadon";
			this.chkPreviewHoadon.Size = new global::System.Drawing.Size(174, 23);
			this.chkPreviewHoadon.TabIndex = 357;
			this.chkPreviewHoadon.Text = "Xem trước khi in hóa đơn?";
			this.chkPreviewInBienlai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInBienlai.Location = new global::System.Drawing.Point(481, 113);
			this.chkPreviewInBienlai.Name = "chkPreviewInBienlai";
			this.chkPreviewInBienlai.Size = new global::System.Drawing.Size(155, 23);
			this.chkPreviewInBienlai.TabIndex = 374;
			this.chkPreviewInBienlai.Text = "Xem trước khi in biên lai?";
			this.chkHienthiDichvusaukhinhannutthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Location = new global::System.Drawing.Point(118, 162);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Name = "chkHienthiDichvusaukhinhannutthanhtoan";
			this.chkHienthiDichvusaukhinhannutthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHienthiDichvusaukhinhannutthanhtoan.TabIndex = 373;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Text = "Hiển thị danh sách các dịch vụ vừa được thanh toán?";
			this.toolTip1.SetToolTip(this.chkHienthiDichvusaukhinhannutthanhtoan, "Chọn mục này nếu muốn sau khi nhấn nút thanh toán, hệ thống sẽ hiển thị danh sách các dịch vụ vừa được thanh toán");
			this.cmdSaveforNext.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaveforNext.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveforNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveforNext.Image");
			this.cmdSaveforNext.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveforNext.Location = new global::System.Drawing.Point(546, 382);
			this.cmdSaveforNext.Name = "cmdSaveforNext";
			this.cmdSaveforNext.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSaveforNext.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSaveforNext.Size = new global::System.Drawing.Size(82, 27);
			this.cmdSaveforNext.TabIndex = 372;
			this.cmdSaveforNext.Text = "Lưu";
			this.cmdSaveforNext.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.chkPreviewInphoiBHYT.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInphoiBHYT.Location = new global::System.Drawing.Point(120, 113);
			this.chkPreviewInphoiBHYT.Name = "chkPreviewInphoiBHYT";
			this.chkPreviewInphoiBHYT.Size = new global::System.Drawing.Size(197, 23);
			this.chkPreviewInphoiBHYT.TabIndex = 356;
			this.chkPreviewInphoiBHYT.Text = "Xem trước khi in phôi BHYT?";
			this.vbLine4._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine4.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new global::System.Drawing.Point(4, 270);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(633, 21);
			this.vbLine4.TabIndex = 355;
			this.vbLine4.TabStop = false;
			this.vbLine4.YourText = "Cấu hình hủy thanh toán";
			this.chkTudonginhoadonsauthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTudonginhoadonsauthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudonginhoadonsauthanhtoan.Location = new global::System.Drawing.Point(118, 210);
			this.chkTudonginhoadonsauthanhtoan.Name = "chkTudonginhoadonsauthanhtoan";
			this.chkTudonginhoadonsauthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkTudonginhoadonsauthanhtoan.TabIndex = 354;
			this.chkTudonginhoadonsauthanhtoan.Text = "Tự động in Hóa đơn(Biên lai thu tiền) ngay sau khi thực hiện thanh toán?";
			this.cbomayinhoadon.FormattingEnabled = true;
			this.cbomayinhoadon.Location = new global::System.Drawing.Point(442, 84);
			this.cbomayinhoadon.Name = "cbomayinhoadon";
			this.cbomayinhoadon.Size = new global::System.Drawing.Size(197, 23);
			this.cbomayinhoadon.TabIndex = 352;
			this.label21.BackColor = global::System.Drawing.Color.Transparent;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new global::System.Drawing.Point(326, 83);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(110, 23);
			this.label21.TabIndex = 353;
			this.label21.Text = "Máy in hóa đơn:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkHoixacnhanthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanthanhtoan.Location = new global::System.Drawing.Point(118, 187);
			this.chkHoixacnhanthanhtoan.Name = "chkHoixacnhanthanhtoan";
			this.chkHoixacnhanthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHoixacnhanthanhtoan.TabIndex = 351;
			this.chkHoixacnhanthanhtoan.Text = "Hỏi xác nhận trước khi thực hiện thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanthanhtoan, "Nếu chọn mục này, hệ thống sẽ hiển thị hỏi xác nhận khi bạn nhấn nút thanh toán");
			this.chkHoixacnhanhuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanhuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanhuythanhtoan.Location = new global::System.Drawing.Point(383, 298);
			this.chkHoixacnhanhuythanhtoan.Name = "chkHoixacnhanhuythanhtoan";
			this.chkHoixacnhanhuythanhtoan.Size = new global::System.Drawing.Size(245, 23);
			this.chkHoixacnhanhuythanhtoan.TabIndex = 350;
			this.chkHoixacnhanhuythanhtoan.Text = "Hỏi xác nhận trước khi hủy thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanhuythanhtoan, "Nếu chọn mục này, hệ thống luôn hiển thị bước hỏi xác nhận khi bạn thực hiện tính năng hủy thanh toán");
			this.chkViewtruockhihuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkViewtruockhihuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkViewtruockhihuythanhtoan.Location = new global::System.Drawing.Point(118, 298);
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
			this.vbLine3.Location = new global::System.Drawing.Point(2, 139);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(633, 21);
			this.vbLine3.TabIndex = 348;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "Cấu hình thanh toán";
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(5, 4);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(633, 21);
			this.vbLine1.TabIndex = 346;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Nhắn bệnh nhân";
			this.cmdLuuLai.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLuuLai.Location = new global::System.Drawing.Point(69, 448);
			this.cmdLuuLai.Name = "cmdLuuLai";
			this.cmdLuuLai.Size = new global::System.Drawing.Size(23, 23);
			this.cmdLuuLai.TabIndex = 344;
			this.cmdLuuLai.Text = "&Lưu lại";
			this.chkChanBenhNhan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkChanBenhNhan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChanBenhNhan.Location = new global::System.Drawing.Point(17, 450);
			this.chkChanBenhNhan.Name = "chkChanBenhNhan";
			this.chkChanBenhNhan.Size = new global::System.Drawing.Size(41, 23);
			this.chkChanBenhNhan.TabIndex = 343;
			this.chkChanBenhNhan.Text = "&Khóa bệnh nhân lại";
			this.lblwarningMsg.AutoSize = true;
			this.lblwarningMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblwarningMsg.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblwarningMsg.Location = new global::System.Drawing.Point(108, 52);
			this.lblwarningMsg.Name = "lblwarningMsg";
			this.lblwarningMsg.Size = new global::System.Drawing.Size(0, 13);
			this.lblwarningMsg.TabIndex = 339;
			this.cmdxoa.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdxoa.Location = new global::System.Drawing.Point(530, 26);
			this.cmdxoa.Name = "cmdxoa";
			this.cmdxoa.Size = new global::System.Drawing.Size(75, 23);
			this.cmdxoa.TabIndex = 342;
			this.cmdxoa.Text = "Xóa";
			this.cmdxoa.UseVisualStyleBackColor = true;
			this.cbomayinphoiBHYT.FormattingEnabled = true;
			this.cbomayinphoiBHYT.Location = new global::System.Drawing.Point(120, 84);
			this.cbomayinphoiBHYT.Name = "cbomayinphoiBHYT";
			this.cbomayinphoiBHYT.Size = new global::System.Drawing.Size(197, 23);
			this.cbomayinphoiBHYT.TabIndex = 340;
			this.label48.BackColor = global::System.Drawing.Color.Transparent;
			this.label48.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label48.Location = new global::System.Drawing.Point(4, 26);
			this.label48.Name = "label48";
			this.label48.Size = new global::System.Drawing.Size(110, 23);
			this.label48.TabIndex = 339;
			this.label48.Text = "Nhắn Bệnh nhân:";
			this.label48.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label49.BackColor = global::System.Drawing.Color.Transparent;
			this.label49.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label49.Location = new global::System.Drawing.Point(4, 85);
			this.label49.Name = "label49";
			this.label49.Size = new global::System.Drawing.Size(110, 23);
			this.label49.TabIndex = 341;
			this.label49.Text = "Máy in phôi BHYT";
			this.label49.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdsave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdsave.Location = new global::System.Drawing.Point(449, 26);
			this.cmdsave.Name = "cmdsave";
			this.cmdsave.Size = new global::System.Drawing.Size(75, 23);
			this.cmdsave.TabIndex = 341;
			this.cmdsave.Text = "Lưu";
			this.cmdsave.UseVisualStyleBackColor = true;
			this.txtCanhbao.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCanhbao.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCanhbao.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCanhbao.Location = new global::System.Drawing.Point(120, 26);
			this.txtCanhbao.MaxLength = 2500;
			this.txtCanhbao.Name = "txtCanhbao";
			this.txtCanhbao.Size = new global::System.Drawing.Size(323, 23);
			this.txtCanhbao.TabIndex = 340;
			this.txtCanhbao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtCanhbao.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(5, 58);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(633, 21);
			this.vbLine2.TabIndex = 347;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Cấu hình in ấn";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1004, 726);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_THANHTOAN_NGOAITRU_TRONVIEN";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thanh toán khám chữa bệnh ngoại trú";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.ctxBienlai.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.pnlTimkiem.ResumeLayout(false);
			this.pnlTimkiem.PerformLayout();
			this.pnlThongtinBN.ResumeLayout(false);
			this.pnlThongtinBN.PerformLayout();
			this.ctxUpdatePrice.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinThanhToan).EndInit();
			this.tabThongTinThanhToan.ResumeLayout(false);
			this.tabPagePayment.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPayment).EndInit();
			this.tabPagePhieuChi.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuChi).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinCanThanhToan).EndInit();
			this.tabThongTinCanThanhToan.ResumeLayout(false);
			this.tabpageThongTinThanhToan.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTabHoadon_chiphi).EndInit();
			this.uiTabHoadon_chiphi.ResumeLayout(false);
			this.tabpageKCB.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDSKCB).EndInit();
			this.pnlSeri.ResumeLayout(false);
			this.pnlSeri.PerformLayout();
			this.tabpageHoaDon.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.gpThongTinHoaDon).EndInit();
			this.gpThongTinHoaDon.ResumeLayout(false);
			this.gpThongTinHoaDon.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdHoaDonCapPhat).EndInit();
			this.panel5.ResumeLayout(false);
			this.pnlBHYT.ResumeLayout(false);
			this.pnlSuangayinphoi.ResumeLayout(false);
			this.pnlSuangayinphoi.PerformLayout();
			this.pnlThongtintien.ResumeLayout(false);
			this.pnlThongtintien.PerformLayout();
			this.ctxHuyChietkhau.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpChucNangThanhToan).EndInit();
			this.grpChucNangThanhToan.ResumeLayout(false);
			this.flowLayoutPanel1.ResumeLayout(false);
			this.tabPageThongTinChiTietThanhToan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinChuaThanhToan).EndInit();
			this.tabPageThongTinDaThanhToan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).EndInit();
			this.uiGroupBox7.ResumeLayout(false);
			this.TabpageCauhinh.ResumeLayout(false);
			this.TabpageCauhinh.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04003491 RID: 13457
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003492 RID: 13458
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04003493 RID: 13459
		internal global::System.Windows.Forms.Label label32;

		// Token: 0x04003494 RID: 13460
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04003495 RID: 13461
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04003496 RID: 13462
		private global::System.Windows.Forms.CheckBox chkCreateDate;

		// Token: 0x04003497 RID: 13463
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04003498 RID: 13464
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04003499 RID: 13465
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x0400349A RID: 13466
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400349B RID: 13467
		public global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x0400349C RID: 13468
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType_ID;

		// Token: 0x0400349D RID: 13469
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhNhan;

		// Token: 0x0400349E RID: 13470
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x0400349F RID: 13471
		private global::System.Windows.Forms.ContextMenuStrip ctxBienlai;

		// Token: 0x040034A0 RID: 13472
		private global::System.Windows.Forms.ToolStripMenuItem tsmSuaSoBienLai;

		// Token: 0x040034A1 RID: 13473
		private global::System.Windows.Forms.ToolStripMenuItem tsmInLaiBienLai;

		// Token: 0x040034A2 RID: 13474
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040034A3 RID: 13475
		private global::System.Windows.Forms.ToolStripMenuItem tmsHuyHoaDon;

		// Token: 0x040034A4 RID: 13476
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040034A5 RID: 13477
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x040034A6 RID: 13478
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040034A7 RID: 13479
		private global::System.Windows.Forms.Panel pnlTimkiem;

		// Token: 0x040034A8 RID: 13480
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040034A9 RID: 13481
		private global::System.Windows.Forms.Panel pnlThongtinBN;

		// Token: 0x040034AA RID: 13482
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x040034AB RID: 13483
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x040034AC RID: 13484
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040034AD RID: 13485
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHYT;

		// Token: 0x040034AE RID: 13486
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;

		// Token: 0x040034AF RID: 13487
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBHYTToDate;

		// Token: 0x040034B0 RID: 13488
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBHYTFfromDate;

		// Token: 0x040034B1 RID: 13489
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDTTT;

		// Token: 0x040034B2 RID: 13490
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x040034B3 RID: 13491
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040034B4 RID: 13492
		private global::Janus.Windows.EditControls.UIButton cmdLaylaiThongTin;

		// Token: 0x040034B5 RID: 13493
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Code;

		// Token: 0x040034B6 RID: 13494
		private global::Janus.Windows.GridEX.EditControls.EditBox txtClinic_Name;

		// Token: 0x040034B7 RID: 13495
		private global::Janus.Windows.GridEX.EditControls.EditBox txtClinic_Code;

		// Token: 0x040034B8 RID: 13496
		private global::System.Windows.Forms.Label label28;

		// Token: 0x040034B9 RID: 13497
		private global::System.Windows.Forms.Label lblBHYT;

		// Token: 0x040034BA RID: 13498
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x040034BB RID: 13499
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x040034BC RID: 13500
		private global::System.Windows.Forms.Label label30;

		// Token: 0x040034BD RID: 13501
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x040034BE RID: 13502
		private global::Janus.Windows.GridEX.EditControls.EditBox txtICD;

		// Token: 0x040034BF RID: 13503
		private global::System.Windows.Forms.Label label26;

		// Token: 0x040034C0 RID: 13504
		private global::System.Windows.Forms.Label label23;

		// Token: 0x040034C1 RID: 13505
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChanDoan;

		// Token: 0x040034C2 RID: 13506
		private global::Janus.Windows.GridEX.EditControls.EditBox txtYear_Of_Birth;

		// Token: 0x040034C3 RID: 13507
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040034C4 RID: 13508
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x040034C5 RID: 13509
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040034C6 RID: 13510
		private global::Janus.Windows.UI.Tab.UITab tabThongTinCanThanhToan;

		// Token: 0x040034C7 RID: 13511
		private global::Janus.Windows.UI.Tab.UITabPage tabpageThongTinThanhToan;

		// Token: 0x040034C8 RID: 13512
		private global::Janus.Windows.EditControls.UIGroupBox grpChucNangThanhToan;

		// Token: 0x040034C9 RID: 13513
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x040034CA RID: 13514
		private global::Janus.Windows.EditControls.UIButton cmdHuyThanhToan;

		// Token: 0x040034CB RID: 13515
		private global::Janus.Windows.EditControls.UIButton cmdInphoiBHYT;

		// Token: 0x040034CC RID: 13516
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinChiTietThanhToan;

		// Token: 0x040034CD RID: 13517
		private global::Janus.Windows.GridEX.GridEX grdThongTinChuaThanhToan;

		// Token: 0x040034CE RID: 13518
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinDaThanhToan;

		// Token: 0x040034CF RID: 13519
		private global::Janus.Windows.GridEX.GridEX grdThongTinDaThanhToan;

		// Token: 0x040034D0 RID: 13520
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox7;

		// Token: 0x040034D1 RID: 13521
		private global::Janus.Windows.EditControls.UIButton cmdLayThongTinDaThanhToan;

		// Token: 0x040034D2 RID: 13522
		private global::Janus.Windows.EditControls.UIButton cmdTraLaiTien;

		// Token: 0x040034D3 RID: 13523
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuChi;

		// Token: 0x040034D4 RID: 13524
		private global::Janus.Windows.UI.Tab.UITabPage TabpageCauhinh;

		// Token: 0x040034D5 RID: 13525
		private global::System.Windows.Forms.Label lblwarningMsg;

		// Token: 0x040034D6 RID: 13526
		private global::System.Windows.Forms.ComboBox cbomayinphoiBHYT;

		// Token: 0x040034D7 RID: 13527
		private global::System.Windows.Forms.Label label49;

		// Token: 0x040034D8 RID: 13528
		private global::Janus.Windows.EditControls.UIButton cmdLuuLai;

		// Token: 0x040034D9 RID: 13529
		private global::Janus.Windows.EditControls.UICheckBox chkChanBenhNhan;

		// Token: 0x040034DA RID: 13530
		private global::System.Windows.Forms.Button cmdxoa;

		// Token: 0x040034DB RID: 13531
		private global::System.Windows.Forms.Button cmdsave;

		// Token: 0x040034DC RID: 13532
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCanhbao;

		// Token: 0x040034DD RID: 13533
		private global::System.Windows.Forms.Label label48;

		// Token: 0x040034DE RID: 13534
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040034DF RID: 13535
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuTuc;

		// Token: 0x040034E0 RID: 13536
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040034E1 RID: 13537
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNPhaiTra;

		// Token: 0x040034E2 RID: 13538
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040034E3 RID: 13539
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHCT;

		// Token: 0x040034E4 RID: 13540
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040034E5 RID: 13541
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNCT;

		// Token: 0x040034E6 RID: 13542
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040034E7 RID: 13543
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhuThu;

		// Token: 0x040034E8 RID: 13544
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040034E9 RID: 13545
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoTienCanNop;

		// Token: 0x040034EA RID: 13546
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongChiPhi;

		// Token: 0x040034EB RID: 13547
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040034EC RID: 13548
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHChiTra;

		// Token: 0x040034ED RID: 13549
		private global::Janus.Windows.EditControls.UIButton cmdCapnhatngayBHYT;

		// Token: 0x040034EE RID: 13550
		private global::System.Windows.Forms.Panel pnlThongtintien;

		// Token: 0x040034EF RID: 13551
		private global::Janus.Windows.EditControls.UIButton cmdThanhToan;

		// Token: 0x040034F0 RID: 13552
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040034F1 RID: 13553
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040034F2 RID: 13554
		private global::Janus.Windows.UI.Tab.UITab uiTabHoadon_chiphi;

		// Token: 0x040034F3 RID: 13555
		private global::Janus.Windows.UI.Tab.UITabPage tabpageKCB;

		// Token: 0x040034F4 RID: 13556
		private global::Janus.Windows.UI.Tab.UITabPage tabpageHoaDon;

		// Token: 0x040034F5 RID: 13557
		private global::Janus.Windows.GridEX.GridEX grdHoaDonCapPhat;

		// Token: 0x040034F6 RID: 13558
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x040034F7 RID: 13559
		private global::Janus.Windows.EditControls.UIButton cmdCapnhatngayinphoiBHYT;

		// Token: 0x040034F8 RID: 13560
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhoi;

		// Token: 0x040034F9 RID: 13561
		private global::Janus.Windows.EditControls.UIButton cmdHuyInPhoiBHYT;

		// Token: 0x040034FA RID: 13562
		private global::Janus.Windows.EditControls.UIButton cmdChuyenDT;

		// Token: 0x040034FB RID: 13563
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040034FC RID: 13564
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsotiendathu;

		// Token: 0x040034FD RID: 13565
		private global::System.Windows.Forms.Panel pnlBHYT;

		// Token: 0x040034FE RID: 13566
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040034FF RID: 13567
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04003500 RID: 13568
		private global::Janus.Windows.UI.Tab.UITab tabThongTinThanhToan;

		// Token: 0x04003501 RID: 13569
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePayment;

		// Token: 0x04003502 RID: 13570
		private global::Janus.Windows.GridEX.GridEX grdPayment;

		// Token: 0x04003503 RID: 13571
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePhieuChi;

		// Token: 0x04003504 RID: 13572
		private global::Janus.Windows.GridEX.GridEX grdPhieuChi;

		// Token: 0x04003505 RID: 13573
		private global::System.Windows.Forms.Panel pnlSuangayinphoi;

		// Token: 0x04003506 RID: 13574
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04003507 RID: 13575
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04003508 RID: 13576
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x04003509 RID: 13577
		private global::Janus.Windows.EditControls.UICheckBox chkViewtruockhihuythanhtoan;

		// Token: 0x0400350A RID: 13578
		private global::System.Windows.Forms.ComboBox cbomayinhoadon;

		// Token: 0x0400350B RID: 13579
		private global::System.Windows.Forms.Label label21;

		// Token: 0x0400350C RID: 13580
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanthanhtoan;

		// Token: 0x0400350D RID: 13581
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanhuythanhtoan;

		// Token: 0x0400350E RID: 13582
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x0400350F RID: 13583
		private global::Janus.Windows.EditControls.UICheckBox chkTudonginhoadonsauthanhtoan;

		// Token: 0x04003510 RID: 13584
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewHoadon;

		// Token: 0x04003511 RID: 13585
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInphoiBHYT;

		// Token: 0x04003512 RID: 13586
		private global::Janus.Windows.EditControls.UIButton cmdSaveforNext;

		// Token: 0x04003513 RID: 13587
		private global::Janus.Windows.EditControls.UICheckBox chkHienthiDichvusaukhinhannutthanhtoan;

		// Token: 0x04003514 RID: 13588
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x04003515 RID: 13589
		private global::Janus.Windows.EditControls.UIButton cmdInBienlaiTonghop;

		// Token: 0x04003516 RID: 13590
		private global::Janus.Windows.EditControls.UIGroupBox gpThongTinHoaDon;

		// Token: 0x04003517 RID: 13591
		private global::Janus.Windows.EditControls.UIButton cmdDungChuyenCLS;

		// Token: 0x04003518 RID: 13592
		private global::Janus.Windows.EditControls.UIButton cmdChuyenCLS;

		// Token: 0x04003519 RID: 13593
		private global::System.Windows.Forms.Label label22;

		// Token: 0x0400351A RID: 13594
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieCuoi;

		// Token: 0x0400351B RID: 13595
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieDau;

		// Token: 0x0400351C RID: 13596
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerie;

		// Token: 0x0400351D RID: 13597
		private global::System.Windows.Forms.Label label44;

		// Token: 0x0400351E RID: 13598
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuyen;

		// Token: 0x0400351F RID: 13599
		private global::System.Windows.Forms.Label label43;

		// Token: 0x04003520 RID: 13600
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKiHieu;

		// Token: 0x04003521 RID: 13601
		private global::System.Windows.Forms.Label label42;

		// Token: 0x04003522 RID: 13602
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauHD;

		// Token: 0x04003523 RID: 13603
		private global::System.Windows.Forms.Label label41;

		// Token: 0x04003524 RID: 13604
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInBienlai;

		// Token: 0x04003525 RID: 13605
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x04003526 RID: 13606
		private global::Janus.Windows.EditControls.UIButton cmdInphieuDCT;

		// Token: 0x04003527 RID: 13607
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienDCT;

		// Token: 0x04003528 RID: 13608
		private global::System.Windows.Forms.Label label37;

		// Token: 0x04003529 RID: 13609
		private global::System.Windows.Forms.ContextMenuStrip ctxUpdatePrice;

		// Token: 0x0400352A RID: 13610
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdatePrice;

		// Token: 0x0400352B RID: 13611
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400352C RID: 13612
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienChietkhau;

		// Token: 0x0400352D RID: 13613
		private global::System.Windows.Forms.CheckBox chkChietkhauthem;

		// Token: 0x0400352E RID: 13614
		private global::System.Windows.Forms.ContextMenuStrip ctxHuyChietkhau;

		// Token: 0x0400352F RID: 13615
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyChietkhau;

		// Token: 0x04003530 RID: 13616
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04003531 RID: 13617
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDachietkhau;

		// Token: 0x04003532 RID: 13618
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04003533 RID: 13619
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04003534 RID: 13620
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x04003535 RID: 13621
		private global::Janus.Windows.EditControls.UIButton cmdPrintProperties;

		// Token: 0x04003536 RID: 13622
		private global::Janus.Windows.GridEX.GridEX grdDSKCB;

		// Token: 0x04003537 RID: 13623
		private global::System.Windows.Forms.Panel pnlSeri;

		// Token: 0x04003538 RID: 13624
		private global::System.Windows.Forms.CheckBox chkLayHoadon;

		// Token: 0x04003539 RID: 13625
		private global::System.Windows.Forms.Label label18;

		// Token: 0x0400353A RID: 13626
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x0400353B RID: 13627
		private global::System.Windows.Forms.ToolStripMenuItem mnuLayhoadondo;

		// Token: 0x0400353C RID: 13628
		private global::Janus.Windows.EditControls.UIComboBox uiComboBox1;

		// Token: 0x0400353D RID: 13629
		private global::System.Windows.Forms.Label label39;

		// Token: 0x0400353E RID: 13630
		private global::System.Windows.Forms.CheckBox chkTronvien;

		// Token: 0x0400353F RID: 13631
		private global::System.Windows.Forms.Label lblMsg;
	}
}
