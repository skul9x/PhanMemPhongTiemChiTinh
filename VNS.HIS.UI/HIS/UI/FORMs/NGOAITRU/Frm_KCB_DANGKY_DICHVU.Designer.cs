namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C5 RID: 197
	public partial class Frm_KCB_DANGKY_DICHVU : global::System.Windows.Forms.Form
	{
		// Token: 0x0600108F RID: 4239 RVA: 0x001FDFF4 File Offset: 0x001FC1F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x001FE02C File Offset: 0x001FC22C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.Frm_KCB_DANGKY_DICHVU));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.ctxBOD = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuBOD = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.pThongTinQMS = new global::System.Windows.Forms.Panel();
			this.cmdRestore = new global::System.Windows.Forms.Button();
			this.lnkRestoreIgnoreQMS = new global::System.Windows.Forms.LinkLabel();
			this.lblThongbaouutien = new global::System.Windows.Forms.Label();
			this.txtTS = new global::System.Windows.Forms.TextBox();
			this.txtSoQMS = new global::System.Windows.Forms.TextBox();
			this.lblQMS = new global::System.Windows.Forms.Label();
			this.chkUuTien = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdStart = new global::System.Windows.Forms.Button();
			this.cmdStop = new global::System.Windows.Forms.Button();
			this.cmdGoiSoKham = new global::System.Windows.Forms.Button();
			this.cmdXoaSoKham = new global::System.Windows.Forms.Button();
			this.label5 = new global::System.Windows.Forms.Label();
			this.pnlTieuDe = new global::System.Windows.Forms.Panel();
			this.label18 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer4 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer5 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtSoBATCQG = new global::System.Windows.Forms.TextBox();
			this.lblBATC = new global::System.Windows.Forms.Label();
			this.txtSoBA = new global::System.Windows.Forms.TextBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtLoaikham = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtSolankham = new global::System.Windows.Forms.TextBox();
			this.txtMaLankham = new global::System.Windows.Forms.TextBox();
			this.txtMaBN = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblDoituongKCB = new global::System.Windows.Forms.Label();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.dtpBOD = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtIDKieuKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtIDPkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtEmail = new global::System.Windows.Forms.TextBox();
			this.txtLoaiBN = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtNoigioithieu = new global::System.Windows.Forms.TextBox();
			this.lblLoaituoi = new global::System.Windows.Forms.Label();
			this.txtSoDT = new global::System.Windows.Forms.TextBox();
			this.txtNguoiLienhe = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.chkLaysokham = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtSoKcb = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.cmdThemmoiDiachinh = new global::Janus.Windows.EditControls.UIButton();
			this.lblHoten = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtTrieuChungBD = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtCMT = new global::System.Windows.Forms.TextBox();
			this.txtDantoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblDiachiBN = new global::System.Windows.Forms.Label();
			this.txtNgheNghiep = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.cboPatientSex = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtTEN_BN = new global::System.Windows.Forms.TextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.lblNamsinh = new global::System.Windows.Forms.Label();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.lblTuoi = new global::System.Windows.Forms.Label();
			this.txtDiachi = new global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
			this.label35 = new global::System.Windows.Forms.Label();
			this.panel5 = new global::System.Windows.Forms.Panel();
			this.pnlChonphongkham = new global::System.Windows.Forms.Panel();
			this.txtExamtypeCode = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtMyNameEdit = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboKieuKham = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.pnlChonKieukham = new global::System.Windows.Forms.Panel();
			this.txtKieuKham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtPhongkham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.splitContainer6 = new global::System.Windows.Forms.SplitContainer();
			this.grdRegExam = new global::Janus.Windows.GridEX.GridEX();
			this.pnlnutchucnang = new global::System.Windows.Forms.Panel();
			this.pnlPrint = new global::System.Windows.Forms.Panel();
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.cmdInPhieuKham = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXoaKham = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThanhToanKham = new global::Janus.Windows.EditControls.UIButton();
			this.grpChoKham = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdListKhoa = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkTudongthemmoi = new global::System.Windows.Forms.CheckBox();
			this.cmdThemMoiBN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdQMSProperty = new global::Janus.Windows.EditControls.UIButton();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.ctxBOD.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.pThongTinQMS.SuspendLayout();
			this.pnlTieuDe.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).BeginInit();
			this.splitContainer4.Panel1.SuspendLayout();
			this.splitContainer4.Panel2.SuspendLayout();
			this.splitContainer4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer5).BeginInit();
			this.splitContainer5.Panel1.SuspendLayout();
			this.splitContainer5.Panel2.SuspendLayout();
			this.splitContainer5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel5.SuspendLayout();
			this.pnlChonphongkham.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).BeginInit();
			this.pnlChonKieukham.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer6).BeginInit();
			this.splitContainer6.Panel1.SuspendLayout();
			this.splitContainer6.Panel2.SuspendLayout();
			this.splitContainer6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdRegExam).BeginInit();
			this.pnlnutchucnang.SuspendLayout();
			this.pnlPrint.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpChoKham).BeginInit();
			this.grpChoKham.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoa).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.ctxBOD.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuBOD
			});
			this.ctxBOD.Name = "ctxBOD";
			this.ctxBOD.Size = new global::System.Drawing.Size(219, 26);
			this.ctxBOD.Click += new global::System.EventHandler(this.ctxBOD_Click);
			this.mnuBOD.CheckOnClick = true;
			this.mnuBOD.Name = "mnuBOD";
			this.mnuBOD.Size = new global::System.Drawing.Size(218, 22);
			this.mnuBOD.Text = "Nhập ngày tháng năm sinh";
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 596);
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
			this.uiStatusBar1.Size = new global::System.Drawing.Size(924, 23);
			this.uiStatusBar1.TabIndex = 3;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.pThongTinQMS);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(924, 596);
			this.splitContainer1.SplitterDistance = 42;
			this.splitContainer1.TabIndex = 4;
			this.pThongTinQMS.Controls.Add(this.cmdRestore);
			this.pThongTinQMS.Controls.Add(this.lnkRestoreIgnoreQMS);
			this.pThongTinQMS.Controls.Add(this.lblThongbaouutien);
			this.pThongTinQMS.Controls.Add(this.txtTS);
			this.pThongTinQMS.Controls.Add(this.txtSoQMS);
			this.pThongTinQMS.Controls.Add(this.lblQMS);
			this.pThongTinQMS.Controls.Add(this.chkUuTien);
			this.pThongTinQMS.Controls.Add(this.cmdStart);
			this.pThongTinQMS.Controls.Add(this.cmdStop);
			this.pThongTinQMS.Controls.Add(this.cmdGoiSoKham);
			this.pThongTinQMS.Controls.Add(this.cmdXoaSoKham);
			this.pThongTinQMS.Controls.Add(this.label5);
			this.pThongTinQMS.Controls.Add(this.pnlTieuDe);
			this.pThongTinQMS.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pThongTinQMS.Location = new global::System.Drawing.Point(0, 0);
			this.pThongTinQMS.Name = "pThongTinQMS";
			this.pThongTinQMS.Size = new global::System.Drawing.Size(924, 42);
			this.pThongTinQMS.TabIndex = 201;
			this.cmdRestore.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdRestore.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdRestore.BackgroundImage");
			this.cmdRestore.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdRestore.Location = new global::System.Drawing.Point(759, 1);
			this.cmdRestore.Name = "cmdRestore";
			this.cmdRestore.Size = new global::System.Drawing.Size(40, 40);
			this.cmdRestore.TabIndex = 596;
			this.cmdRestore.TabStop = false;
			this.cmdRestore.UseVisualStyleBackColor = false;
			this.lnkRestoreIgnoreQMS.AutoSize = true;
			this.lnkRestoreIgnoreQMS.Enabled = false;
			this.lnkRestoreIgnoreQMS.Location = new global::System.Drawing.Point(537, 27);
			this.lnkRestoreIgnoreQMS.Name = "lnkRestoreIgnoreQMS";
			this.lnkRestoreIgnoreQMS.Size = new global::System.Drawing.Size(218, 14);
			this.lnkRestoreIgnoreQMS.TabIndex = 539;
			this.lnkRestoreIgnoreQMS.TabStop = true;
			this.lnkRestoreIgnoreQMS.Text = "Khôi phục số khám bị bỏ qua, bị hủy...";
			this.lnkRestoreIgnoreQMS.Visible = false;
			this.lblThongbaouutien.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lblThongbaouutien.Font = new global::System.Drawing.Font("Arial", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblThongbaouutien.ForeColor = global::System.Drawing.Color.Red;
			this.lblThongbaouutien.Location = new global::System.Drawing.Point(914, 0);
			this.lblThongbaouutien.Name = "lblThongbaouutien";
			this.lblThongbaouutien.Size = new global::System.Drawing.Size(10, 42);
			this.lblThongbaouutien.TabIndex = 595;
			this.lblThongbaouutien.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtTS.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTS.Font = new global::System.Drawing.Font("Arial", 20f, global::System.Drawing.FontStyle.Bold);
			this.txtTS.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.txtTS.Location = new global::System.Drawing.Point(252, 2);
			this.txtTS.MaxLength = 10;
			this.txtTS.Name = "txtTS";
			this.txtTS.ReadOnly = true;
			this.txtTS.Size = new global::System.Drawing.Size(112, 38);
			this.txtTS.TabIndex = 593;
			this.txtTS.TabStop = false;
			this.txtTS.Text = "00";
			this.txtTS.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSoQMS.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoQMS.Font = new global::System.Drawing.Font("Arial", 20f, global::System.Drawing.FontStyle.Bold);
			this.txtSoQMS.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.txtSoQMS.Location = new global::System.Drawing.Point(122, 2);
			this.txtSoQMS.MaxLength = 10;
			this.txtSoQMS.Name = "txtSoQMS";
			this.txtSoQMS.ReadOnly = true;
			this.txtSoQMS.Size = new global::System.Drawing.Size(112, 38);
			this.txtSoQMS.TabIndex = 592;
			this.txtSoQMS.TabStop = false;
			this.txtSoQMS.Text = "00";
			this.txtSoQMS.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblQMS.Font = new global::System.Drawing.Font("Tahoma", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblQMS.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.lblQMS.Location = new global::System.Drawing.Point(7, 3);
			this.lblQMS.Name = "lblQMS";
			this.lblQMS.Size = new global::System.Drawing.Size(115, 38);
			this.lblQMS.TabIndex = 594;
			this.lblQMS.Text = "THÔNG TIN HÀNG ĐỢI:";
			this.lblQMS.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.chkUuTien.Enabled = false;
			this.chkUuTien.Font = new global::System.Drawing.Font("Tahoma", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkUuTien.Location = new global::System.Drawing.Point(538, 3);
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
			this.cmdStart.Location = new global::System.Drawing.Point(450, 1);
			this.cmdStart.Name = "cmdStart";
			this.cmdStart.Size = new global::System.Drawing.Size(40, 40);
			this.cmdStart.TabIndex = 62;
			this.cmdStart.TabStop = false;
			this.cmdStart.UseVisualStyleBackColor = false;
			this.cmdStart.Click += new global::System.EventHandler(this.cmdStart_Click);
			this.cmdStop.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdStop.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdStop.BackgroundImage");
			this.cmdStop.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.cmdStop.Location = new global::System.Drawing.Point(408, 1);
			this.cmdStop.Name = "cmdStop";
			this.cmdStop.Size = new global::System.Drawing.Size(40, 40);
			this.cmdStop.TabIndex = 61;
			this.cmdStop.TabStop = false;
			this.cmdStop.UseVisualStyleBackColor = false;
			this.cmdStop.Click += new global::System.EventHandler(this.cmdStop_Click);
			this.cmdGoiSoKham.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdGoiSoKham.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGoiSoKham.BackgroundImage");
			this.cmdGoiSoKham.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdGoiSoKham.Location = new global::System.Drawing.Point(367, 1);
			this.cmdGoiSoKham.Name = "cmdGoiSoKham";
			this.cmdGoiSoKham.Size = new global::System.Drawing.Size(40, 40);
			this.cmdGoiSoKham.TabIndex = 60;
			this.cmdGoiSoKham.TabStop = false;
			this.cmdGoiSoKham.UseVisualStyleBackColor = false;
			this.cmdGoiSoKham.Click += new global::System.EventHandler(this.cmdGoiSoKham_Click);
			this.cmdXoaSoKham.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdXoaSoKham.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaSoKham.BackgroundImage");
			this.cmdXoaSoKham.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdXoaSoKham.Location = new global::System.Drawing.Point(491, 1);
			this.cmdXoaSoKham.Name = "cmdXoaSoKham";
			this.cmdXoaSoKham.Size = new global::System.Drawing.Size(40, 40);
			this.cmdXoaSoKham.TabIndex = 63;
			this.cmdXoaSoKham.TabStop = false;
			this.cmdXoaSoKham.UseVisualStyleBackColor = false;
			this.cmdXoaSoKham.Click += new global::System.EventHandler(this.cmdXoaSoKham_Click);
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label5.Location = new global::System.Drawing.Point(231, 4);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(23, 31);
			this.label5.TabIndex = 8;
			this.label5.Text = "/";
			this.pnlTieuDe.Controls.Add(this.label18);
			this.pnlTieuDe.Controls.Add(this.panel4);
			this.pnlTieuDe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlTieuDe.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTieuDe.Name = "pnlTieuDe";
			this.pnlTieuDe.Size = new global::System.Drawing.Size(924, 42);
			this.pnlTieuDe.TabIndex = 601;
			this.label18.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label18.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label18.Location = new global::System.Drawing.Point(73, 0);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(707, 42);
			this.label18.TabIndex = 386;
			this.label18.Text = "ĐĂNG KÝ THÔNG TIN KHÁM CHỮA BỆNH";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel4.BackgroundImage");
			this.panel4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(73, 42);
			this.panel4.TabIndex = 0;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.splitContainer3);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer2.Size = new global::System.Drawing.Size(924, 550);
			this.splitContainer2.SplitterDistance = 491;
			this.splitContainer2.TabIndex = 0;
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Panel1.Controls.Add(this.splitContainer4);
			this.splitContainer3.Panel2.Controls.Add(this.grpChoKham);
			this.splitContainer3.Size = new global::System.Drawing.Size(924, 491);
			this.splitContainer3.SplitterDistance = 762;
			this.splitContainer3.TabIndex = 0;
			this.splitContainer4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer4.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer4.IsSplitterFixed = true;
			this.splitContainer4.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer4.Name = "splitContainer4";
			this.splitContainer4.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer4.Panel1.Controls.Add(this.splitContainer5);
			this.splitContainer4.Panel2.Controls.Add(this.splitContainer6);
			this.splitContainer4.Size = new global::System.Drawing.Size(762, 491);
			this.splitContainer4.SplitterDistance = 313;
			this.splitContainer4.TabIndex = 0;
			this.splitContainer5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer5.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer5.Name = "splitContainer5";
			this.splitContainer5.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer5.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer5.Panel2.Controls.Add(this.uiTab1);
			this.splitContainer5.Size = new global::System.Drawing.Size(762, 313);
			this.splitContainer5.SplitterDistance = 70;
			this.splitContainer5.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.txtSoBATCQG);
			this.uiGroupBox1.Controls.Add(this.lblBATC);
			this.uiGroupBox1.Controls.Add(this.txtSoBA);
			this.uiGroupBox1.Controls.Add(this.label26);
			this.uiGroupBox1.Controls.Add(this.label19);
			this.uiGroupBox1.Controls.Add(this.txtLoaikham);
			this.uiGroupBox1.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox1.Controls.Add(this.dtpInputDate);
			this.uiGroupBox1.Controls.Add(this.label14);
			this.uiGroupBox1.Controls.Add(this.txtSolankham);
			this.uiGroupBox1.Controls.Add(this.txtMaLankham);
			this.uiGroupBox1.Controls.Add(this.txtMaBN);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.dtCreateDate);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.lblDoituongKCB);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(762, 70);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin đăng ký";
			this.txtSoBATCQG.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoBATCQG.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBATCQG.ForeColor = global::System.Drawing.Color.Black;
			this.txtSoBATCQG.Location = new global::System.Drawing.Point(689, 19);
			this.txtSoBATCQG.MaxLength = 8;
			this.txtSoBATCQG.Name = "txtSoBATCQG";
			this.txtSoBATCQG.Size = new global::System.Drawing.Size(65, 22);
			this.txtSoBATCQG.TabIndex = 621;
			this.txtSoBATCQG.TabStop = false;
			this.txtSoBATCQG.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSoBATCQG.Visible = false;
			this.lblBATC.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBATC.ForeColor = global::System.Drawing.Color.Firebrick;
			this.lblBATC.Location = new global::System.Drawing.Point(618, 19);
			this.lblBATC.Name = "lblBATC";
			this.lblBATC.Size = new global::System.Drawing.Size(71, 21);
			this.lblBATC.TabIndex = 622;
			this.lblBATC.Text = "Số B.A.T.C:";
			this.lblBATC.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblBATC.Visible = false;
			this.txtSoBA.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoBA.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBA.ForeColor = global::System.Drawing.Color.Black;
			this.txtSoBA.Location = new global::System.Drawing.Point(550, 19);
			this.txtSoBA.MaxLength = 15;
			this.txtSoBA.Name = "txtSoBA";
			this.txtSoBA.Size = new global::System.Drawing.Size(65, 22);
			this.txtSoBA.TabIndex = 619;
			this.txtSoBA.TabStop = false;
			this.txtSoBA.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSoBA.Click += new global::System.EventHandler(this.txtSoQMS_TextChanged);
			this.label26.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.ForeColor = global::System.Drawing.Color.Firebrick;
			this.label26.Location = new global::System.Drawing.Point(487, 19);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(56, 21);
			this.label26.TabIndex = 620;
			this.label26.Text = "Số B.A:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label19.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.Color.Firebrick;
			this.label19.Location = new global::System.Drawing.Point(491, 48);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(52, 21);
			this.label19.TabIndex = 618;
			this.label19.Text = "Loại BN";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaikham._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaikham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaikham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaikham.AutoCompleteList");
			this.txtLoaikham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaikham.CaseSensitive = false;
			this.txtLoaikham.CompareNoID = true;
			this.txtLoaikham.DefaultCode = "-1";
			this.txtLoaikham.DefaultID = "-1";
			this.txtLoaikham.Drug_ID = null;
			this.txtLoaikham.ExtraWidth = 0;
			this.txtLoaikham.FillValueAfterSelect = false;
			this.txtLoaikham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham.LOAI_DANHMUC = "KIEUKHAM";
			this.txtLoaikham.Location = new global::System.Drawing.Point(550, 46);
			this.txtLoaikham.MaxHeight = -1;
			this.txtLoaikham.MinTypedCharacters = 2;
			this.txtLoaikham.MyCode = "-1";
			this.txtLoaikham.MyID = "-1";
			this.txtLoaikham.Name = "txtLoaikham";
			this.txtLoaikham.RaiseEvent = false;
			this.txtLoaikham.RaiseEventEnter = false;
			this.txtLoaikham.RaiseEventEnterWhenEmpty = false;
			this.txtLoaikham.SelectedIndex = -1;
			this.txtLoaikham.Size = new global::System.Drawing.Size(204, 22);
			this.txtLoaikham.splitChar = '@';
			this.txtLoaikham.splitCharIDAndCode = '#';
			this.txtLoaikham.TabIndex = 617;
			this.txtLoaikham.TabStop = false;
			this.txtLoaikham.TakeCode = false;
			this.txtLoaikham.txtMyCode = null;
			this.txtLoaikham.txtMyCode_Edit = null;
			this.txtLoaikham.txtMyID = null;
			this.txtLoaikham.txtMyID_Edit = null;
			this.txtLoaikham.txtMyName = null;
			this.txtLoaikham.txtMyName_Edit = null;
			this.txtLoaikham.txtNext = null;
			this.cboDoituongKCB.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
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
			this.cboDoituongKCB.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(302, 46);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(182, 22);
			this.cboDoituongKCB.TabIndex = 610;
			this.cboDoituongKCB.TabStop = false;
			this.cboDoituongKCB.Text = "Đối tượng KCB";
			this.dtpInputDate.CustomFormat = "dd/MM/yyyy";
			this.dtpInputDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpInputDate.Location = new global::System.Drawing.Point(605, 47);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.ShowUpDown = true;
			this.dtpInputDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtpInputDate.TabIndex = 611;
			this.dtpInputDate.TabStop = false;
			this.dtpInputDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpInputDate.Visible = false;
			this.label14.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Firebrick;
			this.label14.Location = new global::System.Drawing.Point(389, 19);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(63, 21);
			this.label14.TabIndex = 616;
			this.label14.Text = "Lần khám:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSolankham.BackColor = global::System.Drawing.Color.White;
			this.txtSolankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSolankham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtSolankham.Location = new global::System.Drawing.Point(454, 19);
			this.txtSolankham.MaxLength = 8;
			this.txtSolankham.Name = "txtSolankham";
			this.txtSolankham.ReadOnly = true;
			this.txtSolankham.Size = new global::System.Drawing.Size(30, 22);
			this.txtSolankham.TabIndex = 609;
			this.txtSolankham.TabStop = false;
			this.txtSolankham.Text = "2";
			this.txtSolankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaLankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaLankham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaLankham.Location = new global::System.Drawing.Point(302, 19);
			this.txtMaLankham.MaxLength = 8;
			this.txtMaLankham.Name = "txtMaLankham";
			this.txtMaLankham.Size = new global::System.Drawing.Size(86, 22);
			this.txtMaLankham.TabIndex = 608;
			this.txtMaLankham.TabStop = false;
			this.txtMaLankham.Text = "14000001";
			this.txtMaLankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaLankham.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaLankham_KeyDown);
			this.txtMaBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBN.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBN.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaBN.Location = new global::System.Drawing.Point(117, 19);
			this.txtMaBN.MaxLength = 10;
			this.txtMaBN.Name = "txtMaBN";
			this.txtMaBN.Size = new global::System.Drawing.Size(112, 22);
			this.txtMaBN.TabIndex = 607;
			this.txtMaBN.TabStop = false;
			this.txtMaBN.Text = "123456";
			this.txtMaBN.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label3.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Firebrick;
			this.label3.Location = new global::System.Drawing.Point(17, 46);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(97, 21);
			this.label3.TabIndex = 614;
			this.label3.Text = "Ngày khám:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Firebrick;
			this.label1.Location = new global::System.Drawing.Point(20, 19);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(94, 21);
			this.label1.TabIndex = 606;
			this.label1.Text = "Mã bệnh nhân :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtCreateDate.Location = new global::System.Drawing.Point(117, 46);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(112, 22);
			this.dtCreateDate.TabIndex = 612;
			this.dtCreateDate.TabStop = false;
			this.dtCreateDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.label2.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Firebrick;
			this.label2.Location = new global::System.Drawing.Point(235, 19);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(69, 21);
			this.label2.TabIndex = 613;
			this.label2.Text = "Mã khám :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDoituongKCB.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDoituongKCB.ForeColor = global::System.Drawing.Color.Firebrick;
			this.lblDoituongKCB.Location = new global::System.Drawing.Point(235, 48);
			this.lblDoituongKCB.Name = "lblDoituongKCB";
			this.lblDoituongKCB.Size = new global::System.Drawing.Size(69, 21);
			this.lblDoituongKCB.TabIndex = 615;
			this.lblDoituongKCB.Text = "Đối tượng:";
			this.lblDoituongKCB.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Location = new global::System.Drawing.Point(0, 0);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(762, 239);
			this.uiTab1.TabIndex = 0;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1
			});
			this.uiTabPage1.Controls.Add(this.panel1);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 22);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(758, 214);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin chi tiết ";
			this.panel1.Controls.Add(this.dtpBOD);
			this.panel1.Controls.Add(this.txtIDKieuKham);
			this.panel1.Controls.Add(this.txtIDPkham);
			this.panel1.Controls.Add(this.label22);
			this.panel1.Controls.Add(this.txtEmail);
			this.panel1.Controls.Add(this.txtLoaiBN);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label10);
			this.panel1.Controls.Add(this.txtNoigioithieu);
			this.panel1.Controls.Add(this.lblLoaituoi);
			this.panel1.Controls.Add(this.txtSoDT);
			this.panel1.Controls.Add(this.txtNguoiLienhe);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.chkLaysokham);
			this.panel1.Controls.Add(this.txtSoKcb);
			this.panel1.Controls.Add(this.cmdThemmoiDiachinh);
			this.panel1.Controls.Add(this.lblHoten);
			this.panel1.Controls.Add(this.label12);
			this.panel1.Controls.Add(this.txtTrieuChungBD);
			this.panel1.Controls.Add(this.label17);
			this.panel1.Controls.Add(this.txtCMT);
			this.panel1.Controls.Add(this.txtDantoc);
			this.panel1.Controls.Add(this.lblDiachiBN);
			this.panel1.Controls.Add(this.txtNgheNghiep);
			this.panel1.Controls.Add(this.cboPatientSex);
			this.panel1.Controls.Add(this.txtTEN_BN);
			this.panel1.Controls.Add(this.label11);
			this.panel1.Controls.Add(this.lblNamsinh);
			this.panel1.Controls.Add(this.txtTuoi);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label21);
			this.panel1.Controls.Add(this.lblTuoi);
			this.panel1.Controls.Add(this.txtDiachi);
			this.panel1.Controls.Add(this.label35);
			this.panel1.Controls.Add(this.panel5);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(758, 214);
			this.panel1.TabIndex = 0;
			this.dtpBOD.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpBOD.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBOD.DropDownCalendar.Name = "";
			this.dtpBOD.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBOD.Location = new global::System.Drawing.Point(534, 9);
			this.dtpBOD.MinDate = new global::System.DateTime(1900, 1, 1, 0, 0, 0, 0);
			this.dtpBOD.Name = "dtpBOD";
			this.dtpBOD.ShowDropDown = false;
			this.dtpBOD.Size = new global::System.Drawing.Size(115, 22);
			this.dtpBOD.TabIndex = 614;
			this.dtpBOD.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpBOD.TextChanged += new global::System.EventHandler(this.dtpBOD_TextChanged);
			this.txtIDKieuKham.BackColor = global::System.Drawing.Color.White;
			this.txtIDKieuKham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDKieuKham.Location = new global::System.Drawing.Point(1, 191);
			this.txtIDKieuKham.Name = "txtIDKieuKham";
			this.txtIDKieuKham.Size = new global::System.Drawing.Size(12, 23);
			this.txtIDKieuKham.TabIndex = 646;
			this.txtIDKieuKham.TabStop = false;
			this.txtIDKieuKham.Visible = false;
			this.txtIDPkham.BackColor = global::System.Drawing.Color.White;
			this.txtIDPkham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPkham.Location = new global::System.Drawing.Point(19, 191);
			this.txtIDPkham.Name = "txtIDPkham";
			this.txtIDPkham.Size = new global::System.Drawing.Size(10, 23);
			this.txtIDPkham.TabIndex = 647;
			this.txtIDPkham.TabStop = false;
			this.txtIDPkham.Visible = false;
			this.label22.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(54, 133);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(56, 21);
			this.label22.TabIndex = 645;
			this.label22.Text = "Email:";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtEmail.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtEmail.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtEmail.Location = new global::System.Drawing.Point(115, 133);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new global::System.Drawing.Size(333, 22);
			this.txtEmail.TabIndex = 644;
			this.txtLoaiBN._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaiBN._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiBN._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaiBN.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaiBN.AutoCompleteList");
			this.txtLoaiBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaiBN.CaseSensitive = false;
			this.txtLoaiBN.CompareNoID = true;
			this.txtLoaiBN.DefaultCode = "-1";
			this.txtLoaiBN.DefaultID = "-1";
			this.txtLoaiBN.Drug_ID = null;
			this.txtLoaiBN.ExtraWidth = 0;
			this.txtLoaiBN.FillValueAfterSelect = false;
			this.txtLoaiBN.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiBN.LOAI_DANHMUC = "NHOM_BENHNHAN";
			this.txtLoaiBN.Location = new global::System.Drawing.Point(534, 108);
			this.txtLoaiBN.MaxHeight = -1;
			this.txtLoaiBN.MinTypedCharacters = 2;
			this.txtLoaiBN.MyCode = "-1";
			this.txtLoaiBN.MyID = "-1";
			this.txtLoaiBN.Name = "txtLoaiBN";
			this.txtLoaiBN.RaiseEvent = false;
			this.txtLoaiBN.RaiseEventEnter = false;
			this.txtLoaiBN.RaiseEventEnterWhenEmpty = false;
			this.txtLoaiBN.SelectedIndex = -1;
			this.txtLoaiBN.Size = new global::System.Drawing.Size(222, 22);
			this.txtLoaiBN.splitChar = '@';
			this.txtLoaiBN.splitCharIDAndCode = '#';
			this.txtLoaiBN.TabIndex = 642;
			this.txtLoaiBN.TakeCode = false;
			this.txtLoaiBN.txtMyCode = null;
			this.txtLoaiBN.txtMyCode_Edit = null;
			this.txtLoaiBN.txtMyID = null;
			this.txtLoaiBN.txtMyID_Edit = null;
			this.txtLoaiBN.txtMyName = null;
			this.txtLoaiBN.txtMyName_Edit = null;
			this.txtLoaiBN.txtNext = null;
			this.label7.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(453, 108);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(79, 21);
			this.label7.TabIndex = 643;
			this.label7.Text = "Phân loại:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(15, 107);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(95, 21);
			this.label10.TabIndex = 641;
			this.label10.Text = "Nơi giới thiệu:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNoigioithieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoigioithieu.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoigioithieu.Location = new global::System.Drawing.Point(115, 107);
			this.txtNoigioithieu.Name = "txtNoigioithieu";
			this.txtNoigioithieu.Size = new global::System.Drawing.Size(333, 22);
			this.txtNoigioithieu.TabIndex = 640;
			this.lblLoaituoi.AutoSize = true;
			this.lblLoaituoi.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoaituoi.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblLoaituoi.Location = new global::System.Drawing.Point(717, 13);
			this.lblLoaituoi.Name = "lblLoaituoi";
			this.lblLoaituoi.Size = new global::System.Drawing.Size(35, 14);
			this.lblLoaituoi.TabIndex = 639;
			this.lblLoaituoi.Text = "Tuần";
			this.txtSoDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoDT.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoDT.Location = new global::System.Drawing.Point(534, 133);
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.Size = new global::System.Drawing.Size(222, 22);
			this.txtSoDT.TabIndex = 622;
			this.txtNguoiLienhe.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoiLienhe.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoiLienhe.Location = new global::System.Drawing.Point(534, 159);
			this.txtNguoiLienhe.Name = "txtNguoiLienhe";
			this.txtNguoiLienhe.Size = new global::System.Drawing.Size(222, 22);
			this.txtNguoiLienhe.TabIndex = 623;
			this.label4.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(449, 158);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(83, 21);
			this.label4.TabIndex = 636;
			this.label4.Text = "Người liên hệ:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkLaysokham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaysokham.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaysokham.Location = new global::System.Drawing.Point(11, 158);
			this.chkLaysokham.Name = "chkLaysokham";
			this.chkLaysokham.Size = new global::System.Drawing.Size(103, 23);
			this.chkLaysokham.TabIndex = 625;
			this.chkLaysokham.Text = "Lấy sổ khám?";
			this.txtSoKcb._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtSoKcb._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoKcb._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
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
			this.txtSoKcb.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoKcb.LOAI_DANHMUC = "SO_KCB";
			this.txtSoKcb.Location = new global::System.Drawing.Point(115, 159);
			this.txtSoKcb.MaxHeight = -1;
			this.txtSoKcb.MinTypedCharacters = 2;
			this.txtSoKcb.MyCode = "-1";
			this.txtSoKcb.MyID = "-1";
			this.txtSoKcb.Name = "txtSoKcb";
			this.txtSoKcb.RaiseEvent = false;
			this.txtSoKcb.RaiseEventEnter = false;
			this.txtSoKcb.RaiseEventEnterWhenEmpty = false;
			this.txtSoKcb.SelectedIndex = -1;
			this.txtSoKcb.Size = new global::System.Drawing.Size(333, 22);
			this.txtSoKcb.splitChar = '@';
			this.txtSoKcb.splitCharIDAndCode = '#';
			this.txtSoKcb.TabIndex = 624;
			this.txtSoKcb.TakeCode = false;
			this.txtSoKcb.txtMyCode = null;
			this.txtSoKcb.txtMyCode_Edit = null;
			this.txtSoKcb.txtMyID = null;
			this.txtSoKcb.txtMyID_Edit = null;
			this.txtSoKcb.txtMyName = null;
			this.txtSoKcb.txtMyName_Edit = null;
			this.txtSoKcb.txtNext = null;
			this.cmdThemmoiDiachinh.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemmoiDiachinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemmoiDiachinh.Image");
			this.cmdThemmoiDiachinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThemmoiDiachinh.Location = new global::System.Drawing.Point(448, 55);
			this.cmdThemmoiDiachinh.Name = "cmdThemmoiDiachinh";
			this.cmdThemmoiDiachinh.Size = new global::System.Drawing.Size(25, 25);
			this.cmdThemmoiDiachinh.TabIndex = 638;
			this.cmdThemmoiDiachinh.TabStop = false;
			this.cmdThemmoiDiachinh.Click += new global::System.EventHandler(this.cmdThemmoiDiachinh_Click);
			this.lblHoten.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblHoten.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblHoten.Location = new global::System.Drawing.Point(39, 7);
			this.lblHoten.Name = "lblHoten";
			this.lblHoten.Size = new global::System.Drawing.Size(74, 21);
			this.lblHoten.TabIndex = 626;
			this.lblHoten.Text = "Họ và tên:";
			this.lblHoten.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(245, 37);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(82, 15);
			this.label12.TabIndex = 629;
			this.label12.Text = "Số CMT:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTrieuChungBD._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtTrieuChungBD._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrieuChungBD._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTrieuChungBD.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTrieuChungBD.AutoCompleteList");
			this.txtTrieuChungBD.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTrieuChungBD.CaseSensitive = false;
			this.txtTrieuChungBD.CompareNoID = true;
			this.txtTrieuChungBD.DefaultCode = "-1";
			this.txtTrieuChungBD.DefaultID = "-1";
			this.txtTrieuChungBD.Drug_ID = null;
			this.txtTrieuChungBD.ExtraWidth = 0;
			this.txtTrieuChungBD.FillValueAfterSelect = false;
			this.txtTrieuChungBD.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrieuChungBD.LOAI_DANHMUC = "TRIEU_CHUNG";
			this.txtTrieuChungBD.Location = new global::System.Drawing.Point(115, 82);
			this.txtTrieuChungBD.MaxHeight = -1;
			this.txtTrieuChungBD.MinTypedCharacters = 2;
			this.txtTrieuChungBD.MyCode = "-1";
			this.txtTrieuChungBD.MyID = "-1";
			this.txtTrieuChungBD.Name = "txtTrieuChungBD";
			this.txtTrieuChungBD.RaiseEvent = false;
			this.txtTrieuChungBD.RaiseEventEnter = false;
			this.txtTrieuChungBD.RaiseEventEnterWhenEmpty = false;
			this.txtTrieuChungBD.SelectedIndex = -1;
			this.txtTrieuChungBD.Size = new global::System.Drawing.Size(332, 22);
			this.txtTrieuChungBD.splitChar = '@';
			this.txtTrieuChungBD.splitCharIDAndCode = '#';
			this.txtTrieuChungBD.TabIndex = 621;
			this.txtTrieuChungBD.TakeCode = false;
			this.txtTrieuChungBD.txtMyCode = null;
			this.txtTrieuChungBD.txtMyCode_Edit = null;
			this.txtTrieuChungBD.txtMyID = null;
			this.txtTrieuChungBD.txtMyID_Edit = null;
			this.txtTrieuChungBD.txtMyName = null;
			this.txtTrieuChungBD.txtMyName_Edit = null;
			this.txtTrieuChungBD.txtNext = null;
			this.label17.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label17.Location = new global::System.Drawing.Point(5, 82);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(108, 21);
			this.label17.TabIndex = 630;
			this.label17.Text = "Triệu chứng BĐ:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCMT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCMT.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCMT.Location = new global::System.Drawing.Point(327, 33);
			this.txtCMT.MaxLength = 30;
			this.txtCMT.Name = "txtCMT";
			this.txtCMT.Size = new global::System.Drawing.Size(121, 22);
			this.txtCMT.TabIndex = 617;
			this.txtDantoc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDantoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDantoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDantoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDantoc.AutoCompleteList");
			this.txtDantoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDantoc.CaseSensitive = false;
			this.txtDantoc.CompareNoID = true;
			this.txtDantoc.DefaultCode = "-1";
			this.txtDantoc.DefaultID = "-1";
			this.txtDantoc.Drug_ID = null;
			this.txtDantoc.ExtraWidth = 0;
			this.txtDantoc.FillValueAfterSelect = false;
			this.txtDantoc.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDantoc.LOAI_DANHMUC = "DAN_TOC";
			this.txtDantoc.Location = new global::System.Drawing.Point(534, 57);
			this.txtDantoc.MaxHeight = -1;
			this.txtDantoc.MinTypedCharacters = 2;
			this.txtDantoc.MyCode = "-1";
			this.txtDantoc.MyID = "-1";
			this.txtDantoc.Name = "txtDantoc";
			this.txtDantoc.RaiseEvent = false;
			this.txtDantoc.RaiseEventEnter = false;
			this.txtDantoc.RaiseEventEnterWhenEmpty = false;
			this.txtDantoc.SelectedIndex = -1;
			this.txtDantoc.Size = new global::System.Drawing.Size(221, 22);
			this.txtDantoc.splitChar = '@';
			this.txtDantoc.splitCharIDAndCode = '#';
			this.txtDantoc.TabIndex = 620;
			this.txtDantoc.TakeCode = false;
			this.txtDantoc.txtMyCode = null;
			this.txtDantoc.txtMyCode_Edit = null;
			this.txtDantoc.txtMyID = null;
			this.txtDantoc.txtMyID_Edit = null;
			this.txtDantoc.txtMyName = null;
			this.txtDantoc.txtMyName_Edit = null;
			this.txtDantoc.txtNext = null;
			this.lblDiachiBN.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBN.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.lblDiachiBN.Location = new global::System.Drawing.Point(5, 56);
			this.lblDiachiBN.Name = "lblDiachiBN";
			this.lblDiachiBN.Size = new global::System.Drawing.Size(108, 21);
			this.lblDiachiBN.TabIndex = 635;
			this.lblDiachiBN.Text = "Địa chỉ:";
			this.lblDiachiBN.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNgheNghiep._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNgheNghiep._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgheNghiep._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNgheNghiep.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNgheNghiep.AutoCompleteList");
			this.txtNgheNghiep.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNgheNghiep.CaseSensitive = false;
			this.txtNgheNghiep.CompareNoID = true;
			this.txtNgheNghiep.DefaultCode = "-1";
			this.txtNgheNghiep.DefaultID = "-1";
			this.txtNgheNghiep.Drug_ID = null;
			this.txtNgheNghiep.ExtraWidth = 0;
			this.txtNgheNghiep.FillValueAfterSelect = false;
			this.txtNgheNghiep.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgheNghiep.LOAI_DANHMUC = "NGHE_NGHIEP";
			this.txtNgheNghiep.Location = new global::System.Drawing.Point(534, 33);
			this.txtNgheNghiep.MaxHeight = -1;
			this.txtNgheNghiep.MinTypedCharacters = 2;
			this.txtNgheNghiep.MyCode = "-1";
			this.txtNgheNghiep.MyID = "-1";
			this.txtNgheNghiep.Name = "txtNgheNghiep";
			this.txtNgheNghiep.RaiseEvent = false;
			this.txtNgheNghiep.RaiseEventEnter = false;
			this.txtNgheNghiep.RaiseEventEnterWhenEmpty = false;
			this.txtNgheNghiep.SelectedIndex = -1;
			this.txtNgheNghiep.Size = new global::System.Drawing.Size(221, 22);
			this.txtNgheNghiep.splitChar = '@';
			this.txtNgheNghiep.splitCharIDAndCode = '#';
			this.txtNgheNghiep.TabIndex = 618;
			this.txtNgheNghiep.TakeCode = false;
			this.txtNgheNghiep.txtMyCode = null;
			this.txtNgheNghiep.txtMyCode_Edit = null;
			this.txtNgheNghiep.txtMyID = null;
			this.txtNgheNghiep.txtMyID_Edit = null;
			this.txtNgheNghiep.txtMyName = null;
			this.txtNgheNghiep.txtMyName_Edit = null;
			this.txtNgheNghiep.txtNext = null;
			this.cboPatientSex.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPatientSex.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Nam";
			uicomboBoxItem4.Value = 0;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Nữ";
			uicomboBoxItem5.Value = 1;
			this.cboPatientSex.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5
			});
			this.cboPatientSex.Location = new global::System.Drawing.Point(115, 32);
			this.cboPatientSex.Name = "cboPatientSex";
			this.cboPatientSex.Size = new global::System.Drawing.Size(126, 22);
			this.cboPatientSex.TabIndex = 616;
			this.cboPatientSex.Text = "Giới tính";
			this.txtTEN_BN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTEN_BN.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTEN_BN.Location = new global::System.Drawing.Point(115, 8);
			this.txtTEN_BN.Name = "txtTEN_BN";
			this.txtTEN_BN.Size = new global::System.Drawing.Size(332, 22);
			this.txtTEN_BN.TabIndex = 613;
			this.label11.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label11.Location = new global::System.Drawing.Point(57, 31);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(56, 21);
			this.label11.TabIndex = 628;
			this.label11.Text = "Giới tính";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblNamsinh.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNamsinh.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblNamsinh.Location = new global::System.Drawing.Point(455, 11);
			this.lblNamsinh.Name = "lblNamsinh";
			this.lblNamsinh.Size = new global::System.Drawing.Size(77, 21);
			this.lblNamsinh.TabIndex = 633;
			this.lblNamsinh.Text = "Năm sinh:";
			this.lblNamsinh.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTuoi.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuoi.Location = new global::System.Drawing.Point(686, 9);
			this.txtTuoi.MaxLength = 3;
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.Numeric = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(29, 22);
			this.txtTuoi.TabIndex = 615;
			this.txtTuoi.Text = "100";
			this.txtTuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label6.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(468, 58);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(64, 21);
			this.label6.TabIndex = 634;
			this.label6.Text = "Dân tộc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(447, 135);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(85, 21);
			this.label9.TabIndex = 627;
			this.label9.Text = "Số ĐT liên hệ:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label21.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.Location = new global::System.Drawing.Point(448, 35);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(84, 21);
			this.label21.TabIndex = 632;
			this.label21.Text = "Nghề nghiệp:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblTuoi.AutoSize = true;
			this.lblTuoi.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTuoi.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblTuoi.Location = new global::System.Drawing.Point(652, 13);
			this.lblTuoi.Name = "lblTuoi";
			this.lblTuoi.Size = new global::System.Drawing.Size(31, 14);
			this.lblTuoi.TabIndex = 612;
			this.lblTuoi.Text = "Tuổi";
			this.txtDiachi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDiachi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDiachi.AutoCompleteList");
			this.txtDiachi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.Drug_ID = null;
			this.txtDiachi.ExtraWidth = 0;
			this.txtDiachi.FillValueAfterSelect = false;
			this.txtDiachi.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.Location = new global::System.Drawing.Point(115, 57);
			this.txtDiachi.MaxHeight = 289;
			this.txtDiachi.MinTypedCharacters = 2;
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.RaiseEvent = false;
			this.txtDiachi.SelectedIndex = -1;
			this.txtDiachi.Size = new global::System.Drawing.Size(332, 22);
			this.txtDiachi.splitChar = '\0';
			this.txtDiachi.splitCharIDAndCode = '\0';
			this.txtDiachi.TabIndex = 619;
			this.txtDiachi.txtMyCode = null;
			this.txtDiachi.txtMyCode_Edit = null;
			this.txtDiachi.txtMyID = null;
			this.txtDiachi.txtMyID_Edit = null;
			this.txtDiachi.txtMyName = null;
			this.txtDiachi.txtMyName_Edit = null;
			this.txtDiachi.txtNext = null;
			this.label35.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label35.ForeColor = global::System.Drawing.Color.Navy;
			this.label35.Location = new global::System.Drawing.Point(5, 184);
			this.label35.Name = "label35";
			this.label35.Size = new global::System.Drawing.Size(108, 21);
			this.label35.TabIndex = 631;
			this.label35.Text = "Dịch vụ khám:";
			this.label35.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.panel5.Controls.Add(this.pnlChonphongkham);
			this.panel5.Controls.Add(this.pnlChonKieukham);
			this.panel5.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel5.Location = new global::System.Drawing.Point(112, 182);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(660, 28);
			this.panel5.TabIndex = 637;
			this.pnlChonphongkham.Controls.Add(this.txtExamtypeCode);
			this.pnlChonphongkham.Controls.Add(this.txtMyNameEdit);
			this.pnlChonphongkham.Controls.Add(this.cboKieuKham);
			this.pnlChonphongkham.Location = new global::System.Drawing.Point(0, 0);
			this.pnlChonphongkham.Name = "pnlChonphongkham";
			this.pnlChonphongkham.Size = new global::System.Drawing.Size(645, 28);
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
			this.txtExamtypeCode.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtExamtypeCode.Location = new global::System.Drawing.Point(4, 3);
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
			this.txtExamtypeCode.Size = new global::System.Drawing.Size(69, 22);
			this.txtExamtypeCode.splitChar = '@';
			this.txtExamtypeCode.splitCharIDAndCode = '#';
			this.txtExamtypeCode.TabIndex = 23;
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
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboKieuKham_DesignTimeLayout.LayoutString");
			this.cboKieuKham.DesignTimeLayout = gridEXLayout;
			this.cboKieuKham.DisplayMember = "_name";
			this.cboKieuKham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKieuKham.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboKieuKham.Location = new global::System.Drawing.Point(79, 4);
			this.cboKieuKham.Name = "cboKieuKham";
			this.cboKieuKham.SelectedIndex = -1;
			this.cboKieuKham.SelectedItem = null;
			this.cboKieuKham.Size = new global::System.Drawing.Size(562, 22);
			this.cboKieuKham.TabIndex = 24;
			this.cboKieuKham.Text = "CHỌN DỊCH VỤ KCB";
			this.cboKieuKham.ValueMember = "ID";
			this.cboKieuKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlChonKieukham.Controls.Add(this.txtKieuKham);
			this.pnlChonKieukham.Controls.Add(this.label23);
			this.pnlChonKieukham.Controls.Add(this.txtPhongkham);
			this.pnlChonKieukham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlChonKieukham.Location = new global::System.Drawing.Point(0, 0);
			this.pnlChonKieukham.Name = "pnlChonKieukham";
			this.pnlChonKieukham.Size = new global::System.Drawing.Size(660, 28);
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
			this.txtKieuKham.Location = new global::System.Drawing.Point(4, 4);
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
			this.txtKieuKham.Size = new global::System.Drawing.Size(333, 21);
			this.txtKieuKham.splitChar = '@';
			this.txtKieuKham.splitCharIDAndCode = '#';
			this.txtKieuKham.TabIndex = 23;
			this.txtKieuKham.TakeCode = false;
			this.txtKieuKham.txtMyCode = null;
			this.txtKieuKham.txtMyCode_Edit = null;
			this.txtKieuKham.txtMyID = null;
			this.txtKieuKham.txtMyID_Edit = null;
			this.txtKieuKham.txtMyName = null;
			this.txtKieuKham.txtMyName_Edit = null;
			this.txtKieuKham.txtNext = null;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = global::System.Drawing.Color.Navy;
			this.label23.Location = new global::System.Drawing.Point(337, 4);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(81, 21);
			this.label23.TabIndex = 538;
			this.label23.Text = "Phòng khám:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtPhongkham.Location = new global::System.Drawing.Point(423, 2);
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
			this.txtPhongkham.Size = new global::System.Drawing.Size(222, 21);
			this.txtPhongkham.splitChar = '@';
			this.txtPhongkham.splitCharIDAndCode = '#';
			this.txtPhongkham.TabIndex = 24;
			this.txtPhongkham.TakeCode = false;
			this.txtPhongkham.txtMyCode = null;
			this.txtPhongkham.txtMyCode_Edit = null;
			this.txtPhongkham.txtMyID = null;
			this.txtPhongkham.txtMyID_Edit = null;
			this.txtPhongkham.txtMyName = null;
			this.txtPhongkham.txtMyName_Edit = null;
			this.txtPhongkham.txtNext = null;
			this.splitContainer6.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer6.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer6.IsSplitterFixed = true;
			this.splitContainer6.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer6.Name = "splitContainer6";
			this.splitContainer6.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer6.Panel1.Controls.Add(this.grdRegExam);
			this.splitContainer6.Panel2.Controls.Add(this.pnlnutchucnang);
			this.splitContainer6.Size = new global::System.Drawing.Size(762, 174);
			this.splitContainer6.SplitterDistance = 132;
			this.splitContainer6.TabIndex = 0;
			this.grdRegExam.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdRegExam.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdRegExam_DesignTimeLayout.LayoutString");
			this.grdRegExam.DesignTimeLayout = gridEXLayout2;
			this.grdRegExam.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdRegExam.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.grdRegExam.GroupByBoxVisible = false;
			this.grdRegExam.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdRegExam.Location = new global::System.Drawing.Point(0, 0);
			this.grdRegExam.Name = "grdRegExam";
			this.grdRegExam.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdRegExam.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdRegExam.Size = new global::System.Drawing.Size(762, 132);
			this.grdRegExam.TabIndex = 597;
			this.grdRegExam.TabStop = false;
			this.grdRegExam.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdRegExam.TotalRowFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdRegExam.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdRegExam.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlnutchucnang.Controls.Add(this.pnlPrint);
			this.pnlnutchucnang.Controls.Add(this.lblStatus);
			this.pnlnutchucnang.Controls.Add(this.cmdInPhieuKham);
			this.pnlnutchucnang.Controls.Add(this.cmdXoaKham);
			this.pnlnutchucnang.Controls.Add(this.cmdThanhToanKham);
			this.pnlnutchucnang.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlnutchucnang.Location = new global::System.Drawing.Point(0, 0);
			this.pnlnutchucnang.Name = "pnlnutchucnang";
			this.pnlnutchucnang.Size = new global::System.Drawing.Size(762, 38);
			this.pnlnutchucnang.TabIndex = 0;
			this.pnlPrint.Controls.Add(this.cmdInhoadon);
			this.pnlPrint.Controls.Add(this.cmdInBienlai);
			this.pnlPrint.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pnlPrint.Location = new global::System.Drawing.Point(0, 0);
			this.pnlPrint.Name = "pnlPrint";
			this.pnlPrint.Size = new global::System.Drawing.Size(210, 38);
			this.pnlPrint.TabIndex = 618;
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.Location = new global::System.Drawing.Point(113, 6);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Size = new global::System.Drawing.Size(97, 27);
			this.cmdInhoadon.TabIndex = 618;
			this.cmdInhoadon.TabStop = false;
			this.cmdInhoadon.Text = "In hóa đơn";
			this.cmdInhoadon.ToolTipText = "Nhấn vào đây để in hóa đơn thanh toán";
			this.cmdInhoadon.Click += new global::System.EventHandler(this.cmdInhoadon_Click);
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.Location = new global::System.Drawing.Point(10, 6);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Size = new global::System.Drawing.Size(97, 27);
			this.cmdInBienlai.TabIndex = 617;
			this.cmdInBienlai.TabStop = false;
			this.cmdInBienlai.Text = "In biên lai";
			this.cmdInBienlai.ToolTipText = "Nhấn vào đây để in phiếu thu (biên lai)";
			this.cmdInBienlai.Click += new global::System.EventHandler(this.cmdInBienlai_Click);
			this.lblStatus.Font = new global::System.Drawing.Font("Tahoma", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStatus.ForeColor = global::System.Drawing.Color.Navy;
			this.lblStatus.Location = new global::System.Drawing.Point(206, 7);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new global::System.Drawing.Size(151, 24);
			this.lblStatus.TabIndex = 617;
			this.lblStatus.Text = "THÊM LẦN KHÁM";
			this.lblStatus.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdInPhieuKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuKham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuKham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuKham.Image");
			this.cmdInPhieuKham.Location = new global::System.Drawing.Point(546, 5);
			this.cmdInPhieuKham.Name = "cmdInPhieuKham";
			this.cmdInPhieuKham.Size = new global::System.Drawing.Size(113, 27);
			this.cmdInPhieuKham.TabIndex = 613;
			this.cmdInPhieuKham.TabStop = false;
			this.cmdInPhieuKham.Text = "In phiếu KCB";
			this.cmdInPhieuKham.ToolTipText = "Nhấn vào đây để in phiếu khám chữa bệnh";
			this.cmdInPhieuKham.Click += new global::System.EventHandler(this.cmdInPhieuKham_Click);
			this.cmdXoaKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdXoaKham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoaKham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaKham.Image");
			this.cmdXoaKham.Location = new global::System.Drawing.Point(665, 5);
			this.cmdXoaKham.Name = "cmdXoaKham";
			this.cmdXoaKham.Size = new global::System.Drawing.Size(91, 27);
			this.cmdXoaKham.TabIndex = 614;
			this.cmdXoaKham.TabStop = false;
			this.cmdXoaKham.Text = "Xóa";
			this.cmdXoaKham.ToolTipText = "Nhấn vào đây để xóa phiếu khám";
			this.cmdXoaKham.Click += new global::System.EventHandler(this.cmdXoaKham_Click);
			this.cmdThanhToanKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdThanhToanKham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThanhToanKham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThanhToanKham.Image");
			this.cmdThanhToanKham.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThanhToanKham.Location = new global::System.Drawing.Point(412, 5);
			this.cmdThanhToanKham.Name = "cmdThanhToanKham";
			this.cmdThanhToanKham.Size = new global::System.Drawing.Size(132, 27);
			this.cmdThanhToanKham.TabIndex = 612;
			this.cmdThanhToanKham.TabStop = false;
			this.cmdThanhToanKham.Tag = "TT";
			this.cmdThanhToanKham.Text = "Thanh toán";
			this.cmdThanhToanKham.ToolTipText = "Nhấn vào đây để thanh toán chi phí KCB đang chọn";
			this.cmdThanhToanKham.Click += new global::System.EventHandler(this.cmdThanhToanKham_Click);
			this.grpChoKham.Controls.Add(this.grdListKhoa);
			this.grpChoKham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpChoKham.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpChoKham.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.grpChoKham.Location = new global::System.Drawing.Point(0, 0);
			this.grpChoKham.Name = "grpChoKham";
			this.grpChoKham.Size = new global::System.Drawing.Size(158, 491);
			this.grpChoKham.TabIndex = 2;
			this.grpChoKham.Text = "Thông tin chờ khám";
			this.grdListKhoa.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdListKhoa.BackColor = global::System.Drawing.Color.White;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdListKhoa_DesignTimeLayout.LayoutString");
			this.grdListKhoa.DesignTimeLayout = gridEXLayout3;
			this.grdListKhoa.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListKhoa.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdListKhoa.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdListKhoa.GroupByBoxVisible = false;
			this.grdListKhoa.Location = new global::System.Drawing.Point(0, 18);
			this.grdListKhoa.Name = "grdListKhoa";
			this.grdListKhoa.RecordNavigator = true;
			this.grdListKhoa.Size = new global::System.Drawing.Size(158, 470);
			this.grdListKhoa.TabIndex = 0;
			this.grdListKhoa.TabStop = false;
			this.grdListKhoa.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox2.Controls.Add(this.chkTudongthemmoi);
			this.uiGroupBox2.Controls.Add(this.cmdThemMoiBN);
			this.uiGroupBox2.Controls.Add(this.cmdSave);
			this.uiGroupBox2.Controls.Add(this.cmdQMSProperty);
			this.uiGroupBox2.Controls.Add(this.cmdConfig);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(924, 55);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Chức năng";
			this.chkTudongthemmoi.AutoSize = true;
			this.chkTudongthemmoi.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudongthemmoi.Location = new global::System.Drawing.Point(9, 27);
			this.chkTudongthemmoi.Name = "chkTudongthemmoi";
			this.chkTudongthemmoi.Size = new global::System.Drawing.Size(243, 18);
			this.chkTudongthemmoi.TabIndex = 451;
			this.chkTudongthemmoi.Text = "Tự động thêm mới Bệnh nhân liên tục?";
			this.chkTudongthemmoi.UseVisualStyleBackColor = true;
			this.chkTudongthemmoi.CheckedChanged += new global::System.EventHandler(this.chkTudongthemmoi_CheckedChanged);
			this.cmdThemMoiBN.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemMoiBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoiBN.Image");
			this.cmdThemMoiBN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThemMoiBN.Location = new global::System.Drawing.Point(299, 13);
			this.cmdThemMoiBN.Name = "cmdThemMoiBN";
			this.cmdThemMoiBN.Size = new global::System.Drawing.Size(107, 34);
			this.cmdThemMoiBN.TabIndex = 450;
			this.cmdThemMoiBN.Text = "&Thêm mới";
			this.cmdThemMoiBN.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdThemMoiBN.Click += new global::System.EventHandler(this.cmdThemMoiBN_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(413, 13);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(116, 34);
			this.cmdSave.TabIndex = 449;
			this.cmdSave.Text = "Ghi (Ctrl+S)";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
			this.cmdQMSProperty.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdQMSProperty.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdQMSProperty.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdQMSProperty.Location = new global::System.Drawing.Point(878, 15);
			this.cmdQMSProperty.Name = "cmdQMSProperty";
			this.cmdQMSProperty.Size = new global::System.Drawing.Size(43, 34);
			this.cmdQMSProperty.TabIndex = 447;
			this.cmdQMSProperty.TabStop = false;
			this.cmdQMSProperty.Text = "QMS";
			this.cmdQMSProperty.Click += new global::System.EventHandler(this.cmdQMSProperty_Click);
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(829, 15);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(43, 34);
			this.cmdConfig.TabIndex = 446;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(924, 619);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Frm_KCB_DANGKY_DICHVU";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "ĐĂNG KÝ THÔNG TIN ";
			this.ctxBOD.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.pThongTinQMS.ResumeLayout(false);
			this.pThongTinQMS.PerformLayout();
			this.pnlTieuDe.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			this.splitContainer4.Panel1.ResumeLayout(false);
			this.splitContainer4.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).EndInit();
			this.splitContainer4.ResumeLayout(false);
			this.splitContainer5.Panel1.ResumeLayout(false);
			this.splitContainer5.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer5).EndInit();
			this.splitContainer5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.pnlChonphongkham.ResumeLayout(false);
			this.pnlChonphongkham.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).EndInit();
			this.pnlChonKieukham.ResumeLayout(false);
			this.pnlChonKieukham.PerformLayout();
			this.splitContainer6.Panel1.ResumeLayout(false);
			this.splitContainer6.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer6).EndInit();
			this.splitContainer6.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdRegExam).EndInit();
			this.pnlnutchucnang.ResumeLayout(false);
			this.pnlPrint.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpChoKham).EndInit();
			this.grpChoKham.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoa).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04001BC1 RID: 7105
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001BC2 RID: 7106
		private global::System.Windows.Forms.ContextMenuStrip ctxBOD;

		// Token: 0x04001BC3 RID: 7107
		private global::System.Windows.Forms.ToolStripMenuItem mnuBOD;

		// Token: 0x04001BC4 RID: 7108
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001BC5 RID: 7109
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001BC6 RID: 7110
		private global::System.Windows.Forms.Panel pThongTinQMS;

		// Token: 0x04001BC7 RID: 7111
		private global::System.Windows.Forms.Button cmdRestore;

		// Token: 0x04001BC8 RID: 7112
		private global::System.Windows.Forms.LinkLabel lnkRestoreIgnoreQMS;

		// Token: 0x04001BC9 RID: 7113
		private global::System.Windows.Forms.Label lblThongbaouutien;

		// Token: 0x04001BCA RID: 7114
		private global::System.Windows.Forms.TextBox txtTS;

		// Token: 0x04001BCB RID: 7115
		private global::System.Windows.Forms.TextBox txtSoQMS;

		// Token: 0x04001BCC RID: 7116
		private global::System.Windows.Forms.Label lblQMS;

		// Token: 0x04001BCD RID: 7117
		private global::Janus.Windows.EditControls.UICheckBox chkUuTien;

		// Token: 0x04001BCE RID: 7118
		private global::System.Windows.Forms.Button cmdStart;

		// Token: 0x04001BCF RID: 7119
		private global::System.Windows.Forms.Button cmdStop;

		// Token: 0x04001BD0 RID: 7120
		private global::System.Windows.Forms.Button cmdGoiSoKham;

		// Token: 0x04001BD1 RID: 7121
		private global::System.Windows.Forms.Button cmdXoaSoKham;

		// Token: 0x04001BD2 RID: 7122
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001BD3 RID: 7123
		private global::System.Windows.Forms.Panel pnlTieuDe;

		// Token: 0x04001BD4 RID: 7124
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04001BD5 RID: 7125
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04001BD6 RID: 7126
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04001BD7 RID: 7127
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x04001BD8 RID: 7128
		private global::System.Windows.Forms.SplitContainer splitContainer4;

		// Token: 0x04001BD9 RID: 7129
		private global::System.Windows.Forms.SplitContainer splitContainer5;

		// Token: 0x04001BDA RID: 7130
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001BDB RID: 7131
		public global::System.Windows.Forms.TextBox txtSoBATCQG;

		// Token: 0x04001BDC RID: 7132
		private global::System.Windows.Forms.Label lblBATC;

		// Token: 0x04001BDD RID: 7133
		public global::System.Windows.Forms.TextBox txtSoBA;

		// Token: 0x04001BDE RID: 7134
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04001BDF RID: 7135
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04001BE0 RID: 7136
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoaikham;

		// Token: 0x04001BE1 RID: 7137
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04001BE2 RID: 7138
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x04001BE3 RID: 7139
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04001BE4 RID: 7140
		private global::System.Windows.Forms.TextBox txtSolankham;

		// Token: 0x04001BE5 RID: 7141
		public global::System.Windows.Forms.TextBox txtMaLankham;

		// Token: 0x04001BE6 RID: 7142
		public global::System.Windows.Forms.TextBox txtMaBN;

		// Token: 0x04001BE7 RID: 7143
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001BE8 RID: 7144
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001BE9 RID: 7145
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x04001BEA RID: 7146
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001BEB RID: 7147
		private global::System.Windows.Forms.Label lblDoituongKCB;

		// Token: 0x04001BEC RID: 7148
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x04001BED RID: 7149
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04001BEE RID: 7150
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001BEF RID: 7151
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04001BF0 RID: 7152
		private global::System.Windows.Forms.TextBox txtEmail;

		// Token: 0x04001BF1 RID: 7153
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoaiBN;

		// Token: 0x04001BF2 RID: 7154
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04001BF3 RID: 7155
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04001BF4 RID: 7156
		private global::System.Windows.Forms.TextBox txtNoigioithieu;

		// Token: 0x04001BF5 RID: 7157
		private global::System.Windows.Forms.Label lblLoaituoi;

		// Token: 0x04001BF6 RID: 7158
		private global::System.Windows.Forms.TextBox txtSoDT;

		// Token: 0x04001BF7 RID: 7159
		private global::System.Windows.Forms.TextBox txtNguoiLienhe;

		// Token: 0x04001BF8 RID: 7160
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001BF9 RID: 7161
		private global::Janus.Windows.EditControls.UICheckBox chkLaysokham;

		// Token: 0x04001BFA RID: 7162
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtSoKcb;

		// Token: 0x04001BFB RID: 7163
		private global::Janus.Windows.EditControls.UIButton cmdThemmoiDiachinh;

		// Token: 0x04001BFC RID: 7164
		private global::System.Windows.Forms.Label lblHoten;

		// Token: 0x04001BFD RID: 7165
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04001BFE RID: 7166
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTrieuChungBD;

		// Token: 0x04001BFF RID: 7167
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04001C00 RID: 7168
		private global::System.Windows.Forms.TextBox txtCMT;

		// Token: 0x04001C01 RID: 7169
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDantoc;

		// Token: 0x04001C02 RID: 7170
		private global::System.Windows.Forms.Label lblDiachiBN;

		// Token: 0x04001C03 RID: 7171
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNgheNghiep;

		// Token: 0x04001C04 RID: 7172
		private global::Janus.Windows.EditControls.UIComboBox cboPatientSex;

		// Token: 0x04001C05 RID: 7173
		private global::System.Windows.Forms.TextBox txtTEN_BN;

		// Token: 0x04001C06 RID: 7174
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04001C07 RID: 7175
		private global::System.Windows.Forms.Label lblNamsinh;

		// Token: 0x04001C08 RID: 7176
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTuoi;

		// Token: 0x04001C09 RID: 7177
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001C0A RID: 7178
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04001C0B RID: 7179
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04001C0C RID: 7180
		private global::System.Windows.Forms.Label lblTuoi;

		// Token: 0x04001C0D RID: 7181
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtDiachi;

		// Token: 0x04001C0E RID: 7182
		private global::System.Windows.Forms.Label label35;

		// Token: 0x04001C0F RID: 7183
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBOD;

		// Token: 0x04001C10 RID: 7184
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x04001C11 RID: 7185
		private global::System.Windows.Forms.Panel pnlChonKieukham;

		// Token: 0x04001C12 RID: 7186
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKieuKham;

		// Token: 0x04001C13 RID: 7187
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04001C14 RID: 7188
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtPhongkham;

		// Token: 0x04001C15 RID: 7189
		private global::System.Windows.Forms.Panel pnlChonphongkham;

		// Token: 0x04001C16 RID: 7190
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtExamtypeCode;

		// Token: 0x04001C17 RID: 7191
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMyNameEdit;

		// Token: 0x04001C18 RID: 7192
		private global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboKieuKham;

		// Token: 0x04001C19 RID: 7193
		private global::System.Windows.Forms.SplitContainer splitContainer6;

		// Token: 0x04001C1A RID: 7194
		private global::Janus.Windows.GridEX.GridEX grdRegExam;

		// Token: 0x04001C1B RID: 7195
		private global::System.Windows.Forms.Panel pnlnutchucnang;

		// Token: 0x04001C1C RID: 7196
		private global::System.Windows.Forms.Panel pnlPrint;

		// Token: 0x04001C1D RID: 7197
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x04001C1E RID: 7198
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x04001C1F RID: 7199
		private global::System.Windows.Forms.Label lblStatus;

		// Token: 0x04001C20 RID: 7200
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuKham;

		// Token: 0x04001C21 RID: 7201
		private global::Janus.Windows.EditControls.UIButton cmdXoaKham;

		// Token: 0x04001C22 RID: 7202
		private global::Janus.Windows.EditControls.UIButton cmdThanhToanKham;

		// Token: 0x04001C23 RID: 7203
		private global::Janus.Windows.EditControls.UIGroupBox grpChoKham;

		// Token: 0x04001C24 RID: 7204
		private global::Janus.Windows.GridEX.GridEX grdListKhoa;

		// Token: 0x04001C25 RID: 7205
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001C26 RID: 7206
		private global::System.Windows.Forms.CheckBox chkTudongthemmoi;

		// Token: 0x04001C27 RID: 7207
		private global::Janus.Windows.EditControls.UIButton cmdThemMoiBN;

		// Token: 0x04001C28 RID: 7208
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001C29 RID: 7209
		private global::Janus.Windows.EditControls.UIButton cmdQMSProperty;

		// Token: 0x04001C2A RID: 7210
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04001C2B RID: 7211
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDKieuKham;

		// Token: 0x04001C2C RID: 7212
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDPkham;
	}
}
