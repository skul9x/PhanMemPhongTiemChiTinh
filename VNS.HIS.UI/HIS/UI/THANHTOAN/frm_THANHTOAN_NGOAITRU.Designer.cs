namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200012A RID: 298
	public partial class frm_THANHTOAN_NGOAITRU : global::System.Windows.Forms.Form
	{
		// Token: 0x06002043 RID: 8259 RVA: 0x003E853C File Offset: 0x003E673C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x003E8574 File Offset: 0x003E6774
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel7 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_THANHTOAN_NGOAITRU));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout6 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout7 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.ctxBienlai = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuSuaSoBienLai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuInLaiBienLai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHuyHoaDon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.serperator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuLayhoadondo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.serperator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuCapnhatPTTT = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuPhanbotientheoPTTT = new global::System.Windows.Forms.ToolStripMenuItem();
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.pnlTimkiem = new global::System.Windows.Forms.Panel();
			this.radChuathanhtoan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDaThanhtoan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radTatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.chkCreateDate = new global::System.Windows.Forms.CheckBox();
			this.txtTenBenhNhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtMaLanKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboObjectType_ID = new global::Janus.Windows.EditControls.UIComboBox();
			this.label32 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.pnlThongtinBN = new global::System.Windows.Forms.Panel();
			this.txtICD = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdSaveICD = new global::Janus.Windows.EditControls.UIButton();
			this.label16 = new global::System.Windows.Forms.Label();
			this.cmdLaylaiThongTin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCapnhatngayBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.txtDTTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpBHYTFfromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtYear_Of_Birth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpBHYTToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtICD1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectType_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblBHYT = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.cmdChuyenDT = new global::Janus.Windows.EditControls.UIButton();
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
			this.cmdLoadLaiHoaDon = new global::Janus.Windows.EditControls.UIButton();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtserihientai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdKhaibaoHoadondo = new global::Janus.Windows.EditControls.UIButton();
			this.label18 = new global::System.Windows.Forms.Label();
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
			this.cmdCreatePres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNhapDichVu = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyenGiamDinh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDanhsachinphoi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChiphithem = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHoanung = new global::Janus.Windows.EditControls.UIButton();
			this.pnlBHYT = new global::System.Windows.Forms.Panel();
			this.cmdChuyenCLS = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDungChuyenCLS = new global::Janus.Windows.EditControls.UIButton();
			this.pnlThongtintien = new global::System.Windows.Forms.Panel();
			this.cmdCalculator = new global::Janus.Windows.EditControls.UIButton();
			this.lblThuathieu = new global::System.Windows.Forms.Label();
			this.txtThuathieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtPttt = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkLayHoadon = new global::System.Windows.Forms.CheckBox();
			this.cmdHuyThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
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
			this.lblTiennop = new global::System.Windows.Forms.Label();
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
			this.label38 = new global::System.Windows.Forms.Label();
			this.txtDachietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.ctxHuyChietkhau = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripMenuItem3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuTutuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnucapnhapgia = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuTronggoi = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuHuyChietkhau = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.txtTienChietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grpChucNangThanhToan = new global::Janus.Windows.EditControls.UIGroupBox();
			this.pnlSuangayinphoi = new global::System.Windows.Forms.Panel();
			this.dtNgayInPhoi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdCapnhatngayinphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuyInPhoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.label17 = new global::System.Windows.Forms.Label();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlaiTonghop = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphieuDCT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.tabPageThongTinChiTietThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdThongTinChuaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.TabPageTamung = new global::Janus.Windows.UI.Tab.UITabPage();
			this.ucTamung1 = new global::VNS.HIS.UCs.Noitru.ucTamung();
			this.tabPageThongTinDaThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdThongTinDaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox7 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieuChi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLayThongTinDaThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdTraLaiTien = new global::Janus.Windows.EditControls.UIButton();
			this.TabpageCauhinh = new global::Janus.Windows.UI.Tab.UITabPage();
			this.cbomayinhoadon = new global::Janus.Windows.EditControls.UIComboBox();
			this.cbomayinphoiBHYT = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdxoa = new global::Janus.Windows.EditControls.UIButton();
			this.cmdsave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintProperties = new global::Janus.Windows.EditControls.UIButton();
			this.chkPreviewHoadon = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkPreviewInBienlai = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHienthiDichvusaukhinhannutthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdSaveforNext = new global::Janus.Windows.EditControls.UIButton();
			this.chkPreviewInphoiBHYT = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine4 = new global::VNS.UCs.VBLine();
			this.chkTudonginhoadonsauthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.chkHoixacnhanthanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkHoixacnhanhuythanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkViewtruockhihuythanhtoan = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.cmdLuuLai = new global::Janus.Windows.EditControls.UIButton();
			this.chkChanBenhNhan = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblwarningMsg = new global::System.Windows.Forms.Label();
			this.label48 = new global::System.Windows.Forms.Label();
			this.label49 = new global::System.Windows.Forms.Label();
			this.txtCanhbao = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.ctxupdate = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdupdatethongtinngay = new global::System.Windows.Forms.ToolStripMenuItem();
			this.ctxBienlai.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.pnlTimkiem.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			this.pnlThongtinBN.SuspendLayout();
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
			this.pnlThongtintien.SuspendLayout();
			this.ctxHuyChietkhau.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpChucNangThanhToan).BeginInit();
			this.grpChucNangThanhToan.SuspendLayout();
			this.pnlSuangayinphoi.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			this.tabPageThongTinChiTietThanhToan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinChuaThanhToan).BeginInit();
			this.TabPageTamung.SuspendLayout();
			this.tabPageThongTinDaThanhToan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).BeginInit();
			this.uiGroupBox7.SuspendLayout();
			this.TabpageCauhinh.SuspendLayout();
			this.ctxupdate.SuspendLayout();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 659);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "0";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+T: Thanh toán";
			uistatusBarPanel.Width = 115;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "2";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Esc:Thoát Form";
			uistatusBarPanel2.Width = 101;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "3";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "F1: Chọn chi phí ";
			uistatusBarPanel3.Width = 106;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "4";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F2: Thông tin thanh toán";
			uistatusBarPanel4.Width = 147;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "1";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "F4:In phiếu";
			uistatusBarPanel5.Width = 76;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.Key = "";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "F5: Chuyển giám định BHYT";
			uistatusBarPanel6.Width = 168;
			uistatusBarPanel7.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel7.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel7.Key = "lblMsg";
			uistatusBarPanel7.ProgressBarValue = 0;
			uistatusBarPanel7.Text = "Msg";
			uistatusBarPanel7.Width = 39;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6,
				uistatusBarPanel7
			});
			this.uiStatusBar1.PanelsFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1246, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.ctxBienlai.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuSuaSoBienLai,
				this.mnuInLaiBienLai,
				this.mnuHuyHoaDon,
				this.serperator1,
				this.mnuLayhoadondo,
				this.serperator2,
				this.mnuCapnhatPTTT,
				this.mnuPhanbotientheoPTTT
			});
			this.ctxBienlai.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.ctxBienlai.Name = "contextMenuStrip1";
			this.ctxBienlai.Size = new global::System.Drawing.Size(320, 148);
			this.ctxBienlai.Opening += new global::System.ComponentModel.CancelEventHandler(this.ctxBienlai_Opening);
			this.mnuSuaSoBienLai.Name = "mnuSuaSoBienLai";
			this.mnuSuaSoBienLai.Size = new global::System.Drawing.Size(319, 22);
			this.mnuSuaSoBienLai.Text = "Sửa số biên lai";
			this.mnuInLaiBienLai.Name = "mnuInLaiBienLai";
			this.mnuInLaiBienLai.Size = new global::System.Drawing.Size(319, 22);
			this.mnuInLaiBienLai.Text = "In lại hóa đơn";
			this.mnuHuyHoaDon.Name = "mnuHuyHoaDon";
			this.mnuHuyHoaDon.Size = new global::System.Drawing.Size(319, 22);
			this.mnuHuyHoaDon.Text = "Hủy serie hóa đơn đã in";
			this.mnuHuyHoaDon.Visible = false;
			this.serperator1.Name = "serperator1";
			this.serperator1.Size = new global::System.Drawing.Size(316, 6);
			this.mnuLayhoadondo.Name = "mnuLayhoadondo";
			this.mnuLayhoadondo.Size = new global::System.Drawing.Size(319, 22);
			this.mnuLayhoadondo.Tag = "1";
			this.mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho lần thanh toán đang chọn";
			this.mnuLayhoadondo.Click += new global::System.EventHandler(this.mnuLayhoadondo_Click_1);
			this.serperator2.Name = "serperator2";
			this.serperator2.Size = new global::System.Drawing.Size(316, 6);
			this.mnuCapnhatPTTT.Name = "mnuCapnhatPTTT";
			this.mnuCapnhatPTTT.Size = new global::System.Drawing.Size(319, 22);
			this.mnuCapnhatPTTT.Text = "Cập nhật phương thức thanh toán";
			this.mnuPhanbotientheoPTTT.Name = "mnuPhanbotientheoPTTT";
			this.mnuPhanbotientheoPTTT.Size = new global::System.Drawing.Size(319, 22);
			this.mnuPhanbotientheoPTTT.Text = "Phân bổ tiền theo Phương thức thanh toán";
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "ADD.PNG");
			this.imageList1.Images.SetKeyName(1, "OPEN2.PNG");
			this.imageList1.Images.SetKeyName(2, "OK.PNG");
			this.printDialog1.UseEXDialog = true;
			this.errorProvider1.ContainerControl = this;
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(280, 333);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(94, 27);
			this.cmdCauHinh.TabIndex = 28;
			this.cmdCauHinh.Text = "Cấu hình...";
			this.toolTip1.SetToolTip(this.cmdCauHinh, "Cấu hình thông tin thanh toán (more...)");
			this.cmdCauHinh.Visible = false;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(365, 659);
			this.panel1.TabIndex = 29;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.pnlTimkiem);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(365, 659);
			this.splitContainer1.SplitterDistance = 121;
			this.splitContainer1.TabIndex = 0;
			this.pnlTimkiem.BackColor = global::System.Drawing.SystemColors.Control;
			this.pnlTimkiem.Controls.Add(this.radChuathanhtoan);
			this.pnlTimkiem.Controls.Add(this.radDaThanhtoan);
			this.pnlTimkiem.Controls.Add(this.radTatca);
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
			this.pnlTimkiem.Size = new global::System.Drawing.Size(365, 127);
			this.pnlTimkiem.TabIndex = 382;
			this.radChuathanhtoan.Location = new global::System.Drawing.Point(242, 101);
			this.radChuathanhtoan.Name = "radChuathanhtoan";
			this.radChuathanhtoan.Size = new global::System.Drawing.Size(114, 22);
			this.radChuathanhtoan.TabIndex = 282;
			this.radChuathanhtoan.Text = "Chưa thanh toán";
			this.radChuathanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.radChuathanhtoan.CheckedChanged += new global::System.EventHandler(this.radChuathanhtoan_CheckedChanged);
			this.radDaThanhtoan.Location = new global::System.Drawing.Point(122, 101);
			this.radDaThanhtoan.Name = "radDaThanhtoan";
			this.radDaThanhtoan.Size = new global::System.Drawing.Size(104, 22);
			this.radDaThanhtoan.TabIndex = 281;
			this.radDaThanhtoan.Text = "Đã thanh toán";
			this.radDaThanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.radDaThanhtoan.CheckedChanged += new global::System.EventHandler(this.radDaThanhtoan_CheckedChanged);
			this.radTatca.Checked = true;
			this.radTatca.Location = new global::System.Drawing.Point(36, 101);
			this.radTatca.Name = "radTatca";
			this.radTatca.Size = new global::System.Drawing.Size(79, 22);
			this.radTatca.TabIndex = 280;
			this.radTatca.TabStop = true;
			this.radTatca.Text = "Tất cả";
			this.radTatca.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.radTatca.CheckedChanged += new global::System.EventHandler(this.radTatca_CheckedChanged);
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSearch.Location = new global::System.Drawing.Point(270, 30);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(86, 70);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkCreateDate.Checked = true;
			this.chkCreateDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCreateDate.Location = new global::System.Drawing.Point(15, 8);
			this.chkCreateDate.Name = "chkCreateDate";
			this.chkCreateDate.Size = new global::System.Drawing.Size(70, 22);
			this.chkCreateDate.TabIndex = 267;
			this.chkCreateDate.Text = "Từ ngày";
			this.chkCreateDate.UseVisualStyleBackColor = true;
			this.txtTenBenhNhan.BackColor = global::System.Drawing.Color.White;
			this.txtTenBenhNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBenhNhan.Location = new global::System.Drawing.Point(89, 78);
			this.txtTenBenhNhan.Name = "txtTenBenhNhan";
			this.txtTenBenhNhan.Size = new global::System.Drawing.Size(177, 21);
			this.txtTenBenhNhan.TabIndex = 1;
			this.txtTenBenhNhan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Enabled = false;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(89, 6);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(110, 21);
			this.dtFromDate.TabIndex = 2;
			this.dtFromDate.Value = new global::System.DateTime(2011, 10, 19, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(89, 52);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(177, 24);
			this.txtMaLanKham.TabIndex = 0;
			this.txtMaLanKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLanKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Enabled = false;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(244, 6);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 266;
			this.dtToDate.Value = new global::System.DateTime(2011, 10, 19, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 53);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(80, 23);
			this.label1.TabIndex = 49;
			this.label1.Text = "Mã lần khám:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(3, 78);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(80, 23);
			this.label3.TabIndex = 270;
			this.label3.Text = "Tên BN:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboObjectType_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboObjectType_ID.Location = new global::System.Drawing.Point(89, 29);
			this.cboObjectType_ID.Name = "cboObjectType_ID";
			this.cboObjectType_ID.Size = new global::System.Drawing.Size(177, 21);
			this.cboObjectType_ID.TabIndex = 279;
			this.cboObjectType_ID.Text = "Đối tượng";
			this.cboObjectType_ID.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label32.AutoSize = true;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(209, 8);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(30, 15);
			this.label32.TabIndex = 3;
			this.label32.Text = "Đến";
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(3, 29);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(80, 23);
			this.label6.TabIndex = 272;
			this.label6.Text = "Đối tượng:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.grdList);
			this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
			this.splitContainer2.Size = new global::System.Drawing.Size(365, 534);
			this.splitContainer2.SplitterDistance = 283;
			this.splitContainer2.TabIndex = 0;
			this.grdList.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.LightGray;
			this.grdList.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdList.BuiltInTextsData = componentResourceManager.GetString("grdList.BuiltInTextsData");
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdList_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FilterRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FlatBorderColor = global::System.Drawing.SystemColors.Control;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.FrozenColumns = 2;
			this.grdList.GridLineColor = global::System.Drawing.SystemColors.Control;
			this.grdList.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.ScrollBars = global::Janus.Windows.GridEX.ScrollBars.Both;
			this.grdList.Size = new global::System.Drawing.Size(365, 283);
			this.grdList.TabIndex = 381;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.TreeLineColor = global::System.Drawing.SystemColors.Control;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer3.Panel1.Controls.Add(this.pnlThongtinBN);
			this.splitContainer3.Panel2.Controls.Add(this.lblMessage);
			this.splitContainer3.Size = new global::System.Drawing.Size(365, 247);
			this.splitContainer3.SplitterDistance = 210;
			this.splitContainer3.TabIndex = 0;
			this.pnlThongtinBN.BackColor = global::System.Drawing.SystemColors.Control;
			this.pnlThongtinBN.Controls.Add(this.txtICD);
			this.pnlThongtinBN.Controls.Add(this.cmdSaveICD);
			this.pnlThongtinBN.Controls.Add(this.label16);
			this.pnlThongtinBN.Controls.Add(this.cmdLaylaiThongTin);
			this.pnlThongtinBN.Controls.Add(this.cmdCapnhatngayBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtDTTT);
			this.pnlThongtinBN.Controls.Add(this.txtDiachiBHYT);
			this.pnlThongtinBN.Controls.Add(this.dtpBHYTFfromDate);
			this.pnlThongtinBN.Controls.Add(this.txtYear_Of_Birth);
			this.pnlThongtinBN.Controls.Add(this.dtpBHYTToDate);
			this.pnlThongtinBN.Controls.Add(this.txtDiaChi);
			this.pnlThongtinBN.Controls.Add(this.label19);
			this.pnlThongtinBN.Controls.Add(this.label26);
			this.pnlThongtinBN.Controls.Add(this.label4);
			this.pnlThongtinBN.Controls.Add(this.label20);
			this.pnlThongtinBN.Controls.Add(this.txtICD1);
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
			this.pnlThongtinBN.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlThongtinBN.Location = new global::System.Drawing.Point(0, 0);
			this.pnlThongtinBN.Name = "pnlThongtinBN";
			this.pnlThongtinBN.Size = new global::System.Drawing.Size(365, 210);
			this.pnlThongtinBN.TabIndex = 380;
			this.txtICD._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtICD._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtICD._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtICD.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtICD.AutoCompleteList");
			this.txtICD.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtICD.CaseSensitive = false;
			this.txtICD.CompareNoID = true;
			this.txtICD.DefaultCode = "-1";
			this.txtICD.DefaultID = "-1";
			this.txtICD.Drug_ID = null;
			this.txtICD.ExtraWidth = 0;
			this.txtICD.FillValueAfterSelect = true;
			this.txtICD.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtICD.Location = new global::System.Drawing.Point(105, 185);
			this.txtICD.MaxHeight = 289;
			this.txtICD.MinTypedCharacters = 2;
			this.txtICD.MyCode = "-1";
			this.txtICD.MyID = "-1";
			this.txtICD.MyText = "";
			this.txtICD.Name = "txtICD";
			this.txtICD.RaiseEvent = true;
			this.txtICD.RaiseEventEnter = true;
			this.txtICD.RaiseEventEnterWhenEmpty = true;
			this.txtICD.SelectedIndex = -1;
			this.txtICD.Size = new global::System.Drawing.Size(208, 23);
			this.txtICD.splitChar = '@';
			this.txtICD.splitCharIDAndCode = '#';
			this.txtICD.TabIndex = 373;
			this.txtICD.TakeCode = false;
			this.txtICD.txtMyCode = null;
			this.txtICD.txtMyCode_Edit = null;
			this.txtICD.txtMyID = null;
			this.txtICD.txtMyID_Edit = null;
			this.txtICD.txtMyName = null;
			this.txtICD.txtMyName_Edit = null;
			this.txtICD.txtNext = null;
			this.cmdSaveICD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveICD.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveICD.Image");
			this.cmdSaveICD.Location = new global::System.Drawing.Point(318, 185);
			this.cmdSaveICD.Name = "cmdSaveICD";
			this.cmdSaveICD.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSaveICD.Size = new global::System.Drawing.Size(38, 23);
			this.cmdSaveICD.TabIndex = 374;
			this.cmdSaveICD.Visible = false;
			this.cmdSaveICD.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(3, 157);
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
			this.cmdCapnhatngayBHYT.Location = new global::System.Drawing.Point(318, 159);
			this.cmdCapnhatngayBHYT.Name = "cmdCapnhatngayBHYT";
			this.cmdCapnhatngayBHYT.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdCapnhatngayBHYT.Size = new global::System.Drawing.Size(38, 23);
			this.cmdCapnhatngayBHYT.TabIndex = 371;
			this.cmdCapnhatngayBHYT.Visible = false;
			this.cmdCapnhatngayBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtDTTT.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtDTTT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtDTTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDTTT.Location = new global::System.Drawing.Point(4, 133);
			this.txtDTTT.Name = "txtDTTT";
			this.txtDTTT.ReadOnly = true;
			this.txtDTTT.Size = new global::System.Drawing.Size(99, 22);
			this.txtDTTT.TabIndex = 360;
			this.txtDTTT.Text = "Đúng Tuyến";
			this.txtDTTT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtDTTT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(105, 134);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(252, 21);
			this.txtDiachiBHYT.TabIndex = 370;
			this.txtDiachiBHYT.TabStop = false;
			this.txtDiachiBHYT.Text = "Địa chỉ thẻ BHYT";
			this.txtDiachiBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtpBHYTFfromDate.Cursor = global::System.Windows.Forms.Cursors.Default;
			this.dtpBHYTFfromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpBHYTFfromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBHYTFfromDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtpBHYTFfromDate.DropDownCalendar.Name = "";
			this.dtpBHYTFfromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpBHYTFfromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBHYTFfromDate.Location = new global::System.Drawing.Point(105, 159);
			this.dtpBHYTFfromDate.Name = "dtpBHYTFfromDate";
			this.dtpBHYTFfromDate.Size = new global::System.Drawing.Size(101, 21);
			this.dtpBHYTFfromDate.TabIndex = 361;
			this.dtpBHYTFfromDate.Tag = "NO";
			this.dtpBHYTFfromDate.Value = new global::System.DateTime(2014, 4, 29, 0, 0, 0, 0);
			this.dtpBHYTFfromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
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
			this.dtpBHYTToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpBHYTToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBHYTToDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtpBHYTToDate.DropDownCalendar.Name = "";
			this.dtpBHYTToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpBHYTToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBHYTToDate.Location = new global::System.Drawing.Point(212, 159);
			this.dtpBHYTToDate.Name = "dtpBHYTToDate";
			this.dtpBHYTToDate.Size = new global::System.Drawing.Size(101, 21);
			this.dtpBHYTToDate.TabIndex = 362;
			this.dtpBHYTToDate.Tag = "NO";
			this.dtpBHYTToDate.Value = new global::System.DateTime(2014, 4, 29, 0, 0, 0, 0);
			this.dtpBHYTToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtDiaChi.BackColor = global::System.Drawing.Color.White;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(105, 84);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(252, 21);
			this.txtDiaChi.TabIndex = 368;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(3, 4);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(98, 24);
			this.label19.TabIndex = 7;
			this.label19.Text = "Mã lần khám:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.ForeColor = global::System.Drawing.Color.Red;
			this.label26.Location = new global::System.Drawing.Point(13, 183);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(88, 24);
			this.label26.TabIndex = 27;
			this.label26.Text = "ICD-10:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(6, 84);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(95, 21);
			this.label4.TabIndex = 369;
			this.label4.Text = "Địa chỉ BN:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(3, 57);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(98, 24);
			this.label20.TabIndex = 5;
			this.label20.Text = "Tên bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtICD1.BackColor = global::System.Drawing.Color.White;
			this.txtICD1.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtICD1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtICD1.ForeColor = global::System.Drawing.Color.Red;
			this.txtICD1.Location = new global::System.Drawing.Point(105, 185);
			this.txtICD1.Name = "txtICD1";
			this.txtICD1.ReadOnly = true;
			this.txtICD1.Size = new global::System.Drawing.Size(207, 22);
			this.txtICD1.TabIndex = 28;
			this.txtICD1.Visible = false;
			this.txtPtramBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(318, 108);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(39, 23);
			this.txtPtramBHYT.TabIndex = 367;
			this.txtPtramBHYT.Text = "80%";
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPtramBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(259, 7);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(100, 21);
			this.txtPatient_ID.TabIndex = 6;
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatient_Code.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(107, 6);
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.ReadOnly = true;
			this.txtPatient_Code.Size = new global::System.Drawing.Size(146, 23);
			this.txtPatient_Code.TabIndex = 8;
			this.txtPatient_Code.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtObjectType_Name.BackColor = global::System.Drawing.Color.White;
			this.txtObjectType_Name.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(259, 34);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(98, 21);
			this.txtObjectType_Name.TabIndex = 335;
			this.txtObjectType_Name.Text = "BHYT";
			this.txtObjectType_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtObjectType_Code.BackColor = global::System.Drawing.Color.White;
			this.txtObjectType_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Code.Location = new global::System.Drawing.Point(234, 185);
			this.txtObjectType_Code.Name = "txtObjectType_Code";
			this.txtObjectType_Code.Size = new global::System.Drawing.Size(47, 21);
			this.txtObjectType_Code.TabIndex = 346;
			this.txtObjectType_Code.Visible = false;
			this.dtInput_Date.BackColor = global::System.Drawing.Color.White;
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DisabledBackColor = global::System.Drawing.Color.WhiteSmoke;
			this.dtInput_Date.DisabledForeColor = global::System.Drawing.Color.Black;
			this.dtInput_Date.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInput_Date.Location = new global::System.Drawing.Point(107, 34);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(146, 21);
			this.dtInput_Date.TabIndex = 36;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.dtInput_Date.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.lblBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBHYT.Location = new global::System.Drawing.Point(6, 107);
			this.lblBHYT.Name = "lblBHYT";
			this.lblBHYT.Size = new global::System.Drawing.Size(95, 24);
			this.lblBHYT.TabIndex = 337;
			this.lblBHYT.Text = "Thông tin BHYT:";
			this.lblBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new global::System.Drawing.Point(11, 32);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(90, 24);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày tiếp đón:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtSoBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.Location = new global::System.Drawing.Point(105, 108);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(208, 23);
			this.txtSoBHYT.TabIndex = 336;
			this.txtSoBHYT.Text = "HT3010100100009";
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(105, 58);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(252, 24);
			this.txtPatientName.TabIndex = 334;
			this.txtPatientName.Text = "Nguyễn Thanh Hải";
			this.txtPatientName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblMessage.BackColor = global::System.Drawing.SystemColors.Control;
			this.lblMessage.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.Location = new global::System.Drawing.Point(0, -3);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(365, 36);
			this.lblMessage.TabIndex = 549;
			this.lblMessage.Text = "In phôi BHYT bởi Nguyễn Thu Hằng lúc 01/01/2050 19:17:26";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblMessage.Visible = false;
			this.cmdChuyenDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenDT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenDT.Image");
			this.cmdChuyenDT.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChuyenDT.Location = new global::System.Drawing.Point(9, 49);
			this.cmdChuyenDT.Name = "cmdChuyenDT";
			this.cmdChuyenDT.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdChuyenDT.Size = new global::System.Drawing.Size(142, 37);
			this.cmdChuyenDT.TabIndex = 359;
			this.cmdChuyenDT.Text = "Chuyển đối tượng KCB";
			this.cmdChuyenDT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.panel2.Controls.Add(this.tabThongTinThanhToan);
			this.panel2.Controls.Add(this.tabThongTinCanThanhToan);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(365, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(881, 659);
			this.panel2.TabIndex = 30;
			this.tabThongTinThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabThongTinThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinThanhToan.Location = new global::System.Drawing.Point(0, 538);
			this.tabThongTinThanhToan.Name = "tabThongTinThanhToan";
			this.tabThongTinThanhToan.Size = new global::System.Drawing.Size(881, 121);
			this.tabThongTinThanhToan.TabIndex = 116;
			this.tabThongTinThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPagePayment,
				this.tabPagePhieuChi
			});
			this.tabThongTinThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabPagePayment.Controls.Add(this.grdPayment);
			this.tabPagePayment.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePayment.Name = "tabPagePayment";
			this.tabPagePayment.Size = new global::System.Drawing.Size(879, 97);
			this.tabPagePayment.TabStop = true;
			this.tabPagePayment.Text = "Lịch sử thanh toán (Alt +4)";
			this.grdPayment.AlternatingColors = true;
			this.grdPayment.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdPayment.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPayment.ContextMenuStrip = this.ctxBienlai;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPayment_DesignTimeLayout.LayoutString");
			this.grdPayment.DesignTimeLayout = gridEXLayout2;
			this.grdPayment.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPayment.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPayment.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPayment.GroupByBoxFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPayment.GroupByBoxFormatStyle.BackColorGradient = global::System.Drawing.SystemColors.Control;
			this.grdPayment.GroupByBoxVisible = false;
			this.grdPayment.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPayment.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPayment.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPayment.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPayment.Location = new global::System.Drawing.Point(0, 0);
			this.grdPayment.Name = "grdPayment";
			this.grdPayment.RecordNavigator = true;
			this.grdPayment.RowFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPayment.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowPosition;
			this.grdPayment.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.SelectedFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPayment.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPayment.Size = new global::System.Drawing.Size(879, 97);
			this.grdPayment.TabIndex = 8;
			this.grdPayment.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPayment.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPayment.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.tabPagePhieuChi.Controls.Add(this.grdPhieuChi);
			this.tabPagePhieuChi.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePhieuChi.Name = "tabPagePhieuChi";
			this.tabPagePhieuChi.Size = new global::System.Drawing.Size(879, 97);
			this.tabPagePhieuChi.TabStop = true;
			this.tabPagePhieuChi.Text = "Lịch sử trả lại tiền (Phiếu chi)  (Alt + 5)";
			this.grdPhieuChi.AlternatingColors = true;
			this.grdPhieuChi.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdPhieuChi.BackColor = global::System.Drawing.SystemColors.Control;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdPhieuChi_DesignTimeLayout.LayoutString");
			this.grdPhieuChi.DesignTimeLayout = gridEXLayout3;
			this.grdPhieuChi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuChi.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPhieuChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuChi.GroupByBoxFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPhieuChi.GroupByBoxFormatStyle.BackColorGradient = global::System.Drawing.SystemColors.Control;
			this.grdPhieuChi.GroupByBoxVisible = false;
			this.grdPhieuChi.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieuChi.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPhieuChi.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPhieuChi.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuChi.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuChi.Location = new global::System.Drawing.Point(0, 0);
			this.grdPhieuChi.Name = "grdPhieuChi";
			this.grdPhieuChi.RecordNavigator = true;
			this.grdPhieuChi.RowFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPhieuChi.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuChi.SelectedFormatStyle.BackColor = global::System.Drawing.Color.PaleTurquoise;
			this.grdPhieuChi.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuChi.Size = new global::System.Drawing.Size(879, 97);
			this.grdPhieuChi.TabIndex = 9;
			this.grdPhieuChi.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuChi.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuChi.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieuChi.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.tabThongTinCanThanhToan.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.tabThongTinCanThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinCanThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.tabThongTinCanThanhToan.Name = "tabThongTinCanThanhToan";
			this.tabThongTinCanThanhToan.Size = new global::System.Drawing.Size(881, 538);
			this.tabThongTinCanThanhToan.TabIndex = 115;
			this.tabThongTinCanThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabpageThongTinThanhToan,
				this.tabPageThongTinChiTietThanhToan,
				this.TabPageTamung,
				this.tabPageThongTinDaThanhToan,
				this.TabpageCauhinh
			});
			this.tabThongTinCanThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabpageThongTinThanhToan.Controls.Add(this.panel4);
			this.tabpageThongTinThanhToan.Controls.Add(this.pnlThongtintien);
			this.tabpageThongTinThanhToan.Controls.Add(this.grpChucNangThanhToan);
			this.tabpageThongTinThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageThongTinThanhToan.Name = "tabpageThongTinThanhToan";
			this.tabpageThongTinThanhToan.Size = new global::System.Drawing.Size(879, 514);
			this.tabpageThongTinThanhToan.TabStop = true;
			this.tabpageThongTinThanhToan.Text = "Tổng hợp(Alt+1)";
			this.panel4.Controls.Add(this.uiTabHoadon_chiphi);
			this.panel4.Controls.Add(this.panel5);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(549, 472);
			this.panel4.TabIndex = 363;
			this.uiTabHoadon_chiphi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTabHoadon_chiphi.Location = new global::System.Drawing.Point(0, 0);
			this.uiTabHoadon_chiphi.Name = "uiTabHoadon_chiphi";
			this.uiTabHoadon_chiphi.Size = new global::System.Drawing.Size(549, 327);
			this.uiTabHoadon_chiphi.TabIndex = 363;
			this.uiTabHoadon_chiphi.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabpageKCB,
				this.tabpageHoaDon
			});
			this.uiTabHoadon_chiphi.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabpageKCB.Controls.Add(this.grdDSKCB);
			this.tabpageKCB.Controls.Add(this.pnlSeri);
			this.tabpageKCB.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageKCB.Name = "tabpageKCB";
			this.tabpageKCB.Size = new global::System.Drawing.Size(547, 303);
			this.tabpageKCB.TabStop = true;
			this.tabpageKCB.Text = "Chi phí";
			this.tabpageKCB.ToolTipText = "Nhấn phím tắt F8 để chọn Thông tin Khám chữa bệnh";
			this.grdDSKCB.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdDSKCB.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdDSKCB.ColumnAutoResize = true;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdDSKCB_DesignTimeLayout.LayoutString");
			this.grdDSKCB.DesignTimeLayout = gridEXLayout4;
			this.grdDSKCB.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDSKCB.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdDSKCB.GridLineColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdDSKCB.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdDSKCB.GroupByBoxVisible = false;
			this.grdDSKCB.Location = new global::System.Drawing.Point(0, 0);
			this.grdDSKCB.Name = "grdDSKCB";
			this.grdDSKCB.Office2007CustomColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdDSKCB.Size = new global::System.Drawing.Size(547, 243);
			this.grdDSKCB.TabIndex = 2;
			this.toolTip1.SetToolTip(this.grdDSKCB, "Danh sách các loại chi phí khám chữa bệnh. Có thể nhấn F2 để xem chi tiết");
			this.grdDSKCB.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDSKCB.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdDSKCB.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDSKCB.TreeLineColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdDSKCB.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlSeri.Controls.Add(this.txtSerie);
			this.pnlSeri.Controls.Add(this.label44);
			this.pnlSeri.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlSeri.Location = new global::System.Drawing.Point(0, 243);
			this.pnlSeri.Name = "pnlSeri";
			this.pnlSeri.Size = new global::System.Drawing.Size(547, 60);
			this.pnlSeri.TabIndex = 1;
			this.txtSerie.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSerie.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSerie.Enabled = false;
			this.txtSerie.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtSerie.Location = new global::System.Drawing.Point(80, 18);
			this.txtSerie.Name = "txtSerie";
			this.txtSerie.Size = new global::System.Drawing.Size(455, 29);
			this.txtSerie.TabIndex = 41;
			this.txtSerie.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerie.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label44.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label44.AutoSize = true;
			this.label44.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label44.Location = new global::System.Drawing.Point(4, 20);
			this.label44.Name = "label44";
			this.label44.Size = new global::System.Drawing.Size(58, 22);
			this.label44.TabIndex = 40;
			this.label44.Text = "Serie";
			this.tabpageHoaDon.Controls.Add(this.gpThongTinHoaDon);
			this.tabpageHoaDon.Controls.Add(this.grdHoaDonCapPhat);
			this.tabpageHoaDon.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageHoaDon.Name = "tabpageHoaDon";
			this.tabpageHoaDon.Size = new global::System.Drawing.Size(547, 303);
			this.tabpageHoaDon.TabStop = true;
			this.tabpageHoaDon.Text = "Hóa đơn đỏ";
			this.tabpageHoaDon.ToolTipText = "Nhấn phím tắt F7 để chọn Thông tin hóa đơn";
			this.gpThongTinHoaDon.AutoScroll = true;
			this.gpThongTinHoaDon.Controls.Add(this.cmdLoadLaiHoaDon);
			this.gpThongTinHoaDon.Controls.Add(this.label5);
			this.gpThongTinHoaDon.Controls.Add(this.txtserihientai);
			this.gpThongTinHoaDon.Controls.Add(this.cmdKhaibaoHoadondo);
			this.gpThongTinHoaDon.Controls.Add(this.label18);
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
			this.gpThongTinHoaDon.Size = new global::System.Drawing.Size(547, 179);
			this.gpThongTinHoaDon.TabIndex = 360;
			this.gpThongTinHoaDon.Text = "Thông tin hóa đơn";
			this.cmdLoadLaiHoaDon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLoadLaiHoaDon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLoadLaiHoaDon.Image");
			this.cmdLoadLaiHoaDon.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLoadLaiHoaDon.Location = new global::System.Drawing.Point(372, 20);
			this.cmdLoadLaiHoaDon.Name = "cmdLoadLaiHoaDon";
			this.cmdLoadLaiHoaDon.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdLoadLaiHoaDon.Size = new global::System.Drawing.Size(142, 37);
			this.cmdLoadLaiHoaDon.TabIndex = 387;
			this.cmdLoadLaiHoaDon.Text = "Lấy lại thông tin";
			this.cmdLoadLaiHoaDon.ToolTipText = "Lấy lại thông tin hoá đơn";
			this.cmdLoadLaiHoaDon.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdLoadLaiHoaDon.Click += new global::System.EventHandler(this.cmdLoadLaiHoaDon_Click);
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(10, 154);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(79, 15);
			this.label5.TabIndex = 362;
			this.label5.Text = "Serie hiện tại";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtserihientai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtserihientai.Location = new global::System.Drawing.Point(96, 150);
			this.txtserihientai.Name = "txtserihientai";
			this.txtserihientai.ReadOnly = true;
			this.txtserihientai.Size = new global::System.Drawing.Size(151, 21);
			this.txtserihientai.TabIndex = 361;
			this.cmdKhaibaoHoadondo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdKhaibaoHoadondo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKhaibaoHoadondo.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdKhaibaoHoadondo.Image");
			this.cmdKhaibaoHoadondo.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdKhaibaoHoadondo.Location = new global::System.Drawing.Point(-1656, 148);
			this.cmdKhaibaoHoadondo.Name = "cmdKhaibaoHoadondo";
			this.cmdKhaibaoHoadondo.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdKhaibaoHoadondo.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdKhaibaoHoadondo.Size = new global::System.Drawing.Size(152, 35);
			this.cmdKhaibaoHoadondo.TabIndex = 360;
			this.cmdKhaibaoHoadondo.Text = "Khai báo hóa đơn đỏ";
			this.cmdKhaibaoHoadondo.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(10, 127);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(79, 15);
			this.label18.TabIndex = 55;
			this.label18.Text = "Serie cuối";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(10, 101);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(79, 15);
			this.label22.TabIndex = 50;
			this.label22.Text = "Serie Đầu";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSerieCuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerieCuoi.Location = new global::System.Drawing.Point(96, 123);
			this.txtSerieCuoi.Name = "txtSerieCuoi";
			this.txtSerieCuoi.ReadOnly = true;
			this.txtSerieCuoi.Size = new global::System.Drawing.Size(151, 21);
			this.txtSerieCuoi.TabIndex = 49;
			this.txtSerieDau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerieDau.Location = new global::System.Drawing.Point(96, 97);
			this.txtSerieDau.Name = "txtSerieDau";
			this.txtSerieDau.ReadOnly = true;
			this.txtSerieDau.Size = new global::System.Drawing.Size(151, 21);
			this.txtSerieDau.TabIndex = 48;
			this.txtMaQuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQuyen.Location = new global::System.Drawing.Point(96, 71);
			this.txtMaQuyen.Name = "txtMaQuyen";
			this.txtMaQuyen.ReadOnly = true;
			this.txtMaQuyen.Size = new global::System.Drawing.Size(151, 21);
			this.txtMaQuyen.TabIndex = 39;
			this.label43.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label43.Location = new global::System.Drawing.Point(10, 75);
			this.label43.Name = "label43";
			this.label43.Size = new global::System.Drawing.Size(79, 15);
			this.label43.TabIndex = 38;
			this.label43.Text = "Mã quyển";
			this.label43.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKiHieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKiHieu.Location = new global::System.Drawing.Point(96, 45);
			this.txtKiHieu.Name = "txtKiHieu";
			this.txtKiHieu.ReadOnly = true;
			this.txtKiHieu.Size = new global::System.Drawing.Size(151, 21);
			this.txtKiHieu.TabIndex = 37;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.Location = new global::System.Drawing.Point(10, 49);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(79, 15);
			this.label42.TabIndex = 36;
			this.label42.Text = "Ký hiệu";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMauHD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauHD.Location = new global::System.Drawing.Point(96, 19);
			this.txtMauHD.Name = "txtMauHD";
			this.txtMauHD.ReadOnly = true;
			this.txtMauHD.Size = new global::System.Drawing.Size(151, 21);
			this.txtMauHD.TabIndex = 35;
			this.label41.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label41.Location = new global::System.Drawing.Point(10, 23);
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
			this.grdHoaDonCapPhat.Size = new global::System.Drawing.Size(547, 124);
			this.grdHoaDonCapPhat.TabIndex = 49;
			this.grdHoaDonCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.panel5.Controls.Add(this.cmdCreatePres);
			this.panel5.Controls.Add(this.cmdNhapDichVu);
			this.panel5.Controls.Add(this.cmdChuyenGiamDinh);
			this.panel5.Controls.Add(this.cmdDanhsachinphoi);
			this.panel5.Controls.Add(this.cmdChiphithem);
			this.panel5.Controls.Add(this.cmdChuyenDT);
			this.panel5.Controls.Add(this.cmdHoanung);
			this.panel5.Controls.Add(this.pnlBHYT);
			this.panel5.Controls.Add(this.cmdChuyenCLS);
			this.panel5.Controls.Add(this.cmdDungChuyenCLS);
			this.panel5.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel5.Location = new global::System.Drawing.Point(0, 327);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(549, 145);
			this.panel5.TabIndex = 362;
			this.cmdCreatePres.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCreatePres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCreatePres.Image");
			this.cmdCreatePres.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCreatePres.Location = new global::System.Drawing.Point(154, 92);
			this.cmdCreatePres.Name = "cmdCreatePres";
			this.cmdCreatePres.Office2007CustomColor = global::System.Drawing.Color.Yellow;
			this.cmdCreatePres.Size = new global::System.Drawing.Size(142, 37);
			this.cmdCreatePres.TabIndex = 386;
			this.cmdCreatePres.Text = "Kê đơn thuốc";
			this.toolTip1.SetToolTip(this.cmdCreatePres, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.cmdCreatePres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdCreatePres.Click += new global::System.EventHandler(this.cmdCreatePres_Click);
			this.cmdNhapDichVu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNhapDichVu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapDichVu.Image");
			this.cmdNhapDichVu.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdNhapDichVu.Location = new global::System.Drawing.Point(302, 49);
			this.cmdNhapDichVu.Name = "cmdNhapDichVu";
			this.cmdNhapDichVu.Office2007CustomColor = global::System.Drawing.Color.Yellow;
			this.cmdNhapDichVu.Size = new global::System.Drawing.Size(142, 37);
			this.cmdNhapDichVu.TabIndex = 385;
			this.cmdNhapDichVu.Text = "Nhập dịch vụ";
			this.toolTip1.SetToolTip(this.cmdNhapDichVu, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.cmdNhapDichVu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdNhapDichVu.Click += new global::System.EventHandler(this.cmdNhapDichVu_Click);
			this.cmdChuyenGiamDinh.Enabled = false;
			this.cmdChuyenGiamDinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenGiamDinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenGiamDinh.Image");
			this.cmdChuyenGiamDinh.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChuyenGiamDinh.Location = new global::System.Drawing.Point(154, 49);
			this.cmdChuyenGiamDinh.Name = "cmdChuyenGiamDinh";
			this.cmdChuyenGiamDinh.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdChuyenGiamDinh.Size = new global::System.Drawing.Size(142, 37);
			this.cmdChuyenGiamDinh.TabIndex = 384;
			this.cmdChuyenGiamDinh.Tag = "0";
			this.cmdChuyenGiamDinh.Text = "Chuyển giám định";
			this.cmdChuyenGiamDinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdChuyenGiamDinh.Click += new global::System.EventHandler(this.cmdChuyenGiamDinh_Click);
			this.cmdDanhsachinphoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDanhsachinphoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDanhsachinphoi.Image");
			this.cmdDanhsachinphoi.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdDanhsachinphoi.Location = new global::System.Drawing.Point(9, 92);
			this.cmdDanhsachinphoi.Name = "cmdDanhsachinphoi";
			this.cmdDanhsachinphoi.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdDanhsachinphoi.Size = new global::System.Drawing.Size(142, 37);
			this.cmdDanhsachinphoi.TabIndex = 383;
			this.cmdDanhsachinphoi.Tag = "0";
			this.cmdDanhsachinphoi.Text = "Danh sách đã in phơi";
			this.cmdDanhsachinphoi.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdDanhsachinphoi.Click += new global::System.EventHandler(this.cmdDanhsachinphoi_Click);
			this.cmdChiphithem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChiphithem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChiphithem.Image");
			this.cmdChiphithem.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdChiphithem.Location = new global::System.Drawing.Point(302, 92);
			this.cmdChiphithem.Name = "cmdChiphithem";
			this.cmdChiphithem.Office2007CustomColor = global::System.Drawing.Color.Yellow;
			this.cmdChiphithem.Size = new global::System.Drawing.Size(142, 37);
			this.cmdChiphithem.TabIndex = 382;
			this.cmdChiphithem.Text = "Chi phí thêm";
			this.toolTip1.SetToolTip(this.cmdChiphithem, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.cmdChiphithem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdHoanung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHoanung.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHoanung.Image");
			this.cmdHoanung.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHoanung.Location = new global::System.Drawing.Point(302, 8);
			this.cmdHoanung.Name = "cmdHoanung";
			this.cmdHoanung.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdHoanung.Size = new global::System.Drawing.Size(142, 37);
			this.cmdHoanung.TabIndex = 376;
			this.cmdHoanung.Tag = "0";
			this.cmdHoanung.Text = "Hoàn ứng";
			this.cmdHoanung.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.pnlBHYT.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBHYT.Location = new global::System.Drawing.Point(0, 135);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new global::System.Drawing.Size(549, 10);
			this.pnlBHYT.TabIndex = 367;
			this.cmdChuyenCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenCLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenCLS.Image");
			this.cmdChuyenCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdChuyenCLS.Location = new global::System.Drawing.Point(9, 7);
			this.cmdChuyenCLS.Name = "cmdChuyenCLS";
			this.cmdChuyenCLS.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdChuyenCLS.Size = new global::System.Drawing.Size(142, 37);
			this.cmdChuyenCLS.TabIndex = 53;
			this.cmdChuyenCLS.Text = "Chuyển cận";
			this.cmdChuyenCLS.ToolTipText = "Phím tắt Ctrl + T";
			this.cmdChuyenCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdChuyenCLS.Click += new global::System.EventHandler(this.cmdChuyenCLS_Click);
			this.cmdDungChuyenCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDungChuyenCLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDungChuyenCLS.Image");
			this.cmdDungChuyenCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDungChuyenCLS.Location = new global::System.Drawing.Point(154, 7);
			this.cmdDungChuyenCLS.Name = "cmdDungChuyenCLS";
			this.cmdDungChuyenCLS.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdDungChuyenCLS.Size = new global::System.Drawing.Size(142, 37);
			this.cmdDungChuyenCLS.TabIndex = 54;
			this.cmdDungChuyenCLS.Text = "Hủy chuyển cận";
			this.cmdDungChuyenCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdDungChuyenCLS.Click += new global::System.EventHandler(this.cmdDungChuyenCLS_Click);
			this.pnlThongtintien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlThongtintien.Controls.Add(this.cmdCalculator);
			this.pnlThongtintien.Controls.Add(this.lblThuathieu);
			this.pnlThongtintien.Controls.Add(this.txtThuathieu);
			this.pnlThongtintien.Controls.Add(this.label7);
			this.pnlThongtintien.Controls.Add(this.txtPttt);
			this.pnlThongtintien.Controls.Add(this.chkLayHoadon);
			this.pnlThongtintien.Controls.Add(this.cmdHuyThanhToan);
			this.pnlThongtintien.Controls.Add(this.label2);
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
			this.pnlThongtintien.Controls.Add(this.lblTiennop);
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
			this.pnlThongtintien.Controls.Add(this.label38);
			this.pnlThongtintien.Controls.Add(this.txtDachietkhau);
			this.pnlThongtintien.Controls.Add(this.txtTienChietkhau);
			this.pnlThongtintien.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.pnlThongtintien.Location = new global::System.Drawing.Point(549, 0);
			this.pnlThongtintien.Name = "pnlThongtintien";
			this.pnlThongtintien.Size = new global::System.Drawing.Size(330, 472);
			this.pnlThongtintien.TabIndex = 362;
			this.cmdCalculator.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdCalculator.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCalculator.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCalculator.Image");
			this.cmdCalculator.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCalculator.Location = new global::System.Drawing.Point(1, 1);
			this.cmdCalculator.Name = "cmdCalculator";
			this.cmdCalculator.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdCalculator.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdCalculator.Size = new global::System.Drawing.Size(36, 25);
			this.cmdCalculator.TabIndex = 23;
			this.toolTip1.SetToolTip(this.cmdCalculator, "Máy tính ");
			this.cmdCalculator.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.lblThuathieu.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.lblThuathieu.ForeColor = global::System.Drawing.Color.Red;
			this.lblThuathieu.Location = new global::System.Drawing.Point(7, 332);
			this.lblThuathieu.Name = "lblThuathieu";
			this.lblThuathieu.Size = new global::System.Drawing.Size(143, 24);
			this.lblThuathieu.TabIndex = 387;
			this.lblThuathieu.Text = "Thừa thiếu:";
			this.lblThuathieu.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.lblThuathieu, "Số tiền thực tế Bệnh nhân phải nộp(Tổng tiền tạm ứng - Tổng tiền Dịch vụ)");
			this.txtThuathieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtThuathieu.BackColor = global::System.Drawing.Color.White;
			this.txtThuathieu.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtThuathieu.ForeColor = global::System.Drawing.Color.Red;
			this.txtThuathieu.Location = new global::System.Drawing.Point(154, 331);
			this.txtThuathieu.Name = "txtThuathieu";
			this.txtThuathieu.ReadOnly = true;
			this.txtThuathieu.Size = new global::System.Drawing.Size(167, 26);
			this.txtThuathieu.TabIndex = 386;
			this.txtThuathieu.Tag = "NO";
			this.txtThuathieu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtThuathieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(7, 361);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(143, 24);
			this.label7.TabIndex = 381;
			this.label7.Text = "Phương thức T.Toán:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPttt._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtPttt._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPttt._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPttt.AddValues = true;
			this.txtPttt.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPttt.AutoCompleteList");
			this.txtPttt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPttt.CaseSensitive = false;
			this.txtPttt.CompareNoID = true;
			this.txtPttt.DefaultCode = "-1";
			this.txtPttt.DefaultID = "-1";
			this.txtPttt.Drug_ID = null;
			this.txtPttt.ExtraWidth = 0;
			this.txtPttt.FillValueAfterSelect = false;
			this.txtPttt.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPttt.LOAI_DANHMUC = "PHUONGTHUCTHANHTOAN";
			this.txtPttt.Location = new global::System.Drawing.Point(154, 362);
			this.txtPttt.MaxHeight = 150;
			this.txtPttt.MinTypedCharacters = 2;
			this.txtPttt.MyCode = "-1";
			this.txtPttt.MyID = "-1";
			this.txtPttt.Name = "txtPttt";
			this.txtPttt.RaiseEvent = false;
			this.txtPttt.RaiseEventEnter = false;
			this.txtPttt.RaiseEventEnterWhenEmpty = false;
			this.txtPttt.SelectedIndex = -1;
			this.txtPttt.Size = new global::System.Drawing.Size(167, 21);
			this.txtPttt.splitChar = '@';
			this.txtPttt.splitCharIDAndCode = '#';
			this.txtPttt.TabIndex = 380;
			this.txtPttt.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtPttt, "Nhấn vào đây để xem và bổ sung thêm danh mục dân tộc");
			this.txtPttt.txtMyCode = null;
			this.txtPttt.txtMyCode_Edit = null;
			this.txtPttt.txtMyID = null;
			this.txtPttt.txtMyID_Edit = null;
			this.txtPttt.txtMyName = null;
			this.txtPttt.txtMyName_Edit = null;
			this.txtPttt.txtNext = null;
			this.chkLayHoadon.AutoSize = true;
			this.chkLayHoadon.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLayHoadon.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.chkLayHoadon.Location = new global::System.Drawing.Point(154, 411);
			this.chkLayHoadon.Name = "chkLayHoadon";
			this.chkLayHoadon.Size = new global::System.Drawing.Size(135, 20);
			this.chkLayHoadon.TabIndex = 379;
			this.chkLayHoadon.Text = "Lấy hóa đơn đỏ?";
			this.toolTip1.SetToolTip(this.chkLayHoadon, "Nhấn vào đây nếu muốn lấy seri hóa đơn đỏ hiện tại cho lần thanh toán này");
			this.chkLayHoadon.UseVisualStyleBackColor = true;
			this.cmdHuyThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuyThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyThanhToan.Image");
			this.cmdHuyThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyThanhToan.Location = new global::System.Drawing.Point(6, 432);
			this.cmdHuyThanhToan.Name = "cmdHuyThanhToan";
			this.cmdHuyThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdHuyThanhToan.Office2007CustomColor = global::System.Drawing.Color.Yellow;
			this.cmdHuyThanhToan.Size = new global::System.Drawing.Size(138, 35);
			this.cmdHuyThanhToan.TabIndex = 18;
			this.cmdHuyThanhToan.Text = "Hủy thanh toán";
			this.toolTip1.SetToolTip(this.cmdHuyThanhToan, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.cmdHuyThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label2.Location = new global::System.Drawing.Point(1, 273);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(149, 24);
			this.label2.TabIndex = 375;
			this.label2.Text = "Sẽ chiết khấu:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkChietkhauthem.AutoSize = true;
			this.chkChietkhauthem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChietkhauthem.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkChietkhauthem.Location = new global::System.Drawing.Point(154, 390);
			this.chkChietkhauthem.Name = "chkChietkhauthem";
			this.chkChietkhauthem.Size = new global::System.Drawing.Size(139, 20);
			this.chkChietkhauthem.TabIndex = 376;
			this.chkChietkhauthem.Text = "Chiết khấu thêm?";
			this.toolTip1.SetToolTip(this.chkChietkhauthem, "Nhấn vào đây nếu muốn chiết khấu theo toàn hóa đơn");
			this.chkChietkhauthem.UseVisualStyleBackColor = true;
			this.txtTongtienDCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongtienDCT.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTongtienDCT.Location = new global::System.Drawing.Point(154, 55);
			this.txtTongtienDCT.Name = "txtTongtienDCT";
			this.txtTongtienDCT.Size = new global::System.Drawing.Size(167, 23);
			this.txtTongtienDCT.TabIndex = 373;
			this.txtTongtienDCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTongtienDCT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.Location = new global::System.Drawing.Point(7, 55);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(143, 24);
			this.label37.TabIndex = 372;
			this.label37.Text = "Tổng tiền Đồng chi trả:";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label9.Location = new global::System.Drawing.Point(7, 214);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 24);
			this.label9.TabIndex = 371;
			this.label9.Text = "Đã thu:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtsotiendathu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsotiendathu.BackColor = global::System.Drawing.Color.White;
			this.txtsotiendathu.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtsotiendathu.Location = new global::System.Drawing.Point(154, 214);
			this.txtsotiendathu.Name = "txtsotiendathu";
			this.txtsotiendathu.ReadOnly = true;
			this.txtsotiendathu.Size = new global::System.Drawing.Size(167, 26);
			this.txtsotiendathu.TabIndex = 370;
			this.txtsotiendathu.Tag = "NO";
			this.txtsotiendathu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtsotiendathu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThanhToan.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdThanhToan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThanhToan.Image");
			this.cmdThanhToan.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThanhToan.Location = new global::System.Drawing.Point(154, 432);
			this.cmdThanhToan.Name = "cmdThanhToan";
			this.cmdThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdThanhToan.Office2007CustomColor = global::System.Drawing.Color.Red;
			this.cmdThanhToan.Size = new global::System.Drawing.Size(167, 35);
			this.cmdThanhToan.TabIndex = 369;
			this.cmdThanhToan.Text = "&Thanh toán";
			this.cmdThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdThanhToan.Click += new global::System.EventHandler(this.cmdThanhToan_Click_1);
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
			this.txtPtramBHChiTra.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Navy;
			this.label12.Location = new global::System.Drawing.Point(7, 5);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(143, 24);
			this.label12.TabIndex = 27;
			this.label12.Text = "Ngày thanh toán:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtPaymentDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtPaymentDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtPaymentDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtPaymentDate.DropDownCalendar.Name = "";
			this.dtPaymentDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtPaymentDate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtPaymentDate.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.dtPaymentDate.Location = new global::System.Drawing.Point(154, 6);
			this.dtPaymentDate.Name = "dtPaymentDate";
			this.dtPaymentDate.ShowUpDown = true;
			this.dtPaymentDate.Size = new global::System.Drawing.Size(168, 22);
			this.dtPaymentDate.TabIndex = 363;
			this.dtPaymentDate.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.dtPaymentDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label8.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(7, 30);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(143, 24);
			this.label8.TabIndex = 0;
			this.label8.Text = "Tổng tiền:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblTiennop.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.lblTiennop.ForeColor = global::System.Drawing.Color.Navy;
			this.lblTiennop.Location = new global::System.Drawing.Point(7, 303);
			this.lblTiennop.Name = "lblTiennop";
			this.lblTiennop.Size = new global::System.Drawing.Size(143, 24);
			this.lblTiennop.TabIndex = 353;
			this.lblTiennop.Text = "Tổng tiền DV:";
			this.lblTiennop.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTongChiPhi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongChiPhi.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTongChiPhi.Location = new global::System.Drawing.Point(154, 30);
			this.txtTongChiPhi.Name = "txtTongChiPhi";
			this.txtTongChiPhi.Size = new global::System.Drawing.Size(167, 23);
			this.txtTongChiPhi.TabIndex = 337;
			this.txtTongChiPhi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTongChiPhi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTuTuc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTuTuc.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtTuTuc.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuTuc.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTuTuc.Location = new global::System.Drawing.Point(154, 156);
			this.txtTuTuc.Name = "txtTuTuc";
			this.txtTuTuc.Size = new global::System.Drawing.Size(167, 23);
			this.txtTuTuc.TabIndex = 343;
			this.txtTuTuc.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTuTuc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoTienCanNop.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoTienCanNop.BackColor = global::System.Drawing.Color.White;
			this.txtSoTienCanNop.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtSoTienCanNop.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtSoTienCanNop.Location = new global::System.Drawing.Point(154, 300);
			this.txtSoTienCanNop.Name = "txtSoTienCanNop";
			this.txtSoTienCanNop.ReadOnly = true;
			this.txtSoTienCanNop.Size = new global::System.Drawing.Size(167, 26);
			this.txtSoTienCanNop.TabIndex = 351;
			this.txtSoTienCanNop.Tag = "NO";
			this.txtSoTienCanNop.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSoTienCanNop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(7, 156);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(143, 24);
			this.label11.TabIndex = 342;
			this.label11.Text = "Tự túc (3):";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(7, 131);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(143, 24);
			this.label10.TabIndex = 340;
			this.label10.Text = "Phụ thu (2):";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBNPhaiTra.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBNPhaiTra.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtBNPhaiTra.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNPhaiTra.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtBNPhaiTra.Location = new global::System.Drawing.Point(154, 182);
			this.txtBNPhaiTra.Name = "txtBNPhaiTra";
			this.txtBNPhaiTra.Size = new global::System.Drawing.Size(167, 26);
			this.txtBNPhaiTra.TabIndex = 347;
			this.txtBNPhaiTra.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBNPhaiTra.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPhuThu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPhuThu.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtPhuThu.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuThu.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtPhuThu.Location = new global::System.Drawing.Point(154, 131);
			this.txtPhuThu.Name = "txtPhuThu";
			this.txtPhuThu.Size = new global::System.Drawing.Size(167, 23);
			this.txtPhuThu.TabIndex = 341;
			this.txtPhuThu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtPhuThu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label14.Location = new global::System.Drawing.Point(7, 182);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(143, 31);
			this.label14.TabIndex = 346;
			this.label14.Text = "Tổng BN phải trả (1+2+3):";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(7, 105);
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
			this.txtBHCT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtBNCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBNCT.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtBNCT.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBNCT.Font = new global::System.Drawing.Font("Arial", 10.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNCT.Location = new global::System.Drawing.Point(154, 106);
			this.txtBNCT.Name = "txtBNCT";
			this.txtBNCT.Size = new global::System.Drawing.Size(167, 23);
			this.txtBNCT.TabIndex = 345;
			this.txtBNCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBNCT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(7, 79);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(143, 24);
			this.label15.TabIndex = 348;
			this.label15.Text = "BHYT chi trả :";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label38.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label38.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label38.Location = new global::System.Drawing.Point(1, 244);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(149, 24);
			this.label38.TabIndex = 378;
			this.label38.Text = "Đã chiết khấu:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDachietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDachietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtDachietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtDachietkhau.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDachietkhau.Location = new global::System.Drawing.Point(154, 242);
			this.txtDachietkhau.Name = "txtDachietkhau";
			this.txtDachietkhau.ReadOnly = true;
			this.txtDachietkhau.Size = new global::System.Drawing.Size(167, 26);
			this.txtDachietkhau.TabIndex = 377;
			this.txtDachietkhau.Tag = "NO";
			this.txtDachietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtDachietkhau, "Tổng tiền chiết khấu");
			this.txtDachietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.ctxHuyChietkhau.BackColor = global::System.Drawing.SystemColors.Control;
			this.ctxHuyChietkhau.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripMenuItem3,
				this.mnuTutuc,
				this.toolStripMenuItem1,
				this.mnucapnhapgia,
				this.toolStripMenuItem2,
				this.mnuTronggoi,
				this.toolStripMenuItem4,
				this.mnuHuyChietkhau,
				this.toolStripMenuItem5
			});
			this.ctxHuyChietkhau.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.ctxHuyChietkhau.Name = "contextMenuStrip1";
			this.ctxHuyChietkhau.Size = new global::System.Drawing.Size(275, 122);
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new global::System.Drawing.Size(271, 6);
			this.mnuTutuc.Name = "mnuTutuc";
			this.mnuTutuc.Size = new global::System.Drawing.Size(274, 22);
			this.mnuTutuc.Text = "Tự túc";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(271, 6);
			this.mnucapnhapgia.Name = "mnucapnhapgia";
			this.mnucapnhapgia.Size = new global::System.Drawing.Size(274, 22);
			this.mnucapnhapgia.Text = "Cập nhật lại giá theo phần trăm BHYT";
			this.mnucapnhapgia.Click += new global::System.EventHandler(this.mnucapnhapgia_Click);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new global::System.Drawing.Size(271, 6);
			this.mnuTronggoi.Name = "mnuTronggoi";
			this.mnuTronggoi.Size = new global::System.Drawing.Size(274, 22);
			this.mnuTronggoi.Tag = "0";
			this.mnuTronggoi.Text = "Trong gói";
			this.mnuTronggoi.Click += new global::System.EventHandler(this.mnuTronggoi_Click);
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			this.toolStripMenuItem4.Size = new global::System.Drawing.Size(271, 6);
			this.mnuHuyChietkhau.Name = "mnuHuyChietkhau";
			this.mnuHuyChietkhau.Size = new global::System.Drawing.Size(274, 22);
			this.mnuHuyChietkhau.Text = "Hủy tiền chiết khấu chi tiết";
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			this.toolStripMenuItem5.Size = new global::System.Drawing.Size(271, 6);
			this.txtTienChietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTienChietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtTienChietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtTienChietkhau.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtTienChietkhau.Location = new global::System.Drawing.Point(154, 270);
			this.txtTienChietkhau.Name = "txtTienChietkhau";
			this.txtTienChietkhau.ReadOnly = true;
			this.txtTienChietkhau.Size = new global::System.Drawing.Size(169, 26);
			this.txtTienChietkhau.TabIndex = 374;
			this.txtTienChietkhau.Tag = "NO";
			this.txtTienChietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtTienChietkhau, "Tổng tiền chiết khấu");
			this.txtTienChietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.grpChucNangThanhToan.Controls.Add(this.pnlSuangayinphoi);
			this.grpChucNangThanhToan.Controls.Add(this.flowLayoutPanel1);
			this.grpChucNangThanhToan.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grpChucNangThanhToan.Location = new global::System.Drawing.Point(0, 472);
			this.grpChucNangThanhToan.Name = "grpChucNangThanhToan";
			this.grpChucNangThanhToan.Size = new global::System.Drawing.Size(879, 42);
			this.grpChucNangThanhToan.TabIndex = 355;
			this.grpChucNangThanhToan.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.pnlSuangayinphoi.BackColor = global::System.Drawing.SystemColors.Control;
			this.pnlSuangayinphoi.Controls.Add(this.dtNgayInPhoi);
			this.pnlSuangayinphoi.Controls.Add(this.cmdCapnhatngayinphoiBHYT);
			this.pnlSuangayinphoi.Controls.Add(this.cmdHuyInPhoiBHYT);
			this.pnlSuangayinphoi.Controls.Add(this.label17);
			this.pnlSuangayinphoi.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pnlSuangayinphoi.Location = new global::System.Drawing.Point(3, 8);
			this.pnlSuangayinphoi.Name = "pnlSuangayinphoi";
			this.pnlSuangayinphoi.Size = new global::System.Drawing.Size(268, 31);
			this.pnlSuangayinphoi.TabIndex = 550;
			this.pnlSuangayinphoi.Visible = false;
			this.dtNgayInPhoi.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtNgayInPhoi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhoi.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtNgayInPhoi.DropDownCalendar.Name = "";
			this.dtNgayInPhoi.DropDownCalendar.Visible = false;
			this.dtNgayInPhoi.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayInPhoi.IsNullDate = true;
			this.dtNgayInPhoi.Location = new global::System.Drawing.Point(81, 6);
			this.dtNgayInPhoi.Name = "dtNgayInPhoi";
			this.dtNgayInPhoi.Size = new global::System.Drawing.Size(124, 21);
			this.dtNgayInPhoi.TabIndex = 355;
			this.dtNgayInPhoi.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cmdCapnhatngayinphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdCapnhatngayinphoiBHYT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCapnhatngayinphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCapnhatngayinphoiBHYT.Image");
			this.cmdCapnhatngayinphoiBHYT.Location = new global::System.Drawing.Point(238, 6);
			this.cmdCapnhatngayinphoiBHYT.Name = "cmdCapnhatngayinphoiBHYT";
			this.cmdCapnhatngayinphoiBHYT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdCapnhatngayinphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdCapnhatngayinphoiBHYT.Size = new global::System.Drawing.Size(28, 21);
			this.cmdCapnhatngayinphoiBHYT.TabIndex = 357;
			this.cmdCapnhatngayinphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdHuyInPhoiBHYT.Enabled = false;
			this.cmdHuyInPhoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyInPhoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyInPhoiBHYT.Image");
			this.cmdHuyInPhoiBHYT.Location = new global::System.Drawing.Point(208, 6);
			this.cmdHuyInPhoiBHYT.Name = "cmdHuyInPhoiBHYT";
			this.cmdHuyInPhoiBHYT.Size = new global::System.Drawing.Size(28, 21);
			this.cmdHuyInPhoiBHYT.TabIndex = 356;
			this.cmdHuyInPhoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(5, 4);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(78, 24);
			this.label17.TabIndex = 358;
			this.label17.Text = "Ngày in phôi:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.flowLayoutPanel1.Controls.Add(this.cmdInhoadon);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlai);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlaiTonghop);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphieuDCT);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphoiBHYT);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(270, 8);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(606, 31);
			this.flowLayoutPanel1.TabIndex = 22;
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInhoadon.Location = new global::System.Drawing.Point(501, 3);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInhoadon.Size = new global::System.Drawing.Size(102, 27);
			this.cmdInhoadon.TabIndex = 19;
			this.cmdInhoadon.Text = "In hóa đơn";
			this.toolTip1.SetToolTip(this.cmdInhoadon, "Nhấn vào đây để in hóa đơn");
			this.cmdInhoadon.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlai.Location = new global::System.Drawing.Point(393, 3);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlai.Size = new global::System.Drawing.Size(102, 27);
			this.cmdInBienlai.TabIndex = 21;
			this.cmdInBienlai.Text = "In biên lai";
			this.toolTip1.SetToolTip(this.cmdInBienlai, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInBienlai.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdInBienlaiTonghop.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlaiTonghop.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlaiTonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlaiTonghop.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlaiTonghop.Image");
			this.cmdInBienlaiTonghop.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlaiTonghop.Location = new global::System.Drawing.Point(285, 3);
			this.cmdInBienlaiTonghop.Name = "cmdInBienlaiTonghop";
			this.cmdInBienlaiTonghop.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlaiTonghop.Size = new global::System.Drawing.Size(102, 27);
			this.cmdInBienlaiTonghop.TabIndex = 20;
			this.cmdInBienlaiTonghop.Text = "In tổng hợp";
			this.toolTip1.SetToolTip(this.cmdInBienlaiTonghop, "Nhấn vào đây để in biên lai tổng hợp của tất cả các lần thanh toán");
			this.cmdInBienlaiTonghop.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdInphieuDCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphieuDCT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphieuDCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphieuDCT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieuDCT.Image");
			this.cmdInphieuDCT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphieuDCT.Location = new global::System.Drawing.Point(177, 3);
			this.cmdInphieuDCT.Name = "cmdInphieuDCT";
			this.cmdInphieuDCT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphieuDCT.Size = new global::System.Drawing.Size(102, 27);
			this.cmdInphieuDCT.TabIndex = 22;
			this.cmdInphieuDCT.Text = "In phiếu ĐCT";
			this.toolTip1.SetToolTip(this.cmdInphieuDCT, "Nhấn vào đây để in phiếu Đồng chi trả cho Bệnh nhân");
			this.cmdInphieuDCT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdInphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphoiBHYT.Image");
			this.cmdInphoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphoiBHYT.Location = new global::System.Drawing.Point(69, 3);
			this.cmdInphoiBHYT.Name = "cmdInphoiBHYT";
			this.cmdInphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphoiBHYT.Size = new global::System.Drawing.Size(102, 27);
			this.cmdInphoiBHYT.TabIndex = 13;
			this.cmdInphoiBHYT.Text = "In phôi BHYT";
			this.toolTip1.SetToolTip(this.cmdInphoiBHYT, "Nhấn vào đây để in phôi BHYT");
			this.cmdInphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.tabPageThongTinChiTietThanhToan.Controls.Add(this.grdThongTinChuaThanhToan);
			this.tabPageThongTinChiTietThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinChiTietThanhToan.Name = "tabPageThongTinChiTietThanhToan";
			this.tabPageThongTinChiTietThanhToan.Size = new global::System.Drawing.Size(879, 514);
			this.tabPageThongTinChiTietThanhToan.TabStop = true;
			this.tabPageThongTinChiTietThanhToan.Text = "Dịch vụ chi tiết(Alt+2)";
			this.grdThongTinChuaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdThongTinChuaThanhToan.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			this.grdThongTinChuaThanhToan.ContextMenuStrip = this.ctxHuyChietkhau;
			this.grdThongTinChuaThanhToan.ControlStyle.ButtonAppearance = global::Janus.Windows.GridEX.ButtonAppearance.FlatBorderless;
			this.grdThongTinChuaThanhToan.ControlStyle.ControlColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.ControlStyle.HoverBlendColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.ControlStyle.ScrollBarColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.ControlStyle.WindowColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			gridEXLayout6.LayoutString = componentResourceManager.GetString("grdThongTinChuaThanhToan_DesignTimeLayout.LayoutString");
			this.grdThongTinChuaThanhToan.DesignTimeLayout = gridEXLayout6;
			this.grdThongTinChuaThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThongTinChuaThanhToan.EditorsControlStyle.ControlColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.EditorsControlStyle.ScrollBarColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdThongTinChuaThanhToan.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdThongTinChuaThanhToan.FlatBorderColor = global::System.Drawing.SystemColors.GradientActiveCaption;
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
			this.grdThongTinChuaThanhToan.NewRowFormatStyle.BackColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.NewRowFormatStyle.BackColorGradient = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.RecordNavigator = true;
			this.grdThongTinChuaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdThongTinChuaThanhToan.Size = new global::System.Drawing.Size(879, 514);
			this.grdThongTinChuaThanhToan.TabIndex = 115;
			this.grdThongTinChuaThanhToan.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdThongTinChuaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinChuaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinChuaThanhToan.TreeLineColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinChuaThanhToan.UseGroupRowSelector = true;
			this.grdThongTinChuaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.TabPageTamung.Controls.Add(this.ucTamung1);
			this.TabPageTamung.Location = new global::System.Drawing.Point(1, 23);
			this.TabPageTamung.Name = "TabPageTamung";
			this.TabPageTamung.Size = new global::System.Drawing.Size(879, 514);
			this.TabPageTamung.TabStop = true;
			this.TabPageTamung.Text = "Tạm ứng";
			this.ucTamung1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.ucTamung1.Location = new global::System.Drawing.Point(0, 0);
			this.ucTamung1.Name = "ucTamung1";
			this.ucTamung1.Size = new global::System.Drawing.Size(879, 514);
			this.ucTamung1.TabIndex = 1;
			this.tabPageThongTinDaThanhToan.Controls.Add(this.grdThongTinDaThanhToan);
			this.tabPageThongTinDaThanhToan.Controls.Add(this.uiGroupBox7);
			this.tabPageThongTinDaThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinDaThanhToan.Name = "tabPageThongTinDaThanhToan";
			this.tabPageThongTinDaThanhToan.Size = new global::System.Drawing.Size(879, 514);
			this.tabPageThongTinDaThanhToan.TabStop = true;
			this.tabPageThongTinDaThanhToan.Text = "Dịch vụ đã thanh toán(Alt+3)";
			this.grdThongTinDaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdThongTinDaThanhToan.BackColor = global::System.Drawing.SystemColors.Control;
			gridEXLayout7.LayoutString = componentResourceManager.GetString("grdThongTinDaThanhToan_DesignTimeLayout.LayoutString");
			this.grdThongTinDaThanhToan.DesignTimeLayout = gridEXLayout7;
			this.grdThongTinDaThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThongTinDaThanhToan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdThongTinDaThanhToan.GridLineColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			this.grdThongTinDaThanhToan.GroupByBoxVisible = false;
			this.grdThongTinDaThanhToan.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdThongTinDaThanhToan.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdThongTinDaThanhToan.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongTinDaThanhToan.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdThongTinDaThanhToan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThongTinDaThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.grdThongTinDaThanhToan.Name = "grdThongTinDaThanhToan";
			this.grdThongTinDaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.Size = new global::System.Drawing.Size(879, 477);
			this.grdThongTinDaThanhToan.TabIndex = 116;
			this.grdThongTinDaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinDaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinDaThanhToan.UseGroupRowSelector = true;
			this.grdThongTinDaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox7.BackColor = global::System.Drawing.SystemColors.Control;
			this.uiGroupBox7.Controls.Add(this.cmdInPhieuChi);
			this.uiGroupBox7.Controls.Add(this.cmdLayThongTinDaThanhToan);
			this.uiGroupBox7.Controls.Add(this.cmdTraLaiTien);
			this.uiGroupBox7.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox7.Location = new global::System.Drawing.Point(0, 477);
			this.uiGroupBox7.Name = "uiGroupBox7";
			this.uiGroupBox7.Size = new global::System.Drawing.Size(879, 37);
			this.uiGroupBox7.TabIndex = 115;
			this.cmdInPhieuChi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuChi.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInPhieuChi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuChi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuChi.Image");
			this.cmdInPhieuChi.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuChi.Location = new global::System.Drawing.Point(766, 7);
			this.cmdInPhieuChi.Name = "cmdInPhieuChi";
			this.cmdInPhieuChi.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInPhieuChi.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInPhieuChi.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInPhieuChi.TabIndex = 22;
			this.cmdInPhieuChi.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInPhieuChi, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInPhieuChi.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdLayThongTinDaThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdLayThongTinDaThanhToan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLayThongTinDaThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLayThongTinDaThanhToan.Image");
			this.cmdLayThongTinDaThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLayThongTinDaThanhToan.Location = new global::System.Drawing.Point(3, 7);
			this.cmdLayThongTinDaThanhToan.Name = "cmdLayThongTinDaThanhToan";
			this.cmdLayThongTinDaThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLayThongTinDaThanhToan.Office2007CustomColor = global::System.Drawing.Color.LightGreen;
			this.cmdLayThongTinDaThanhToan.Size = new global::System.Drawing.Size(107, 27);
			this.cmdLayThongTinDaThanhToan.TabIndex = 16;
			this.cmdLayThongTinDaThanhToan.Text = "Refresh";
			this.cmdLayThongTinDaThanhToan.Visible = false;
			this.cmdLayThongTinDaThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdTraLaiTien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTraLaiTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTraLaiTien.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTraLaiTien.Image");
			this.cmdTraLaiTien.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTraLaiTien.Location = new global::System.Drawing.Point(653, 7);
			this.cmdTraLaiTien.Name = "cmdTraLaiTien";
			this.cmdTraLaiTien.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdTraLaiTien.Size = new global::System.Drawing.Size(107, 27);
			this.cmdTraLaiTien.TabIndex = 15;
			this.cmdTraLaiTien.Text = "Trả lại tiền";
			this.cmdTraLaiTien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.TabpageCauhinh.Controls.Add(this.cbomayinhoadon);
			this.TabpageCauhinh.Controls.Add(this.cbomayinphoiBHYT);
			this.TabpageCauhinh.Controls.Add(this.cmdxoa);
			this.TabpageCauhinh.Controls.Add(this.cmdsave);
			this.TabpageCauhinh.Controls.Add(this.cmdPrintProperties);
			this.TabpageCauhinh.Controls.Add(this.cmdCauHinh);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewHoadon);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewInBienlai);
			this.TabpageCauhinh.Controls.Add(this.chkHienthiDichvusaukhinhannutthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.cmdSaveforNext);
			this.TabpageCauhinh.Controls.Add(this.chkPreviewInphoiBHYT);
			this.TabpageCauhinh.Controls.Add(this.vbLine4);
			this.TabpageCauhinh.Controls.Add(this.chkTudonginhoadonsauthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.label21);
			this.TabpageCauhinh.Controls.Add(this.chkHoixacnhanthanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkHoixacnhanhuythanhtoan);
			this.TabpageCauhinh.Controls.Add(this.chkViewtruockhihuythanhtoan);
			this.TabpageCauhinh.Controls.Add(this.vbLine3);
			this.TabpageCauhinh.Controls.Add(this.vbLine1);
			this.TabpageCauhinh.Controls.Add(this.cmdLuuLai);
			this.TabpageCauhinh.Controls.Add(this.chkChanBenhNhan);
			this.TabpageCauhinh.Controls.Add(this.lblwarningMsg);
			this.TabpageCauhinh.Controls.Add(this.label48);
			this.TabpageCauhinh.Controls.Add(this.label49);
			this.TabpageCauhinh.Controls.Add(this.txtCanhbao);
			this.TabpageCauhinh.Controls.Add(this.vbLine2);
			this.TabpageCauhinh.Location = new global::System.Drawing.Point(1, 23);
			this.TabpageCauhinh.Name = "TabpageCauhinh";
			this.TabpageCauhinh.Size = new global::System.Drawing.Size(879, 514);
			this.TabpageCauhinh.TabStop = true;
			this.TabpageCauhinh.Text = "Cấu hình";
			this.cbomayinhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbomayinhoadon.Location = new global::System.Drawing.Point(465, 105);
			this.cbomayinhoadon.Name = "cbomayinhoadon";
			this.cbomayinhoadon.Size = new global::System.Drawing.Size(220, 21);
			this.cbomayinhoadon.TabIndex = 392;
			this.cbomayinhoadon.Text = "Đối tượng";
			this.cbomayinhoadon.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cbomayinphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbomayinphoiBHYT.Location = new global::System.Drawing.Point(120, 105);
			this.cbomayinphoiBHYT.Name = "cbomayinphoiBHYT";
			this.cbomayinphoiBHYT.Size = new global::System.Drawing.Size(220, 21);
			this.cbomayinphoiBHYT.TabIndex = 391;
			this.cbomayinphoiBHYT.Text = "Đối tượng";
			this.cbomayinphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdxoa.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdxoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdxoa.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdxoa.Location = new global::System.Drawing.Point(781, 26);
			this.cmdxoa.Name = "cmdxoa";
			this.cmdxoa.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdxoa.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdxoa.Size = new global::System.Drawing.Size(84, 23);
			this.cmdxoa.TabIndex = 390;
			this.cmdxoa.Text = "Xóa";
			this.cmdxoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdsave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdsave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdsave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdsave.Location = new global::System.Drawing.Point(691, 26);
			this.cmdsave.Name = "cmdsave";
			this.cmdsave.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdsave.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdsave.Size = new global::System.Drawing.Size(84, 23);
			this.cmdsave.TabIndex = 389;
			this.cmdsave.Text = "Lưu";
			this.cmdsave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrintProperties.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintProperties.Image");
			this.cmdPrintProperties.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrintProperties.Location = new global::System.Drawing.Point(378, 333);
			this.cmdPrintProperties.Name = "cmdPrintProperties";
			this.cmdPrintProperties.Size = new global::System.Drawing.Size(94, 27);
			this.cmdPrintProperties.TabIndex = 388;
			this.cmdPrintProperties.Text = "Cấu hình in";
			this.cmdPrintProperties.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkPreviewHoadon.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewHoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewHoadon.Location = new global::System.Drawing.Point(301, 135);
			this.chkPreviewHoadon.Name = "chkPreviewHoadon";
			this.chkPreviewHoadon.Size = new global::System.Drawing.Size(174, 23);
			this.chkPreviewHoadon.TabIndex = 357;
			this.chkPreviewHoadon.Text = "Xem trước khi in hóa đơn?";
			this.chkPreviewHoadon.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkPreviewInBienlai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInBienlai.Location = new global::System.Drawing.Point(481, 135);
			this.chkPreviewInBienlai.Name = "chkPreviewInBienlai";
			this.chkPreviewInBienlai.Size = new global::System.Drawing.Size(155, 23);
			this.chkPreviewInBienlai.TabIndex = 374;
			this.chkPreviewInBienlai.Text = "Xem trước khi in biên lai?";
			this.chkPreviewInBienlai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkHienthiDichvusaukhinhannutthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Location = new global::System.Drawing.Point(120, 189);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Name = "chkHienthiDichvusaukhinhannutthanhtoan";
			this.chkHienthiDichvusaukhinhannutthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHienthiDichvusaukhinhannutthanhtoan.TabIndex = 373;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Text = "Hiển thị danh sách các dịch vụ vừa được thanh toán?";
			this.toolTip1.SetToolTip(this.chkHienthiDichvusaukhinhannutthanhtoan, "Chọn mục này nếu muốn sau khi nhấn nút thanh toán, hệ thống sẽ hiển thị danh sách các dịch vụ vừa được thanh toán");
			this.chkHienthiDichvusaukhinhannutthanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdSaveforNext.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveforNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveforNext.Image");
			this.cmdSaveforNext.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveforNext.Location = new global::System.Drawing.Point(181, 333);
			this.cmdSaveforNext.Name = "cmdSaveforNext";
			this.cmdSaveforNext.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSaveforNext.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSaveforNext.Size = new global::System.Drawing.Size(94, 27);
			this.cmdSaveforNext.TabIndex = 372;
			this.cmdSaveforNext.Text = "Lưu";
			this.cmdSaveforNext.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkPreviewInphoiBHYT.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInphoiBHYT.Location = new global::System.Drawing.Point(120, 135);
			this.chkPreviewInphoiBHYT.Name = "chkPreviewInphoiBHYT";
			this.chkPreviewInphoiBHYT.Size = new global::System.Drawing.Size(197, 23);
			this.chkPreviewInphoiBHYT.TabIndex = 356;
			this.chkPreviewInphoiBHYT.Text = "Xem trước khi in phôi BHYT?";
			this.chkPreviewInphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.vbLine4._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine4.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new global::System.Drawing.Point(-1, 262);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(875, 21);
			this.vbLine4.TabIndex = 355;
			this.vbLine4.TabStop = false;
			this.vbLine4.YourText = "Cấu hình hủy thanh toán";
			this.chkTudonginhoadonsauthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTudonginhoadonsauthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudonginhoadonsauthanhtoan.Location = new global::System.Drawing.Point(120, 237);
			this.chkTudonginhoadonsauthanhtoan.Name = "chkTudonginhoadonsauthanhtoan";
			this.chkTudonginhoadonsauthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkTudonginhoadonsauthanhtoan.TabIndex = 354;
			this.chkTudonginhoadonsauthanhtoan.Text = "Tự động in Hóa đơn(Biên lai thu tiền) ngay sau khi thực hiện thanh toán?";
			this.chkTudonginhoadonsauthanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label21.BackColor = global::System.Drawing.Color.Transparent;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new global::System.Drawing.Point(349, 103);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(110, 23);
			this.label21.TabIndex = 353;
			this.label21.Text = "Máy in hóa đơn:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkHoixacnhanthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanthanhtoan.Location = new global::System.Drawing.Point(120, 214);
			this.chkHoixacnhanthanhtoan.Name = "chkHoixacnhanthanhtoan";
			this.chkHoixacnhanthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHoixacnhanthanhtoan.TabIndex = 351;
			this.chkHoixacnhanthanhtoan.Text = "Hỏi xác nhận trước khi thực hiện thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanthanhtoan, "Nếu chọn mục này, hệ thống sẽ hiển thị hỏi xác nhận khi bạn nhấn nút thanh toán");
			this.chkHoixacnhanthanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkHoixacnhanhuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanhuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanhuythanhtoan.Location = new global::System.Drawing.Point(394, 290);
			this.chkHoixacnhanhuythanhtoan.Name = "chkHoixacnhanhuythanhtoan";
			this.chkHoixacnhanhuythanhtoan.Size = new global::System.Drawing.Size(245, 23);
			this.chkHoixacnhanhuythanhtoan.TabIndex = 350;
			this.chkHoixacnhanhuythanhtoan.Text = "Hỏi xác nhận trước khi hủy thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanhuythanhtoan, "Nếu chọn mục này, hệ thống luôn hiển thị bước hỏi xác nhận khi bạn thực hiện tính năng hủy thanh toán");
			this.chkHoixacnhanhuythanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkViewtruockhihuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkViewtruockhihuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkViewtruockhihuythanhtoan.Location = new global::System.Drawing.Point(120, 290);
			this.chkViewtruockhihuythanhtoan.Name = "chkViewtruockhihuythanhtoan";
			this.chkViewtruockhihuythanhtoan.Size = new global::System.Drawing.Size(259, 23);
			this.chkViewtruockhihuythanhtoan.TabIndex = 349;
			this.chkViewtruockhihuythanhtoan.Text = "Hiển thị thông tin thanh toán trước khi hủy?";
			this.toolTip1.SetToolTip(this.chkViewtruockhihuythanhtoan, "Khi chọn mục này, nếu bạn hủy thanh toán. Hệ thống sẽ hiển thị màn hình chi tiết của lần thanh toán đó cho bạn xem");
			this.chkViewtruockhihuythanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.vbLine3._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine3.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new global::System.Drawing.Point(2, 161);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(875, 21);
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
			this.vbLine1.Size = new global::System.Drawing.Size(875, 21);
			this.vbLine1.TabIndex = 346;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Nhắn bệnh nhân";
			this.cmdLuuLai.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLuuLai.Location = new global::System.Drawing.Point(276, 55);
			this.cmdLuuLai.Name = "cmdLuuLai";
			this.cmdLuuLai.Size = new global::System.Drawing.Size(64, 23);
			this.cmdLuuLai.TabIndex = 344;
			this.cmdLuuLai.Text = "&Lưu lại";
			this.cmdLuuLai.Visible = false;
			this.cmdLuuLai.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkChanBenhNhan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkChanBenhNhan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChanBenhNhan.Location = new global::System.Drawing.Point(120, 55);
			this.chkChanBenhNhan.Name = "chkChanBenhNhan";
			this.chkChanBenhNhan.Size = new global::System.Drawing.Size(155, 23);
			this.chkChanBenhNhan.TabIndex = 343;
			this.chkChanBenhNhan.Text = "&Khóa bệnh nhân lại";
			this.chkChanBenhNhan.Visible = false;
			this.chkChanBenhNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.lblwarningMsg.AutoSize = true;
			this.lblwarningMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblwarningMsg.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblwarningMsg.Location = new global::System.Drawing.Point(108, 52);
			this.lblwarningMsg.Name = "lblwarningMsg";
			this.lblwarningMsg.Size = new global::System.Drawing.Size(0, 13);
			this.lblwarningMsg.TabIndex = 339;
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
			this.label49.Location = new global::System.Drawing.Point(4, 107);
			this.label49.Name = "label49";
			this.label49.Size = new global::System.Drawing.Size(110, 23);
			this.label49.TabIndex = 341;
			this.label49.Text = "Máy in phôi BHYT";
			this.label49.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCanhbao.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCanhbao.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCanhbao.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCanhbao.Location = new global::System.Drawing.Point(120, 26);
			this.txtCanhbao.MaxLength = 2500;
			this.txtCanhbao.Name = "txtCanhbao";
			this.txtCanhbao.Size = new global::System.Drawing.Size(565, 23);
			this.txtCanhbao.TabIndex = 340;
			this.txtCanhbao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtCanhbao.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(5, 80);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(875, 21);
			this.vbLine2.TabIndex = 347;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Cấu hình in ấn";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.ctxupdate.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdupdatethongtinngay
			});
			this.ctxupdate.Name = "ctxupdate";
			this.ctxupdate.Size = new global::System.Drawing.Size(227, 26);
			this.cmdupdatethongtinngay.Name = "cmdupdatethongtinngay";
			this.cmdupdatethongtinngay.Size = new global::System.Drawing.Size(226, 22);
			this.cmdupdatethongtinngay.Text = "Update thông tin ngày khám";
			this.cmdupdatethongtinngay.Click += new global::System.EventHandler(this.cmdupdatethongtinngay_Click);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.ClientSize = new global::System.Drawing.Size(1246, 682);
			this.ContextMenuStrip = this.ctxupdate;
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_THANHTOAN_NGOAITRU";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thanh toán khám chữa bệnh ngoại trú";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.ctxBienlai.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.pnlTimkiem.ResumeLayout(false);
			this.pnlTimkiem.PerformLayout();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			this.pnlThongtinBN.ResumeLayout(false);
			this.pnlThongtinBN.PerformLayout();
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
			this.pnlThongtintien.ResumeLayout(false);
			this.pnlThongtintien.PerformLayout();
			this.ctxHuyChietkhau.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpChucNangThanhToan).EndInit();
			this.grpChucNangThanhToan.ResumeLayout(false);
			this.pnlSuangayinphoi.ResumeLayout(false);
			this.pnlSuangayinphoi.PerformLayout();
			this.flowLayoutPanel1.ResumeLayout(false);
			this.tabPageThongTinChiTietThanhToan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinChuaThanhToan).EndInit();
			this.TabPageTamung.ResumeLayout(false);
			this.tabPageThongTinDaThanhToan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).EndInit();
			this.uiGroupBox7.ResumeLayout(false);
			this.TabpageCauhinh.ResumeLayout(false);
			this.TabpageCauhinh.PerformLayout();
			this.ctxupdate.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04003395 RID: 13205
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003396 RID: 13206
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04003397 RID: 13207
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x04003398 RID: 13208
		private global::System.Windows.Forms.ContextMenuStrip ctxBienlai;

		// Token: 0x04003399 RID: 13209
		private global::System.Windows.Forms.ToolStripMenuItem mnuSuaSoBienLai;

		// Token: 0x0400339A RID: 13210
		private global::System.Windows.Forms.ToolStripMenuItem mnuInLaiBienLai;

		// Token: 0x0400339B RID: 13211
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x0400339C RID: 13212
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyHoaDon;

		// Token: 0x0400339D RID: 13213
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x0400339E RID: 13214
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x0400339F RID: 13215
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040033A0 RID: 13216
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040033A1 RID: 13217
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;

		// Token: 0x040033A2 RID: 13218
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040033A3 RID: 13219
		private global::Janus.Windows.UI.Tab.UITab tabThongTinCanThanhToan;

		// Token: 0x040033A4 RID: 13220
		private global::Janus.Windows.UI.Tab.UITabPage tabpageThongTinThanhToan;

		// Token: 0x040033A5 RID: 13221
		private global::Janus.Windows.EditControls.UIGroupBox grpChucNangThanhToan;

		// Token: 0x040033A6 RID: 13222
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x040033A7 RID: 13223
		private global::Janus.Windows.EditControls.UIButton cmdHuyThanhToan;

		// Token: 0x040033A8 RID: 13224
		private global::Janus.Windows.EditControls.UIButton cmdInphoiBHYT;

		// Token: 0x040033A9 RID: 13225
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinChiTietThanhToan;

		// Token: 0x040033AA RID: 13226
		private global::Janus.Windows.GridEX.GridEX grdThongTinChuaThanhToan;

		// Token: 0x040033AB RID: 13227
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinDaThanhToan;

		// Token: 0x040033AC RID: 13228
		private global::Janus.Windows.GridEX.GridEX grdThongTinDaThanhToan;

		// Token: 0x040033AD RID: 13229
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox7;

		// Token: 0x040033AE RID: 13230
		private global::Janus.Windows.EditControls.UIButton cmdLayThongTinDaThanhToan;

		// Token: 0x040033AF RID: 13231
		private global::Janus.Windows.EditControls.UIButton cmdTraLaiTien;

		// Token: 0x040033B0 RID: 13232
		private global::Janus.Windows.UI.Tab.UITabPage TabpageCauhinh;

		// Token: 0x040033B1 RID: 13233
		private global::System.Windows.Forms.Label lblwarningMsg;

		// Token: 0x040033B2 RID: 13234
		private global::System.Windows.Forms.Label label49;

		// Token: 0x040033B3 RID: 13235
		private global::Janus.Windows.EditControls.UIButton cmdLuuLai;

		// Token: 0x040033B4 RID: 13236
		private global::Janus.Windows.EditControls.UICheckBox chkChanBenhNhan;

		// Token: 0x040033B5 RID: 13237
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCanhbao;

		// Token: 0x040033B6 RID: 13238
		private global::System.Windows.Forms.Label label48;

		// Token: 0x040033B7 RID: 13239
		private global::System.Windows.Forms.Label lblTiennop;

		// Token: 0x040033B8 RID: 13240
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuTuc;

		// Token: 0x040033B9 RID: 13241
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040033BA RID: 13242
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNPhaiTra;

		// Token: 0x040033BB RID: 13243
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040033BC RID: 13244
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHCT;

		// Token: 0x040033BD RID: 13245
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040033BE RID: 13246
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNCT;

		// Token: 0x040033BF RID: 13247
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040033C0 RID: 13248
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhuThu;

		// Token: 0x040033C1 RID: 13249
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040033C2 RID: 13250
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoTienCanNop;

		// Token: 0x040033C3 RID: 13251
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongChiPhi;

		// Token: 0x040033C4 RID: 13252
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040033C5 RID: 13253
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHChiTra;

		// Token: 0x040033C6 RID: 13254
		private global::System.Windows.Forms.Panel pnlThongtintien;

		// Token: 0x040033C7 RID: 13255
		private global::Janus.Windows.EditControls.UIButton cmdThanhToan;

		// Token: 0x040033C8 RID: 13256
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040033C9 RID: 13257
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040033CA RID: 13258
		private global::Janus.Windows.UI.Tab.UITab uiTabHoadon_chiphi;

		// Token: 0x040033CB RID: 13259
		private global::Janus.Windows.UI.Tab.UITabPage tabpageKCB;

		// Token: 0x040033CC RID: 13260
		private global::Janus.Windows.UI.Tab.UITabPage tabpageHoaDon;

		// Token: 0x040033CD RID: 13261
		private global::Janus.Windows.GridEX.GridEX grdHoaDonCapPhat;

		// Token: 0x040033CE RID: 13262
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x040033CF RID: 13263
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040033D0 RID: 13264
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsotiendathu;

		// Token: 0x040033D1 RID: 13265
		private global::System.Windows.Forms.Panel pnlBHYT;

		// Token: 0x040033D2 RID: 13266
		private global::Janus.Windows.UI.Tab.UITab tabThongTinThanhToan;

		// Token: 0x040033D3 RID: 13267
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePayment;

		// Token: 0x040033D4 RID: 13268
		private global::Janus.Windows.GridEX.GridEX grdPayment;

		// Token: 0x040033D5 RID: 13269
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePhieuChi;

		// Token: 0x040033D6 RID: 13270
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x040033D7 RID: 13271
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x040033D8 RID: 13272
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x040033D9 RID: 13273
		private global::Janus.Windows.EditControls.UICheckBox chkViewtruockhihuythanhtoan;

		// Token: 0x040033DA RID: 13274
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040033DB RID: 13275
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanthanhtoan;

		// Token: 0x040033DC RID: 13276
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanhuythanhtoan;

		// Token: 0x040033DD RID: 13277
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x040033DE RID: 13278
		private global::Janus.Windows.EditControls.UICheckBox chkTudonginhoadonsauthanhtoan;

		// Token: 0x040033DF RID: 13279
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewHoadon;

		// Token: 0x040033E0 RID: 13280
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInphoiBHYT;

		// Token: 0x040033E1 RID: 13281
		private global::Janus.Windows.EditControls.UIButton cmdSaveforNext;

		// Token: 0x040033E2 RID: 13282
		private global::Janus.Windows.EditControls.UICheckBox chkHienthiDichvusaukhinhannutthanhtoan;

		// Token: 0x040033E3 RID: 13283
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x040033E4 RID: 13284
		private global::Janus.Windows.EditControls.UIButton cmdInBienlaiTonghop;

		// Token: 0x040033E5 RID: 13285
		private global::Janus.Windows.EditControls.UIGroupBox gpThongTinHoaDon;

		// Token: 0x040033E6 RID: 13286
		private global::Janus.Windows.EditControls.UIButton cmdDungChuyenCLS;

		// Token: 0x040033E7 RID: 13287
		private global::Janus.Windows.EditControls.UIButton cmdChuyenCLS;

		// Token: 0x040033E8 RID: 13288
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040033E9 RID: 13289
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieCuoi;

		// Token: 0x040033EA RID: 13290
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieDau;

		// Token: 0x040033EB RID: 13291
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerie;

		// Token: 0x040033EC RID: 13292
		private global::System.Windows.Forms.Label label44;

		// Token: 0x040033ED RID: 13293
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuyen;

		// Token: 0x040033EE RID: 13294
		private global::System.Windows.Forms.Label label43;

		// Token: 0x040033EF RID: 13295
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKiHieu;

		// Token: 0x040033F0 RID: 13296
		private global::System.Windows.Forms.Label label42;

		// Token: 0x040033F1 RID: 13297
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauHD;

		// Token: 0x040033F2 RID: 13298
		private global::System.Windows.Forms.Label label41;

		// Token: 0x040033F3 RID: 13299
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInBienlai;

		// Token: 0x040033F4 RID: 13300
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x040033F5 RID: 13301
		private global::Janus.Windows.EditControls.UIButton cmdInphieuDCT;

		// Token: 0x040033F6 RID: 13302
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienDCT;

		// Token: 0x040033F7 RID: 13303
		private global::System.Windows.Forms.Label label37;

		// Token: 0x040033F8 RID: 13304
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040033F9 RID: 13305
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienChietkhau;

		// Token: 0x040033FA RID: 13306
		private global::System.Windows.Forms.CheckBox chkChietkhauthem;

		// Token: 0x040033FB RID: 13307
		private global::System.Windows.Forms.ContextMenuStrip ctxHuyChietkhau;

		// Token: 0x040033FC RID: 13308
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyChietkhau;

		// Token: 0x040033FD RID: 13309
		private global::System.Windows.Forms.Label label38;

		// Token: 0x040033FE RID: 13310
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDachietkhau;

		// Token: 0x040033FF RID: 13311
		private global::Janus.Windows.EditControls.UIButton cmdPrintProperties;

		// Token: 0x04003400 RID: 13312
		private global::Janus.Windows.GridEX.GridEX grdDSKCB;

		// Token: 0x04003401 RID: 13313
		private global::System.Windows.Forms.Panel pnlSeri;

		// Token: 0x04003402 RID: 13314
		private global::System.Windows.Forms.CheckBox chkLayHoadon;

		// Token: 0x04003403 RID: 13315
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04003404 RID: 13316
		private global::System.Windows.Forms.ToolStripSeparator serperator1;

		// Token: 0x04003405 RID: 13317
		private global::System.Windows.Forms.ToolStripMenuItem mnuLayhoadondo;

		// Token: 0x04003406 RID: 13318
		private global::Janus.Windows.EditControls.UIButton cmdKhaibaoHoadondo;

		// Token: 0x04003407 RID: 13319
		private global::Janus.Windows.EditControls.UIButton cmdChuyenDT;

		// Token: 0x04003408 RID: 13320
		private global::Janus.Windows.EditControls.UIButton cmdCalculator;

		// Token: 0x04003409 RID: 13321
		private global::Janus.Windows.GridEX.GridEX grdPhieuChi;

		// Token: 0x0400340A RID: 13322
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuChi;

		// Token: 0x0400340B RID: 13323
		private global::System.Windows.Forms.ToolStripSeparator serperator2;

		// Token: 0x0400340C RID: 13324
		private global::System.Windows.Forms.ToolStripMenuItem mnuCapnhatPTTT;

		// Token: 0x0400340D RID: 13325
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400340E RID: 13326
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtPttt;

		// Token: 0x0400340F RID: 13327
		private global::Janus.Windows.EditControls.UIButton cmdChiphithem;

		// Token: 0x04003410 RID: 13328
		private global::System.Windows.Forms.ToolStripMenuItem mnuPhanbotientheoPTTT;

		// Token: 0x04003411 RID: 13329
		private global::Janus.Windows.UI.Tab.UITabPage TabPageTamung;

		// Token: 0x04003412 RID: 13330
		private global::VNS.HIS.UCs.Noitru.ucTamung ucTamung1;

		// Token: 0x04003413 RID: 13331
		private global::Janus.Windows.EditControls.UIButton cmdHoanung;

		// Token: 0x04003414 RID: 13332
		private global::System.Windows.Forms.Label lblThuathieu;

		// Token: 0x04003415 RID: 13333
		private global::Janus.Windows.GridEX.EditControls.EditBox txtThuathieu;

		// Token: 0x04003416 RID: 13334
		private global::Janus.Windows.EditControls.UIButton cmdDanhsachinphoi;

		// Token: 0x04003417 RID: 13335
		private global::System.Windows.Forms.ToolStripMenuItem mnuTutuc;

		// Token: 0x04003418 RID: 13336
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04003419 RID: 13337
		private global::Janus.Windows.EditControls.UIButton cmdChuyenGiamDinh;

		// Token: 0x0400341A RID: 13338
		private global::Janus.Windows.EditControls.UIButton cmdNhapDichVu;

		// Token: 0x0400341B RID: 13339
		private global::Janus.Windows.EditControls.UIButton cmdCreatePres;

		// Token: 0x0400341C RID: 13340
		private global::System.Windows.Forms.ContextMenuStrip ctxupdate;

		// Token: 0x0400341D RID: 13341
		private global::System.Windows.Forms.ToolStripMenuItem cmdupdatethongtinngay;

		// Token: 0x0400341E RID: 13342
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400341F RID: 13343
		private global::System.Windows.Forms.Panel pnlTimkiem;

		// Token: 0x04003420 RID: 13344
		private global::Janus.Windows.EditControls.UIRadioButton radChuathanhtoan;

		// Token: 0x04003421 RID: 13345
		private global::Janus.Windows.EditControls.UIRadioButton radDaThanhtoan;

		// Token: 0x04003422 RID: 13346
		private global::Janus.Windows.EditControls.UIRadioButton radTatca;

		// Token: 0x04003423 RID: 13347
		public global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04003424 RID: 13348
		private global::System.Windows.Forms.CheckBox chkCreateDate;

		// Token: 0x04003425 RID: 13349
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhNhan;

		// Token: 0x04003426 RID: 13350
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04003427 RID: 13351
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x04003428 RID: 13352
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04003429 RID: 13353
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400342A RID: 13354
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400342B RID: 13355
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType_ID;

		// Token: 0x0400342C RID: 13356
		internal global::System.Windows.Forms.Label label32;

		// Token: 0x0400342D RID: 13357
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x0400342E RID: 13358
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x0400342F RID: 13359
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04003430 RID: 13360
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x04003431 RID: 13361
		private global::System.Windows.Forms.Panel pnlThongtinBN;

		// Token: 0x04003432 RID: 13362
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtICD;

		// Token: 0x04003433 RID: 13363
		private global::Janus.Windows.EditControls.UIButton cmdSaveICD;

		// Token: 0x04003434 RID: 13364
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04003435 RID: 13365
		private global::Janus.Windows.EditControls.UIButton cmdLaylaiThongTin;

		// Token: 0x04003436 RID: 13366
		private global::Janus.Windows.EditControls.UIButton cmdCapnhatngayBHYT;

		// Token: 0x04003437 RID: 13367
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDTTT;

		// Token: 0x04003438 RID: 13368
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x04003439 RID: 13369
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBHYTFfromDate;

		// Token: 0x0400343A RID: 13370
		private global::Janus.Windows.GridEX.EditControls.EditBox txtYear_Of_Birth;

		// Token: 0x0400343B RID: 13371
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBHYTToDate;

		// Token: 0x0400343C RID: 13372
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x0400343D RID: 13373
		private global::System.Windows.Forms.Label label19;

		// Token: 0x0400343E RID: 13374
		private global::System.Windows.Forms.Label label26;

		// Token: 0x0400343F RID: 13375
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04003440 RID: 13376
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04003441 RID: 13377
		private global::Janus.Windows.GridEX.EditControls.EditBox txtICD1;

		// Token: 0x04003442 RID: 13378
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHYT;

		// Token: 0x04003443 RID: 13379
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04003444 RID: 13380
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x04003445 RID: 13381
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x04003446 RID: 13382
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Code;

		// Token: 0x04003447 RID: 13383
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x04003448 RID: 13384
		private global::System.Windows.Forms.Label lblBHYT;

		// Token: 0x04003449 RID: 13385
		private global::System.Windows.Forms.Label label30;

		// Token: 0x0400344A RID: 13386
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x0400344B RID: 13387
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x0400344C RID: 13388
		private global::System.Windows.Forms.Panel pnlSuangayinphoi;

		// Token: 0x0400344D RID: 13389
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhoi;

		// Token: 0x0400344E RID: 13390
		private global::Janus.Windows.EditControls.UIButton cmdCapnhatngayinphoiBHYT;

		// Token: 0x0400344F RID: 13391
		private global::Janus.Windows.EditControls.UIButton cmdHuyInPhoiBHYT;

		// Token: 0x04003450 RID: 13392
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04003451 RID: 13393
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04003452 RID: 13394
		private global::Janus.Windows.EditControls.UIButton cmdsave;

		// Token: 0x04003453 RID: 13395
		private global::Janus.Windows.EditControls.UIButton cmdxoa;

		// Token: 0x04003454 RID: 13396
		private global::Janus.Windows.EditControls.UIComboBox cbomayinhoadon;

		// Token: 0x04003455 RID: 13397
		private global::Janus.Windows.EditControls.UIComboBox cbomayinphoiBHYT;

		// Token: 0x04003456 RID: 13398
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04003457 RID: 13399
		private global::Janus.Windows.GridEX.EditControls.EditBox txtserihientai;

		// Token: 0x04003458 RID: 13400
		private global::Janus.Windows.EditControls.UIButton cmdLoadLaiHoaDon;

		// Token: 0x04003459 RID: 13401
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;

		// Token: 0x0400345A RID: 13402
		private global::System.Windows.Forms.ToolStripMenuItem mnucapnhapgia;

		// Token: 0x0400345B RID: 13403
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

		// Token: 0x0400345C RID: 13404
		private global::System.Windows.Forms.ToolStripMenuItem mnuTronggoi;

		// Token: 0x0400345D RID: 13405
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;

		// Token: 0x0400345E RID: 13406
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem5;
	}
}
