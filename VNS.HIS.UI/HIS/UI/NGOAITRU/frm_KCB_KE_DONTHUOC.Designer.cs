namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F6 RID: 246
	public partial class frm_KCB_KE_DONTHUOC : global::System.Windows.Forms.Form
	{
		// Token: 0x0600196F RID: 6511 RVA: 0x0031B464 File Offset: 0x00319664
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x0031B49C File Offset: 0x0031969C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_KCB_KE_DONTHUOC));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem7 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelele = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuThuoctutuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.chkHienthithuoctheonhom = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintPres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSavePres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.StatusBar = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.tabKeDonThuoc = new global::Janus.Windows.UI.Tab.UITab();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.splitContainer4 = new global::System.Windows.Forms.SplitContainer();
			this.grpkedon = new global::Janus.Windows.EditControls.UIGroupBox();
			this.dtpngayketthuc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpngaybatdau = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lbldonthuocmau = new global::System.Windows.Forms.Label();
			this.cboStock = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtDonViDung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdLuuchidan = new global::Janus.Windows.EditControls.UIButton();
			this.txtDonvichiaBut = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSobutconlai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label34 = new global::System.Windows.Forms.Label();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTinhchat = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioihanke = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkAdditional = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtBietduoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtdrugtypeCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtChiDanDungThuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtChiDanThem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtSolan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.dtExpire_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtSoLuongDung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDonViTinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDrug_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.label31 = new global::System.Windows.Forms.Label();
			this.txtTonKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtSurcharge = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtPrice = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.nmrQuantity = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txttenloaithuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.prgBar = new global::System.Windows.Forms.ProgressBar();
			this.lblngayketthuc = new global::System.Windows.Forms.Label();
			this.lblngaybatdau = new global::System.Windows.Forms.Label();
			this.txtDrugID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.editBox1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblphantramdauthe = new global::System.Windows.Forms.Label();
			this.label33 = new global::System.Windows.Forms.Label();
			this.txtptramdauthe = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label24 = new global::System.Windows.Forms.Label();
			this.txtdiachiBhyt = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtYearBirth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label27 = new global::System.Windows.Forms.Label();
			this.txtSex = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtObjectName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoDT = new global::System.Windows.Forms.TextBox();
			this.txtAddress = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtPatientID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.label29 = new global::System.Windows.Forms.Label();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label30 = new global::System.Windows.Forms.Label();
			this.dtpCreatedDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkNgayTaiKham = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtNgayKhamLai = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtKhamLai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtLoiDanBS = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtPres_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.grdListDonThuocCu = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.pnlChandoanNgoaitru = new global::System.Windows.Forms.Panel();
			this.txtMaBenhphu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label32 = new global::System.Windows.Forms.Label();
			this.label46 = new global::System.Windows.Forms.Label();
			this.label38 = new global::System.Windows.Forms.Label();
			this.grd_ICD = new global::Janus.Windows.GridEX.GridEX();
			this.txtMaBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSearchBenhChinh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSearchBenhPhu = new global::Janus.Windows.EditControls.UIButton();
			this.txtTenBenhPhu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdDonThuocDaKe = new global::Janus.Windows.EditControls.UIButton();
			this.cmdMauDonThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.pnlPrint = new global::System.Windows.Forms.Panel();
			this.chkAskbeforeDeletedrug = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboLaserPrinters = new global::System.Windows.Forms.ComboBox();
			this.chkSaveAndPrint = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboPrintPreview = new global::Janus.Windows.EditControls.UIComboBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.cboA4 = new global::Janus.Windows.EditControls.UIComboBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.txtDonThuocMau = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.txtCachDung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtdrug = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtChanDoan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.vbLine5 = new global::VNS.UCs.VBLine();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabKeDonThuoc).BeginInit();
			this.tabKeDonThuoc.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).BeginInit();
			this.splitContainer4.Panel1.SuspendLayout();
			this.splitContainer4.Panel2.SuspendLayout();
			this.splitContainer4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpkedon).BeginInit();
			this.grpkedon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			this.panel4.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListDonThuocCu).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			this.pnlChandoanNgoaitru.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).BeginInit();
			this.pnlPrint.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.uiTabPage1.SuspendLayout();
			this.uiTabPage2.SuspendLayout();
			base.SuspendLayout();
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelele,
				this.mnuThuoctutuc
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(218, 48);
			this.mnuDelele.Name = "mnuDelele";
			this.mnuDelele.Size = new global::System.Drawing.Size(217, 22);
			this.mnuDelele.Text = "Xóa thuốc";
			this.mnuThuoctutuc.Name = "mnuThuoctutuc";
			this.mnuThuoctutuc.Size = new global::System.Drawing.Size(217, 22);
			this.mnuThuoctutuc.Text = "Chuyển thành thuốc tự túc";
			this.toolTip1.IsBalloon = true;
			this.chkHienthithuoctheonhom.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkHienthithuoctheonhom.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthithuoctheonhom.Location = new global::System.Drawing.Point(6, 14);
			this.chkHienthithuoctheonhom.Name = "chkHienthithuoctheonhom";
			this.chkHienthithuoctheonhom.Size = new global::System.Drawing.Size(176, 23);
			this.chkHienthithuoctheonhom.TabIndex = 546;
			this.chkHienthithuoctheonhom.TabStop = false;
			this.chkHienthithuoctheonhom.Text = "Hiển thị thuốc theo nhóm?";
			this.toolTip1.SetToolTip(this.chkHienthithuoctheonhom, "Nhấn vào đây để hiển thị đơn thuốc theo nhóm thuốc");
			this.chkHienthithuoctheonhom.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.Location = new global::System.Drawing.Point(335, 10);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(104, 29);
			this.cmdDelete.TabIndex = 8;
			this.cmdDelete.Text = "Xóa thuốc";
			this.toolTip1.SetToolTip(this.cmdDelete, "Chọn các thuốc cần xóa trước khi thực hiện xóa. Hãy chẵc chắn các thuốc trước khi xóa !");
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrintPres.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintPres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintPres.Image");
			this.cmdPrintPres.Location = new global::System.Drawing.Point(226, 10);
			this.cmdPrintPres.Name = "cmdPrintPres";
			this.cmdPrintPres.Size = new global::System.Drawing.Size(104, 29);
			this.cmdPrintPres.TabIndex = 7;
			this.cmdPrintPres.Text = "In đơn";
			this.toolTip1.SetToolTip(this.cmdPrintPres, "Nhấn vào đây để in đơn thuốc");
			this.cmdPrintPres.ToolTipText = "In thông tin đơn thuốc";
			this.cmdPrintPres.Visible = false;
			this.cmdPrintPres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSavePres.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSavePres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSavePres.Image");
			this.cmdSavePres.Location = new global::System.Drawing.Point(444, 10);
			this.cmdSavePres.Name = "cmdSavePres";
			this.cmdSavePres.Size = new global::System.Drawing.Size(104, 29);
			this.cmdSavePres.TabIndex = 6;
			this.cmdSavePres.Text = "Cập nhật";
			this.toolTip1.SetToolTip(this.cmdSavePres, "Nhấn vào đây để lưu đơn thuốc");
			this.cmdSavePres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(552, 10);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(104, 29);
			this.cmdExit.TabIndex = 8;
			this.cmdExit.Text = "Thoát";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để thoát khỏi chức năng");
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.StatusBar.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.StatusBar.Location = new global::System.Drawing.Point(0, 669);
			this.StatusBar.Name = "StatusBar";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel.FormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			uistatusBarPanel.Key = "Tongtien";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Tổng tiền BN:";
			uistatusBarPanel.Width = 102;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+A: Thêm thuốc";
			uistatusBarPanel2.Width = 129;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+S: Lưu đơn thuốc";
			uistatusBarPanel3.Width = 147;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F4: In đơn thuốc";
			uistatusBarPanel4.Width = 112;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "F3: Quay lại ô tìm kiếm thuốc";
			uistatusBarPanel5.Width = 188;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.Key = "";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "Esc: Thoát Form";
			uistatusBarPanel6.Width = 113;
			this.StatusBar.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6
			});
			this.StatusBar.Size = new global::System.Drawing.Size(1041, 23);
			this.StatusBar.TabIndex = 519;
			this.StatusBar.TabStop = false;
			this.StatusBar.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(1000, 669);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(41, 23);
			this.cmdCauHinh.TabIndex = 520;
			this.cmdCauHinh.TabStop = false;
			this.tabKeDonThuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabKeDonThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabKeDonThuoc.Location = new global::System.Drawing.Point(0, 0);
			this.tabKeDonThuoc.Name = "tabKeDonThuoc";
			this.tabKeDonThuoc.Size = new global::System.Drawing.Size(1041, 669);
			this.tabKeDonThuoc.TabIndex = 521;
			this.tabKeDonThuoc.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1,
				this.uiTabPage2
			});
			this.tabKeDonThuoc.TabStop = false;
			this.tabKeDonThuoc.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2003;
			this.panel2.Controls.Add(this.splitContainer4);
			this.panel2.Controls.Add(this.panel4);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(374, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(665, 645);
			this.panel2.TabIndex = 5;
			this.splitContainer4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer4.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer4.IsSplitterFixed = true;
			this.splitContainer4.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer4.Name = "splitContainer4";
			this.splitContainer4.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer4.Panel1.Controls.Add(this.grpkedon);
			this.splitContainer4.Panel2.Controls.Add(this.grdPresDetail);
			this.splitContainer4.Size = new global::System.Drawing.Size(665, 599);
			this.splitContainer4.SplitterDistance = 251;
			this.splitContainer4.TabIndex = 548;
			this.grpkedon.Controls.Add(this.dtpngayketthuc);
			this.grpkedon.Controls.Add(this.dtpngaybatdau);
			this.grpkedon.Controls.Add(this.lbldonthuocmau);
			this.grpkedon.Controls.Add(this.txtDonThuocMau);
			this.grpkedon.Controls.Add(this.cboStock);
			this.grpkedon.Controls.Add(this.txtDonViDung);
			this.grpkedon.Controls.Add(this.cmdLuuchidan);
			this.grpkedon.Controls.Add(this.txtDonvichiaBut);
			this.grpkedon.Controls.Add(this.txtSobutconlai);
			this.grpkedon.Controls.Add(this.label34);
			this.grpkedon.Controls.Add(this.txtSoluong);
			this.grpkedon.Controls.Add(this.txtMotathem);
			this.grpkedon.Controls.Add(this.txtTinhchat);
			this.grpkedon.Controls.Add(this.txtGioihanke);
			this.grpkedon.Controls.Add(this.chkAdditional);
			this.grpkedon.Controls.Add(this.txtCachDung);
			this.grpkedon.Controls.Add(this.lblMsg);
			this.grpkedon.Controls.Add(this.chkTutuc);
			this.grpkedon.Controls.Add(this.txtBietduoc);
			this.grpkedon.Controls.Add(this.txtdrugtypeCode);
			this.grpkedon.Controls.Add(this.txtChiDanDungThuoc);
			this.grpkedon.Controls.Add(this.label10);
			this.grpkedon.Controls.Add(this.txtChiDanThem);
			this.grpkedon.Controls.Add(this.label9);
			this.grpkedon.Controls.Add(this.label15);
			this.grpkedon.Controls.Add(this.txtSolan);
			this.grpkedon.Controls.Add(this.label18);
			this.grpkedon.Controls.Add(this.label21);
			this.grpkedon.Controls.Add(this.label16);
			this.grpkedon.Controls.Add(this.dtExpire_Date);
			this.grpkedon.Controls.Add(this.txtSoLuongDung);
			this.grpkedon.Controls.Add(this.txtDonViTinh);
			this.grpkedon.Controls.Add(this.txtDrug_Name);
			this.grpkedon.Controls.Add(this.cmdAddDetail);
			this.grpkedon.Controls.Add(this.label31);
			this.grpkedon.Controls.Add(this.txtTonKho);
			this.grpkedon.Controls.Add(this.label12);
			this.grpkedon.Controls.Add(this.label14);
			this.grpkedon.Controls.Add(this.label17);
			this.grpkedon.Controls.Add(this.txtSurcharge);
			this.grpkedon.Controls.Add(this.label13);
			this.grpkedon.Controls.Add(this.txtPrice);
			this.grpkedon.Controls.Add(this.label8);
			this.grpkedon.Controls.Add(this.nmrQuantity);
			this.grpkedon.Controls.Add(this.label11);
			this.grpkedon.Controls.Add(this.txttenloaithuoc);
			this.grpkedon.Controls.Add(this.prgBar);
			this.grpkedon.Controls.Add(this.txtdrug);
			this.grpkedon.Controls.Add(this.lblngayketthuc);
			this.grpkedon.Controls.Add(this.lblngaybatdau);
			this.grpkedon.Controls.Add(this.txtDrugID);
			this.grpkedon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpkedon.Location = new global::System.Drawing.Point(0, 0);
			this.grpkedon.Name = "grpkedon";
			this.grpkedon.Size = new global::System.Drawing.Size(665, 251);
			this.grpkedon.TabIndex = 0;
			this.grpkedon.Text = "Kê đơn thuốc";
			this.grpkedon.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.dtpngayketthuc.CustomFormat = "dd/MM/yyyy";
			this.dtpngayketthuc.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngayketthuc.DropDownCalendar.Name = "";
			this.dtpngayketthuc.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpngayketthuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpngayketthuc.Location = new global::System.Drawing.Point(517, 153);
			this.dtpngayketthuc.Name = "dtpngayketthuc";
			this.dtpngayketthuc.ShowUpDown = true;
			this.dtpngayketthuc.Size = new global::System.Drawing.Size(105, 21);
			this.dtpngayketthuc.TabIndex = 615;
			this.dtpngayketthuc.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtpngayketthuc.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpngaybatdau.CustomFormat = "dd/MM/yyyy";
			this.dtpngaybatdau.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngaybatdau.DropDownCalendar.Name = "";
			this.dtpngaybatdau.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpngaybatdau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpngaybatdau.Location = new global::System.Drawing.Point(517, 125);
			this.dtpngaybatdau.Name = "dtpngaybatdau";
			this.dtpngaybatdau.ShowUpDown = true;
			this.dtpngaybatdau.Size = new global::System.Drawing.Size(105, 21);
			this.dtpngaybatdau.TabIndex = 613;
			this.dtpngaybatdau.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtpngaybatdau.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.lbldonthuocmau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbldonthuocmau.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lbldonthuocmau.Location = new global::System.Drawing.Point(6, 32);
			this.lbldonthuocmau.Name = "lbldonthuocmau";
			this.lbldonthuocmau.Size = new global::System.Drawing.Size(84, 23);
			this.lbldonthuocmau.TabIndex = 611;
			this.lbldonthuocmau.Text = "Đơn mẫu:";
			this.lbldonthuocmau.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboStock.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboStock.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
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
			this.cboStock.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboStock.Location = new global::System.Drawing.Point(92, 11);
			this.cboStock.Name = "cboStock";
			this.cboStock.Size = new global::System.Drawing.Size(337, 21);
			this.cboStock.TabIndex = 609;
			this.cboStock.TabStop = false;
			this.cboStock.Text = "Chọn kho kê đơn";
			this.cboStock.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtDonViDung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonViDung.Location = new global::System.Drawing.Point(180, 104);
			this.txtDonViDung.Name = "txtDonViDung";
			this.txtDonViDung.Size = new global::System.Drawing.Size(99, 21);
			this.txtDonViDung.TabIndex = 608;
			this.txtDonViDung.TabStop = false;
			this.txtDonViDung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdLuuchidan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLuuchidan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLuuchidan.Image");
			this.cmdLuuchidan.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdLuuchidan.Location = new global::System.Drawing.Point(92, 193);
			this.cmdLuuchidan.Name = "cmdLuuchidan";
			this.cmdLuuchidan.Size = new global::System.Drawing.Size(337, 28);
			this.cmdLuuchidan.TabIndex = 606;
			this.cmdLuuchidan.TabStop = false;
			this.cmdLuuchidan.Text = "&Lưu sổ tay đơn thuốc";
			this.cmdLuuchidan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtDonvichiaBut.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvichiaBut.Location = new global::System.Drawing.Point(449, 30);
			this.txtDonvichiaBut.Name = "txtDonvichiaBut";
			this.txtDonvichiaBut.ReadOnly = true;
			this.txtDonvichiaBut.Size = new global::System.Drawing.Size(15, 21);
			this.txtDonvichiaBut.TabIndex = 605;
			this.txtDonvichiaBut.TabStop = false;
			this.txtDonvichiaBut.Visible = false;
			this.txtDonvichiaBut.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSobutconlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSobutconlai.Location = new global::System.Drawing.Point(345, 127);
			this.txtSobutconlai.Name = "txtSobutconlai";
			this.txtSobutconlai.Size = new global::System.Drawing.Size(84, 21);
			this.txtSobutconlai.TabIndex = 603;
			this.txtSobutconlai.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSobutconlai.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label34.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label34.ForeColor = global::System.Drawing.Color.Black;
			this.label34.Location = new global::System.Drawing.Point(283, 130);
			this.label34.Name = "label34";
			this.label34.Size = new global::System.Drawing.Size(36, 18);
			this.label34.TabIndex = 604;
			this.label34.Text = "Bút";
			this.txtMotathem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMotathem.Location = new global::System.Drawing.Point(452, 23);
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.ReadOnly = true;
			this.txtMotathem.Size = new global::System.Drawing.Size(15, 21);
			this.txtMotathem.TabIndex = 602;
			this.txtMotathem.TabStop = false;
			this.txtMotathem.Visible = false;
			this.txtMotathem.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTinhchat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhchat.Location = new global::System.Drawing.Point(449, 35);
			this.txtTinhchat.Name = "txtTinhchat";
			this.txtTinhchat.ReadOnly = true;
			this.txtTinhchat.Size = new global::System.Drawing.Size(15, 21);
			this.txtTinhchat.TabIndex = 601;
			this.txtTinhchat.TabStop = false;
			this.txtTinhchat.Visible = false;
			this.txtTinhchat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtGioihanke.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGioihanke.Location = new global::System.Drawing.Point(449, 30);
			this.txtGioihanke.Name = "txtGioihanke";
			this.txtGioihanke.ReadOnly = true;
			this.txtGioihanke.Size = new global::System.Drawing.Size(10, 21);
			this.txtGioihanke.TabIndex = 600;
			this.txtGioihanke.TabStop = false;
			this.txtGioihanke.Visible = false;
			this.txtGioihanke.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.chkAdditional.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkAdditional.ForeColor = global::System.Drawing.Color.Navy;
			this.chkAdditional.Location = new global::System.Drawing.Point(516, 28);
			this.chkAdditional.Name = "chkAdditional";
			this.chkAdditional.Size = new global::System.Drawing.Size(145, 23);
			this.chkAdditional.TabIndex = 599;
			this.chkAdditional.Text = "Đơn thuốc bổ sung?";
			this.chkAdditional.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Red;
			this.lblMsg.Location = new global::System.Drawing.Point(3, 221);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(659, 27);
			this.lblMsg.TabIndex = 598;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.ForeColor = global::System.Drawing.Color.Navy;
			this.chkTutuc.Location = new global::System.Drawing.Point(516, 9);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(105, 23);
			this.chkTutuc.TabIndex = 597;
			this.chkTutuc.Text = "Thuốc tự túc";
			this.chkTutuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtBietduoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBietduoc.Location = new global::System.Drawing.Point(449, 31);
			this.txtBietduoc.Name = "txtBietduoc";
			this.txtBietduoc.ReadOnly = true;
			this.txtBietduoc.Size = new global::System.Drawing.Size(10, 21);
			this.txtBietduoc.TabIndex = 596;
			this.txtBietduoc.TabStop = false;
			this.txtBietduoc.Visible = false;
			this.txtBietduoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtdrugtypeCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdrugtypeCode.Location = new global::System.Drawing.Point(449, 33);
			this.txtdrugtypeCode.Name = "txtdrugtypeCode";
			this.txtdrugtypeCode.ReadOnly = true;
			this.txtdrugtypeCode.Size = new global::System.Drawing.Size(10, 21);
			this.txtdrugtypeCode.TabIndex = 595;
			this.txtdrugtypeCode.TabStop = false;
			this.txtdrugtypeCode.Visible = false;
			this.txtdrugtypeCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtChiDanDungThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChiDanDungThuoc.Location = new global::System.Drawing.Point(92, 150);
			this.txtChiDanDungThuoc.Multiline = true;
			this.txtChiDanDungThuoc.Name = "txtChiDanDungThuoc";
			this.txtChiDanDungThuoc.Size = new global::System.Drawing.Size(337, 42);
			this.txtChiDanDungThuoc.TabIndex = 594;
			this.txtChiDanDungThuoc.TabStop = false;
			this.txtChiDanDungThuoc.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtChiDanDungThuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.Black;
			this.label10.Location = new global::System.Drawing.Point(2, 193);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(84, 23);
			this.label10.TabIndex = 593;
			this.label10.Text = "Chỉ dẫn thêm:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Visible = false;
			this.txtChiDanThem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChiDanThem.Location = new global::System.Drawing.Point(92, 197);
			this.txtChiDanThem.Name = "txtChiDanThem";
			this.txtChiDanThem.Size = new global::System.Drawing.Size(10, 21);
			this.txtChiDanThem.TabIndex = 592;
			this.txtChiDanThem.TabStop = false;
			this.txtChiDanThem.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtChiDanThem.Visible = false;
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Black;
			this.label9.Location = new global::System.Drawing.Point(432, 85);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(82, 15);
			this.label9.TabIndex = 591;
			this.label9.Text = "Ngày hết hạn:";
			this.label15.BackColor = global::System.Drawing.Color.Transparent;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label15.Location = new global::System.Drawing.Point(6, 11);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(84, 23);
			this.label15.TabIndex = 587;
			this.label15.Text = "Kho thuốc:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSolan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolan.Location = new global::System.Drawing.Point(345, 104);
			this.txtSolan.Name = "txtSolan";
			this.txtSolan.Size = new global::System.Drawing.Size(84, 21);
			this.txtSolan.TabIndex = 572;
			this.txtSolan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSolan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.Black;
			this.label18.Location = new global::System.Drawing.Point(8, 153);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(81, 23);
			this.label18.TabIndex = 584;
			this.label18.Text = "Chỉ dẫn:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label21.AutoSize = true;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Black;
			this.label21.Location = new global::System.Drawing.Point(501, 230);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(36, 15);
			this.label21.TabIndex = 585;
			this.label21.Text = "(Vnđ)";
			this.label21.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(6, 126);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(84, 23);
			this.label16.TabIndex = 583;
			this.label16.Text = "Cách dùng:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtExpire_Date.BackColor = global::System.Drawing.Color.White;
			this.dtExpire_Date.DropDownCalendar.Name = "";
			this.dtExpire_Date.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtExpire_Date.Enabled = false;
			this.dtExpire_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtExpire_Date.Location = new global::System.Drawing.Point(517, 81);
			this.dtExpire_Date.Name = "dtExpire_Date";
			this.dtExpire_Date.ShowDropDown = false;
			this.dtExpire_Date.Size = new global::System.Drawing.Size(105, 21);
			this.dtExpire_Date.TabIndex = 590;
			this.dtExpire_Date.TabStop = false;
			this.dtExpire_Date.Value = new global::System.DateTime(2018, 5, 21, 0, 0, 0, 0);
			this.dtExpire_Date.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtSoLuongDung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoLuongDung.Location = new global::System.Drawing.Point(92, 104);
			this.txtSoLuongDung.Name = "txtSoLuongDung";
			this.txtSoLuongDung.Size = new global::System.Drawing.Size(87, 21);
			this.txtSoLuongDung.TabIndex = 570;
			this.txtSoLuongDung.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoLuongDung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDonViTinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonViTinh.Location = new global::System.Drawing.Point(180, 104);
			this.txtDonViTinh.Name = "txtDonViTinh";
			this.txtDonViTinh.Size = new global::System.Drawing.Size(99, 21);
			this.txtDonViTinh.TabIndex = 578;
			this.txtDonViTinh.TabStop = false;
			this.txtDrug_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrug_Name.Location = new global::System.Drawing.Point(449, 11);
			this.txtDrug_Name.Name = "txtDrug_Name";
			this.txtDrug_Name.ReadOnly = true;
			this.txtDrug_Name.Size = new global::System.Drawing.Size(10, 21);
			this.txtDrug_Name.TabIndex = 569;
			this.txtDrug_Name.TabStop = false;
			this.txtDrug_Name.Visible = false;
			this.txtDrug_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdAddDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(435, 193);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(187, 28);
			this.cmdAddDetail.TabIndex = 575;
			this.cmdAddDetail.Text = "Chấp nhận";
			this.cmdAddDetail.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label31.AutoSize = true;
			this.label31.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.ForeColor = global::System.Drawing.Color.Black;
			this.label31.Location = new global::System.Drawing.Point(435, 61);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(76, 15);
			this.label31.TabIndex = 589;
			this.label31.Text = "Còn tồn kho:";
			this.txtTonKho.BackColor = global::System.Drawing.Color.SteelBlue;
			this.txtTonKho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTonKho.ForeColor = global::System.Drawing.Color.White;
			this.txtTonKho.Location = new global::System.Drawing.Point(517, 57);
			this.txtTonKho.Name = "txtTonKho";
			this.txtTonKho.Size = new global::System.Drawing.Size(105, 21);
			this.txtTonKho.TabIndex = 588;
			this.txtTonKho.TabStop = false;
			this.txtTonKho.Text = "0";
			this.txtTonKho.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtTonKho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Black;
			this.label12.Location = new global::System.Drawing.Point(281, 106);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(62, 19);
			this.label12.TabIndex = 582;
			this.label12.Text = "Chia làm:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Black;
			this.label14.Location = new global::System.Drawing.Point(22, 103);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(68, 23);
			this.label14.TabIndex = 581;
			this.label14.Text = "Mỗi ngày:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label17.Location = new global::System.Drawing.Point(6, 57);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(84, 23);
			this.label17.TabIndex = 577;
			this.label17.Text = "Chọn thuốc:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSurcharge.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSurcharge.Location = new global::System.Drawing.Point(345, 81);
			this.txtSurcharge.Name = "txtSurcharge";
			this.txtSurcharge.Size = new global::System.Drawing.Size(84, 21);
			this.txtSurcharge.TabIndex = 576;
			this.txtSurcharge.TabStop = false;
			this.txtSurcharge.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSurcharge.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSurcharge.TextChanged += new global::System.EventHandler(this.txtSurcharge_TextChanged);
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(290, 81);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(53, 23);
			this.label13.TabIndex = 580;
			this.label13.Text = "Phụ thu:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Visible = false;
			this.txtPrice.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPrice.Location = new global::System.Drawing.Point(180, 81);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new global::System.Drawing.Size(99, 21);
			this.txtPrice.TabIndex = 574;
			this.txtPrice.TabStop = false;
			this.txtPrice.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtPrice.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPrice.TextChanged += new global::System.EventHandler(this.txtPrice_TextChanged);
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(432, 108);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(32, 15);
			this.label8.TabIndex = 586;
			this.label8.Text = "(lần)";
			this.nmrQuantity.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.nmrQuantity.Location = new global::System.Drawing.Point(159, 81);
			this.nmrQuantity.Maximum = 10000;
			this.nmrQuantity.Minimum = 1;
			this.nmrQuantity.Name = "nmrQuantity";
			this.nmrQuantity.Size = new global::System.Drawing.Size(20, 21);
			this.nmrQuantity.TabIndex = 567;
			this.nmrQuantity.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.nmrQuantity.Value = 1;
			this.nmrQuantity.Visible = false;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label11.Location = new global::System.Drawing.Point(6, 79);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(84, 23);
			this.label11.TabIndex = 579;
			this.label11.Text = "Số lượng:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txttenloaithuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txttenloaithuoc.Location = new global::System.Drawing.Point(449, 31);
			this.txttenloaithuoc.Name = "txttenloaithuoc";
			this.txttenloaithuoc.ReadOnly = true;
			this.txttenloaithuoc.Size = new global::System.Drawing.Size(10, 21);
			this.txttenloaithuoc.TabIndex = 607;
			this.txttenloaithuoc.TabStop = false;
			this.txttenloaithuoc.Visible = false;
			this.prgBar.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.prgBar.Location = new global::System.Drawing.Point(0, 194);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new global::System.Drawing.Size(666, 25);
			this.prgBar.TabIndex = 612;
			this.prgBar.Visible = false;
			this.lblngayketthuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblngayketthuc.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblngayketthuc.Location = new global::System.Drawing.Point(434, 153);
			this.lblngayketthuc.Name = "lblngayketthuc";
			this.lblngayketthuc.Size = new global::System.Drawing.Size(84, 23);
			this.lblngayketthuc.TabIndex = 616;
			this.lblngayketthuc.Text = "Ngày kết thúc:";
			this.lblngayketthuc.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblngaybatdau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblngaybatdau.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblngaybatdau.Location = new global::System.Drawing.Point(434, 124);
			this.lblngaybatdau.Name = "lblngaybatdau";
			this.lblngaybatdau.Size = new global::System.Drawing.Size(84, 23);
			this.lblngaybatdau.TabIndex = 614;
			this.lblngaybatdau.Text = "Ngày bắt đầu:";
			this.lblngaybatdau.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDrugID.ButtonFont = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold);
			this.txtDrugID.Enabled = false;
			this.txtDrugID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugID.Location = new global::System.Drawing.Point(345, 58);
			this.txtDrugID.Name = "txtDrugID";
			this.txtDrugID.Size = new global::System.Drawing.Size(84, 21);
			this.txtDrugID.TabIndex = 571;
			this.txtDrugID.TabStop = false;
			this.txtDrugID.Visible = false;
			this.txtDrugID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.grdPresDetail.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RecordNavigator = true;
			this.grdPresDetail.RowFormatStyle.BackColor = global::System.Drawing.Color.Empty;
			this.grdPresDetail.RowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.SelectedFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPresDetail.SelectedFormatStyle.ForeColor = global::System.Drawing.Color.Empty;
			this.grdPresDetail.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdPresDetail.Size = new global::System.Drawing.Size(665, 344);
			this.grdPresDetail.TabIndex = 550;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdPresDetail.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel4.Controls.Add(this.cmdDelete);
			this.panel4.Controls.Add(this.chkHienthithuoctheonhom);
			this.panel4.Controls.Add(this.cmdPrintPres);
			this.panel4.Controls.Add(this.cmdSavePres);
			this.panel4.Controls.Add(this.cmdExit);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel4.Location = new global::System.Drawing.Point(0, 599);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(665, 46);
			this.panel4.TabIndex = 547;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Controls.Add(this.cmdDonThuocDaKe);
			this.panel1.Controls.Add(this.cmdMauDonThuoc);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(374, 645);
			this.panel1.TabIndex = 3;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(374, 645);
			this.splitContainer1.SplitterDistance = 138;
			this.splitContainer1.TabIndex = 506;
			this.uiGroupBox1.Controls.Add(this.editBox1);
			this.uiGroupBox1.Controls.Add(this.lblphantramdauthe);
			this.uiGroupBox1.Controls.Add(this.label33);
			this.uiGroupBox1.Controls.Add(this.txtptramdauthe);
			this.uiGroupBox1.Controls.Add(this.label24);
			this.uiGroupBox1.Controls.Add(this.txtdiachiBhyt);
			this.uiGroupBox1.Controls.Add(this.txtPtramBHYT);
			this.uiGroupBox1.Controls.Add(this.txtYearBirth);
			this.uiGroupBox1.Controls.Add(this.label27);
			this.uiGroupBox1.Controls.Add(this.txtSex);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.txtObjectName);
			this.uiGroupBox1.Controls.Add(this.txtSoDT);
			this.uiGroupBox1.Controls.Add(this.txtAddress);
			this.uiGroupBox1.Controls.Add(this.label26);
			this.uiGroupBox1.Controls.Add(this.txtSoBHYT);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtPatientID);
			this.uiGroupBox1.Controls.Add(this.label28);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.label20);
			this.uiGroupBox1.Controls.Add(this.label23);
			this.uiGroupBox1.Controls.Add(this.label29);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(374, 138);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Thông tin bệnh nhân";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.editBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.editBox1.Location = new global::System.Drawing.Point(271, 90);
			this.editBox1.Name = "editBox1";
			this.editBox1.ReadOnly = true;
			this.editBox1.Size = new global::System.Drawing.Size(90, 21);
			this.editBox1.TabIndex = 614;
			this.editBox1.TabStop = false;
			this.editBox1.Text = "09779943120";
			this.editBox1.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.editBox1.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblphantramdauthe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblphantramdauthe.Location = new global::System.Drawing.Point(5, 20);
			this.lblphantramdauthe.Name = "lblphantramdauthe";
			this.lblphantramdauthe.Size = new global::System.Drawing.Size(10, 15);
			this.lblphantramdauthe.TabIndex = 587;
			this.lblphantramdauthe.Text = "P.trăm  theo đầu thẻ";
			this.lblphantramdauthe.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblphantramdauthe.Visible = false;
			this.label33.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label33.Location = new global::System.Drawing.Point(5, 20);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(10, 13);
			this.label33.TabIndex = 586;
			this.label33.Text = "P.trăm BHYT";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label33.Visible = false;
			this.txtptramdauthe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtptramdauthe.Location = new global::System.Drawing.Point(321, 114);
			this.txtptramdauthe.Name = "txtptramdauthe";
			this.txtptramdauthe.ReadOnly = true;
			this.txtptramdauthe.Size = new global::System.Drawing.Size(40, 21);
			this.txtptramdauthe.TabIndex = 585;
			this.txtptramdauthe.TabStop = false;
			this.txtptramdauthe.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtptramdauthe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new global::System.Drawing.Point(7, 23);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(10, 10);
			this.label24.TabIndex = 584;
			this.label24.Text = "Địa chỉ BHYT";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label24.Visible = false;
			this.txtdiachiBhyt.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdiachiBhyt.Location = new global::System.Drawing.Point(7, 15);
			this.txtdiachiBhyt.Name = "txtdiachiBhyt";
			this.txtdiachiBhyt.ReadOnly = true;
			this.txtdiachiBhyt.Size = new global::System.Drawing.Size(10, 21);
			this.txtdiachiBhyt.TabIndex = 583;
			this.txtdiachiBhyt.TabStop = false;
			this.txtdiachiBhyt.Visible = false;
			this.txtdiachiBhyt.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(274, 114);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(40, 21);
			this.txtPtramBHYT.TabIndex = 582;
			this.txtPtramBHYT.TabStop = false;
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPtramBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtYearBirth.ButtonFont = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYearBirth.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYearBirth.Location = new global::System.Drawing.Point(310, 41);
			this.txtYearBirth.Name = "txtYearBirth";
			this.txtYearBirth.ReadOnly = true;
			this.txtYearBirth.Size = new global::System.Drawing.Size(51, 23);
			this.txtYearBirth.TabIndex = 570;
			this.txtYearBirth.TabStop = false;
			this.txtYearBirth.Text = "1990";
			this.txtYearBirth.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtYearBirth.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.Location = new global::System.Drawing.Point(9, 68);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(74, 17);
			this.label27.TabIndex = 575;
			this.label27.Text = "Địa chỉ:";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSex.ButtonFont = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSex.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSex.Location = new global::System.Drawing.Point(271, 41);
			this.txtSex.Name = "txtSex";
			this.txtSex.ReadOnly = true;
			this.txtSex.Size = new global::System.Drawing.Size(39, 23);
			this.txtSex.TabIndex = 569;
			this.txtSex.TabStop = false;
			this.txtSex.Text = "Nam";
			this.txtSex.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSex.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(85, 41);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(186, 23);
			this.txtPatientName.TabIndex = 568;
			this.txtPatientName.TabStop = false;
			this.txtPatientName.Text = "Nguyễn thị phương thanh";
			this.txtPatientName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtObjectName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectName.Location = new global::System.Drawing.Point(85, 90);
			this.txtObjectName.Name = "txtObjectName";
			this.txtObjectName.ReadOnly = true;
			this.txtObjectName.Size = new global::System.Drawing.Size(136, 21);
			this.txtObjectName.TabIndex = 572;
			this.txtObjectName.TabStop = false;
			this.txtObjectName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoDT.BackColor = global::System.Drawing.Color.White;
			this.txtSoDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoDT.Location = new global::System.Drawing.Point(7, 14);
			this.txtSoDT.MaxLength = 3;
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.ReadOnly = true;
			this.txtSoDT.Size = new global::System.Drawing.Size(10, 21);
			this.txtSoDT.TabIndex = 571;
			this.txtSoDT.TabStop = false;
			this.txtSoDT.Visible = false;
			this.txtAddress.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtAddress.Location = new global::System.Drawing.Point(85, 66);
			this.txtAddress.Name = "txtAddress";
			this.txtAddress.ReadOnly = true;
			this.txtAddress.Size = new global::System.Drawing.Size(276, 21);
			this.txtAddress.TabIndex = 573;
			this.txtAddress.TabStop = false;
			this.txtAddress.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.Location = new global::System.Drawing.Point(9, 118);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(74, 17);
			this.label26.TabIndex = 578;
			this.label26.Text = "Số BHYT:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.Location = new global::System.Drawing.Point(85, 114);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(187, 21);
			this.txtSoBHYT.TabIndex = 567;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(9, 92);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(74, 17);
			this.label3.TabIndex = 579;
			this.label3.Text = "Đối tượng:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientCode.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(238, 17);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.ReadOnly = true;
			this.txtPatientCode.Size = new global::System.Drawing.Size(123, 23);
			this.txtPatientCode.TabIndex = 566;
			this.txtPatientCode.TabStop = false;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientCode.TextChanged += new global::System.EventHandler(this.txtPatientCode_TextChanged);
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(9, 45);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(74, 17);
			this.label4.TabIndex = 580;
			this.label4.Text = "Họ và tên:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientID.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatientID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientID.Location = new global::System.Drawing.Point(85, 17);
			this.txtPatientID.Name = "txtPatientID";
			this.txtPatientID.ReadOnly = true;
			this.txtPatientID.Size = new global::System.Drawing.Size(69, 21);
			this.txtPatientID.TabIndex = 565;
			this.txtPatientID.TabStop = false;
			this.txtPatientID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientID.TextChanged += new global::System.EventHandler(this.txtPatientID_TextChanged);
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = global::System.Drawing.Color.Black;
			this.label28.Location = new global::System.Drawing.Point(9, 23);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(74, 17);
			this.label28.TabIndex = 574;
			this.label28.Text = "Mã BN :";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(158, 21);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(83, 15);
			this.label1.TabIndex = 581;
			this.label1.Text = "Mã lần khám :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.BackColor = global::System.Drawing.Color.Transparent;
			this.label20.Font = new global::System.Drawing.Font("Arial", 14f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(314, 114);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(12, 21);
			this.label20.TabIndex = 613;
			this.label20.Text = "/";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.Location = new global::System.Drawing.Point(223, 92);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(46, 17);
			this.label23.TabIndex = 615;
			this.label23.Text = "Số ĐT:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.Location = new global::System.Drawing.Point(89, 48);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(10, 13);
			this.label29.TabIndex = 588;
			this.label29.Text = "Số  ĐT:";
			this.label29.Visible = false;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.splitContainer3);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer2.Size = new global::System.Drawing.Size(374, 503);
			this.splitContainer2.SplitterDistance = 324;
			this.splitContainer2.TabIndex = 0;
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer3.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer3.Panel2.Controls.Add(this.grdListDonThuocCu);
			this.splitContainer3.Size = new global::System.Drawing.Size(374, 324);
			this.splitContainer3.SplitterDistance = 145;
			this.splitContainer3.TabIndex = 0;
			this.uiGroupBox2.Controls.Add(this.dtNgayIn);
			this.uiGroupBox2.Controls.Add(this.label30);
			this.uiGroupBox2.Controls.Add(this.dtpCreatedDate);
			this.uiGroupBox2.Controls.Add(this.txtBacsi);
			this.uiGroupBox2.Controls.Add(this.chkNgayTaiKham);
			this.uiGroupBox2.Controls.Add(this.dtNgayKhamLai);
			this.uiGroupBox2.Controls.Add(this.txtKhamLai);
			this.uiGroupBox2.Controls.Add(this.label7);
			this.uiGroupBox2.Controls.Add(this.txtLoiDanBS);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.txtPres_ID);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.label25);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(374, 145);
			this.uiGroupBox2.TabIndex = 3;
			this.uiGroupBox2.Text = "Thông tin đơn thuốc";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayIn.Location = new global::System.Drawing.Point(260, 117);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(101, 21);
			this.dtNgayIn.TabIndex = 579;
			this.dtNgayIn.TabStop = false;
			this.dtNgayIn.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtNgayIn.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label30.Location = new global::System.Drawing.Point(211, 117);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(51, 21);
			this.label30.TabIndex = 580;
			this.label30.Text = "Ngày in:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpCreatedDate.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpCreatedDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpCreatedDate.DropDownCalendar.Name = "";
			this.dtpCreatedDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpCreatedDate.Location = new global::System.Drawing.Point(85, 19);
			this.dtpCreatedDate.Name = "dtpCreatedDate";
			this.dtpCreatedDate.ShowUpDown = true;
			this.dtpCreatedDate.Size = new global::System.Drawing.Size(136, 21);
			this.dtpCreatedDate.TabIndex = 578;
			this.dtpCreatedDate.TabStop = false;
			this.dtpCreatedDate.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtpCreatedDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkNgayTaiKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkNgayTaiKham.Location = new global::System.Drawing.Point(9, 117);
			this.chkNgayTaiKham.Name = "chkNgayTaiKham";
			this.chkNgayTaiKham.Size = new global::System.Drawing.Size(72, 23);
			this.chkNgayTaiKham.TabIndex = 571;
			this.chkNgayTaiKham.Text = "Tái khám";
			this.dtNgayKhamLai.CustomFormat = "dd/MM/yyyy";
			this.dtNgayKhamLai.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayKhamLai.DropDownCalendar.Name = "";
			this.dtNgayKhamLai.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayKhamLai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayKhamLai.Location = new global::System.Drawing.Point(85, 117);
			this.dtNgayKhamLai.Name = "dtNgayKhamLai";
			this.dtNgayKhamLai.ShowUpDown = true;
			this.dtNgayKhamLai.Size = new global::System.Drawing.Size(123, 21);
			this.dtNgayKhamLai.TabIndex = 572;
			this.dtNgayKhamLai.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtNgayKhamLai.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtKhamLai.BackColor = global::System.Drawing.Color.White;
			this.txtKhamLai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhamLai.ForeColor = global::System.Drawing.Color.Black;
			this.txtKhamLai.Location = new global::System.Drawing.Point(85, 92);
			this.txtKhamLai.Name = "txtKhamLai";
			this.txtKhamLai.Size = new global::System.Drawing.Size(276, 21);
			this.txtKhamLai.TabIndex = 570;
			this.txtKhamLai.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(3, 92);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(79, 23);
			this.label7.TabIndex = 577;
			this.label7.Text = "Khám lại :";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoiDanBS.BackColor = global::System.Drawing.Color.White;
			this.txtLoiDanBS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoiDanBS.ForeColor = global::System.Drawing.Color.Black;
			this.txtLoiDanBS.Location = new global::System.Drawing.Point(85, 67);
			this.txtLoiDanBS.Name = "txtLoiDanBS";
			this.txtLoiDanBS.Size = new global::System.Drawing.Size(276, 21);
			this.txtLoiDanBS.TabIndex = 569;
			this.txtLoiDanBS.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label6.Location = new global::System.Drawing.Point(3, 42);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(79, 23);
			this.label6.TabIndex = 576;
			this.label6.Text = "Bs kê đơn :";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(214, 20);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(39, 21);
			this.label5.TabIndex = 575;
			this.label5.Text = "ID";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPres_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPres_ID.Location = new global::System.Drawing.Point(260, 20);
			this.txtPres_ID.Name = "txtPres_ID";
			this.txtPres_ID.ReadOnly = true;
			this.txtPres_ID.Size = new global::System.Drawing.Size(101, 21);
			this.txtPres_ID.TabIndex = 567;
			this.txtPres_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(3, 67);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(79, 23);
			this.label2.TabIndex = 574;
			this.label2.Text = "Lời dặn BS :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label25.Location = new global::System.Drawing.Point(3, 19);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(79, 23);
			this.label25.TabIndex = 573;
			this.label25.Text = "Ngày kê đơn:";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grdListDonThuocCu.AllowDelete = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListDonThuocCu.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdListDonThuocCu_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout2.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdListDonThuocCu_DesignTimeLayout.LayoutString");
			this.grdListDonThuocCu.DesignTimeLayout = gridEXLayout2;
			this.grdListDonThuocCu.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListDonThuocCu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdListDonThuocCu.GroupByBoxVisible = false;
			this.grdListDonThuocCu.Location = new global::System.Drawing.Point(0, 0);
			this.grdListDonThuocCu.Name = "grdListDonThuocCu";
			this.grdListDonThuocCu.Size = new global::System.Drawing.Size(374, 175);
			this.grdListDonThuocCu.TabIndex = 559;
			this.grdListDonThuocCu.TableViewHorizontalScrollIncrement = 21;
			this.grdListDonThuocCu.TabStop = false;
			this.grdListDonThuocCu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdListDonThuocCu.ColumnButtonClick += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdListDonThuocCu_ColumnButtonClick);
			this.uiGroupBox3.Controls.Add(this.pnlChandoanNgoaitru);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(374, 175);
			this.uiGroupBox3.TabIndex = 3;
			this.uiGroupBox3.Text = "Thông tin chẩn đoán";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.pnlChandoanNgoaitru.Controls.Add(this.txtMaBenhphu);
			this.pnlChandoanNgoaitru.Controls.Add(this.label32);
			this.pnlChandoanNgoaitru.Controls.Add(this.label46);
			this.pnlChandoanNgoaitru.Controls.Add(this.label38);
			this.pnlChandoanNgoaitru.Controls.Add(this.grd_ICD);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtMaBenhChinh);
			this.pnlChandoanNgoaitru.Controls.Add(this.cmdSearchBenhChinh);
			this.pnlChandoanNgoaitru.Controls.Add(this.cmdSearchBenhPhu);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtChanDoan);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtTenBenhPhu);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtTenBenhChinh);
			this.pnlChandoanNgoaitru.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlChandoanNgoaitru.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pnlChandoanNgoaitru.Location = new global::System.Drawing.Point(3, 17);
			this.pnlChandoanNgoaitru.Name = "pnlChandoanNgoaitru";
			this.pnlChandoanNgoaitru.Size = new global::System.Drawing.Size(368, 155);
			this.pnlChandoanNgoaitru.TabIndex = 568;
			this.txtMaBenhphu.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtMaBenhphu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhphu.Location = new global::System.Drawing.Point(82, 52);
			this.txtMaBenhphu.Name = "txtMaBenhphu";
			this.txtMaBenhphu.Size = new global::System.Drawing.Size(69, 21);
			this.txtMaBenhphu.TabIndex = 23;
			this.txtMaBenhphu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(5, 27);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(73, 21);
			this.label32.TabIndex = 554;
			this.label32.Text = "Bệnh chính:";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label46.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label46.Location = new global::System.Drawing.Point(5, 2);
			this.label46.Name = "label46";
			this.label46.Size = new global::System.Drawing.Size(73, 21);
			this.label46.TabIndex = 553;
			this.label46.Text = "Chẩn đoán:";
			this.label46.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label38.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label38.Location = new global::System.Drawing.Point(5, 52);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(73, 21);
			this.label38.TabIndex = 555;
			this.label38.Text = "Bệnh phụ:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grd_ICD.AllowDelete = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_ICD.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grd_ICD.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grd_ICD_DesignTimeLayout.LayoutString");
			this.grd_ICD.DesignTimeLayout = gridEXLayout3;
			this.grd_ICD.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grd_ICD.GroupByBoxVisible = false;
			this.grd_ICD.Location = new global::System.Drawing.Point(81, 78);
			this.grd_ICD.Name = "grd_ICD";
			this.grd_ICD.Size = new global::System.Drawing.Size(277, 77);
			this.grd_ICD.TabIndex = 558;
			this.grd_ICD.TableViewHorizontalScrollIncrement = 21;
			this.grd_ICD.TabStop = false;
			this.grd_ICD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtMaBenhChinh.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtMaBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhChinh.Location = new global::System.Drawing.Point(82, 26);
			this.txtMaBenhChinh.Name = "txtMaBenhChinh";
			this.txtMaBenhChinh.Size = new global::System.Drawing.Size(69, 21);
			this.txtMaBenhChinh.TabIndex = 22;
			this.txtMaBenhChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdSearchBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSearchBenhChinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearchBenhChinh.Image");
			this.cmdSearchBenhChinh.Location = new global::System.Drawing.Point(329, 26);
			this.cmdSearchBenhChinh.Name = "cmdSearchBenhChinh";
			this.cmdSearchBenhChinh.Size = new global::System.Drawing.Size(29, 21);
			this.cmdSearchBenhChinh.TabIndex = 556;
			this.cmdSearchBenhChinh.TabStop = false;
			this.cmdSearchBenhChinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSearchBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSearchBenhPhu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearchBenhPhu.Image");
			this.cmdSearchBenhPhu.Location = new global::System.Drawing.Point(329, 52);
			this.cmdSearchBenhPhu.Name = "cmdSearchBenhPhu";
			this.cmdSearchBenhPhu.Size = new global::System.Drawing.Size(29, 21);
			this.cmdSearchBenhPhu.TabIndex = 557;
			this.cmdSearchBenhPhu.TabStop = false;
			this.cmdSearchBenhPhu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtTenBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhPhu.Location = new global::System.Drawing.Point(152, 52);
			this.txtTenBenhPhu.Name = "txtTenBenhPhu";
			this.txtTenBenhPhu.Size = new global::System.Drawing.Size(206, 21);
			this.txtTenBenhPhu.TabIndex = 549;
			this.txtTenBenhPhu.TabStop = false;
			this.txtTenBenhPhu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTenBenhPhu.TextChanged += new global::System.EventHandler(this.txtTenBenhPhu_TextChanged);
			this.txtTenBenhPhu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtTenBenhPhu_KeyDown);
			this.txtTenBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhChinh.Location = new global::System.Drawing.Point(152, 26);
			this.txtTenBenhChinh.Name = "txtTenBenhChinh";
			this.txtTenBenhChinh.Size = new global::System.Drawing.Size(206, 21);
			this.txtTenBenhChinh.TabIndex = 548;
			this.txtTenBenhChinh.TabStop = false;
			this.txtTenBenhChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTenBenhChinh.TextChanged += new global::System.EventHandler(this.txtTenBenhChinh_TextChanged);
			this.txtTenBenhChinh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtTenBenhChinh_KeyDown);
			this.cmdDonThuocDaKe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDonThuocDaKe.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDonThuocDaKe.Image");
			this.cmdDonThuocDaKe.Location = new global::System.Drawing.Point(348, 646);
			this.cmdDonThuocDaKe.Name = "cmdDonThuocDaKe";
			this.cmdDonThuocDaKe.Size = new global::System.Drawing.Size(10, 29);
			this.cmdDonThuocDaKe.TabIndex = 505;
			this.cmdDonThuocDaKe.TabStop = false;
			this.cmdDonThuocDaKe.Text = "&Đơn đã kê";
			this.cmdDonThuocDaKe.Visible = false;
			this.cmdMauDonThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdMauDonThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdMauDonThuoc.Image");
			this.cmdMauDonThuoc.Location = new global::System.Drawing.Point(348, 638);
			this.cmdMauDonThuoc.Name = "cmdMauDonThuoc";
			this.cmdMauDonThuoc.Size = new global::System.Drawing.Size(10, 29);
			this.cmdMauDonThuoc.TabIndex = 504;
			this.cmdMauDonThuoc.TabStop = false;
			this.cmdMauDonThuoc.Text = "&Mẫu đơn thuốc";
			this.cmdMauDonThuoc.Visible = false;
			this.pnlPrint.Controls.Add(this.chkAskbeforeDeletedrug);
			this.pnlPrint.Controls.Add(this.cboLaserPrinters);
			this.pnlPrint.Controls.Add(this.chkSaveAndPrint);
			this.pnlPrint.Controls.Add(this.cboPrintPreview);
			this.pnlPrint.Controls.Add(this.label22);
			this.pnlPrint.Controls.Add(this.cboA4);
			this.pnlPrint.Controls.Add(this.label19);
			this.pnlPrint.Controls.Add(this.vbLine5);
			this.pnlPrint.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlPrint.Location = new global::System.Drawing.Point(0, 0);
			this.pnlPrint.Name = "pnlPrint";
			this.pnlPrint.Size = new global::System.Drawing.Size(1006, 239);
			this.pnlPrint.TabIndex = 546;
			this.chkAskbeforeDeletedrug.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkAskbeforeDeletedrug.Location = new global::System.Drawing.Point(91, 86);
			this.chkAskbeforeDeletedrug.Name = "chkAskbeforeDeletedrug";
			this.chkAskbeforeDeletedrug.Size = new global::System.Drawing.Size(266, 23);
			this.chkAskbeforeDeletedrug.TabIndex = 545;
			this.chkAskbeforeDeletedrug.TabStop = false;
			this.chkAskbeforeDeletedrug.Text = "Luôn hỏi người dùng khi xóa thuốc?";
			this.chkAskbeforeDeletedrug.Visible = false;
			this.cboLaserPrinters.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLaserPrinters.FormattingEnabled = true;
			this.cboLaserPrinters.Location = new global::System.Drawing.Point(91, 30);
			this.cboLaserPrinters.Name = "cboLaserPrinters";
			this.cboLaserPrinters.Size = new global::System.Drawing.Size(266, 23);
			this.cboLaserPrinters.TabIndex = 542;
			this.chkSaveAndPrint.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSaveAndPrint.Location = new global::System.Drawing.Point(91, 126);
			this.chkSaveAndPrint.Name = "chkSaveAndPrint";
			this.chkSaveAndPrint.Size = new global::System.Drawing.Size(266, 18);
			this.chkSaveAndPrint.TabIndex = 451;
			this.chkSaveAndPrint.TabStop = false;
			this.chkSaveAndPrint.Text = "&In ngay sau khi thêm mới hoặc cập nhật";
			this.chkSaveAndPrint.Visible = false;
			this.cboPrintPreview.BackColor = global::System.Drawing.Color.White;
			this.cboPrintPreview.BorderStyle = global::Janus.Windows.UI.BorderStyle.Sunken;
			this.cboPrintPreview.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPrintPreview.Font = new global::System.Drawing.Font("Arial", 9f);
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Xem trước khi in";
			uicomboBoxItem4.Value = "0";
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "In ngay";
			uicomboBoxItem5.Value = "1";
			this.cboPrintPreview.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5
			});
			this.cboPrintPreview.Location = new global::System.Drawing.Point(148, 57);
			this.cboPrintPreview.Name = "cboPrintPreview";
			this.cboPrintPreview.Size = new global::System.Drawing.Size(210, 21);
			this.cboPrintPreview.TabIndex = 541;
			this.cboPrintPreview.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label22.Location = new global::System.Drawing.Point(11, 57);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(74, 21);
			this.label22.TabIndex = 539;
			this.label22.Text = "Khổ giấy";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboA4.BackColor = global::System.Drawing.Color.White;
			this.cboA4.BorderStyle = global::Janus.Windows.UI.BorderStyle.Sunken;
			this.cboA4.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboA4.Font = new global::System.Drawing.Font("Arial", 9f);
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "A4";
			uicomboBoxItem6.Value = "A4";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "A5";
			uicomboBoxItem7.Value = "A5";
			this.cboA4.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem6,
				uicomboBoxItem7
			});
			this.cboA4.Location = new global::System.Drawing.Point(91, 57);
			this.cboA4.Name = "cboA4";
			this.cboA4.Size = new global::System.Drawing.Size(55, 21);
			this.cboA4.TabIndex = 540;
			this.cboA4.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.label19.AutoSize = true;
			this.label19.Location = new global::System.Drawing.Point(3, 34);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(76, 15);
			this.label19.TabIndex = 543;
			this.label19.Text = "Chọn máy in";
			this.errorProvider1.ContainerControl = this;
			this.uiTabPage1.Controls.Add(this.panel2);
			this.uiTabPage1.Controls.Add(this.panel1);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(1039, 645);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Kê đơn thuốc cho bệnh nhân";
			this.uiTabPage2.Controls.Add(this.pnlPrint);
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(1006, 645);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Cấu hình";
			this.txtDonThuocMau._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDonThuocMau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonThuocMau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDonThuocMau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDonThuocMau.AutoCompleteList");
			this.txtDonThuocMau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDonThuocMau.CaseSensitive = false;
			this.txtDonThuocMau.CompareNoID = true;
			this.txtDonThuocMau.DefaultCode = "-1";
			this.txtDonThuocMau.DefaultID = "-1";
			this.txtDonThuocMau.Drug_ID = null;
			this.txtDonThuocMau.ExtraWidth = 0;
			this.txtDonThuocMau.FillValueAfterSelect = false;
			this.txtDonThuocMau.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDonThuocMau.Location = new global::System.Drawing.Point(92, 35);
			this.txtDonThuocMau.MaxHeight = 150;
			this.txtDonThuocMau.MinTypedCharacters = 2;
			this.txtDonThuocMau.MyCode = "-1";
			this.txtDonThuocMau.MyID = "-1";
			this.txtDonThuocMau.MyText = "";
			this.txtDonThuocMau.Name = "txtDonThuocMau";
			this.txtDonThuocMau.RaiseEvent = false;
			this.txtDonThuocMau.RaiseEventEnter = true;
			this.txtDonThuocMau.RaiseEventEnterWhenEmpty = false;
			this.txtDonThuocMau.SelectedIndex = -1;
			this.txtDonThuocMau.Size = new global::System.Drawing.Size(337, 21);
			this.txtDonThuocMau.splitChar = '@';
			this.txtDonThuocMau.splitCharIDAndCode = '#';
			this.txtDonThuocMau.TabIndex = 610;
			this.txtDonThuocMau.TabStop = false;
			this.txtDonThuocMau.TakeCode = true;
			this.txtDonThuocMau.txtMyCode = null;
			this.txtDonThuocMau.txtMyCode_Edit = null;
			this.txtDonThuocMau.txtMyID = null;
			this.txtDonThuocMau.txtMyID_Edit = null;
			this.txtDonThuocMau.txtMyName = null;
			this.txtDonThuocMau.txtMyName_Edit = null;
			this.txtDonThuocMau.txtNext = null;
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.Location = new global::System.Drawing.Point(92, 81);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.None;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(87, 21);
			this.txtSoluong.TabIndex = 568;
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSoluong.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoluong_KeyDown);
			this.txtCachDung._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtCachDung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCachDung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtCachDung.AddValues = true;
			this.txtCachDung.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtCachDung.AutoCompleteList");
			this.txtCachDung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCachDung.CaseSensitive = false;
			this.txtCachDung.CompareNoID = true;
			this.txtCachDung.DefaultCode = "-1";
			this.txtCachDung.DefaultID = "-1";
			this.txtCachDung.Drug_ID = null;
			this.txtCachDung.ExtraWidth = 0;
			this.txtCachDung.FillValueAfterSelect = false;
			this.txtCachDung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCachDung.LOAI_DANHMUC = "CDDT";
			this.txtCachDung.Location = new global::System.Drawing.Point(92, 127);
			this.txtCachDung.MaxHeight = 150;
			this.txtCachDung.MinTypedCharacters = 2;
			this.txtCachDung.MyCode = "-1";
			this.txtCachDung.MyID = "-1";
			this.txtCachDung.Name = "txtCachDung";
			this.txtCachDung.RaiseEvent = false;
			this.txtCachDung.RaiseEventEnter = false;
			this.txtCachDung.RaiseEventEnterWhenEmpty = false;
			this.txtCachDung.SelectedIndex = -1;
			this.txtCachDung.Size = new global::System.Drawing.Size(187, 21);
			this.txtCachDung.splitChar = '@';
			this.txtCachDung.splitCharIDAndCode = '#';
			this.txtCachDung.TabIndex = 573;
			this.txtCachDung.TakeCode = false;
			this.txtCachDung.txtMyCode = null;
			this.txtCachDung.txtMyCode_Edit = null;
			this.txtCachDung.txtMyID = null;
			this.txtCachDung.txtMyID_Edit = null;
			this.txtCachDung.txtMyName = null;
			this.txtCachDung.txtMyName_Edit = null;
			this.txtCachDung.txtNext = null;
			this.txtdrug._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtdrug._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdrug.AllowedSelectPrice = false;
			this.txtdrug.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtdrug.AutoCompleteList");
			this.txtdrug.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtdrug.CaseSensitive = false;
			this.txtdrug.CompareNoID = true;
			this.txtdrug.DefaultCode = "-1";
			this.txtdrug.DefaultID = "-1";
			this.txtdrug.Drug_ID = null;
			this.txtdrug.ExtraWidth = 200;
			this.txtdrug.ExtraWidth_Pre = 200;
			this.txtdrug.FillValueAfterSelect = true;
			this.txtdrug.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdrug.GridView = false;
			this.txtdrug.Location = new global::System.Drawing.Point(92, 58);
			this.txtdrug.MaxHeight = 300;
			this.txtdrug.MinTypedCharacters = 2;
			this.txtdrug.MyCode = "-1";
			this.txtdrug.MyID = "-1";
			this.txtdrug.MyText = "";
			this.txtdrug.Name = "txtdrug";
			this.txtdrug.RaiseEvent = false;
			this.txtdrug.RaiseEventEnter = true;
			this.txtdrug.RaiseEventEnterWhenEmpty = false;
			this.txtdrug.SelectedIndex = -1;
			this.txtdrug.Size = new global::System.Drawing.Size(337, 21);
			this.txtdrug.splitChar = '@';
			this.txtdrug.splitCharIDAndCode = '#';
			this.txtdrug.TabIndex = 566;
			this.txtdrug.TakeCode = false;
			this.txtdrug.txtMyCode = null;
			this.txtdrug.txtMyCode_Edit = null;
			this.txtdrug.txtMyID = null;
			this.txtdrug.txtMyID_Edit = null;
			this.txtdrug.txtMyName = null;
			this.txtdrug.txtMyName_Edit = null;
			this.txtdrug.txtNext = null;
			this.txtBacsi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBacsi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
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
			this.txtBacsi.Location = new global::System.Drawing.Point(85, 43);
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
			this.txtBacsi.Size = new global::System.Drawing.Size(276, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 568;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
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
			this.txtChanDoan.Location = new global::System.Drawing.Point(82, 3);
			this.txtChanDoan.MaxHeight = -1;
			this.txtChanDoan.MinTypedCharacters = 2;
			this.txtChanDoan.MyCode = "-1";
			this.txtChanDoan.MyID = "-1";
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.RaiseEvent = false;
			this.txtChanDoan.RaiseEventEnter = false;
			this.txtChanDoan.RaiseEventEnterWhenEmpty = false;
			this.txtChanDoan.SelectedIndex = -1;
			this.txtChanDoan.Size = new global::System.Drawing.Size(276, 21);
			this.txtChanDoan.splitChar = '@';
			this.txtChanDoan.splitCharIDAndCode = '#';
			this.txtChanDoan.TabIndex = 21;
			this.txtChanDoan.TakeCode = false;
			this.txtChanDoan.txtMyCode = null;
			this.txtChanDoan.txtMyCode_Edit = null;
			this.txtChanDoan.txtMyID = null;
			this.txtChanDoan.txtMyID_Edit = null;
			this.txtChanDoan.txtMyName = null;
			this.txtChanDoan.txtMyName_Edit = null;
			this.txtChanDoan.txtNext = null;
			this.vbLine5._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine5.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine5.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine5.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine5.Location = new global::System.Drawing.Point(6, 4);
			this.vbLine5.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine5.Name = "vbLine5";
			this.vbLine5.Size = new global::System.Drawing.Size(361, 22);
			this.vbLine5.TabIndex = 544;
			this.vbLine5.TabStop = false;
			this.vbLine5.YourText = "Cấu hình in đơn thuốc";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1041, 692);
			base.Controls.Add(this.tabKeDonThuoc);
			base.Controls.Add(this.StatusBar);
			base.Controls.Add(this.cmdCauHinh);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_KCB_KE_DONTHUOC";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Kê đơn thuốc";
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabKeDonThuoc).EndInit();
			this.tabKeDonThuoc.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.splitContainer4.Panel1.ResumeLayout(false);
			this.splitContainer4.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).EndInit();
			this.splitContainer4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpkedon).EndInit();
			this.grpkedon.ResumeLayout(false);
			this.grpkedon.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			this.panel4.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListDonThuocCu).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.pnlChandoanNgoaitru.ResumeLayout(false);
			this.pnlChandoanNgoaitru.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).EndInit();
			this.pnlPrint.ResumeLayout(false);
			this.pnlPrint.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.uiTabPage1.ResumeLayout(false);
			this.uiTabPage2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400293D RID: 10557
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400293E RID: 10558
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400293F RID: 10559
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04002940 RID: 10560
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelele;

		// Token: 0x04002941 RID: 10561
		private global::System.Windows.Forms.ToolStripMenuItem mnuThuoctutuc;

		// Token: 0x04002942 RID: 10562
		private global::Janus.Windows.UI.Tab.UITab tabKeDonThuoc;

		// Token: 0x04002943 RID: 10563
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04002944 RID: 10564
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002945 RID: 10565
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04002946 RID: 10566
		private global::Janus.Windows.EditControls.UICheckBox chkHienthithuoctheonhom;

		// Token: 0x04002947 RID: 10567
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04002948 RID: 10568
		internal global::Janus.Windows.EditControls.UIButton cmdPrintPres;

		// Token: 0x04002949 RID: 10569
		internal global::Janus.Windows.EditControls.UIButton cmdSavePres;

		// Token: 0x0400294A RID: 10570
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400294B RID: 10571
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400294C RID: 10572
		private global::Janus.Windows.EditControls.UIButton cmdDonThuocDaKe;

		// Token: 0x0400294D RID: 10573
		private global::Janus.Windows.EditControls.UIButton cmdMauDonThuoc;

		// Token: 0x0400294E RID: 10574
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x0400294F RID: 10575
		private global::System.Windows.Forms.Panel pnlPrint;

		// Token: 0x04002950 RID: 10576
		private global::Janus.Windows.EditControls.UICheckBox chkAskbeforeDeletedrug;

		// Token: 0x04002951 RID: 10577
		private global::VNS.UCs.VBLine vbLine5;

		// Token: 0x04002952 RID: 10578
		private global::System.Windows.Forms.ComboBox cboLaserPrinters;

		// Token: 0x04002953 RID: 10579
		private global::Janus.Windows.EditControls.UICheckBox chkSaveAndPrint;

		// Token: 0x04002954 RID: 10580
		private global::Janus.Windows.EditControls.UIComboBox cboPrintPreview;

		// Token: 0x04002955 RID: 10581
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04002956 RID: 10582
		private global::Janus.Windows.EditControls.UIComboBox cboA4;

		// Token: 0x04002957 RID: 10583
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04002958 RID: 10584
		private global::Janus.Windows.UI.StatusBar.UIStatusBar StatusBar;

		// Token: 0x04002959 RID: 10585
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x0400295A RID: 10586
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x0400295B RID: 10587
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400295C RID: 10588
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x0400295D RID: 10589
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400295E RID: 10590
		internal global::System.Windows.Forms.Label label29;

		// Token: 0x0400295F RID: 10591
		internal global::System.Windows.Forms.Label lblphantramdauthe;

		// Token: 0x04002960 RID: 10592
		internal global::System.Windows.Forms.Label label33;

		// Token: 0x04002961 RID: 10593
		private global::Janus.Windows.GridEX.EditControls.EditBox txtptramdauthe;

		// Token: 0x04002962 RID: 10594
		internal global::System.Windows.Forms.Label label24;

		// Token: 0x04002963 RID: 10595
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdiachiBhyt;

		// Token: 0x04002964 RID: 10596
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHYT;

		// Token: 0x04002965 RID: 10597
		public global::Janus.Windows.GridEX.EditControls.EditBox txtYearBirth;

		// Token: 0x04002966 RID: 10598
		internal global::System.Windows.Forms.Label label28;

		// Token: 0x04002967 RID: 10599
		internal global::System.Windows.Forms.Label label27;

		// Token: 0x04002968 RID: 10600
		public global::Janus.Windows.GridEX.EditControls.EditBox txtSex;

		// Token: 0x04002969 RID: 10601
		public global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x0400296A RID: 10602
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectName;

		// Token: 0x0400296B RID: 10603
		internal global::System.Windows.Forms.TextBox txtSoDT;

		// Token: 0x0400296C RID: 10604
		private global::Janus.Windows.GridEX.EditControls.EditBox txtAddress;

		// Token: 0x0400296D RID: 10605
		internal global::System.Windows.Forms.Label label26;

		// Token: 0x0400296E RID: 10606
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x0400296F RID: 10607
		internal global::System.Windows.Forms.Label label1;

		// Token: 0x04002970 RID: 10608
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04002971 RID: 10609
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;

		// Token: 0x04002972 RID: 10610
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04002973 RID: 10611
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatientID;

		// Token: 0x04002974 RID: 10612
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04002975 RID: 10613
		private global::System.Windows.Forms.Panel pnlChandoanNgoaitru;

		// Token: 0x04002976 RID: 10614
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhphu;

		// Token: 0x04002977 RID: 10615
		private global::System.Windows.Forms.Label label32;

		// Token: 0x04002978 RID: 10616
		private global::System.Windows.Forms.Label label46;

		// Token: 0x04002979 RID: 10617
		private global::System.Windows.Forms.Label label38;

		// Token: 0x0400297A RID: 10618
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhChinh;

		// Token: 0x0400297B RID: 10619
		private global::Janus.Windows.GridEX.GridEX grd_ICD;

		// Token: 0x0400297C RID: 10620
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhChinh;

		// Token: 0x0400297D RID: 10621
		private global::Janus.Windows.EditControls.UIButton cmdSearchBenhChinh;

		// Token: 0x0400297E RID: 10622
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhPhu;

		// Token: 0x0400297F RID: 10623
		private global::Janus.Windows.EditControls.UIButton cmdSearchBenhPhu;

		// Token: 0x04002980 RID: 10624
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtChanDoan;

		// Token: 0x04002981 RID: 10625
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04002982 RID: 10626
		internal global::System.Windows.Forms.Label label23;

		// Token: 0x04002983 RID: 10627
		private global::Janus.Windows.GridEX.EditControls.EditBox editBox1;

		// Token: 0x04002984 RID: 10628
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x04002985 RID: 10629
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002986 RID: 10630
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x04002987 RID: 10631
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04002988 RID: 10632
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpCreatedDate;

		// Token: 0x04002989 RID: 10633
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;

		// Token: 0x0400298A RID: 10634
		private global::Janus.Windows.EditControls.UICheckBox chkNgayTaiKham;

		// Token: 0x0400298B RID: 10635
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayKhamLai;

		// Token: 0x0400298C RID: 10636
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhamLai;

		// Token: 0x0400298D RID: 10637
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x0400298E RID: 10638
		private global::Janus.Windows.GridEX.EditControls.EditBox txtLoiDanBS;

		// Token: 0x0400298F RID: 10639
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04002990 RID: 10640
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04002991 RID: 10641
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPres_ID;

		// Token: 0x04002992 RID: 10642
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x04002993 RID: 10643
		internal global::System.Windows.Forms.Label label25;

		// Token: 0x04002994 RID: 10644
		private global::Janus.Windows.GridEX.GridEX grdListDonThuocCu;

		// Token: 0x04002995 RID: 10645
		private global::System.Windows.Forms.SplitContainer splitContainer4;

		// Token: 0x04002996 RID: 10646
		private global::Janus.Windows.EditControls.UIGroupBox grpkedon;

		// Token: 0x04002997 RID: 10647
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonViDung;

		// Token: 0x04002998 RID: 10648
		private global::Janus.Windows.EditControls.UIButton cmdLuuchidan;

		// Token: 0x04002999 RID: 10649
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonvichiaBut;

		// Token: 0x0400299A RID: 10650
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSobutconlai;

		// Token: 0x0400299B RID: 10651
		internal global::System.Windows.Forms.Label label34;

		// Token: 0x0400299C RID: 10652
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x0400299D RID: 10653
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x0400299E RID: 10654
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTinhchat;

		// Token: 0x0400299F RID: 10655
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioihanke;

		// Token: 0x040029A0 RID: 10656
		private global::Janus.Windows.EditControls.UICheckBox chkAdditional;

		// Token: 0x040029A1 RID: 10657
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtCachDung;

		// Token: 0x040029A2 RID: 10658
		internal global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040029A3 RID: 10659
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x040029A4 RID: 10660
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBietduoc;

		// Token: 0x040029A5 RID: 10661
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdrugtypeCode;

		// Token: 0x040029A6 RID: 10662
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChiDanDungThuoc;

		// Token: 0x040029A7 RID: 10663
		internal global::System.Windows.Forms.Label label10;

		// Token: 0x040029A8 RID: 10664
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChiDanThem;

		// Token: 0x040029A9 RID: 10665
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x040029AA RID: 10666
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtdrug;

		// Token: 0x040029AB RID: 10667
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x040029AC RID: 10668
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSolan;

		// Token: 0x040029AD RID: 10669
		internal global::System.Windows.Forms.Label label18;

		// Token: 0x040029AE RID: 10670
		internal global::System.Windows.Forms.Label label21;

		// Token: 0x040029AF RID: 10671
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040029B0 RID: 10672
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtExpire_Date;

		// Token: 0x040029B1 RID: 10673
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoLuongDung;

		// Token: 0x040029B2 RID: 10674
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonViTinh;

		// Token: 0x040029B3 RID: 10675
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDrug_Name;

		// Token: 0x040029B4 RID: 10676
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x040029B5 RID: 10677
		internal global::System.Windows.Forms.Label label31;

		// Token: 0x040029B6 RID: 10678
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDrugID;

		// Token: 0x040029B7 RID: 10679
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTonKho;

		// Token: 0x040029B8 RID: 10680
		internal global::System.Windows.Forms.Label label12;

		// Token: 0x040029B9 RID: 10681
		internal global::System.Windows.Forms.Label label14;

		// Token: 0x040029BA RID: 10682
		internal global::System.Windows.Forms.Label label17;

		// Token: 0x040029BB RID: 10683
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSurcharge;

		// Token: 0x040029BC RID: 10684
		internal global::System.Windows.Forms.Label label13;

		// Token: 0x040029BD RID: 10685
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPrice;

		// Token: 0x040029BE RID: 10686
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x040029BF RID: 10687
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown nmrQuantity;

		// Token: 0x040029C0 RID: 10688
		internal global::System.Windows.Forms.Label label11;

		// Token: 0x040029C1 RID: 10689
		private global::Janus.Windows.GridEX.EditControls.EditBox txttenloaithuoc;

		// Token: 0x040029C2 RID: 10690
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x040029C3 RID: 10691
		private global::Janus.Windows.EditControls.UIComboBox cboStock;

		// Token: 0x040029C4 RID: 10692
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtDonThuocMau;

		// Token: 0x040029C5 RID: 10693
		internal global::System.Windows.Forms.Label lbldonthuocmau;

		// Token: 0x040029C6 RID: 10694
		private global::System.Windows.Forms.ProgressBar prgBar;

		// Token: 0x040029C7 RID: 10695
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpngaybatdau;

		// Token: 0x040029C8 RID: 10696
		internal global::System.Windows.Forms.Label lblngaybatdau;

		// Token: 0x040029C9 RID: 10697
		internal global::System.Windows.Forms.Label lblngayketthuc;

		// Token: 0x040029CA RID: 10698
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpngayketthuc;
	}
}
