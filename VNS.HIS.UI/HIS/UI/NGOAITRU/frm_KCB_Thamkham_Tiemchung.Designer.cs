namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000CB RID: 203
	public partial class frm_KCB_Thamkham_Tiemchung : global::VNS.Libs.BaseForm
	{
		// Token: 0x0600125E RID: 4702 RVA: 0x002396B0 File Offset: 0x002378B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x002396E8 File Offset: 0x002378E8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_KCB_Thamkham_Tiemchung));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem7 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.grpSearch = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtTenBN = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.cboPhongKhamNgoaiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.label42 = new global::System.Windows.Forms.Label();
			this.label22 = new global::System.Windows.Forms.Label();
			this.cmdClear = new global::System.Windows.Forms.LinkLabel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtSoKham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.radChuaKham = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDaKham = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label14 = new global::System.Windows.Forms.Label();
			this.ctxDelCLS = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDeleteCLS = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuShowResult = new global::System.Windows.Forms.ToolStripMenuItem();
			this.ctxDelDrug = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelDrug = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintPres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDeletePres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdatePres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCreateNewPres = new global::Janus.Windows.EditControls.UIButton();
			this.lblSOkham = new global::System.Windows.Forms.Label();
			this.cmdUnlock = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyenPhong = new global::Janus.Windows.EditControls.UIButton();
			this.label18 = new global::System.Windows.Forms.Label();
			this.cmdInphieuVT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXoaphieuVT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSuaphieuVT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemphieuVT = new global::Janus.Windows.EditControls.UIButton();
			this.label41 = new global::System.Windows.Forms.Label();
			this.cmdThamkhamConfig = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLuuChandoan = new global::Janus.Windows.EditControls.UIButton();
			this.chkKPL3 = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdLapphieuhenTC = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNewPatient = new global::Janus.Windows.EditControls.UIButton();
			this.txtChieucao = new global::MaskedTextBox.MaskedTextBox();
			this.txtCannang = new global::MaskedTextBox.MaskedTextBox();
			this.txtibm = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNhietDo = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.pnlPatientInfor = new global::System.Windows.Forms.Panel();
			this.label40 = new global::System.Windows.Forms.Label();
			this.label34 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpNgayhethanBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label30 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtReg_ID = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBHTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtPhongkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenDvuKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label48 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.tabDiagInfo = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPageChanDoan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlKetluan = new global::System.Windows.Forms.Panel();
			this.dtpHennhaclai = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpNgaysudung = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkNgaytiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtLydotiem = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label9 = new global::System.Windows.Forms.Label();
			this.chkMuithu = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdKETTHUC = new global::Janus.Windows.EditControls.UIButton();
			this.txtNguoitiem = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtMuithu = new global::System.Windows.Forms.TextBox();
			this.chkHennhaclai = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdChuatiem = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDatiem = new global::Janus.Windows.EditControls.UIButton();
			this.chkPhanungVacxin = new global::Janus.Windows.EditControls.UICheckBox();
			this.pnlPhanungsautiem = new global::System.Windows.Forms.Panel();
			this.chkDaThucHien = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtHuongdieutri = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtKQ = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblKetluan = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtKet_Luan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtPhanungSautiem = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtVacxin = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.grbThongTinNhapVien = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdTimKiemKhoaNoiTru = new global::System.Windows.Forms.Button();
			this.txtIdKhoaNoiTru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKhoaNoiTru = new global::System.Windows.Forms.TextBox();
			this.label29 = new global::System.Windows.Forms.Label();
			this.dtNgayNhapVien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtPatientDept_ID = new global::System.Windows.Forms.TextBox();
			this.pnlother = new global::System.Windows.Forms.Panel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label50 = new global::System.Windows.Forms.Label();
			this.label32 = new global::System.Windows.Forms.Label();
			this.label37 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtChongchidinhkhac = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkKPL_Daochon = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKL_Daochon = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKL_All = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL_All = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL8 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL7 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKL3 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL6 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKL2 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL5 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKL1 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL4 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL2 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL1 = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtChanDoanKemTheo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.tabPageChidinhThuoc = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnltabkedon = new global::System.Windows.Forms.Panel();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.pnlDonthuoc = new global::System.Windows.Forms.Panel();
			this.cmdInbangke_1 = new global::Janus.Windows.EditControls.UIButton();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdVTTH = new global::Janus.Windows.GridEX.GridEX();
			this.pnlVTTH = new global::System.Windows.Forms.Panel();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cboLaserPrinters = new global::System.Windows.Forms.ComboBox();
			this.cboPrintPreviewDonthuoc = new global::Janus.Windows.EditControls.UIComboBox();
			this.cboA4Donthuoc = new global::Janus.Windows.EditControls.UIComboBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.vbLine5 = new global::VNS.UCs.VBLine();
			this.grpFunction = new global::System.Windows.Forms.GroupBox();
			this.cmdKecongtiem = new global::Janus.Windows.EditControls.UIButton();
			this.cmdBenhAnNgoaiTru = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInbangke = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyenVien = new global::Janus.Windows.EditControls.UIButton();
			this.pnlThongtinBNKCB = new global::System.Windows.Forms.Panel();
			this.dtpCreatedDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtNguoiTiepNhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDepartment_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtHanTheBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txt_idchidinhphongkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtExam_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine4 = new global::VNS.UCs.VBLine();
			this.uiTabPage5 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.ctxDelVTTH = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelVTTH = new global::System.Windows.Forms.ToolStripMenuItem();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.chkKPL9 = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkKPL10 = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblketqua = new global::System.Windows.Forms.Label();
			this.txtketquahbsag = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkKPL11 = new global::Janus.Windows.EditControls.UICheckBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtlydosangloc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			((global::System.ComponentModel.ISupportInitialize)this.grpSearch).BeginInit();
			this.grpSearch.SuspendLayout();
			this.ctxDelCLS.SuspendLayout();
			this.ctxDelDrug.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.pnlPatientInfor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.panel4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabDiagInfo).BeginInit();
			this.tabDiagInfo.SuspendLayout();
			this.tabPageChanDoan.SuspendLayout();
			this.pnlKetluan.SuspendLayout();
			this.pnlPhanungsautiem.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grbThongTinNhapVien).BeginInit();
			this.grbThongTinNhapVien.SuspendLayout();
			this.pnlother.SuspendLayout();
			this.panel1.SuspendLayout();
			this.tabPageChidinhThuoc.SuspendLayout();
			this.pnltabkedon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			this.pnlDonthuoc.SuspendLayout();
			this.uiTabPage2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH).BeginInit();
			this.pnlVTTH.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.grpFunction.SuspendLayout();
			this.pnlThongtinBNKCB.SuspendLayout();
			this.ctxDelVTTH.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 618);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "F1: Khám và kết luận";
			uistatusBarPanel.Width = 129;
			uistatusBarPanel2.Alignment = global::System.Windows.Forms.HorizontalAlignment.Center;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "F3: kê đơn thuốc";
			uistatusBarPanel2.Width = 105;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+S: Lưu và kết thúc khám";
			uistatusBarPanel3.Width = 169;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1264, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.TabStop = false;
			this.grpSearch.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpSearch.Controls.Add(this.txtTenBN);
			this.grpSearch.Controls.Add(this.cboPhongKhamNgoaiTru);
			this.grpSearch.Controls.Add(this.label42);
			this.grpSearch.Controls.Add(this.label22);
			this.grpSearch.Controls.Add(this.cmdClear);
			this.grpSearch.Controls.Add(this.label1);
			this.grpSearch.Controls.Add(this.txtSoKham);
			this.grpSearch.Controls.Add(this.radChuaKham);
			this.grpSearch.Controls.Add(this.radDaKham);
			this.grpSearch.Controls.Add(this.label3);
			this.grpSearch.Controls.Add(this.cmdSearch);
			this.grpSearch.Controls.Add(this.chkByDate);
			this.grpSearch.Controls.Add(this.dtToDate);
			this.grpSearch.Controls.Add(this.dtFromDate);
			this.grpSearch.Controls.Add(this.label14);
			this.grpSearch.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpSearch.Location = new global::System.Drawing.Point(0, 0);
			this.grpSearch.Name = "grpSearch";
			this.grpSearch.Size = new global::System.Drawing.Size(402, 145);
			this.grpSearch.TabIndex = 0;
			this.grpSearch.Text = "Tìm kiếm nâng cao";
			this.grpSearch.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtTenBN.BackColor = global::System.Drawing.Color.White;
			this.txtTenBN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBN.Location = new global::System.Drawing.Point(92, 97);
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.Numeric = true;
			this.txtTenBN.Size = new global::System.Drawing.Size(187, 21);
			this.txtTenBN.TabIndex = 83;
			this.txtTenBN.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtTenBN, "Có thể gõ số thứ tự khám ghi trên phiếu và nhấn Enter để tìm kiếm(phím tắt F4)");
			this.txtTenBN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cboPhongKhamNgoaiTru.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboPhongKhamNgoaiTru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Nữ";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nam";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Khác";
			uicomboBoxItem3.Value = 2;
			this.cboPhongKhamNgoaiTru.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboPhongKhamNgoaiTru.Location = new global::System.Drawing.Point(92, 45);
			this.cboPhongKhamNgoaiTru.Name = "cboPhongKhamNgoaiTru";
			this.cboPhongKhamNgoaiTru.Size = new global::System.Drawing.Size(302, 21);
			this.cboPhongKhamNgoaiTru.TabIndex = 82;
			this.cboPhongKhamNgoaiTru.TabStop = false;
			this.cboPhongKhamNgoaiTru.Text = "Chọn phòng khám";
			this.cboPhongKhamNgoaiTru.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label42.Location = new global::System.Drawing.Point(5, 118);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(86, 23);
			this.label42.TabIndex = 79;
			this.label42.Text = "Trạng thái:";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label22.Location = new global::System.Drawing.Point(5, 46);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(86, 23);
			this.label22.TabIndex = 78;
			this.label22.Text = "Phòng khám:";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdClear.Location = new global::System.Drawing.Point(7, 122);
			this.cmdClear.Name = "cmdClear";
			this.cmdClear.Size = new global::System.Drawing.Size(10, 15);
			this.cmdClear.TabIndex = 9;
			this.cmdClear.TabStop = true;
			this.cmdClear.Text = "&Làm sạch";
			this.cmdClear.Visible = false;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(5, 72);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(86, 23);
			this.label1.TabIndex = 73;
			this.label1.Text = "Số khám:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoKham.BackColor = global::System.Drawing.Color.White;
			this.txtSoKham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtSoKham.Location = new global::System.Drawing.Point(92, 73);
			this.txtSoKham.Name = "txtSoKham";
			this.txtSoKham.Numeric = true;
			this.txtSoKham.Size = new global::System.Drawing.Size(187, 21);
			this.txtSoKham.TabIndex = 4;
			this.txtSoKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtSoKham, "Có thể gõ số thứ tự khám ghi trên phiếu và nhấn Enter để tìm kiếm(phím tắt F4)");
			this.txtSoKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.radChuaKham.Checked = true;
			this.radChuaKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radChuaKham.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.radChuaKham.Location = new global::System.Drawing.Point(92, 119);
			this.radChuaKham.Name = "radChuaKham";
			this.radChuaKham.Size = new global::System.Drawing.Size(99, 23);
			this.radChuaKham.TabIndex = 7;
			this.radChuaKham.TabStop = true;
			this.radChuaKham.Text = "Chưa khám";
			this.radChuaKham.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDaKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radDaKham.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.radDaKham.Location = new global::System.Drawing.Point(194, 119);
			this.radDaKham.Name = "radDaKham";
			this.radDaKham.Size = new global::System.Drawing.Size(83, 23);
			this.radDaKham.TabIndex = 8;
			this.radDaKham.Text = "Đã khám";
			this.radDaKham.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(24, 96);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(67, 23);
			this.label3.TabIndex = 69;
			this.label3.Text = "Họ và tên:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(285, 72);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(110, 65);
			this.cmdSearch.TabIndex = 6;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Nhấn Ctrl+F thực hiện tìm thông tin bệnh nhân");
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkByDate.Location = new global::System.Drawing.Point(20, 19);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(71, 23);
			this.chkByDate.TabIndex = 0;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.SetToolTip(this.chkByDate, "Nếu bỏ chọn ngày hệ thống tự động tìm dữ liệu trong vòng 1 tuần tính từ ngày hiện tại về trước đó");
			this.chkByDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtToDate.Location = new global::System.Drawing.Point(285, 19);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(110, 21);
			this.dtToDate.TabIndex = 2;
			this.dtToDate.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtFromDate.Location = new global::System.Drawing.Point(92, 19);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(114, 21);
			this.dtFromDate.TabIndex = 1;
			this.dtFromDate.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label14.Location = new global::System.Drawing.Point(212, 22);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(75, 15);
			this.label14.TabIndex = 74;
			this.label14.Text = "đến ngày:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.ctxDelCLS.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDeleteCLS,
				this.toolStripMenuItem1,
				this.mnuShowResult
			});
			this.ctxDelCLS.Name = "ctxDelCLS";
			this.ctxDelCLS.Size = new global::System.Drawing.Size(224, 54);
			this.mnuDeleteCLS.Name = "mnuDeleteCLS";
			this.mnuDeleteCLS.Size = new global::System.Drawing.Size(223, 22);
			this.mnuDeleteCLS.Text = "Xóa chỉ định CLS đang chọn";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(220, 6);
			this.mnuShowResult.CheckOnClick = true;
			this.mnuShowResult.Name = "mnuShowResult";
			this.mnuShowResult.Size = new global::System.Drawing.Size(223, 22);
			this.mnuShowResult.Tag = "0";
			this.mnuShowResult.Text = "Xem kết quả CLS";
			this.ctxDelDrug.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelDrug
			});
			this.ctxDelDrug.Name = "ctxDelDrug";
			this.ctxDelDrug.Size = new global::System.Drawing.Size(189, 26);
			this.mnuDelDrug.Name = "mnuDelDrug";
			this.mnuDelDrug.Size = new global::System.Drawing.Size(188, 22);
			this.mnuDelDrug.Text = "Xóa thuốc đang chọn";
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(820, 11);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(41, 31);
			this.cmdCauHinh.TabIndex = 58;
			this.cmdCauHinh.TabStop = false;
			this.cmdCauHinh.Text = "QMS";
			this.toolTip1.SetToolTip(this.cmdCauHinh, "Cấu hình QMS tại phòng khám");
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(112, 45);
			this.txtPatient_Code.MaxLength = 8;
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.Size = new global::System.Drawing.Size(121, 24);
			this.txtPatient_Code.TabIndex = 12;
			this.txtPatient_Code.Text = "14023674";
			this.txtPatient_Code.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtPatient_Code, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(144, 12);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(129, 30);
			this.cmdSave.TabIndex = 53;
			this.cmdSave.Text = "Kết thúc khám";
			this.toolTip1.SetToolTip(this.cmdSave, "Nhấn vào đây để kết thúc khám cho Bệnh nhân(Phím tắt Ctrl+K)");
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrintPres.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintPres.Enabled = false;
			this.cmdPrintPres.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrintPres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintPres.Image");
			this.cmdPrintPres.ImageSize = new global::System.Drawing.Size(18, 18);
			this.cmdPrintPres.Location = new global::System.Drawing.Point(804, 3);
			this.cmdPrintPres.Name = "cmdPrintPres";
			this.cmdPrintPres.Size = new global::System.Drawing.Size(51, 25);
			this.cmdPrintPres.TabIndex = 3;
			this.cmdPrintPres.Text = "In";
			this.toolTip1.SetToolTip(this.cmdPrintPres, "Nhấn vào nts này để in đơn thuốc cho bệnh nhân");
			this.cmdPrintPres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdDeletePres.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDeletePres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDeletePres.Image");
			this.cmdDeletePres.Location = new global::System.Drawing.Point(175, 3);
			this.cmdDeletePres.Name = "cmdDeletePres";
			this.cmdDeletePres.Size = new global::System.Drawing.Size(79, 25);
			this.cmdDeletePres.TabIndex = 2;
			this.cmdDeletePres.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdDeletePres, "Nhấn vào nút này để xóa các thuốc đang chọn trên lưới");
			this.cmdDeletePres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdUpdatePres.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdatePres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePres.Image");
			this.cmdUpdatePres.Location = new global::System.Drawing.Point(90, 3);
			this.cmdUpdatePres.Name = "cmdUpdatePres";
			this.cmdUpdatePres.Size = new global::System.Drawing.Size(79, 25);
			this.cmdUpdatePres.TabIndex = 1;
			this.cmdUpdatePres.Text = "Sửa";
			this.toolTip1.SetToolTip(this.cmdUpdatePres, "Nhấn vào đây để sửa đơn thuốc");
			this.cmdUpdatePres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdCreateNewPres.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCreateNewPres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCreateNewPres.Image");
			this.cmdCreateNewPres.Location = new global::System.Drawing.Point(5, 3);
			this.cmdCreateNewPres.Name = "cmdCreateNewPres";
			this.cmdCreateNewPres.Size = new global::System.Drawing.Size(79, 25);
			this.cmdCreateNewPres.TabIndex = 0;
			this.cmdCreateNewPres.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdCreateNewPres, "Nhấn vào đây để thêm mới đơn thuốc");
			this.cmdCreateNewPres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.lblSOkham.BackColor = global::System.Drawing.Color.SteelBlue;
			this.lblSOkham.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblSOkham.ForeColor = global::System.Drawing.Color.White;
			this.lblSOkham.Location = new global::System.Drawing.Point(112, 7);
			this.lblSOkham.Name = "lblSOkham";
			this.lblSOkham.Size = new global::System.Drawing.Size(121, 36);
			this.lblSOkham.TabIndex = 1;
			this.lblSOkham.Text = "0";
			this.lblSOkham.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.toolTip1.SetToolTip(this.lblSOkham, "Số thứ tự chờ khám chữa bệnh của Bệnh nhân");
			this.cmdUnlock.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdUnlock.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUnlock.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUnlock.Image");
			this.cmdUnlock.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdUnlock.Location = new global::System.Drawing.Point(734, 11);
			this.cmdUnlock.Name = "cmdUnlock";
			this.cmdUnlock.Size = new global::System.Drawing.Size(41, 31);
			this.cmdUnlock.TabIndex = 56;
			this.cmdUnlock.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdUnlock, componentResourceManager.GetString("cmdUnlock.ToolTip"));
			this.cmdUnlock.Visible = false;
			this.cmdUnlock.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdChuyenPhong.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdChuyenPhong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyenPhong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenPhong.Image");
			this.cmdChuyenPhong.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdChuyenPhong.Location = new global::System.Drawing.Point(11, 12);
			this.cmdChuyenPhong.Name = "cmdChuyenPhong";
			this.cmdChuyenPhong.Size = new global::System.Drawing.Size(129, 30);
			this.cmdChuyenPhong.TabIndex = 55;
			this.cmdChuyenPhong.TabStop = false;
			this.cmdChuyenPhong.Text = "Chuyển phòng";
			this.toolTip1.SetToolTip(this.cmdChuyenPhong, "Nhấn vào đây để chuyển bệnh nhân sang phòng khám đang chọn");
			this.cmdChuyenPhong.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(20, 45);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(86, 21);
			this.label18.TabIndex = 9;
			this.label18.Text = "Mã lần khám:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label18, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.cmdInphieuVT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphieuVT.Enabled = false;
			this.cmdInphieuVT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphieuVT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieuVT.Image");
			this.cmdInphieuVT.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInphieuVT.Location = new global::System.Drawing.Point(518, 4);
			this.cmdInphieuVT.Name = "cmdInphieuVT";
			this.cmdInphieuVT.Size = new global::System.Drawing.Size(79, 25);
			this.cmdInphieuVT.TabIndex = 3;
			this.cmdInphieuVT.TabStop = false;
			this.cmdInphieuVT.Text = "In";
			this.toolTip1.SetToolTip(this.cmdInphieuVT, "Nhấn vào nút này để in đơn thuốc cho bệnh nhân");
			this.cmdXoaphieuVT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoaphieuVT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaphieuVT.Image");
			this.cmdXoaphieuVT.Location = new global::System.Drawing.Point(175, 4);
			this.cmdXoaphieuVT.Name = "cmdXoaphieuVT";
			this.cmdXoaphieuVT.Size = new global::System.Drawing.Size(79, 25);
			this.cmdXoaphieuVT.TabIndex = 2;
			this.cmdXoaphieuVT.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdXoaphieuVT, "Nhấn vào nút này để xóa các thuốc đang chọn trên lưới");
			this.cmdSuaphieuVT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSuaphieuVT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSuaphieuVT.Image");
			this.cmdSuaphieuVT.Location = new global::System.Drawing.Point(90, 4);
			this.cmdSuaphieuVT.Name = "cmdSuaphieuVT";
			this.cmdSuaphieuVT.Size = new global::System.Drawing.Size(79, 25);
			this.cmdSuaphieuVT.TabIndex = 1;
			this.cmdSuaphieuVT.Text = "Sửa";
			this.toolTip1.SetToolTip(this.cmdSuaphieuVT, "Nhấn vào đây để sửa đơn thuốc");
			this.cmdThemphieuVT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemphieuVT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemphieuVT.Image");
			this.cmdThemphieuVT.Location = new global::System.Drawing.Point(5, 4);
			this.cmdThemphieuVT.Name = "cmdThemphieuVT";
			this.cmdThemphieuVT.Size = new global::System.Drawing.Size(79, 25);
			this.cmdThemphieuVT.TabIndex = 0;
			this.cmdThemphieuVT.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdThemphieuVT, "Nhấn vào đây để thêm mới đơn thuốc");
			this.label41.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label41.Location = new global::System.Drawing.Point(10, 7);
			this.label41.Name = "label41";
			this.label41.Size = new global::System.Drawing.Size(96, 36);
			this.label41.TabIndex = 460;
			this.label41.Text = "Số thứ tự khám:";
			this.label41.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label41, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.cmdThamkhamConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThamkhamConfig.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdThamkhamConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThamkhamConfig.Image");
			this.cmdThamkhamConfig.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThamkhamConfig.Location = new global::System.Drawing.Point(777, 11);
			this.cmdThamkhamConfig.Name = "cmdThamkhamConfig";
			this.cmdThamkhamConfig.Size = new global::System.Drawing.Size(41, 31);
			this.cmdThamkhamConfig.TabIndex = 57;
			this.cmdThamkhamConfig.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdThamkhamConfig, "Cấu hình chức năng thăm khám");
			this.cmdThamkhamConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdLuuChandoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLuuChandoan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLuuChandoan.Image");
			this.cmdLuuChandoan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLuuChandoan.Location = new global::System.Drawing.Point(697, 251);
			this.cmdLuuChandoan.Name = "cmdLuuChandoan";
			this.cmdLuuChandoan.Size = new global::System.Drawing.Size(132, 29);
			this.cmdLuuChandoan.TabIndex = 51;
			this.cmdLuuChandoan.Text = "&Lưu thông tin";
			this.toolTip1.SetToolTip(this.cmdLuuChandoan, "Nhấn vào đây để lưu thông tin thăm khám(Phím tắt Ctrl+S)");
			this.cmdLuuChandoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkKPL3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL3.Location = new global::System.Drawing.Point(111, 36);
			this.chkKPL3.Name = "chkKPL3";
			this.chkKPL3.Size = new global::System.Drawing.Size(523, 20);
			this.chkKPL3.TabIndex = 29;
			this.chkKPL3.Text = "&3. Đang hoặc mới kết thúc đợt điều trị corticoid/gammaglobulin";
			this.toolTip1.SetToolTip(this.chkKPL3, "3. Đang ");
			this.chkKPL3.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdLapphieuhenTC.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdLapphieuhenTC.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLapphieuhenTC.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLapphieuhenTC.Image");
			this.cmdLapphieuhenTC.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLapphieuhenTC.Location = new global::System.Drawing.Point(277, 12);
			this.cmdLapphieuhenTC.Name = "cmdLapphieuhenTC";
			this.cmdLapphieuhenTC.Size = new global::System.Drawing.Size(129, 30);
			this.cmdLapphieuhenTC.TabIndex = 452;
			this.cmdLapphieuhenTC.Text = "Lập phiếu hẹn";
			this.toolTip1.SetToolTip(this.cmdLapphieuhenTC, "Nhấn vào đây để kết thúc khám cho Bệnh nhân(Phím tắt Ctrl+K)");
			this.cmdLapphieuhenTC.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdNewPatient.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNewPatient.Location = new global::System.Drawing.Point(308, 15);
			this.cmdNewPatient.Name = "cmdNewPatient";
			this.cmdNewPatient.Size = new global::System.Drawing.Size(87, 25);
			this.cmdNewPatient.TabIndex = 5;
			this.cmdNewPatient.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdNewPatient, "Nhấn vào đây để thêm mới đơn thuốc");
			this.cmdNewPatient.Visible = false;
			this.cmdNewPatient.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdNewPatient.Click += new global::System.EventHandler(this.cmdNewPatient_Click);
			this.txtChieucao.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtChieucao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChieucao.Location = new global::System.Drawing.Point(80, 60);
			this.txtChieucao.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtChieucao.Name = "txtChieucao";
			this.txtChieucao.Size = new global::System.Drawing.Size(117, 21);
			this.txtChieucao.TabIndex = 471;
			this.txtChieucao.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.toolTip1.SetToolTip(this.txtChieucao, "Chiều cao được tính bằng (cm)");
			this.txtChieucao.Leave += new global::System.EventHandler(this.txtChieucao_Leave);
			this.txtCannang.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCannang.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCannang.Location = new global::System.Drawing.Point(80, 36);
			this.txtCannang.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtCannang.MaxLength = 4;
			this.txtCannang.Name = "txtCannang";
			this.txtCannang.Size = new global::System.Drawing.Size(117, 21);
			this.txtCannang.TabIndex = 470;
			this.txtCannang.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.toolTip1.SetToolTip(this.txtCannang, "Cân nặng được tính bằng (kg)");
			this.txtCannang.Leave += new global::System.EventHandler(this.txtCannang_Leave);
			this.txtibm.Location = new global::System.Drawing.Point(80, 85);
			this.txtibm.MaxLength = 5;
			this.txtibm.Name = "txtibm";
			this.txtibm.Numeric = true;
			this.txtibm.ReadOnly = true;
			this.txtibm.Size = new global::System.Drawing.Size(117, 21);
			this.txtibm.TabIndex = 474;
			this.txtibm.TabStop = false;
			this.txtibm.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtibm, "Đơn vị là (vòng eo)");
			this.txtibm.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNhietDo.Location = new global::System.Drawing.Point(80, 11);
			this.txtNhietDo.MaxLength = 4;
			this.txtNhietDo.Name = "txtNhietDo";
			this.txtNhietDo.Size = new global::System.Drawing.Size(117, 21);
			this.txtNhietDo.TabIndex = 469;
			this.txtNhietDo.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtNhietDo, "Đơn vị là độ C");
			this.txtNhietDo.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.panel3.Controls.Add(this.uiGroupBox2);
			this.panel3.Controls.Add(this.grpSearch);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(402, 618);
			this.panel3.TabIndex = 453;
			this.uiGroupBox2.Controls.Add(this.pnlPatientInfor);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 145);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(402, 473);
			this.uiGroupBox2.TabIndex = 11;
			this.uiGroupBox2.Text = "Kết quả tìm kiếm";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.pnlPatientInfor.Controls.Add(this.cmdNewPatient);
			this.pnlPatientInfor.Controls.Add(this.lblSOkham);
			this.pnlPatientInfor.Controls.Add(this.label41);
			this.pnlPatientInfor.Controls.Add(this.label40);
			this.pnlPatientInfor.Controls.Add(this.label34);
			this.pnlPatientInfor.Controls.Add(this.txtSoBHYT);
			this.pnlPatientInfor.Controls.Add(this.dtpNgayhethanBHYT);
			this.pnlPatientInfor.Controls.Add(this.label30);
			this.pnlPatientInfor.Controls.Add(this.label17);
			this.pnlPatientInfor.Controls.Add(this.label4);
			this.pnlPatientInfor.Controls.Add(this.txtReg_ID);
			this.pnlPatientInfor.Controls.Add(this.label16);
			this.pnlPatientInfor.Controls.Add(this.txtObjectType_Name);
			this.pnlPatientInfor.Controls.Add(this.label15);
			this.pnlPatientInfor.Controls.Add(this.txtPatient_Code);
			this.pnlPatientInfor.Controls.Add(this.dtInput_Date);
			this.pnlPatientInfor.Controls.Add(this.label19);
			this.pnlPatientInfor.Controls.Add(this.txtDiaChi);
			this.pnlPatientInfor.Controls.Add(this.txtBHTT);
			this.pnlPatientInfor.Controls.Add(this.txtGioitinh);
			this.pnlPatientInfor.Controls.Add(this.txtPatient_ID);
			this.pnlPatientInfor.Controls.Add(this.txtTuoi);
			this.pnlPatientInfor.Controls.Add(this.label20);
			this.pnlPatientInfor.Controls.Add(this.txtDiachiBHYT);
			this.pnlPatientInfor.Controls.Add(this.txtPatient_Name);
			this.pnlPatientInfor.Controls.Add(this.label18);
			this.pnlPatientInfor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlPatientInfor.Location = new global::System.Drawing.Point(0, 281);
			this.pnlPatientInfor.Name = "pnlPatientInfor";
			this.pnlPatientInfor.Size = new global::System.Drawing.Size(402, 189);
			this.pnlPatientInfor.TabIndex = 7;
			this.label40.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label40.ForeColor = global::System.Drawing.Color.Navy;
			this.label40.Location = new global::System.Drawing.Point(246, 156);
			this.label40.Name = "label40";
			this.label40.Size = new global::System.Drawing.Size(58, 21);
			this.label40.TabIndex = 459;
			this.label40.Text = "% BHYT :";
			this.label40.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label40.Visible = false;
			this.label34.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label34.Location = new global::System.Drawing.Point(4, 157);
			this.label34.Name = "label34";
			this.label34.Size = new global::System.Drawing.Size(102, 21);
			this.label34.TabIndex = 458;
			this.label34.Text = "Địa chỉ BHYT:";
			this.label34.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label34.Visible = false;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(114, 156);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(121, 21);
			this.txtSoBHYT.TabIndex = 13;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.Text = "GD7370100102598";
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBHYT.Visible = false;
			this.dtpNgayhethanBHYT.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayhethanBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhethanBHYT.DropDownCalendar.Name = "";
			this.dtpNgayhethanBHYT.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayhethanBHYT.Enabled = false;
			this.dtpNgayhethanBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhethanBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.dtpNgayhethanBHYT.Location = new global::System.Drawing.Point(114, 156);
			this.dtpNgayhethanBHYT.Name = "dtpNgayhethanBHYT";
			this.dtpNgayhethanBHYT.ReadOnly = true;
			this.dtpNgayhethanBHYT.ShowUpDown = true;
			this.dtpNgayhethanBHYT.Size = new global::System.Drawing.Size(121, 21);
			this.dtpNgayhethanBHYT.TabIndex = 13;
			this.dtpNgayhethanBHYT.TabStop = false;
			this.dtpNgayhethanBHYT.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpNgayhethanBHYT.Visible = false;
			this.dtpNgayhethanBHYT.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label30.Location = new global::System.Drawing.Point(24, 99);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(82, 21);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày nhập:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label17.ForeColor = global::System.Drawing.Color.Navy;
			this.label17.Location = new global::System.Drawing.Point(11, 156);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(100, 21);
			this.label17.TabIndex = 456;
			this.label17.Text = "Hạn BHYT:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Visible = false;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.Location = new global::System.Drawing.Point(17, 156);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(91, 21);
			this.label4.TabIndex = 17;
			this.label4.Text = "Mã thẻ BHYT:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Visible = false;
			this.txtReg_ID.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtReg_ID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 45f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtReg_ID.Location = new global::System.Drawing.Point(223, 7);
			this.txtReg_ID.Name = "txtReg_ID";
			this.txtReg_ID.Size = new global::System.Drawing.Size(10, 36);
			this.txtReg_ID.TabIndex = 0;
			this.txtReg_ID.Text = "0";
			this.txtReg_ID.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtReg_ID.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label16.Location = new global::System.Drawing.Point(242, 99);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(65, 21);
			this.label16.TabIndex = 13;
			this.label16.Text = "Đối tượng:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectType_Name.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(308, 99);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(87, 21);
			this.txtObjectType_Name.TabIndex = 13;
			this.txtObjectType_Name.TabStop = false;
			this.txtObjectType_Name.Text = "Bảo hiểm Y tế";
			this.txtObjectType_Name.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtObjectType_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.Location = new global::System.Drawing.Point(4, 125);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(102, 21);
			this.label15.TabIndex = 45;
			this.label15.Text = "Địa chỉ BN:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.dtInput_Date.Location = new global::System.Drawing.Point(112, 100);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(121, 21);
			this.dtInput_Date.TabIndex = 13;
			this.dtInput_Date.TabStop = false;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtInput_Date.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label19.Location = new global::System.Drawing.Point(244, 46);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(63, 21);
			this.label19.TabIndex = 7;
			this.label19.Text = "Id:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDiaChi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(112, 125);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(283, 21);
			this.txtDiaChi.TabIndex = 13;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtBHTT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBHTT.BackColor = global::System.Drawing.Color.White;
			this.txtBHTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBHTT.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.txtBHTT.Location = new global::System.Drawing.Point(308, 156);
			this.txtBHTT.Name = "txtBHTT";
			this.txtBHTT.ReadOnly = true;
			this.txtBHTT.Size = new global::System.Drawing.Size(86, 22);
			this.txtBHTT.TabIndex = 13;
			this.txtBHTT.TabStop = false;
			this.txtBHTT.Text = "100%";
			this.txtBHTT.Visible = false;
			this.txtGioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGioitinh.Location = new global::System.Drawing.Point(308, 73);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(35, 21);
			this.txtGioitinh.TabIndex = 13;
			this.txtGioitinh.TabStop = false;
			this.txtGioitinh.Text = "Nam";
			this.txtGioitinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatient_ID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(308, 46);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.Size = new global::System.Drawing.Size(87, 21);
			this.txtPatient_ID.TabIndex = 13;
			this.txtPatient_ID.TabStop = false;
			this.txtPatient_ID.Text = "999999";
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTuoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTuoi.BackColor = global::System.Drawing.Color.White;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTuoi.Location = new global::System.Drawing.Point(343, 73);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(50, 21);
			this.txtTuoi.TabIndex = 13;
			this.txtTuoi.TabStop = false;
			this.txtTuoi.Text = "47 tuổi";
			this.txtTuoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label20.Location = new global::System.Drawing.Point(7, 71);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(99, 21);
			this.label20.TabIndex = 5;
			this.label20.Text = "Tên Bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDiachiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(114, 156);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(282, 21);
			this.txtDiachiBHYT.TabIndex = 13;
			this.txtDiachiBHYT.TabStop = false;
			this.txtDiachiBHYT.Text = "Địa chỉ thẻ BHYT";
			this.txtDiachiBHYT.Visible = false;
			this.txtPatient_Name.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatient_Name.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Name.ForeColor = global::System.Drawing.Color.Black;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(112, 71);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(195, 24);
			this.txtPatient_Name.TabIndex = 13;
			this.txtPatient_Name.TabStop = false;
			this.txtPatient_Name.Text = "Nguyễn Thị Huyền Trang";
			this.txtPatient_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân đưa vào phòng khám</FilterRowInfoText></LocalizableData>";
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdList_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdList.DynamicFiltering = true;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.FrozenColumns = -1;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.LinkFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdList.Location = new global::System.Drawing.Point(0, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.SelectedFormatStyle.Alpha = 2;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.SelectedFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.SelectedFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.SelectedFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdList.SelectedInactiveFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdList.Size = new global::System.Drawing.Size(402, 264);
			this.grdList.TabIndex = 10;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new global::System.Drawing.Point(322, 45);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(90, 21);
			this.label21.TabIndex = 461;
			this.label21.Text = "Phòng khám:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhongkham.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPhongkham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtPhongkham.Location = new global::System.Drawing.Point(414, 45);
			this.txtPhongkham.Name = "txtPhongkham";
			this.txtPhongkham.ReadOnly = true;
			this.txtPhongkham.Size = new global::System.Drawing.Size(439, 21);
			this.txtPhongkham.TabIndex = 17;
			this.txtPhongkham.TabStop = false;
			this.txtPhongkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTenDvuKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTenDvuKham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenDvuKham.Location = new global::System.Drawing.Point(120, 46);
			this.txtTenDvuKham.Name = "txtTenDvuKham";
			this.txtTenDvuKham.ReadOnly = true;
			this.txtTenDvuKham.Size = new global::System.Drawing.Size(453, 21);
			this.txtTenDvuKham.TabIndex = 16;
			this.txtTenDvuKham.TabStop = false;
			this.txtTenDvuKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(13, 45);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(102, 21);
			this.label5.TabIndex = 431;
			this.label5.Text = "Dịch vụ khám:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label25.ForeColor = global::System.Drawing.Color.Black;
			this.label25.Location = new global::System.Drawing.Point(13, 22);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(102, 21);
			this.label25.TabIndex = 410;
			this.label25.Text = "Ngày khám:";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label48.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label48.ForeColor = global::System.Drawing.Color.Black;
			this.label48.Location = new global::System.Drawing.Point(329, 22);
			this.label48.Name = "label48";
			this.label48.Size = new global::System.Drawing.Size(83, 21);
			this.label48.TabIndex = 411;
			this.label48.Text = "Bác sĩ khám:";
			this.label48.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.panel4.Controls.Add(this.tabDiagInfo);
			this.panel4.Controls.Add(this.grpFunction);
			this.panel4.Controls.Add(this.pnlThongtinBNKCB);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(402, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(862, 618);
			this.panel4.TabIndex = 0;
			this.panel4.TabStop = true;
			this.tabDiagInfo.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabDiagInfo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabDiagInfo.Location = new global::System.Drawing.Point(0, 75);
			this.tabDiagInfo.Name = "tabDiagInfo";
			this.tabDiagInfo.Size = new global::System.Drawing.Size(862, 492);
			this.tabDiagInfo.TabIndex = 18;
			this.tabDiagInfo.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPageChanDoan,
				this.tabPageChidinhThuoc,
				this.uiTabPage2,
				this.uiTabPage1
			});
			this.tabDiagInfo.TabStop = false;
			this.tabDiagInfo.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabPageChanDoan.Controls.Add(this.pnlKetluan);
			this.tabPageChanDoan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.tabPageChanDoan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageChanDoan.Name = "tabPageChanDoan";
			this.tabPageChanDoan.Size = new global::System.Drawing.Size(860, 468);
			this.tabPageChanDoan.TabStop = true;
			this.tabPageChanDoan.Text = "Khám và kết luận";
			this.pnlKetluan.Controls.Add(this.dtpHennhaclai);
			this.pnlKetluan.Controls.Add(this.dtpNgaysudung);
			this.pnlKetluan.Controls.Add(this.chkNgaytiem);
			this.pnlKetluan.Controls.Add(this.txtLydotiem);
			this.pnlKetluan.Controls.Add(this.label9);
			this.pnlKetluan.Controls.Add(this.chkMuithu);
			this.pnlKetluan.Controls.Add(this.cmdKETTHUC);
			this.pnlKetluan.Controls.Add(this.txtNguoitiem);
			this.pnlKetluan.Controls.Add(this.label6);
			this.pnlKetluan.Controls.Add(this.txtMuithu);
			this.pnlKetluan.Controls.Add(this.chkHennhaclai);
			this.pnlKetluan.Controls.Add(this.cmdChuatiem);
			this.pnlKetluan.Controls.Add(this.cmdDatiem);
			this.pnlKetluan.Controls.Add(this.chkPhanungVacxin);
			this.pnlKetluan.Controls.Add(this.pnlPhanungsautiem);
			this.pnlKetluan.Controls.Add(this.txtVacxin);
			this.pnlKetluan.Controls.Add(this.txtChanDoanKemTheo);
			this.pnlKetluan.Controls.Add(this.lblMsg);
			this.pnlKetluan.Controls.Add(this.grbThongTinNhapVien);
			this.pnlKetluan.Controls.Add(this.txtPatientDept_ID);
			this.pnlKetluan.Controls.Add(this.pnlother);
			this.pnlKetluan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlKetluan.Location = new global::System.Drawing.Point(0, 0);
			this.pnlKetluan.Name = "pnlKetluan";
			this.pnlKetluan.Size = new global::System.Drawing.Size(860, 468);
			this.pnlKetluan.TabIndex = 19;
			this.dtpHennhaclai.CustomFormat = "dd/MM/yyyy";
			this.dtpHennhaclai.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpHennhaclai.DropDownCalendar.Name = "";
			this.dtpHennhaclai.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpHennhaclai.Enabled = false;
			this.dtpHennhaclai.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtpHennhaclai.Location = new global::System.Drawing.Point(637, 334);
			this.dtpHennhaclai.Name = "dtpHennhaclai";
			this.dtpHennhaclai.ReadOnly = true;
			this.dtpHennhaclai.ShowUpDown = true;
			this.dtpHennhaclai.Size = new global::System.Drawing.Size(110, 21);
			this.dtpHennhaclai.TabIndex = 591;
			this.dtpHennhaclai.TabStop = false;
			this.dtpHennhaclai.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpHennhaclai.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaysudung.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgaysudung.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaysudung.DropDownCalendar.Name = "";
			this.dtpNgaysudung.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaysudung.Enabled = false;
			this.dtpNgaysudung.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtpNgaysudung.Location = new global::System.Drawing.Point(136, 334);
			this.dtpNgaysudung.Name = "dtpNgaysudung";
			this.dtpNgaysudung.ReadOnly = true;
			this.dtpNgaysudung.ShowUpDown = true;
			this.dtpNgaysudung.Size = new global::System.Drawing.Size(165, 21);
			this.dtpNgaysudung.TabIndex = 590;
			this.dtpNgaysudung.TabStop = false;
			this.dtpNgaysudung.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpNgaysudung.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkNgaytiem.CheckAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkNgaytiem.Enabled = false;
			this.chkNgaytiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkNgaytiem.Location = new global::System.Drawing.Point(41, 334);
			this.chkNgaytiem.Name = "chkNgaytiem";
			this.chkNgaytiem.Size = new global::System.Drawing.Size(89, 23);
			this.chkNgaytiem.TabIndex = 41;
			this.chkNgaytiem.Text = "Ngày tiêm:";
			this.chkNgaytiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtLydotiem._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLydotiem._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydotiem._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLydotiem.AddValues = true;
			this.txtLydotiem.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydotiem.AutoCompleteList");
			this.txtLydotiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydotiem.CaseSensitive = false;
			this.txtLydotiem.CompareNoID = true;
			this.txtLydotiem.DefaultCode = "-1";
			this.txtLydotiem.DefaultID = "-1";
			this.txtLydotiem.Drug_ID = null;
			this.txtLydotiem.Enabled = false;
			this.txtLydotiem.ExtraWidth = 0;
			this.txtLydotiem.FillValueAfterSelect = false;
			this.txtLydotiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydotiem.LOAI_DANHMUC = "LYDOTIEM";
			this.txtLydotiem.Location = new global::System.Drawing.Point(385, 334);
			this.txtLydotiem.MaxHeight = 150;
			this.txtLydotiem.MinTypedCharacters = 2;
			this.txtLydotiem.MyCode = "-1";
			this.txtLydotiem.MyID = "-1";
			this.txtLydotiem.Name = "txtLydotiem";
			this.txtLydotiem.RaiseEvent = false;
			this.txtLydotiem.RaiseEventEnter = false;
			this.txtLydotiem.RaiseEventEnterWhenEmpty = false;
			this.txtLydotiem.SelectedIndex = -1;
			this.txtLydotiem.Size = new global::System.Drawing.Size(153, 21);
			this.txtLydotiem.splitChar = '@';
			this.txtLydotiem.splitCharIDAndCode = '#';
			this.txtLydotiem.TabIndex = 41;
			this.txtLydotiem.TakeCode = false;
			this.txtLydotiem.txtMyCode = null;
			this.txtLydotiem.txtMyCode_Edit = null;
			this.txtLydotiem.txtMyID = null;
			this.txtLydotiem.txtMyID_Edit = null;
			this.txtLydotiem.txtMyName = null;
			this.txtLydotiem.txtMyName_Edit = null;
			this.txtLydotiem.txtNext = null;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Black;
			this.label9.Location = new global::System.Drawing.Point(301, 331);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(81, 23);
			this.label9.TabIndex = 588;
			this.label9.Text = "Lý do tiêm:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkMuithu.CheckAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkMuithu.Enabled = false;
			this.chkMuithu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuithu.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu.Location = new global::System.Drawing.Point(560, 311);
			this.chkMuithu.Name = "chkMuithu";
			this.chkMuithu.Size = new global::System.Drawing.Size(71, 23);
			this.chkMuithu.TabIndex = 41;
			this.chkMuithu.Text = "Mũi thứ:";
			this.chkMuithu.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdKETTHUC.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdKETTHUC.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKETTHUC.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdKETTHUC.Image");
			this.cmdKETTHUC.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdKETTHUC.Location = new global::System.Drawing.Point(879, 407);
			this.cmdKETTHUC.Name = "cmdKETTHUC";
			this.cmdKETTHUC.Size = new global::System.Drawing.Size(140, 44);
			this.cmdKETTHUC.TabIndex = 449;
			this.cmdKETTHUC.Text = "&Kết thúc lần khám";
			this.cmdKETTHUC.Visible = false;
			this.txtNguoitiem._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitiem._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitiem.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitiem.AutoCompleteList");
			this.txtNguoitiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitiem.CaseSensitive = false;
			this.txtNguoitiem.CompareNoID = true;
			this.txtNguoitiem.DefaultCode = "-1";
			this.txtNguoitiem.DefaultID = "-1";
			this.txtNguoitiem.Drug_ID = null;
			this.txtNguoitiem.Enabled = false;
			this.txtNguoitiem.ExtraWidth = 0;
			this.txtNguoitiem.FillValueAfterSelect = false;
			this.txtNguoitiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem.Location = new global::System.Drawing.Point(385, 310);
			this.txtNguoitiem.MaxHeight = 150;
			this.txtNguoitiem.MinTypedCharacters = 2;
			this.txtNguoitiem.MyCode = "-1";
			this.txtNguoitiem.MyID = "-1";
			this.txtNguoitiem.MyText = "";
			this.txtNguoitiem.Name = "txtNguoitiem";
			this.txtNguoitiem.RaiseEvent = true;
			this.txtNguoitiem.RaiseEventEnter = true;
			this.txtNguoitiem.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem.SelectedIndex = -1;
			this.txtNguoitiem.Size = new global::System.Drawing.Size(153, 21);
			this.txtNguoitiem.splitChar = '@';
			this.txtNguoitiem.splitCharIDAndCode = '#';
			this.txtNguoitiem.TabIndex = 40;
			this.txtNguoitiem.TakeCode = false;
			this.txtNguoitiem.txtMyCode = null;
			this.txtNguoitiem.txtMyCode_Edit = null;
			this.txtNguoitiem.txtMyID = null;
			this.txtNguoitiem.txtMyID_Edit = null;
			this.txtNguoitiem.txtMyName = null;
			this.txtNguoitiem.txtMyName_Edit = null;
			this.txtNguoitiem.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Black;
			this.label6.Location = new global::System.Drawing.Point(301, 311);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(81, 18);
			this.label6.TabIndex = 578;
			this.label6.Text = "Người tiêm:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMuithu.BackColor = global::System.Drawing.Color.White;
			this.txtMuithu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMuithu.Enabled = false;
			this.txtMuithu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMuithu.ForeColor = global::System.Drawing.Color.Navy;
			this.txtMuithu.Location = new global::System.Drawing.Point(637, 310);
			this.txtMuithu.MaxLength = 8;
			this.txtMuithu.Name = "txtMuithu";
			this.txtMuithu.ReadOnly = true;
			this.txtMuithu.Size = new global::System.Drawing.Size(110, 21);
			this.txtMuithu.TabIndex = 42;
			this.txtMuithu.Text = "0";
			this.txtMuithu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.chkHennhaclai.CheckAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkHennhaclai.Enabled = false;
			this.chkHennhaclai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHennhaclai.Location = new global::System.Drawing.Point(542, 332);
			this.chkHennhaclai.Name = "chkHennhaclai";
			this.chkHennhaclai.Size = new global::System.Drawing.Size(89, 23);
			this.chkHennhaclai.TabIndex = 43;
			this.chkHennhaclai.Text = "Hẹn nhắc lại:";
			this.cmdChuatiem.Enabled = false;
			this.cmdChuatiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuatiem.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdChuatiem.Location = new global::System.Drawing.Point(753, 333);
			this.cmdChuatiem.Name = "cmdChuatiem";
			this.cmdChuatiem.Size = new global::System.Drawing.Size(81, 21);
			this.cmdChuatiem.TabIndex = 46;
			this.cmdChuatiem.TabStop = false;
			this.cmdChuatiem.Text = "Chưa tiêm";
			this.cmdChuatiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdDatiem.Enabled = false;
			this.cmdDatiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDatiem.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdDatiem.Location = new global::System.Drawing.Point(753, 310);
			this.cmdDatiem.Name = "cmdDatiem";
			this.cmdDatiem.Size = new global::System.Drawing.Size(81, 21);
			this.cmdDatiem.TabIndex = 45;
			this.cmdDatiem.TabStop = false;
			this.cmdDatiem.Text = "Đã tiêm";
			this.cmdDatiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkPhanungVacxin.CheckAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkPhanungVacxin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPhanungVacxin.Location = new global::System.Drawing.Point(28, 310);
			this.chkPhanungVacxin.Name = "chkPhanungVacxin";
			this.chkPhanungVacxin.Size = new global::System.Drawing.Size(102, 23);
			this.chkPhanungVacxin.TabIndex = 38;
			this.chkPhanungVacxin.TabStop = false;
			this.chkPhanungVacxin.Text = "Chọn Vắc xin:";
			this.chkPhanungVacxin.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Far;
			this.chkPhanungVacxin.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.pnlPhanungsautiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.pnlPhanungsautiem.Controls.Add(this.chkDaThucHien);
			this.pnlPhanungsautiem.Controls.Add(this.txtHuongdieutri);
			this.pnlPhanungsautiem.Controls.Add(this.label8);
			this.pnlPhanungsautiem.Controls.Add(this.txtKQ);
			this.pnlPhanungsautiem.Controls.Add(this.lblKetluan);
			this.pnlPhanungsautiem.Controls.Add(this.label23);
			this.pnlPhanungsautiem.Controls.Add(this.txtKet_Luan);
			this.pnlPhanungsautiem.Controls.Add(this.txtPhanungSautiem);
			this.pnlPhanungsautiem.Controls.Add(this.label7);
			this.pnlPhanungsautiem.Location = new global::System.Drawing.Point(5, 358);
			this.pnlPhanungsautiem.Name = "pnlPhanungsautiem";
			this.pnlPhanungsautiem.Size = new global::System.Drawing.Size(853, 101);
			this.pnlPhanungsautiem.TabIndex = 47;
			this.pnlPhanungsautiem.TabStop = true;
			this.chkDaThucHien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkDaThucHien.Location = new global::System.Drawing.Point(13, 399);
			this.chkDaThucHien.Name = "chkDaThucHien";
			this.chkDaThucHien.Size = new global::System.Drawing.Size(107, 81);
			this.chkDaThucHien.TabIndex = 5;
			this.chkDaThucHien.TabStop = false;
			this.chkDaThucHien.Text = "Đã khám xong";
			this.chkDaThucHien.Visible = false;
			this.chkDaThucHien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtHuongdieutri._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtHuongdieutri._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHuongdieutri._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtHuongdieutri.AddValues = true;
			this.txtHuongdieutri.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtHuongdieutri.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtHuongdieutri.AutoCompleteList");
			this.txtHuongdieutri.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHuongdieutri.CaseSensitive = false;
			this.txtHuongdieutri.CompareNoID = true;
			this.txtHuongdieutri.DefaultCode = "-1";
			this.txtHuongdieutri.DefaultID = "-1";
			this.txtHuongdieutri.Drug_ID = null;
			this.txtHuongdieutri.ExtraWidth = 0;
			this.txtHuongdieutri.FillValueAfterSelect = false;
			this.txtHuongdieutri.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHuongdieutri.LOAI_DANHMUC = "XUTRIPHANUNGSAUTIEM";
			this.txtHuongdieutri.Location = new global::System.Drawing.Point(131, 26);
			this.txtHuongdieutri.MaxHeight = 150;
			this.txtHuongdieutri.MinTypedCharacters = 2;
			this.txtHuongdieutri.MyCode = "-1";
			this.txtHuongdieutri.MyID = "-1";
			this.txtHuongdieutri.Name = "txtHuongdieutri";
			this.txtHuongdieutri.RaiseEvent = false;
			this.txtHuongdieutri.RaiseEventEnter = false;
			this.txtHuongdieutri.RaiseEventEnterWhenEmpty = false;
			this.txtHuongdieutri.SelectedIndex = -1;
			this.txtHuongdieutri.Size = new global::System.Drawing.Size(716, 21);
			this.txtHuongdieutri.splitChar = '@';
			this.txtHuongdieutri.splitCharIDAndCode = '#';
			this.txtHuongdieutri.TabIndex = 48;
			this.txtHuongdieutri.TakeCode = false;
			this.txtHuongdieutri.txtMyCode = null;
			this.txtHuongdieutri.txtMyCode_Edit = null;
			this.txtHuongdieutri.txtMyID = null;
			this.txtHuongdieutri.txtMyID_Edit = null;
			this.txtHuongdieutri.txtMyName = null;
			this.txtHuongdieutri.txtMyName_Edit = null;
			this.txtHuongdieutri.txtNext = null;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(78, 50);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(52, 23);
			this.label8.TabIndex = 552;
			this.label8.Text = "Kết quả:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKQ._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKQ._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKQ._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKQ.AddValues = true;
			this.txtKQ.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtKQ.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKQ.AutoCompleteList");
			this.txtKQ.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKQ.CaseSensitive = false;
			this.txtKQ.CompareNoID = true;
			this.txtKQ.DefaultCode = "-1";
			this.txtKQ.DefaultID = "-1";
			this.txtKQ.Drug_ID = null;
			this.txtKQ.ExtraWidth = 0;
			this.txtKQ.FillValueAfterSelect = false;
			this.txtKQ.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKQ.LOAI_DANHMUC = "KETQUATIEMCHUNG";
			this.txtKQ.Location = new global::System.Drawing.Point(131, 50);
			this.txtKQ.MaxHeight = 150;
			this.txtKQ.MinTypedCharacters = 2;
			this.txtKQ.MyCode = "-1";
			this.txtKQ.MyID = "-1";
			this.txtKQ.Name = "txtKQ";
			this.txtKQ.RaiseEvent = false;
			this.txtKQ.RaiseEventEnter = false;
			this.txtKQ.RaiseEventEnterWhenEmpty = false;
			this.txtKQ.SelectedIndex = -1;
			this.txtKQ.Size = new global::System.Drawing.Size(716, 21);
			this.txtKQ.splitChar = '@';
			this.txtKQ.splitCharIDAndCode = '#';
			this.txtKQ.TabIndex = 48;
			this.txtKQ.TakeCode = false;
			this.txtKQ.txtMyCode = null;
			this.txtKQ.txtMyCode_Edit = null;
			this.txtKQ.txtMyID = null;
			this.txtKQ.txtMyID_Edit = null;
			this.txtKQ.txtMyName = null;
			this.txtKQ.txtMyName_Edit = null;
			this.txtKQ.txtNext = null;
			this.lblKetluan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKetluan.ForeColor = global::System.Drawing.Color.Black;
			this.lblKetluan.Location = new global::System.Drawing.Point(0, 1);
			this.lblKetluan.Name = "lblKetluan";
			this.lblKetluan.Size = new global::System.Drawing.Size(130, 23);
			this.lblKetluan.TabIndex = 416;
			this.lblKetluan.Text = "Phản ứng sau tiêm:";
			this.lblKetluan.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = global::System.Drawing.Color.Black;
			this.label23.Location = new global::System.Drawing.Point(0, 25);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(130, 23);
			this.label23.TabIndex = 432;
			this.label23.Text = "Xử trí:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKet_Luan._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKet_Luan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKet_Luan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKet_Luan.AddValues = true;
			this.txtKet_Luan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtKet_Luan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKet_Luan.AutoCompleteList");
			this.txtKet_Luan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKet_Luan.CaseSensitive = false;
			this.txtKet_Luan.CompareNoID = true;
			this.txtKet_Luan.DefaultCode = "-1";
			this.txtKet_Luan.DefaultID = "-1";
			this.txtKet_Luan.Drug_ID = null;
			this.txtKet_Luan.ExtraWidth = 0;
			this.txtKet_Luan.FillValueAfterSelect = false;
			this.txtKet_Luan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKet_Luan.LOAI_DANHMUC = "KETLUANKHAMTIEMCHUNG";
			this.txtKet_Luan.Location = new global::System.Drawing.Point(131, 73);
			this.txtKet_Luan.MaxHeight = 150;
			this.txtKet_Luan.MinTypedCharacters = 2;
			this.txtKet_Luan.MyCode = "-1";
			this.txtKet_Luan.MyID = "-1";
			this.txtKet_Luan.Name = "txtKet_Luan";
			this.txtKet_Luan.RaiseEvent = false;
			this.txtKet_Luan.RaiseEventEnter = false;
			this.txtKet_Luan.RaiseEventEnterWhenEmpty = false;
			this.txtKet_Luan.SelectedIndex = -1;
			this.txtKet_Luan.Size = new global::System.Drawing.Size(716, 21);
			this.txtKet_Luan.splitChar = '@';
			this.txtKet_Luan.splitCharIDAndCode = '#';
			this.txtKet_Luan.TabIndex = 49;
			this.txtKet_Luan.TakeCode = false;
			this.txtKet_Luan.txtMyCode = null;
			this.txtKet_Luan.txtMyCode_Edit = null;
			this.txtKet_Luan.txtMyID = null;
			this.txtKet_Luan.txtMyID_Edit = null;
			this.txtKet_Luan.txtMyName = null;
			this.txtKet_Luan.txtMyName_Edit = null;
			this.txtKet_Luan.txtNext = null;
			this.txtPhanungSautiem._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtPhanungSautiem._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhanungSautiem._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPhanungSautiem.AddValues = true;
			this.txtPhanungSautiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPhanungSautiem.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPhanungSautiem.AutoCompleteList");
			this.txtPhanungSautiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhanungSautiem.CaseSensitive = false;
			this.txtPhanungSautiem.CompareNoID = true;
			this.txtPhanungSautiem.DefaultCode = "-1";
			this.txtPhanungSautiem.DefaultID = "-1";
			this.txtPhanungSautiem.Drug_ID = null;
			this.txtPhanungSautiem.ExtraWidth = 0;
			this.txtPhanungSautiem.FillValueAfterSelect = false;
			this.txtPhanungSautiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhanungSautiem.LOAI_DANHMUC = "PHANUNGSAUTIEM";
			this.txtPhanungSautiem.Location = new global::System.Drawing.Point(131, 3);
			this.txtPhanungSautiem.MaxHeight = 150;
			this.txtPhanungSautiem.MinTypedCharacters = 2;
			this.txtPhanungSautiem.MyCode = "-1";
			this.txtPhanungSautiem.MyID = "-1";
			this.txtPhanungSautiem.Name = "txtPhanungSautiem";
			this.txtPhanungSautiem.RaiseEvent = false;
			this.txtPhanungSautiem.RaiseEventEnter = false;
			this.txtPhanungSautiem.RaiseEventEnterWhenEmpty = false;
			this.txtPhanungSautiem.SelectedIndex = -1;
			this.txtPhanungSautiem.Size = new global::System.Drawing.Size(716, 21);
			this.txtPhanungSautiem.splitChar = '@';
			this.txtPhanungSautiem.splitCharIDAndCode = '#';
			this.txtPhanungSautiem.TabIndex = 47;
			this.txtPhanungSautiem.TakeCode = false;
			this.txtPhanungSautiem.txtMyCode = null;
			this.txtPhanungSautiem.txtMyCode_Edit = null;
			this.txtPhanungSautiem.txtMyID = null;
			this.txtPhanungSautiem.txtMyID_Edit = null;
			this.txtPhanungSautiem.txtMyName = null;
			this.txtPhanungSautiem.txtMyName_Edit = null;
			this.txtPhanungSautiem.txtNext = null;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(0, 71);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(130, 23);
			this.label7.TabIndex = 550;
			this.label7.Text = "Kết luận nguyên nhân:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtVacxin._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtVacxin._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtVacxin._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtVacxin.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtVacxin.AutoCompleteList");
			this.txtVacxin.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtVacxin.CaseSensitive = false;
			this.txtVacxin.CompareNoID = true;
			this.txtVacxin.DefaultCode = "-1";
			this.txtVacxin.DefaultID = "-1";
			this.txtVacxin.Drug_ID = null;
			this.txtVacxin.Enabled = false;
			this.txtVacxin.ExtraWidth = 0;
			this.txtVacxin.FillValueAfterSelect = false;
			this.txtVacxin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtVacxin.Location = new global::System.Drawing.Point(136, 310);
			this.txtVacxin.MaxHeight = 150;
			this.txtVacxin.MinTypedCharacters = 2;
			this.txtVacxin.MyCode = "-1";
			this.txtVacxin.MyID = "-1";
			this.txtVacxin.MyText = "";
			this.txtVacxin.Name = "txtVacxin";
			this.txtVacxin.RaiseEvent = false;
			this.txtVacxin.RaiseEventEnter = true;
			this.txtVacxin.RaiseEventEnterWhenEmpty = true;
			this.txtVacxin.SelectedIndex = -1;
			this.txtVacxin.Size = new global::System.Drawing.Size(165, 21);
			this.txtVacxin.splitChar = '@';
			this.txtVacxin.splitCharIDAndCode = '#';
			this.txtVacxin.TabIndex = 39;
			this.txtVacxin.TakeCode = false;
			this.txtVacxin.txtMyCode = null;
			this.txtVacxin.txtMyCode_Edit = null;
			this.txtVacxin.txtMyID = null;
			this.txtVacxin.txtMyID_Edit = null;
			this.txtVacxin.txtMyName = null;
			this.txtVacxin.txtMyName_Edit = null;
			this.txtVacxin.txtNext = null;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 447);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(860, 21);
			this.lblMsg.TabIndex = 452;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.grbThongTinNhapVien.Controls.Add(this.cmdTimKiemKhoaNoiTru);
			this.grbThongTinNhapVien.Controls.Add(this.txtIdKhoaNoiTru);
			this.grbThongTinNhapVien.Controls.Add(this.txtKhoaNoiTru);
			this.grbThongTinNhapVien.Controls.Add(this.label29);
			this.grbThongTinNhapVien.Controls.Add(this.dtNgayNhapVien);
			this.grbThongTinNhapVien.Enabled = false;
			this.grbThongTinNhapVien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grbThongTinNhapVien.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.None;
			this.grbThongTinNhapVien.Location = new global::System.Drawing.Point(916, 195);
			this.grbThongTinNhapVien.Name = "grbThongTinNhapVien";
			this.grbThongTinNhapVien.Size = new global::System.Drawing.Size(59, 49);
			this.grbThongTinNhapVien.TabIndex = 442;
			this.grbThongTinNhapVien.Text = "Thông tin nhập viện";
			this.grbThongTinNhapVien.Visible = false;
			this.cmdTimKiemKhoaNoiTru.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiemKhoaNoiTru.Image");
			this.cmdTimKiemKhoaNoiTru.Location = new global::System.Drawing.Point(453, 19);
			this.cmdTimKiemKhoaNoiTru.Name = "cmdTimKiemKhoaNoiTru";
			this.cmdTimKiemKhoaNoiTru.Size = new global::System.Drawing.Size(41, 23);
			this.cmdTimKiemKhoaNoiTru.TabIndex = 444;
			this.cmdTimKiemKhoaNoiTru.TabStop = false;
			this.cmdTimKiemKhoaNoiTru.UseVisualStyleBackColor = true;
			this.txtIdKhoaNoiTru.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtIdKhoaNoiTru.Location = new global::System.Drawing.Point(226, 19);
			this.txtIdKhoaNoiTru.Name = "txtIdKhoaNoiTru";
			this.txtIdKhoaNoiTru.Size = new global::System.Drawing.Size(35, 21);
			this.txtIdKhoaNoiTru.TabIndex = 443;
			this.txtIdKhoaNoiTru.TabStop = false;
			this.txtKhoaNoiTru.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtKhoaNoiTru.Location = new global::System.Drawing.Point(224, 20);
			this.txtKhoaNoiTru.Name = "txtKhoaNoiTru";
			this.txtKhoaNoiTru.Size = new global::System.Drawing.Size(228, 21);
			this.txtKhoaNoiTru.TabIndex = 13;
			this.label29.AutoSize = true;
			this.label29.Location = new global::System.Drawing.Point(144, 23);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(73, 15);
			this.label29.TabIndex = 439;
			this.label29.Text = "&Khoa nội trú";
			this.dtNgayNhapVien.CustomFormat = "dd/MM/yyyy  hh:mm";
			this.dtNgayNhapVien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayNhapVien.DropDownCalendar.Name = "";
			this.dtNgayNhapVien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 7f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhapVien.Location = new global::System.Drawing.Point(6, 20);
			this.dtNgayNhapVien.Name = "dtNgayNhapVien";
			this.dtNgayNhapVien.ShowUpDown = true;
			this.dtNgayNhapVien.Size = new global::System.Drawing.Size(140, 18);
			this.dtNgayNhapVien.TabIndex = 14;
			this.dtNgayNhapVien.Value = new global::System.DateTime(2014, 4, 10, 11, 35, 15, 0);
			this.txtPatientDept_ID.Enabled = false;
			this.txtPatientDept_ID.Location = new global::System.Drawing.Point(917, 168);
			this.txtPatientDept_ID.Name = "txtPatientDept_ID";
			this.txtPatientDept_ID.Size = new global::System.Drawing.Size(70, 21);
			this.txtPatientDept_ID.TabIndex = 442;
			this.txtPatientDept_ID.Visible = false;
			this.pnlother.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.pnlother.Controls.Add(this.txtlydosangloc);
			this.pnlother.Controls.Add(this.chkKPL11);
			this.pnlother.Controls.Add(this.txtketquahbsag);
			this.pnlother.Controls.Add(this.lblketqua);
			this.pnlother.Controls.Add(this.cmdLuuChandoan);
			this.pnlother.Controls.Add(this.chkKPL10);
			this.pnlother.Controls.Add(this.chkKPL9);
			this.pnlother.Controls.Add(this.panel1);
			this.pnlother.Controls.Add(this.txtChongchidinhkhac);
			this.pnlother.Controls.Add(this.chkKPL_Daochon);
			this.pnlother.Controls.Add(this.chkKL_Daochon);
			this.pnlother.Controls.Add(this.chkKL_All);
			this.pnlother.Controls.Add(this.chkKPL_All);
			this.pnlother.Controls.Add(this.chkKPL8);
			this.pnlother.Controls.Add(this.chkKPL7);
			this.pnlother.Controls.Add(this.chkKL3);
			this.pnlother.Controls.Add(this.chkKPL6);
			this.pnlother.Controls.Add(this.chkKL2);
			this.pnlother.Controls.Add(this.chkKPL5);
			this.pnlother.Controls.Add(this.chkKL1);
			this.pnlother.Controls.Add(this.chkKPL4);
			this.pnlother.Controls.Add(this.chkKPL3);
			this.pnlother.Controls.Add(this.chkKPL2);
			this.pnlother.Controls.Add(this.chkKPL1);
			this.pnlother.Controls.Add(this.vbLine1);
			this.pnlother.Controls.Add(this.vbLine2);
			this.pnlother.Controls.Add(this.label11);
			this.pnlother.Controls.Add(this.vbLine3);
			this.pnlother.Location = new global::System.Drawing.Point(5, 3);
			this.pnlother.Name = "pnlother";
			this.pnlother.Size = new global::System.Drawing.Size(853, 302);
			this.pnlother.TabIndex = 16;
			this.pnlother.TabStop = true;
			this.panel1.Controls.Add(this.txtChieucao);
			this.panel1.Controls.Add(this.txtCannang);
			this.panel1.Controls.Add(this.label50);
			this.panel1.Controls.Add(this.txtibm);
			this.panel1.Controls.Add(this.txtNhietDo);
			this.panel1.Controls.Add(this.label32);
			this.panel1.Controls.Add(this.label37);
			this.panel1.Controls.Add(this.label10);
			this.panel1.Location = new global::System.Drawing.Point(632, 1);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(214, 111);
			this.panel1.TabIndex = 553;
			this.label50.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label50.Location = new global::System.Drawing.Point(10, 84);
			this.label50.Name = "label50";
			this.label50.Size = new global::System.Drawing.Size(69, 21);
			this.label50.TabIndex = 475;
			this.label50.Text = "Chỉ số IBM:";
			this.label50.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(3, 60);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(76, 21);
			this.label32.TabIndex = 473;
			this.label32.Text = "Chiều cao:";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.Location = new global::System.Drawing.Point(16, 11);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(62, 21);
			this.label37.TabIndex = 468;
			this.label37.Text = "Nhiệt độ:";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(9, 36);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(69, 21);
			this.label10.TabIndex = 472;
			this.label10.Text = "Cân nặng:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtChongchidinhkhac._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtChongchidinhkhac._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChongchidinhkhac._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtChongchidinhkhac.AddValues = true;
			this.txtChongchidinhkhac.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtChongchidinhkhac.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtChongchidinhkhac.AutoCompleteList");
			this.txtChongchidinhkhac.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtChongchidinhkhac.CaseSensitive = false;
			this.txtChongchidinhkhac.CompareNoID = true;
			this.txtChongchidinhkhac.DefaultCode = "-1";
			this.txtChongchidinhkhac.DefaultID = "-1";
			this.txtChongchidinhkhac.Drug_ID = null;
			this.txtChongchidinhkhac.Enabled = false;
			this.txtChongchidinhkhac.ExtraWidth = 0;
			this.txtChongchidinhkhac.FillValueAfterSelect = false;
			this.txtChongchidinhkhac.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChongchidinhkhac.LOAI_DANHMUC = "CHONGCHIDINHKHAC";
			this.txtChongchidinhkhac.Location = new global::System.Drawing.Point(404, 119);
			this.txtChongchidinhkhac.MaxHeight = 150;
			this.txtChongchidinhkhac.MinTypedCharacters = 2;
			this.txtChongchidinhkhac.Multiline = true;
			this.txtChongchidinhkhac.MyCode = "-1";
			this.txtChongchidinhkhac.MyID = "-1";
			this.txtChongchidinhkhac.Name = "txtChongchidinhkhac";
			this.txtChongchidinhkhac.RaiseEvent = false;
			this.txtChongchidinhkhac.RaiseEventEnter = false;
			this.txtChongchidinhkhac.RaiseEventEnterWhenEmpty = false;
			this.txtChongchidinhkhac.SelectedIndex = -1;
			this.txtChongchidinhkhac.Size = new global::System.Drawing.Size(443, 32);
			this.txtChongchidinhkhac.splitChar = '@';
			this.txtChongchidinhkhac.splitCharIDAndCode = '#';
			this.txtChongchidinhkhac.TabIndex = 552;
			this.txtChongchidinhkhac.TakeCode = false;
			this.txtChongchidinhkhac.txtMyCode = null;
			this.txtChongchidinhkhac.txtMyCode_Edit = null;
			this.txtChongchidinhkhac.txtMyID = null;
			this.txtChongchidinhkhac.txtMyID_Edit = null;
			this.txtChongchidinhkhac.txtMyName = null;
			this.txtChongchidinhkhac.txtMyName_Edit = null;
			this.txtChongchidinhkhac.txtNext = null;
			this.chkKPL_Daochon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkKPL_Daochon.Location = new global::System.Drawing.Point(5, 60);
			this.chkKPL_Daochon.Name = "chkKPL_Daochon";
			this.chkKPL_Daochon.Size = new global::System.Drawing.Size(96, 20);
			this.chkKPL_Daochon.TabIndex = 549;
			this.chkKPL_Daochon.TabStop = false;
			this.chkKPL_Daochon.Text = "Đảo chọn";
			this.chkKPL_Daochon.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKL_Daochon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkKL_Daochon.Location = new global::System.Drawing.Point(5, 257);
			this.chkKL_Daochon.Name = "chkKL_Daochon";
			this.chkKL_Daochon.Size = new global::System.Drawing.Size(96, 20);
			this.chkKL_Daochon.TabIndex = 551;
			this.chkKL_Daochon.TabStop = false;
			this.chkKL_Daochon.Text = "Đảo chọn";
			this.chkKL_Daochon.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKL_All.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkKL_All.Location = new global::System.Drawing.Point(5, 235);
			this.chkKL_All.Name = "chkKL_All";
			this.chkKL_All.Size = new global::System.Drawing.Size(96, 20);
			this.chkKL_All.TabIndex = 550;
			this.chkKL_All.TabStop = false;
			this.chkKL_All.Text = "Chọn tất cả";
			this.chkKL_All.Visible = false;
			this.chkKL_All.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL_All.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkKPL_All.Location = new global::System.Drawing.Point(5, 40);
			this.chkKPL_All.Name = "chkKPL_All";
			this.chkKPL_All.Size = new global::System.Drawing.Size(96, 20);
			this.chkKPL_All.TabIndex = 0;
			this.chkKPL_All.TabStop = false;
			this.chkKPL_All.Text = "Chọn tất cả";
			this.chkKPL_All.Visible = false;
			this.chkKPL_All.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL8.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL8.Location = new global::System.Drawing.Point(111, 119);
			this.chkKPL8.Name = "chkKPL8";
			this.chkKPL8.Size = new global::System.Drawing.Size(254, 20);
			this.chkKPL8.TabIndex = 34;
			this.chkKPL8.Text = "&8. Có các chống chỉ định khác (Bao gồm):";
			this.chkKPL8.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL8.CheckedChanged += new global::System.EventHandler(this.chkKPL8_CheckedChanged);
			this.chkKPL7.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL7.Location = new global::System.Drawing.Point(111, 102);
			this.chkKPL7.Name = "chkKPL7";
			this.chkKPL7.Size = new global::System.Drawing.Size(392, 20);
			this.chkKPL7.TabIndex = 33;
			this.chkKPL7.Text = "&7. Tri giác bất thường (ly bì hoặc kích thích)";
			this.chkKPL7.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKL3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKL3.Location = new global::System.Drawing.Point(111, 280);
			this.chkKL3.Name = "chkKL3";
			this.chkKL3.Size = new global::System.Drawing.Size(482, 20);
			this.chkKL3.TabIndex = 37;
			this.chkKL3.Text = "&Tạm hoãn tiêm chủng (Khi có bất kỳ một điểm bất thường tại các mục 2, 3, 4, 5, 6, 7)";
			this.chkKL3.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL6.Location = new global::System.Drawing.Point(111, 85);
			this.chkKPL6.Name = "chkKPL6";
			this.chkKPL6.Size = new global::System.Drawing.Size(462, 20);
			this.chkKPL6.TabIndex = 32;
			this.chkKPL6.Text = "&6. Nhịp thở, nghe phổi bất thường";
			this.chkKPL6.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKL2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKL2.Location = new global::System.Drawing.Point(111, 257);
			this.chkKL2.Name = "chkKL2";
			this.chkKL2.Size = new global::System.Drawing.Size(482, 20);
			this.chkKL2.TabIndex = 36;
			this.chkKL2.Text = "&Chống chỉ định tiêm chủng (Khi có điềm bất thường tại mục 1,8)";
			this.chkKL2.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL5.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL5.Location = new global::System.Drawing.Point(111, 68);
			this.chkKPL5.Name = "chkKPL5";
			this.chkKPL5.Size = new global::System.Drawing.Size(462, 20);
			this.chkKPL5.TabIndex = 31;
			this.chkKPL5.Text = "&5. Nghe tim bất thường";
			this.chkKPL5.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKL1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKL1.Location = new global::System.Drawing.Point(111, 235);
			this.chkKL1.Name = "chkKL1";
			this.chkKL1.Size = new global::System.Drawing.Size(482, 20);
			this.chkKL1.TabIndex = 35;
			this.chkKL1.Text = "Đủ điều kiện tiêm chủng ng&ay (Tất cả đều KHÔNG có điểm bất thường)";
			this.chkKL1.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL4.Location = new global::System.Drawing.Point(111, 52);
			this.chkKPL4.Name = "chkKPL4";
			this.chkKPL4.Size = new global::System.Drawing.Size(523, 20);
			this.chkKPL4.TabIndex = 30;
			this.chkKPL4.Text = "&4. Sốt/ Hạ thân nhiệt (Sốt: nhiệt độ ≥ 37,5oC; Hạ thân nhiệt: nhiệt độ ≤ 35,5oC";
			this.chkKPL4.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL2.Location = new global::System.Drawing.Point(111, 19);
			this.chkKPL2.Name = "chkKPL2";
			this.chkKPL2.Size = new global::System.Drawing.Size(523, 20);
			this.chkKPL2.TabIndex = 28;
			this.chkKPL2.Text = "&2. Đang mắc bệnh cấp tính hoặc bệnh mạn tính tiến triển";
			this.chkKPL2.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL1.Location = new global::System.Drawing.Point(111, 2);
			this.chkKPL1.Name = "chkKPL1";
			this.chkKPL1.Size = new global::System.Drawing.Size(523, 20);
			this.chkKPL1.TabIndex = 27;
			this.chkKPL1.Text = "&1. Sốc, phản ứng nặng sau lần tiêm chủng trước";
			this.chkKPL1.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtChanDoanKemTheo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoanKemTheo.Location = new global::System.Drawing.Point(332, 310);
			this.txtChanDoanKemTheo.MaxLength = 200;
			this.txtChanDoanKemTheo.Name = "txtChanDoanKemTheo";
			this.txtChanDoanKemTheo.Size = new global::System.Drawing.Size(11, 21);
			this.txtChanDoanKemTheo.TabIndex = 1;
			this.txtChanDoanKemTheo.TabStop = false;
			this.txtChanDoanKemTheo.Visible = false;
			this.vbLine1._FontColor = global::System.Drawing.Color.Black;
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.Black;
			this.vbLine1.Location = new global::System.Drawing.Point(4, 5);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(97, 22);
			this.vbLine1.TabIndex = 448;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Khám phân loại";
			this.vbLine2._FontColor = global::System.Drawing.Color.Navy;
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(1, 215);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(852, 20);
			this.vbLine2.TabIndex = 10;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Kết luận đủ điều kiện tiêm chủng?";
			this.tabPageChidinhThuoc.Controls.Add(this.pnltabkedon);
			this.tabPageChidinhThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabPageChidinhThuoc.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageChidinhThuoc.Name = "tabPageChidinhThuoc";
			this.tabPageChidinhThuoc.Size = new global::System.Drawing.Size(860, 468);
			this.tabPageChidinhThuoc.TabStop = true;
			this.tabPageChidinhThuoc.Text = "Kê Vắc xin (Nhấn F3)";
			this.pnltabkedon.Controls.Add(this.grdPresDetail);
			this.pnltabkedon.Controls.Add(this.pnlDonthuoc);
			this.pnltabkedon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnltabkedon.Location = new global::System.Drawing.Point(0, 0);
			this.pnltabkedon.Name = "pnltabkedon";
			this.pnltabkedon.Size = new global::System.Drawing.Size(860, 468);
			this.pnltabkedon.TabIndex = 21;
			this.grdPresDetail.AlternatingColors = true;
			this.grdPresDetail.ContextMenuStrip = this.ctxDelDrug;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout2;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.DynamicFiltering = true;
			this.grdPresDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPresDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RecordNavigator = true;
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPresDetail.Size = new global::System.Drawing.Size(860, 436);
			this.grdPresDetail.TabIndex = 2;
			this.grdPresDetail.TabStop = false;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Azure;
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.pnlDonthuoc.Controls.Add(this.cmdInbangke_1);
			this.pnlDonthuoc.Controls.Add(this.cmdPrintPres);
			this.pnlDonthuoc.Controls.Add(this.cmdDeletePres);
			this.pnlDonthuoc.Controls.Add(this.cmdUpdatePres);
			this.pnlDonthuoc.Controls.Add(this.cmdCreateNewPres);
			this.pnlDonthuoc.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlDonthuoc.Location = new global::System.Drawing.Point(0, 436);
			this.pnlDonthuoc.Name = "pnlDonthuoc";
			this.pnlDonthuoc.Size = new global::System.Drawing.Size(860, 32);
			this.pnlDonthuoc.TabIndex = 1;
			this.cmdInbangke_1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInbangke_1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInbangke_1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInbangke_1.Image");
			this.cmdInbangke_1.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInbangke_1.Location = new global::System.Drawing.Point(633, 3);
			this.cmdInbangke_1.Name = "cmdInbangke_1";
			this.cmdInbangke_1.Size = new global::System.Drawing.Size(165, 25);
			this.cmdInbangke_1.TabIndex = 4;
			this.cmdInbangke_1.Text = "In bảng kiểm";
			this.cmdInbangke_1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.uiTabPage2.Controls.Add(this.grdVTTH);
			this.uiTabPage2.Controls.Add(this.pnlVTTH);
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(600, 543);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.TabVisible = false;
			this.uiTabPage2.Text = "Kê VTTH";
			this.grdVTTH.AlternatingColors = true;
			this.grdVTTH.ContextMenuStrip = this.ctxDelDrug;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdVTTH_DesignTimeLayout.LayoutString");
			this.grdVTTH.DesignTimeLayout = gridEXLayout3;
			this.grdVTTH.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdVTTH.DynamicFiltering = true;
			this.grdVTTH.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdVTTH.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdVTTH.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdVTTH.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH.GroupByBoxVisible = false;
			this.grdVTTH.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdVTTH.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdVTTH.Location = new global::System.Drawing.Point(0, 0);
			this.grdVTTH.Name = "grdVTTH";
			this.grdVTTH.RecordNavigator = true;
			this.grdVTTH.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdVTTH.Size = new global::System.Drawing.Size(600, 511);
			this.grdVTTH.TabIndex = 24;
			this.grdVTTH.TabStop = false;
			this.grdVTTH.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdVTTH.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdVTTH.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdVTTH.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdVTTH.UseGroupRowSelector = true;
			this.grdVTTH.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlVTTH.Controls.Add(this.cmdInphieuVT);
			this.pnlVTTH.Controls.Add(this.cmdXoaphieuVT);
			this.pnlVTTH.Controls.Add(this.cmdSuaphieuVT);
			this.pnlVTTH.Controls.Add(this.cmdThemphieuVT);
			this.pnlVTTH.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlVTTH.Location = new global::System.Drawing.Point(0, 511);
			this.pnlVTTH.Name = "pnlVTTH";
			this.pnlVTTH.Size = new global::System.Drawing.Size(600, 32);
			this.pnlVTTH.TabIndex = 23;
			this.uiTabPage1.Controls.Add(this.panel2);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(600, 563);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Cấu hình";
			this.panel2.Controls.Add(this.cboLaserPrinters);
			this.panel2.Controls.Add(this.cboPrintPreviewDonthuoc);
			this.panel2.Controls.Add(this.cboA4Donthuoc);
			this.panel2.Controls.Add(this.label26);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.vbLine5);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(600, 563);
			this.panel2.TabIndex = 25;
			this.cboLaserPrinters.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLaserPrinters.FormattingEnabled = true;
			this.cboLaserPrinters.Location = new global::System.Drawing.Point(95, 32);
			this.cboLaserPrinters.Name = "cboLaserPrinters";
			this.cboLaserPrinters.Size = new global::System.Drawing.Size(273, 23);
			this.cboLaserPrinters.TabIndex = 445;
			this.cboPrintPreviewDonthuoc.BackColor = global::System.Drawing.Color.White;
			this.cboPrintPreviewDonthuoc.BorderStyle = global::Janus.Windows.UI.BorderStyle.Sunken;
			this.cboPrintPreviewDonthuoc.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPrintPreviewDonthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Xem trước khi in";
			uicomboBoxItem4.Value = "0";
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "In ngay";
			uicomboBoxItem5.Value = "1";
			this.cboPrintPreviewDonthuoc.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5
			});
			this.cboPrintPreviewDonthuoc.Location = new global::System.Drawing.Point(152, 59);
			this.cboPrintPreviewDonthuoc.Name = "cboPrintPreviewDonthuoc";
			this.cboPrintPreviewDonthuoc.Size = new global::System.Drawing.Size(216, 21);
			this.cboPrintPreviewDonthuoc.TabIndex = 434;
			this.cboPrintPreviewDonthuoc.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.cboPrintPreviewDonthuoc.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboA4Donthuoc.BackColor = global::System.Drawing.Color.White;
			this.cboA4Donthuoc.BorderStyle = global::Janus.Windows.UI.BorderStyle.Sunken;
			this.cboA4Donthuoc.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboA4Donthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "A4";
			uicomboBoxItem6.Value = "A4";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "A5";
			uicomboBoxItem7.Value = "A5";
			this.cboA4Donthuoc.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem6,
				uicomboBoxItem7
			});
			this.cboA4Donthuoc.Location = new global::System.Drawing.Point(95, 59);
			this.cboA4Donthuoc.Name = "cboA4Donthuoc";
			this.cboA4Donthuoc.Size = new global::System.Drawing.Size(55, 21);
			this.cboA4Donthuoc.TabIndex = 433;
			this.cboA4Donthuoc.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.cboA4Donthuoc.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label26.AutoSize = true;
			this.label26.Location = new global::System.Drawing.Point(7, 36);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(75, 15);
			this.label26.TabIndex = 446;
			this.label26.Text = "Chọn máy in";
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.Location = new global::System.Drawing.Point(15, 59);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(74, 21);
			this.label2.TabIndex = 432;
			this.label2.Text = "Khổ giấy";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine5._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine5.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine5.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine5.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine5.Location = new global::System.Drawing.Point(10, 6);
			this.vbLine5.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine5.Name = "vbLine5";
			this.vbLine5.Size = new global::System.Drawing.Size(617, 22);
			this.vbLine5.TabIndex = 454;
			this.vbLine5.TabStop = false;
			this.vbLine5.YourText = "Cấu hình đơn thuốc";
			this.grpFunction.Controls.Add(this.cmdLapphieuhenTC);
			this.grpFunction.Controls.Add(this.cmdChuyenPhong);
			this.grpFunction.Controls.Add(this.cmdUnlock);
			this.grpFunction.Controls.Add(this.cmdKecongtiem);
			this.grpFunction.Controls.Add(this.cmdBenhAnNgoaiTru);
			this.grpFunction.Controls.Add(this.cmdCauHinh);
			this.grpFunction.Controls.Add(this.cmdInbangke);
			this.grpFunction.Controls.Add(this.cmdSave);
			this.grpFunction.Controls.Add(this.cmdThamkhamConfig);
			this.grpFunction.Controls.Add(this.cmdChuyenVien);
			this.grpFunction.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grpFunction.Location = new global::System.Drawing.Point(0, 567);
			this.grpFunction.Name = "grpFunction";
			this.grpFunction.Size = new global::System.Drawing.Size(862, 51);
			this.grpFunction.TabIndex = 65;
			this.grpFunction.TabStop = false;
			this.cmdKecongtiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKecongtiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdKecongtiem.Image");
			this.cmdKecongtiem.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdKecongtiem.ImageVerticalAlignment = global::Janus.Windows.EditControls.ImageVerticalAlignment.Near;
			this.cmdKecongtiem.Location = new global::System.Drawing.Point(410, 12);
			this.cmdKecongtiem.Name = "cmdKecongtiem";
			this.cmdKecongtiem.Size = new global::System.Drawing.Size(129, 30);
			this.cmdKecongtiem.TabIndex = 589;
			this.cmdKecongtiem.Text = "Kê công tiêm";
			this.cmdKecongtiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdBenhAnNgoaiTru.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdBenhAnNgoaiTru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdBenhAnNgoaiTru.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdBenhAnNgoaiTru.Location = new global::System.Drawing.Point(903, -5);
			this.cmdBenhAnNgoaiTru.Name = "cmdBenhAnNgoaiTru";
			this.cmdBenhAnNgoaiTru.Size = new global::System.Drawing.Size(121, 44);
			this.cmdBenhAnNgoaiTru.TabIndex = 451;
			this.cmdBenhAnNgoaiTru.Text = "&Bệnh Án Ngoại Trú";
			this.cmdBenhAnNgoaiTru.Visible = false;
			this.cmdInbangke.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInbangke.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInbangke.Image");
			this.cmdInbangke.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInbangke.Location = new global::System.Drawing.Point(543, 12);
			this.cmdInbangke.Name = "cmdInbangke";
			this.cmdInbangke.Size = new global::System.Drawing.Size(129, 30);
			this.cmdInbangke.TabIndex = 52;
			this.cmdInbangke.Text = "In bảng kiểm";
			this.cmdInbangke.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdChuyenVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdChuyenVien.Enabled = false;
			this.cmdChuyenVien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdChuyenVien.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyenVien.Image");
			this.cmdChuyenVien.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdChuyenVien.Location = new global::System.Drawing.Point(11, 12);
			this.cmdChuyenVien.Name = "cmdChuyenVien";
			this.cmdChuyenVien.Size = new global::System.Drawing.Size(129, 30);
			this.cmdChuyenVien.TabIndex = 54;
			this.cmdChuyenVien.TabStop = false;
			this.cmdChuyenVien.Text = "Chuyển viện";
			this.cmdChuyenVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.pnlThongtinBNKCB.Controls.Add(this.dtpCreatedDate);
			this.pnlThongtinBNKCB.Controls.Add(this.txtBacsi);
			this.pnlThongtinBNKCB.Controls.Add(this.label12);
			this.pnlThongtinBNKCB.Controls.Add(this.label21);
			this.pnlThongtinBNKCB.Controls.Add(this.txtNguoiTiepNhan);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDepartment_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.txtHanTheBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPhongkham);
			this.pnlThongtinBNKCB.Controls.Add(this.txt_idchidinhphongkham);
			this.pnlThongtinBNKCB.Controls.Add(this.txtExam_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.label48);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTenDvuKham);
			this.pnlThongtinBNKCB.Controls.Add(this.label25);
			this.pnlThongtinBNKCB.Controls.Add(this.label5);
			this.pnlThongtinBNKCB.Controls.Add(this.vbLine4);
			this.pnlThongtinBNKCB.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlThongtinBNKCB.Location = new global::System.Drawing.Point(0, 0);
			this.pnlThongtinBNKCB.Name = "pnlThongtinBNKCB";
			this.pnlThongtinBNKCB.Size = new global::System.Drawing.Size(862, 75);
			this.pnlThongtinBNKCB.TabIndex = 0;
			this.pnlThongtinBNKCB.TabStop = true;
			this.dtpCreatedDate.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpCreatedDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpCreatedDate.DropDownCalendar.Name = "";
			this.dtpCreatedDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpCreatedDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtpCreatedDate.Location = new global::System.Drawing.Point(120, 22);
			this.dtpCreatedDate.Name = "dtpCreatedDate";
			this.dtpCreatedDate.ReadOnly = true;
			this.dtpCreatedDate.ShowUpDown = true;
			this.dtpCreatedDate.Size = new global::System.Drawing.Size(193, 21);
			this.dtpCreatedDate.TabIndex = 463;
			this.dtpCreatedDate.TabStop = false;
			this.dtpCreatedDate.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpCreatedDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtBacsi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBacsi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBacsi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBacsi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBacsi.AutoCompleteList");
			this.txtBacsi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBacsi.CaseSensitive = false;
			this.txtBacsi.CompareNoID = true;
			this.txtBacsi.DefaultCode = "-1";
			this.txtBacsi.DefaultID = "-1";
			this.txtBacsi.Drug_ID = null;
			this.txtBacsi.ExtraWidth = 0;
			this.txtBacsi.FillValueAfterSelect = false;
			this.txtBacsi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi.Location = new global::System.Drawing.Point(414, 23);
			this.txtBacsi.MaxHeight = 289;
			this.txtBacsi.MinTypedCharacters = 2;
			this.txtBacsi.MyCode = "-1";
			this.txtBacsi.MyID = "-1";
			this.txtBacsi.MyText = "";
			this.txtBacsi.Name = "txtBacsi";
			this.txtBacsi.RaiseEvent = true;
			this.txtBacsi.RaiseEventEnter = true;
			this.txtBacsi.RaiseEventEnterWhenEmpty = true;
			this.txtBacsi.SelectedIndex = -1;
			this.txtBacsi.Size = new global::System.Drawing.Size(439, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 15;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label12.Location = new global::System.Drawing.Point(683, 162);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(96, 15);
			this.label12.TabIndex = 432;
			this.label12.Text = "&Người tiếp nhận";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Visible = false;
			this.txtNguoiTiepNhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoiTiepNhan.BackColor = global::System.Drawing.Color.White;
			this.txtNguoiTiepNhan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtNguoiTiepNhan.Location = new global::System.Drawing.Point(771, 158);
			this.txtNguoiTiepNhan.Name = "txtNguoiTiepNhan";
			this.txtNguoiTiepNhan.ReadOnly = true;
			this.txtNguoiTiepNhan.Size = new global::System.Drawing.Size(404, 21);
			this.txtNguoiTiepNhan.TabIndex = 433;
			this.txtNguoiTiepNhan.TabStop = false;
			this.txtNguoiTiepNhan.Visible = false;
			this.txtDepartment_ID.BackColor = global::System.Drawing.Color.White;
			this.txtDepartment_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDepartment_ID.Location = new global::System.Drawing.Point(768, 180);
			this.txtDepartment_ID.Name = "txtDepartment_ID";
			this.txtDepartment_ID.ReadOnly = true;
			this.txtDepartment_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtDepartment_ID.TabIndex = 20;
			this.txtDepartment_ID.TabStop = false;
			this.txtDepartment_ID.Visible = false;
			this.txtHanTheBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtHanTheBHYT.Location = new global::System.Drawing.Point(606, 34);
			this.txtHanTheBHYT.Name = "txtHanTheBHYT";
			this.txtHanTheBHYT.Size = new global::System.Drawing.Size(11, 21);
			this.txtHanTheBHYT.TabIndex = 48;
			this.txtHanTheBHYT.TabStop = false;
			this.txtHanTheBHYT.Visible = false;
			this.txt_idchidinhphongkham.BackColor = global::System.Drawing.Color.White;
			this.txt_idchidinhphongkham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txt_idchidinhphongkham.Location = new global::System.Drawing.Point(634, 33);
			this.txt_idchidinhphongkham.Name = "txt_idchidinhphongkham";
			this.txt_idchidinhphongkham.Size = new global::System.Drawing.Size(19, 21);
			this.txt_idchidinhphongkham.TabIndex = 14;
			this.txt_idchidinhphongkham.TabStop = false;
			this.txt_idchidinhphongkham.Visible = false;
			this.txtExam_ID.BackColor = global::System.Drawing.Color.White;
			this.txtExam_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtExam_ID.Location = new global::System.Drawing.Point(618, 33);
			this.txtExam_ID.Name = "txtExam_ID";
			this.txtExam_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtExam_ID.TabIndex = 38;
			this.txtExam_ID.TabStop = false;
			this.txtExam_ID.Visible = false;
			this.vbLine4._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine4.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new global::System.Drawing.Point(11, 4);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(847, 22);
			this.vbLine4.TabIndex = 450;
			this.vbLine4.TabStop = false;
			this.vbLine4.YourText = "Thông tin khám";
			this.uiTabPage5.Location = new global::System.Drawing.Point(0, 0);
			this.uiTabPage5.Name = "uiTabPage5";
			this.uiTabPage5.Size = new global::System.Drawing.Size(0, 0);
			this.uiTabPage5.TabStop = true;
			this.ctxDelVTTH.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelVTTH
			});
			this.ctxDelVTTH.Name = "ctxDelDrug";
			this.ctxDelVTTH.Size = new global::System.Drawing.Size(235, 26);
			this.mnuDelVTTH.Name = "mnuDelVTTH";
			this.mnuDelVTTH.Size = new global::System.Drawing.Size(234, 22);
			this.mnuDelVTTH.Text = "Xóa Vật tư tiêu hao đang chọn";
			this.errorProvider1.ContainerControl = this;
			this.chkKPL9.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKPL9.Location = new global::System.Drawing.Point(111, 136);
			this.chkKPL9.Name = "chkKPL9";
			this.chkKPL9.Size = new global::System.Drawing.Size(293, 20);
			this.chkKPL9.TabIndex = 554;
			this.chkKPL9.Text = "&9. Cân nặng < 2000g";
			this.chkKPL9.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL9.CheckedChanged += new global::System.EventHandler(this.chkKPL9_CheckedChanged);
			this.chkKPL10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.chkKPL10.Location = new global::System.Drawing.Point(111, 165);
			this.chkKPL10.Name = "chkKPL10";
			this.chkKPL10.Size = new global::System.Drawing.Size(193, 20);
			this.chkKPL10.TabIndex = 555;
			this.chkKPL10.Text = "Mẹ đã xét nghiệm HbsAg";
			this.chkKPL10.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL10.CheckedChanged += new global::System.EventHandler(this.chkKPL10_CheckedChanged);
			this.lblketqua.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblketqua.Location = new global::System.Drawing.Point(327, 164);
			this.lblketqua.Name = "lblketqua";
			this.lblketqua.Size = new global::System.Drawing.Size(76, 21);
			this.lblketqua.TabIndex = 556;
			this.lblketqua.Text = "Kết quả:";
			this.lblketqua.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtketquahbsag._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtketquahbsag._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtketquahbsag._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtketquahbsag.AddValues = true;
			this.txtketquahbsag.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtketquahbsag.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtketquahbsag.AutoCompleteList");
			this.txtketquahbsag.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtketquahbsag.CaseSensitive = false;
			this.txtketquahbsag.CompareNoID = true;
			this.txtketquahbsag.DefaultCode = "-1";
			this.txtketquahbsag.DefaultID = "-1";
			this.txtketquahbsag.Drug_ID = null;
			this.txtketquahbsag.Enabled = false;
			this.txtketquahbsag.ExtraWidth = 0;
			this.txtketquahbsag.FillValueAfterSelect = false;
			this.txtketquahbsag.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtketquahbsag.LOAI_DANHMUC = "KETQUA_HBSAG";
			this.txtketquahbsag.Location = new global::System.Drawing.Point(404, 164);
			this.txtketquahbsag.MaxHeight = 150;
			this.txtketquahbsag.MinTypedCharacters = 2;
			this.txtketquahbsag.MyCode = "-1";
			this.txtketquahbsag.MyID = "-1";
			this.txtketquahbsag.Name = "txtketquahbsag";
			this.txtketquahbsag.RaiseEvent = false;
			this.txtketquahbsag.RaiseEventEnter = false;
			this.txtketquahbsag.RaiseEventEnterWhenEmpty = false;
			this.txtketquahbsag.SelectedIndex = -1;
			this.txtketquahbsag.Size = new global::System.Drawing.Size(443, 21);
			this.txtketquahbsag.splitChar = '@';
			this.txtketquahbsag.splitCharIDAndCode = '#';
			this.txtketquahbsag.TabIndex = 557;
			this.txtketquahbsag.TakeCode = false;
			this.txtketquahbsag.txtMyCode = null;
			this.txtketquahbsag.txtMyCode_Edit = null;
			this.txtketquahbsag.txtMyID = null;
			this.txtketquahbsag.txtMyID_Edit = null;
			this.txtketquahbsag.txtMyName = null;
			this.txtketquahbsag.txtMyName_Edit = null;
			this.txtketquahbsag.txtNext = null;
			this.chkKPL11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.chkKPL11.Location = new global::System.Drawing.Point(111, 188);
			this.chkKPL11.Name = "chkKPL11";
			this.chkKPL11.Size = new global::System.Drawing.Size(223, 20);
			this.chkKPL11.TabIndex = 558;
			this.chkKPL11.Text = "Đề nghị khám sàng lọc tại bệnh viện";
			this.chkKPL11.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkKPL11.CheckedChanged += new global::System.EventHandler(this.chkKPL11_CheckedChanged);
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(327, 187);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(76, 21);
			this.label11.TabIndex = 559;
			this.label11.Text = "+Lý do:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtlydosangloc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtlydosangloc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydosangloc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtlydosangloc.AddValues = true;
			this.txtlydosangloc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtlydosangloc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtlydosangloc.AutoCompleteList");
			this.txtlydosangloc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtlydosangloc.CaseSensitive = false;
			this.txtlydosangloc.CompareNoID = true;
			this.txtlydosangloc.DefaultCode = "-1";
			this.txtlydosangloc.DefaultID = "-1";
			this.txtlydosangloc.Drug_ID = null;
			this.txtlydosangloc.Enabled = false;
			this.txtlydosangloc.ExtraWidth = 0;
			this.txtlydosangloc.FillValueAfterSelect = false;
			this.txtlydosangloc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydosangloc.LOAI_DANHMUC = "LYDO_SANGLOC";
			this.txtlydosangloc.Location = new global::System.Drawing.Point(404, 188);
			this.txtlydosangloc.MaxHeight = 150;
			this.txtlydosangloc.MinTypedCharacters = 2;
			this.txtlydosangloc.MyCode = "-1";
			this.txtlydosangloc.MyID = "-1";
			this.txtlydosangloc.Name = "txtlydosangloc";
			this.txtlydosangloc.RaiseEvent = false;
			this.txtlydosangloc.RaiseEventEnter = false;
			this.txtlydosangloc.RaiseEventEnterWhenEmpty = false;
			this.txtlydosangloc.SelectedIndex = -1;
			this.txtlydosangloc.Size = new global::System.Drawing.Size(443, 21);
			this.txtlydosangloc.splitChar = '@';
			this.txtlydosangloc.splitCharIDAndCode = '#';
			this.txtlydosangloc.TabIndex = 560;
			this.txtlydosangloc.TakeCode = false;
			this.txtlydosangloc.txtMyCode = null;
			this.txtlydosangloc.txtMyCode_Edit = null;
			this.txtlydosangloc.txtMyID = null;
			this.txtlydosangloc.txtMyID_Edit = null;
			this.txtlydosangloc.txtMyName = null;
			this.txtlydosangloc.txtMyName_Edit = null;
			this.txtlydosangloc.txtNext = null;
			this.vbLine3._FontColor = global::System.Drawing.Color.Navy;
			this.vbLine3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine3.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new global::System.Drawing.Point(5, 144);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(852, 16);
			this.vbLine3.TabIndex = 561;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1264, 641);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Name = "frm_KCB_Thamkham_Tiemchung";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "KHÁM TIÊM CHỦNG";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			((global::System.ComponentModel.ISupportInitialize)this.grpSearch).EndInit();
			this.grpSearch.ResumeLayout(false);
			this.grpSearch.PerformLayout();
			this.ctxDelCLS.ResumeLayout(false);
			this.ctxDelDrug.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.pnlPatientInfor.ResumeLayout(false);
			this.pnlPatientInfor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.panel4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabDiagInfo).EndInit();
			this.tabDiagInfo.ResumeLayout(false);
			this.tabPageChanDoan.ResumeLayout(false);
			this.pnlKetluan.ResumeLayout(false);
			this.pnlKetluan.PerformLayout();
			this.pnlPhanungsautiem.ResumeLayout(false);
			this.pnlPhanungsautiem.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grbThongTinNhapVien).EndInit();
			this.grbThongTinNhapVien.ResumeLayout(false);
			this.grbThongTinNhapVien.PerformLayout();
			this.pnlother.ResumeLayout(false);
			this.pnlother.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.tabPageChidinhThuoc.ResumeLayout(false);
			this.pnltabkedon.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			this.pnlDonthuoc.ResumeLayout(false);
			this.uiTabPage2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH).EndInit();
			this.pnlVTTH.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.grpFunction.ResumeLayout(false);
			this.pnlThongtinBNKCB.ResumeLayout(false);
			this.pnlThongtinBNKCB.PerformLayout();
			this.ctxDelVTTH.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001E3C RID: 7740
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001E3D RID: 7741
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001E3E RID: 7742
		private global::Janus.Windows.EditControls.UIGroupBox grpSearch;

		// Token: 0x04001E3F RID: 7743
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001E40 RID: 7744
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04001E41 RID: 7745
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04001E42 RID: 7746
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001E43 RID: 7747
		private global::Janus.Windows.EditControls.UIRadioButton radChuaKham;

		// Token: 0x04001E44 RID: 7748
		private global::Janus.Windows.EditControls.UIRadioButton radDaKham;

		// Token: 0x04001E45 RID: 7749
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001E46 RID: 7750
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001E47 RID: 7751
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSoKham;

		// Token: 0x04001E48 RID: 7752
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04001E49 RID: 7753
		private global::System.Windows.Forms.LinkLabel cmdClear;

		// Token: 0x04001E4A RID: 7754
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04001E4B RID: 7755
		private global::System.Windows.Forms.ContextMenuStrip ctxDelCLS;

		// Token: 0x04001E4C RID: 7756
		private global::System.Windows.Forms.ToolStripMenuItem mnuDeleteCLS;

		// Token: 0x04001E4D RID: 7757
		private global::System.Windows.Forms.ContextMenuStrip ctxDelDrug;

		// Token: 0x04001E4E RID: 7758
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelDrug;

		// Token: 0x04001E4F RID: 7759
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04001E50 RID: 7760
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001E51 RID: 7761
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04001E52 RID: 7762
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001E53 RID: 7763
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04001E54 RID: 7764
		private global::Janus.Windows.UI.Tab.UITab tabDiagInfo;

		// Token: 0x04001E55 RID: 7765
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChanDoan;

		// Token: 0x04001E56 RID: 7766
		private global::System.Windows.Forms.Panel pnlKetluan;

		// Token: 0x04001E57 RID: 7767
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04001E58 RID: 7768
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChanDoanKemTheo;

		// Token: 0x04001E59 RID: 7769
		private global::Janus.Windows.EditControls.UIGroupBox grbThongTinNhapVien;

		// Token: 0x04001E5A RID: 7770
		private global::System.Windows.Forms.Button cmdTimKiemKhoaNoiTru;

		// Token: 0x04001E5B RID: 7771
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIdKhoaNoiTru;

		// Token: 0x04001E5C RID: 7772
		private global::System.Windows.Forms.TextBox txtKhoaNoiTru;

		// Token: 0x04001E5D RID: 7773
		private global::System.Windows.Forms.Label label29;

		// Token: 0x04001E5E RID: 7774
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayNhapVien;

		// Token: 0x04001E5F RID: 7775
		private global::System.Windows.Forms.TextBox txtPatientDept_ID;

		// Token: 0x04001E60 RID: 7776
		private global::Janus.Windows.EditControls.UICheckBox chkDaThucHien;

		// Token: 0x04001E61 RID: 7777
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04001E62 RID: 7778
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChidinhThuoc;

		// Token: 0x04001E63 RID: 7779
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04001E64 RID: 7780
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001E65 RID: 7781
		private global::Janus.Windows.EditControls.UIButton cmdThamkhamConfig;

		// Token: 0x04001E66 RID: 7782
		private global::System.Windows.Forms.ComboBox cboLaserPrinters;

		// Token: 0x04001E67 RID: 7783
		private global::Janus.Windows.EditControls.UIComboBox cboPrintPreviewDonthuoc;

		// Token: 0x04001E68 RID: 7784
		private global::Janus.Windows.EditControls.UIComboBox cboA4Donthuoc;

		// Token: 0x04001E69 RID: 7785
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04001E6A RID: 7786
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001E6B RID: 7787
		private global::System.Windows.Forms.GroupBox grpFunction;

		// Token: 0x04001E6C RID: 7788
		private global::Janus.Windows.EditControls.UIButton cmdBenhAnNgoaiTru;

		// Token: 0x04001E6D RID: 7789
		private global::Janus.Windows.EditControls.UIButton cmdKETTHUC;

		// Token: 0x04001E6E RID: 7790
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001E6F RID: 7791
		private global::System.Windows.Forms.Panel pnlThongtinBNKCB;

		// Token: 0x04001E70 RID: 7792
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhongkham;

		// Token: 0x04001E71 RID: 7793
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x04001E72 RID: 7794
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04001E73 RID: 7795
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x04001E74 RID: 7796
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04001E75 RID: 7797
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x04001E76 RID: 7798
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04001E77 RID: 7799
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNguoiTiepNhan;

		// Token: 0x04001E78 RID: 7800
		private global::System.Windows.Forms.Label lblSOkham;

		// Token: 0x04001E79 RID: 7801
		private global::System.Windows.Forms.Label txtReg_ID;

		// Token: 0x04001E7A RID: 7802
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenDvuKham;

		// Token: 0x04001E7B RID: 7803
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001E7C RID: 7804
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04001E7D RID: 7805
		internal global::System.Windows.Forms.Label label25;

		// Token: 0x04001E7E RID: 7806
		private global::System.Windows.Forms.Label label48;

		// Token: 0x04001E7F RID: 7807
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04001E80 RID: 7808
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04001E81 RID: 7809
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartment_ID;

		// Token: 0x04001E82 RID: 7810
		private global::Janus.Windows.GridEX.EditControls.EditBox txtHanTheBHYT;

		// Token: 0x04001E83 RID: 7811
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04001E84 RID: 7812
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHTT;

		// Token: 0x04001E85 RID: 7813
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04001E86 RID: 7814
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x04001E87 RID: 7815
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04001E88 RID: 7816
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x04001E89 RID: 7817
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04001E8A RID: 7818
		private global::Janus.Windows.GridEX.EditControls.EditBox txt_idchidinhphongkham;

		// Token: 0x04001E8B RID: 7819
		private global::Janus.Windows.GridEX.EditControls.EditBox txtExam_ID;

		// Token: 0x04001E8C RID: 7820
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001E8D RID: 7821
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04001E8E RID: 7822
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04001E8F RID: 7823
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x04001E90 RID: 7824
		private global::System.Windows.Forms.Panel pnltabkedon;

		// Token: 0x04001E91 RID: 7825
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x04001E92 RID: 7826
		private global::System.Windows.Forms.Panel pnlDonthuoc;

		// Token: 0x04001E93 RID: 7827
		private global::Janus.Windows.EditControls.UIButton cmdPrintPres;

		// Token: 0x04001E94 RID: 7828
		private global::Janus.Windows.EditControls.UIButton cmdDeletePres;

		// Token: 0x04001E95 RID: 7829
		private global::Janus.Windows.EditControls.UIButton cmdUpdatePres;

		// Token: 0x04001E96 RID: 7830
		private global::Janus.Windows.EditControls.UIButton cmdCreateNewPres;

		// Token: 0x04001E97 RID: 7831
		private global::VNS.UCs.VBLine vbLine5;

		// Token: 0x04001E98 RID: 7832
		private global::System.Windows.Forms.Panel pnlother;

		// Token: 0x04001E99 RID: 7833
		private global::Janus.Windows.EditControls.UIButton cmdUnlock;

		// Token: 0x04001E9A RID: 7834
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001E9B RID: 7835
		private global::Janus.Windows.EditControls.UIButton cmdChuyenPhong;

		// Token: 0x04001E9C RID: 7836
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhethanBHYT;

		// Token: 0x04001E9D RID: 7837
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04001E9E RID: 7838
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x04001E9F RID: 7839
		private global::System.Windows.Forms.Panel pnlVTTH;

		// Token: 0x04001EA0 RID: 7840
		private global::Janus.Windows.EditControls.UIButton cmdInphieuVT;

		// Token: 0x04001EA1 RID: 7841
		private global::Janus.Windows.EditControls.UIButton cmdXoaphieuVT;

		// Token: 0x04001EA2 RID: 7842
		private global::Janus.Windows.EditControls.UIButton cmdSuaphieuVT;

		// Token: 0x04001EA3 RID: 7843
		private global::Janus.Windows.EditControls.UIButton cmdThemphieuVT;

		// Token: 0x04001EA4 RID: 7844
		private global::Janus.Windows.GridEX.GridEX grdVTTH;

		// Token: 0x04001EA5 RID: 7845
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage5;

		// Token: 0x04001EA6 RID: 7846
		private global::System.Windows.Forms.ContextMenuStrip ctxDelVTTH;

		// Token: 0x04001EA7 RID: 7847
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelVTTH;

		// Token: 0x04001EA8 RID: 7848
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04001EA9 RID: 7849
		private global::System.Windows.Forms.ToolStripMenuItem mnuShowResult;

		// Token: 0x04001EAA RID: 7850
		private global::System.Windows.Forms.Label label40;

		// Token: 0x04001EAB RID: 7851
		private global::System.Windows.Forms.Label label34;

		// Token: 0x04001EAC RID: 7852
		private global::System.Windows.Forms.Panel pnlPatientInfor;

		// Token: 0x04001EAD RID: 7853
		private global::System.Windows.Forms.Label label41;

		// Token: 0x04001EAE RID: 7854
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001EAF RID: 7855
		private global::System.Windows.Forms.Label label42;

		// Token: 0x04001EB0 RID: 7856
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04001EB1 RID: 7857
		private global::Janus.Windows.EditControls.UIButton cmdLuuChandoan;

		// Token: 0x04001EB2 RID: 7858
		private global::Janus.Windows.EditControls.UICheckBox chkKPL8;

		// Token: 0x04001EB3 RID: 7859
		private global::Janus.Windows.EditControls.UICheckBox chkKPL7;

		// Token: 0x04001EB4 RID: 7860
		private global::Janus.Windows.EditControls.UICheckBox chkKPL6;

		// Token: 0x04001EB5 RID: 7861
		private global::Janus.Windows.EditControls.UICheckBox chkKPL5;

		// Token: 0x04001EB6 RID: 7862
		private global::Janus.Windows.EditControls.UICheckBox chkKPL4;

		// Token: 0x04001EB7 RID: 7863
		private global::Janus.Windows.EditControls.UICheckBox chkKPL3;

		// Token: 0x04001EB8 RID: 7864
		private global::Janus.Windows.EditControls.UICheckBox chkKPL2;

		// Token: 0x04001EB9 RID: 7865
		private global::Janus.Windows.EditControls.UICheckBox chkKPL1;

		// Token: 0x04001EBA RID: 7866
		private global::Janus.Windows.EditControls.UICheckBox chkKL3;

		// Token: 0x04001EBB RID: 7867
		private global::Janus.Windows.EditControls.UICheckBox chkKL2;

		// Token: 0x04001EBC RID: 7868
		private global::Janus.Windows.EditControls.UICheckBox chkKL1;

		// Token: 0x04001EBD RID: 7869
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKet_Luan;

		// Token: 0x04001EBE RID: 7870
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04001EBF RID: 7871
		private global::System.Windows.Forms.Label lblKetluan;

		// Token: 0x04001EC0 RID: 7872
		private global::Janus.Windows.EditControls.UIButton cmdChuyenVien;

		// Token: 0x04001EC1 RID: 7873
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtPhanungSautiem;

		// Token: 0x04001EC2 RID: 7874
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04001EC3 RID: 7875
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;

		// Token: 0x04001EC4 RID: 7876
		private global::Janus.Windows.EditControls.UICheckBox chkKPL_Daochon;

		// Token: 0x04001EC5 RID: 7877
		private global::Janus.Windows.EditControls.UICheckBox chkKL_Daochon;

		// Token: 0x04001EC6 RID: 7878
		private global::Janus.Windows.EditControls.UICheckBox chkKL_All;

		// Token: 0x04001EC7 RID: 7879
		private global::Janus.Windows.EditControls.UICheckBox chkKPL_All;

		// Token: 0x04001EC8 RID: 7880
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtVacxin;

		// Token: 0x04001EC9 RID: 7881
		private global::Janus.Windows.EditControls.UICheckBox chkPhanungVacxin;

		// Token: 0x04001ECA RID: 7882
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001ECB RID: 7883
		private global::System.Windows.Forms.Panel pnlPhanungsautiem;

		// Token: 0x04001ECC RID: 7884
		private global::Janus.Windows.EditControls.UIButton cmdChuatiem;

		// Token: 0x04001ECD RID: 7885
		private global::Janus.Windows.EditControls.UIButton cmdDatiem;

		// Token: 0x04001ECE RID: 7886
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu;

		// Token: 0x04001ECF RID: 7887
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem;

		// Token: 0x04001ED0 RID: 7888
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04001ED1 RID: 7889
		private global::System.Windows.Forms.TextBox txtMuithu;

		// Token: 0x04001ED2 RID: 7890
		private global::Janus.Windows.EditControls.UICheckBox chkHennhaclai;

		// Token: 0x04001ED3 RID: 7891
		private global::Janus.Windows.EditControls.UIButton cmdInbangke;

		// Token: 0x04001ED4 RID: 7892
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04001ED5 RID: 7893
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKQ;

		// Token: 0x04001ED6 RID: 7894
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtHuongdieutri;

		// Token: 0x04001ED7 RID: 7895
		private global::Janus.Windows.EditControls.UIButton cmdInbangke_1;

		// Token: 0x04001ED8 RID: 7896
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydotiem;

		// Token: 0x04001ED9 RID: 7897
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x04001EDA RID: 7898
		private global::Janus.Windows.EditControls.UICheckBox chkNgaytiem;

		// Token: 0x04001EDB RID: 7899
		private global::Janus.Windows.EditControls.UIButton cmdKecongtiem;

		// Token: 0x04001EDC RID: 7900
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtChongchidinhkhac;

		// Token: 0x04001EDD RID: 7901
		private global::Janus.Windows.EditControls.UIButton cmdLapphieuhenTC;

		// Token: 0x04001EDE RID: 7902
		private global::Janus.Windows.EditControls.UIButton cmdNewPatient;

		// Token: 0x04001EDF RID: 7903
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpCreatedDate;

		// Token: 0x04001EE0 RID: 7904
		private global::Janus.Windows.EditControls.UIComboBox cboPhongKhamNgoaiTru;

		// Token: 0x04001EE1 RID: 7905
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTenBN;

		// Token: 0x04001EE2 RID: 7906
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaysudung;

		// Token: 0x04001EE3 RID: 7907
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpHennhaclai;

		// Token: 0x04001EE4 RID: 7908
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001EE5 RID: 7909
		private global::MaskedTextBox.MaskedTextBox txtChieucao;

		// Token: 0x04001EE6 RID: 7910
		private global::MaskedTextBox.MaskedTextBox txtCannang;

		// Token: 0x04001EE7 RID: 7911
		private global::System.Windows.Forms.Label label50;

		// Token: 0x04001EE8 RID: 7912
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtibm;

		// Token: 0x04001EE9 RID: 7913
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhietDo;

		// Token: 0x04001EEA RID: 7914
		private global::System.Windows.Forms.Label label32;

		// Token: 0x04001EEB RID: 7915
		private global::System.Windows.Forms.Label label37;

		// Token: 0x04001EEC RID: 7916
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04001EED RID: 7917
		private global::Janus.Windows.EditControls.UICheckBox chkKPL9;

		// Token: 0x04001EEE RID: 7918
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtketquahbsag;

		// Token: 0x04001EEF RID: 7919
		private global::System.Windows.Forms.Label lblketqua;

		// Token: 0x04001EF0 RID: 7920
		private global::Janus.Windows.EditControls.UICheckBox chkKPL10;

		// Token: 0x04001EF1 RID: 7921
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtlydosangloc;

		// Token: 0x04001EF2 RID: 7922
		private global::Janus.Windows.EditControls.UICheckBox chkKPL11;

		// Token: 0x04001EF3 RID: 7923
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04001EF4 RID: 7924
		private global::VNS.UCs.VBLine vbLine3;
	}
}
