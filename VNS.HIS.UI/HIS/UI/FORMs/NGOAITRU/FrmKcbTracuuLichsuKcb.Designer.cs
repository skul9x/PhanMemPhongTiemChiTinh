namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CF RID: 207
	public partial class FrmKcbTracuuLichsuKcb : global::System.Windows.Forms.Form
	{
		// Token: 0x060012D8 RID: 4824 RVA: 0x0025036C File Offset: 0x0024E56C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x002503A4 File Offset: 0x0024E5A4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.FrmKcbTracuuLichsuKcb));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference2 = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout6 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout7 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout8 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.grpSearch = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.txtBacsikham = new global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtTheBHYT = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtIdBenhnhan = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtmaluotkham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtTenBN = new global::System.Windows.Forms.TextBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.ctxDelCLS = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDeleteCLS = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuxemketqua = new global::System.Windows.Forms.ToolStripMenuItem();
			this.ctxDelDrug = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelDrug = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grdAssignDetail = new global::Janus.Windows.GridEX.GridEX();
			this.lblSOkham = new global::System.Windows.Forms.Label();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.cmdInphieuhen = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLuuChandoan = new global::Janus.Windows.EditControls.UIButton();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.grdLuotkham = new global::Janus.Windows.GridEX.GridEX();
			this.grbRegs = new global::System.Windows.Forms.GroupBox();
			this.grdRegExam = new global::Janus.Windows.GridEX.GridEX();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.tabDiagInfo = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPageChanDoan = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlKetluan = new global::System.Windows.Forms.Panel();
			this.txtSoNgayHen = new global::MaskedTextBox.MaskedTextBox();
			this.label33 = new global::System.Windows.Forms.Label();
			this.txtHuongdieutri = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtKet_Luan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtChanDoan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtPatientDept_ID = new global::System.Windows.Forms.TextBox();
			this.dtNgayNhapVien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.txtChanDoanKemTheo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grbThongTinNhapVien = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdTimKiemKhoaNoiTru = new global::System.Windows.Forms.Button();
			this.txtIdKhoaNoiTru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKhoaNoiTru = new global::System.Windows.Forms.TextBox();
			this.label29 = new global::System.Windows.Forms.Label();
			this.cmdHistory = new global::Janus.Windows.EditControls.UIButton();
			this.txtReg_ID = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.nmrSongayDT = new global::System.Windows.Forms.NumericUpDown();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtTenBenhPhu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdAddMaBenhPhu = new global::Janus.Windows.EditControls.UIButton();
			this.grd_ICD = new global::Janus.Windows.GridEX.GridEX();
			this.txtMaBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label38 = new global::System.Windows.Forms.Label();
			this.label46 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtMaBenhphu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.pnlother = new global::System.Windows.Forms.Panel();
			this.txtNhommau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtHa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtNhietDo = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNhipTho = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNhipTim = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMach = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label35 = new global::System.Windows.Forms.Label();
			this.label32 = new global::System.Windows.Forms.Label();
			this.label36 = new global::System.Windows.Forms.Label();
			this.txtCannang = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtChieucao = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label37 = new global::System.Windows.Forms.Label();
			this.label39 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label31 = new global::System.Windows.Forms.Label();
			this.tabPageChiDinhCLS = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox6 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.tabKetQua = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage4 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox7 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKetQua = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox8 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdKetQuaXN = new global::System.Windows.Forms.LinkLabel();
			this.uiTabPage5 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox9 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKetQuaCLS = new global::Janus.Windows.GridEX.GridEX();
			this.pnlChidinh = new global::System.Windows.Forms.Panel();
			this.tabPageChidinhThuoc = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnltabkedon = new global::System.Windows.Forms.Panel();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.pnlThongtinBNKCB = new global::System.Windows.Forms.Panel();
			this.label28 = new global::System.Windows.Forms.Label();
			this.txtSoBa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label27 = new global::System.Windows.Forms.Label();
			this.editBox1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.editBox2 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtTrangthaiNoitru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtTrangthaiNgoaitru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblGiuong = new global::System.Windows.Forms.Label();
			this.lblBuong = new global::System.Windows.Forms.Label();
			this.lblKhoaDieutri = new global::System.Windows.Forms.Label();
			this.txtGiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKhoaDieuTri = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtpNgayhethanBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label17 = new global::System.Windows.Forms.Label();
			this.cboDoctorAssign = new global::System.Windows.Forms.ComboBox();
			this.txtPhongkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtNguoiTiepNhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenDvuKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.dtpCreatedDate = new global::System.Windows.Forms.DateTimePicker();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label48 = new global::System.Windows.Forms.Label();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtNgheNghiep = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtDepartment_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtHanTheBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBHTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txt_idchidinhphongkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtExam_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine4 = new global::VNS.UCs.VBLine();
			((global::System.ComponentModel.ISupportInitialize)this.grpSearch).BeginInit();
			this.grpSearch.SuspendLayout();
			this.ctxDelCLS.SuspendLayout();
			this.ctxDelDrug.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).BeginInit();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdLuotkham).BeginInit();
			this.grbRegs.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdRegExam).BeginInit();
			this.panel4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabDiagInfo).BeginInit();
			this.tabDiagInfo.SuspendLayout();
			this.tabPageChanDoan.SuspendLayout();
			this.pnlKetluan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grbThongTinNhapVien).BeginInit();
			this.grbThongTinNhapVien.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrSongayDT).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).BeginInit();
			this.pnlother.SuspendLayout();
			this.tabPageChiDinhCLS.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox6).BeginInit();
			this.uiGroupBox6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabKetQua).BeginInit();
			this.tabKetQua.SuspendLayout();
			this.uiTabPage4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).BeginInit();
			this.uiGroupBox7.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKetQua).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox8).BeginInit();
			this.uiGroupBox8.SuspendLayout();
			this.uiTabPage5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox9).BeginInit();
			this.uiGroupBox9.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKetQuaCLS).BeginInit();
			this.pnlChidinh.SuspendLayout();
			this.tabPageChidinhThuoc.SuspendLayout();
			this.pnltabkedon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			this.pnlThongtinBNKCB.SuspendLayout();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 706);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "F1: Khám và kết luận";
			uistatusBarPanel.Width = 129;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "F2: Chỉ định CLS";
			uistatusBarPanel2.Width = 106;
			uistatusBarPanel3.Alignment = global::System.Windows.Forms.HorizontalAlignment.Center;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "F3: kê đơn thuốc";
			uistatusBarPanel3.Width = 105;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Ctrl+S: Lưu và kết thúc khám";
			uistatusBarPanel4.Width = 169;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Ctrl+P: In tóm tắt điều trị ngoại trú";
			uistatusBarPanel5.Width = 195;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.Key = "";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "Ctrl+B: Làm bệnh án";
			uistatusBarPanel6.Width = 127;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1113, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.grpSearch.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpSearch.Controls.Add(this.label26);
			this.grpSearch.Controls.Add(this.txtBacsikham);
			this.grpSearch.Controls.Add(this.label6);
			this.grpSearch.Controls.Add(this.txtTheBHYT);
			this.grpSearch.Controls.Add(this.label2);
			this.grpSearch.Controls.Add(this.txtIdBenhnhan);
			this.grpSearch.Controls.Add(this.txtmaluotkham);
			this.grpSearch.Controls.Add(this.label3);
			this.grpSearch.Controls.Add(this.txtTenBN);
			this.grpSearch.Controls.Add(this.cmdSearch);
			this.grpSearch.Controls.Add(this.chkByDate);
			this.grpSearch.Controls.Add(this.dtToDate);
			this.grpSearch.Controls.Add(this.dtFromDate);
			this.grpSearch.Controls.Add(this.label14);
			this.grpSearch.Controls.Add(this.label1);
			this.grpSearch.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpSearch.Location = new global::System.Drawing.Point(0, 0);
			this.grpSearch.Name = "grpSearch";
			this.grpSearch.Size = new global::System.Drawing.Size(365, 189);
			this.grpSearch.TabIndex = 100;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label26.Location = new global::System.Drawing.Point(0, 125);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(86, 23);
			this.label26.TabIndex = 80;
			this.label26.Text = "Bác sĩ khám:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBacsikham._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtBacsikham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsikham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBacsikham.AutoCompleteList");
			this.txtBacsikham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBacsikham.CaseSensitive = false;
			this.txtBacsikham.CompareNoID = true;
			this.txtBacsikham.DefaultCode = "-1";
			this.txtBacsikham.DefaultID = "-1";
			this.txtBacsikham.Drug_ID = null;
			this.txtBacsikham.ExtraWidth = 0;
			this.txtBacsikham.FillValueAfterSelect = false;
			this.txtBacsikham.LOAI_NHANVIEN = null;
			this.txtBacsikham.Location = new global::System.Drawing.Point(92, 125);
			this.txtBacsikham.MaxHeight = -1;
			this.txtBacsikham.MinTypedCharacters = 2;
			this.txtBacsikham.MyCode = "-1";
			this.txtBacsikham.MyID = "-1";
			this.txtBacsikham.Name = "txtBacsikham";
			this.txtBacsikham.RaiseEvent = false;
			this.txtBacsikham.RaiseEventEnter = false;
			this.txtBacsikham.RaiseEventEnterWhenEmpty = false;
			this.txtBacsikham.SelectedIndex = -1;
			this.txtBacsikham.Size = new global::System.Drawing.Size(264, 21);
			this.txtBacsikham.splitChar = '@';
			this.txtBacsikham.splitCharIDAndCode = '#';
			this.txtBacsikham.TabIndex = 7;
			this.txtBacsikham.TakeCode = false;
			this.txtBacsikham.txtMyCode = null;
			this.txtBacsikham.txtMyCode_Edit = null;
			this.txtBacsikham.txtMyID = null;
			this.txtBacsikham.txtMyID_Edit = null;
			this.txtBacsikham.txtMyName = null;
			this.txtBacsikham.txtMyName_Edit = null;
			this.txtBacsikham.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label6.Location = new global::System.Drawing.Point(0, 99);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(86, 23);
			this.label6.TabIndex = 78;
			this.label6.Text = "Mã thẻ BHYT:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTheBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtTheBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTheBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTheBHYT.Location = new global::System.Drawing.Point(92, 99);
			this.txtTheBHYT.MaxLength = 255;
			this.txtTheBHYT.Name = "txtTheBHYT";
			this.txtTheBHYT.Size = new global::System.Drawing.Size(264, 21);
			this.txtTheBHYT.TabIndex = 6;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.Location = new global::System.Drawing.Point(0, 45);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(86, 23);
			this.label2.TabIndex = 76;
			this.label2.Text = "ID Bệnh nhân:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIdBenhnhan.BackColor = global::System.Drawing.Color.White;
			this.txtIdBenhnhan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdBenhnhan.Location = new global::System.Drawing.Point(92, 46);
			this.txtIdBenhnhan.Name = "txtIdBenhnhan";
			this.txtIdBenhnhan.Numeric = true;
			this.txtIdBenhnhan.Size = new global::System.Drawing.Size(67, 21);
			this.txtIdBenhnhan.TabIndex = 3;
			this.txtIdBenhnhan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtIdBenhnhan, "Có thể gõ số thứ tự khám ghi trên phiếu và nhấn Enter để tìm kiếm(phím tắt F4)");
			this.txtmaluotkham.BackColor = global::System.Drawing.Color.White;
			this.txtmaluotkham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtmaluotkham.Location = new global::System.Drawing.Point(246, 47);
			this.txtmaluotkham.Name = "txtmaluotkham";
			this.txtmaluotkham.Numeric = true;
			this.txtmaluotkham.Size = new global::System.Drawing.Size(110, 21);
			this.txtmaluotkham.TabIndex = 4;
			this.txtmaluotkham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtmaluotkham, "Có thể gõ số thứ tự khám ghi trên phiếu và nhấn Enter để tìm kiếm(phím tắt F4)");
			this.txtmaluotkham.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtPatient_Code_KeyDown);
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(0, 72);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(86, 23);
			this.label3.TabIndex = 69;
			this.label3.Text = "Tên BN:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenBN.BackColor = global::System.Drawing.Color.White;
			this.txtTenBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBN.Location = new global::System.Drawing.Point(92, 72);
			this.txtTenBN.MaxLength = 255;
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.Size = new global::System.Drawing.Size(264, 21);
			this.txtTenBN.TabIndex = 5;
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdSearch.Location = new global::System.Drawing.Point(92, 152);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(257, 33);
			this.cmdSearch.TabIndex = 8;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Nhấn Ctrl+F thực hiện tìm thông tin bệnh nhân");
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkByDate.Location = new global::System.Drawing.Point(15, 19);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(71, 23);
			this.chkByDate.TabIndex = 0;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.SetToolTip(this.chkByDate, "Nếu bỏ chọn ngày hệ thống tự động tìm dữ liệu trong vòng 1 tuần tính từ ngày hiện tại về trước đó");
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtToDate.Location = new global::System.Drawing.Point(246, 19);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(110, 21);
			this.dtToDate.TabIndex = 2;
			this.dtToDate.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtFromDate.Location = new global::System.Drawing.Point(92, 19);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(114, 21);
			this.dtFromDate.TabIndex = 1;
			this.dtFromDate.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label14.Location = new global::System.Drawing.Point(211, 22);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(32, 15);
			this.label14.TabIndex = 74;
			this.label14.Text = "đến";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(158, 46);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(86, 23);
			this.label1.TabIndex = 73;
			this.label1.Text = "Mã lượt khám:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.ctxDelCLS.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDeleteCLS,
				this.mnuxemketqua
			});
			this.ctxDelCLS.Name = "ctxDelCLS";
			this.ctxDelCLS.Size = new global::System.Drawing.Size(224, 48);
			this.mnuDeleteCLS.CheckOnClick = true;
			this.mnuDeleteCLS.Name = "mnuDeleteCLS";
			this.mnuDeleteCLS.Size = new global::System.Drawing.Size(223, 22);
			this.mnuDeleteCLS.Text = "Xóa chỉ định CLS đang chọn";
			this.mnuxemketqua.CheckOnClick = true;
			this.mnuxemketqua.Name = "mnuxemketqua";
			this.mnuxemketqua.Size = new global::System.Drawing.Size(223, 22);
			this.mnuxemketqua.Text = "Xem kết quả CLS";
			this.mnuxemketqua.Click += new global::System.EventHandler(this.mnuxemketqua_Click);
			this.ctxDelDrug.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelDrug
			});
			this.ctxDelDrug.Name = "ctxDelDrug";
			this.ctxDelDrug.Size = new global::System.Drawing.Size(189, 26);
			this.mnuDelDrug.Name = "mnuDelDrug";
			this.mnuDelDrug.Size = new global::System.Drawing.Size(188, 22);
			this.mnuDelDrug.Text = "Xóa thuốc đang chọn";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(106, 8);
			this.txtPatient_Code.MaxLength = 8;
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.ReadOnly = true;
			this.txtPatient_Code.Size = new global::System.Drawing.Size(71, 21);
			this.txtPatient_Code.TabIndex = 0;
			this.txtPatient_Code.TabStop = false;
			this.txtPatient_Code.Text = "14023674";
			this.txtPatient_Code.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtPatient_Code, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F2)");
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdAssignDetail.AlternatingColors = true;
			this.grdAssignDetail.ContextMenuStrip = this.ctxDelCLS;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdAssignDetail_DesignTimeLayout.LayoutString");
			this.grdAssignDetail.DesignTimeLayout = gridEXLayout;
			this.grdAssignDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdAssignDetail.DynamicFiltering = true;
			this.grdAssignDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdAssignDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdAssignDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdAssignDetail.GroupByBoxVisible = false;
			this.grdAssignDetail.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdAssignDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdAssignDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdAssignDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdAssignDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdAssignDetail.Name = "grdAssignDetail";
			this.grdAssignDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdAssignDetail.Size = new global::System.Drawing.Size(647, 429);
			this.grdAssignDetail.TabIndex = 253;
			this.toolTip1.SetToolTip(this.grdAssignDetail, "Nhấn chuột phải để xóa từng chi tiết cận lâm sàng đang chọn");
			this.grdAssignDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.lblSOkham.BackColor = global::System.Drawing.Color.SteelBlue;
			this.lblSOkham.Font = new global::System.Drawing.Font("Arial", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblSOkham.ForeColor = global::System.Drawing.Color.White;
			this.lblSOkham.Location = new global::System.Drawing.Point(637, 7);
			this.lblSOkham.Name = "lblSOkham";
			this.lblSOkham.Size = new global::System.Drawing.Size(105, 71);
			this.lblSOkham.TabIndex = 1;
			this.lblSOkham.Text = "0";
			this.lblSOkham.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.toolTip1.SetToolTip(this.lblSOkham, "Số thứ tự chờ khám chữa bệnh của Bệnh nhân");
			this.lblMessage.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.lblMessage.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.Location = new global::System.Drawing.Point(0, 407);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(746, 29);
			this.lblMessage.TabIndex = 451;
			this.lblMessage.Text = "In phôi BHYT bởi Nguyễn Thu Hằng lúc 01/01/2050 19:17:26";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.toolTip1.SetToolTip(this.lblMessage, "Hiển thị này cho biết đối tượng Bệnh nhân BHYT này đã được in phôi nên bạn không được quyền thao tác nữa");
			this.lblMessage.Visible = false;
			this.cmdInphieuhen.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInphieuhen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphieuhen.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieuhen.Image");
			this.cmdInphieuhen.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphieuhen.Location = new global::System.Drawing.Point(10, 374);
			this.cmdInphieuhen.Name = "cmdInphieuhen";
			this.cmdInphieuhen.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInphieuhen.TabIndex = 455;
			this.cmdInphieuhen.TabStop = false;
			this.cmdInphieuhen.Text = "Phiếu hẹn khám";
			this.toolTip1.SetToolTip(this.cmdInphieuhen, "Nhấn vào đây để in tóm tắt điều trị ngoại trú(Ctrl+P)");
			this.cmdInphieuhen.Click += new global::System.EventHandler(this.cmdInphieuhen_Click);
			this.cmdLuuChandoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLuuChandoan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLuuChandoan.Image");
			this.cmdLuuChandoan.Location = new global::System.Drawing.Point(300, 243);
			this.cmdLuuChandoan.Name = "cmdLuuChandoan";
			this.cmdLuuChandoan.Size = new global::System.Drawing.Size(37, 21);
			this.cmdLuuChandoan.TabIndex = 552;
			this.toolTip1.SetToolTip(this.cmdLuuChandoan, "Nhấn vào đây để kết thúc khám cho Bệnh nhân(Phím tắt Ctrl+S)");
			this.cmdLuuChandoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdLuuChandoan.Click += new global::System.EventHandler(this.cmdLuuChandoan_Click);
			this.panel3.Controls.Add(this.uiGroupBox2);
			this.panel3.Controls.Add(this.grpSearch);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(365, 706);
			this.panel3.TabIndex = 453;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Controls.Add(this.groupBox2);
			this.uiGroupBox2.Controls.Add(this.grbRegs);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 189);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(365, 517);
			this.uiGroupBox2.TabIndex = 11;
			this.uiGroupBox2.Text = "Danh sách Bệnh nhân KCB";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân đưa vào phòng khám</FilterRowInfoText></LocalizableData>";
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdList_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout2.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.FrozenColumns = -1;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.LinkFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdList.Location = new global::System.Drawing.Point(0, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.SelectedFormatStyle.Alpha = 2;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.SelectedFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.SelectedFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.SelectedFormatStyle.ForeColor = global::System.Drawing.Color.White;
			this.grdList.SelectedInactiveFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdList.Size = new global::System.Drawing.Size(365, 136);
			this.grdList.TabIndex = 602;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.ColumnButtonClick += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdList_ColumnButtonClick);
			this.grdList.SelectionChanged += new global::System.EventHandler(this.grdList_SelectionChanged);
			this.groupBox2.Controls.Add(this.grdLuotkham);
			this.groupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.groupBox2.Location = new global::System.Drawing.Point(0, 153);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(365, 261);
			this.groupBox2.TabIndex = 601;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Lịch sử khám chữa bệnh";
			this.grdLuotkham.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdLuotkham.BackColor = global::System.Drawing.Color.Silver;
			this.grdLuotkham.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân đưa vào phòng khám</FilterRowInfoText></LocalizableData>";
			janusLayoutReference2.Instance = componentResourceManager.GetObject("grdLuotkham_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout3.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference2
			});
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdLuotkham_DesignTimeLayout.LayoutString");
			this.grdLuotkham.DesignTimeLayout = gridEXLayout3;
			this.grdLuotkham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdLuotkham.DynamicFiltering = true;
			this.grdLuotkham.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdLuotkham.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdLuotkham.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdLuotkham.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdLuotkham.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdLuotkham.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold);
			this.grdLuotkham.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdLuotkham.Font = new global::System.Drawing.Font("Arial", 8.75f);
			this.grdLuotkham.FrozenColumns = -1;
			this.grdLuotkham.GroupByBoxVisible = false;
			this.grdLuotkham.LinkFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdLuotkham.Location = new global::System.Drawing.Point(3, 17);
			this.grdLuotkham.Name = "grdLuotkham";
			this.grdLuotkham.RecordNavigator = true;
			this.grdLuotkham.SelectedFormatStyle.Alpha = 2;
			this.grdLuotkham.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdLuotkham.SelectedFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdLuotkham.SelectedFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdLuotkham.SelectedFormatStyle.ForeColor = global::System.Drawing.Color.White;
			this.grdLuotkham.SelectedInactiveFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdLuotkham.Size = new global::System.Drawing.Size(359, 241);
			this.grdLuotkham.TabIndex = 600;
			this.grdLuotkham.TabStop = false;
			this.grdLuotkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdLuotkham.ColumnButtonClick += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdLuotkham_ColumnButtonClick);
			this.grdLuotkham.SelectionChanged += new global::System.EventHandler(this.grdLuotkham_SelectionChanged);
			this.grbRegs.Controls.Add(this.grdRegExam);
			this.grbRegs.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grbRegs.Location = new global::System.Drawing.Point(0, 414);
			this.grbRegs.Name = "grbRegs";
			this.grbRegs.Size = new global::System.Drawing.Size(365, 100);
			this.grbRegs.TabIndex = 598;
			this.grbRegs.TabStop = false;
			this.grbRegs.Text = "Phòng khám chữa bệnh";
			this.grdRegExam.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdRegExam.AlternatingColors = true;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdRegExam_DesignTimeLayout.LayoutString");
			this.grdRegExam.DesignTimeLayout = gridEXLayout4;
			this.grdRegExam.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdRegExam.Font = new global::System.Drawing.Font("Arial", 8.75f);
			this.grdRegExam.GroupByBoxVisible = false;
			this.grdRegExam.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdRegExam.Location = new global::System.Drawing.Point(3, 17);
			this.grdRegExam.Name = "grdRegExam";
			this.grdRegExam.RecordNavigator = true;
			this.grdRegExam.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdRegExam.Size = new global::System.Drawing.Size(359, 80);
			this.grdRegExam.TabIndex = 598;
			this.grdRegExam.TabStop = false;
			this.grdRegExam.TotalRowFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdRegExam.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdRegExam.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdRegExam.SelectionChanged += new global::System.EventHandler(this.grdRegExam_SelectionChanged);
			this.panel4.Controls.Add(this.tabDiagInfo);
			this.panel4.Controls.Add(this.pnlThongtinBNKCB);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(365, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(748, 706);
			this.panel4.TabIndex = 0;
			this.panel4.TabStop = true;
			this.tabDiagInfo.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabDiagInfo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabDiagInfo.Location = new global::System.Drawing.Point(0, 246);
			this.tabDiagInfo.Name = "tabDiagInfo";
			this.tabDiagInfo.Size = new global::System.Drawing.Size(748, 460);
			this.tabDiagInfo.TabIndex = 66;
			this.tabDiagInfo.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPageChanDoan,
				this.tabPageChiDinhCLS,
				this.tabPageChidinhThuoc
			});
			this.tabDiagInfo.TabStop = false;
			this.tabDiagInfo.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.tabPageChanDoan.Controls.Add(this.pnlKetluan);
			this.tabPageChanDoan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.tabPageChanDoan.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageChanDoan.Name = "tabPageChanDoan";
			this.tabPageChanDoan.Size = new global::System.Drawing.Size(746, 436);
			this.tabPageChanDoan.TabStop = true;
			this.tabPageChanDoan.Text = "Khám và kết luận";
			this.pnlKetluan.Controls.Add(this.cmdLuuChandoan);
			this.pnlKetluan.Controls.Add(this.txtSoNgayHen);
			this.pnlKetluan.Controls.Add(this.label33);
			this.pnlKetluan.Controls.Add(this.cmdInphieuhen);
			this.pnlKetluan.Controls.Add(this.txtHuongdieutri);
			this.pnlKetluan.Controls.Add(this.txtKet_Luan);
			this.pnlKetluan.Controls.Add(this.txtChanDoan);
			this.pnlKetluan.Controls.Add(this.txtPatientDept_ID);
			this.pnlKetluan.Controls.Add(this.dtNgayNhapVien);
			this.pnlKetluan.Controls.Add(this.lblMessage);
			this.pnlKetluan.Controls.Add(this.vbLine2);
			this.pnlKetluan.Controls.Add(this.txtChanDoanKemTheo);
			this.pnlKetluan.Controls.Add(this.grbThongTinNhapVien);
			this.pnlKetluan.Controls.Add(this.label24);
			this.pnlKetluan.Controls.Add(this.nmrSongayDT);
			this.pnlKetluan.Controls.Add(this.label23);
			this.pnlKetluan.Controls.Add(this.txtTenBenhPhu);
			this.pnlKetluan.Controls.Add(this.cmdAddMaBenhPhu);
			this.pnlKetluan.Controls.Add(this.grd_ICD);
			this.pnlKetluan.Controls.Add(this.txtMaBenhChinh);
			this.pnlKetluan.Controls.Add(this.txtTenBenhChinh);
			this.pnlKetluan.Controls.Add(this.label38);
			this.pnlKetluan.Controls.Add(this.label46);
			this.pnlKetluan.Controls.Add(this.label8);
			this.pnlKetluan.Controls.Add(this.label7);
			this.pnlKetluan.Controls.Add(this.txtMaBenhphu);
			this.pnlKetluan.Controls.Add(this.vbLine1);
			this.pnlKetluan.Controls.Add(this.pnlother);
			this.pnlKetluan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlKetluan.Location = new global::System.Drawing.Point(0, 0);
			this.pnlKetluan.Name = "pnlKetluan";
			this.pnlKetluan.Size = new global::System.Drawing.Size(746, 436);
			this.pnlKetluan.TabIndex = 6;
			this.txtSoNgayHen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoNgayHen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoNgayHen.Location = new global::System.Drawing.Point(247, 243);
			this.txtSoNgayHen.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoNgayHen.Name = "txtSoNgayHen";
			this.txtSoNgayHen.Size = new global::System.Drawing.Size(47, 21);
			this.txtSoNgayHen.TabIndex = 551;
			this.txtSoNgayHen.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label33.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label33.Location = new global::System.Drawing.Point(187, 243);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(62, 21);
			this.label33.TabIndex = 550;
			this.label33.Text = "Ngày hẹn:";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtHuongdieutri._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtHuongdieutri._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHuongdieutri._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtHuongdieutri.AddValues = true;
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
			this.txtHuongdieutri.LOAI_DANHMUC = "HDT";
			this.txtHuongdieutri.Location = new global::System.Drawing.Point(106, 214);
			this.txtHuongdieutri.MaxHeight = -1;
			this.txtHuongdieutri.MinTypedCharacters = 2;
			this.txtHuongdieutri.MyCode = "-1";
			this.txtHuongdieutri.MyID = "-1";
			this.txtHuongdieutri.Name = "txtHuongdieutri";
			this.txtHuongdieutri.RaiseEvent = false;
			this.txtHuongdieutri.RaiseEventEnter = false;
			this.txtHuongdieutri.RaiseEventEnterWhenEmpty = false;
			this.txtHuongdieutri.ReadOnly = true;
			this.txtHuongdieutri.SelectedIndex = -1;
			this.txtHuongdieutri.Size = new global::System.Drawing.Size(325, 21);
			this.txtHuongdieutri.splitChar = '@';
			this.txtHuongdieutri.splitCharIDAndCode = '#';
			this.txtHuongdieutri.TabIndex = 14;
			this.txtHuongdieutri.TakeCode = false;
			this.txtHuongdieutri.txtMyCode = null;
			this.txtHuongdieutri.txtMyCode_Edit = null;
			this.txtHuongdieutri.txtMyID = null;
			this.txtHuongdieutri.txtMyID_Edit = null;
			this.txtHuongdieutri.txtMyName = null;
			this.txtHuongdieutri.txtMyName_Edit = null;
			this.txtHuongdieutri.txtNext = null;
			this.txtKet_Luan._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtKet_Luan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKet_Luan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKet_Luan.AddValues = true;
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
			this.txtKet_Luan.LOAI_DANHMUC = "KQK";
			this.txtKet_Luan.Location = new global::System.Drawing.Point(106, 189);
			this.txtKet_Luan.MaxHeight = -1;
			this.txtKet_Luan.MinTypedCharacters = 2;
			this.txtKet_Luan.MyCode = "-1";
			this.txtKet_Luan.MyID = "-1";
			this.txtKet_Luan.Name = "txtKet_Luan";
			this.txtKet_Luan.RaiseEvent = false;
			this.txtKet_Luan.RaiseEventEnter = false;
			this.txtKet_Luan.RaiseEventEnterWhenEmpty = false;
			this.txtKet_Luan.ReadOnly = true;
			this.txtKet_Luan.SelectedIndex = -1;
			this.txtKet_Luan.Size = new global::System.Drawing.Size(325, 21);
			this.txtKet_Luan.splitChar = '@';
			this.txtKet_Luan.splitCharIDAndCode = '#';
			this.txtKet_Luan.TabIndex = 13;
			this.txtKet_Luan.TakeCode = false;
			this.txtKet_Luan.txtMyCode = null;
			this.txtKet_Luan.txtMyCode_Edit = null;
			this.txtKet_Luan.txtMyID = null;
			this.txtKet_Luan.txtMyID_Edit = null;
			this.txtKet_Luan.txtMyName = null;
			this.txtKet_Luan.txtMyName_Edit = null;
			this.txtKet_Luan.txtNext = null;
			this.txtChanDoan._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtChanDoan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtChanDoan.AddValues = true;
			this.txtChanDoan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtChanDoan.AutoCompleteList");
			this.txtChanDoan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtChanDoan.CaseSensitive = false;
			this.txtChanDoan.CompareNoID = true;
			this.txtChanDoan.DefaultCode = "-1";
			this.txtChanDoan.DefaultID = "-1";
			this.txtChanDoan.Drug_ID = null;
			this.txtChanDoan.ExtraWidth = 0;
			this.txtChanDoan.FillValueAfterSelect = false;
			this.txtChanDoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan.LOAI_DANHMUC = "CHANDOAN";
			this.txtChanDoan.Location = new global::System.Drawing.Point(106, 116);
			this.txtChanDoan.MaxHeight = -1;
			this.txtChanDoan.MinTypedCharacters = 2;
			this.txtChanDoan.MyCode = "-1";
			this.txtChanDoan.MyID = "-1";
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.RaiseEvent = false;
			this.txtChanDoan.RaiseEventEnter = false;
			this.txtChanDoan.RaiseEventEnterWhenEmpty = false;
			this.txtChanDoan.ReadOnly = true;
			this.txtChanDoan.SelectedIndex = -1;
			this.txtChanDoan.Size = new global::System.Drawing.Size(325, 21);
			this.txtChanDoan.splitChar = '@';
			this.txtChanDoan.splitCharIDAndCode = '#';
			this.txtChanDoan.TabIndex = 10;
			this.txtChanDoan.TakeCode = false;
			this.txtChanDoan.txtMyCode = null;
			this.txtChanDoan.txtMyCode_Edit = null;
			this.txtChanDoan.txtMyID = null;
			this.txtChanDoan.txtMyID_Edit = null;
			this.txtChanDoan.txtMyName = null;
			this.txtChanDoan.txtMyName_Edit = null;
			this.txtChanDoan.txtNext = null;
			this.txtPatientDept_ID.Enabled = false;
			this.txtPatientDept_ID.Location = new global::System.Drawing.Point(459, 343);
			this.txtPatientDept_ID.Name = "txtPatientDept_ID";
			this.txtPatientDept_ID.Size = new global::System.Drawing.Size(193, 21);
			this.txtPatientDept_ID.TabIndex = 442;
			this.txtPatientDept_ID.Visible = false;
			this.dtNgayNhapVien.CustomFormat = "dd/MM/yyyy  hh:mm";
			this.dtNgayNhapVien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayNhapVien.DropDownCalendar.Name = "";
			this.dtNgayNhapVien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 7f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhapVien.Location = new global::System.Drawing.Point(436, 354);
			this.dtNgayNhapVien.Name = "dtNgayNhapVien";
			this.dtNgayNhapVien.ShowUpDown = true;
			this.dtNgayNhapVien.Size = new global::System.Drawing.Size(140, 18);
			this.dtNgayNhapVien.TabIndex = 14;
			this.dtNgayNhapVien.Value = new global::System.DateTime(2014, 4, 10, 11, 35, 15, 0);
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(10, 86);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(738, 22);
			this.vbLine2.TabIndex = 449;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Kết quả khám";
			this.txtChanDoanKemTheo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoanKemTheo.Location = new global::System.Drawing.Point(809, 30);
			this.txtChanDoanKemTheo.MaxLength = 200;
			this.txtChanDoanKemTheo.Name = "txtChanDoanKemTheo";
			this.txtChanDoanKemTheo.Size = new global::System.Drawing.Size(11, 21);
			this.txtChanDoanKemTheo.TabIndex = 1;
			this.txtChanDoanKemTheo.Visible = false;
			this.grbThongTinNhapVien.Controls.Add(this.cmdTimKiemKhoaNoiTru);
			this.grbThongTinNhapVien.Controls.Add(this.txtIdKhoaNoiTru);
			this.grbThongTinNhapVien.Controls.Add(this.txtKhoaNoiTru);
			this.grbThongTinNhapVien.Controls.Add(this.label29);
			this.grbThongTinNhapVien.Controls.Add(this.cmdHistory);
			this.grbThongTinNhapVien.Controls.Add(this.txtReg_ID);
			this.grbThongTinNhapVien.Enabled = false;
			this.grbThongTinNhapVien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grbThongTinNhapVien.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.None;
			this.grbThongTinNhapVien.Location = new global::System.Drawing.Point(578, 334);
			this.grbThongTinNhapVien.Name = "grbThongTinNhapVien";
			this.grbThongTinNhapVien.Size = new global::System.Drawing.Size(20, 49);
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
			this.cmdHistory.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHistory.Image");
			this.cmdHistory.Location = new global::System.Drawing.Point(139, 11);
			this.cmdHistory.Name = "cmdHistory";
			this.cmdHistory.Size = new global::System.Drawing.Size(57, 23);
			this.cmdHistory.TabIndex = 4;
			this.cmdHistory.TabStop = false;
			this.cmdHistory.Text = "Lịch sử";
			this.cmdHistory.Visible = false;
			this.txtReg_ID.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtReg_ID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 45f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtReg_ID.Location = new global::System.Drawing.Point(113, 24);
			this.txtReg_ID.Name = "txtReg_ID";
			this.txtReg_ID.Size = new global::System.Drawing.Size(10, 10);
			this.txtReg_ID.TabIndex = 0;
			this.txtReg_ID.Text = "0";
			this.txtReg_ID.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtReg_ID.Visible = false;
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new global::System.Drawing.Point(-1, 242);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(103, 21);
			this.label24.TabIndex = 434;
			this.label24.Text = "Số ngày điều trị:";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.nmrSongayDT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.nmrSongayDT.Location = new global::System.Drawing.Point(106, 243);
			this.nmrSongayDT.Name = "nmrSongayDT";
			this.nmrSongayDT.ReadOnly = true;
			this.nmrSongayDT.Size = new global::System.Drawing.Size(70, 21);
			this.nmrSongayDT.TabIndex = 15;
			this.nmrSongayDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.Location = new global::System.Drawing.Point(-1, 216);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(103, 21);
			this.label23.TabIndex = 432;
			this.label23.Text = "Hướng điều trị:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhPhu.Location = new global::System.Drawing.Point(176, 165);
			this.txtTenBenhPhu.Name = "txtTenBenhPhu";
			this.txtTenBenhPhu.ReadOnly = true;
			this.txtTenBenhPhu.Size = new global::System.Drawing.Size(255, 21);
			this.txtTenBenhPhu.TabIndex = 9;
			this.txtTenBenhPhu.TabStop = false;
			this.cmdAddMaBenhPhu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddMaBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdAddMaBenhPhu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddMaBenhPhu.Image");
			this.cmdAddMaBenhPhu.Location = new global::System.Drawing.Point(713, 407);
			this.cmdAddMaBenhPhu.Name = "cmdAddMaBenhPhu";
			this.cmdAddMaBenhPhu.Size = new global::System.Drawing.Size(27, 23);
			this.cmdAddMaBenhPhu.TabIndex = 6;
			this.cmdAddMaBenhPhu.TabStop = false;
			this.cmdAddMaBenhPhu.Visible = false;
			this.grd_ICD.AllowDelete = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_ICD.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grd_ICD.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout5.LayoutString = componentResourceManager.GetString("grd_ICD_DesignTimeLayout.LayoutString");
			this.grd_ICD.DesignTimeLayout = gridEXLayout5;
			this.grd_ICD.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grd_ICD.GroupByBoxVisible = false;
			this.grd_ICD.Location = new global::System.Drawing.Point(437, 115);
			this.grd_ICD.Name = "grd_ICD";
			this.grd_ICD.Size = new global::System.Drawing.Size(303, 185);
			this.grd_ICD.TabIndex = 431;
			this.grd_ICD.TableViewHorizontalScrollIncrement = 21;
			this.grd_ICD.TabStop = false;
			this.grd_ICD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtMaBenhChinh.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtMaBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhChinh.Location = new global::System.Drawing.Point(106, 139);
			this.txtMaBenhChinh.Name = "txtMaBenhChinh";
			this.txtMaBenhChinh.ReadOnly = true;
			this.txtMaBenhChinh.Size = new global::System.Drawing.Size(69, 21);
			this.txtMaBenhChinh.TabIndex = 11;
			this.txtTenBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhChinh.Location = new global::System.Drawing.Point(176, 139);
			this.txtTenBenhChinh.Name = "txtTenBenhChinh";
			this.txtTenBenhChinh.ReadOnly = true;
			this.txtTenBenhChinh.Size = new global::System.Drawing.Size(255, 21);
			this.txtTenBenhChinh.TabIndex = 7;
			this.txtTenBenhChinh.TabStop = false;
			this.label38.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label38.Location = new global::System.Drawing.Point(-1, 165);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(103, 21);
			this.label38.TabIndex = 423;
			this.label38.Text = "Bệnh phụ:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label46.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label46.Location = new global::System.Drawing.Point(-1, 115);
			this.label46.Name = "label46";
			this.label46.Size = new global::System.Drawing.Size(103, 21);
			this.label46.TabIndex = 414;
			this.label46.Text = "Chẩn đoán:";
			this.label46.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(-1, 140);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(103, 21);
			this.label8.TabIndex = 421;
			this.label8.Text = "Bệnh chính:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(-1, 189);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(103, 21);
			this.label7.TabIndex = 416;
			this.label7.Text = "Kết quả khám:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaBenhphu.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtMaBenhphu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhphu.Location = new global::System.Drawing.Point(106, 165);
			this.txtMaBenhphu.Name = "txtMaBenhphu";
			this.txtMaBenhphu.ReadOnly = true;
			this.txtMaBenhphu.Size = new global::System.Drawing.Size(69, 21);
			this.txtMaBenhphu.TabIndex = 12;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(10, 6);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(738, 22);
			this.vbLine1.TabIndex = 448;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Hỏi bệnh và chẩn đoán ban đầu";
			this.pnlother.Controls.Add(this.txtNhommau);
			this.pnlother.Controls.Add(this.label9);
			this.pnlother.Controls.Add(this.txtHa);
			this.pnlother.Controls.Add(this.txtNhietDo);
			this.pnlother.Controls.Add(this.txtNhipTho);
			this.pnlother.Controls.Add(this.txtNhipTim);
			this.pnlother.Controls.Add(this.txtMach);
			this.pnlother.Controls.Add(this.label35);
			this.pnlother.Controls.Add(this.label32);
			this.pnlother.Controls.Add(this.label36);
			this.pnlother.Controls.Add(this.txtCannang);
			this.pnlother.Controls.Add(this.txtChieucao);
			this.pnlother.Controls.Add(this.label37);
			this.pnlother.Controls.Add(this.label39);
			this.pnlother.Controls.Add(this.label10);
			this.pnlother.Controls.Add(this.label31);
			this.pnlother.Location = new global::System.Drawing.Point(5, 24);
			this.pnlother.Name = "pnlother";
			this.pnlother.Size = new global::System.Drawing.Size(637, 69);
			this.pnlother.TabIndex = 450;
			this.txtNhommau._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhommau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhommau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhommau.AddValues = true;
			this.txtNhommau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhommau.AutoCompleteList");
			this.txtNhommau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhommau.CaseSensitive = false;
			this.txtNhommau.CompareNoID = true;
			this.txtNhommau.DefaultCode = "-1";
			this.txtNhommau.DefaultID = "-1";
			this.txtNhommau.Drug_ID = null;
			this.txtNhommau.ExtraWidth = 0;
			this.txtNhommau.FillValueAfterSelect = false;
			this.txtNhommau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhommau.LOAI_DANHMUC = "NHOMMAU";
			this.txtNhommau.Location = new global::System.Drawing.Point(552, 35);
			this.txtNhommau.MaxHeight = -1;
			this.txtNhommau.MinTypedCharacters = 2;
			this.txtNhommau.MyCode = "-1";
			this.txtNhommau.MyID = "-1";
			this.txtNhommau.Name = "txtNhommau";
			this.txtNhommau.RaiseEvent = false;
			this.txtNhommau.RaiseEventEnter = false;
			this.txtNhommau.RaiseEventEnterWhenEmpty = false;
			this.txtNhommau.ReadOnly = true;
			this.txtNhommau.SelectedIndex = -1;
			this.txtNhommau.Size = new global::System.Drawing.Size(70, 21);
			this.txtNhommau.splitChar = '@';
			this.txtNhommau.splitCharIDAndCode = '#';
			this.txtNhommau.TabIndex = 9;
			this.txtNhommau.TakeCode = false;
			this.txtNhommau.txtMyCode = null;
			this.txtNhommau.txtMyCode_Edit = null;
			this.txtNhommau.txtMyID = null;
			this.txtNhommau.txtMyID_Edit = null;
			this.txtNhommau.txtMyName = null;
			this.txtNhommau.txtMyName_Edit = null;
			this.txtNhommau.txtNext = null;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(-6, 9);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(103, 21);
			this.label9.TabIndex = 443;
			this.label9.Text = "Mạch:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtHa.Location = new global::System.Drawing.Point(398, 12);
			this.txtHa.MaxLength = 10;
			this.txtHa.Name = "txtHa";
			this.txtHa.ReadOnly = true;
			this.txtHa.Size = new global::System.Drawing.Size(70, 21);
			this.txtHa.TabIndex = 4;
			this.txtHa.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNhietDo.Location = new global::System.Drawing.Point(257, 12);
			this.txtNhietDo.MaxLength = 3;
			this.txtNhietDo.Name = "txtNhietDo";
			this.txtNhietDo.Numeric = true;
			this.txtNhietDo.ReadOnly = true;
			this.txtNhietDo.Size = new global::System.Drawing.Size(70, 21);
			this.txtNhietDo.TabIndex = 3;
			this.txtNhietDo.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNhipTho.Location = new global::System.Drawing.Point(101, 35);
			this.txtNhipTho.MaxLength = 3;
			this.txtNhipTho.Name = "txtNhipTho";
			this.txtNhipTho.Numeric = true;
			this.txtNhipTho.ReadOnly = true;
			this.txtNhipTho.Size = new global::System.Drawing.Size(70, 21);
			this.txtNhipTho.TabIndex = 6;
			this.txtNhipTho.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNhipTim.Location = new global::System.Drawing.Point(552, 12);
			this.txtNhipTim.MaxLength = 3;
			this.txtNhipTim.Name = "txtNhipTim";
			this.txtNhipTim.Numeric = true;
			this.txtNhipTim.ReadOnly = true;
			this.txtNhipTim.Size = new global::System.Drawing.Size(70, 21);
			this.txtNhipTim.TabIndex = 5;
			this.txtNhipTim.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMach.Location = new global::System.Drawing.Point(101, 9);
			this.txtMach.MaxLength = 10;
			this.txtMach.Name = "txtMach";
			this.txtMach.ReadOnly = true;
			this.txtMach.Size = new global::System.Drawing.Size(70, 21);
			this.txtMach.TabIndex = 2;
			this.txtMach.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label35.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label35.Location = new global::System.Drawing.Point(-6, 34);
			this.label35.Name = "label35";
			this.label35.Size = new global::System.Drawing.Size(103, 21);
			this.label35.TabIndex = 4;
			this.label35.Text = "Nhịp thở:";
			this.label35.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(333, 34);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(63, 21);
			this.label32.TabIndex = 446;
			this.label32.Text = "Chiều cao";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label36.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label36.Location = new global::System.Drawing.Point(487, 12);
			this.label36.Name = "label36";
			this.label36.Size = new global::System.Drawing.Size(53, 21);
			this.label36.TabIndex = 3;
			this.label36.Text = "Nhịp tim";
			this.label36.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCannang.Location = new global::System.Drawing.Point(257, 35);
			this.txtCannang.MaxLength = 3;
			this.txtCannang.Name = "txtCannang";
			this.txtCannang.Numeric = true;
			this.txtCannang.ReadOnly = true;
			this.txtCannang.Size = new global::System.Drawing.Size(70, 21);
			this.txtCannang.TabIndex = 7;
			this.txtCannang.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtChieucao.Location = new global::System.Drawing.Point(398, 35);
			this.txtChieucao.MaxLength = 3;
			this.txtChieucao.Name = "txtChieucao";
			this.txtChieucao.Numeric = true;
			this.txtChieucao.ReadOnly = true;
			this.txtChieucao.Size = new global::System.Drawing.Size(70, 21);
			this.txtChieucao.TabIndex = 8;
			this.txtChieucao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.Location = new global::System.Drawing.Point(186, 9);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(53, 21);
			this.label37.TabIndex = 1;
			this.label37.Text = "Nhiệt độ";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label39.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label39.Location = new global::System.Drawing.Point(337, 9);
			this.label39.Name = "label39";
			this.label39.Size = new global::System.Drawing.Size(55, 21);
			this.label39.TabIndex = 0;
			this.label39.Text = "Huyết áp";
			this.label39.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(185, 34);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(61, 21);
			this.label10.TabIndex = 444;
			this.label10.Text = "Cân nặng";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label31.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.Location = new global::System.Drawing.Point(465, 35);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(83, 21);
			this.label31.TabIndex = 441;
			this.label31.Text = "Nhóm máu:";
			this.label31.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabPageChiDinhCLS.Controls.Add(this.uiGroupBox6);
			this.tabPageChiDinhCLS.Controls.Add(this.pnlChidinh);
			this.tabPageChiDinhCLS.Font = new global::System.Drawing.Font("Arial", 9f);
			this.tabPageChiDinhCLS.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageChiDinhCLS.Name = "tabPageChiDinhCLS";
			this.tabPageChiDinhCLS.Size = new global::System.Drawing.Size(647, 429);
			this.tabPageChiDinhCLS.TabStop = true;
			this.tabPageChiDinhCLS.Text = "Chỉ định CLS (Nhấn F2)";
			this.uiGroupBox6.Controls.Add(this.tabKetQua);
			this.uiGroupBox6.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiGroupBox6.Location = new global::System.Drawing.Point(647, 0);
			this.uiGroupBox6.Name = "uiGroupBox6";
			this.uiGroupBox6.Size = new global::System.Drawing.Size(0, 429);
			this.uiGroupBox6.TabIndex = 7;
			this.uiGroupBox6.Text = "&Thông tin kết quả xét nghiệm";
			this.tabKetQua.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabKetQua.Location = new global::System.Drawing.Point(3, 17);
			this.tabKetQua.Name = "tabKetQua";
			this.tabKetQua.Size = new global::System.Drawing.Size(0, 409);
			this.tabKetQua.TabIndex = 0;
			this.tabKetQua.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage4,
				this.uiTabPage5
			});
			this.tabKetQua.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2003;
			this.uiTabPage4.Controls.Add(this.uiGroupBox7);
			this.uiTabPage4.Controls.Add(this.uiGroupBox8);
			this.uiTabPage4.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage4.Name = "uiTabPage4";
			this.uiTabPage4.Size = new global::System.Drawing.Size(0, 385);
			this.uiTabPage4.TabStop = true;
			this.uiTabPage4.Text = "Kết quả XN";
			this.uiGroupBox7.Controls.Add(this.grdKetQua);
			this.uiGroupBox7.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox7.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox7.Name = "uiGroupBox7";
			this.uiGroupBox7.Size = new global::System.Drawing.Size(0, 375);
			this.uiGroupBox7.TabIndex = 0;
			this.uiGroupBox7.Text = "&Thông tin kết quả xét nghiệm";
			this.grdKetQua.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout6.LayoutString = componentResourceManager.GetString("grdKetQua_DesignTimeLayout.LayoutString");
			this.grdKetQua.DesignTimeLayout = gridEXLayout6;
			this.grdKetQua.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKetQua.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKetQua.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdKetQua.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdKetQua.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKetQua.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdKetQua.GroupByBoxVisible = false;
			this.grdKetQua.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdKetQua.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKetQua.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKetQua.Location = new global::System.Drawing.Point(3, 17);
			this.grdKetQua.Name = "grdKetQua";
			this.grdKetQua.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetQua.Size = new global::System.Drawing.Size(0, 355);
			this.grdKetQua.TabIndex = 13;
			this.uiGroupBox8.Controls.Add(this.cmdKetQuaXN);
			this.uiGroupBox8.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox8.Location = new global::System.Drawing.Point(0, 375);
			this.uiGroupBox8.Name = "uiGroupBox8";
			this.uiGroupBox8.Size = new global::System.Drawing.Size(0, 10);
			this.uiGroupBox8.TabIndex = 1;
			this.uiGroupBox8.Text = "&Chức năng";
			this.cmdKetQuaXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdKetQuaXN.AutoSize = true;
			this.cmdKetQuaXN.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKetQuaXN.Location = new global::System.Drawing.Point(-158, -15);
			this.cmdKetQuaXN.Name = "cmdKetQuaXN";
			this.cmdKetQuaXN.Size = new global::System.Drawing.Size(151, 15);
			this.cmdKetQuaXN.TabIndex = 0;
			this.cmdKetQuaXN.TabStop = true;
			this.cmdKetQuaXN.Text = "&Mở rộng KQ (Nhấn F9)";
			this.cmdKetQuaXN.Visible = false;
			this.uiTabPage5.Controls.Add(this.uiGroupBox9);
			this.uiTabPage5.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage5.Name = "uiTabPage5";
			this.uiTabPage5.Size = new global::System.Drawing.Size(364, 248);
			this.uiTabPage5.TabStop = true;
			this.uiTabPage5.Text = "Kết quả siêu âm, nội soi, điện tim";
			this.uiGroupBox9.Controls.Add(this.grdKetQuaCLS);
			this.uiGroupBox9.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox9.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 7f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox9.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox9.Name = "uiGroupBox9";
			this.uiGroupBox9.Size = new global::System.Drawing.Size(364, 248);
			this.uiGroupBox9.TabIndex = 1;
			this.uiGroupBox9.Text = "&Thông tin kết quả CLS";
			gridEXLayout7.LayoutString = componentResourceManager.GetString("grdKetQuaCLS_DesignTimeLayout.LayoutString");
			this.grdKetQuaCLS.DesignTimeLayout = gridEXLayout7;
			this.grdKetQuaCLS.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKetQuaCLS.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKetQuaCLS.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdKetQuaCLS.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdKetQuaCLS.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKetQuaCLS.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdKetQuaCLS.GroupByBoxVisible = false;
			this.grdKetQuaCLS.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdKetQuaCLS.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKetQuaCLS.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKetQuaCLS.Location = new global::System.Drawing.Point(3, 14);
			this.grdKetQuaCLS.Name = "grdKetQuaCLS";
			this.grdKetQuaCLS.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetQuaCLS.Size = new global::System.Drawing.Size(358, 231);
			this.grdKetQuaCLS.TabIndex = 13;
			this.pnlChidinh.Controls.Add(this.grdAssignDetail);
			this.pnlChidinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlChidinh.Location = new global::System.Drawing.Point(0, 0);
			this.pnlChidinh.Name = "pnlChidinh";
			this.pnlChidinh.Size = new global::System.Drawing.Size(647, 429);
			this.pnlChidinh.TabIndex = 8;
			this.tabPageChidinhThuoc.Controls.Add(this.pnltabkedon);
			this.tabPageChidinhThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabPageChidinhThuoc.Location = new global::System.Drawing.Point(1, 23);
			this.tabPageChidinhThuoc.Name = "tabPageChidinhThuoc";
			this.tabPageChidinhThuoc.Size = new global::System.Drawing.Size(647, 429);
			this.tabPageChidinhThuoc.TabStop = true;
			this.tabPageChidinhThuoc.Text = "Kê toa thuốc BN (Nhấn F3)";
			this.pnltabkedon.Controls.Add(this.grdPresDetail);
			this.pnltabkedon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnltabkedon.Location = new global::System.Drawing.Point(0, 0);
			this.pnltabkedon.Name = "pnltabkedon";
			this.pnltabkedon.Size = new global::System.Drawing.Size(647, 429);
			this.pnltabkedon.TabIndex = 9;
			this.grdPresDetail.AlternatingColors = true;
			this.grdPresDetail.ContextMenuStrip = this.ctxDelDrug;
			gridEXLayout8.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout8;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.DynamicFiltering = true;
			this.grdPresDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPresDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPresDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RecordNavigator = true;
			this.grdPresDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPresDetail.Size = new global::System.Drawing.Size(647, 429);
			this.grdPresDetail.TabIndex = 2;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlThongtinBNKCB.Controls.Add(this.label28);
			this.pnlThongtinBNKCB.Controls.Add(this.txtSoBa);
			this.pnlThongtinBNKCB.Controls.Add(this.label27);
			this.pnlThongtinBNKCB.Controls.Add(this.editBox1);
			this.pnlThongtinBNKCB.Controls.Add(this.label22);
			this.pnlThongtinBNKCB.Controls.Add(this.editBox2);
			this.pnlThongtinBNKCB.Controls.Add(this.label21);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTrangthaiNoitru);
			this.pnlThongtinBNKCB.Controls.Add(this.label13);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTrangthaiNgoaitru);
			this.pnlThongtinBNKCB.Controls.Add(this.lblGiuong);
			this.pnlThongtinBNKCB.Controls.Add(this.lblBuong);
			this.pnlThongtinBNKCB.Controls.Add(this.lblKhoaDieutri);
			this.pnlThongtinBNKCB.Controls.Add(this.txtGiuong);
			this.pnlThongtinBNKCB.Controls.Add(this.txtBuong);
			this.pnlThongtinBNKCB.Controls.Add(this.txtKhoaDieuTri);
			this.pnlThongtinBNKCB.Controls.Add(this.label11);
			this.pnlThongtinBNKCB.Controls.Add(this.dtpNgayhethanBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.label17);
			this.pnlThongtinBNKCB.Controls.Add(this.lblSOkham);
			this.pnlThongtinBNKCB.Controls.Add(this.cboDoctorAssign);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPhongkham);
			this.pnlThongtinBNKCB.Controls.Add(this.dtInput_Date);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDiaChi);
			this.pnlThongtinBNKCB.Controls.Add(this.txtGioitinh);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTuoi);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDiachiBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.label12);
			this.pnlThongtinBNKCB.Controls.Add(this.txtNguoiTiepNhan);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTenDvuKham);
			this.pnlThongtinBNKCB.Controls.Add(this.label5);
			this.pnlThongtinBNKCB.Controls.Add(this.label18);
			this.pnlThongtinBNKCB.Controls.Add(this.dtpCreatedDate);
			this.pnlThongtinBNKCB.Controls.Add(this.label25);
			this.pnlThongtinBNKCB.Controls.Add(this.label48);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPatient_Name);
			this.pnlThongtinBNKCB.Controls.Add(this.txtNgheNghiep);
			this.pnlThongtinBNKCB.Controls.Add(this.label20);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDepartment_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.txtHanTheBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPatient_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.txtBHTT);
			this.pnlThongtinBNKCB.Controls.Add(this.label19);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPatient_Code);
			this.pnlThongtinBNKCB.Controls.Add(this.label15);
			this.pnlThongtinBNKCB.Controls.Add(this.txtObjectType_Name);
			this.pnlThongtinBNKCB.Controls.Add(this.label16);
			this.pnlThongtinBNKCB.Controls.Add(this.txt_idchidinhphongkham);
			this.pnlThongtinBNKCB.Controls.Add(this.txtExam_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.label4);
			this.pnlThongtinBNKCB.Controls.Add(this.label30);
			this.pnlThongtinBNKCB.Controls.Add(this.txtSoBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.vbLine4);
			this.pnlThongtinBNKCB.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlThongtinBNKCB.Location = new global::System.Drawing.Point(0, 0);
			this.pnlThongtinBNKCB.Name = "pnlThongtinBNKCB";
			this.pnlThongtinBNKCB.Size = new global::System.Drawing.Size(748, 246);
			this.pnlThongtinBNKCB.TabIndex = 0;
			this.pnlThongtinBNKCB.TabStop = true;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = global::System.Drawing.Color.Black;
			this.label28.Location = new global::System.Drawing.Point(410, 82);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(49, 21);
			this.label28.TabIndex = 474;
			this.label28.Text = "Địa chỉ:";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBa.BackColor = global::System.Drawing.Color.White;
			this.txtSoBa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtSoBa.Location = new global::System.Drawing.Point(321, 9);
			this.txtSoBa.Name = "txtSoBa";
			this.txtSoBa.ReadOnly = true;
			this.txtSoBa.Size = new global::System.Drawing.Size(68, 21);
			this.txtSoBa.TabIndex = 473;
			this.txtSoBa.TabStop = false;
			this.txtSoBa.Text = "THA-1990";
			this.txtSoBa.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label27.Location = new global::System.Drawing.Point(282, 9);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(43, 21);
			this.label27.TabIndex = 472;
			this.label27.Text = "&Số BA:";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.editBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.editBox1.Location = new global::System.Drawing.Point(105, 152);
			this.editBox1.Name = "editBox1";
			this.editBox1.Size = new global::System.Drawing.Size(284, 21);
			this.editBox1.TabIndex = 468;
			this.editBox1.TabStop = false;
			this.label22.AutoSize = true;
			this.label22.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.Color.Black;
			this.label22.Location = new global::System.Drawing.Point(417, 154);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(42, 14);
			this.label22.TabIndex = 471;
			this.label22.Text = "NC đi:";
			this.editBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.editBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.editBox2.Location = new global::System.Drawing.Point(465, 152);
			this.editBox2.Name = "editBox2";
			this.editBox2.Size = new global::System.Drawing.Size(280, 21);
			this.editBox2.TabIndex = 470;
			this.editBox2.TabStop = false;
			this.label21.AutoSize = true;
			this.label21.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Black;
			this.label21.Location = new global::System.Drawing.Point(48, 156);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(54, 14);
			this.label21.TabIndex = 469;
			this.label21.Text = "NC đến:";
			this.txtTrangthaiNoitru.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTrangthaiNoitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrangthaiNoitru.Location = new global::System.Drawing.Point(465, 105);
			this.txtTrangthaiNoitru.Name = "txtTrangthaiNoitru";
			this.txtTrangthaiNoitru.ReadOnly = true;
			this.txtTrangthaiNoitru.Size = new global::System.Drawing.Size(280, 21);
			this.txtTrangthaiNoitru.TabIndex = 467;
			this.txtTrangthaiNoitru.TabStop = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(410, 105);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(49, 21);
			this.label13.TabIndex = 466;
			this.label13.Text = "Nội trú:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTrangthaiNgoaitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrangthaiNgoaitru.Location = new global::System.Drawing.Point(106, 105);
			this.txtTrangthaiNgoaitru.Name = "txtTrangthaiNgoaitru";
			this.txtTrangthaiNgoaitru.ReadOnly = true;
			this.txtTrangthaiNgoaitru.Size = new global::System.Drawing.Size(283, 21);
			this.txtTrangthaiNgoaitru.TabIndex = 465;
			this.txtTrangthaiNgoaitru.TabStop = false;
			this.lblGiuong.AutoSize = true;
			this.lblGiuong.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblGiuong.ForeColor = global::System.Drawing.Color.Black;
			this.lblGiuong.Location = new global::System.Drawing.Point(576, 132);
			this.lblGiuong.Name = "lblGiuong";
			this.lblGiuong.Size = new global::System.Drawing.Size(55, 14);
			this.lblGiuong.TabIndex = 464;
			this.lblGiuong.Text = "Giường:";
			this.lblBuong.AutoSize = true;
			this.lblBuong.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBuong.ForeColor = global::System.Drawing.Color.Black;
			this.lblBuong.Location = new global::System.Drawing.Point(408, 132);
			this.lblBuong.Name = "lblBuong";
			this.lblBuong.Size = new global::System.Drawing.Size(51, 14);
			this.lblBuong.TabIndex = 463;
			this.lblBuong.Text = "Buồng:";
			this.lblKhoaDieutri.AutoSize = true;
			this.lblKhoaDieutri.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoaDieutri.ForeColor = global::System.Drawing.Color.Black;
			this.lblKhoaDieutri.Location = new global::System.Drawing.Point(14, 132);
			this.lblKhoaDieutri.Name = "lblKhoaDieutri";
			this.lblKhoaDieutri.Size = new global::System.Drawing.Size(88, 14);
			this.lblKhoaDieutri.TabIndex = 462;
			this.lblKhoaDieutri.Text = "Khoa nội trú:";
			this.txtGiuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtGiuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiuong.Location = new global::System.Drawing.Point(634, 129);
			this.txtGiuong.Name = "txtGiuong";
			this.txtGiuong.Size = new global::System.Drawing.Size(111, 21);
			this.txtGiuong.TabIndex = 461;
			this.txtBuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBuong.Location = new global::System.Drawing.Point(465, 129);
			this.txtBuong.Name = "txtBuong";
			this.txtBuong.ReadOnly = true;
			this.txtBuong.Size = new global::System.Drawing.Size(112, 21);
			this.txtBuong.TabIndex = 460;
			this.txtBuong.TabStop = false;
			this.txtKhoaDieuTri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoaDieuTri.Location = new global::System.Drawing.Point(105, 129);
			this.txtKhoaDieuTri.Name = "txtKhoaDieuTri";
			this.txtKhoaDieuTri.ReadOnly = true;
			this.txtKhoaDieuTri.Size = new global::System.Drawing.Size(284, 21);
			this.txtKhoaDieuTri.TabIndex = 459;
			this.txtKhoaDieuTri.TabStop = false;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(11, 105);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(91, 21);
			this.label11.TabIndex = 458;
			this.label11.Text = "Ngoại trú:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhethanBHYT.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayhethanBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhethanBHYT.DropDownCalendar.Name = "";
			this.dtpNgayhethanBHYT.Enabled = false;
			this.dtpNgayhethanBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhethanBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.dtpNgayhethanBHYT.Location = new global::System.Drawing.Point(465, 57);
			this.dtpNgayhethanBHYT.Name = "dtpNgayhethanBHYT";
			this.dtpNgayhethanBHYT.ReadOnly = true;
			this.dtpNgayhethanBHYT.ShowUpDown = true;
			this.dtpNgayhethanBHYT.Size = new global::System.Drawing.Size(170, 21);
			this.dtpNgayhethanBHYT.TabIndex = 457;
			this.dtpNgayhethanBHYT.TabStop = false;
			this.dtpNgayhethanBHYT.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label17.ForeColor = global::System.Drawing.Color.Black;
			this.label17.Location = new global::System.Drawing.Point(391, 57);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(68, 21);
			this.label17.TabIndex = 456;
			this.label17.Text = "Hạn BHYT:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDoctorAssign.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboDoctorAssign.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDoctorAssign.Enabled = false;
			this.cboDoctorAssign.FormattingEnabled = true;
			this.cboDoctorAssign.Location = new global::System.Drawing.Point(281, 194);
			this.cboDoctorAssign.Name = "cboDoctorAssign";
			this.cboDoctorAssign.Size = new global::System.Drawing.Size(464, 21);
			this.cboDoctorAssign.TabIndex = 1;
			this.txtPhongkham.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPhongkham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtPhongkham.Location = new global::System.Drawing.Point(281, 221);
			this.txtPhongkham.Name = "txtPhongkham";
			this.txtPhongkham.ReadOnly = true;
			this.txtPhongkham.Size = new global::System.Drawing.Size(464, 21);
			this.txtPhongkham.TabIndex = 62;
			this.txtPhongkham.TabStop = false;
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.Enabled = false;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtInput_Date.Location = new global::System.Drawing.Point(465, 9);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(170, 21);
			this.dtInput_Date.TabIndex = 12;
			this.dtInput_Date.TabStop = false;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(106, 57);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(283, 21);
			this.txtDiaChi.TabIndex = 12;
			this.txtDiaChi.TabStop = false;
			this.txtGioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGioitinh.Location = new global::System.Drawing.Point(285, 33);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(35, 21);
			this.txtGioitinh.TabIndex = 12;
			this.txtGioitinh.TabStop = false;
			this.txtGioitinh.Text = "Nam";
			this.txtTuoi.BackColor = global::System.Drawing.Color.White;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTuoi.Location = new global::System.Drawing.Point(321, 33);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(68, 21);
			this.txtTuoi.TabIndex = 455;
			this.txtTuoi.TabStop = false;
			this.txtTuoi.Text = "47 tuổi";
			this.txtDiachiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.ForeColor = global::System.Drawing.Color.Black;
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(465, 81);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(280, 21);
			this.txtDiachiBHYT.TabIndex = 12;
			this.txtDiachiBHYT.TabStop = false;
			this.txtDiachiBHYT.Text = "Địa chỉ thẻ BHYT";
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
			this.txtNguoiTiepNhan.Size = new global::System.Drawing.Size(290, 21);
			this.txtNguoiTiepNhan.TabIndex = 433;
			this.txtNguoiTiepNhan.TabStop = false;
			this.txtNguoiTiepNhan.Visible = false;
			this.txtTenDvuKham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenDvuKham.Location = new global::System.Drawing.Point(106, 221);
			this.txtTenDvuKham.Name = "txtTenDvuKham";
			this.txtTenDvuKham.ReadOnly = true;
			this.txtTenDvuKham.Size = new global::System.Drawing.Size(176, 21);
			this.txtTenDvuKham.TabIndex = 62;
			this.txtTenDvuKham.TabStop = false;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(14, 221);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(86, 21);
			this.label5.TabIndex = 431;
			this.label5.Text = "Dịch vụ khám:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label18.Location = new global::System.Drawing.Point(16, 8);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(86, 21);
			this.label18.TabIndex = 9;
			this.label18.Text = "Mã lần khám:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpCreatedDate.CustomFormat = "dd/MM/yyyy :HH:mm";
			this.dtpCreatedDate.Enabled = false;
			this.dtpCreatedDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtpCreatedDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpCreatedDate.Location = new global::System.Drawing.Point(106, 196);
			this.dtpCreatedDate.Name = "dtpCreatedDate";
			this.dtpCreatedDate.ShowUpDown = true;
			this.dtpCreatedDate.Size = new global::System.Drawing.Size(125, 21);
			this.dtpCreatedDate.TabIndex = 60;
			this.dtpCreatedDate.TabStop = false;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label25.ForeColor = global::System.Drawing.Color.Red;
			this.label25.Location = new global::System.Drawing.Point(14, 197);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(86, 21);
			this.label25.TabIndex = 410;
			this.label25.Text = "Ngày khám";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label48.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label48.ForeColor = global::System.Drawing.Color.Red;
			this.label48.Location = new global::System.Drawing.Point(229, 197);
			this.label48.Name = "label48";
			this.label48.Size = new global::System.Drawing.Size(49, 21);
			this.label48.TabIndex = 411;
			this.label48.Text = "Bác sĩ khám:";
			this.label48.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Name.ForeColor = global::System.Drawing.Color.Black;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(106, 33);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(178, 21);
			this.txtPatient_Name.TabIndex = 12;
			this.txtPatient_Name.TabStop = false;
			this.txtPatient_Name.Text = "Nguyễn Thị Huyền Trang";
			this.txtNgheNghiep.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtNgheNghiep.Location = new global::System.Drawing.Point(589, 8);
			this.txtNgheNghiep.Name = "txtNgheNghiep";
			this.txtNgheNghiep.Size = new global::System.Drawing.Size(11, 21);
			this.txtNgheNghiep.TabIndex = 49;
			this.txtNgheNghiep.TabStop = false;
			this.txtNgheNghiep.Visible = false;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label20.Location = new global::System.Drawing.Point(3, 33);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(99, 21);
			this.label20.TabIndex = 5;
			this.label20.Text = "Tên Bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtHanTheBHYT.Location = new global::System.Drawing.Point(606, 12);
			this.txtHanTheBHYT.Name = "txtHanTheBHYT";
			this.txtHanTheBHYT.Size = new global::System.Drawing.Size(11, 21);
			this.txtHanTheBHYT.TabIndex = 48;
			this.txtHanTheBHYT.TabStop = false;
			this.txtHanTheBHYT.Visible = false;
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(230, 8);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(52, 21);
			this.txtPatient_ID.TabIndex = 11;
			this.txtPatient_ID.TabStop = false;
			this.txtPatient_ID.Text = "999999";
			this.txtBHTT.BackColor = global::System.Drawing.Color.White;
			this.txtBHTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBHTT.ForeColor = global::System.Drawing.Color.Black;
			this.txtBHTT.Location = new global::System.Drawing.Point(321, 79);
			this.txtBHTT.Name = "txtBHTT";
			this.txtBHTT.ReadOnly = true;
			this.txtBHTT.Size = new global::System.Drawing.Size(68, 22);
			this.txtBHTT.TabIndex = 12;
			this.txtBHTT.TabStop = false;
			this.txtBHTT.Text = "100%";
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label19.Location = new global::System.Drawing.Point(182, 8);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(47, 21);
			this.label19.TabIndex = 7;
			this.label19.Text = "&Mã BN:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.Location = new global::System.Drawing.Point(0, 58);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(102, 21);
			this.label15.TabIndex = 45;
			this.label15.Text = "Địa chỉ BN:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(465, 33);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(170, 21);
			this.txtObjectType_Name.TabIndex = 12;
			this.txtObjectType_Name.TabStop = false;
			this.txtObjectType_Name.Text = "Bảo hiểm Y tế";
			this.txtObjectType_Name.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label16.Location = new global::System.Drawing.Point(384, 33);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(75, 21);
			this.label16.TabIndex = 13;
			this.label16.Text = "&Đối tượng :";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(11, 82);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(91, 21);
			this.label4.TabIndex = 17;
			this.label4.Text = "Mã thẻ BHYT:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label30.Location = new global::System.Drawing.Point(377, 8);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(82, 21);
			this.label30.TabIndex = 37;
			this.label30.Text = "&Ngày nhập:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.ForeColor = global::System.Drawing.Color.Black;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(106, 80);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(178, 23);
			this.txtSoBHYT.TabIndex = 12;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.Text = "GD7370100102598";
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.vbLine4._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine4.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new global::System.Drawing.Point(4, 174);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(738, 22);
			this.vbLine4.TabIndex = 450;
			this.vbLine4.TabStop = false;
			this.vbLine4.YourText = "Thông tin khám";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1113, 729);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.Name = "FrmKcbTracuuLichsuKcb";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tra cứu lịch sử khám chữa bệnh của Bệnh nhân";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_KCB_Tracuu_lichsu_kcb_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_KCB_Tracuu_lichsu_kcb_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grpSearch).EndInit();
			this.grpSearch.ResumeLayout(false);
			this.grpSearch.PerformLayout();
			this.ctxDelCLS.ResumeLayout(false);
			this.ctxDelDrug.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).EndInit();
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.groupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdLuotkham).EndInit();
			this.grbRegs.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdRegExam).EndInit();
			this.panel4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabDiagInfo).EndInit();
			this.tabDiagInfo.ResumeLayout(false);
			this.tabPageChanDoan.ResumeLayout(false);
			this.pnlKetluan.ResumeLayout(false);
			this.pnlKetluan.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grbThongTinNhapVien).EndInit();
			this.grbThongTinNhapVien.ResumeLayout(false);
			this.grbThongTinNhapVien.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrSongayDT).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).EndInit();
			this.pnlother.ResumeLayout(false);
			this.pnlother.PerformLayout();
			this.tabPageChiDinhCLS.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox6).EndInit();
			this.uiGroupBox6.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabKetQua).EndInit();
			this.tabKetQua.ResumeLayout(false);
			this.uiTabPage4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox7).EndInit();
			this.uiGroupBox7.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKetQua).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox8).EndInit();
			this.uiGroupBox8.ResumeLayout(false);
			this.uiGroupBox8.PerformLayout();
			this.uiTabPage5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox9).EndInit();
			this.uiGroupBox9.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKetQuaCLS).EndInit();
			this.pnlChidinh.ResumeLayout(false);
			this.tabPageChidinhThuoc.ResumeLayout(false);
			this.pnltabkedon.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			this.pnlThongtinBNKCB.ResumeLayout(false);
			this.pnlThongtinBNKCB.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04001F94 RID: 8084
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001F95 RID: 8085
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001F96 RID: 8086
		private global::Janus.Windows.EditControls.UIGroupBox grpSearch;

		// Token: 0x04001F97 RID: 8087
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001F98 RID: 8088
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04001F99 RID: 8089
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04001F9A RID: 8090
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001F9B RID: 8091
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001F9C RID: 8092
		internal global::System.Windows.Forms.TextBox txtTenBN;

		// Token: 0x04001F9D RID: 8093
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001F9E RID: 8094
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtmaluotkham;

		// Token: 0x04001F9F RID: 8095
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04001FA0 RID: 8096
		private global::System.Windows.Forms.ContextMenuStrip ctxDelCLS;

		// Token: 0x04001FA1 RID: 8097
		private global::System.Windows.Forms.ToolStripMenuItem mnuDeleteCLS;

		// Token: 0x04001FA2 RID: 8098
		private global::System.Windows.Forms.ContextMenuStrip ctxDelDrug;

		// Token: 0x04001FA3 RID: 8099
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelDrug;

		// Token: 0x04001FA4 RID: 8100
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001FA5 RID: 8101
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04001FA6 RID: 8102
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001FA7 RID: 8103
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04001FA8 RID: 8104
		private global::Janus.Windows.UI.Tab.UITab tabDiagInfo;

		// Token: 0x04001FA9 RID: 8105
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChanDoan;

		// Token: 0x04001FAA RID: 8106
		private global::System.Windows.Forms.Panel pnlKetluan;

		// Token: 0x04001FAB RID: 8107
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04001FAC RID: 8108
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChanDoanKemTheo;

		// Token: 0x04001FAD RID: 8109
		private global::System.Windows.Forms.Label label32;

		// Token: 0x04001FAE RID: 8110
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtChieucao;

		// Token: 0x04001FAF RID: 8111
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04001FB0 RID: 8112
		private global::Janus.Windows.EditControls.UIGroupBox grbThongTinNhapVien;

		// Token: 0x04001FB1 RID: 8113
		private global::System.Windows.Forms.Button cmdTimKiemKhoaNoiTru;

		// Token: 0x04001FB2 RID: 8114
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIdKhoaNoiTru;

		// Token: 0x04001FB3 RID: 8115
		private global::System.Windows.Forms.TextBox txtKhoaNoiTru;

		// Token: 0x04001FB4 RID: 8116
		private global::System.Windows.Forms.Label label29;

		// Token: 0x04001FB5 RID: 8117
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayNhapVien;

		// Token: 0x04001FB6 RID: 8118
		private global::System.Windows.Forms.Label label31;

		// Token: 0x04001FB7 RID: 8119
		private global::System.Windows.Forms.TextBox txtPatientDept_ID;

		// Token: 0x04001FB8 RID: 8120
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04001FB9 RID: 8121
		private global::System.Windows.Forms.Label label24;

		// Token: 0x04001FBA RID: 8122
		private global::System.Windows.Forms.Label label39;

		// Token: 0x04001FBB RID: 8123
		private global::System.Windows.Forms.Label label37;

		// Token: 0x04001FBC RID: 8124
		private global::System.Windows.Forms.NumericUpDown nmrSongayDT;

		// Token: 0x04001FBD RID: 8125
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtCannang;

		// Token: 0x04001FBE RID: 8126
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04001FBF RID: 8127
		private global::System.Windows.Forms.Label label36;

		// Token: 0x04001FC0 RID: 8128
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhPhu;

		// Token: 0x04001FC1 RID: 8129
		private global::System.Windows.Forms.Label label35;

		// Token: 0x04001FC2 RID: 8130
		private global::Janus.Windows.EditControls.UIButton cmdAddMaBenhPhu;

		// Token: 0x04001FC3 RID: 8131
		private global::Janus.Windows.EditControls.UIButton cmdHistory;

		// Token: 0x04001FC4 RID: 8132
		private global::Janus.Windows.GridEX.GridEX grd_ICD;

		// Token: 0x04001FC5 RID: 8133
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMach;

		// Token: 0x04001FC6 RID: 8134
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhChinh;

		// Token: 0x04001FC7 RID: 8135
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhipTim;

		// Token: 0x04001FC8 RID: 8136
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhipTho;

		// Token: 0x04001FC9 RID: 8137
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhietDo;

		// Token: 0x04001FCA RID: 8138
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhChinh;

		// Token: 0x04001FCB RID: 8139
		private global::Janus.Windows.GridEX.EditControls.EditBox txtHa;

		// Token: 0x04001FCC RID: 8140
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04001FCD RID: 8141
		private global::System.Windows.Forms.Label label46;

		// Token: 0x04001FCE RID: 8142
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04001FCF RID: 8143
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04001FD0 RID: 8144
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhphu;

		// Token: 0x04001FD1 RID: 8145
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04001FD2 RID: 8146
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChiDinhCLS;

		// Token: 0x04001FD3 RID: 8147
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox6;

		// Token: 0x04001FD4 RID: 8148
		private global::Janus.Windows.UI.Tab.UITab tabKetQua;

		// Token: 0x04001FD5 RID: 8149
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage4;

		// Token: 0x04001FD6 RID: 8150
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox7;

		// Token: 0x04001FD7 RID: 8151
		private global::Janus.Windows.GridEX.GridEX grdKetQua;

		// Token: 0x04001FD8 RID: 8152
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox8;

		// Token: 0x04001FD9 RID: 8153
		private global::System.Windows.Forms.LinkLabel cmdKetQuaXN;

		// Token: 0x04001FDA RID: 8154
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage5;

		// Token: 0x04001FDB RID: 8155
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox9;

		// Token: 0x04001FDC RID: 8156
		private global::Janus.Windows.GridEX.GridEX grdKetQuaCLS;

		// Token: 0x04001FDD RID: 8157
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChidinhThuoc;

		// Token: 0x04001FDE RID: 8158
		private global::System.Windows.Forms.Panel pnlThongtinBNKCB;

		// Token: 0x04001FDF RID: 8159
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhongkham;

		// Token: 0x04001FE0 RID: 8160
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x04001FE1 RID: 8161
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04001FE2 RID: 8162
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x04001FE3 RID: 8163
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04001FE4 RID: 8164
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x04001FE5 RID: 8165
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04001FE6 RID: 8166
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNguoiTiepNhan;

		// Token: 0x04001FE7 RID: 8167
		private global::System.Windows.Forms.Label lblSOkham;

		// Token: 0x04001FE8 RID: 8168
		private global::System.Windows.Forms.Label txtReg_ID;

		// Token: 0x04001FE9 RID: 8169
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenDvuKham;

		// Token: 0x04001FEA RID: 8170
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001FEB RID: 8171
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04001FEC RID: 8172
		private global::System.Windows.Forms.DateTimePicker dtpCreatedDate;

		// Token: 0x04001FED RID: 8173
		internal global::System.Windows.Forms.Label label25;

		// Token: 0x04001FEE RID: 8174
		private global::System.Windows.Forms.Label label48;

		// Token: 0x04001FEF RID: 8175
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04001FF0 RID: 8176
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNgheNghiep;

		// Token: 0x04001FF1 RID: 8177
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04001FF2 RID: 8178
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartment_ID;

		// Token: 0x04001FF3 RID: 8179
		private global::Janus.Windows.GridEX.EditControls.EditBox txtHanTheBHYT;

		// Token: 0x04001FF4 RID: 8180
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04001FF5 RID: 8181
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHTT;

		// Token: 0x04001FF6 RID: 8182
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04001FF7 RID: 8183
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x04001FF8 RID: 8184
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04001FF9 RID: 8185
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x04001FFA RID: 8186
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04001FFB RID: 8187
		private global::Janus.Windows.GridEX.EditControls.EditBox txt_idchidinhphongkham;

		// Token: 0x04001FFC RID: 8188
		private global::Janus.Windows.GridEX.EditControls.EditBox txtExam_ID;

		// Token: 0x04001FFD RID: 8189
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001FFE RID: 8190
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04001FFF RID: 8191
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04002000 RID: 8192
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x04002001 RID: 8193
		private global::System.Windows.Forms.ComboBox cboDoctorAssign;

		// Token: 0x04002002 RID: 8194
		private global::System.Windows.Forms.Panel pnlChidinh;

		// Token: 0x04002003 RID: 8195
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x04002004 RID: 8196
		private global::System.Windows.Forms.Panel pnltabkedon;

		// Token: 0x04002005 RID: 8197
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x04002006 RID: 8198
		private global::System.Windows.Forms.Panel pnlother;

		// Token: 0x04002007 RID: 8199
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04002008 RID: 8200
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhethanBHYT;

		// Token: 0x04002009 RID: 8201
		private global::System.Windows.Forms.Label label17;

		// Token: 0x0400200A RID: 8202
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtHuongdieutri;

		// Token: 0x0400200B RID: 8203
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKet_Luan;

		// Token: 0x0400200C RID: 8204
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtChanDoan;

		// Token: 0x0400200D RID: 8205
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhommau;

		// Token: 0x0400200E RID: 8206
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400200F RID: 8207
		internal global::System.Windows.Forms.TextBox txtTheBHYT;

		// Token: 0x04002010 RID: 8208
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002011 RID: 8209
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtIdBenhnhan;

		// Token: 0x04002012 RID: 8210
		private global::System.Windows.Forms.GroupBox grbRegs;

		// Token: 0x04002013 RID: 8211
		private global::Janus.Windows.GridEX.GridEX grdRegExam;

		// Token: 0x04002014 RID: 8212
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTrangthaiNoitru;

		// Token: 0x04002015 RID: 8213
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04002016 RID: 8214
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTrangthaiNgoaitru;

		// Token: 0x04002017 RID: 8215
		private global::System.Windows.Forms.Label lblGiuong;

		// Token: 0x04002018 RID: 8216
		private global::System.Windows.Forms.Label lblBuong;

		// Token: 0x04002019 RID: 8217
		private global::System.Windows.Forms.Label lblKhoaDieutri;

		// Token: 0x0400201A RID: 8218
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGiuong;

		// Token: 0x0400201B RID: 8219
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhoaDieuTri;

		// Token: 0x0400201C RID: 8220
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400201D RID: 8221
		private global::Janus.Windows.GridEX.EditControls.EditBox editBox1;

		// Token: 0x0400201E RID: 8222
		private global::System.Windows.Forms.Label label22;

		// Token: 0x0400201F RID: 8223
		private global::Janus.Windows.GridEX.EditControls.EditBox editBox2;

		// Token: 0x04002020 RID: 8224
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04002021 RID: 8225
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04002022 RID: 8226
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien txtBacsikham;

		// Token: 0x04002023 RID: 8227
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002024 RID: 8228
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04002025 RID: 8229
		private global::Janus.Windows.GridEX.GridEX grdLuotkham;

		// Token: 0x04002026 RID: 8230
		private global::System.Windows.Forms.ToolStripMenuItem mnuxemketqua;

		// Token: 0x04002027 RID: 8231
		private global::Janus.Windows.EditControls.UIButton cmdInphieuhen;

		// Token: 0x04002028 RID: 8232
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBa;

		// Token: 0x04002029 RID: 8233
		private global::System.Windows.Forms.Label label27;

		// Token: 0x0400202A RID: 8234
		private global::System.Windows.Forms.Label label28;

		// Token: 0x0400202B RID: 8235
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBuong;

		// Token: 0x0400202C RID: 8236
		private global::MaskedTextBox.MaskedTextBox txtSoNgayHen;

		// Token: 0x0400202D RID: 8237
		private global::System.Windows.Forms.Label label33;

		// Token: 0x0400202E RID: 8238
		private global::Janus.Windows.EditControls.UIButton cmdLuuChandoan;
	}
}
