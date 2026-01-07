namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000121 RID: 289
	public partial class frm_THANHTOAN_NOITRU : global::System.Windows.Forms.Form
	{
		// Token: 0x06001EF7 RID: 7927 RVA: 0x003C2F40 File Offset: 0x003C1140
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x003C2F78 File Offset: 0x003C1178
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_THANHTOAN_NOITRU));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference2 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference3 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column1.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference4 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference5 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column1.ButtonImage");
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
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.pnlThongtinBN = new global::System.Windows.Forms.Panel();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.txtICD = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdSaveICD = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLaylaiThongTin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCapnhatngayBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.txtDTTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpBHYTFfromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtYear_Of_Birth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpBHYTToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtICD1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.ctxUpdatePrice = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuUpdatePrice = new global::System.Windows.Forms.ToolStripMenuItem();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectType_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblBHYT = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.pnlTimkiem = new global::System.Windows.Forms.Panel();
			this.uiComboBox1 = new global::Janus.Windows.EditControls.UIComboBox();
			this.label39 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.tabThongTinThanhToan = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPagePayment = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdPayment = new global::Janus.Windows.GridEX.GridEX();
			this.ctxBienlai = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuSuaSoBienLai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuInLaiBienLai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHuyHoaDon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.serperator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuLayhoadondo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.serperator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuCapnhatPTTT = new global::System.Windows.Forms.ToolStripMenuItem();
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
			this.uiButton2 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdTongHopRaVien = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHoanung = new global::Janus.Windows.EditControls.UIButton();
			this.pnlBHYT = new global::System.Windows.Forms.Panel();
			this.cmdChuyenDT = new global::Janus.Windows.EditControls.UIButton();
			this.pnlThongtintien = new global::System.Windows.Forms.Panel();
			this.cmdCalculator = new global::Janus.Windows.EditControls.UIButton();
			this.linkLabel1 = new global::System.Windows.Forms.LinkLabel();
			this.lblThuathieu = new global::System.Windows.Forms.Label();
			this.txtThuathieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtPttt = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkLayHoadon = new global::System.Windows.Forms.CheckBox();
			this.cmdHuyThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.label38 = new global::System.Windows.Forms.Label();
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
			this.pnlSuangayinphoi = new global::System.Windows.Forms.Panel();
			this.dtNgayInPhoi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label17 = new global::System.Windows.Forms.Label();
			this.cmdHuyInPhoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCapnhatngayinphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlaiTonghop = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphieuDCT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.tabPageThongTinChiTietThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdThongTinChuaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.optNgoaitru = new global::System.Windows.Forms.RadioButton();
			this.optNoitru = new global::System.Windows.Forms.RadioButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.optAll = new global::System.Windows.Forms.RadioButton();
			this.tabPageThongTinDaThanhToan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdThongTinDaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox7 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieuChi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLayThongTinDaThanhToan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdTraLaiTien = new global::Janus.Windows.EditControls.UIButton();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.ucTamung1 = new global::VNS.HIS.UCs.Noitru.ucTamung();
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
			this.ctxupdate = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdupdatethongtinngay = new global::System.Windows.Forms.ToolStripMenuItem();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel1.SuspendLayout();
			this.pnlThongtinBN.SuspendLayout();
			this.ctxUpdatePrice.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.pnlTimkiem.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinThanhToan).BeginInit();
			this.tabThongTinThanhToan.SuspendLayout();
			this.tabPagePayment.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPayment).BeginInit();
			this.ctxBienlai.SuspendLayout();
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
			this.panel3.SuspendLayout();
			this.tabPageThongTinDaThanhToan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).BeginInit();
			this.uiGroupBox7.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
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
			uistatusBarPanel2.Key = "1";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "F4:In phiếu";
			uistatusBarPanel2.Width = 76;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "2";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc:Thoát Form";
			uistatusBarPanel3.Width = 101;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "3";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F1: Chọn chi phí ";
			uistatusBarPanel4.Width = 106;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "4";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "F2: Thông tin thanh toán";
			uistatusBarPanel5.Width = 147;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.Key = "lblMsg";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "Msg";
			uistatusBarPanel6.Width = 39;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6
			});
			this.uiStatusBar1.PanelsFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1184, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(270, 30);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(86, 66);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Tìm kiếm thông tin bệnh nhân-Bạn có thể nhấn nút F3 hoặc Ctrl+F để thực hiện tìm kiếm");
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtTenBenhNhan.BackColor = global::System.Drawing.Color.White;
			this.txtTenBenhNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBenhNhan.Location = new global::System.Drawing.Point(89, 79);
			this.txtTenBenhNhan.Name = "txtTenBenhNhan";
			this.txtTenBenhNhan.Size = new global::System.Drawing.Size(177, 21);
			this.txtTenBenhNhan.TabIndex = 1;
			this.txtTenBenhNhan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(89, 52);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(177, 24);
			this.txtMaLanKham.TabIndex = 0;
			this.txtMaLanKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLanKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 53);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(80, 23);
			this.label1.TabIndex = 49;
			this.label1.Text = "Mã lần khám:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboObjectType_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboObjectType_ID.Location = new global::System.Drawing.Point(89, 29);
			this.cboObjectType_ID.Name = "cboObjectType_ID";
			this.cboObjectType_ID.Size = new global::System.Drawing.Size(177, 21);
			this.cboObjectType_ID.TabIndex = 279;
			this.cboObjectType_ID.Text = "Đối tượng";
			this.cboObjectType_ID.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(3, 29);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(80, 23);
			this.label6.TabIndex = 272;
			this.label6.Text = "Đối tượng:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label32.AutoSize = true;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(209, 8);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(30, 15);
			this.label32.TabIndex = 3;
			this.label32.Text = "Đến";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(3, 79);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(80, 23);
			this.label3.TabIndex = 270;
			this.label3.Text = "Họ và tên:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.chkCreateDate.Checked = true;
			this.chkCreateDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCreateDate.Location = new global::System.Drawing.Point(13, 8);
			this.chkCreateDate.Name = "chkCreateDate";
			this.chkCreateDate.Size = new global::System.Drawing.Size(74, 22);
			this.chkCreateDate.TabIndex = 267;
			this.chkCreateDate.Text = "Từ ngày:";
			this.chkCreateDate.UseVisualStyleBackColor = true;
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "ADD.PNG");
			this.imageList1.Images.SetKeyName(1, "OPEN2.PNG");
			this.imageList1.Images.SetKeyName(2, "OK.PNG");
			this.printDialog1.UseEXDialog = true;
			this.errorProvider1.ContainerControl = this;
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(251, 297);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(113, 27);
			this.cmdCauHinh.TabIndex = 28;
			this.cmdCauHinh.Text = "Cấu hình...";
			this.toolTip1.SetToolTip(this.cmdCauHinh, "Cấu hình thông tin thanh toán (more...)");
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.panel1.Controls.Add(this.pnlThongtinBN);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Controls.Add(this.pnlTimkiem);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(365, 659);
			this.panel1.TabIndex = 29;
			this.pnlThongtinBN.Controls.Add(this.lblMessage);
			this.pnlThongtinBN.Controls.Add(this.txtICD);
			this.pnlThongtinBN.Controls.Add(this.cmdSaveICD);
			this.pnlThongtinBN.Controls.Add(this.cmdLaylaiThongTin);
			this.pnlThongtinBN.Controls.Add(this.cmdCapnhatngayBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtDTTT);
			this.pnlThongtinBN.Controls.Add(this.txtDiachiBHYT);
			this.pnlThongtinBN.Controls.Add(this.dtpBHYTFfromDate);
			this.pnlThongtinBN.Controls.Add(this.txtYear_Of_Birth);
			this.pnlThongtinBN.Controls.Add(this.dtpBHYTToDate);
			this.pnlThongtinBN.Controls.Add(this.txtDiaChi);
			this.pnlThongtinBN.Controls.Add(this.label4);
			this.pnlThongtinBN.Controls.Add(this.txtICD1);
			this.pnlThongtinBN.Controls.Add(this.txtPtramBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtPatient_ID);
			this.pnlThongtinBN.Controls.Add(this.txtPatient_Code);
			this.pnlThongtinBN.Controls.Add(this.txtObjectType_Name);
			this.pnlThongtinBN.Controls.Add(this.txtObjectType_Code);
			this.pnlThongtinBN.Controls.Add(this.dtInput_Date);
			this.pnlThongtinBN.Controls.Add(this.txtSoBHYT);
			this.pnlThongtinBN.Controls.Add(this.txtPatientName);
			this.pnlThongtinBN.Controls.Add(this.lblBHYT);
			this.pnlThongtinBN.Controls.Add(this.label20);
			this.pnlThongtinBN.Controls.Add(this.label30);
			this.pnlThongtinBN.Controls.Add(this.label19);
			this.pnlThongtinBN.Controls.Add(this.label16);
			this.pnlThongtinBN.Controls.Add(this.label26);
			this.pnlThongtinBN.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlThongtinBN.Location = new global::System.Drawing.Point(0, 405);
			this.pnlThongtinBN.Name = "pnlThongtinBN";
			this.pnlThongtinBN.Size = new global::System.Drawing.Size(365, 254);
			this.pnlThongtinBN.TabIndex = 287;
			this.lblMessage.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.lblMessage.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.Location = new global::System.Drawing.Point(0, 221);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(365, 33);
			this.lblMessage.TabIndex = 378;
			this.lblMessage.Text = "In phôi BHYT bởi Nguyễn Thu Hằng lúc 01/01/2050 19:17:26";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblMessage.Visible = false;
			this.txtICD._backcolor = global::System.Drawing.SystemColors.Window;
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
			this.txtICD.FillValueAfterSelect = false;
			this.txtICD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtICD.Location = new global::System.Drawing.Point(89, 187);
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
			this.txtICD.Size = new global::System.Drawing.Size(224, 21);
			this.txtICD.splitChar = '@';
			this.txtICD.splitCharIDAndCode = '#';
			this.txtICD.TabIndex = 374;
			this.txtICD.TakeCode = true;
			this.txtICD.txtMyCode = null;
			this.txtICD.txtMyCode_Edit = null;
			this.txtICD.txtMyID = null;
			this.txtICD.txtMyID_Edit = null;
			this.txtICD.txtMyName = null;
			this.txtICD.txtMyName_Edit = null;
			this.txtICD.txtNext = null;
			this.cmdSaveICD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveICD.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveICD.Image");
			this.cmdSaveICD.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveICD.Location = new global::System.Drawing.Point(318, 186);
			this.cmdSaveICD.Name = "cmdSaveICD";
			this.cmdSaveICD.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSaveICD.Size = new global::System.Drawing.Size(38, 23);
			this.cmdSaveICD.TabIndex = 373;
			this.toolTip1.SetToolTip(this.cmdSaveICD, "Cập nhật mã bệnh chính cho bệnh nhân - Do bác sĩ quên( Chỉ người dùng được phân quyền mới xuất hiện tính năng này)");
			this.cmdSaveICD.Visible = false;
			this.cmdSaveICD.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.cmdCapnhatngayBHYT.Location = new global::System.Drawing.Point(317, 160);
			this.cmdCapnhatngayBHYT.Name = "cmdCapnhatngayBHYT";
			this.cmdCapnhatngayBHYT.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdCapnhatngayBHYT.Size = new global::System.Drawing.Size(38, 23);
			this.cmdCapnhatngayBHYT.TabIndex = 371;
			this.toolTip1.SetToolTip(this.cmdCapnhatngayBHYT, "Cập nhật thông tin ngày hiệu lực của thẻ BHYT(Chỉ có nhân viên được cấp quyền mới xuất hiện tính năng này)");
			this.cmdCapnhatngayBHYT.Visible = false;
			this.cmdCapnhatngayBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtDTTT.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtDTTT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtDTTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDTTT.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDTTT.Location = new global::System.Drawing.Point(4, 134);
			this.txtDTTT.Name = "txtDTTT";
			this.txtDTTT.ReadOnly = true;
			this.txtDTTT.Size = new global::System.Drawing.Size(82, 22);
			this.txtDTTT.TabIndex = 360;
			this.txtDTTT.Text = "Đúng Tuyến";
			this.txtDTTT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(89, 135);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(268, 21);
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
			this.dtpBHYTFfromDate.Location = new global::System.Drawing.Point(89, 161);
			this.dtpBHYTFfromDate.Name = "dtpBHYTFfromDate";
			this.dtpBHYTFfromDate.ShowUpDown = true;
			this.dtpBHYTFfromDate.Size = new global::System.Drawing.Size(110, 21);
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
			this.dtpBHYTToDate.Location = new global::System.Drawing.Point(204, 161);
			this.dtpBHYTToDate.Name = "dtpBHYTToDate";
			this.dtpBHYTToDate.ShowUpDown = true;
			this.dtpBHYTToDate.Size = new global::System.Drawing.Size(109, 21);
			this.dtpBHYTToDate.TabIndex = 362;
			this.dtpBHYTToDate.Tag = "NO";
			this.dtpBHYTToDate.Value = new global::System.DateTime(2014, 4, 29, 0, 0, 0, 0);
			this.dtpBHYTToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtDiaChi.BackColor = global::System.Drawing.Color.White;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(89, 87);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(268, 21);
			this.txtDiaChi.TabIndex = 368;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(5, 85);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(85, 24);
			this.label4.TabIndex = 369;
			this.label4.Text = "Địa chỉ:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtICD1.BackColor = global::System.Drawing.Color.White;
			this.txtICD1.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtICD1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtICD1.ForeColor = global::System.Drawing.Color.Red;
			this.txtICD1.Location = new global::System.Drawing.Point(89, 187);
			this.txtICD1.Name = "txtICD1";
			this.txtICD1.ReadOnly = true;
			this.txtICD1.Size = new global::System.Drawing.Size(223, 22);
			this.txtICD1.TabIndex = 28;
			this.txtICD1.Visible = false;
			this.txtPtramBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPtramBHYT.ContextMenuStrip = this.ctxUpdatePrice;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.ForeColor = global::System.Drawing.Color.Black;
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(318, 109);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(39, 24);
			this.txtPtramBHYT.TabIndex = 367;
			this.txtPtramBHYT.Text = "80%";
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtPtramBHYT, "% BHYT theo đầu thẻ");
			this.txtPtramBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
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
			this.txtPatient_ID.Location = new global::System.Drawing.Point(234, 10);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(123, 21);
			this.txtPatient_ID.TabIndex = 6;
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatient_Code.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(89, 9);
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.ReadOnly = true;
			this.txtPatient_Code.Size = new global::System.Drawing.Size(141, 24);
			this.txtPatient_Code.TabIndex = 8;
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtObjectType_Name.BackColor = global::System.Drawing.Color.White;
			this.txtObjectType_Name.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(236, 36);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(121, 21);
			this.txtObjectType_Name.TabIndex = 335;
			this.txtObjectType_Name.Text = "BHYT";
			this.txtObjectType_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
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
			this.dtInput_Date.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInput_Date.Enabled = false;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInput_Date.Location = new global::System.Drawing.Point(89, 36);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(141, 21);
			this.dtInput_Date.TabIndex = 36;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.dtInput_Date.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtSoBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtSoBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.Location = new global::System.Drawing.Point(89, 109);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(223, 24);
			this.txtSoBHYT.TabIndex = 336;
			this.txtSoBHYT.Text = "HT3010100100009";
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(89, 60);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(268, 24);
			this.txtPatientName.TabIndex = 334;
			this.txtPatientName.Text = "Nguyễn Thanh Hải";
			this.txtPatientName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBHYT.Location = new global::System.Drawing.Point(5, 108);
			this.lblBHYT.Name = "lblBHYT";
			this.lblBHYT.Size = new global::System.Drawing.Size(85, 24);
			this.lblBHYT.TabIndex = 337;
			this.lblBHYT.Text = "Số BHYT:";
			this.lblBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(5, 59);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(85, 24);
			this.label20.TabIndex = 5;
			this.label20.Text = "Họ và tên:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new global::System.Drawing.Point(5, 34);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(85, 24);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày tiếp đón:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(5, 9);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(85, 24);
			this.label19.TabIndex = 7;
			this.label19.Text = "Mã lượt khám:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(5, 159);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(85, 24);
			this.label16.TabIndex = 372;
			this.label16.Text = "Hạn thẻ:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.ForeColor = global::System.Drawing.Color.Red;
			this.label26.Location = new global::System.Drawing.Point(5, 186);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(85, 24);
			this.label26.TabIndex = 27;
			this.label26.Text = "ICD-10:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grdList.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.LightGray;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = componentResourceManager.GetString("grdList.BuiltInTextsData");
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdList_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Top;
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
			this.grdList.Location = new global::System.Drawing.Point(0, 105);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.ScrollBars = global::Janus.Windows.GridEX.ScrollBars.Both;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(365, 300);
			this.grdList.TabIndex = 286;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlTimkiem.Controls.Add(this.txtTenBenhNhan);
			this.pnlTimkiem.Controls.Add(this.uiComboBox1);
			this.pnlTimkiem.Controls.Add(this.label39);
			this.pnlTimkiem.Controls.Add(this.cmdSearch);
			this.pnlTimkiem.Controls.Add(this.chkCreateDate);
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
			this.pnlTimkiem.Size = new global::System.Drawing.Size(365, 105);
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
			this.panel2.Controls.Add(this.tabThongTinThanhToan);
			this.panel2.Controls.Add(this.tabThongTinCanThanhToan);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(365, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(819, 659);
			this.panel2.TabIndex = 30;
			this.tabThongTinThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabThongTinThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinThanhToan.Location = new global::System.Drawing.Point(0, 536);
			this.tabThongTinThanhToan.Name = "tabThongTinThanhToan";
			this.tabThongTinThanhToan.Size = new global::System.Drawing.Size(819, 123);
			this.tabThongTinThanhToan.TabIndex = 116;
			this.tabThongTinThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPagePayment,
				this.tabPagePhieuChi
			});
			this.tabThongTinThanhToan.TabStop = false;
			this.tabThongTinThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabPagePayment.Controls.Add(this.grdPayment);
			this.tabPagePayment.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePayment.Name = "tabPagePayment";
			this.tabPagePayment.Size = new global::System.Drawing.Size(817, 99);
			this.tabPagePayment.TabStop = true;
			this.tabPagePayment.Text = "Thông tin thanh toán (Alt +1)";
			this.grdPayment.AlternatingColors = true;
			this.grdPayment.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdPayment.ContextMenuStrip = this.ctxBienlai;
			janusLayoutReference2.Instance = componentResourceManager.GetObject("grdPayment_DesignTimeLayout_Reference_0.Instance");
			janusLayoutReference3.Instance = componentResourceManager.GetObject("grdPayment_DesignTimeLayout_Reference_1.Instance");
			gridEXLayout2.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference2,
				janusLayoutReference3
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
			this.grdPayment.Size = new global::System.Drawing.Size(817, 99);
			this.grdPayment.TabIndex = 8;
			this.grdPayment.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPayment.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPayment.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPayment.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPayment.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.ctxBienlai.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuSuaSoBienLai,
				this.mnuInLaiBienLai,
				this.mnuHuyHoaDon,
				this.serperator1,
				this.mnuLayhoadondo,
				this.serperator2,
				this.mnuCapnhatPTTT
			});
			this.ctxBienlai.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.ctxBienlai.Name = "contextMenuStrip1";
			this.ctxBienlai.Size = new global::System.Drawing.Size(320, 126);
			this.mnuSuaSoBienLai.Name = "mnuSuaSoBienLai";
			this.mnuSuaSoBienLai.Size = new global::System.Drawing.Size(319, 22);
			this.mnuSuaSoBienLai.Text = "Sửa số biên lai";
			this.mnuInLaiBienLai.Name = "mnuInLaiBienLai";
			this.mnuInLaiBienLai.Size = new global::System.Drawing.Size(319, 22);
			this.mnuInLaiBienLai.Text = "In lại hóa đơn";
			this.mnuHuyHoaDon.Name = "mnuHuyHoaDon";
			this.mnuHuyHoaDon.Size = new global::System.Drawing.Size(319, 22);
			this.mnuHuyHoaDon.Text = "Hủy serie hóa đơn đã in";
			this.serperator1.Name = "serperator1";
			this.serperator1.Size = new global::System.Drawing.Size(316, 6);
			this.mnuLayhoadondo.Name = "mnuLayhoadondo";
			this.mnuLayhoadondo.Size = new global::System.Drawing.Size(319, 22);
			this.mnuLayhoadondo.Tag = "1";
			this.mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho lần thanh toán đang chọn";
			this.serperator2.Name = "serperator2";
			this.serperator2.Size = new global::System.Drawing.Size(316, 6);
			this.mnuCapnhatPTTT.Name = "mnuCapnhatPTTT";
			this.mnuCapnhatPTTT.Size = new global::System.Drawing.Size(319, 22);
			this.mnuCapnhatPTTT.Text = "Cập nhật phương thức thanh toán";
			this.tabPagePhieuChi.Controls.Add(this.grdPhieuChi);
			this.tabPagePhieuChi.Location = new global::System.Drawing.Point(1, 23);
			this.tabPagePhieuChi.Name = "tabPagePhieuChi";
			this.tabPagePhieuChi.Size = new global::System.Drawing.Size(817, 99);
			this.tabPagePhieuChi.TabStop = true;
			this.tabPagePhieuChi.Text = "Trả lại tiền (Phiếu chi)  (Alt + 2)";
			this.grdPhieuChi.AlternatingColors = true;
			this.grdPhieuChi.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			janusLayoutReference4.Instance = componentResourceManager.GetObject("grdPhieuChi_DesignTimeLayout_Reference_0.Instance");
			janusLayoutReference5.Instance = componentResourceManager.GetObject("grdPhieuChi_DesignTimeLayout_Reference_1.Instance");
			gridEXLayout3.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference4,
				janusLayoutReference5
			});
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdPhieuChi_DesignTimeLayout.LayoutString");
			this.grdPhieuChi.DesignTimeLayout = gridEXLayout3;
			this.grdPhieuChi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuChi.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPhieuChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuChi.GroupByBoxVisible = false;
			this.grdPhieuChi.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieuChi.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPhieuChi.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPhieuChi.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuChi.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuChi.Location = new global::System.Drawing.Point(0, 0);
			this.grdPhieuChi.Name = "grdPhieuChi";
			this.grdPhieuChi.RecordNavigator = true;
			this.grdPhieuChi.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuChi.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPhieuChi.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuChi.Size = new global::System.Drawing.Size(817, 99);
			this.grdPhieuChi.TabIndex = 10;
			this.grdPhieuChi.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuChi.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuChi.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieuChi.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.tabThongTinCanThanhToan.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.tabThongTinCanThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabThongTinCanThanhToan.Location = new global::System.Drawing.Point(0, 0);
			this.tabThongTinCanThanhToan.Name = "tabThongTinCanThanhToan";
			this.tabThongTinCanThanhToan.Size = new global::System.Drawing.Size(819, 536);
			this.tabThongTinCanThanhToan.TabIndex = 115;
			this.tabThongTinCanThanhToan.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabpageThongTinThanhToan,
				this.tabPageThongTinChiTietThanhToan,
				this.tabPageThongTinDaThanhToan,
				this.uiTabPage1,
				this.TabpageCauhinh
			});
			this.tabThongTinCanThanhToan.TabStop = false;
			this.tabThongTinCanThanhToan.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabpageThongTinThanhToan.Controls.Add(this.panel4);
			this.tabpageThongTinThanhToan.Controls.Add(this.pnlThongtintien);
			this.tabpageThongTinThanhToan.Controls.Add(this.grpChucNangThanhToan);
			this.tabpageThongTinThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabpageThongTinThanhToan.Name = "tabpageThongTinThanhToan";
			this.tabpageThongTinThanhToan.Size = new global::System.Drawing.Size(817, 512);
			this.tabpageThongTinThanhToan.TabStop = true;
			this.tabpageThongTinThanhToan.Text = "Thông tin tổng hợp (F1)";
			this.panel4.Controls.Add(this.uiTabHoadon_chiphi);
			this.panel4.Controls.Add(this.panel5);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(487, 470);
			this.panel4.TabIndex = 363;
			this.uiTabHoadon_chiphi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTabHoadon_chiphi.Location = new global::System.Drawing.Point(0, 0);
			this.uiTabHoadon_chiphi.Name = "uiTabHoadon_chiphi";
			this.uiTabHoadon_chiphi.Size = new global::System.Drawing.Size(487, 338);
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
			this.tabpageKCB.Size = new global::System.Drawing.Size(485, 314);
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
			this.grdDSKCB.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowPosition;
			this.grdDSKCB.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDSKCB.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.AliceBlue;
			this.grdDSKCB.Size = new global::System.Drawing.Size(485, 265);
			this.grdDSKCB.TabIndex = 2;
			this.toolTip1.SetToolTip(this.grdDSKCB, "Danh sách các loại chi phí khám chữa bệnh. Có thể nhấn F2 để xem chi tiết");
			this.grdDSKCB.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDSKCB.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdDSKCB.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDSKCB.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlSeri.Controls.Add(this.txtSerie);
			this.pnlSeri.Controls.Add(this.label44);
			this.pnlSeri.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlSeri.Location = new global::System.Drawing.Point(0, 265);
			this.pnlSeri.Name = "pnlSeri";
			this.pnlSeri.Size = new global::System.Drawing.Size(485, 49);
			this.pnlSeri.TabIndex = 1;
			this.txtSerie.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSerie.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSerie.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtSerie.Location = new global::System.Drawing.Point(80, 14);
			this.txtSerie.Name = "txtSerie";
			this.txtSerie.Size = new global::System.Drawing.Size(393, 29);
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
			this.tabpageHoaDon.Size = new global::System.Drawing.Size(485, 314);
			this.tabpageHoaDon.TabStop = true;
			this.tabpageHoaDon.Text = "Hóa đơn đỏ";
			this.tabpageHoaDon.ToolTipText = "Nhấn phím tắt F7 để chọn Thông tin hóa đơn";
			this.gpThongTinHoaDon.AutoScroll = true;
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
			this.gpThongTinHoaDon.Size = new global::System.Drawing.Size(485, 190);
			this.gpThongTinHoaDon.TabIndex = 360;
			this.gpThongTinHoaDon.Text = "Thông tin hóa đơn";
			this.cmdKhaibaoHoadondo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdKhaibaoHoadondo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKhaibaoHoadondo.Location = new global::System.Drawing.Point(322, 148);
			this.cmdKhaibaoHoadondo.Name = "cmdKhaibaoHoadondo";
			this.cmdKhaibaoHoadondo.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdKhaibaoHoadondo.Size = new global::System.Drawing.Size(152, 37);
			this.cmdKhaibaoHoadondo.TabIndex = 360;
			this.cmdKhaibaoHoadondo.Text = "Khai báo hóa đơn đỏ";
			this.cmdKhaibaoHoadondo.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(10, 129);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(79, 15);
			this.label18.TabIndex = 55;
			this.label18.Text = "Serie cuối";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(10, 100);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(79, 15);
			this.label22.TabIndex = 50;
			this.label22.Text = "Serie Đầu";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSerieCuoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSerieCuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerieCuoi.Location = new global::System.Drawing.Point(96, 123);
			this.txtSerieCuoi.Name = "txtSerieCuoi";
			this.txtSerieCuoi.ReadOnly = true;
			this.txtSerieCuoi.Size = new global::System.Drawing.Size(378, 21);
			this.txtSerieCuoi.TabIndex = 49;
			this.txtSerieCuoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSerieDau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSerieDau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerieDau.Location = new global::System.Drawing.Point(96, 97);
			this.txtSerieDau.Name = "txtSerieDau";
			this.txtSerieDau.ReadOnly = true;
			this.txtSerieDau.Size = new global::System.Drawing.Size(378, 21);
			this.txtSerieDau.TabIndex = 48;
			this.txtSerieDau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaQuyen.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMaQuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQuyen.Location = new global::System.Drawing.Point(96, 71);
			this.txtMaQuyen.Name = "txtMaQuyen";
			this.txtMaQuyen.ReadOnly = true;
			this.txtMaQuyen.Size = new global::System.Drawing.Size(379, 21);
			this.txtMaQuyen.TabIndex = 39;
			this.txtMaQuyen.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label43.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label43.Location = new global::System.Drawing.Point(10, 74);
			this.label43.Name = "label43";
			this.label43.Size = new global::System.Drawing.Size(79, 15);
			this.label43.TabIndex = 38;
			this.label43.Text = "Mã quyển";
			this.label43.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKiHieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtKiHieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKiHieu.Location = new global::System.Drawing.Point(96, 45);
			this.txtKiHieu.Name = "txtKiHieu";
			this.txtKiHieu.ReadOnly = true;
			this.txtKiHieu.Size = new global::System.Drawing.Size(379, 21);
			this.txtKiHieu.TabIndex = 37;
			this.txtKiHieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.Location = new global::System.Drawing.Point(10, 48);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(79, 15);
			this.label42.TabIndex = 36;
			this.label42.Text = "Ký hiệu";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMauHD.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMauHD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauHD.Location = new global::System.Drawing.Point(96, 19);
			this.txtMauHD.Name = "txtMauHD";
			this.txtMauHD.ReadOnly = true;
			this.txtMauHD.Size = new global::System.Drawing.Size(379, 21);
			this.txtMauHD.TabIndex = 35;
			this.txtMauHD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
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
			this.grdHoaDonCapPhat.Size = new global::System.Drawing.Size(485, 124);
			this.grdHoaDonCapPhat.TabIndex = 49;
			this.grdHoaDonCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel5.Controls.Add(this.uiButton2);
			this.panel5.Controls.Add(this.cmdTongHopRaVien);
			this.panel5.Controls.Add(this.cmdHoanung);
			this.panel5.Controls.Add(this.pnlBHYT);
			this.panel5.Controls.Add(this.cmdChuyenDT);
			this.panel5.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel5.Location = new global::System.Drawing.Point(0, 338);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(487, 132);
			this.panel5.TabIndex = 362;
			this.uiButton2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiButton2.Location = new global::System.Drawing.Point(157, 47);
			this.uiButton2.Name = "uiButton2";
			this.uiButton2.Office2007CustomColor = global::System.Drawing.Color.White;
			this.uiButton2.Size = new global::System.Drawing.Size(139, 37);
			this.uiButton2.TabIndex = 370;
			this.uiButton2.Text = "Chuyển đối tượng";
			this.uiButton2.Visible = false;
			this.uiButton2.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTongHopRaVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTongHopRaVien.Location = new global::System.Drawing.Point(9, 47);
			this.cmdTongHopRaVien.Name = "cmdTongHopRaVien";
			this.cmdTongHopRaVien.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdTongHopRaVien.Size = new global::System.Drawing.Size(139, 37);
			this.cmdTongHopRaVien.TabIndex = 369;
			this.cmdTongHopRaVien.Text = "Tổng hợp ra viện";
			this.cmdTongHopRaVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTongHopRaVien.Click += new global::System.EventHandler(this.cmdTongHopRaVien_Click);
			this.cmdHoanung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHoanung.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHoanung.Image");
			this.cmdHoanung.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHoanung.Location = new global::System.Drawing.Point(157, 6);
			this.cmdHoanung.Name = "cmdHoanung";
			this.cmdHoanung.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdHoanung.Size = new global::System.Drawing.Size(139, 37);
			this.cmdHoanung.TabIndex = 368;
			this.cmdHoanung.Tag = "0";
			this.cmdHoanung.Text = "Hoàn ứng";
			this.cmdHoanung.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.pnlBHYT.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBHYT.Location = new global::System.Drawing.Point(0, 122);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new global::System.Drawing.Size(487, 10);
			this.pnlBHYT.TabIndex = 367;
			this.cmdChuyenDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenDT.Location = new global::System.Drawing.Point(9, 6);
			this.cmdChuyenDT.Name = "cmdChuyenDT";
			this.cmdChuyenDT.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdChuyenDT.Size = new global::System.Drawing.Size(139, 37);
			this.cmdChuyenDT.TabIndex = 359;
			this.cmdChuyenDT.Text = "Chuyển đối tượng";
			this.cmdChuyenDT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.pnlThongtintien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlThongtintien.Controls.Add(this.cmdCalculator);
			this.pnlThongtintien.Controls.Add(this.linkLabel1);
			this.pnlThongtintien.Controls.Add(this.lblThuathieu);
			this.pnlThongtintien.Controls.Add(this.txtThuathieu);
			this.pnlThongtintien.Controls.Add(this.label5);
			this.pnlThongtintien.Controls.Add(this.label23);
			this.pnlThongtintien.Controls.Add(this.txtPttt);
			this.pnlThongtintien.Controls.Add(this.chkLayHoadon);
			this.pnlThongtintien.Controls.Add(this.cmdHuyThanhToan);
			this.pnlThongtintien.Controls.Add(this.label38);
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
			this.pnlThongtintien.Location = new global::System.Drawing.Point(487, 0);
			this.pnlThongtintien.Name = "pnlThongtintien";
			this.pnlThongtintien.Size = new global::System.Drawing.Size(330, 470);
			this.pnlThongtintien.TabIndex = 362;
			this.cmdCalculator.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdCalculator.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCalculator.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCalculator.Image");
			this.cmdCalculator.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdCalculator.Location = new global::System.Drawing.Point(1, 1);
			this.cmdCalculator.Name = "cmdCalculator";
			this.cmdCalculator.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdCalculator.Size = new global::System.Drawing.Size(36, 25);
			this.cmdCalculator.TabIndex = 24;
			this.toolTip1.SetToolTip(this.cmdCalculator, "Máy tính ");
			this.cmdCalculator.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.linkLabel1.AutoSize = true;
			this.linkLabel1.Location = new global::System.Drawing.Point(17, 412);
			this.linkLabel1.Name = "linkLabel1";
			this.linkLabel1.Size = new global::System.Drawing.Size(64, 15);
			this.linkLabel1.TabIndex = 386;
			this.linkLabel1.TabStop = true;
			this.linkLabel1.Text = "linkLabel1";
			this.linkLabel1.Visible = false;
			this.lblThuathieu.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.lblThuathieu.ForeColor = global::System.Drawing.Color.Red;
			this.lblThuathieu.Location = new global::System.Drawing.Point(5, 330);
			this.lblThuathieu.Name = "lblThuathieu";
			this.lblThuathieu.Size = new global::System.Drawing.Size(143, 24);
			this.lblThuathieu.TabIndex = 385;
			this.lblThuathieu.Text = "Thừa thiếu:";
			this.lblThuathieu.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.lblThuathieu, "Số tiền thực tế Bệnh nhân phải nộp(Tổng tiền tạm ứng - Tổng tiền Dịch vụ)");
			this.txtThuathieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtThuathieu.BackColor = global::System.Drawing.Color.White;
			this.txtThuathieu.ButtonFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtThuathieu.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtThuathieu.ForeColor = global::System.Drawing.Color.Red;
			this.txtThuathieu.Location = new global::System.Drawing.Point(154, 328);
			this.txtThuathieu.Name = "txtThuathieu";
			this.txtThuathieu.ReadOnly = true;
			this.txtThuathieu.Size = new global::System.Drawing.Size(167, 26);
			this.txtThuathieu.TabIndex = 384;
			this.txtThuathieu.Tag = "NO";
			this.txtThuathieu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtThuathieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label5.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label5.Location = new global::System.Drawing.Point(20, 303);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(128, 24);
			this.label5.TabIndex = 353;
			this.label5.Text = "Tổng tiền DV:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.Location = new global::System.Drawing.Point(5, 356);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(143, 24);
			this.label23.TabIndex = 383;
			this.label23.Text = "Phương thức T.Toán:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtPttt.Location = new global::System.Drawing.Point(154, 356);
			this.txtPttt.MaxHeight = -1;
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
			this.txtPttt.TabIndex = 382;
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
			this.chkLayHoadon.Location = new global::System.Drawing.Point(157, 406);
			this.chkLayHoadon.Name = "chkLayHoadon";
			this.chkLayHoadon.Size = new global::System.Drawing.Size(135, 20);
			this.chkLayHoadon.TabIndex = 379;
			this.chkLayHoadon.Text = "Lấy hóa đơn đỏ?";
			this.toolTip1.SetToolTip(this.chkLayHoadon, "Nhấn vào đây nếu muốn lấy seri hóa đơn đỏ hiện tại cho lần thanh toán này");
			this.chkLayHoadon.UseVisualStyleBackColor = true;
			this.cmdHuyThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuyThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyThanhToan.Image");
			this.cmdHuyThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyThanhToan.Location = new global::System.Drawing.Point(5, 430);
			this.cmdHuyThanhToan.Name = "cmdHuyThanhToan";
			this.cmdHuyThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdHuyThanhToan.Office2007CustomColor = global::System.Drawing.Color.Yellow;
			this.cmdHuyThanhToan.Size = new global::System.Drawing.Size(138, 35);
			this.cmdHuyThanhToan.TabIndex = 18;
			this.cmdHuyThanhToan.Text = "Hủy thanh toán";
			this.toolTip1.SetToolTip(this.cmdHuyThanhToan, "Nhấn vào đây để hủy thanh toán cho phiếu thanh toán đang chọn bên dưới");
			this.cmdHuyThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label38.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label38.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label38.Location = new global::System.Drawing.Point(0, 244);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(148, 24);
			this.label38.TabIndex = 378;
			this.label38.Text = "Đã chiết khấu:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label2.Location = new global::System.Drawing.Point(0, 275);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(148, 24);
			this.label2.TabIndex = 375;
			this.label2.Text = "Sẽ chiết khấu:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDachietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDachietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtDachietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtDachietkhau.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDachietkhau.Location = new global::System.Drawing.Point(154, 240);
			this.txtDachietkhau.Name = "txtDachietkhau";
			this.txtDachietkhau.ReadOnly = true;
			this.txtDachietkhau.Size = new global::System.Drawing.Size(167, 26);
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
			this.txtTienChietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ContextMenuStrip = this.ctxHuyChietkhau;
			this.txtTienChietkhau.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtTienChietkhau.Location = new global::System.Drawing.Point(154, 270);
			this.txtTienChietkhau.Name = "txtTienChietkhau";
			this.txtTienChietkhau.ReadOnly = true;
			this.txtTienChietkhau.Size = new global::System.Drawing.Size(167, 26);
			this.txtTienChietkhau.TabIndex = 374;
			this.txtTienChietkhau.Tag = "NO";
			this.txtTienChietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtTienChietkhau, "Tổng tiền chiết khấu");
			this.txtTienChietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.chkChietkhauthem.AutoSize = true;
			this.chkChietkhauthem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChietkhauthem.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkChietkhauthem.Location = new global::System.Drawing.Point(157, 382);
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
			this.label37.Location = new global::System.Drawing.Point(5, 52);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(143, 24);
			this.label37.TabIndex = 372;
			this.label37.Text = "Tổng tiền Đồng chi trả:";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label9.Location = new global::System.Drawing.Point(5, 216);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 24);
			this.label9.TabIndex = 371;
			this.label9.Text = "Đã thu:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtsotiendathu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsotiendathu.BackColor = global::System.Drawing.Color.White;
			this.txtsotiendathu.ButtonFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtsotiendathu.Location = new global::System.Drawing.Point(154, 212);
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
			this.cmdThanhToan.Location = new global::System.Drawing.Point(154, 430);
			this.cmdThanhToan.Name = "cmdThanhToan";
			this.cmdThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdThanhToan.Office2007CustomColor = global::System.Drawing.Color.Red;
			this.cmdThanhToan.Size = new global::System.Drawing.Size(167, 35);
			this.cmdThanhToan.TabIndex = 369;
			this.cmdThanhToan.Text = "Thanh toán";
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
			this.toolTip1.SetToolTip(this.txtPtramBHChiTra, "Đúng tuyền=%Đầu thẻ; Trái tuyến= % Tuyến * % Đầu thẻ");
			this.txtPtramBHChiTra.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Navy;
			this.label12.Location = new global::System.Drawing.Point(5, 5);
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
			this.dtPaymentDate.Enabled = false;
			this.dtPaymentDate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtPaymentDate.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.dtPaymentDate.Location = new global::System.Drawing.Point(154, 6);
			this.dtPaymentDate.Name = "dtPaymentDate";
			this.dtPaymentDate.ShowUpDown = true;
			this.dtPaymentDate.Size = new global::System.Drawing.Size(167, 22);
			this.dtPaymentDate.TabIndex = 363;
			this.dtPaymentDate.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.dtPaymentDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(5, 27);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(143, 24);
			this.label8.TabIndex = 0;
			this.label8.Text = "Tổng tiền:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtSoTienCanNop.ButtonFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtSoTienCanNop.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtSoTienCanNop.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtSoTienCanNop.Location = new global::System.Drawing.Point(154, 299);
			this.txtSoTienCanNop.Name = "txtSoTienCanNop";
			this.txtSoTienCanNop.ReadOnly = true;
			this.txtSoTienCanNop.Size = new global::System.Drawing.Size(167, 26);
			this.txtSoTienCanNop.TabIndex = 351;
			this.txtSoTienCanNop.Tag = "NO";
			this.txtSoTienCanNop.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSoTienCanNop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(5, 156);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(143, 24);
			this.label11.TabIndex = 342;
			this.label11.Text = "Tự túc (3):";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(5, 130);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(143, 24);
			this.label10.TabIndex = 340;
			this.label10.Text = "Phụ thu (2):";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBNPhaiTra.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBNPhaiTra.BackColor = global::System.Drawing.Color.White;
			this.txtBNPhaiTra.ButtonFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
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
			this.txtPhuThu.Location = new global::System.Drawing.Point(154, 130);
			this.txtPhuThu.Name = "txtPhuThu";
			this.txtPhuThu.Size = new global::System.Drawing.Size(167, 23);
			this.txtPhuThu.TabIndex = 341;
			this.txtPhuThu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtPhuThu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label14.Location = new global::System.Drawing.Point(5, 182);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(143, 31);
			this.label14.TabIndex = 346;
			this.label14.Text = "Tổng BN phải trả (1+2+3):";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(5, 104);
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
			this.txtBNCT.Location = new global::System.Drawing.Point(154, 105);
			this.txtBNCT.Name = "txtBNCT";
			this.txtBNCT.Size = new global::System.Drawing.Size(167, 23);
			this.txtBNCT.TabIndex = 345;
			this.txtBNCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBNCT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(5, 78);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(143, 24);
			this.label15.TabIndex = 348;
			this.label15.Text = "BHYT chi trả :";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grpChucNangThanhToan.Controls.Add(this.pnlSuangayinphoi);
			this.grpChucNangThanhToan.Controls.Add(this.flowLayoutPanel1);
			this.grpChucNangThanhToan.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grpChucNangThanhToan.Location = new global::System.Drawing.Point(0, 470);
			this.grpChucNangThanhToan.Name = "grpChucNangThanhToan";
			this.grpChucNangThanhToan.Size = new global::System.Drawing.Size(817, 42);
			this.grpChucNangThanhToan.TabIndex = 355;
			this.grpChucNangThanhToan.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.pnlSuangayinphoi.Anchor = global::System.Windows.Forms.AnchorStyles.Left;
			this.pnlSuangayinphoi.Controls.Add(this.dtNgayInPhoi);
			this.pnlSuangayinphoi.Controls.Add(this.label17);
			this.pnlSuangayinphoi.Controls.Add(this.cmdHuyInPhoiBHYT);
			this.pnlSuangayinphoi.Controls.Add(this.cmdCapnhatngayinphoiBHYT);
			this.pnlSuangayinphoi.Location = new global::System.Drawing.Point(3, 8);
			this.pnlSuangayinphoi.Name = "pnlSuangayinphoi";
			this.pnlSuangayinphoi.Size = new global::System.Drawing.Size(274, 31);
			this.pnlSuangayinphoi.TabIndex = 382;
			this.pnlSuangayinphoi.Visible = false;
			this.dtNgayInPhoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhoi.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtNgayInPhoi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhoi.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtNgayInPhoi.DropDownCalendar.Name = "";
			this.dtNgayInPhoi.DropDownCalendar.Visible = false;
			this.dtNgayInPhoi.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayInPhoi.IsNullDate = true;
			this.dtNgayInPhoi.Location = new global::System.Drawing.Point(78, 6);
			this.dtNgayInPhoi.Name = "dtNgayInPhoi";
			this.dtNgayInPhoi.ShowUpDown = true;
			this.dtNgayInPhoi.Size = new global::System.Drawing.Size(138, 21);
			this.dtNgayInPhoi.TabIndex = 355;
			this.dtNgayInPhoi.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label17.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(3, 4);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(78, 24);
			this.label17.TabIndex = 358;
			this.label17.Text = "Ngày in phôi:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdHuyInPhoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuyInPhoiBHYT.Enabled = false;
			this.cmdHuyInPhoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyInPhoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyInPhoiBHYT.Image");
			this.cmdHuyInPhoiBHYT.Location = new global::System.Drawing.Point(217, 6);
			this.cmdHuyInPhoiBHYT.Name = "cmdHuyInPhoiBHYT";
			this.cmdHuyInPhoiBHYT.Size = new global::System.Drawing.Size(24, 21);
			this.cmdHuyInPhoiBHYT.TabIndex = 356;
			this.toolTip1.SetToolTip(this.cmdHuyInPhoiBHYT, "Nhấn vào đây để hủy thông tin in phôi BHYT");
			this.cmdHuyInPhoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdCapnhatngayinphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdCapnhatngayinphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdCapnhatngayinphoiBHYT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCapnhatngayinphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCapnhatngayinphoiBHYT.Image");
			this.cmdCapnhatngayinphoiBHYT.Location = new global::System.Drawing.Point(243, 6);
			this.cmdCapnhatngayinphoiBHYT.Name = "cmdCapnhatngayinphoiBHYT";
			this.cmdCapnhatngayinphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdCapnhatngayinphoiBHYT.Size = new global::System.Drawing.Size(25, 21);
			this.cmdCapnhatngayinphoiBHYT.TabIndex = 357;
			this.toolTip1.SetToolTip(this.cmdCapnhatngayinphoiBHYT, "Nhấn vào đây để lưu lại thông tin ngày in phôi BHYT");
			this.cmdCapnhatngayinphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.flowLayoutPanel1.Controls.Add(this.cmdInhoadon);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlai);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlaiTonghop);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphieuDCT);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphoiBHYT);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(265, 8);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(549, 31);
			this.flowLayoutPanel1.TabIndex = 22;
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInhoadon.Location = new global::System.Drawing.Point(443, 3);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInhoadon.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInhoadon.Size = new global::System.Drawing.Size(103, 27);
			this.cmdInhoadon.TabIndex = 19;
			this.cmdInhoadon.Text = "In hóa đơn";
			this.toolTip1.SetToolTip(this.cmdInhoadon, "Nhấn vào đây để in hóa đơn");
			this.cmdInhoadon.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlai.Location = new global::System.Drawing.Point(334, 3);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlai.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlai.Size = new global::System.Drawing.Size(103, 27);
			this.cmdInBienlai.TabIndex = 21;
			this.cmdInBienlai.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInBienlai, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInBienlai.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInBienlaiTonghop.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlaiTonghop.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlaiTonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlaiTonghop.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlaiTonghop.Image");
			this.cmdInBienlaiTonghop.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlaiTonghop.Location = new global::System.Drawing.Point(225, 3);
			this.cmdInBienlaiTonghop.Name = "cmdInBienlaiTonghop";
			this.cmdInBienlaiTonghop.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlaiTonghop.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlaiTonghop.Size = new global::System.Drawing.Size(103, 27);
			this.cmdInBienlaiTonghop.TabIndex = 20;
			this.cmdInBienlaiTonghop.Text = "In tổng hợp";
			this.toolTip1.SetToolTip(this.cmdInBienlaiTonghop, "Nhấn vào đây để in biên lai tổng hợp của tất cả các lần thanh toán");
			this.cmdInBienlaiTonghop.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInphieuDCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphieuDCT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphieuDCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphieuDCT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieuDCT.Image");
			this.cmdInphieuDCT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphieuDCT.Location = new global::System.Drawing.Point(116, 3);
			this.cmdInphieuDCT.Name = "cmdInphieuDCT";
			this.cmdInphieuDCT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInphieuDCT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphieuDCT.Size = new global::System.Drawing.Size(103, 27);
			this.cmdInphieuDCT.TabIndex = 22;
			this.cmdInphieuDCT.Text = "In phiếu ĐCT";
			this.toolTip1.SetToolTip(this.cmdInphieuDCT, "Nhấn vào đây để in phiếu Đồng chi trả cho Bệnh nhân");
			this.cmdInphieuDCT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphoiBHYT.Image");
			this.cmdInphoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphoiBHYT.Location = new global::System.Drawing.Point(7, 3);
			this.cmdInphoiBHYT.Name = "cmdInphoiBHYT";
			this.cmdInphoiBHYT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphoiBHYT.Size = new global::System.Drawing.Size(103, 27);
			this.cmdInphoiBHYT.TabIndex = 13;
			this.cmdInphoiBHYT.Text = "In phôi BHYT";
			this.toolTip1.SetToolTip(this.cmdInphoiBHYT, "Nhấn vào đây để in phôi BHYT");
			this.cmdInphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.tabPageThongTinChiTietThanhToan.Controls.Add(this.grdThongTinChuaThanhToan);
			this.tabPageThongTinChiTietThanhToan.Controls.Add(this.panel3);
			this.tabPageThongTinChiTietThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinChiTietThanhToan.Name = "tabPageThongTinChiTietThanhToan";
			this.tabPageThongTinChiTietThanhToan.Size = new global::System.Drawing.Size(817, 512);
			this.tabPageThongTinChiTietThanhToan.TabStop = true;
			this.tabPageThongTinChiTietThanhToan.Text = "Thông tin Chi tiết (F2)";
			this.grdThongTinChuaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdThongTinChuaThanhToan.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			this.grdThongTinChuaThanhToan.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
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
			this.grdThongTinChuaThanhToan.Location = new global::System.Drawing.Point(0, 29);
			this.grdThongTinChuaThanhToan.Name = "grdThongTinChuaThanhToan";
			this.grdThongTinChuaThanhToan.RecordNavigator = true;
			this.grdThongTinChuaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdThongTinChuaThanhToan.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.AliceBlue;
			this.grdThongTinChuaThanhToan.Size = new global::System.Drawing.Size(817, 483);
			this.grdThongTinChuaThanhToan.TabIndex = 117;
			this.grdThongTinChuaThanhToan.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdThongTinChuaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinChuaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinChuaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel3.BackColor = global::System.Drawing.SystemColors.InactiveBorder;
			this.panel3.Controls.Add(this.optNgoaitru);
			this.panel3.Controls.Add(this.optNoitru);
			this.panel3.Controls.Add(this.label7);
			this.panel3.Controls.Add(this.optAll);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(817, 29);
			this.panel3.TabIndex = 116;
			this.optNgoaitru.AutoSize = true;
			this.optNgoaitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optNgoaitru.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.optNgoaitru.Location = new global::System.Drawing.Point(351, 6);
			this.optNgoaitru.Name = "optNgoaitru";
			this.optNgoaitru.Size = new global::System.Drawing.Size(76, 19);
			this.optNgoaitru.TabIndex = 275;
			this.optNgoaitru.Text = "Ngoại trú";
			this.optNgoaitru.UseVisualStyleBackColor = true;
			this.optNoitru.AutoSize = true;
			this.optNoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optNoitru.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.optNoitru.Location = new global::System.Drawing.Point(252, 6);
			this.optNoitru.Name = "optNoitru";
			this.optNoitru.Size = new global::System.Drawing.Size(62, 19);
			this.optNoitru.TabIndex = 274;
			this.optNoitru.Text = "Nội trú";
			this.optNoitru.UseVisualStyleBackColor = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(5, 3);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(123, 23);
			this.label7.TabIndex = 273;
			this.label7.Text = "Dữ liệu hiển thị";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.optAll.AutoSize = true;
			this.optAll.Checked = true;
			this.optAll.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optAll.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.optAll.Location = new global::System.Drawing.Point(148, 6);
			this.optAll.Name = "optAll";
			this.optAll.Size = new global::System.Drawing.Size(60, 19);
			this.optAll.TabIndex = 0;
			this.optAll.TabStop = true;
			this.optAll.Text = "Tất cả";
			this.optAll.UseVisualStyleBackColor = true;
			this.tabPageThongTinDaThanhToan.Controls.Add(this.grdThongTinDaThanhToan);
			this.tabPageThongTinDaThanhToan.Controls.Add(this.uiGroupBox7);
			this.tabPageThongTinDaThanhToan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageThongTinDaThanhToan.Name = "tabPageThongTinDaThanhToan";
			this.tabPageThongTinDaThanhToan.Size = new global::System.Drawing.Size(817, 512);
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
			this.grdThongTinDaThanhToan.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.AliceBlue;
			this.grdThongTinDaThanhToan.Size = new global::System.Drawing.Size(817, 475);
			this.grdThongTinDaThanhToan.TabIndex = 116;
			this.grdThongTinDaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinDaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinDaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinDaThanhToan.UseGroupRowSelector = true;
			this.grdThongTinDaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox7.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.uiGroupBox7.Controls.Add(this.cmdInPhieuChi);
			this.uiGroupBox7.Controls.Add(this.cmdLayThongTinDaThanhToan);
			this.uiGroupBox7.Controls.Add(this.cmdTraLaiTien);
			this.uiGroupBox7.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox7.Location = new global::System.Drawing.Point(0, 475);
			this.uiGroupBox7.Name = "uiGroupBox7";
			this.uiGroupBox7.Size = new global::System.Drawing.Size(817, 37);
			this.uiGroupBox7.TabIndex = 115;
			this.cmdInPhieuChi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuChi.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInPhieuChi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuChi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuChi.Image");
			this.cmdInPhieuChi.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuChi.Location = new global::System.Drawing.Point(705, 5);
			this.cmdInPhieuChi.Name = "cmdInPhieuChi";
			this.cmdInPhieuChi.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInPhieuChi.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInPhieuChi.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInPhieuChi.TabIndex = 25;
			this.cmdInPhieuChi.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInPhieuChi, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInPhieuChi.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdLayThongTinDaThanhToan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdLayThongTinDaThanhToan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLayThongTinDaThanhToan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLayThongTinDaThanhToan.Image");
			this.cmdLayThongTinDaThanhToan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLayThongTinDaThanhToan.Location = new global::System.Drawing.Point(4, 5);
			this.cmdLayThongTinDaThanhToan.Name = "cmdLayThongTinDaThanhToan";
			this.cmdLayThongTinDaThanhToan.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLayThongTinDaThanhToan.Office2007CustomColor = global::System.Drawing.Color.LightGreen;
			this.cmdLayThongTinDaThanhToan.Size = new global::System.Drawing.Size(107, 27);
			this.cmdLayThongTinDaThanhToan.TabIndex = 24;
			this.cmdLayThongTinDaThanhToan.Text = "Refresh";
			this.cmdLayThongTinDaThanhToan.Visible = false;
			this.cmdLayThongTinDaThanhToan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdTraLaiTien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTraLaiTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTraLaiTien.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTraLaiTien.Image");
			this.cmdTraLaiTien.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTraLaiTien.Location = new global::System.Drawing.Point(592, 5);
			this.cmdTraLaiTien.Name = "cmdTraLaiTien";
			this.cmdTraLaiTien.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdTraLaiTien.Size = new global::System.Drawing.Size(107, 27);
			this.cmdTraLaiTien.TabIndex = 23;
			this.cmdTraLaiTien.Text = "Trả lại tiền";
			this.cmdTraLaiTien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.uiTabPage1.Controls.Add(this.ucTamung1);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(817, 512);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Tạm ứng";
			this.ucTamung1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.ucTamung1.Location = new global::System.Drawing.Point(0, 0);
			this.ucTamung1.Name = "ucTamung1";
			this.ucTamung1.Size = new global::System.Drawing.Size(817, 512);
			this.ucTamung1.TabIndex = 0;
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
			this.TabpageCauhinh.Size = new global::System.Drawing.Size(817, 512);
			this.TabpageCauhinh.TabStop = true;
			this.TabpageCauhinh.Text = "Cấu hình";
			this.cmdPrintProperties.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintProperties.Image");
			this.cmdPrintProperties.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrintProperties.Location = new global::System.Drawing.Point(382, 297);
			this.cmdPrintProperties.Name = "cmdPrintProperties";
			this.cmdPrintProperties.Size = new global::System.Drawing.Size(113, 27);
			this.cmdPrintProperties.TabIndex = 388;
			this.cmdPrintProperties.Text = "Cấu hình in";
			this.cmdPrintProperties.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkPreviewHoadon.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewHoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewHoadon.Location = new global::System.Drawing.Point(301, 113);
			this.chkPreviewHoadon.Name = "chkPreviewHoadon";
			this.chkPreviewHoadon.Size = new global::System.Drawing.Size(174, 23);
			this.chkPreviewHoadon.TabIndex = 357;
			this.chkPreviewHoadon.Text = "Xem trước khi in hóa đơn?";
			this.chkPreviewHoadon.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkPreviewInBienlai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInBienlai.Location = new global::System.Drawing.Point(481, 113);
			this.chkPreviewInBienlai.Name = "chkPreviewInBienlai";
			this.chkPreviewInBienlai.Size = new global::System.Drawing.Size(155, 23);
			this.chkPreviewInBienlai.TabIndex = 374;
			this.chkPreviewInBienlai.Text = "Xem trước khi in biên lai?";
			this.chkPreviewInBienlai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkHienthiDichvusaukhinhannutthanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Location = new global::System.Drawing.Point(118, 162);
			this.chkHienthiDichvusaukhinhannutthanhtoan.Name = "chkHienthiDichvusaukhinhannutthanhtoan";
			this.chkHienthiDichvusaukhinhannutthanhtoan.Size = new global::System.Drawing.Size(489, 23);
			this.chkHienthiDichvusaukhinhannutthanhtoan.TabIndex = 373;
			this.chkHienthiDichvusaukhinhannutthanhtoan.Text = "Hiển thị danh sách các dịch vụ vừa được thanh toán?";
			this.toolTip1.SetToolTip(this.chkHienthiDichvusaukhinhannutthanhtoan, "Chọn mục này nếu muốn sau khi nhấn nút thanh toán, hệ thống sẽ hiển thị danh sách các dịch vụ vừa được thanh toán");
			this.chkHienthiDichvusaukhinhannutthanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdSaveforNext.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveforNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveforNext.Image");
			this.cmdSaveforNext.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveforNext.Location = new global::System.Drawing.Point(120, 297);
			this.cmdSaveforNext.Name = "cmdSaveforNext";
			this.cmdSaveforNext.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSaveforNext.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSaveforNext.Size = new global::System.Drawing.Size(113, 27);
			this.cmdSaveforNext.TabIndex = 372;
			this.cmdSaveforNext.Text = "Lưu";
			this.cmdSaveforNext.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkPreviewInphoiBHYT.BackColor = global::System.Drawing.Color.Transparent;
			this.chkPreviewInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPreviewInphoiBHYT.Location = new global::System.Drawing.Point(120, 113);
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
			this.vbLine4.Location = new global::System.Drawing.Point(0, 240);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(813, 21);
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
			this.chkTudonginhoadonsauthanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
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
			this.chkHoixacnhanthanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkHoixacnhanhuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkHoixacnhanhuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHoixacnhanhuythanhtoan.Location = new global::System.Drawing.Point(383, 268);
			this.chkHoixacnhanhuythanhtoan.Name = "chkHoixacnhanhuythanhtoan";
			this.chkHoixacnhanhuythanhtoan.Size = new global::System.Drawing.Size(245, 23);
			this.chkHoixacnhanhuythanhtoan.TabIndex = 350;
			this.chkHoixacnhanhuythanhtoan.Text = "Hỏi xác nhận trước khi hủy thanh toán?";
			this.toolTip1.SetToolTip(this.chkHoixacnhanhuythanhtoan, "Nếu chọn mục này, hệ thống luôn hiển thị bước hỏi xác nhận khi bạn thực hiện tính năng hủy thanh toán");
			this.chkHoixacnhanhuythanhtoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkViewtruockhihuythanhtoan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkViewtruockhihuythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkViewtruockhihuythanhtoan.Location = new global::System.Drawing.Point(118, 268);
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
			this.vbLine3.Location = new global::System.Drawing.Point(2, 139);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(813, 21);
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
			this.vbLine1.Size = new global::System.Drawing.Size(813, 21);
			this.vbLine1.TabIndex = 346;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Nhắn bệnh nhân";
			this.cmdLuuLai.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLuuLai.Location = new global::System.Drawing.Point(69, 448);
			this.cmdLuuLai.Name = "cmdLuuLai";
			this.cmdLuuLai.Size = new global::System.Drawing.Size(23, 23);
			this.cmdLuuLai.TabIndex = 344;
			this.cmdLuuLai.Text = "&Lưu lại";
			this.cmdLuuLai.Visible = false;
			this.chkChanBenhNhan.BackColor = global::System.Drawing.Color.Transparent;
			this.chkChanBenhNhan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChanBenhNhan.Location = new global::System.Drawing.Point(17, 450);
			this.chkChanBenhNhan.Name = "chkChanBenhNhan";
			this.chkChanBenhNhan.Size = new global::System.Drawing.Size(41, 23);
			this.chkChanBenhNhan.TabIndex = 343;
			this.chkChanBenhNhan.Text = "&Khóa bệnh nhân lại";
			this.chkChanBenhNhan.Visible = false;
			this.lblwarningMsg.AutoSize = true;
			this.lblwarningMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblwarningMsg.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblwarningMsg.Location = new global::System.Drawing.Point(108, 52);
			this.lblwarningMsg.Name = "lblwarningMsg";
			this.lblwarningMsg.Size = new global::System.Drawing.Size(0, 13);
			this.lblwarningMsg.TabIndex = 339;
			this.cmdxoa.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdxoa.Location = new global::System.Drawing.Point(710, 26);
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
			this.cmdsave.Location = new global::System.Drawing.Point(629, 26);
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
			this.txtCanhbao.Size = new global::System.Drawing.Size(503, 23);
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
			this.vbLine2.Size = new global::System.Drawing.Size(813, 21);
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
			base.ClientSize = new global::System.Drawing.Size(1184, 682);
			this.ContextMenuStrip = this.ctxupdate;
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_THANHTOAN_NOITRU";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thanh toán khám chữa bệnh ngoại trú";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel1.ResumeLayout(false);
			this.pnlThongtinBN.ResumeLayout(false);
			this.pnlThongtinBN.PerformLayout();
			this.ctxUpdatePrice.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.pnlTimkiem.ResumeLayout(false);
			this.pnlTimkiem.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabThongTinThanhToan).EndInit();
			this.tabThongTinThanhToan.ResumeLayout(false);
			this.tabPagePayment.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPayment).EndInit();
			this.ctxBienlai.ResumeLayout(false);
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
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.tabPageThongTinDaThanhToan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinDaThanhToan).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).EndInit();
			this.uiGroupBox7.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.TabpageCauhinh.ResumeLayout(false);
			this.TabpageCauhinh.PerformLayout();
			this.ctxupdate.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040031A4 RID: 12708
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040031A5 RID: 12709
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040031A6 RID: 12710
		internal global::System.Windows.Forms.Label label32;

		// Token: 0x040031A7 RID: 12711
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040031A8 RID: 12712
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040031A9 RID: 12713
		private global::System.Windows.Forms.CheckBox chkCreateDate;

		// Token: 0x040031AA RID: 12714
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040031AB RID: 12715
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x040031AC RID: 12716
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x040031AD RID: 12717
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040031AE RID: 12718
		public global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x040031AF RID: 12719
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType_ID;

		// Token: 0x040031B0 RID: 12720
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhNhan;

		// Token: 0x040031B1 RID: 12721
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x040031B2 RID: 12722
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040031B3 RID: 12723
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040031B4 RID: 12724
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x040031B5 RID: 12725
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040031B6 RID: 12726
		private global::System.Windows.Forms.Panel pnlTimkiem;

		// Token: 0x040031B7 RID: 12727
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040031B8 RID: 12728
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;

		// Token: 0x040031B9 RID: 12729
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040031BA RID: 12730
		private global::Janus.Windows.UI.Tab.UITab tabThongTinCanThanhToan;

		// Token: 0x040031BB RID: 12731
		private global::Janus.Windows.UI.Tab.UITabPage tabpageThongTinThanhToan;

		// Token: 0x040031BC RID: 12732
		private global::Janus.Windows.EditControls.UIGroupBox grpChucNangThanhToan;

		// Token: 0x040031BD RID: 12733
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x040031BE RID: 12734
		private global::Janus.Windows.EditControls.UIButton cmdHuyThanhToan;

		// Token: 0x040031BF RID: 12735
		private global::Janus.Windows.EditControls.UIButton cmdInphoiBHYT;

		// Token: 0x040031C0 RID: 12736
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinChiTietThanhToan;

		// Token: 0x040031C1 RID: 12737
		private global::Janus.Windows.UI.Tab.UITabPage tabPageThongTinDaThanhToan;

		// Token: 0x040031C2 RID: 12738
		private global::Janus.Windows.GridEX.GridEX grdThongTinDaThanhToan;

		// Token: 0x040031C3 RID: 12739
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox7;

		// Token: 0x040031C4 RID: 12740
		private global::Janus.Windows.UI.Tab.UITabPage TabpageCauhinh;

		// Token: 0x040031C5 RID: 12741
		private global::System.Windows.Forms.Label lblwarningMsg;

		// Token: 0x040031C6 RID: 12742
		private global::System.Windows.Forms.ComboBox cbomayinphoiBHYT;

		// Token: 0x040031C7 RID: 12743
		private global::System.Windows.Forms.Label label49;

		// Token: 0x040031C8 RID: 12744
		private global::Janus.Windows.EditControls.UIButton cmdLuuLai;

		// Token: 0x040031C9 RID: 12745
		private global::Janus.Windows.EditControls.UICheckBox chkChanBenhNhan;

		// Token: 0x040031CA RID: 12746
		private global::System.Windows.Forms.Button cmdxoa;

		// Token: 0x040031CB RID: 12747
		private global::System.Windows.Forms.Button cmdsave;

		// Token: 0x040031CC RID: 12748
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCanhbao;

		// Token: 0x040031CD RID: 12749
		private global::System.Windows.Forms.Label label48;

		// Token: 0x040031CE RID: 12750
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040031CF RID: 12751
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuTuc;

		// Token: 0x040031D0 RID: 12752
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040031D1 RID: 12753
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNPhaiTra;

		// Token: 0x040031D2 RID: 12754
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040031D3 RID: 12755
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHCT;

		// Token: 0x040031D4 RID: 12756
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040031D5 RID: 12757
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNCT;

		// Token: 0x040031D6 RID: 12758
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040031D7 RID: 12759
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhuThu;

		// Token: 0x040031D8 RID: 12760
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040031D9 RID: 12761
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoTienCanNop;

		// Token: 0x040031DA RID: 12762
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongChiPhi;

		// Token: 0x040031DB RID: 12763
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040031DC RID: 12764
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHChiTra;

		// Token: 0x040031DD RID: 12765
		private global::System.Windows.Forms.Panel pnlThongtintien;

		// Token: 0x040031DE RID: 12766
		private global::Janus.Windows.EditControls.UIButton cmdThanhToan;

		// Token: 0x040031DF RID: 12767
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040031E0 RID: 12768
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040031E1 RID: 12769
		private global::Janus.Windows.UI.Tab.UITab uiTabHoadon_chiphi;

		// Token: 0x040031E2 RID: 12770
		private global::Janus.Windows.UI.Tab.UITabPage tabpageKCB;

		// Token: 0x040031E3 RID: 12771
		private global::Janus.Windows.UI.Tab.UITabPage tabpageHoaDon;

		// Token: 0x040031E4 RID: 12772
		private global::Janus.Windows.GridEX.GridEX grdHoaDonCapPhat;

		// Token: 0x040031E5 RID: 12773
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x040031E6 RID: 12774
		private global::Janus.Windows.EditControls.UIButton cmdChuyenDT;

		// Token: 0x040031E7 RID: 12775
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040031E8 RID: 12776
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsotiendathu;

		// Token: 0x040031E9 RID: 12777
		private global::Janus.Windows.UI.Tab.UITab tabThongTinThanhToan;

		// Token: 0x040031EA RID: 12778
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePayment;

		// Token: 0x040031EB RID: 12779
		private global::Janus.Windows.GridEX.GridEX grdPayment;

		// Token: 0x040031EC RID: 12780
		private global::Janus.Windows.UI.Tab.UITabPage tabPagePhieuChi;

		// Token: 0x040031ED RID: 12781
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x040031EE RID: 12782
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x040031EF RID: 12783
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x040031F0 RID: 12784
		private global::Janus.Windows.EditControls.UICheckBox chkViewtruockhihuythanhtoan;

		// Token: 0x040031F1 RID: 12785
		private global::System.Windows.Forms.ComboBox cbomayinhoadon;

		// Token: 0x040031F2 RID: 12786
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040031F3 RID: 12787
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanthanhtoan;

		// Token: 0x040031F4 RID: 12788
		private global::Janus.Windows.EditControls.UICheckBox chkHoixacnhanhuythanhtoan;

		// Token: 0x040031F5 RID: 12789
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x040031F6 RID: 12790
		private global::Janus.Windows.EditControls.UICheckBox chkTudonginhoadonsauthanhtoan;

		// Token: 0x040031F7 RID: 12791
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewHoadon;

		// Token: 0x040031F8 RID: 12792
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInphoiBHYT;

		// Token: 0x040031F9 RID: 12793
		private global::Janus.Windows.EditControls.UIButton cmdSaveforNext;

		// Token: 0x040031FA RID: 12794
		private global::Janus.Windows.EditControls.UICheckBox chkHienthiDichvusaukhinhannutthanhtoan;

		// Token: 0x040031FB RID: 12795
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x040031FC RID: 12796
		private global::Janus.Windows.EditControls.UIButton cmdInBienlaiTonghop;

		// Token: 0x040031FD RID: 12797
		private global::Janus.Windows.EditControls.UIGroupBox gpThongTinHoaDon;

		// Token: 0x040031FE RID: 12798
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040031FF RID: 12799
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieCuoi;

		// Token: 0x04003200 RID: 12800
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieDau;

		// Token: 0x04003201 RID: 12801
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerie;

		// Token: 0x04003202 RID: 12802
		private global::System.Windows.Forms.Label label44;

		// Token: 0x04003203 RID: 12803
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuyen;

		// Token: 0x04003204 RID: 12804
		private global::System.Windows.Forms.Label label43;

		// Token: 0x04003205 RID: 12805
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKiHieu;

		// Token: 0x04003206 RID: 12806
		private global::System.Windows.Forms.Label label42;

		// Token: 0x04003207 RID: 12807
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauHD;

		// Token: 0x04003208 RID: 12808
		private global::System.Windows.Forms.Label label41;

		// Token: 0x04003209 RID: 12809
		private global::Janus.Windows.EditControls.UICheckBox chkPreviewInBienlai;

		// Token: 0x0400320A RID: 12810
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x0400320B RID: 12811
		private global::Janus.Windows.EditControls.UIButton cmdInphieuDCT;

		// Token: 0x0400320C RID: 12812
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienDCT;

		// Token: 0x0400320D RID: 12813
		private global::System.Windows.Forms.Label label37;

		// Token: 0x0400320E RID: 12814
		private global::System.Windows.Forms.ContextMenuStrip ctxUpdatePrice;

		// Token: 0x0400320F RID: 12815
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdatePrice;

		// Token: 0x04003210 RID: 12816
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04003211 RID: 12817
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienChietkhau;

		// Token: 0x04003212 RID: 12818
		private global::System.Windows.Forms.CheckBox chkChietkhauthem;

		// Token: 0x04003213 RID: 12819
		private global::System.Windows.Forms.ContextMenuStrip ctxHuyChietkhau;

		// Token: 0x04003214 RID: 12820
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyChietkhau;

		// Token: 0x04003215 RID: 12821
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04003216 RID: 12822
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDachietkhau;

		// Token: 0x04003217 RID: 12823
		private global::Janus.Windows.EditControls.UIButton cmdPrintProperties;

		// Token: 0x04003218 RID: 12824
		private global::Janus.Windows.GridEX.GridEX grdDSKCB;

		// Token: 0x04003219 RID: 12825
		private global::System.Windows.Forms.Panel pnlSeri;

		// Token: 0x0400321A RID: 12826
		private global::System.Windows.Forms.CheckBox chkLayHoadon;

		// Token: 0x0400321B RID: 12827
		private global::System.Windows.Forms.Label label18;

		// Token: 0x0400321C RID: 12828
		private global::Janus.Windows.EditControls.UIComboBox uiComboBox1;

		// Token: 0x0400321D RID: 12829
		private global::System.Windows.Forms.Label label39;

		// Token: 0x0400321E RID: 12830
		private global::Janus.Windows.EditControls.UIButton cmdKhaibaoHoadondo;

		// Token: 0x0400321F RID: 12831
		private global::Janus.Windows.GridEX.GridEX grdThongTinChuaThanhToan;

		// Token: 0x04003220 RID: 12832
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04003221 RID: 12833
		private global::System.Windows.Forms.RadioButton optNgoaitru;

		// Token: 0x04003222 RID: 12834
		private global::System.Windows.Forms.RadioButton optNoitru;

		// Token: 0x04003223 RID: 12835
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x04003224 RID: 12836
		private global::System.Windows.Forms.RadioButton optAll;

		// Token: 0x04003225 RID: 12837
		private global::Janus.Windows.EditControls.UIButton cmdHoanung;

		// Token: 0x04003226 RID: 12838
		private global::System.Windows.Forms.Panel pnlThongtinBN;

		// Token: 0x04003227 RID: 12839
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtICD;

		// Token: 0x04003228 RID: 12840
		private global::Janus.Windows.EditControls.UIButton cmdSaveICD;

		// Token: 0x04003229 RID: 12841
		private global::System.Windows.Forms.Label label16;

		// Token: 0x0400322A RID: 12842
		private global::Janus.Windows.EditControls.UIButton cmdLaylaiThongTin;

		// Token: 0x0400322B RID: 12843
		private global::Janus.Windows.EditControls.UIButton cmdCapnhatngayBHYT;

		// Token: 0x0400322C RID: 12844
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDTTT;

		// Token: 0x0400322D RID: 12845
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x0400322E RID: 12846
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBHYTFfromDate;

		// Token: 0x0400322F RID: 12847
		private global::Janus.Windows.GridEX.EditControls.EditBox txtYear_Of_Birth;

		// Token: 0x04003230 RID: 12848
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBHYTToDate;

		// Token: 0x04003231 RID: 12849
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04003232 RID: 12850
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04003233 RID: 12851
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04003234 RID: 12852
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04003235 RID: 12853
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04003236 RID: 12854
		private global::Janus.Windows.GridEX.EditControls.EditBox txtICD1;

		// Token: 0x04003237 RID: 12855
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHYT;

		// Token: 0x04003238 RID: 12856
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04003239 RID: 12857
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x0400323A RID: 12858
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x0400323B RID: 12859
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Code;

		// Token: 0x0400323C RID: 12860
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x0400323D RID: 12861
		private global::System.Windows.Forms.Label lblBHYT;

		// Token: 0x0400323E RID: 12862
		private global::System.Windows.Forms.Label label30;

		// Token: 0x0400323F RID: 12863
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04003240 RID: 12864
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04003241 RID: 12865
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04003242 RID: 12866
		private global::Janus.Windows.EditControls.UIButton cmdCalculator;

		// Token: 0x04003243 RID: 12867
		private global::Janus.Windows.GridEX.GridEX grdPhieuChi;

		// Token: 0x04003244 RID: 12868
		private global::System.Windows.Forms.ContextMenuStrip ctxBienlai;

		// Token: 0x04003245 RID: 12869
		private global::System.Windows.Forms.ToolStripMenuItem mnuSuaSoBienLai;

		// Token: 0x04003246 RID: 12870
		private global::System.Windows.Forms.ToolStripMenuItem mnuInLaiBienLai;

		// Token: 0x04003247 RID: 12871
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyHoaDon;

		// Token: 0x04003248 RID: 12872
		private global::System.Windows.Forms.ToolStripSeparator serperator1;

		// Token: 0x04003249 RID: 12873
		private global::System.Windows.Forms.ToolStripMenuItem mnuLayhoadondo;

		// Token: 0x0400324A RID: 12874
		private global::System.Windows.Forms.ToolStripSeparator serperator2;

		// Token: 0x0400324B RID: 12875
		private global::System.Windows.Forms.ToolStripMenuItem mnuCapnhatPTTT;

		// Token: 0x0400324C RID: 12876
		private global::System.Windows.Forms.Label label23;

		// Token: 0x0400324D RID: 12877
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtPttt;

		// Token: 0x0400324E RID: 12878
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuChi;

		// Token: 0x0400324F RID: 12879
		private global::Janus.Windows.EditControls.UIButton cmdLayThongTinDaThanhToan;

		// Token: 0x04003250 RID: 12880
		private global::Janus.Windows.EditControls.UIButton cmdTraLaiTien;

		// Token: 0x04003251 RID: 12881
		private global::System.Windows.Forms.LinkLabel linkLabel1;

		// Token: 0x04003252 RID: 12882
		private global::System.Windows.Forms.Label lblThuathieu;

		// Token: 0x04003253 RID: 12883
		private global::Janus.Windows.GridEX.EditControls.EditBox txtThuathieu;

		// Token: 0x04003254 RID: 12884
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04003255 RID: 12885
		private global::VNS.HIS.UCs.Noitru.ucTamung ucTamung1;

		// Token: 0x04003256 RID: 12886
		private global::System.Windows.Forms.Panel pnlBHYT;

		// Token: 0x04003257 RID: 12887
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04003258 RID: 12888
		private global::Janus.Windows.EditControls.UIButton uiButton2;

		// Token: 0x04003259 RID: 12889
		private global::Janus.Windows.EditControls.UIButton cmdTongHopRaVien;

		// Token: 0x0400325A RID: 12890
		private global::System.Windows.Forms.ContextMenuStrip ctxupdate;

		// Token: 0x0400325B RID: 12891
		private global::System.Windows.Forms.ToolStripMenuItem cmdupdatethongtinngay;

		// Token: 0x0400325C RID: 12892
		private global::System.Windows.Forms.Panel pnlSuangayinphoi;

		// Token: 0x0400325D RID: 12893
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhoi;

		// Token: 0x0400325E RID: 12894
		private global::System.Windows.Forms.Label label17;

		// Token: 0x0400325F RID: 12895
		private global::Janus.Windows.EditControls.UIButton cmdHuyInPhoiBHYT;

		// Token: 0x04003260 RID: 12896
		private global::Janus.Windows.EditControls.UIButton cmdCapnhatngayinphoiBHYT;
	}
}
