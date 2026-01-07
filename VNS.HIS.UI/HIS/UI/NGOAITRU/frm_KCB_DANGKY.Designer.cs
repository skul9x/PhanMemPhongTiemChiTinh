namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F3 RID: 243
	public partial class frm_KCB_DANGKY : global::System.Windows.Forms.Form
	{
		// Token: 0x06001868 RID: 6248 RVA: 0x002F8DAC File Offset: 0x002F6FAC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x002F8DE4 File Offset: 0x002F6FE4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_KCB_DANGKY));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdCheckCard = new global::System.Windows.Forms.LinkLabel();
			this.chkTudongthemmoi = new global::System.Windows.Forms.CheckBox();
			this.cmdQMSProperty = new global::Janus.Windows.EditControls.UIButton();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemMoiBN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.pThongTinQMS = new global::System.Windows.Forms.Panel();
			this.txtTS = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtSoQMS = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.cmdRestore = new global::System.Windows.Forms.Button();
			this.lnkRestoreIgnoreQMS = new global::System.Windows.Forms.LinkLabel();
			this.lblThongbaouutien = new global::System.Windows.Forms.Label();
			this.lblQMS = new global::System.Windows.Forms.Label();
			this.chkUuTien = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdStart = new global::System.Windows.Forms.Button();
			this.cmdStop = new global::System.Windows.Forms.Button();
			this.cmdGoiSoKham = new global::System.Windows.Forms.Button();
			this.cmdXoaSoKham = new global::System.Windows.Forms.Button();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtIDKieuKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblNamsinh = new global::System.Windows.Forms.Label();
			this.label22 = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.label35 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.lnkThem = new global::System.Windows.Forms.LinkLabel();
			this.lblDiachiBHYT = new global::System.Windows.Forms.Label();
			this.lblNoiCapThe = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.lblClinicName = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label40 = new global::System.Windows.Forms.Label();
			this.label39 = new global::System.Windows.Forms.Label();
			this.dtInsToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtInsFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkChuyenVien = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkTraiTuyen = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblMatheBHYT = new global::System.Windows.Forms.Label();
			this.lblPtram = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.chkCapCuu = new global::Janus.Windows.EditControls.UICheckBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.cboPatientSex = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.lblTuoi = new global::System.Windows.Forms.Label();
			this.lblHoten = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtIDPkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdThemmoiDiachinh = new global::Janus.Windows.EditControls.UIButton();
			this.txtTrieuChungBD = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtLoaiBN = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtMaDTsinhsong = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtptramDauthe = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtcoquan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label6 = new global::System.Windows.Forms.Label();
			this.lblDiachiBN = new global::System.Windows.Forms.Label();
			this.pnlBHYT = new global::System.Windows.Forms.Panel();
			this.lblChandoantuyenduoi = new global::System.Windows.Forms.Label();
			this.txtchandoantuyenduoi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtQRCode = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.lbldu5nam = new global::System.Windows.Forms.Label();
			this.dtpNgaydu5nam = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblTuyenBHYT = new global::System.Windows.Forms.Label();
			this.txtNoiCapThe = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtClinicName = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNoiDKKCBBD = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNoiDongtrusoKCBBD = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtOthu6 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtOthu5 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtOthu4 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNoiphattheBHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaQuyenloi_BHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtMaDtuong_BHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.chkGiayBHYT = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtMaDtuong_BHYT2 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtDiachi_bhyt = new global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
			this.lblPtramdauthe = new global::System.Windows.Forms.Label();
			this.cmdGetBV = new global::Janus.Windows.EditControls.UIButton();
			this.ctxBOD = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuBOD = new global::System.Windows.Forms.ToolStripMenuItem();
			this.txtEmail = new global::System.Windows.Forms.TextBox();
			this.pnlMain = new global::System.Windows.Forms.Panel();
			this.pnlFill = new global::System.Windows.Forms.Panel();
			this.panel6 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.grpChoKham = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdListKhoa = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdLichSu = new global::Janus.Windows.GridEX.GridEX();
			this.pnlRight = new global::System.Windows.Forms.Panel();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdRegExam = new global::Janus.Windows.GridEX.GridEX();
			this.pnlnutchucnang = new global::System.Windows.Forms.Panel();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.cmdInPhieuKham = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXoaKham = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThanhToanKham = new global::Janus.Windows.EditControls.UIButton();
			this.pnlPrint = new global::System.Windows.Forms.FlowLayoutPanel();
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.txtSoBA = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtSolankham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaLankham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaBN = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtSoBATCQG = new global::System.Windows.Forms.TextBox();
			this.lblsobenhan = new global::System.Windows.Forms.Label();
			this.txtLoaikham = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.txtdiachichitiet = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNguoiLienhe = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtSoDT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtCMT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtTEN_BN = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.lblLoaituoi = new global::System.Windows.Forms.Label();
			this.txtXaphuong = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtQuanhuyen = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtTinhTp = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkTpQH = new global::System.Windows.Forms.CheckBox();
			this.txtDantoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtNgheNghiep = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtDiachi = new global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
			this.dtpBOD = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel5 = new global::System.Windows.Forms.Panel();
			this.pnlChonphongkham = new global::System.Windows.Forms.Panel();
			this.txtExamtypeCode = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtMyNameEdit = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboKieuKham = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.pnlChonKieukham = new global::System.Windows.Forms.Panel();
			this.txtKieuKham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtPhongkham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.label27 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.label29 = new global::System.Windows.Forms.Label();
			this.txtmasothue = new global::System.Windows.Forms.TextBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.chkLaysokham = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtSoKcb = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtNoigioithieu = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.grdLichSuKCB = new global::Janus.Windows.GridEX.GridEX();
			this.txtNoichuyenden = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.pnlTieuDe = new global::System.Windows.Forms.Panel();
			this.label18 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.lblDoituongKCB = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtdoituongmau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.pThongTinQMS.SuspendLayout();
			this.pnlBHYT.SuspendLayout();
			this.ctxBOD.SuspendLayout();
			this.pnlMain.SuspendLayout();
			this.pnlFill.SuspendLayout();
			this.panel6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpChoKham).BeginInit();
			this.grpChoKham.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoa).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdLichSu).BeginInit();
			this.pnlRight.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdRegExam).BeginInit();
			this.pnlnutchucnang.SuspendLayout();
			this.panel3.SuspendLayout();
			this.pnlPrint.SuspendLayout();
			this.panel2.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel5.SuspendLayout();
			this.pnlChonphongkham.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).BeginInit();
			this.pnlChonKieukham.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.tabPage3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdLichSuKCB).BeginInit();
			this.panel1.SuspendLayout();
			this.pnlTieuDe.SuspendLayout();
			this.pnlBottom.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 679);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: Thêm mới BN";
			uistatusBarPanel.Width = 133;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+S: Lưu lại";
			uistatusBarPanel2.Width = 93;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc: Thoát Form";
			uistatusBarPanel3.Width = 105;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel4.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			uistatusBarPanel4.Key = "MSG";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Thông báo:";
			uistatusBarPanel4.Width = 77;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1006, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.TabStop = false;
			this.uiGroupBox2.Controls.Add(this.cmdCheckCard);
			this.uiGroupBox2.Controls.Add(this.chkTudongthemmoi);
			this.uiGroupBox2.Controls.Add(this.cmdQMSProperty);
			this.uiGroupBox2.Controls.Add(this.cmdConfig);
			this.uiGroupBox2.Controls.Add(this.cmdThemMoiBN);
			this.uiGroupBox2.Controls.Add(this.cmdSave);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1006, 55);
			this.uiGroupBox2.TabIndex = 2;
			this.uiGroupBox2.Text = "Chức năng";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdCheckCard.AutoSize = true;
			this.cmdCheckCard.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.cmdCheckCard.Location = new global::System.Drawing.Point(821, 24);
			this.cmdCheckCard.Name = "cmdCheckCard";
			this.cmdCheckCard.Size = new global::System.Drawing.Size(97, 15);
			this.cmdCheckCard.TabIndex = 444;
			this.cmdCheckCard.TabStop = true;
			this.cmdCheckCard.Text = "Check thẻ BHYT";
			this.cmdCheckCard.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.cmdCheckCard_LinkClicked);
			this.chkTudongthemmoi.AutoSize = true;
			this.chkTudongthemmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudongthemmoi.Location = new global::System.Drawing.Point(3, 24);
			this.chkTudongthemmoi.Name = "chkTudongthemmoi";
			this.chkTudongthemmoi.Size = new global::System.Drawing.Size(240, 19);
			this.chkTudongthemmoi.TabIndex = 443;
			this.chkTudongthemmoi.Text = "Tự động thêm mới Bệnh nhân liên tục?";
			this.toolTip1.SetToolTip(this.chkTudongthemmoi, "Chọn mục này nếu bạn muốn hệ thống tự động chuyển sang chế độ thêm mới Bệnh nhân khác ngay sau khi bạn vừa lưu xong Bệnh nhân hiện tại");
			this.chkTudongthemmoi.UseVisualStyleBackColor = true;
			this.cmdQMSProperty.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdQMSProperty.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdQMSProperty.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdQMSProperty.Location = new global::System.Drawing.Point(973, 16);
			this.cmdQMSProperty.Name = "cmdQMSProperty";
			this.cmdQMSProperty.Size = new global::System.Drawing.Size(33, 32);
			this.cmdQMSProperty.TabIndex = 31;
			this.cmdQMSProperty.TabStop = false;
			this.cmdQMSProperty.Text = "QMS";
			this.toolTip1.SetToolTip(this.cmdQMSProperty, "Cấu hình QMS tại máy tiếp đón");
			this.cmdQMSProperty.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(938, 16);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(33, 32);
			this.cmdConfig.TabIndex = 30;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdThemMoiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemMoiBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoiBN.Image");
			this.cmdThemMoiBN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThemMoiBN.Location = new global::System.Drawing.Point(363, 14);
			this.cmdThemMoiBN.Name = "cmdThemMoiBN";
			this.cmdThemMoiBN.Size = new global::System.Drawing.Size(120, 37);
			this.cmdThemMoiBN.TabIndex = 28;
			this.cmdThemMoiBN.TabStop = false;
			this.cmdThemMoiBN.Text = "&Thêm mới";
			this.cmdThemMoiBN.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdThemMoiBN.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(489, 14);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(129, 37);
			this.cmdSave.TabIndex = 27;
			this.cmdSave.Text = "Cập Nhật";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.pThongTinQMS.Controls.Add(this.txtTS);
			this.pThongTinQMS.Controls.Add(this.txtSoQMS);
			this.pThongTinQMS.Controls.Add(this.cmdRestore);
			this.pThongTinQMS.Controls.Add(this.lnkRestoreIgnoreQMS);
			this.pThongTinQMS.Controls.Add(this.lblThongbaouutien);
			this.pThongTinQMS.Controls.Add(this.lblQMS);
			this.pThongTinQMS.Controls.Add(this.chkUuTien);
			this.pThongTinQMS.Controls.Add(this.cmdStart);
			this.pThongTinQMS.Controls.Add(this.cmdStop);
			this.pThongTinQMS.Controls.Add(this.cmdGoiSoKham);
			this.pThongTinQMS.Controls.Add(this.cmdXoaSoKham);
			this.pThongTinQMS.Controls.Add(this.label5);
			this.pThongTinQMS.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pThongTinQMS.Location = new global::System.Drawing.Point(0, 0);
			this.pThongTinQMS.Name = "pThongTinQMS";
			this.pThongTinQMS.Size = new global::System.Drawing.Size(821, 44);
			this.pThongTinQMS.TabIndex = 200;
			this.txtTS.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtTS.Font = new global::System.Drawing.Font("Arial", 20f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTS.Location = new global::System.Drawing.Point(256, 3);
			this.txtTS.Name = "txtTS";
			this.txtTS.ReadOnly = true;
			this.txtTS.Size = new global::System.Drawing.Size(112, 38);
			this.txtTS.TabIndex = 611;
			this.txtTS.TabStop = false;
			this.txtTS.Text = "200";
			this.txtTS.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtTS.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoQMS.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSoQMS.Font = new global::System.Drawing.Font("Arial", 20f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoQMS.Location = new global::System.Drawing.Point(117, 3);
			this.txtSoQMS.Name = "txtSoQMS";
			this.txtSoQMS.ReadOnly = true;
			this.txtSoQMS.Size = new global::System.Drawing.Size(112, 38);
			this.txtSoQMS.TabIndex = 610;
			this.txtSoQMS.TabStop = false;
			this.txtSoQMS.Text = "200";
			this.txtSoQMS.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoQMS.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdRestore.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdRestore.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdRestore.BackgroundImage");
			this.cmdRestore.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdRestore.Location = new global::System.Drawing.Point(765, 2);
			this.cmdRestore.Name = "cmdRestore";
			this.cmdRestore.Size = new global::System.Drawing.Size(40, 40);
			this.cmdRestore.TabIndex = 596;
			this.cmdRestore.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdRestore, "Khôi phục số khám bị bỏ qua, bị hủy...");
			this.cmdRestore.UseVisualStyleBackColor = false;
			this.lnkRestoreIgnoreQMS.AutoSize = true;
			this.lnkRestoreIgnoreQMS.Enabled = false;
			this.lnkRestoreIgnoreQMS.Location = new global::System.Drawing.Point(568, 27);
			this.lnkRestoreIgnoreQMS.Name = "lnkRestoreIgnoreQMS";
			this.lnkRestoreIgnoreQMS.Size = new global::System.Drawing.Size(188, 13);
			this.lnkRestoreIgnoreQMS.TabIndex = 539;
			this.lnkRestoreIgnoreQMS.TabStop = true;
			this.lnkRestoreIgnoreQMS.Text = "Khôi phục số khám bị bỏ qua, bị hủy...";
			this.lnkRestoreIgnoreQMS.Visible = false;
			this.lblThongbaouutien.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lblThongbaouutien.Font = new global::System.Drawing.Font("Arial", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblThongbaouutien.ForeColor = global::System.Drawing.Color.Red;
			this.lblThongbaouutien.Location = new global::System.Drawing.Point(811, 0);
			this.lblThongbaouutien.Name = "lblThongbaouutien";
			this.lblThongbaouutien.Size = new global::System.Drawing.Size(10, 44);
			this.lblThongbaouutien.TabIndex = 595;
			this.lblThongbaouutien.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblQMS.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lblQMS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblQMS.ForeColor = global::System.Drawing.Color.Black;
			this.lblQMS.Location = new global::System.Drawing.Point(0, 0);
			this.lblQMS.Name = "lblQMS";
			this.lblQMS.Size = new global::System.Drawing.Size(115, 44);
			this.lblQMS.TabIndex = 594;
			this.lblQMS.Text = "Hàng đợi QMS:";
			this.lblQMS.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkUuTien.Enabled = false;
			this.chkUuTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkUuTien.Location = new global::System.Drawing.Point(569, 3);
			this.chkUuTien.Name = "chkUuTien";
			this.chkUuTien.Size = new global::System.Drawing.Size(152, 23);
			this.chkUuTien.TabIndex = 10;
			this.chkUuTien.TabStop = false;
			this.chkUuTien.Text = "Đối tượng ưu tiên";
			this.chkUuTien.Visible = false;
			this.chkUuTien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdStart.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdStart.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdStart.BackgroundImage");
			this.cmdStart.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.cmdStart.Location = new global::System.Drawing.Point(481, 3);
			this.cmdStart.Name = "cmdStart";
			this.cmdStart.Size = new global::System.Drawing.Size(40, 40);
			this.cmdStart.TabIndex = 62;
			this.cmdStart.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdStart, "Kích hoạt gọi số khám");
			this.cmdStart.UseVisualStyleBackColor = false;
			this.cmdStop.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdStop.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdStop.BackgroundImage");
			this.cmdStop.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.cmdStop.Location = new global::System.Drawing.Point(439, 3);
			this.cmdStop.Name = "cmdStop";
			this.cmdStop.Size = new global::System.Drawing.Size(40, 40);
			this.cmdStop.TabIndex = 61;
			this.cmdStop.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdStop, "Tạm dừng gọi số khám");
			this.cmdStop.UseVisualStyleBackColor = false;
			this.cmdGoiSoKham.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdGoiSoKham.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGoiSoKham.BackgroundImage");
			this.cmdGoiSoKham.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdGoiSoKham.Location = new global::System.Drawing.Point(398, 2);
			this.cmdGoiSoKham.Name = "cmdGoiSoKham";
			this.cmdGoiSoKham.Size = new global::System.Drawing.Size(40, 40);
			this.cmdGoiSoKham.TabIndex = 60;
			this.cmdGoiSoKham.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdGoiSoKham, "Gọi số khám tiếp theo");
			this.cmdGoiSoKham.UseVisualStyleBackColor = false;
			this.cmdXoaSoKham.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdXoaSoKham.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaSoKham.BackgroundImage");
			this.cmdXoaSoKham.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdXoaSoKham.Location = new global::System.Drawing.Point(522, 2);
			this.cmdXoaSoKham.Name = "cmdXoaSoKham";
			this.cmdXoaSoKham.Size = new global::System.Drawing.Size(40, 40);
			this.cmdXoaSoKham.TabIndex = 63;
			this.cmdXoaSoKham.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdXoaSoKham, "Xóa số thứ tự");
			this.cmdXoaSoKham.UseVisualStyleBackColor = false;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label5.Location = new global::System.Drawing.Point(231, 6);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(23, 31);
			this.label5.TabIndex = 8;
			this.label5.Text = "/";
			this.txtIDKieuKham.BackColor = global::System.Drawing.Color.White;
			this.txtIDKieuKham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDKieuKham.Location = new global::System.Drawing.Point(7, 465);
			this.txtIDKieuKham.Name = "txtIDKieuKham";
			this.txtIDKieuKham.Size = new global::System.Drawing.Size(12, 23);
			this.txtIDKieuKham.TabIndex = 539;
			this.txtIDKieuKham.TabStop = false;
			this.txtIDKieuKham.Visible = false;
			this.lblNamsinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNamsinh.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblNamsinh.Location = new global::System.Drawing.Point(501, 9);
			this.lblNamsinh.Name = "lblNamsinh";
			this.lblNamsinh.Size = new global::System.Drawing.Size(77, 21);
			this.lblNamsinh.TabIndex = 448;
			this.lblNamsinh.Text = "Năm sinh:";
			this.lblNamsinh.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(514, 59);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(56, 21);
			this.label22.TabIndex = 445;
			this.label22.Text = "Email:";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new global::System.Drawing.Point(480, 37);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(98, 21);
			this.label21.TabIndex = 443;
			this.label21.Text = "Nghề nghiệp:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label35.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label35.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label35.Location = new global::System.Drawing.Point(19, 136);
			this.label35.Name = "label35";
			this.label35.Size = new global::System.Drawing.Size(90, 21);
			this.label35.TabIndex = 439;
			this.label35.Text = "Dịch vụ khám:";
			this.label35.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label17.Location = new global::System.Drawing.Point(22, 111);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(90, 21);
			this.label17.TabIndex = 418;
			this.label17.Text = "Triệu chứng:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lnkThem.AutoSize = true;
			this.lnkThem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkThem.Location = new global::System.Drawing.Point(676, 86);
			this.lnkThem.Name = "lnkThem";
			this.lnkThem.Size = new global::System.Drawing.Size(130, 15);
			this.lnkThem.TabIndex = 538;
			this.lnkThem.TabStop = true;
			this.lnkThem.Text = "Thêm mới nơi KCBBĐ";
			this.toolTip1.SetToolTip(this.lnkThem, "Nhấn vào đây để thêm mới nơi ĐKKCB ban đầu");
			this.lnkThem.Visible = false;
			this.lblDiachiBHYT.BackColor = global::System.Drawing.Color.Transparent;
			this.lblDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBHYT.Location = new global::System.Drawing.Point(32, 81);
			this.lblDiachiBHYT.Name = "lblDiachiBHYT";
			this.lblDiachiBHYT.Size = new global::System.Drawing.Size(87, 21);
			this.lblDiachiBHYT.TabIndex = 537;
			this.lblDiachiBHYT.Text = "Địa chỉ BHYT:";
			this.lblDiachiBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblNoiCapThe.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNoiCapThe.Location = new global::System.Drawing.Point(588, 64);
			this.lblNoiCapThe.Name = "lblNoiCapThe";
			this.lblNoiCapThe.Size = new global::System.Drawing.Size(223, 18);
			this.lblNoiCapThe.TabIndex = 441;
			this.lblNoiCapThe.Text = "Hà Nội";
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label24.Location = new global::System.Drawing.Point(477, 84);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(109, 21);
			this.label24.TabIndex = 440;
			this.label24.Text = "Nơi ĐKKCBBĐ :";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblClinicName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblClinicName.Location = new global::System.Drawing.Point(588, 86);
			this.lblClinicName.Name = "lblClinicName";
			this.lblClinicName.Size = new global::System.Drawing.Size(221, 19);
			this.lblClinicName.TabIndex = 439;
			this.lblClinicName.Text = "ClinicName";
			this.lblClinicName.Visible = false;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label20.Location = new global::System.Drawing.Point(477, 61);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(109, 21);
			this.label20.TabIndex = 438;
			this.label20.Text = "Nơi cấp thẻ :";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label40.AutoSize = true;
			this.label40.BackColor = global::System.Drawing.SystemColors.Control;
			this.label40.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label40.Location = new global::System.Drawing.Point(276, 62);
			this.label40.Name = "label40";
			this.label40.Size = new global::System.Drawing.Size(57, 15);
			this.label40.TabIndex = 433;
			this.label40.Text = "đến ngày";
			this.label39.BackColor = global::System.Drawing.Color.Transparent;
			this.label39.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label39.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label39.Location = new global::System.Drawing.Point(32, 57);
			this.label39.Name = "label39";
			this.label39.Size = new global::System.Drawing.Size(87, 21);
			this.label39.TabIndex = 432;
			this.label39.Text = "Ngày đăng ký:";
			this.label39.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInsToDate.CustomFormat = "dd/MM/yyyy";
			this.dtInsToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInsToDate.DropDownCalendar.Name = "";
			this.dtInsToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInsToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInsToDate.Location = new global::System.Drawing.Point(339, 57);
			this.dtInsToDate.Name = "dtInsToDate";
			this.dtInsToDate.ShowUpDown = true;
			this.dtInsToDate.Size = new global::System.Drawing.Size(132, 23);
			this.dtInsToDate.TabIndex = 10;
			this.dtInsToDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtInsToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInsFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtInsFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInsFromDate.DropDownCalendar.Name = "";
			this.dtInsFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInsFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInsFromDate.Location = new global::System.Drawing.Point(123, 57);
			this.dtInsFromDate.Name = "dtInsFromDate";
			this.dtInsFromDate.ShowUpDown = true;
			this.dtInsFromDate.Size = new global::System.Drawing.Size(136, 23);
			this.dtInsFromDate.TabIndex = 9;
			this.dtInsFromDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtInsFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkChuyenVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuyenVien.Location = new global::System.Drawing.Point(480, 107);
			this.chkChuyenVien.Name = "chkChuyenVien";
			this.chkChuyenVien.Size = new global::System.Drawing.Size(106, 23);
			this.chkChuyenVien.TabIndex = 12;
			this.chkChuyenVien.TabStop = false;
			this.chkChuyenVien.Text = "BV chuyển đến:";
			this.chkChuyenVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkTraiTuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTraiTuyen.Location = new global::System.Drawing.Point(372, 109);
			this.chkTraiTuyen.Name = "chkTraiTuyen";
			this.chkTraiTuyen.Size = new global::System.Drawing.Size(99, 18);
			this.chkTraiTuyen.TabIndex = 12;
			this.chkTraiTuyen.TabStop = false;
			this.chkTraiTuyen.Text = "Trái tuyến?";
			this.chkTraiTuyen.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.lblMatheBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMatheBHYT.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblMatheBHYT.Location = new global::System.Drawing.Point(34, 32);
			this.lblMatheBHYT.Name = "lblMatheBHYT";
			this.lblMatheBHYT.Size = new global::System.Drawing.Size(85, 21);
			this.lblMatheBHYT.TabIndex = 421;
			this.lblMatheBHYT.Text = "Mã thẻ BHYT:";
			this.lblMatheBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblPtram.BackColor = global::System.Drawing.Color.Transparent;
			this.lblPtram.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblPtram.Location = new global::System.Drawing.Point(480, 31);
			this.lblPtram.Name = "lblPtram";
			this.lblPtram.Size = new global::System.Drawing.Size(106, 21);
			this.lblPtram.TabIndex = 410;
			this.lblPtram.Text = "Mức hưởng:";
			this.lblPtram.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label25.AutoSize = true;
			this.label25.BackColor = global::System.Drawing.Color.Transparent;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.Location = new global::System.Drawing.Point(676, 34);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(24, 15);
			this.label25.TabIndex = 411;
			this.label25.Text = "(%)";
			this.chkCapCuu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCapCuu.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkCapCuu.Location = new global::System.Drawing.Point(271, 109);
			this.chkCapCuu.Name = "chkCapCuu";
			this.chkCapCuu.Size = new global::System.Drawing.Size(82, 18);
			this.chkCapCuu.TabIndex = 12;
			this.chkCapCuu.TabStop = false;
			this.chkCapCuu.Text = "Cấp cứu?";
			this.chkCapCuu.ToolTipText = "Dành cho bệnh nhân cấp cứu";
			this.chkCapCuu.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label14.Location = new global::System.Drawing.Point(427, 69);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(65, 21);
			this.label14.TabIndex = 412;
			this.label14.Text = "Lần khám:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(253, 41);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(68, 15);
			this.label12.TabIndex = 407;
			this.label12.Text = "Số CMT:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboPatientSex.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPatientSex.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Nam";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nữ";
			uicomboBoxItem2.Value = 1;
			this.cboPatientSex.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2
			});
			this.cboPatientSex.Location = new global::System.Drawing.Point(111, 36);
			this.cboPatientSex.Name = "cboPatientSex";
			this.cboPatientSex.Size = new global::System.Drawing.Size(136, 21);
			this.cboPatientSex.TabIndex = 16;
			this.cboPatientSex.Text = "Giới tính";
			this.cboPatientSex.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label11.Location = new global::System.Drawing.Point(22, 36);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(90, 21);
			this.label11.TabIndex = 404;
			this.label11.Text = "Giới tính:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(480, 88);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(98, 21);
			this.label9.TabIndex = 401;
			this.label9.Text = "Số ĐT liên hệ:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuoi.Location = new global::System.Drawing.Point(725, 9);
			this.txtTuoi.MaxLength = 3;
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.Numeric = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(34, 21);
			this.txtTuoi.TabIndex = 15;
			this.txtTuoi.Text = "100";
			this.txtTuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtTuoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblTuoi.AutoSize = true;
			this.lblTuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTuoi.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblTuoi.Location = new global::System.Drawing.Point(691, 13);
			this.lblTuoi.Name = "lblTuoi";
			this.lblTuoi.Size = new global::System.Drawing.Size(31, 15);
			this.lblTuoi.TabIndex = 4;
			this.lblTuoi.Text = "Tuổi";
			this.lblHoten.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblHoten.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblHoten.Location = new global::System.Drawing.Point(22, 8);
			this.lblHoten.Name = "lblHoten";
			this.lblHoten.Size = new global::System.Drawing.Size(90, 21);
			this.lblHoten.TabIndex = 387;
			this.lblHoten.Text = "Họ và tên:";
			this.lblHoten.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label3.Location = new global::System.Drawing.Point(22, 96);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(97, 21);
			this.label3.TabIndex = 385;
			this.label3.Text = "Ngày khám:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtCreateDate.Location = new global::System.Drawing.Point(118, 96);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(151, 21);
			this.dtCreateDate.TabIndex = 1;
			this.dtCreateDate.TabStop = false;
			this.dtCreateDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtCreateDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label2.Location = new global::System.Drawing.Point(262, 69);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(72, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "Mã khám :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label1.Location = new global::System.Drawing.Point(25, 69);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(94, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã bệnh nhân :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIDPkham.BackColor = global::System.Drawing.Color.White;
			this.txtIDPkham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPkham.Location = new global::System.Drawing.Point(18, 418);
			this.txtIDPkham.Name = "txtIDPkham";
			this.txtIDPkham.Size = new global::System.Drawing.Size(17, 23);
			this.txtIDPkham.TabIndex = 540;
			this.txtIDPkham.TabStop = false;
			this.txtIDPkham.Visible = false;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdThemmoiDiachinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemmoiDiachinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemmoiDiachinh.Image");
			this.cmdThemmoiDiachinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThemmoiDiachinh.Location = new global::System.Drawing.Point(438, 62);
			this.cmdThemmoiDiachinh.Name = "cmdThemmoiDiachinh";
			this.cmdThemmoiDiachinh.Size = new global::System.Drawing.Size(21, 21);
			this.cmdThemmoiDiachinh.TabIndex = 610;
			this.cmdThemmoiDiachinh.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdThemmoiDiachinh, "Thêm mới địa chính");
			this.cmdThemmoiDiachinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtTrieuChungBD._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtTrieuChungBD._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrieuChungBD._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTrieuChungBD.AddValues = true;
			this.txtTrieuChungBD.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTrieuChungBD.AutoCompleteList");
			this.txtTrieuChungBD.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTrieuChungBD.CaseSensitive = false;
			this.txtTrieuChungBD.CompareNoID = true;
			this.txtTrieuChungBD.DefaultCode = "-1";
			this.txtTrieuChungBD.DefaultID = "-1";
			this.txtTrieuChungBD.Drug_ID = null;
			this.txtTrieuChungBD.ExtraWidth = 0;
			this.txtTrieuChungBD.FillValueAfterSelect = false;
			this.txtTrieuChungBD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrieuChungBD.LOAI_DANHMUC = "TRIEU_CHUNG";
			this.txtTrieuChungBD.Location = new global::System.Drawing.Point(111, 111);
			this.txtTrieuChungBD.MaxHeight = 279;
			this.txtTrieuChungBD.MinTypedCharacters = 2;
			this.txtTrieuChungBD.MyCode = "-1";
			this.txtTrieuChungBD.MyID = "-1";
			this.txtTrieuChungBD.Name = "txtTrieuChungBD";
			this.txtTrieuChungBD.RaiseEvent = false;
			this.txtTrieuChungBD.RaiseEventEnter = false;
			this.txtTrieuChungBD.RaiseEventEnterWhenEmpty = false;
			this.txtTrieuChungBD.SelectedIndex = -1;
			this.txtTrieuChungBD.Size = new global::System.Drawing.Size(348, 21);
			this.txtTrieuChungBD.splitChar = '@';
			this.txtTrieuChungBD.splitCharIDAndCode = '#';
			this.txtTrieuChungBD.TabIndex = 21;
			this.txtTrieuChungBD.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtTrieuChungBD, "Triệu chứng ban đầu");
			this.txtTrieuChungBD.txtMyCode = null;
			this.txtTrieuChungBD.txtMyCode_Edit = null;
			this.txtTrieuChungBD.txtMyID = null;
			this.txtTrieuChungBD.txtMyID_Edit = null;
			this.txtTrieuChungBD.txtMyName = null;
			this.txtTrieuChungBD.txtMyName_Edit = null;
			this.txtTrieuChungBD.txtNext = null;
			this.txtLoaiBN._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaiBN._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiBN._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaiBN.AddValues = false;
			this.txtLoaiBN.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaiBN.AutoCompleteList");
			this.txtLoaiBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaiBN.CaseSensitive = false;
			this.txtLoaiBN.CompareNoID = true;
			this.txtLoaiBN.DefaultCode = "-1";
			this.txtLoaiBN.DefaultID = "-1";
			this.txtLoaiBN.Drug_ID = null;
			this.txtLoaiBN.ExtraWidth = 0;
			this.txtLoaiBN.FillValueAfterSelect = false;
			this.txtLoaiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiBN.LOAI_DANHMUC = "NHOM_BENHNHAN";
			this.txtLoaiBN.Location = new global::System.Drawing.Point(111, 33);
			this.txtLoaiBN.MaxHeight = -1;
			this.txtLoaiBN.MinTypedCharacters = 2;
			this.txtLoaiBN.MyCode = "-1";
			this.txtLoaiBN.MyID = "-1";
			this.txtLoaiBN.Name = "txtLoaiBN";
			this.txtLoaiBN.RaiseEvent = false;
			this.txtLoaiBN.RaiseEventEnter = false;
			this.txtLoaiBN.RaiseEventEnterWhenEmpty = false;
			this.txtLoaiBN.SelectedIndex = -1;
			this.txtLoaiBN.Size = new global::System.Drawing.Size(348, 21);
			this.txtLoaiBN.splitChar = '@';
			this.txtLoaiBN.splitCharIDAndCode = '#';
			this.txtLoaiBN.TabIndex = 10;
			this.txtLoaiBN.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtLoaiBN, "Nhấn vào đây để xem và bổ sung thêm danh mục dân tộc");
			this.txtLoaiBN.txtMyCode = null;
			this.txtLoaiBN.txtMyCode_Edit = null;
			this.txtLoaiBN.txtMyID = null;
			this.txtLoaiBN.txtMyID_Edit = null;
			this.txtLoaiBN.txtMyName = null;
			this.txtLoaiBN.txtMyName_Edit = null;
			this.txtLoaiBN.txtNext = null;
			this.txtMaDTsinhsong._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtMaDTsinhsong._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDTsinhsong._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMaDTsinhsong.AddValues = true;
			this.txtMaDTsinhsong.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMaDTsinhsong.AutoCompleteList");
			this.txtMaDTsinhsong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaDTsinhsong.CaseSensitive = false;
			this.txtMaDTsinhsong.CompareNoID = true;
			this.txtMaDTsinhsong.DefaultCode = "-1";
			this.txtMaDTsinhsong.DefaultID = "-1";
			this.txtMaDTsinhsong.Drug_ID = null;
			this.txtMaDTsinhsong.ExtraWidth = 0;
			this.txtMaDTsinhsong.FillValueAfterSelect = true;
			this.txtMaDTsinhsong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDTsinhsong.LOAI_DANHMUC = "MADOITUONGSINHSONG";
			this.txtMaDTsinhsong.Location = new global::System.Drawing.Point(123, 106);
			this.txtMaDTsinhsong.MaxHeight = 278;
			this.txtMaDTsinhsong.MinTypedCharacters = 2;
			this.txtMaDTsinhsong.MyCode = "-1";
			this.txtMaDTsinhsong.MyID = "-1";
			this.txtMaDTsinhsong.Name = "txtMaDTsinhsong";
			this.txtMaDTsinhsong.RaiseEvent = true;
			this.txtMaDTsinhsong.RaiseEventEnter = true;
			this.txtMaDTsinhsong.RaiseEventEnterWhenEmpty = false;
			this.txtMaDTsinhsong.SelectedIndex = -1;
			this.txtMaDTsinhsong.Size = new global::System.Drawing.Size(136, 21);
			this.txtMaDTsinhsong.splitChar = '@';
			this.txtMaDTsinhsong.splitCharIDAndCode = '#';
			this.txtMaDTsinhsong.TabIndex = 12;
			this.txtMaDTsinhsong.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtMaDTsinhsong, "Mã đối tượng sinh sống");
			this.txtMaDTsinhsong.txtMyCode = null;
			this.txtMaDTsinhsong.txtMyCode_Edit = null;
			this.txtMaDTsinhsong.txtMyID = null;
			this.txtMaDTsinhsong.txtMyID_Edit = null;
			this.txtMaDTsinhsong.txtMyName = null;
			this.txtMaDTsinhsong.txtMyName_Edit = null;
			this.txtMaDTsinhsong.txtNext = null;
			this.txtPtramBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(588, 29);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(36, 26);
			this.txtPtramBHYT.TabIndex = 610;
			this.txtPtramBHYT.TabStop = false;
			this.txtPtramBHYT.Text = "100";
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtPtramBHYT, "Phần trăm hưởng của bệnh nhân");
			this.txtPtramBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtptramDauthe.BackColor = global::System.Drawing.Color.White;
			this.txtptramDauthe.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtptramDauthe.Location = new global::System.Drawing.Point(641, 29);
			this.txtptramDauthe.Name = "txtptramDauthe";
			this.txtptramDauthe.ReadOnly = true;
			this.txtptramDauthe.Size = new global::System.Drawing.Size(36, 26);
			this.txtptramDauthe.TabIndex = 611;
			this.txtptramDauthe.TabStop = false;
			this.txtptramDauthe.Text = "100";
			this.txtptramDauthe.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtptramDauthe, "Phần trăm theo đầu thẻ");
			this.txtptramDauthe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtcoquan._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtcoquan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtcoquan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtcoquan.AddValues = true;
			this.txtcoquan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtcoquan.AutoCompleteList");
			this.txtcoquan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtcoquan.CaseSensitive = false;
			this.txtcoquan.CompareNoID = true;
			this.txtcoquan.DefaultCode = "-1";
			this.txtcoquan.DefaultID = "-1";
			this.txtcoquan.Drug_ID = null;
			this.txtcoquan.ExtraWidth = 0;
			this.txtcoquan.FillValueAfterSelect = false;
			this.txtcoquan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtcoquan.LOAI_DANHMUC = "NHOM_BENHNHAN";
			this.txtcoquan.Location = new global::System.Drawing.Point(111, 59);
			this.txtcoquan.MaxHeight = -1;
			this.txtcoquan.MinTypedCharacters = 2;
			this.txtcoquan.MyCode = "-1";
			this.txtcoquan.MyID = "-1";
			this.txtcoquan.Name = "txtcoquan";
			this.txtcoquan.RaiseEvent = false;
			this.txtcoquan.RaiseEventEnter = false;
			this.txtcoquan.RaiseEventEnterWhenEmpty = false;
			this.txtcoquan.SelectedIndex = -1;
			this.txtcoquan.Size = new global::System.Drawing.Size(348, 21);
			this.txtcoquan.splitChar = '@';
			this.txtcoquan.splitCharIDAndCode = '#';
			this.txtcoquan.TabIndex = 594;
			this.txtcoquan.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtcoquan, "Nhấn vào đây để xem và bổ sung thêm danh mục dân tộc");
			this.txtcoquan.txtMyCode = null;
			this.txtcoquan.txtMyCode_Edit = null;
			this.txtcoquan.txtMyID = null;
			this.txtcoquan.txtMyID_Edit = null;
			this.txtcoquan.txtMyName = null;
			this.txtcoquan.txtMyName_Edit = null;
			this.txtcoquan.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(498, 62);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(80, 21);
			this.label6.TabIndex = 581;
			this.label6.Text = "Dân tộc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDiachiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBN.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblDiachiBN.Location = new global::System.Drawing.Point(22, 62);
			this.lblDiachiBN.Name = "lblDiachiBN";
			this.lblDiachiBN.Size = new global::System.Drawing.Size(90, 21);
			this.lblDiachiBN.TabIndex = 583;
			this.lblDiachiBN.Text = "Địa chỉ:";
			this.lblDiachiBN.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlBHYT.Controls.Add(this.lblChandoantuyenduoi);
			this.pnlBHYT.Controls.Add(this.txtchandoantuyenduoi);
			this.pnlBHYT.Controls.Add(this.txtQRCode);
			this.pnlBHYT.Controls.Add(this.lbldu5nam);
			this.pnlBHYT.Controls.Add(this.dtpNgaydu5nam);
			this.pnlBHYT.Controls.Add(this.lblTuyenBHYT);
			this.pnlBHYT.Controls.Add(this.txtNoiCapThe);
			this.pnlBHYT.Controls.Add(this.txtClinicName);
			this.pnlBHYT.Controls.Add(this.txtNoiDKKCBBD);
			this.pnlBHYT.Controls.Add(this.txtNoiDongtrusoKCBBD);
			this.pnlBHYT.Controls.Add(this.txtOthu6);
			this.pnlBHYT.Controls.Add(this.txtOthu5);
			this.pnlBHYT.Controls.Add(this.txtOthu4);
			this.pnlBHYT.Controls.Add(this.txtNoiphattheBHYT);
			this.pnlBHYT.Controls.Add(this.txtMaQuyenloi_BHYT);
			this.pnlBHYT.Controls.Add(this.label8);
			this.pnlBHYT.Controls.Add(this.txtMaDtuong_BHYT);
			this.pnlBHYT.Controls.Add(this.txtptramDauthe);
			this.pnlBHYT.Controls.Add(this.txtPtramBHYT);
			this.pnlBHYT.Controls.Add(this.txtMaDTsinhsong);
			this.pnlBHYT.Controls.Add(this.label13);
			this.pnlBHYT.Controls.Add(this.chkGiayBHYT);
			this.pnlBHYT.Controls.Add(this.chkChuyenVien);
			this.pnlBHYT.Controls.Add(this.txtMaDtuong_BHYT2);
			this.pnlBHYT.Controls.Add(this.label39);
			this.pnlBHYT.Controls.Add(this.txtDiachi_bhyt);
			this.pnlBHYT.Controls.Add(this.dtInsToDate);
			this.pnlBHYT.Controls.Add(this.label40);
			this.pnlBHYT.Controls.Add(this.lblMatheBHYT);
			this.pnlBHYT.Controls.Add(this.dtInsFromDate);
			this.pnlBHYT.Controls.Add(this.label20);
			this.pnlBHYT.Controls.Add(this.lnkThem);
			this.pnlBHYT.Controls.Add(this.lblClinicName);
			this.pnlBHYT.Controls.Add(this.label24);
			this.pnlBHYT.Controls.Add(this.label25);
			this.pnlBHYT.Controls.Add(this.lblPtram);
			this.pnlBHYT.Controls.Add(this.lblDiachiBHYT);
			this.pnlBHYT.Controls.Add(this.chkTraiTuyen);
			this.pnlBHYT.Controls.Add(this.chkCapCuu);
			this.pnlBHYT.Controls.Add(this.lblNoiCapThe);
			this.pnlBHYT.Controls.Add(this.lblPtramdauthe);
			this.pnlBHYT.Location = new global::System.Drawing.Point(-6, 120);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new global::System.Drawing.Size(821, 159);
			this.pnlBHYT.TabIndex = 0;
			this.pnlBHYT.TabStop = true;
			this.lblChandoantuyenduoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblChandoantuyenduoi.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblChandoantuyenduoi.Location = new global::System.Drawing.Point(481, 131);
			this.lblChandoantuyenduoi.Name = "lblChandoantuyenduoi";
			this.lblChandoantuyenduoi.Size = new global::System.Drawing.Size(104, 21);
			this.lblChandoantuyenduoi.TabIndex = 618;
			this.lblChandoantuyenduoi.Text = "CĐ tuyến dưới:";
			this.lblChandoantuyenduoi.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblChandoantuyenduoi.Visible = false;
			this.txtchandoantuyenduoi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtchandoantuyenduoi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchandoantuyenduoi._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtchandoantuyenduoi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtchandoantuyenduoi.AutoCompleteList");
			this.txtchandoantuyenduoi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtchandoantuyenduoi.CaseSensitive = false;
			this.txtchandoantuyenduoi.CompareNoID = true;
			this.txtchandoantuyenduoi.DefaultCode = "-1";
			this.txtchandoantuyenduoi.DefaultID = "-1";
			this.txtchandoantuyenduoi.Drug_ID = null;
			this.txtchandoantuyenduoi.ExtraWidth = 0;
			this.txtchandoantuyenduoi.FillValueAfterSelect = false;
			this.txtchandoantuyenduoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchandoantuyenduoi.Location = new global::System.Drawing.Point(588, 131);
			this.txtchandoantuyenduoi.MaxHeight = 289;
			this.txtchandoantuyenduoi.MinTypedCharacters = 2;
			this.txtchandoantuyenduoi.MyCode = "-1";
			this.txtchandoantuyenduoi.MyID = "-1";
			this.txtchandoantuyenduoi.MyText = "";
			this.txtchandoantuyenduoi.Name = "txtchandoantuyenduoi";
			this.txtchandoantuyenduoi.RaiseEvent = true;
			this.txtchandoantuyenduoi.RaiseEventEnter = true;
			this.txtchandoantuyenduoi.RaiseEventEnterWhenEmpty = true;
			this.txtchandoantuyenduoi.SelectedIndex = -1;
			this.txtchandoantuyenduoi.Size = new global::System.Drawing.Size(221, 21);
			this.txtchandoantuyenduoi.splitChar = '@';
			this.txtchandoantuyenduoi.splitCharIDAndCode = '#';
			this.txtchandoantuyenduoi.TabIndex = 617;
			this.txtchandoantuyenduoi.TabStop = false;
			this.txtchandoantuyenduoi.TakeCode = false;
			this.txtchandoantuyenduoi.txtMyCode = null;
			this.txtchandoantuyenduoi.txtMyCode_Edit = null;
			this.txtchandoantuyenduoi.txtMyID = null;
			this.txtchandoantuyenduoi.txtMyID_Edit = null;
			this.txtchandoantuyenduoi.txtMyName = null;
			this.txtchandoantuyenduoi.txtMyName_Edit = null;
			this.txtchandoantuyenduoi.txtNext = null;
			this.txtchandoantuyenduoi.Visible = false;
			this.txtQRCode.BackColor = global::System.Drawing.Color.White;
			this.txtQRCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtQRCode.Location = new global::System.Drawing.Point(123, 5);
			this.txtQRCode.Name = "txtQRCode";
			this.txtQRCode.Size = new global::System.Drawing.Size(686, 21);
			this.txtQRCode.TabIndex = 0;
			this.txtQRCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lbldu5nam.BackColor = global::System.Drawing.Color.Transparent;
			this.lbldu5nam.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbldu5nam.Location = new global::System.Drawing.Point(241, 132);
			this.lbldu5nam.Name = "lbldu5nam";
			this.lbldu5nam.Size = new global::System.Drawing.Size(96, 21);
			this.lbldu5nam.TabIndex = 616;
			this.lbldu5nam.Text = "Ngày đủ 5 năm:";
			this.lbldu5nam.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lbldu5nam.Visible = false;
			this.dtpNgaydu5nam.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaydu5nam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaydu5nam.DropDownCalendar.Name = "";
			this.dtpNgaydu5nam.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaydu5nam.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaydu5nam.Location = new global::System.Drawing.Point(339, 130);
			this.dtpNgaydu5nam.Name = "dtpNgaydu5nam";
			this.dtpNgaydu5nam.ShowUpDown = true;
			this.dtpNgaydu5nam.Size = new global::System.Drawing.Size(132, 23);
			this.dtpNgaydu5nam.TabIndex = 615;
			this.dtpNgaydu5nam.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpNgaydu5nam.Visible = false;
			this.dtpNgaydu5nam.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.lblTuyenBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblTuyenBHYT.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold);
			this.lblTuyenBHYT.Location = new global::System.Drawing.Point(704, 28);
			this.lblTuyenBHYT.Name = "lblTuyenBHYT";
			this.lblTuyenBHYT.Size = new global::System.Drawing.Size(111, 26);
			this.lblTuyenBHYT.TabIndex = 542;
			this.lblTuyenBHYT.Text = "ĐÚNG TUYẾN";
			this.lblTuyenBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblTuyenBHYT.Visible = false;
			this.txtNoiCapThe.BackColor = global::System.Drawing.Color.White;
			this.txtNoiCapThe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiCapThe.Location = new global::System.Drawing.Point(588, 59);
			this.txtNoiCapThe.Name = "txtNoiCapThe";
			this.txtNoiCapThe.ReadOnly = true;
			this.txtNoiCapThe.Size = new global::System.Drawing.Size(221, 21);
			this.txtNoiCapThe.TabIndex = 612;
			this.txtNoiCapThe.TabStop = false;
			this.txtNoiCapThe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtClinicName.BackColor = global::System.Drawing.Color.White;
			this.txtClinicName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtClinicName.Location = new global::System.Drawing.Point(588, 83);
			this.txtClinicName.Name = "txtClinicName";
			this.txtClinicName.ReadOnly = true;
			this.txtClinicName.Size = new global::System.Drawing.Size(221, 21);
			this.txtClinicName.TabIndex = 614;
			this.txtClinicName.TabStop = false;
			this.txtClinicName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNoiDKKCBBD.BackColor = global::System.Drawing.Color.White;
			this.txtNoiDKKCBBD.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNoiDKKCBBD.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiDKKCBBD.Location = new global::System.Drawing.Point(410, 29);
			this.txtNoiDKKCBBD.MaxLength = 3;
			this.txtNoiDKKCBBD.Name = "txtNoiDKKCBBD";
			this.txtNoiDKKCBBD.Size = new global::System.Drawing.Size(61, 26);
			this.txtNoiDKKCBBD.TabIndex = 8;
			this.txtNoiDKKCBBD.Text = "010";
			this.txtNoiDKKCBBD.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNoiDKKCBBD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNoiDongtrusoKCBBD.BackColor = global::System.Drawing.Color.White;
			this.txtNoiDongtrusoKCBBD.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNoiDongtrusoKCBBD.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiDongtrusoKCBBD.Location = new global::System.Drawing.Point(381, 29);
			this.txtNoiDongtrusoKCBBD.MaxLength = 2;
			this.txtNoiDongtrusoKCBBD.Name = "txtNoiDongtrusoKCBBD";
			this.txtNoiDongtrusoKCBBD.Size = new global::System.Drawing.Size(28, 26);
			this.txtNoiDongtrusoKCBBD.TabIndex = 7;
			this.txtNoiDongtrusoKCBBD.Text = "01";
			this.txtNoiDongtrusoKCBBD.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNoiDongtrusoKCBBD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtOthu6.BackColor = global::System.Drawing.Color.White;
			this.txtOthu6.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtOthu6.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOthu6.Location = new global::System.Drawing.Point(318, 29);
			this.txtOthu6.MaxLength = 5;
			this.txtOthu6.Name = "txtOthu6";
			this.txtOthu6.Size = new global::System.Drawing.Size(62, 26);
			this.txtOthu6.TabIndex = 6;
			this.txtOthu6.Text = "15262";
			this.txtOthu6.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOthu6.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtOthu5.BackColor = global::System.Drawing.Color.White;
			this.txtOthu5.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtOthu5.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOthu5.Location = new global::System.Drawing.Point(278, 29);
			this.txtOthu5.MaxLength = 3;
			this.txtOthu5.Name = "txtOthu5";
			this.txtOthu5.Size = new global::System.Drawing.Size(38, 26);
			this.txtOthu5.TabIndex = 5;
			this.txtOthu5.Text = "678";
			this.txtOthu5.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOthu5.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtOthu4.BackColor = global::System.Drawing.Color.White;
			this.txtOthu4.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtOthu4.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOthu4.Location = new global::System.Drawing.Point(239, 29);
			this.txtOthu4.MaxLength = 2;
			this.txtOthu4.Name = "txtOthu4";
			this.txtOthu4.Size = new global::System.Drawing.Size(38, 26);
			this.txtOthu4.TabIndex = 4;
			this.txtOthu4.Text = "98";
			this.txtOthu4.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOthu4.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNoiphattheBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtNoiphattheBHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNoiphattheBHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiphattheBHYT.Location = new global::System.Drawing.Point(209, 29);
			this.txtNoiphattheBHYT.MaxLength = 2;
			this.txtNoiphattheBHYT.Name = "txtNoiphattheBHYT";
			this.txtNoiphattheBHYT.Size = new global::System.Drawing.Size(28, 26);
			this.txtNoiphattheBHYT.TabIndex = 3;
			this.txtNoiphattheBHYT.Text = "01";
			this.txtNoiphattheBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNoiphattheBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaQuyenloi_BHYT.BackColor = global::System.Drawing.Color.White;
			this.txtMaQuyenloi_BHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaQuyenloi_BHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQuyenloi_BHYT.Location = new global::System.Drawing.Point(183, 29);
			this.txtMaQuyenloi_BHYT.MaxLength = 1;
			this.txtMaQuyenloi_BHYT.Name = "txtMaQuyenloi_BHYT";
			this.txtMaQuyenloi_BHYT.Size = new global::System.Drawing.Size(24, 26);
			this.txtMaQuyenloi_BHYT.TabIndex = 2;
			this.txtMaQuyenloi_BHYT.Text = "4";
			this.txtMaQuyenloi_BHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaQuyenloi_BHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label8.BackColor = global::System.Drawing.Color.Transparent;
			this.label8.Font = new global::System.Drawing.Font("Arial", 14f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(628, 31);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(12, 21);
			this.label8.TabIndex = 612;
			this.label8.Text = "/";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaDtuong_BHYT.BackColor = global::System.Drawing.Color.White;
			this.txtMaDtuong_BHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaDtuong_BHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT.Location = new global::System.Drawing.Point(123, 29);
			this.txtMaDtuong_BHYT.Name = "txtMaDtuong_BHYT";
			this.txtMaDtuong_BHYT.Size = new global::System.Drawing.Size(58, 26);
			this.txtMaDtuong_BHYT.TabIndex = 1;
			this.txtMaDtuong_BHYT.Text = "GD";
			this.txtMaDtuong_BHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaDtuong_BHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label13.BackColor = global::System.Drawing.Color.Transparent;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(36, 106);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(83, 21);
			this.label13.TabIndex = 541;
			this.label13.Text = "Mã khu vực:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkGiayBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkGiayBHYT.Location = new global::System.Drawing.Point(123, 131);
			this.chkGiayBHYT.Name = "chkGiayBHYT";
			this.chkGiayBHYT.Size = new global::System.Drawing.Size(118, 23);
			this.chkGiayBHYT.TabIndex = 539;
			this.chkGiayBHYT.TabStop = false;
			this.chkGiayBHYT.Text = "Có giấy BHYT?";
			this.chkGiayBHYT.ToolTipText = "Chọn mục này sẽ được BHYT chi trả 100%";
			this.chkGiayBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkGiayBHYT.CheckedChanged += new global::System.EventHandler(this.chkGiayBHYT_CheckedChanged);
			this.txtMaDtuong_BHYT2._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtMaDtuong_BHYT2._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT2._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMaDtuong_BHYT2.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMaDtuong_BHYT2.AutoCompleteList");
			this.txtMaDtuong_BHYT2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaDtuong_BHYT2.CaseSensitive = false;
			this.txtMaDtuong_BHYT2.CompareNoID = true;
			this.txtMaDtuong_BHYT2.DefaultCode = "-1";
			this.txtMaDtuong_BHYT2.DefaultID = "-1";
			this.txtMaDtuong_BHYT2.Drug_ID = null;
			this.txtMaDtuong_BHYT2.ExtraWidth = 250;
			this.txtMaDtuong_BHYT2.FillValueAfterSelect = true;
			this.txtMaDtuong_BHYT2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT2.Location = new global::System.Drawing.Point(708, 33);
			this.txtMaDtuong_BHYT2.MaxHeight = 289;
			this.txtMaDtuong_BHYT2.MinTypedCharacters = 2;
			this.txtMaDtuong_BHYT2.MyCode = "-1";
			this.txtMaDtuong_BHYT2.MyID = "-1";
			this.txtMaDtuong_BHYT2.MyText = "";
			this.txtMaDtuong_BHYT2.Name = "txtMaDtuong_BHYT2";
			this.txtMaDtuong_BHYT2.RaiseEvent = false;
			this.txtMaDtuong_BHYT2.RaiseEventEnter = false;
			this.txtMaDtuong_BHYT2.RaiseEventEnterWhenEmpty = false;
			this.txtMaDtuong_BHYT2.SelectedIndex = -1;
			this.txtMaDtuong_BHYT2.Size = new global::System.Drawing.Size(58, 21);
			this.txtMaDtuong_BHYT2.splitChar = '@';
			this.txtMaDtuong_BHYT2.splitCharIDAndCode = '#';
			this.txtMaDtuong_BHYT2.TabIndex = 2;
			this.txtMaDtuong_BHYT2.TakeCode = true;
			this.txtMaDtuong_BHYT2.txtMyCode = null;
			this.txtMaDtuong_BHYT2.txtMyCode_Edit = null;
			this.txtMaDtuong_BHYT2.txtMyID = null;
			this.txtMaDtuong_BHYT2.txtMyID_Edit = null;
			this.txtMaDtuong_BHYT2.txtMyName = null;
			this.txtMaDtuong_BHYT2.txtMyName_Edit = null;
			this.txtMaDtuong_BHYT2.txtNext = null;
			this.txtMaDtuong_BHYT2.Visible = false;
			this.txtDiachi_bhyt._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDiachi_bhyt._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi_bhyt.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDiachi_bhyt.AutoCompleteList");
			this.txtDiachi_bhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi_bhyt.CaseSensitive = false;
			this.txtDiachi_bhyt.Drug_ID = null;
			this.txtDiachi_bhyt.ExtraWidth = 0;
			this.txtDiachi_bhyt.FillValueAfterSelect = false;
			this.txtDiachi_bhyt.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi_bhyt.Location = new global::System.Drawing.Point(123, 83);
			this.txtDiachi_bhyt.MaxHeight = 289;
			this.txtDiachi_bhyt.MinTypedCharacters = 2;
			this.txtDiachi_bhyt.Name = "txtDiachi_bhyt";
			this.txtDiachi_bhyt.RaiseEvent = false;
			this.txtDiachi_bhyt.SelectedIndex = -1;
			this.txtDiachi_bhyt.Size = new global::System.Drawing.Size(348, 21);
			this.txtDiachi_bhyt.splitChar = '\0';
			this.txtDiachi_bhyt.splitCharIDAndCode = '\0';
			this.txtDiachi_bhyt.TabIndex = 11;
			this.txtDiachi_bhyt.txtMyCode = null;
			this.txtDiachi_bhyt.txtMyCode_Edit = null;
			this.txtDiachi_bhyt.txtMyID = null;
			this.txtDiachi_bhyt.txtMyID_Edit = null;
			this.txtDiachi_bhyt.txtMyName = null;
			this.txtDiachi_bhyt.txtMyName_Edit = null;
			this.txtDiachi_bhyt.txtNext = null;
			this.lblPtramdauthe.BackColor = global::System.Drawing.Color.Transparent;
			this.lblPtramdauthe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblPtramdauthe.Location = new global::System.Drawing.Point(774, 32);
			this.lblPtramdauthe.Name = "lblPtramdauthe";
			this.lblPtramdauthe.Size = new global::System.Drawing.Size(10, 21);
			this.lblPtramdauthe.TabIndex = 545;
			this.lblPtramdauthe.Text = "Mức hưởng:";
			this.lblPtramdauthe.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblPtramdauthe.Visible = false;
			this.cmdGetBV.Enabled = false;
			this.cmdGetBV.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGetBV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGetBV.Image");
			this.cmdGetBV.ImageSize = new global::System.Drawing.Size(18, 18);
			this.cmdGetBV.Location = new global::System.Drawing.Point(782, 226);
			this.cmdGetBV.Name = "cmdGetBV";
			this.cmdGetBV.Size = new global::System.Drawing.Size(21, 21);
			this.cmdGetBV.TabIndex = 540;
			this.cmdGetBV.TabStop = false;
			this.cmdGetBV.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.ctxBOD.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuBOD
			});
			this.ctxBOD.Name = "ctxBOD";
			this.ctxBOD.Size = new global::System.Drawing.Size(219, 26);
			this.mnuBOD.CheckOnClick = true;
			this.mnuBOD.Name = "mnuBOD";
			this.mnuBOD.Size = new global::System.Drawing.Size(218, 22);
			this.mnuBOD.Text = "Nhập ngày tháng năm sinh";
			this.txtEmail.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtEmail.Location = new global::System.Drawing.Point(576, 59);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new global::System.Drawing.Size(221, 21);
			this.txtEmail.TabIndex = 12;
			this.pnlMain.Controls.Add(this.pnlFill);
			this.pnlMain.Controls.Add(this.pnlRight);
			this.pnlMain.Controls.Add(this.pnlBottom);
			this.pnlMain.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlMain.Location = new global::System.Drawing.Point(0, 0);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new global::System.Drawing.Size(1006, 679);
			this.pnlMain.TabIndex = 595;
			this.pnlFill.Controls.Add(this.panel6);
			this.pnlFill.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlFill.Location = new global::System.Drawing.Point(821, 0);
			this.pnlFill.Name = "pnlFill";
			this.pnlFill.Size = new global::System.Drawing.Size(185, 624);
			this.pnlFill.TabIndex = 598;
			this.panel6.Controls.Add(this.splitContainer1);
			this.panel6.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel6.Location = new global::System.Drawing.Point(0, 0);
			this.panel6.Name = "panel6";
			this.panel6.Size = new global::System.Drawing.Size(185, 624);
			this.panel6.TabIndex = 0;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.grpChoKham);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Size = new global::System.Drawing.Size(185, 624);
			this.splitContainer1.SplitterDistance = 388;
			this.splitContainer1.TabIndex = 0;
			this.splitContainer1.TabStop = false;
			this.grpChoKham.Controls.Add(this.grdListKhoa);
			this.grpChoKham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpChoKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpChoKham.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.grpChoKham.Location = new global::System.Drawing.Point(0, 0);
			this.grpChoKham.Name = "grpChoKham";
			this.grpChoKham.Size = new global::System.Drawing.Size(185, 388);
			this.grpChoKham.TabIndex = 2;
			this.grpChoKham.Text = "Thông tin chờ khám";
			this.grpChoKham.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.grpChoKham.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdListKhoa.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdListKhoa.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdListKhoa.ColumnAutoResize = true;
			this.grdListKhoa.ControlStyle.ScrollBarColor = global::System.Drawing.Color.White;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListKhoa_DesignTimeLayout.LayoutString");
			this.grdListKhoa.DesignTimeLayout = gridEXLayout;
			this.grdListKhoa.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListKhoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdListKhoa.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdListKhoa.GroupByBoxVisible = false;
			this.grdListKhoa.Location = new global::System.Drawing.Point(0, 17);
			this.grdListKhoa.Name = "grdListKhoa";
			this.grdListKhoa.RecordNavigator = true;
			this.grdListKhoa.Size = new global::System.Drawing.Size(185, 368);
			this.grdListKhoa.TabIndex = 0;
			this.grdListKhoa.TabStop = false;
			this.grdListKhoa.TreeLineColor = global::System.Drawing.Color.White;
			this.grdListKhoa.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.uiGroupBox1.Controls.Add(this.grdLichSu);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(185, 232);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Lịch sử khám";
			this.uiGroupBox1.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdLichSu.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdLichSu.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdLichSu.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdLichSu_DesignTimeLayout.LayoutString");
			this.grdLichSu.DesignTimeLayout = gridEXLayout2;
			this.grdLichSu.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdLichSu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdLichSu.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdLichSu.GroupByBoxVisible = false;
			this.grdLichSu.Location = new global::System.Drawing.Point(0, 17);
			this.grdLichSu.Name = "grdLichSu";
			this.grdLichSu.RecordNavigator = true;
			this.grdLichSu.Size = new global::System.Drawing.Size(185, 212);
			this.grdLichSu.TabIndex = 0;
			this.grdLichSu.TabStop = false;
			this.grdLichSu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlRight.Controls.Add(this.uiGroupBox3);
			this.pnlRight.Controls.Add(this.panel2);
			this.pnlRight.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pnlRight.Location = new global::System.Drawing.Point(0, 0);
			this.pnlRight.Name = "pnlRight";
			this.pnlRight.Size = new global::System.Drawing.Size(821, 624);
			this.pnlRight.TabIndex = 597;
			this.uiGroupBox3.Controls.Add(this.grdRegExam);
			this.uiGroupBox3.Controls.Add(this.pnlnutchucnang);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox3.ImageSize = new global::System.Drawing.Size(24, 24);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 469);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(821, 155);
			this.uiGroupBox3.TabIndex = 601;
			this.uiGroupBox3.Text = "Danh sách dịch vụ khám chữa bệnh";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdRegExam.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdRegExam.AlternatingColors = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdRegExam_DesignTimeLayout.LayoutString");
			this.grdRegExam.DesignTimeLayout = gridEXLayout3;
			this.grdRegExam.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdRegExam.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdRegExam.GroupByBoxVisible = false;
			this.grdRegExam.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdRegExam.Location = new global::System.Drawing.Point(0, 17);
			this.grdRegExam.Name = "grdRegExam";
			this.grdRegExam.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdRegExam.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdRegExam.SelectedFormatStyle.BackColor = global::System.Drawing.Color.Azure;
			this.grdRegExam.SelectedFormatStyle.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.grdRegExam.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdRegExam.Size = new global::System.Drawing.Size(821, 102);
			this.grdRegExam.TabIndex = 595;
			this.grdRegExam.TabStop = false;
			this.grdRegExam.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdRegExam.TotalRowFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdRegExam.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdRegExam.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlnutchucnang.Controls.Add(this.panel3);
			this.pnlnutchucnang.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlnutchucnang.Location = new global::System.Drawing.Point(0, 119);
			this.pnlnutchucnang.Name = "pnlnutchucnang";
			this.pnlnutchucnang.Size = new global::System.Drawing.Size(821, 33);
			this.pnlnutchucnang.TabIndex = 594;
			this.panel3.Controls.Add(this.lblStatus);
			this.panel3.Controls.Add(this.cmdInPhieuKham);
			this.panel3.Controls.Add(this.cmdXoaKham);
			this.panel3.Controls.Add(this.cmdThanhToanKham);
			this.panel3.Controls.Add(this.pnlPrint);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(821, 33);
			this.panel3.TabIndex = 705;
			this.lblStatus.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStatus.ForeColor = global::System.Drawing.Color.Navy;
			this.lblStatus.Location = new global::System.Drawing.Point(211, 4);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new global::System.Drawing.Size(301, 24);
			this.lblStatus.TabIndex = 605;
			this.lblStatus.Text = "THÊM LẦN KHÁM";
			this.lblStatus.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdInPhieuKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuKham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuKham.Image");
			this.cmdInPhieuKham.Location = new global::System.Drawing.Point(619, 3);
			this.cmdInPhieuKham.Name = "cmdInPhieuKham";
			this.cmdInPhieuKham.Size = new global::System.Drawing.Size(98, 27);
			this.cmdInPhieuKham.TabIndex = 34;
			this.cmdInPhieuKham.TabStop = false;
			this.cmdInPhieuKham.Text = "In phiếu";
			this.cmdInPhieuKham.ToolTipText = "Nhấn vào đây để in phiếu khám chữa bệnh";
			this.cmdInPhieuKham.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdXoaKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdXoaKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoaKham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaKham.Image");
			this.cmdXoaKham.Location = new global::System.Drawing.Point(720, 3);
			this.cmdXoaKham.Name = "cmdXoaKham";
			this.cmdXoaKham.Size = new global::System.Drawing.Size(98, 27);
			this.cmdXoaKham.TabIndex = 35;
			this.cmdXoaKham.TabStop = false;
			this.cmdXoaKham.Text = "Xóa";
			this.cmdXoaKham.ToolTipText = "Nhấn vào đây để xóa phiếu khám";
			this.cmdXoaKham.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdThanhToanKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThanhToanKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThanhToanKham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThanhToanKham.Image");
			this.cmdThanhToanKham.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThanhToanKham.Location = new global::System.Drawing.Point(518, 3);
			this.cmdThanhToanKham.Name = "cmdThanhToanKham";
			this.cmdThanhToanKham.Size = new global::System.Drawing.Size(98, 27);
			this.cmdThanhToanKham.TabIndex = 33;
			this.cmdThanhToanKham.TabStop = false;
			this.cmdThanhToanKham.Tag = "TT";
			this.cmdThanhToanKham.Text = "Thanh toán";
			this.cmdThanhToanKham.ToolTipText = "Nhấn vào đây để thanh toán chi phí KCB đang chọn";
			this.cmdThanhToanKham.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.pnlPrint.Controls.Add(this.cmdInhoadon);
			this.pnlPrint.Controls.Add(this.cmdInBienlai);
			this.pnlPrint.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pnlPrint.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.pnlPrint.Location = new global::System.Drawing.Point(0, 0);
			this.pnlPrint.Name = "pnlPrint";
			this.pnlPrint.Size = new global::System.Drawing.Size(208, 33);
			this.pnlPrint.TabIndex = 0;
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.Location = new global::System.Drawing.Point(114, 3);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Size = new global::System.Drawing.Size(91, 27);
			this.cmdInhoadon.TabIndex = 37;
			this.cmdInhoadon.TabStop = false;
			this.cmdInhoadon.Text = "In hóa đơn";
			this.cmdInhoadon.ToolTipText = "Nhấn vào đây để in hóa đơn thanh toán";
			this.cmdInhoadon.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.Location = new global::System.Drawing.Point(11, 3);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Size = new global::System.Drawing.Size(97, 27);
			this.cmdInBienlai.TabIndex = 36;
			this.cmdInBienlai.TabStop = false;
			this.cmdInBienlai.Text = "In biên lai";
			this.cmdInBienlai.ToolTipText = "Nhấn vào đây để in phiếu thu (biên lai)";
			this.cmdInBienlai.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.panel2.Controls.Add(this.cmdGetBV);
			this.panel2.Controls.Add(this.txtSoBA);
			this.panel2.Controls.Add(this.txtSolankham);
			this.panel2.Controls.Add(this.txtMaLankham);
			this.panel2.Controls.Add(this.txtMaBN);
			this.panel2.Controls.Add(this.txtSoBATCQG);
			this.panel2.Controls.Add(this.lblsobenhan);
			this.panel2.Controls.Add(this.txtLoaikham);
			this.panel2.Controls.Add(this.tabControl1);
			this.panel2.Controls.Add(this.txtNoichuyenden);
			this.panel2.Controls.Add(this.cboDoituongKCB);
			this.panel2.Controls.Add(this.dtpInputDate);
			this.panel2.Controls.Add(this.panel1);
			this.panel2.Controls.Add(this.vbLine2);
			this.panel2.Controls.Add(this.vbLine1);
			this.panel2.Controls.Add(this.txtIDKieuKham);
			this.panel2.Controls.Add(this.txtIDPkham);
			this.panel2.Controls.Add(this.dtCreateDate);
			this.panel2.Controls.Add(this.pnlBHYT);
			this.panel2.Controls.Add(this.label14);
			this.panel2.Controls.Add(this.lblDoituongKCB);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.label19);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Controls.Add(this.txtdoituongmau);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(821, 469);
			this.panel2.TabIndex = 600;
			this.txtSoBA.BackColor = global::System.Drawing.Color.White;
			this.txtSoBA.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBA.Location = new global::System.Drawing.Point(582, 67);
			this.txtSoBA.Name = "txtSoBA";
			this.txtSoBA.Size = new global::System.Drawing.Size(89, 21);
			this.txtSoBA.TabIndex = 609;
			this.txtSoBA.TabStop = false;
			this.txtSoBA.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBA.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSolankham.BackColor = global::System.Drawing.Color.White;
			this.txtSolankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolankham.Location = new global::System.Drawing.Point(489, 69);
			this.txtSolankham.Name = "txtSolankham";
			this.txtSolankham.Size = new global::System.Drawing.Size(30, 21);
			this.txtSolankham.TabIndex = 608;
			this.txtSolankham.TabStop = false;
			this.txtSolankham.Text = "200";
			this.txtSolankham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSolankham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaLankham.BackColor = global::System.Drawing.Color.MintCream;
			this.txtMaLankham.Font = new global::System.Drawing.Font("Arial", 10.5f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLankham.ForeColor = global::System.Drawing.Color.Red;
			this.txtMaLankham.Location = new global::System.Drawing.Point(333, 68);
			this.txtMaLankham.MaxLength = 8;
			this.txtMaLankham.Name = "txtMaLankham";
			this.txtMaLankham.Size = new global::System.Drawing.Size(95, 24);
			this.txtMaLankham.TabIndex = 0;
			this.txtMaLankham.Text = "14000001";
			this.txtMaLankham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLankham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaBN.BackColor = global::System.Drawing.Color.White;
			this.txtMaBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBN.Location = new global::System.Drawing.Point(118, 69);
			this.txtMaBN.Name = "txtMaBN";
			this.txtMaBN.Size = new global::System.Drawing.Size(151, 21);
			this.txtMaBN.TabIndex = 607;
			this.txtMaBN.TabStop = false;
			this.txtMaBN.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaBN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoBATCQG.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoBATCQG.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBATCQG.ForeColor = global::System.Drawing.Color.Black;
			this.txtSoBATCQG.Location = new global::System.Drawing.Point(582, 67);
			this.txtSoBATCQG.MaxLength = 30;
			this.txtSoBATCQG.Name = "txtSoBATCQG";
			this.txtSoBATCQG.Size = new global::System.Drawing.Size(221, 21);
			this.txtSoBATCQG.TabIndex = 604;
			this.txtSoBATCQG.TabStop = false;
			this.txtSoBATCQG.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblsobenhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblsobenhan.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblsobenhan.Location = new global::System.Drawing.Point(513, 69);
			this.lblsobenhan.Name = "lblsobenhan";
			this.lblsobenhan.Size = new global::System.Drawing.Size(71, 21);
			this.lblsobenhan.TabIndex = 603;
			this.lblsobenhan.Text = "Số &B.A:";
			this.lblsobenhan.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaikham._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaikham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaikham.AddValues = false;
			this.txtLoaikham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaikham.AutoCompleteList");
			this.txtLoaikham.BackColor = global::System.Drawing.Color.White;
			this.txtLoaikham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaikham.CaseSensitive = false;
			this.txtLoaikham.CompareNoID = true;
			this.txtLoaikham.DefaultCode = "-1";
			this.txtLoaikham.DefaultID = "-1";
			this.txtLoaikham.Drug_ID = null;
			this.txtLoaikham.ExtraWidth = 0;
			this.txtLoaikham.FillValueAfterSelect = false;
			this.txtLoaikham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham.LOAI_DANHMUC = "KIEUKHAM";
			this.txtLoaikham.Location = new global::System.Drawing.Point(582, 96);
			this.txtLoaikham.MaxHeight = 289;
			this.txtLoaikham.MinTypedCharacters = 2;
			this.txtLoaikham.MyCode = "-1";
			this.txtLoaikham.MyID = "-1";
			this.txtLoaikham.Name = "txtLoaikham";
			this.txtLoaikham.RaiseEvent = false;
			this.txtLoaikham.RaiseEventEnter = false;
			this.txtLoaikham.RaiseEventEnterWhenEmpty = false;
			this.txtLoaikham.ReadOnly = true;
			this.txtLoaikham.SelectedIndex = -1;
			this.txtLoaikham.Size = new global::System.Drawing.Size(221, 21);
			this.txtLoaikham.splitChar = '@';
			this.txtLoaikham.splitCharIDAndCode = '#';
			this.txtLoaikham.TabIndex = 600;
			this.txtLoaikham.TabStop = false;
			this.txtLoaikham.TakeCode = false;
			this.txtLoaikham.txtMyCode = null;
			this.txtLoaikham.txtMyCode_Edit = null;
			this.txtLoaikham.txtMyID = null;
			this.txtLoaikham.txtMyID_Edit = null;
			this.txtLoaikham.txtMyName = null;
			this.txtLoaikham.txtMyName_Edit = null;
			this.txtLoaikham.txtNext = null;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(2, 282);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(814, 188);
			this.tabControl1.TabIndex = 1;
			this.tabControl1.TabStop = false;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.txtdiachichitiet);
			this.tabPage1.Controls.Add(this.txtNguoiLienhe);
			this.tabPage1.Controls.Add(this.txtSoDT);
			this.tabPage1.Controls.Add(this.txtCMT);
			this.tabPage1.Controls.Add(this.txtTEN_BN);
			this.tabPage1.Controls.Add(this.lblLoaituoi);
			this.tabPage1.Controls.Add(this.cmdThemmoiDiachinh);
			this.tabPage1.Controls.Add(this.txtXaphuong);
			this.tabPage1.Controls.Add(this.label16);
			this.tabPage1.Controls.Add(this.txtQuanhuyen);
			this.tabPage1.Controls.Add(this.label15);
			this.tabPage1.Controls.Add(this.txtTinhTp);
			this.tabPage1.Controls.Add(this.chkTpQH);
			this.tabPage1.Controls.Add(this.lblHoten);
			this.tabPage1.Controls.Add(this.label12);
			this.tabPage1.Controls.Add(this.txtTrieuChungBD);
			this.tabPage1.Controls.Add(this.label17);
			this.tabPage1.Controls.Add(this.txtDantoc);
			this.tabPage1.Controls.Add(this.txtNgheNghiep);
			this.tabPage1.Controls.Add(this.cboPatientSex);
			this.tabPage1.Controls.Add(this.label11);
			this.tabPage1.Controls.Add(this.txtTuoi);
			this.tabPage1.Controls.Add(this.lblTuoi);
			this.tabPage1.Controls.Add(this.txtDiachi);
			this.tabPage1.Controls.Add(this.label35);
			this.tabPage1.Controls.Add(this.dtpBOD);
			this.tabPage1.Controls.Add(this.lblNamsinh);
			this.tabPage1.Controls.Add(this.label6);
			this.tabPage1.Controls.Add(this.label9);
			this.tabPage1.Controls.Add(this.label21);
			this.tabPage1.Controls.Add(this.lblDiachiBN);
			this.tabPage1.Controls.Add(this.panel5);
			this.tabPage1.Controls.Add(this.label27);
			this.tabPage1.Controls.Add(this.label4);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(806, 160);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Thông tin chính của bệnh nhân(F1)";
			this.txtdiachichitiet.BackColor = global::System.Drawing.Color.White;
			this.txtdiachichitiet.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdiachichitiet.Location = new global::System.Drawing.Point(111, 87);
			this.txtdiachichitiet.Name = "txtdiachichitiet";
			this.txtdiachichitiet.Size = new global::System.Drawing.Size(348, 21);
			this.txtdiachichitiet.TabIndex = 20;
			this.txtdiachichitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNguoiLienhe.BackColor = global::System.Drawing.Color.White;
			this.txtNguoiLienhe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoiLienhe.Location = new global::System.Drawing.Point(576, 111);
			this.txtNguoiLienhe.Name = "txtNguoiLienhe";
			this.txtNguoiLienhe.Size = new global::System.Drawing.Size(221, 21);
			this.txtNguoiLienhe.TabIndex = 24;
			this.txtNguoiLienhe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoDT.BackColor = global::System.Drawing.Color.White;
			this.txtSoDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoDT.Location = new global::System.Drawing.Point(576, 87);
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.Size = new global::System.Drawing.Size(221, 21);
			this.txtSoDT.TabIndex = 22;
			this.txtSoDT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtCMT.BackColor = global::System.Drawing.Color.White;
			this.txtCMT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCMT.Location = new global::System.Drawing.Point(327, 37);
			this.txtCMT.Name = "txtCMT";
			this.txtCMT.Size = new global::System.Drawing.Size(132, 21);
			this.txtCMT.TabIndex = 17;
			this.txtCMT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtCMT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTEN_BN.BackColor = global::System.Drawing.Color.White;
			this.txtTEN_BN.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTEN_BN.Location = new global::System.Drawing.Point(112, 7);
			this.txtTEN_BN.Name = "txtTEN_BN";
			this.txtTEN_BN.Size = new global::System.Drawing.Size(347, 23);
			this.txtTEN_BN.TabIndex = 13;
			this.txtTEN_BN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblLoaituoi.AutoSize = true;
			this.lblLoaituoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoaituoi.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblLoaituoi.Location = new global::System.Drawing.Point(762, 13);
			this.lblLoaituoi.Name = "lblLoaituoi";
			this.lblLoaituoi.Size = new global::System.Drawing.Size(35, 15);
			this.lblLoaituoi.TabIndex = 611;
			this.lblLoaituoi.Text = "Tuần";
			this.txtXaphuong._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtXaphuong._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtXaphuong._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtXaphuong.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtXaphuong.AutoCompleteList");
			this.txtXaphuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtXaphuong.CaseSensitive = false;
			this.txtXaphuong.CompareNoID = true;
			this.txtXaphuong.DefaultCode = "-1";
			this.txtXaphuong.DefaultID = "-1";
			this.txtXaphuong.Drug_ID = null;
			this.txtXaphuong.ExtraWidth = 200;
			this.txtXaphuong.FillValueAfterSelect = false;
			this.txtXaphuong.Location = new global::System.Drawing.Point(592, 174);
			this.txtXaphuong.MaxHeight = 289;
			this.txtXaphuong.MinTypedCharacters = 2;
			this.txtXaphuong.MyCode = "-1";
			this.txtXaphuong.MyID = "-1";
			this.txtXaphuong.MyText = "";
			this.txtXaphuong.Name = "txtXaphuong";
			this.txtXaphuong.RaiseEvent = true;
			this.txtXaphuong.RaiseEventEnter = false;
			this.txtXaphuong.RaiseEventEnterWhenEmpty = false;
			this.txtXaphuong.SelectedIndex = -1;
			this.txtXaphuong.Size = new global::System.Drawing.Size(206, 21);
			this.txtXaphuong.splitChar = '@';
			this.txtXaphuong.splitCharIDAndCode = '#';
			this.txtXaphuong.TabIndex = 609;
			this.txtXaphuong.TabStop = false;
			this.txtXaphuong.TakeCode = false;
			this.txtXaphuong.txtMyCode = null;
			this.txtXaphuong.txtMyCode_Edit = null;
			this.txtXaphuong.txtMyID = null;
			this.txtXaphuong.txtMyID_Edit = null;
			this.txtXaphuong.txtMyName = null;
			this.txtXaphuong.txtMyName_Edit = null;
			this.txtXaphuong.txtNext = null;
			this.txtXaphuong.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label16.Location = new global::System.Drawing.Point(484, 175);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(96, 21);
			this.label16.TabIndex = 608;
			this.label16.Text = "Xã/phường:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Visible = false;
			this.txtQuanhuyen._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtQuanhuyen._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuanhuyen._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtQuanhuyen.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtQuanhuyen.AutoCompleteList");
			this.txtQuanhuyen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtQuanhuyen.CaseSensitive = false;
			this.txtQuanhuyen.CompareNoID = true;
			this.txtQuanhuyen.DefaultCode = "-1";
			this.txtQuanhuyen.DefaultID = "-1";
			this.txtQuanhuyen.Drug_ID = null;
			this.txtQuanhuyen.ExtraWidth = 200;
			this.txtQuanhuyen.FillValueAfterSelect = false;
			this.txtQuanhuyen.Location = new global::System.Drawing.Point(323, 174);
			this.txtQuanhuyen.MaxHeight = 289;
			this.txtQuanhuyen.MinTypedCharacters = 2;
			this.txtQuanhuyen.MyCode = "-1";
			this.txtQuanhuyen.MyID = "-1";
			this.txtQuanhuyen.MyText = "";
			this.txtQuanhuyen.Name = "txtQuanhuyen";
			this.txtQuanhuyen.RaiseEvent = true;
			this.txtQuanhuyen.RaiseEventEnter = false;
			this.txtQuanhuyen.RaiseEventEnterWhenEmpty = false;
			this.txtQuanhuyen.SelectedIndex = -1;
			this.txtQuanhuyen.Size = new global::System.Drawing.Size(137, 21);
			this.txtQuanhuyen.splitChar = '@';
			this.txtQuanhuyen.splitCharIDAndCode = '#';
			this.txtQuanhuyen.TabIndex = 607;
			this.txtQuanhuyen.TabStop = false;
			this.txtQuanhuyen.TakeCode = false;
			this.txtQuanhuyen.txtMyCode = null;
			this.txtQuanhuyen.txtMyCode_Edit = null;
			this.txtQuanhuyen.txtMyID = null;
			this.txtQuanhuyen.txtMyID_Edit = null;
			this.txtQuanhuyen.txtMyName = null;
			this.txtQuanhuyen.txtMyName_Edit = null;
			this.txtQuanhuyen.txtNext = null;
			this.txtQuanhuyen.Visible = false;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label15.Location = new global::System.Drawing.Point(241, 174);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(82, 21);
			this.label15.TabIndex = 606;
			this.label15.Text = "Quận/huyện:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Visible = false;
			this.txtTinhTp._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtTinhTp._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhTp._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTinhTp.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTinhTp.AutoCompleteList");
			this.txtTinhTp.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhTp.CaseSensitive = false;
			this.txtTinhTp.CompareNoID = true;
			this.txtTinhTp.DefaultCode = "-1";
			this.txtTinhTp.DefaultID = "-1";
			this.txtTinhTp.Drug_ID = null;
			this.txtTinhTp.ExtraWidth = 200;
			this.txtTinhTp.FillValueAfterSelect = false;
			this.txtTinhTp.Location = new global::System.Drawing.Point(109, 175);
			this.txtTinhTp.MaxHeight = 289;
			this.txtTinhTp.MinTypedCharacters = 2;
			this.txtTinhTp.MyCode = "-1";
			this.txtTinhTp.MyID = "-1";
			this.txtTinhTp.MyText = "";
			this.txtTinhTp.Name = "txtTinhTp";
			this.txtTinhTp.RaiseEvent = true;
			this.txtTinhTp.RaiseEventEnter = false;
			this.txtTinhTp.RaiseEventEnterWhenEmpty = false;
			this.txtTinhTp.SelectedIndex = -1;
			this.txtTinhTp.Size = new global::System.Drawing.Size(128, 21);
			this.txtTinhTp.splitChar = '@';
			this.txtTinhTp.splitCharIDAndCode = '#';
			this.txtTinhTp.TabIndex = 605;
			this.txtTinhTp.TabStop = false;
			this.txtTinhTp.TakeCode = false;
			this.txtTinhTp.txtMyCode = null;
			this.txtTinhTp.txtMyCode_Edit = null;
			this.txtTinhTp.txtMyID = null;
			this.txtTinhTp.txtMyID_Edit = null;
			this.txtTinhTp.txtMyName = null;
			this.txtTinhTp.txtMyName_Edit = null;
			this.txtTinhTp.txtNext = null;
			this.txtTinhTp.Visible = false;
			this.chkTpQH.AutoSize = true;
			this.chkTpQH.Location = new global::System.Drawing.Point(24, 176);
			this.chkTpQH.Name = "chkTpQH";
			this.chkTpQH.Size = new global::System.Drawing.Size(67, 19);
			this.chkTpQH.TabIndex = 604;
			this.chkTpQH.Text = "Tỉnh/Tp";
			this.chkTpQH.UseVisualStyleBackColor = true;
			this.chkTpQH.Visible = false;
			this.txtDantoc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDantoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDantoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDantoc.AddValues = true;
			this.txtDantoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDantoc.AutoCompleteList");
			this.txtDantoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDantoc.CaseSensitive = false;
			this.txtDantoc.CompareNoID = true;
			this.txtDantoc.DefaultCode = "-1";
			this.txtDantoc.DefaultID = "-1";
			this.txtDantoc.Drug_ID = null;
			this.txtDantoc.ExtraWidth = 0;
			this.txtDantoc.FillValueAfterSelect = false;
			this.txtDantoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDantoc.LOAI_DANHMUC = "DAN_TOC";
			this.txtDantoc.Location = new global::System.Drawing.Point(576, 62);
			this.txtDantoc.MaxHeight = 279;
			this.txtDantoc.MinTypedCharacters = 2;
			this.txtDantoc.MyCode = "-1";
			this.txtDantoc.MyID = "-1";
			this.txtDantoc.Name = "txtDantoc";
			this.txtDantoc.RaiseEvent = false;
			this.txtDantoc.RaiseEventEnter = false;
			this.txtDantoc.RaiseEventEnterWhenEmpty = false;
			this.txtDantoc.SelectedIndex = -1;
			this.txtDantoc.Size = new global::System.Drawing.Size(221, 21);
			this.txtDantoc.splitChar = '@';
			this.txtDantoc.splitCharIDAndCode = '#';
			this.txtDantoc.TabIndex = 20;
			this.txtDantoc.TakeCode = false;
			this.txtDantoc.txtMyCode = null;
			this.txtDantoc.txtMyCode_Edit = null;
			this.txtDantoc.txtMyID = null;
			this.txtDantoc.txtMyID_Edit = null;
			this.txtDantoc.txtMyName = null;
			this.txtDantoc.txtMyName_Edit = null;
			this.txtDantoc.txtNext = null;
			this.txtNgheNghiep._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNgheNghiep._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgheNghiep._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNgheNghiep.AddValues = true;
			this.txtNgheNghiep.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNgheNghiep.AutoCompleteList");
			this.txtNgheNghiep.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNgheNghiep.CaseSensitive = false;
			this.txtNgheNghiep.CompareNoID = true;
			this.txtNgheNghiep.DefaultCode = "-1";
			this.txtNgheNghiep.DefaultID = "-1";
			this.txtNgheNghiep.Drug_ID = null;
			this.txtNgheNghiep.ExtraWidth = 0;
			this.txtNgheNghiep.FillValueAfterSelect = false;
			this.txtNgheNghiep.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgheNghiep.LOAI_DANHMUC = "NGHE_NGHIEP";
			this.txtNgheNghiep.Location = new global::System.Drawing.Point(576, 37);
			this.txtNgheNghiep.MaxHeight = 279;
			this.txtNgheNghiep.MinTypedCharacters = 2;
			this.txtNgheNghiep.MyCode = "-1";
			this.txtNgheNghiep.MyID = "-1";
			this.txtNgheNghiep.Name = "txtNgheNghiep";
			this.txtNgheNghiep.RaiseEvent = false;
			this.txtNgheNghiep.RaiseEventEnter = false;
			this.txtNgheNghiep.RaiseEventEnterWhenEmpty = false;
			this.txtNgheNghiep.SelectedIndex = -1;
			this.txtNgheNghiep.Size = new global::System.Drawing.Size(221, 21);
			this.txtNgheNghiep.splitChar = '@';
			this.txtNgheNghiep.splitCharIDAndCode = '#';
			this.txtNgheNghiep.TabIndex = 18;
			this.txtNgheNghiep.TakeCode = false;
			this.txtNgheNghiep.txtMyCode = null;
			this.txtNgheNghiep.txtMyCode_Edit = null;
			this.txtNgheNghiep.txtMyID = null;
			this.txtNgheNghiep.txtMyID_Edit = null;
			this.txtNgheNghiep.txtMyName = null;
			this.txtNgheNghiep.txtMyName_Edit = null;
			this.txtNgheNghiep.txtNext = null;
			this.txtDiachi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDiachi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDiachi.AutoCompleteList");
			this.txtDiachi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.Drug_ID = null;
			this.txtDiachi.ExtraWidth = 0;
			this.txtDiachi.FillValueAfterSelect = false;
			this.txtDiachi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.Location = new global::System.Drawing.Point(111, 62);
			this.txtDiachi.MaxHeight = 289;
			this.txtDiachi.MinTypedCharacters = 2;
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.RaiseEvent = false;
			this.txtDiachi.SelectedIndex = -1;
			this.txtDiachi.Size = new global::System.Drawing.Size(348, 21);
			this.txtDiachi.splitChar = '\0';
			this.txtDiachi.splitCharIDAndCode = '\0';
			this.txtDiachi.TabIndex = 19;
			this.txtDiachi.txtMyCode = null;
			this.txtDiachi.txtMyCode_Edit = null;
			this.txtDiachi.txtMyID = null;
			this.txtDiachi.txtMyID_Edit = null;
			this.txtDiachi.txtMyName = null;
			this.txtDiachi.txtMyName_Edit = null;
			this.txtDiachi.txtNext = null;
			this.dtpBOD.ContextMenuStrip = this.ctxBOD;
			this.dtpBOD.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpBOD.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBOD.DropDownCalendar.Name = "";
			this.dtpBOD.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpBOD.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtpBOD.Location = new global::System.Drawing.Point(576, 8);
			this.dtpBOD.MinDate = new global::System.DateTime(1900, 1, 1, 0, 0, 0, 0);
			this.dtpBOD.Name = "dtpBOD";
			this.dtpBOD.ShowDropDown = false;
			this.dtpBOD.Size = new global::System.Drawing.Size(115, 21);
			this.dtpBOD.TabIndex = 14;
			this.dtpBOD.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpBOD.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.panel5.Controls.Add(this.pnlChonphongkham);
			this.panel5.Controls.Add(this.pnlChonKieukham);
			this.panel5.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel5.Location = new global::System.Drawing.Point(108, 130);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(695, 28);
			this.panel5.TabIndex = 600;
			this.panel5.TabStop = true;
			this.pnlChonphongkham.Controls.Add(this.txtExamtypeCode);
			this.pnlChonphongkham.Controls.Add(this.txtMyNameEdit);
			this.pnlChonphongkham.Controls.Add(this.cboKieuKham);
			this.pnlChonphongkham.Location = new global::System.Drawing.Point(0, 0);
			this.pnlChonphongkham.Name = "pnlChonphongkham";
			this.pnlChonphongkham.Size = new global::System.Drawing.Size(692, 28);
			this.pnlChonphongkham.TabIndex = 1;
			this.txtExamtypeCode._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtExamtypeCode._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtExamtypeCode._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtExamtypeCode.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtExamtypeCode.AutoCompleteList");
			this.txtExamtypeCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtExamtypeCode.CaseSensitive = false;
			this.txtExamtypeCode.CompareNoID = true;
			this.txtExamtypeCode.DefaultCode = "-1";
			this.txtExamtypeCode.DefaultID = "-1";
			this.txtExamtypeCode.Drug_ID = null;
			this.txtExamtypeCode.ExtraWidth = 400;
			this.txtExamtypeCode.FillValueAfterSelect = false;
			this.txtExamtypeCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtExamtypeCode.Location = new global::System.Drawing.Point(3, 4);
			this.txtExamtypeCode.MaxHeight = 289;
			this.txtExamtypeCode.MinTypedCharacters = 2;
			this.txtExamtypeCode.MyCode = "-1";
			this.txtExamtypeCode.MyID = "-1";
			this.txtExamtypeCode.MyText = "";
			this.txtExamtypeCode.Name = "txtExamtypeCode";
			this.txtExamtypeCode.RaiseEvent = true;
			this.txtExamtypeCode.RaiseEventEnter = false;
			this.txtExamtypeCode.RaiseEventEnterWhenEmpty = false;
			this.txtExamtypeCode.SelectedIndex = -1;
			this.txtExamtypeCode.Size = new global::System.Drawing.Size(70, 21);
			this.txtExamtypeCode.splitChar = '@';
			this.txtExamtypeCode.splitCharIDAndCode = '#';
			this.txtExamtypeCode.TabIndex = 25;
			this.txtExamtypeCode.TakeCode = true;
			this.txtExamtypeCode.txtMyCode = null;
			this.txtExamtypeCode.txtMyCode_Edit = null;
			this.txtExamtypeCode.txtMyID = null;
			this.txtExamtypeCode.txtMyID_Edit = null;
			this.txtExamtypeCode.txtMyName = null;
			this.txtExamtypeCode.txtMyName_Edit = this.txtMyNameEdit;
			this.txtExamtypeCode.txtNext = null;
			this.txtMyNameEdit.BackColor = global::System.Drawing.Color.White;
			this.txtMyNameEdit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMyNameEdit.Location = new global::System.Drawing.Point(691, 3);
			this.txtMyNameEdit.Name = "txtMyNameEdit";
			this.txtMyNameEdit.Size = new global::System.Drawing.Size(10, 23);
			this.txtMyNameEdit.TabIndex = 550;
			this.txtMyNameEdit.TabStop = false;
			this.txtMyNameEdit.Visible = false;
			this.cboKieuKham.AllowDrop = true;
			this.cboKieuKham.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("cboKieuKham_DesignTimeLayout.LayoutString");
			this.cboKieuKham.DesignTimeLayout = gridEXLayout4;
			this.cboKieuKham.DisplayMember = "_name";
			this.cboKieuKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKieuKham.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboKieuKham.Location = new global::System.Drawing.Point(79, 4);
			this.cboKieuKham.Name = "cboKieuKham";
			this.cboKieuKham.SelectedIndex = -1;
			this.cboKieuKham.SelectedItem = null;
			this.cboKieuKham.Size = new global::System.Drawing.Size(610, 21);
			this.cboKieuKham.TabIndex = 26;
			this.cboKieuKham.Text = "CHỌN DỊCH VỤ KCB";
			this.cboKieuKham.ValueMember = "ID";
			this.cboKieuKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cboKieuKham.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.cboKieuKham_KeyDown);
			this.pnlChonKieukham.Controls.Add(this.txtKieuKham);
			this.pnlChonKieukham.Controls.Add(this.txtPhongkham);
			this.pnlChonKieukham.Controls.Add(this.label23);
			this.pnlChonKieukham.Location = new global::System.Drawing.Point(0, 0);
			this.pnlChonKieukham.Name = "pnlChonKieukham";
			this.pnlChonKieukham.Size = new global::System.Drawing.Size(695, 28);
			this.pnlChonKieukham.TabIndex = 2;
			this.txtKieuKham._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKieuKham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuKham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKieuKham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKieuKham.AutoCompleteList");
			this.txtKieuKham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKieuKham.CaseSensitive = false;
			this.txtKieuKham.CompareNoID = true;
			this.txtKieuKham.DefaultCode = "-1";
			this.txtKieuKham.DefaultID = "-1";
			this.txtKieuKham.Drug_ID = null;
			this.txtKieuKham.ExtraWidth = 0;
			this.txtKieuKham.FillValueAfterSelect = false;
			this.txtKieuKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuKham.Location = new global::System.Drawing.Point(4, 5);
			this.txtKieuKham.MaxHeight = 289;
			this.txtKieuKham.MinTypedCharacters = 2;
			this.txtKieuKham.MyCode = "-1";
			this.txtKieuKham.MyID = "-1";
			this.txtKieuKham.MyText = "";
			this.txtKieuKham.Name = "txtKieuKham";
			this.txtKieuKham.RaiseEvent = true;
			this.txtKieuKham.RaiseEventEnter = true;
			this.txtKieuKham.RaiseEventEnterWhenEmpty = true;
			this.txtKieuKham.SelectedIndex = -1;
			this.txtKieuKham.Size = new global::System.Drawing.Size(347, 21);
			this.txtKieuKham.splitChar = '@';
			this.txtKieuKham.splitCharIDAndCode = '#';
			this.txtKieuKham.TabIndex = 23;
			this.txtKieuKham.TabStop = false;
			this.txtKieuKham.TakeCode = false;
			this.txtKieuKham.txtMyCode = null;
			this.txtKieuKham.txtMyCode_Edit = null;
			this.txtKieuKham.txtMyID = null;
			this.txtKieuKham.txtMyID_Edit = null;
			this.txtKieuKham.txtMyName = null;
			this.txtKieuKham.txtMyName_Edit = null;
			this.txtKieuKham.txtNext = null;
			this.txtPhongkham._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtPhongkham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhongkham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPhongkham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPhongkham.AutoCompleteList");
			this.txtPhongkham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhongkham.CaseSensitive = false;
			this.txtPhongkham.CompareNoID = true;
			this.txtPhongkham.DefaultCode = "-1";
			this.txtPhongkham.DefaultID = "-1";
			this.txtPhongkham.Drug_ID = null;
			this.txtPhongkham.ExtraWidth = 0;
			this.txtPhongkham.FillValueAfterSelect = false;
			this.txtPhongkham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhongkham.Location = new global::System.Drawing.Point(468, 5);
			this.txtPhongkham.MaxHeight = 289;
			this.txtPhongkham.MinTypedCharacters = 2;
			this.txtPhongkham.MyCode = "-1";
			this.txtPhongkham.MyID = "-1";
			this.txtPhongkham.MyText = "";
			this.txtPhongkham.Name = "txtPhongkham";
			this.txtPhongkham.RaiseEvent = true;
			this.txtPhongkham.RaiseEventEnter = true;
			this.txtPhongkham.RaiseEventEnterWhenEmpty = true;
			this.txtPhongkham.SelectedIndex = -1;
			this.txtPhongkham.Size = new global::System.Drawing.Size(221, 21);
			this.txtPhongkham.splitChar = '@';
			this.txtPhongkham.splitCharIDAndCode = '#';
			this.txtPhongkham.TabIndex = 24;
			this.txtPhongkham.TabStop = false;
			this.txtPhongkham.TakeCode = false;
			this.txtPhongkham.txtMyCode = null;
			this.txtPhongkham.txtMyCode_Edit = null;
			this.txtPhongkham.txtMyID = null;
			this.txtPhongkham.txtMyID_Edit = null;
			this.txtPhongkham.txtMyName = null;
			this.txtPhongkham.txtMyName_Edit = null;
			this.txtPhongkham.txtNext = null;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = global::System.Drawing.Color.Navy;
			this.label23.Location = new global::System.Drawing.Point(388, 4);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(81, 21);
			this.label23.TabIndex = 538;
			this.label23.Text = "Phòng khám:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label27.Location = new global::System.Drawing.Point(9, 86);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(103, 21);
			this.label27.TabIndex = 613;
			this.label27.Text = "Địa chỉ chi tiết:";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(480, 112);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(98, 21);
			this.label4.TabIndex = 593;
			this.label4.Text = "Người liên hệ:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabPage2.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage2.Controls.Add(this.label29);
			this.tabPage2.Controls.Add(this.txtmasothue);
			this.tabPage2.Controls.Add(this.label28);
			this.tabPage2.Controls.Add(this.txtcoquan);
			this.tabPage2.Controls.Add(this.chkLaysokham);
			this.tabPage2.Controls.Add(this.txtSoKcb);
			this.tabPage2.Controls.Add(this.txtLoaiBN);
			this.tabPage2.Controls.Add(this.label10);
			this.tabPage2.Controls.Add(this.txtNoigioithieu);
			this.tabPage2.Controls.Add(this.label7);
			this.tabPage2.Controls.Add(this.label22);
			this.tabPage2.Controls.Add(this.txtEmail);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(806, 160);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Thông tin thêm(F2)";
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.Location = new global::System.Drawing.Point(468, 86);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(102, 21);
			this.label29.TabIndex = 597;
			this.label29.Text = "Mã số thuế";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtmasothue.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmasothue.Location = new global::System.Drawing.Point(576, 86);
			this.txtmasothue.Name = "txtmasothue";
			this.txtmasothue.Size = new global::System.Drawing.Size(221, 21);
			this.txtmasothue.TabIndex = 596;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.Location = new global::System.Drawing.Point(8, 59);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(98, 21);
			this.label28.TabIndex = 595;
			this.label28.Text = "Cơ quan:";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkLaysokham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaysokham.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.chkLaysokham.Location = new global::System.Drawing.Point(32, 86);
			this.chkLaysokham.Name = "chkLaysokham";
			this.chkLaysokham.Size = new global::System.Drawing.Size(79, 23);
			this.chkLaysokham.TabIndex = 592;
			this.chkLaysokham.TabStop = false;
			this.chkLaysokham.Text = "Sổ khám?";
			this.chkLaysokham.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtSoKcb._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtSoKcb._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoKcb._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtSoKcb.AddValues = true;
			this.txtSoKcb.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtSoKcb.AutoCompleteList");
			this.txtSoKcb.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoKcb.CaseSensitive = false;
			this.txtSoKcb.CompareNoID = true;
			this.txtSoKcb.DefaultCode = "-1";
			this.txtSoKcb.DefaultID = "-1";
			this.txtSoKcb.Drug_ID = null;
			this.txtSoKcb.Enabled = false;
			this.txtSoKcb.ExtraWidth = 0;
			this.txtSoKcb.FillValueAfterSelect = false;
			this.txtSoKcb.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoKcb.LOAI_DANHMUC = "SO_KCB";
			this.txtSoKcb.Location = new global::System.Drawing.Point(111, 87);
			this.txtSoKcb.MaxHeight = 279;
			this.txtSoKcb.MinTypedCharacters = 2;
			this.txtSoKcb.MyCode = "-1";
			this.txtSoKcb.MyID = "-1";
			this.txtSoKcb.Name = "txtSoKcb";
			this.txtSoKcb.RaiseEvent = false;
			this.txtSoKcb.RaiseEventEnter = false;
			this.txtSoKcb.RaiseEventEnterWhenEmpty = false;
			this.txtSoKcb.SelectedIndex = -1;
			this.txtSoKcb.Size = new global::System.Drawing.Size(348, 21);
			this.txtSoKcb.splitChar = '@';
			this.txtSoKcb.splitCharIDAndCode = '#';
			this.txtSoKcb.TabIndex = 593;
			this.txtSoKcb.TabStop = false;
			this.txtSoKcb.TakeCode = false;
			this.txtSoKcb.txtMyCode = null;
			this.txtSoKcb.txtMyCode_Edit = null;
			this.txtSoKcb.txtMyID = null;
			this.txtSoKcb.txtMyID_Edit = null;
			this.txtSoKcb.txtMyName = null;
			this.txtSoKcb.txtMyName_Edit = null;
			this.txtSoKcb.txtNext = null;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(477, 33);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(95, 21);
			this.label10.TabIndex = 591;
			this.label10.Text = "Nơi giới thiệu:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNoigioithieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoigioithieu.Location = new global::System.Drawing.Point(576, 32);
			this.txtNoigioithieu.Name = "txtNoigioithieu";
			this.txtNoigioithieu.Size = new global::System.Drawing.Size(221, 21);
			this.txtNoigioithieu.TabIndex = 11;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(8, 32);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(98, 21);
			this.label7.TabIndex = 589;
			this.label7.Text = "Phân loại BN";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabPage3.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage3.Controls.Add(this.grdLichSuKCB);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(806, 160);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "Thông tin BHYT";
			this.grdLichSuKCB.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout5.LayoutString = componentResourceManager.GetString("grdLichSuKCB_DesignTimeLayout.LayoutString");
			this.grdLichSuKCB.DesignTimeLayout = gridEXLayout5;
			this.grdLichSuKCB.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdLichSuKCB.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdLichSuKCB.GroupByBoxVisible = false;
			this.grdLichSuKCB.Location = new global::System.Drawing.Point(3, 3);
			this.grdLichSuKCB.Name = "grdLichSuKCB";
			this.grdLichSuKCB.Size = new global::System.Drawing.Size(800, 154);
			this.grdLichSuKCB.TabIndex = 1;
			this.grdLichSuKCB.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtNoichuyenden._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNoichuyenden._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNoichuyenden.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNoichuyenden.AutoCompleteList");
			this.txtNoichuyenden.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoichuyenden.CaseSensitive = false;
			this.txtNoichuyenden.CompareNoID = true;
			this.txtNoichuyenden.DefaultCode = "-1";
			this.txtNoichuyenden.DefaultID = "-1";
			this.txtNoichuyenden.Drug_ID = null;
			this.txtNoichuyenden.Enabled = false;
			this.txtNoichuyenden.ExtraWidth = 0;
			this.txtNoichuyenden.FillValueAfterSelect = false;
			this.txtNoichuyenden.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden.Location = new global::System.Drawing.Point(582, 226);
			this.txtNoichuyenden.MaxHeight = 289;
			this.txtNoichuyenden.MinTypedCharacters = 2;
			this.txtNoichuyenden.MyCode = "-1";
			this.txtNoichuyenden.MyID = "-1";
			this.txtNoichuyenden.MyText = "";
			this.txtNoichuyenden.Name = "txtNoichuyenden";
			this.txtNoichuyenden.RaiseEvent = true;
			this.txtNoichuyenden.RaiseEventEnter = true;
			this.txtNoichuyenden.RaiseEventEnterWhenEmpty = true;
			this.txtNoichuyenden.SelectedIndex = -1;
			this.txtNoichuyenden.Size = new global::System.Drawing.Size(221, 21);
			this.txtNoichuyenden.splitChar = '@';
			this.txtNoichuyenden.splitCharIDAndCode = '#';
			this.txtNoichuyenden.TabIndex = 12;
			this.txtNoichuyenden.TabStop = false;
			this.txtNoichuyenden.TakeCode = false;
			this.txtNoichuyenden.txtMyCode = null;
			this.txtNoichuyenden.txtMyCode_Edit = null;
			this.txtNoichuyenden.txtMyID = null;
			this.txtNoichuyenden.txtMyID_Edit = null;
			this.txtNoichuyenden.txtMyName = null;
			this.txtNoichuyenden.txtMyName_Edit = null;
			this.txtNoichuyenden.txtNext = null;
			this.cboDoituongKCB.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nữ";
			uicomboBoxItem3.Value = 1;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Nam";
			uicomboBoxItem4.Value = 0;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Khác";
			uicomboBoxItem5.Value = 2;
			this.cboDoituongKCB.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem3,
				uicomboBoxItem4,
				uicomboBoxItem5
			});
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(333, 96);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(186, 21);
			this.cboDoituongKCB.TabIndex = 2;
			this.cboDoituongKCB.TabStop = false;
			this.cboDoituongKCB.Text = "Đối tượng KCB";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.dtpInputDate.CustomFormat = "dd/MM/yyyy";
			this.dtpInputDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpInputDate.Location = new global::System.Drawing.Point(630, 98);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.ShowUpDown = true;
			this.dtpInputDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtpInputDate.TabIndex = 1;
			this.dtpInputDate.TabStop = false;
			this.dtpInputDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpInputDate.Visible = false;
			this.panel1.Controls.Add(this.pThongTinQMS);
			this.panel1.Controls.Add(this.pnlTieuDe);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(821, 44);
			this.panel1.TabIndex = 599;
			this.pnlTieuDe.Controls.Add(this.label18);
			this.pnlTieuDe.Controls.Add(this.panel4);
			this.pnlTieuDe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlTieuDe.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTieuDe.Name = "pnlTieuDe";
			this.pnlTieuDe.Size = new global::System.Drawing.Size(821, 44);
			this.pnlTieuDe.TabIndex = 600;
			this.label18.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label18.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label18.Location = new global::System.Drawing.Point(73, 0);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(707, 44);
			this.label18.TabIndex = 386;
			this.label18.Text = "ĐĂNG KÝ THÔNG TIN KHÁM CHỮA BỆNH";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel4.BackgroundImage");
			this.panel4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(73, 44);
			this.panel4.TabIndex = 0;
			this.vbLine2._FontColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine2.Location = new global::System.Drawing.Point(8, 126);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(5, 4, 5, 4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(105, 22);
			this.vbLine2.TabIndex = 597;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Thông tin BHYT";
			this.vbLine1._FontColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine1.Location = new global::System.Drawing.Point(7, 44);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(798, 22);
			this.vbLine1.TabIndex = 596;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Thông tin đăng ký KCB";
			this.lblDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDoituongKCB.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblDoituongKCB.Location = new global::System.Drawing.Point(262, 98);
			this.lblDoituongKCB.Name = "lblDoituongKCB";
			this.lblDoituongKCB.Size = new global::System.Drawing.Size(72, 21);
			this.lblDoituongKCB.TabIndex = 402;
			this.lblDoituongKCB.Text = "Đối tượng:";
			this.lblDoituongKCB.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label19.Location = new global::System.Drawing.Point(522, 98);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(62, 21);
			this.label19.TabIndex = 601;
			this.label19.Text = "Loại BN:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtdoituongmau._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtdoituongmau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdoituongmau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtdoituongmau.AddValues = false;
			this.txtdoituongmau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtdoituongmau.AutoCompleteList");
			this.txtdoituongmau.BackColor = global::System.Drawing.Color.White;
			this.txtdoituongmau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtdoituongmau.CaseSensitive = false;
			this.txtdoituongmau.CompareNoID = true;
			this.txtdoituongmau.DefaultCode = "-1";
			this.txtdoituongmau.DefaultID = "-1";
			this.txtdoituongmau.Drug_ID = null;
			this.txtdoituongmau.ExtraWidth = 0;
			this.txtdoituongmau.FillValueAfterSelect = false;
			this.txtdoituongmau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdoituongmau.LOAI_DANHMUC = "NHOM_BENHNHAN";
			this.txtdoituongmau.Location = new global::System.Drawing.Point(583, 67);
			this.txtdoituongmau.MaxHeight = 289;
			this.txtdoituongmau.MinTypedCharacters = 2;
			this.txtdoituongmau.MyCode = "-1";
			this.txtdoituongmau.MyID = "-1";
			this.txtdoituongmau.Name = "txtdoituongmau";
			this.txtdoituongmau.RaiseEvent = false;
			this.txtdoituongmau.RaiseEventEnter = false;
			this.txtdoituongmau.RaiseEventEnterWhenEmpty = false;
			this.txtdoituongmau.SelectedIndex = -1;
			this.txtdoituongmau.Size = new global::System.Drawing.Size(221, 21);
			this.txtdoituongmau.splitChar = '@';
			this.txtdoituongmau.splitCharIDAndCode = '#';
			this.txtdoituongmau.TabIndex = 610;
			this.txtdoituongmau.TabStop = false;
			this.txtdoituongmau.TakeCode = false;
			this.txtdoituongmau.txtMyCode = null;
			this.txtdoituongmau.txtMyCode_Edit = null;
			this.txtdoituongmau.txtMyID = null;
			this.txtdoituongmau.txtMyID_Edit = null;
			this.txtdoituongmau.txtMyName = null;
			this.txtdoituongmau.txtMyName_Edit = null;
			this.txtdoituongmau.txtNext = null;
			this.txtdoituongmau.Visible = false;
			this.pnlBottom.Controls.Add(this.uiGroupBox2);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 624);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(1006, 55);
			this.pnlBottom.TabIndex = 596;
			this.errorProvider1.ContainerControl = this;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1006, 702);
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.uiStatusBar1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_KCB_DANGKY";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng ký khám chữa bệnh";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.pThongTinQMS.ResumeLayout(false);
			this.pThongTinQMS.PerformLayout();
			this.pnlBHYT.ResumeLayout(false);
			this.pnlBHYT.PerformLayout();
			this.ctxBOD.ResumeLayout(false);
			this.pnlMain.ResumeLayout(false);
			this.pnlFill.ResumeLayout(false);
			this.panel6.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpChoKham).EndInit();
			this.grpChoKham.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoa).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdLichSu).EndInit();
			this.pnlRight.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdRegExam).EndInit();
			this.pnlnutchucnang.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.pnlPrint.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.pnlChonphongkham.ResumeLayout(false);
			this.pnlChonphongkham.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).EndInit();
			this.pnlChonKieukham.ResumeLayout(false);
			this.pnlChonKieukham.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			this.tabPage3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdLichSuKCB).EndInit();
			this.panel1.ResumeLayout(false);
			this.pnlTieuDe.ResumeLayout(false);
			this.pnlBottom.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040027D7 RID: 10199
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040027D8 RID: 10200
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040027D9 RID: 10201
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040027DA RID: 10202
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040027DB RID: 10203
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040027DC RID: 10204
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040027DD RID: 10205
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040027DE RID: 10206
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x040027DF RID: 10207
		private global::System.Windows.Forms.Label lblHoten;

		// Token: 0x040027E0 RID: 10208
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTuoi;

		// Token: 0x040027E1 RID: 10209
		private global::System.Windows.Forms.Label lblTuoi;

		// Token: 0x040027E2 RID: 10210
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040027E3 RID: 10211
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040027E4 RID: 10212
		private global::Janus.Windows.EditControls.UIComboBox cboPatientSex;

		// Token: 0x040027E5 RID: 10213
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040027E6 RID: 10214
		private global::Janus.Windows.EditControls.UICheckBox chkCapCuu;

		// Token: 0x040027E7 RID: 10215
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040027E8 RID: 10216
		private global::System.Windows.Forms.Label lblPtram;

		// Token: 0x040027E9 RID: 10217
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040027EA RID: 10218
		private global::Janus.Windows.EditControls.UIButton cmdThemMoiBN;

		// Token: 0x040027EB RID: 10219
		private global::System.Windows.Forms.Label lblMatheBHYT;

		// Token: 0x040027EC RID: 10220
		private global::Janus.Windows.EditControls.UICheckBox chkTraiTuyen;

		// Token: 0x040027ED RID: 10221
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040027EE RID: 10222
		private global::System.Windows.Forms.Label label35;

		// Token: 0x040027EF RID: 10223
		private global::Janus.Windows.EditControls.UICheckBox chkChuyenVien;

		// Token: 0x040027F0 RID: 10224
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInsToDate;

		// Token: 0x040027F1 RID: 10225
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInsFromDate;

		// Token: 0x040027F2 RID: 10226
		private global::System.Windows.Forms.Label label39;

		// Token: 0x040027F3 RID: 10227
		private global::System.Windows.Forms.Label label40;

		// Token: 0x040027F4 RID: 10228
		private global::System.Windows.Forms.Label lblClinicName;

		// Token: 0x040027F5 RID: 10229
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040027F6 RID: 10230
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040027F7 RID: 10231
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040027F8 RID: 10232
		private global::System.Windows.Forms.Label lblNoiCapThe;

		// Token: 0x040027F9 RID: 10233
		private global::System.Windows.Forms.Label label24;

		// Token: 0x040027FA RID: 10234
		private global::System.Windows.Forms.Label lblNamsinh;

		// Token: 0x040027FB RID: 10235
		private global::System.Windows.Forms.Label lblDiachiBHYT;

		// Token: 0x040027FC RID: 10236
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040027FD RID: 10237
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDPkham;

		// Token: 0x040027FE RID: 10238
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDKieuKham;

		// Token: 0x040027FF RID: 10239
		private global::System.Windows.Forms.LinkLabel lnkThem;

		// Token: 0x04002800 RID: 10240
		private global::System.Windows.Forms.Panel pThongTinQMS;

		// Token: 0x04002801 RID: 10241
		private global::System.Windows.Forms.Button cmdGoiSoKham;

		// Token: 0x04002802 RID: 10242
		private global::System.Windows.Forms.Button cmdXoaSoKham;

		// Token: 0x04002803 RID: 10243
		private global::System.Windows.Forms.Button cmdStop;

		// Token: 0x04002804 RID: 10244
		private global::System.Windows.Forms.Button cmdStart;

		// Token: 0x04002805 RID: 10245
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002806 RID: 10246
		private global::Janus.Windows.EditControls.UICheckBox chkUuTien;

		// Token: 0x04002807 RID: 10247
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtDiachi;

		// Token: 0x04002808 RID: 10248
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtDiachi_bhyt;

		// Token: 0x04002809 RID: 10249
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400280A RID: 10250
		private global::System.Windows.Forms.Panel pnlBHYT;

		// Token: 0x0400280B RID: 10251
		private global::System.Windows.Forms.Label lblDiachiBN;

		// Token: 0x0400280C RID: 10252
		private global::System.Windows.Forms.TextBox txtEmail;

		// Token: 0x0400280D RID: 10253
		private global::System.Windows.Forms.Label lblQMS;

		// Token: 0x0400280E RID: 10254
		private global::System.Windows.Forms.Panel pnlMain;

		// Token: 0x0400280F RID: 10255
		private global::System.Windows.Forms.Panel pnlFill;

		// Token: 0x04002810 RID: 10256
		private global::System.Windows.Forms.Panel pnlRight;

		// Token: 0x04002811 RID: 10257
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x04002812 RID: 10258
		private global::System.Windows.Forms.Label lblDoituongKCB;

		// Token: 0x04002813 RID: 10259
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04002814 RID: 10260
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04002815 RID: 10261
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04002816 RID: 10262
		private global::Janus.Windows.GridEX.GridEX grdRegExam;

		// Token: 0x04002817 RID: 10263
		private global::System.Windows.Forms.Panel pnlnutchucnang;

		// Token: 0x04002818 RID: 10264
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002819 RID: 10265
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400281A RID: 10266
		private global::System.Windows.Forms.Panel pnlTieuDe;

		// Token: 0x0400281B RID: 10267
		private global::System.Windows.Forms.Label label18;

		// Token: 0x0400281C RID: 10268
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x0400281D RID: 10269
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x0400281E RID: 10270
		private global::Janus.Windows.EditControls.UIButton cmdQMSProperty;

		// Token: 0x0400281F RID: 10271
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x04002820 RID: 10272
		private global::System.Windows.Forms.CheckBox chkTudongthemmoi;

		// Token: 0x04002821 RID: 10273
		private global::System.Windows.Forms.Label lblThongbaouutien;

		// Token: 0x04002822 RID: 10274
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtMaDtuong_BHYT2;

		// Token: 0x04002823 RID: 10275
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04002824 RID: 10276
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04002825 RID: 10277
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuKham;

		// Token: 0x04002826 RID: 10278
		private global::Janus.Windows.EditControls.UIButton cmdXoaKham;

		// Token: 0x04002827 RID: 10279
		private global::Janus.Windows.EditControls.UIButton cmdThanhToanKham;

		// Token: 0x04002828 RID: 10280
		private global::System.Windows.Forms.FlowLayoutPanel pnlPrint;

		// Token: 0x04002829 RID: 10281
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x0400282A RID: 10282
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x0400282B RID: 10283
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTrieuChungBD;

		// Token: 0x0400282C RID: 10284
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDantoc;

		// Token: 0x0400282D RID: 10285
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNgheNghiep;

		// Token: 0x0400282E RID: 10286
		private global::Janus.Windows.EditControls.UIButton cmdGetBV;

		// Token: 0x0400282F RID: 10287
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNoichuyenden;

		// Token: 0x04002830 RID: 10288
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04002831 RID: 10289
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04002832 RID: 10290
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04002833 RID: 10291
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04002834 RID: 10292
		private global::System.Windows.Forms.TextBox txtNoigioithieu;

		// Token: 0x04002835 RID: 10293
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002836 RID: 10294
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoaiBN;

		// Token: 0x04002837 RID: 10295
		private global::System.Windows.Forms.Label lblStatus;

		// Token: 0x04002838 RID: 10296
		private global::Janus.Windows.EditControls.UICheckBox chkGiayBHYT;

		// Token: 0x04002839 RID: 10297
		private global::System.Windows.Forms.Label label13;

		// Token: 0x0400283A RID: 10298
		private global::System.Windows.Forms.Label lblTuyenBHYT;

		// Token: 0x0400283B RID: 10299
		private global::System.Windows.Forms.Label lblPtramdauthe;

		// Token: 0x0400283C RID: 10300
		private global::System.Windows.Forms.CheckBox chkTpQH;

		// Token: 0x0400283D RID: 10301
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtXaphuong;

		// Token: 0x0400283E RID: 10302
		private global::System.Windows.Forms.Label label16;

		// Token: 0x0400283F RID: 10303
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtQuanhuyen;

		// Token: 0x04002840 RID: 10304
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04002841 RID: 10305
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtTinhTp;

		// Token: 0x04002842 RID: 10306
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBOD;

		// Token: 0x04002843 RID: 10307
		private global::Janus.Windows.EditControls.UIButton cmdThemmoiDiachinh;

		// Token: 0x04002844 RID: 10308
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002845 RID: 10309
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtMaDTsinhsong;

		// Token: 0x04002846 RID: 10310
		private global::System.Windows.Forms.LinkLabel lnkRestoreIgnoreQMS;

		// Token: 0x04002847 RID: 10311
		private global::System.Windows.Forms.Button cmdRestore;

		// Token: 0x04002848 RID: 10312
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002849 RID: 10313
		private global::System.Windows.Forms.Label label19;

		// Token: 0x0400284A RID: 10314
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoaikham;

		// Token: 0x0400284B RID: 10315
		private global::System.Windows.Forms.ContextMenuStrip ctxBOD;

		// Token: 0x0400284C RID: 10316
		private global::System.Windows.Forms.ToolStripMenuItem mnuBOD;

		// Token: 0x0400284D RID: 10317
		private global::System.Windows.Forms.Label lblsobenhan;

		// Token: 0x0400284E RID: 10318
		private global::System.Windows.Forms.Label lblLoaituoi;

		// Token: 0x0400284F RID: 10319
		private global::System.Windows.Forms.Panel panel6;

		// Token: 0x04002850 RID: 10320
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04002851 RID: 10321
		private global::Janus.Windows.EditControls.UIGroupBox grpChoKham;

		// Token: 0x04002852 RID: 10322
		private global::Janus.Windows.GridEX.GridEX grdListKhoa;

		// Token: 0x04002853 RID: 10323
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002854 RID: 10324
		private global::Janus.Windows.GridEX.GridEX grdLichSu;

		// Token: 0x04002855 RID: 10325
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaBN;

		// Token: 0x04002856 RID: 10326
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaLankham;

		// Token: 0x04002857 RID: 10327
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSoBA;

		// Token: 0x04002858 RID: 10328
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSolankham;

		// Token: 0x04002859 RID: 10329
		public global::System.Windows.Forms.TextBox txtSoBATCQG;

		// Token: 0x0400285A RID: 10330
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTS;

		// Token: 0x0400285B RID: 10331
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSoQMS;

		// Token: 0x0400285C RID: 10332
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaDtuong_BHYT;

		// Token: 0x0400285D RID: 10333
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiDKKCBBD;

		// Token: 0x0400285E RID: 10334
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiDongtrusoKCBBD;

		// Token: 0x0400285F RID: 10335
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtOthu6;

		// Token: 0x04002860 RID: 10336
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtOthu5;

		// Token: 0x04002861 RID: 10337
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtOthu4;

		// Token: 0x04002862 RID: 10338
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiphattheBHYT;

		// Token: 0x04002863 RID: 10339
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaQuyenloi_BHYT;

		// Token: 0x04002864 RID: 10340
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002865 RID: 10341
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtQRCode;

		// Token: 0x04002866 RID: 10342
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNguoiLienhe;

		// Token: 0x04002867 RID: 10343
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtCMT;

		// Token: 0x04002868 RID: 10344
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTEN_BN;

		// Token: 0x04002869 RID: 10345
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtClinicName;

		// Token: 0x0400286A RID: 10346
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiCapThe;

		// Token: 0x0400286B RID: 10347
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSoDT;

		// Token: 0x0400286C RID: 10348
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtptramDauthe;

		// Token: 0x0400286D RID: 10349
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPtramBHYT;

		// Token: 0x0400286E RID: 10350
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x0400286F RID: 10351
		private global::System.Windows.Forms.Panel pnlChonphongkham;

		// Token: 0x04002870 RID: 10352
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtExamtypeCode;

		// Token: 0x04002871 RID: 10353
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMyNameEdit;

		// Token: 0x04002872 RID: 10354
		private global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboKieuKham;

		// Token: 0x04002873 RID: 10355
		private global::System.Windows.Forms.Panel pnlChonKieukham;

		// Token: 0x04002874 RID: 10356
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKieuKham;

		// Token: 0x04002875 RID: 10357
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04002876 RID: 10358
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtPhongkham;

		// Token: 0x04002877 RID: 10359
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtdiachichitiet;

		// Token: 0x04002878 RID: 10360
		private global::System.Windows.Forms.Label label27;

		// Token: 0x04002879 RID: 10361
		private global::Janus.Windows.EditControls.UICheckBox chkLaysokham;

		// Token: 0x0400287A RID: 10362
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtSoKcb;

		// Token: 0x0400287B RID: 10363
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaydu5nam;

		// Token: 0x0400287C RID: 10364
		private global::System.Windows.Forms.Label lbldu5nam;

		// Token: 0x0400287D RID: 10365
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x0400287E RID: 10366
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtchandoantuyenduoi;

		// Token: 0x0400287F RID: 10367
		private global::System.Windows.Forms.Label lblChandoantuyenduoi;

		// Token: 0x04002880 RID: 10368
		private global::System.Windows.Forms.LinkLabel cmdCheckCard;

		// Token: 0x04002881 RID: 10369
		private global::Janus.Windows.GridEX.GridEX grdLichSuKCB;

		// Token: 0x04002882 RID: 10370
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtcoquan;

		// Token: 0x04002883 RID: 10371
		private global::System.Windows.Forms.Label label29;

		// Token: 0x04002884 RID: 10372
		private global::System.Windows.Forms.TextBox txtmasothue;

		// Token: 0x04002885 RID: 10373
		private global::System.Windows.Forms.Label label28;

		// Token: 0x04002886 RID: 10374
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtdoituongmau;
	}
}
