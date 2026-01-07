namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000C8 RID: 200
	public partial class frm_KCB_KeVacxin_Tiemchung : global::System.Windows.Forms.Form
	{
		// Token: 0x06001196 RID: 4502 RVA: 0x0021C2FC File Offset: 0x0021A4FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0021C334 File Offset: 0x0021A534
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_KCB_KeVacxin_Tiemchung));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDelele = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuThuoctutuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintPres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSavePres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.txtdrug = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.chkHienthithuoctheonhom = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtDrugID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDrug_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.StatusBar = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.tabKeDonThuoc = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.cmdKecongtiem = new global::Janus.Windows.EditControls.UIButton();
			this.pnlKedon = new global::System.Windows.Forms.Panel();
			this.txtVitritiem = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtNguoitiem = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkMuithu = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtLydotiem = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label42 = new global::System.Windows.Forms.Label();
			this.txtLoaivacxin = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label41 = new global::System.Windows.Forms.Label();
			this.label39 = new global::System.Windows.Forms.Label();
			this.label36 = new global::System.Windows.Forms.Label();
			this.txtLieuluong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpHennhaclai = new global::System.Windows.Forms.DateTimePicker();
			this.label37 = new global::System.Windows.Forms.Label();
			this.txtMuithu = new global::System.Windows.Forms.TextBox();
			this.txtDonViDung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.label31 = new global::System.Windows.Forms.Label();
			this.txtTonKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboStock = new global::System.Windows.Forms.ComboBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			this.chkHennhaclai = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.dtpCreatedDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.txtDonvichiaBut = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.nmrQuantity = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.txtSobutconlai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtTinhchat = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label34 = new global::System.Windows.Forms.Label();
			this.txtGioihanke = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtSoLuongDung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtSolan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtCachDung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtChiDanThem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtChiDanDungThuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPrice = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtSurcharge = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBietduoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtdrugtypeCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtExpire_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.pnlChandoanNgoaitru = new global::System.Windows.Forms.Panel();
			this.vbLine4 = new global::VNS.UCs.VBLine();
			this.txtMaBenhphu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label32 = new global::System.Windows.Forms.Label();
			this.label46 = new global::System.Windows.Forms.Label();
			this.label38 = new global::System.Windows.Forms.Label();
			this.txtTenBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grd_ICD = new global::Janus.Windows.GridEX.GridEX();
			this.txtMaBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSearchBenhChinh = new global::Janus.Windows.EditControls.UIButton();
			this.txtTenBenhPhu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSearchBenhPhu = new global::Janus.Windows.EditControls.UIButton();
			this.txtChanDoan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblphantramdauthe = new global::System.Windows.Forms.Label();
			this.label33 = new global::System.Windows.Forms.Label();
			this.txtptramdauthe = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label24 = new global::System.Windows.Forms.Label();
			this.txtdiachiBhyt = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.cmdDonThuocDaKe = new global::Janus.Windows.EditControls.UIButton();
			this.txtYearBirth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdMauDonThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.label28 = new global::System.Windows.Forms.Label();
			this.chkNgayTaiKham = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkAdditional = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtNgayKhamLai = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label27 = new global::System.Windows.Forms.Label();
			this.txtKhamLai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSex = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtLoiDanBS = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtObjectName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtSoDT = new global::System.Windows.Forms.TextBox();
			this.txtPres_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtAddress = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtPatientID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label30 = new global::System.Windows.Forms.Label();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.label29 = new global::System.Windows.Forms.Label();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlPrint = new global::System.Windows.Forms.Panel();
			this.chkAskbeforeDeletedrug = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine5 = new global::VNS.UCs.VBLine();
			this.cboLaserPrinters = new global::System.Windows.Forms.ComboBox();
			this.chkSaveAndPrint = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboPrintPreview = new global::Janus.Windows.EditControls.UIComboBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.cboA4 = new global::Janus.Windows.EditControls.UIComboBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.txtMota = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.tabKeDonThuoc).BeginInit();
			this.tabKeDonThuoc.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel4.SuspendLayout();
			this.pnlKedon.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.pnlChandoanNgoaitru.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).BeginInit();
			this.uiTabPage2.SuspendLayout();
			this.pnlPrint.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripMenuItem2,
				this.mnuDelele,
				this.toolStripMenuItem1,
				this.mnuThuoctutuc,
				this.toolStripMenuItem3
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(218, 66);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new global::System.Drawing.Size(214, 6);
			this.mnuDelele.Name = "mnuDelele";
			this.mnuDelele.Size = new global::System.Drawing.Size(217, 22);
			this.mnuDelele.Text = "Xóa thuốc";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(214, 6);
			this.mnuThuoctutuc.Name = "mnuThuoctutuc";
			this.mnuThuoctutuc.Size = new global::System.Drawing.Size(217, 22);
			this.mnuThuoctutuc.Text = "Chuyển thành thuốc tự túc";
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new global::System.Drawing.Size(214, 6);
			this.toolTip1.IsBalloon = true;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.Location = new global::System.Drawing.Point(301, 6);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(104, 29);
			this.cmdDelete.TabIndex = 8;
			this.cmdDelete.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdDelete, "Chọn các thuốc cần xóa trước khi thực hiện xóa. Hãy chẵc chắn các thuốc trước khi xóa !");
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrintPres.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintPres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintPres.Image");
			this.cmdPrintPres.Location = new global::System.Drawing.Point(193, 6);
			this.cmdPrintPres.Name = "cmdPrintPres";
			this.cmdPrintPres.Size = new global::System.Drawing.Size(104, 29);
			this.cmdPrintPres.TabIndex = 7;
			this.cmdPrintPres.Text = "In(Ctrl+P)";
			this.toolTip1.SetToolTip(this.cmdPrintPres, "Nhấn vào đây để in đơn thuốc");
			this.cmdPrintPres.ToolTipText = "In thông tin đơn thuốc";
			this.cmdPrintPres.Visible = false;
			this.cmdPrintPres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSavePres.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSavePres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSavePres.Image");
			this.cmdSavePres.Location = new global::System.Drawing.Point(409, 6);
			this.cmdSavePres.Name = "cmdSavePres";
			this.cmdSavePres.Size = new global::System.Drawing.Size(104, 29);
			this.cmdSavePres.TabIndex = 6;
			this.cmdSavePres.Text = "Ghi(Ctrl+S)";
			this.toolTip1.SetToolTip(this.cmdSavePres, "Nhấn vào đây để lưu đơn thuốc");
			this.cmdSavePres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(517, 6);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(104, 29);
			this.cmdExit.TabIndex = 8;
			this.cmdExit.Text = "Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để thoát khỏi chức năng");
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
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
			this.txtdrug.Location = new global::System.Drawing.Point(93, 56);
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
			this.txtdrug.Size = new global::System.Drawing.Size(282, 21);
			this.txtdrug.splitChar = '@';
			this.txtdrug.splitCharIDAndCode = '#';
			this.txtdrug.TabIndex = 1;
			this.txtdrug.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtdrug, "Gõ bất kỳ thông tin gì liên quan đến thuốc để tìm thuốc cần kê đơn");
			this.txtdrug.txtMyCode = null;
			this.txtdrug.txtMyCode_Edit = null;
			this.txtdrug.txtMyID = null;
			this.txtdrug.txtMyID_Edit = null;
			this.txtdrug.txtMyName = null;
			this.txtdrug.txtMyName_Edit = null;
			this.txtdrug.txtNext = null;
			this.cmdAddDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(457, 200);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(166, 32);
			this.cmdAddDetail.TabIndex = 13;
			this.cmdAddDetail.Text = "Chấp nhận";
			this.toolTip1.SetToolTip(this.cmdAddDetail, "Nhấn vào đây để thêm thuốc đang chọn vào chi tiết đơn thuốc");
			this.cmdAddDetail.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.grdPresDetail.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(0, 254);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPresDetail.Size = new global::System.Drawing.Size(632, 383);
			this.grdPresDetail.TabIndex = 548;
			this.toolTip1.SetToolTip(this.grdPresDetail, "Chi tiết đơn thuốc");
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdPresDetail.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.chkHienthithuoctheonhom.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkHienthithuoctheonhom.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthithuoctheonhom.Location = new global::System.Drawing.Point(93, 205);
			this.chkHienthithuoctheonhom.Name = "chkHienthithuoctheonhom";
			this.chkHienthithuoctheonhom.Size = new global::System.Drawing.Size(176, 23);
			this.chkHienthithuoctheonhom.TabIndex = 546;
			this.chkHienthithuoctheonhom.TabStop = false;
			this.chkHienthithuoctheonhom.Text = "Hiển thị Vắcxin theo nhóm?";
			this.chkHienthithuoctheonhom.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtDrugID.ButtonFont = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold);
			this.txtDrugID.Enabled = false;
			this.txtDrugID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugID.Location = new global::System.Drawing.Point(79, 180);
			this.txtDrugID.Name = "txtDrugID";
			this.txtDrugID.Size = new global::System.Drawing.Size(85, 21);
			this.txtDrugID.TabIndex = 4;
			this.txtDrugID.TabStop = false;
			this.txtDrugID.Visible = false;
			this.txtDrug_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrug_Name.Location = new global::System.Drawing.Point(195, 178);
			this.txtDrug_Name.Name = "txtDrug_Name";
			this.txtDrug_Name.ReadOnly = true;
			this.txtDrug_Name.Size = new global::System.Drawing.Size(10, 21);
			this.txtDrug_Name.TabIndex = 3;
			this.txtDrug_Name.TabStop = false;
			this.txtDrug_Name.Visible = false;
			this.StatusBar.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.StatusBar.Location = new global::System.Drawing.Point(0, 707);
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
			uistatusBarPanel2.Text = "Ctrl+A: Thêm vắc xin";
			uistatusBarPanel2.Width = 137;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+S: Lưu đơn";
			uistatusBarPanel3.Width = 111;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F4: In đơn ";
			uistatusBarPanel4.Width = 80;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "F2: Quay lại ô tìm kiếm";
			uistatusBarPanel5.Width = 152;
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
			this.StatusBar.Size = new global::System.Drawing.Size(1008, 23);
			this.StatusBar.TabIndex = 519;
			this.StatusBar.TabStop = false;
			this.StatusBar.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(967, 707);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(41, 23);
			this.cmdCauHinh.TabIndex = 520;
			this.cmdCauHinh.TabStop = false;
			this.tabKeDonThuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabKeDonThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabKeDonThuoc.Location = new global::System.Drawing.Point(0, 0);
			this.tabKeDonThuoc.Name = "tabKeDonThuoc";
			this.tabKeDonThuoc.Size = new global::System.Drawing.Size(1008, 707);
			this.tabKeDonThuoc.TabIndex = 521;
			this.tabKeDonThuoc.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1,
				this.uiTabPage2
			});
			this.tabKeDonThuoc.TabStop = false;
			this.tabKeDonThuoc.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage1.Controls.Add(this.panel2);
			this.uiTabPage1.Controls.Add(this.panel1);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(1006, 683);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Kê đơn thuốc cho bệnh nhân";
			this.panel2.Controls.Add(this.grdPresDetail);
			this.panel2.Controls.Add(this.panel4);
			this.panel2.Controls.Add(this.pnlKedon);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(374, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(632, 683);
			this.panel2.TabIndex = 5;
			this.panel4.Controls.Add(this.cmdKecongtiem);
			this.panel4.Controls.Add(this.cmdDelete);
			this.panel4.Controls.Add(this.cmdPrintPres);
			this.panel4.Controls.Add(this.cmdSavePres);
			this.panel4.Controls.Add(this.cmdExit);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel4.Location = new global::System.Drawing.Point(0, 637);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(632, 46);
			this.panel4.TabIndex = 547;
			this.cmdKecongtiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKecongtiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdKecongtiem.Image");
			this.cmdKecongtiem.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdKecongtiem.ImageVerticalAlignment = global::Janus.Windows.EditControls.ImageVerticalAlignment.Near;
			this.cmdKecongtiem.Location = new global::System.Drawing.Point(3, 6);
			this.cmdKecongtiem.Name = "cmdKecongtiem";
			this.cmdKecongtiem.Size = new global::System.Drawing.Size(129, 29);
			this.cmdKecongtiem.TabIndex = 590;
			this.cmdKecongtiem.Text = "&Kê công tiêm";
			this.cmdKecongtiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.pnlKedon.Controls.Add(this.txtMota);
			this.pnlKedon.Controls.Add(this.txtVitritiem);
			this.pnlKedon.Controls.Add(this.txtNguoitiem);
			this.pnlKedon.Controls.Add(this.chkMuithu);
			this.pnlKedon.Controls.Add(this.chkHienthithuoctheonhom);
			this.pnlKedon.Controls.Add(this.cmdAddDetail);
			this.pnlKedon.Controls.Add(this.txtLydotiem);
			this.pnlKedon.Controls.Add(this.label8);
			this.pnlKedon.Controls.Add(this.label42);
			this.pnlKedon.Controls.Add(this.txtLoaivacxin);
			this.pnlKedon.Controls.Add(this.label41);
			this.pnlKedon.Controls.Add(this.label39);
			this.pnlKedon.Controls.Add(this.label36);
			this.pnlKedon.Controls.Add(this.txtLieuluong);
			this.pnlKedon.Controls.Add(this.dtpHennhaclai);
			this.pnlKedon.Controls.Add(this.label37);
			this.pnlKedon.Controls.Add(this.txtMuithu);
			this.pnlKedon.Controls.Add(this.txtDonViDung);
			this.pnlKedon.Controls.Add(this.txtSoluong);
			this.pnlKedon.Controls.Add(this.lblMsg);
			this.pnlKedon.Controls.Add(this.chkTutuc);
			this.pnlKedon.Controls.Add(this.txtdrug);
			this.pnlKedon.Controls.Add(this.label15);
			this.pnlKedon.Controls.Add(this.label21);
			this.pnlKedon.Controls.Add(this.label31);
			this.pnlKedon.Controls.Add(this.txtTonKho);
			this.pnlKedon.Controls.Add(this.cboStock);
			this.pnlKedon.Controls.Add(this.label17);
			this.pnlKedon.Controls.Add(this.label11);
			this.pnlKedon.Controls.Add(this.vbLine3);
			this.pnlKedon.Controls.Add(this.chkHennhaclai);
			this.pnlKedon.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlKedon.Location = new global::System.Drawing.Point(0, 0);
			this.pnlKedon.Name = "pnlKedon";
			this.pnlKedon.Size = new global::System.Drawing.Size(632, 254);
			this.pnlKedon.TabIndex = 546;
			this.pnlKedon.TabStop = true;
			this.txtVitritiem._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtVitritiem._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtVitritiem._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtVitritiem.AddValues = true;
			this.txtVitritiem.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtVitritiem.AutoCompleteList");
			this.txtVitritiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtVitritiem.CaseSensitive = false;
			this.txtVitritiem.CompareNoID = true;
			this.txtVitritiem.DefaultCode = "-1";
			this.txtVitritiem.DefaultID = "-1";
			this.txtVitritiem.Drug_ID = null;
			this.txtVitritiem.ExtraWidth = 0;
			this.txtVitritiem.FillValueAfterSelect = false;
			this.txtVitritiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtVitritiem.LOAI_DANHMUC = "CACHSUDUNGTHUOC";
			this.txtVitritiem.Location = new global::System.Drawing.Point(466, 105);
			this.txtVitritiem.MaxHeight = 150;
			this.txtVitritiem.MinTypedCharacters = 2;
			this.txtVitritiem.MyCode = "-1";
			this.txtVitritiem.MyID = "-1";
			this.txtVitritiem.Name = "txtVitritiem";
			this.txtVitritiem.RaiseEvent = false;
			this.txtVitritiem.RaiseEventEnter = false;
			this.txtVitritiem.RaiseEventEnterWhenEmpty = false;
			this.txtVitritiem.SelectedIndex = -1;
			this.txtVitritiem.Size = new global::System.Drawing.Size(157, 21);
			this.txtVitritiem.splitChar = '@';
			this.txtVitritiem.splitCharIDAndCode = '#';
			this.txtVitritiem.TabIndex = 575;
			this.txtVitritiem.TakeCode = false;
			this.txtVitritiem.txtMyCode = null;
			this.txtVitritiem.txtMyCode_Edit = null;
			this.txtVitritiem.txtMyID = null;
			this.txtVitritiem.txtMyID_Edit = null;
			this.txtVitritiem.txtMyName = null;
			this.txtVitritiem.txtMyName_Edit = null;
			this.txtVitritiem.txtNext = null;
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
			this.txtNguoitiem.ExtraWidth = 0;
			this.txtNguoitiem.FillValueAfterSelect = false;
			this.txtNguoitiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem.Location = new global::System.Drawing.Point(93, 81);
			this.txtNguoitiem.MaxHeight = 289;
			this.txtNguoitiem.MinTypedCharacters = 2;
			this.txtNguoitiem.MyCode = "-1";
			this.txtNguoitiem.MyID = "-1";
			this.txtNguoitiem.MyText = "";
			this.txtNguoitiem.Name = "txtNguoitiem";
			this.txtNguoitiem.RaiseEvent = true;
			this.txtNguoitiem.RaiseEventEnter = true;
			this.txtNguoitiem.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem.SelectedIndex = -1;
			this.txtNguoitiem.Size = new global::System.Drawing.Size(282, 21);
			this.txtNguoitiem.splitChar = '@';
			this.txtNguoitiem.splitCharIDAndCode = '#';
			this.txtNguoitiem.TabIndex = 4;
			this.txtNguoitiem.TakeCode = false;
			this.txtNguoitiem.txtMyCode = null;
			this.txtNguoitiem.txtMyCode_Edit = null;
			this.txtNguoitiem.txtMyID = null;
			this.txtNguoitiem.txtMyID_Edit = null;
			this.txtNguoitiem.txtMyName = null;
			this.txtNguoitiem.txtMyName_Edit = null;
			this.txtNguoitiem.txtNext = null;
			this.chkMuithu.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuithu.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu.Location = new global::System.Drawing.Point(9, 107);
			this.chkMuithu.Name = "chkMuithu";
			this.chkMuithu.Size = new global::System.Drawing.Size(78, 23);
			this.chkMuithu.TabIndex = 500;
			this.chkMuithu.TabStop = false;
			this.chkMuithu.Text = "Mũi thứ:";
			this.chkMuithu.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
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
			this.txtLydotiem.ExtraWidth = 0;
			this.txtLydotiem.FillValueAfterSelect = false;
			this.txtLydotiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydotiem.LOAI_DANHMUC = "LYDOTIEM";
			this.txtLydotiem.Location = new global::System.Drawing.Point(466, 80);
			this.txtLydotiem.MaxHeight = 150;
			this.txtLydotiem.MinTypedCharacters = 2;
			this.txtLydotiem.MyCode = "-1";
			this.txtLydotiem.MyID = "-1";
			this.txtLydotiem.Name = "txtLydotiem";
			this.txtLydotiem.RaiseEvent = false;
			this.txtLydotiem.RaiseEventEnter = false;
			this.txtLydotiem.RaiseEventEnterWhenEmpty = false;
			this.txtLydotiem.SelectedIndex = -1;
			this.txtLydotiem.Size = new global::System.Drawing.Size(157, 21);
			this.txtLydotiem.splitChar = '@';
			this.txtLydotiem.splitCharIDAndCode = '#';
			this.txtLydotiem.TabIndex = 5;
			this.txtLydotiem.TakeCode = false;
			this.txtLydotiem.txtMyCode = null;
			this.txtLydotiem.txtMyCode_Edit = null;
			this.txtLydotiem.txtMyID = null;
			this.txtLydotiem.txtMyID_Edit = null;
			this.txtLydotiem.txtMyName = null;
			this.txtLydotiem.txtMyName_Edit = null;
			this.txtLydotiem.txtNext = null;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(378, 79);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(70, 20);
			this.label8.TabIndex = 574;
			this.label8.Text = "Lý do tiêm:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.ForeColor = global::System.Drawing.Color.Black;
			this.label42.Location = new global::System.Drawing.Point(6, 80);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(81, 23);
			this.label42.TabIndex = 572;
			this.label42.Text = "Người tiêm:";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaivacxin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaivacxin.Location = new global::System.Drawing.Point(93, 130);
			this.txtLoaivacxin.Name = "txtLoaivacxin";
			this.txtLoaivacxin.ReadOnly = true;
			this.txtLoaivacxin.Size = new global::System.Drawing.Size(530, 21);
			this.txtLoaivacxin.TabIndex = 10;
			this.txtLoaivacxin.TabStop = false;
			this.txtLoaivacxin.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label41.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label41.ForeColor = global::System.Drawing.Color.Black;
			this.label41.Location = new global::System.Drawing.Point(5, 153);
			this.label41.Name = "label41";
			this.label41.Size = new global::System.Drawing.Size(82, 23);
			this.label41.TabIndex = 570;
			this.label41.Text = "Liều lượng:";
			this.label41.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label39.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label39.Location = new global::System.Drawing.Point(6, 180);
			this.label39.Name = "label39";
			this.label39.Size = new global::System.Drawing.Size(81, 15);
			this.label39.TabIndex = 568;
			this.label39.Text = "Cách dùng:";
			this.label39.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label36.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label36.Location = new global::System.Drawing.Point(6, 133);
			this.label36.Name = "label36";
			this.label36.Size = new global::System.Drawing.Size(81, 15);
			this.label36.TabIndex = 566;
			this.label36.Text = "Loại vắc xin";
			this.label36.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLieuluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLieuluong.Location = new global::System.Drawing.Point(93, 154);
			this.txtLieuluong.Name = "txtLieuluong";
			this.txtLieuluong.ReadOnly = true;
			this.txtLieuluong.Size = new global::System.Drawing.Size(530, 21);
			this.txtLieuluong.TabIndex = 11;
			this.txtLieuluong.TabStop = false;
			this.txtLieuluong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtpHennhaclai.CustomFormat = "dd/MM/yyyy";
			this.dtpHennhaclai.Enabled = false;
			this.dtpHennhaclai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpHennhaclai.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpHennhaclai.Location = new global::System.Drawing.Point(270, 106);
			this.dtpHennhaclai.Name = "dtpHennhaclai";
			this.dtpHennhaclai.ShowUpDown = true;
			this.dtpHennhaclai.Size = new global::System.Drawing.Size(105, 21);
			this.dtpHennhaclai.TabIndex = 8;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.ForeColor = global::System.Drawing.Color.Black;
			this.label37.Location = new global::System.Drawing.Point(380, 105);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(69, 23);
			this.label37.TabIndex = 560;
			this.label37.Text = "Vị trí tiêm:";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMuithu.BackColor = global::System.Drawing.Color.White;
			this.txtMuithu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMuithu.Enabled = false;
			this.txtMuithu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMuithu.ForeColor = global::System.Drawing.Color.Navy;
			this.txtMuithu.Location = new global::System.Drawing.Point(93, 105);
			this.txtMuithu.MaxLength = 8;
			this.txtMuithu.Name = "txtMuithu";
			this.txtMuithu.Size = new global::System.Drawing.Size(70, 21);
			this.txtMuithu.TabIndex = 6;
			this.txtMuithu.Text = "0";
			this.txtMuithu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDonViDung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonViDung.Location = new global::System.Drawing.Point(555, 55);
			this.txtDonViDung.Name = "txtDonViDung";
			this.txtDonViDung.ReadOnly = true;
			this.txtDonViDung.Size = new global::System.Drawing.Size(68, 21);
			this.txtDonViDung.TabIndex = 3;
			this.txtDonViDung.TabStop = false;
			this.txtDonViDung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.Location = new global::System.Drawing.Point(466, 55);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(88, 21);
			this.txtSoluong.TabIndex = 2;
			this.txtSoluong.Text = "1";
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Red;
			this.lblMsg.Location = new global::System.Drawing.Point(0, 230);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(632, 24);
			this.lblMsg.TabIndex = 554;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.ForeColor = global::System.Drawing.Color.Navy;
			this.chkTutuc.Location = new global::System.Drawing.Point(558, 27);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(63, 23);
			this.chkTutuc.TabIndex = 553;
			this.chkTutuc.Text = "Tự túc";
			this.chkTutuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label15.BackColor = global::System.Drawing.Color.Transparent;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.Red;
			this.label15.Location = new global::System.Drawing.Point(6, 27);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(81, 23);
			this.label15.TabIndex = 539;
			this.label15.Text = "Kho vắc xin";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label21.AutoSize = true;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Black;
			this.label21.Location = new global::System.Drawing.Point(501, 238);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(36, 15);
			this.label21.TabIndex = 521;
			this.label21.Text = "(Vnđ)";
			this.label21.Visible = false;
			this.label31.AutoSize = true;
			this.label31.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.ForeColor = global::System.Drawing.Color.Black;
			this.label31.Location = new global::System.Drawing.Point(378, 30);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(76, 15);
			this.label31.TabIndex = 542;
			this.label31.Text = "Còn tồn kho:";
			this.txtTonKho.BackColor = global::System.Drawing.Color.SteelBlue;
			this.txtTonKho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTonKho.ForeColor = global::System.Drawing.Color.White;
			this.txtTonKho.Location = new global::System.Drawing.Point(466, 27);
			this.txtTonKho.Name = "txtTonKho";
			this.txtTonKho.Size = new global::System.Drawing.Size(88, 21);
			this.txtTonKho.TabIndex = 541;
			this.txtTonKho.TabStop = false;
			this.txtTonKho.Text = "0";
			this.txtTonKho.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.cboStock.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStock.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboStock.FormattingEnabled = true;
			this.cboStock.Location = new global::System.Drawing.Point(93, 27);
			this.cboStock.Name = "cboStock";
			this.cboStock.Size = new global::System.Drawing.Size(282, 23);
			this.cboStock.TabIndex = 0;
			this.cboStock.TabStop = false;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.Color.Red;
			this.label17.Location = new global::System.Drawing.Point(6, 55);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(81, 23);
			this.label17.TabIndex = 8;
			this.label17.Text = "Chọn Vắc xin";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Red;
			this.label11.Location = new global::System.Drawing.Point(378, 55);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(70, 23);
			this.label11.TabIndex = 70;
			this.label11.Text = "Số lượng";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine3._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new global::System.Drawing.Point(8, 4);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(624, 22);
			this.vbLine3.TabIndex = 545;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "Kê đơn";
			this.chkHennhaclai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHennhaclai.Location = new global::System.Drawing.Point(173, 105);
			this.chkHennhaclai.Name = "chkHennhaclai";
			this.chkHennhaclai.Size = new global::System.Drawing.Size(89, 23);
			this.chkHennhaclai.TabIndex = 7;
			this.chkHennhaclai.Text = "Hẹn nhắc lại:";
			this.chkHennhaclai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.dtpCreatedDate);
			this.panel1.Controls.Add(this.panel3);
			this.panel1.Controls.Add(this.txtBacsi);
			this.panel1.Controls.Add(this.pnlChandoanNgoaitru);
			this.panel1.Controls.Add(this.lblphantramdauthe);
			this.panel1.Controls.Add(this.label33);
			this.panel1.Controls.Add(this.txtptramdauthe);
			this.panel1.Controls.Add(this.label24);
			this.panel1.Controls.Add(this.txtdiachiBhyt);
			this.panel1.Controls.Add(this.txtPtramBHYT);
			this.panel1.Controls.Add(this.vbLine1);
			this.panel1.Controls.Add(this.cmdDonThuocDaKe);
			this.panel1.Controls.Add(this.txtYearBirth);
			this.panel1.Controls.Add(this.cmdMauDonThuoc);
			this.panel1.Controls.Add(this.label28);
			this.panel1.Controls.Add(this.chkNgayTaiKham);
			this.panel1.Controls.Add(this.chkAdditional);
			this.panel1.Controls.Add(this.dtNgayKhamLai);
			this.panel1.Controls.Add(this.label27);
			this.panel1.Controls.Add(this.txtKhamLai);
			this.panel1.Controls.Add(this.txtSex);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label20);
			this.panel1.Controls.Add(this.txtLoiDanBS);
			this.panel1.Controls.Add(this.txtPatientName);
			this.panel1.Controls.Add(this.dtNgayIn);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label23);
			this.panel1.Controls.Add(this.txtObjectName);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.txtSoDT);
			this.panel1.Controls.Add(this.txtPres_ID);
			this.panel1.Controls.Add(this.txtAddress);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label26);
			this.panel1.Controls.Add(this.label25);
			this.panel1.Controls.Add(this.txtSoBHYT);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.txtPatientCode);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.txtPatientID);
			this.panel1.Controls.Add(this.label30);
			this.panel1.Controls.Add(this.vbLine2);
			this.panel1.Controls.Add(this.label29);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(374, 683);
			this.panel1.TabIndex = 3;
			this.dtpCreatedDate.DropDownCalendar.Name = "";
			this.dtpCreatedDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpCreatedDate.Location = new global::System.Drawing.Point(106, 275);
			this.dtpCreatedDate.Name = "dtpCreatedDate";
			this.dtpCreatedDate.ShowUpDown = true;
			this.dtpCreatedDate.Size = new global::System.Drawing.Size(115, 21);
			this.dtpCreatedDate.TabIndex = 567;
			this.dtpCreatedDate.TabStop = false;
			this.dtpCreatedDate.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtpCreatedDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.panel3.Controls.Add(this.txtDonvichiaBut);
			this.panel3.Controls.Add(this.nmrQuantity);
			this.panel3.Controls.Add(this.txtSobutconlai);
			this.panel3.Controls.Add(this.txtMotathem);
			this.panel3.Controls.Add(this.label14);
			this.panel3.Controls.Add(this.txtTinhchat);
			this.panel3.Controls.Add(this.label34);
			this.panel3.Controls.Add(this.txtGioihanke);
			this.panel3.Controls.Add(this.label12);
			this.panel3.Controls.Add(this.txtSoLuongDung);
			this.panel3.Controls.Add(this.label16);
			this.panel3.Controls.Add(this.label18);
			this.panel3.Controls.Add(this.txtSolan);
			this.panel3.Controls.Add(this.txtCachDung);
			this.panel3.Controls.Add(this.txtChiDanThem);
			this.panel3.Controls.Add(this.label10);
			this.panel3.Controls.Add(this.txtChiDanDungThuoc);
			this.panel3.Controls.Add(this.txtPrice);
			this.panel3.Controls.Add(this.label13);
			this.panel3.Controls.Add(this.label9);
			this.panel3.Controls.Add(this.txtSurcharge);
			this.panel3.Controls.Add(this.txtBietduoc);
			this.panel3.Controls.Add(this.txtDrugID);
			this.panel3.Controls.Add(this.txtdrugtypeCode);
			this.panel3.Controls.Add(this.dtExpire_Date);
			this.panel3.Controls.Add(this.txtDrug_Name);
			this.panel3.Location = new global::System.Drawing.Point(13, 409);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(15, 10);
			this.panel3.TabIndex = 566;
			this.panel3.Visible = false;
			this.panel3.Paint += new global::System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
			this.txtDonvichiaBut.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvichiaBut.Location = new global::System.Drawing.Point(43, 170);
			this.txtDonvichiaBut.Name = "txtDonvichiaBut";
			this.txtDonvichiaBut.ReadOnly = true;
			this.txtDonvichiaBut.Size = new global::System.Drawing.Size(15, 21);
			this.txtDonvichiaBut.TabIndex = 561;
			this.txtDonvichiaBut.TabStop = false;
			this.txtDonvichiaBut.Visible = false;
			this.nmrQuantity.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.nmrQuantity.Location = new global::System.Drawing.Point(16, 3);
			this.nmrQuantity.Maximum = 10000;
			this.nmrQuantity.Minimum = 1;
			this.nmrQuantity.Name = "nmrQuantity";
			this.nmrQuantity.Size = new global::System.Drawing.Size(20, 21);
			this.nmrQuantity.TabIndex = 2;
			this.nmrQuantity.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.nmrQuantity.Value = 1;
			this.nmrQuantity.Visible = false;
			this.txtSobutconlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSobutconlai.Location = new global::System.Drawing.Point(295, 52);
			this.txtSobutconlai.Name = "txtSobutconlai";
			this.txtSobutconlai.Size = new global::System.Drawing.Size(84, 21);
			this.txtSobutconlai.TabIndex = 559;
			this.txtSobutconlai.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMotathem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMotathem.Location = new global::System.Drawing.Point(82, 144);
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.ReadOnly = true;
			this.txtMotathem.Size = new global::System.Drawing.Size(15, 21);
			this.txtMotathem.TabIndex = 558;
			this.txtMotathem.TabStop = false;
			this.txtMotathem.Visible = false;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Black;
			this.label14.Location = new global::System.Drawing.Point(-28, 27);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(68, 23);
			this.label14.TabIndex = 83;
			this.label14.Text = "Mỗi ngày";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTinhchat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhchat.Location = new global::System.Drawing.Point(61, 145);
			this.txtTinhchat.Name = "txtTinhchat";
			this.txtTinhchat.ReadOnly = true;
			this.txtTinhchat.Size = new global::System.Drawing.Size(15, 21);
			this.txtTinhchat.TabIndex = 557;
			this.txtTinhchat.TabStop = false;
			this.txtTinhchat.Visible = false;
			this.label34.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label34.ForeColor = global::System.Drawing.Color.Black;
			this.label34.Location = new global::System.Drawing.Point(236, 52);
			this.label34.Name = "label34";
			this.label34.Size = new global::System.Drawing.Size(57, 23);
			this.label34.TabIndex = 560;
			this.label34.Text = "Bút";
			this.txtGioihanke.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGioihanke.Location = new global::System.Drawing.Point(43, 145);
			this.txtGioihanke.Name = "txtGioihanke";
			this.txtGioihanke.ReadOnly = true;
			this.txtGioihanke.Size = new global::System.Drawing.Size(15, 21);
			this.txtGioihanke.TabIndex = 556;
			this.txtGioihanke.TabStop = false;
			this.txtGioihanke.Visible = false;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Black;
			this.label12.Location = new global::System.Drawing.Point(236, 28);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(57, 23);
			this.label12.TabIndex = 85;
			this.label12.Text = "Chia làm";
			this.txtSoLuongDung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoLuongDung.Location = new global::System.Drawing.Point(42, 29);
			this.txtSoLuongDung.Name = "txtSoLuongDung";
			this.txtSoLuongDung.Size = new global::System.Drawing.Size(87, 21);
			this.txtSoLuongDung.TabIndex = 3;
			this.txtSoLuongDung.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(-44, 53);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(84, 23);
			this.label16.TabIndex = 515;
			this.label16.Text = "Cách dùng";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.Black;
			this.label18.Location = new global::System.Drawing.Point(-44, 82);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(84, 23);
			this.label18.TabIndex = 516;
			this.label18.Text = "Chỉ dẫn:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSolan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolan.Location = new global::System.Drawing.Point(295, 28);
			this.txtSolan.Name = "txtSolan";
			this.txtSolan.Size = new global::System.Drawing.Size(84, 21);
			this.txtSolan.TabIndex = 4;
			this.txtSolan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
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
			this.txtCachDung.Location = new global::System.Drawing.Point(42, 54);
			this.txtCachDung.MaxHeight = -1;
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
			this.txtCachDung.TabIndex = 5;
			this.txtCachDung.TakeCode = false;
			this.txtCachDung.txtMyCode = null;
			this.txtCachDung.txtMyCode_Edit = null;
			this.txtCachDung.txtMyID = null;
			this.txtCachDung.txtMyID_Edit = null;
			this.txtCachDung.txtMyName = null;
			this.txtCachDung.txtMyName_Edit = null;
			this.txtCachDung.txtNext = null;
			this.txtChiDanThem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChiDanThem.Location = new global::System.Drawing.Point(42, 126);
			this.txtChiDanThem.Name = "txtChiDanThem";
			this.txtChiDanThem.Size = new global::System.Drawing.Size(337, 21);
			this.txtChiDanThem.TabIndex = 548;
			this.txtChiDanThem.TabStop = false;
			this.txtChiDanThem.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.Black;
			this.label10.Location = new global::System.Drawing.Point(-44, 126);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(84, 23);
			this.label10.TabIndex = 549;
			this.label10.Text = "Chỉ dẫn thêm:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtChiDanDungThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChiDanDungThuoc.Location = new global::System.Drawing.Point(42, 80);
			this.txtChiDanDungThuoc.Multiline = true;
			this.txtChiDanDungThuoc.Name = "txtChiDanDungThuoc";
			this.txtChiDanDungThuoc.Size = new global::System.Drawing.Size(337, 42);
			this.txtChiDanDungThuoc.TabIndex = 550;
			this.txtChiDanDungThuoc.TabStop = false;
			this.txtChiDanDungThuoc.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtPrice.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPrice.Location = new global::System.Drawing.Point(43, 3);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new global::System.Drawing.Size(99, 21);
			this.txtPrice.TabIndex = 6;
			this.txtPrice.TabStop = false;
			this.txtPrice.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtPrice.Visible = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(149, 6);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(49, 23);
			this.label13.TabIndex = 74;
			this.label13.Text = "Phụ thu";
			this.label13.Visible = false;
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Black;
			this.label9.Location = new global::System.Drawing.Point(64, 157);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(82, 15);
			this.label9.TabIndex = 547;
			this.label9.Text = "Ngày hết hạn:";
			this.txtSurcharge.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSurcharge.Location = new global::System.Drawing.Point(208, 3);
			this.txtSurcharge.Name = "txtSurcharge";
			this.txtSurcharge.Size = new global::System.Drawing.Size(84, 21);
			this.txtSurcharge.TabIndex = 7;
			this.txtSurcharge.TabStop = false;
			this.txtSurcharge.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSurcharge.Visible = false;
			this.txtBietduoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBietduoc.Location = new global::System.Drawing.Point(227, 180);
			this.txtBietduoc.Name = "txtBietduoc";
			this.txtBietduoc.ReadOnly = true;
			this.txtBietduoc.Size = new global::System.Drawing.Size(10, 21);
			this.txtBietduoc.TabIndex = 552;
			this.txtBietduoc.TabStop = false;
			this.txtBietduoc.Visible = false;
			this.txtdrugtypeCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdrugtypeCode.Location = new global::System.Drawing.Point(211, 179);
			this.txtdrugtypeCode.Name = "txtdrugtypeCode";
			this.txtdrugtypeCode.ReadOnly = true;
			this.txtdrugtypeCode.Size = new global::System.Drawing.Size(10, 21);
			this.txtdrugtypeCode.TabIndex = 551;
			this.txtdrugtypeCode.TabStop = false;
			this.txtdrugtypeCode.Visible = false;
			this.dtExpire_Date.BackColor = global::System.Drawing.Color.White;
			this.dtExpire_Date.DropDownCalendar.Name = "";
			this.dtExpire_Date.Enabled = false;
			this.dtExpire_Date.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtExpire_Date.Location = new global::System.Drawing.Point(152, 153);
			this.dtExpire_Date.Name = "dtExpire_Date";
			this.dtExpire_Date.ShowDropDown = false;
			this.dtExpire_Date.Size = new global::System.Drawing.Size(89, 21);
			this.dtExpire_Date.TabIndex = 543;
			this.dtExpire_Date.TabStop = false;
			this.dtExpire_Date.Value = new global::System.DateTime(2013, 11, 18, 0, 0, 0, 0);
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
			this.txtBacsi.Location = new global::System.Drawing.Point(107, 301);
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
			this.txtBacsi.Size = new global::System.Drawing.Size(258, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 16;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
			this.pnlChandoanNgoaitru.Controls.Add(this.vbLine4);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtMaBenhphu);
			this.pnlChandoanNgoaitru.Controls.Add(this.label32);
			this.pnlChandoanNgoaitru.Controls.Add(this.label46);
			this.pnlChandoanNgoaitru.Controls.Add(this.label38);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtTenBenhChinh);
			this.pnlChandoanNgoaitru.Controls.Add(this.grd_ICD);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtMaBenhChinh);
			this.pnlChandoanNgoaitru.Controls.Add(this.cmdSearchBenhChinh);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtTenBenhPhu);
			this.pnlChandoanNgoaitru.Controls.Add(this.cmdSearchBenhPhu);
			this.pnlChandoanNgoaitru.Controls.Add(this.txtChanDoan);
			this.pnlChandoanNgoaitru.Location = new global::System.Drawing.Point(7, 438);
			this.pnlChandoanNgoaitru.Name = "pnlChandoanNgoaitru";
			this.pnlChandoanNgoaitru.Size = new global::System.Drawing.Size(19, 14);
			this.pnlChandoanNgoaitru.TabIndex = 565;
			this.pnlChandoanNgoaitru.Visible = false;
			this.vbLine4._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new global::System.Drawing.Point(4, 33);
			this.vbLine4.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new global::System.Drawing.Size(338, 22);
			this.vbLine4.TabIndex = 559;
			this.vbLine4.TabStop = false;
			this.vbLine4.Visible = false;
			this.vbLine4.YourText = "Chẩn đoán và bệnh";
			this.txtMaBenhphu.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtMaBenhphu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhphu.Location = new global::System.Drawing.Point(110, 74);
			this.txtMaBenhphu.Name = "txtMaBenhphu";
			this.txtMaBenhphu.Size = new global::System.Drawing.Size(69, 21);
			this.txtMaBenhphu.TabIndex = 23;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(3, 49);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(103, 21);
			this.label32.TabIndex = 554;
			this.label32.Text = "Bệnh chính:";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label46.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label46.Location = new global::System.Drawing.Point(3, 24);
			this.label46.Name = "label46";
			this.label46.Size = new global::System.Drawing.Size(103, 21);
			this.label46.TabIndex = 553;
			this.label46.Text = "Chẩn đoán:";
			this.label46.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label38.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label38.Location = new global::System.Drawing.Point(3, 74);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(103, 21);
			this.label38.TabIndex = 555;
			this.label38.Text = "Bệnh phụ:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhChinh.Location = new global::System.Drawing.Point(180, 48);
			this.txtTenBenhChinh.Name = "txtTenBenhChinh";
			this.txtTenBenhChinh.Size = new global::System.Drawing.Size(162, 21);
			this.txtTenBenhChinh.TabIndex = 548;
			this.txtTenBenhChinh.TabStop = false;
			this.grd_ICD.AllowDelete = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_ICD.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grd_ICD.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grd_ICD_DesignTimeLayout.LayoutString");
			this.grd_ICD.DesignTimeLayout = gridEXLayout2;
			this.grd_ICD.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grd_ICD.GroupByBoxVisible = false;
			this.grd_ICD.Location = new global::System.Drawing.Point(109, 98);
			this.grd_ICD.Name = "grd_ICD";
			this.grd_ICD.Size = new global::System.Drawing.Size(0, 0);
			this.grd_ICD.TabIndex = 558;
			this.grd_ICD.TableViewHorizontalScrollIncrement = 21;
			this.grd_ICD.TabStop = false;
			this.grd_ICD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtMaBenhChinh.BackColor = global::System.Drawing.Color.LightBlue;
			this.txtMaBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhChinh.Location = new global::System.Drawing.Point(110, 48);
			this.txtMaBenhChinh.Name = "txtMaBenhChinh";
			this.txtMaBenhChinh.Size = new global::System.Drawing.Size(69, 21);
			this.txtMaBenhChinh.TabIndex = 22;
			this.cmdSearchBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSearchBenhChinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearchBenhChinh.Image");
			this.cmdSearchBenhChinh.Location = new global::System.Drawing.Point(344, 47);
			this.cmdSearchBenhChinh.Name = "cmdSearchBenhChinh";
			this.cmdSearchBenhChinh.Size = new global::System.Drawing.Size(29, 21);
			this.cmdSearchBenhChinh.TabIndex = 556;
			this.cmdSearchBenhChinh.TabStop = false;
			this.txtTenBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhPhu.Location = new global::System.Drawing.Point(180, 74);
			this.txtTenBenhPhu.Name = "txtTenBenhPhu";
			this.txtTenBenhPhu.Size = new global::System.Drawing.Size(162, 21);
			this.txtTenBenhPhu.TabIndex = 549;
			this.txtTenBenhPhu.TabStop = false;
			this.cmdSearchBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSearchBenhPhu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearchBenhPhu.Image");
			this.cmdSearchBenhPhu.Location = new global::System.Drawing.Point(344, 73);
			this.cmdSearchBenhPhu.Name = "cmdSearchBenhPhu";
			this.cmdSearchBenhPhu.Size = new global::System.Drawing.Size(29, 21);
			this.cmdSearchBenhPhu.TabIndex = 557;
			this.cmdSearchBenhPhu.TabStop = false;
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
			this.txtChanDoan.Location = new global::System.Drawing.Point(110, 25);
			this.txtChanDoan.MaxHeight = -1;
			this.txtChanDoan.MinTypedCharacters = 2;
			this.txtChanDoan.MyCode = "-1";
			this.txtChanDoan.MyID = "-1";
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.RaiseEvent = false;
			this.txtChanDoan.RaiseEventEnter = false;
			this.txtChanDoan.RaiseEventEnterWhenEmpty = false;
			this.txtChanDoan.SelectedIndex = -1;
			this.txtChanDoan.Size = new global::System.Drawing.Size(263, 21);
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
			this.lblphantramdauthe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblphantramdauthe.Location = new global::System.Drawing.Point(178, 210);
			this.lblphantramdauthe.Name = "lblphantramdauthe";
			this.lblphantramdauthe.Size = new global::System.Drawing.Size(122, 15);
			this.lblphantramdauthe.TabIndex = 564;
			this.lblphantramdauthe.Text = "P.trăm  theo đầu thẻ";
			this.lblphantramdauthe.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblphantramdauthe.Visible = false;
			this.label33.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label33.Location = new global::System.Drawing.Point(10, 211);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(95, 15);
			this.label33.TabIndex = 563;
			this.label33.Text = "P.trăm BHYT";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label33.Visible = false;
			this.txtptramdauthe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtptramdauthe.Location = new global::System.Drawing.Point(302, 207);
			this.txtptramdauthe.Name = "txtptramdauthe";
			this.txtptramdauthe.ReadOnly = true;
			this.txtptramdauthe.Size = new global::System.Drawing.Size(62, 21);
			this.txtptramdauthe.TabIndex = 562;
			this.txtptramdauthe.TabStop = false;
			this.txtptramdauthe.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtptramdauthe.Visible = false;
			this.txtptramdauthe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new global::System.Drawing.Point(7, 187);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(95, 15);
			this.label24.TabIndex = 547;
			this.label24.Text = "Địa chỉ BHYT";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label24.Visible = false;
			this.txtdiachiBhyt.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdiachiBhyt.Location = new global::System.Drawing.Point(107, 185);
			this.txtdiachiBhyt.Name = "txtdiachiBhyt";
			this.txtdiachiBhyt.ReadOnly = true;
			this.txtdiachiBhyt.Size = new global::System.Drawing.Size(256, 21);
			this.txtdiachiBhyt.TabIndex = 546;
			this.txtdiachiBhyt.TabStop = false;
			this.txtdiachiBhyt.Visible = false;
			this.txtdiachiBhyt.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(107, 207);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(70, 21);
			this.txtPtramBHYT.TabIndex = 538;
			this.txtPtramBHYT.TabStop = false;
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPtramBHYT.Visible = false;
			this.txtPtramBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(4, 4);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(424, 22);
			this.vbLine1.TabIndex = 535;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Thông tin bệnh nhân";
			this.cmdDonThuocDaKe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDonThuocDaKe.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDonThuocDaKe.Image");
			this.cmdDonThuocDaKe.Location = new global::System.Drawing.Point(348, 646);
			this.cmdDonThuocDaKe.Name = "cmdDonThuocDaKe";
			this.cmdDonThuocDaKe.Size = new global::System.Drawing.Size(10, 29);
			this.cmdDonThuocDaKe.TabIndex = 505;
			this.cmdDonThuocDaKe.TabStop = false;
			this.cmdDonThuocDaKe.Text = "&Đơn đã kê";
			this.cmdDonThuocDaKe.Visible = false;
			this.txtYearBirth.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYearBirth.Location = new global::System.Drawing.Point(272, 80);
			this.txtYearBirth.Name = "txtYearBirth";
			this.txtYearBirth.ReadOnly = true;
			this.txtYearBirth.Size = new global::System.Drawing.Size(91, 21);
			this.txtYearBirth.TabIndex = 5;
			this.txtYearBirth.TabStop = false;
			this.txtYearBirth.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdMauDonThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdMauDonThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdMauDonThuoc.Image");
			this.cmdMauDonThuoc.Location = new global::System.Drawing.Point(348, 638);
			this.cmdMauDonThuoc.Name = "cmdMauDonThuoc";
			this.cmdMauDonThuoc.Size = new global::System.Drawing.Size(10, 29);
			this.cmdMauDonThuoc.TabIndex = 504;
			this.cmdMauDonThuoc.TabStop = false;
			this.cmdMauDonThuoc.Text = "&Mẫu đơn thuốc";
			this.cmdMauDonThuoc.Visible = false;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = global::System.Drawing.Color.Black;
			this.label28.Location = new global::System.Drawing.Point(7, 35);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(95, 15);
			this.label28.TabIndex = 50;
			this.label28.Text = "Mã BN :";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkNgayTaiKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkNgayTaiKham.Location = new global::System.Drawing.Point(28, 382);
			this.chkNgayTaiKham.Name = "chkNgayTaiKham";
			this.chkNgayTaiKham.Size = new global::System.Drawing.Size(74, 23);
			this.chkNgayTaiKham.TabIndex = 19;
			this.chkNgayTaiKham.Text = "Tái khám:";
			this.chkAdditional.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkAdditional.ForeColor = global::System.Drawing.Color.Navy;
			this.chkAdditional.Location = new global::System.Drawing.Point(240, 239);
			this.chkAdditional.Name = "chkAdditional";
			this.chkAdditional.Size = new global::System.Drawing.Size(128, 23);
			this.chkAdditional.TabIndex = 555;
			this.chkAdditional.Text = "Đơn bổ sung?";
			this.chkAdditional.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.dtNgayKhamLai.CustomFormat = "dd/MM/yyyy";
			this.dtNgayKhamLai.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayKhamLai.DropDownCalendar.Name = "";
			this.dtNgayKhamLai.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayKhamLai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayKhamLai.Location = new global::System.Drawing.Point(106, 382);
			this.dtNgayKhamLai.Name = "dtNgayKhamLai";
			this.dtNgayKhamLai.ShowUpDown = true;
			this.dtNgayKhamLai.Size = new global::System.Drawing.Size(115, 21);
			this.dtNgayKhamLai.TabIndex = 20;
			this.dtNgayKhamLai.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtNgayKhamLai.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.Location = new global::System.Drawing.Point(7, 109);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(95, 15);
			this.label27.TabIndex = 52;
			this.label27.Text = "Địa chỉ";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKhamLai.BackColor = global::System.Drawing.Color.White;
			this.txtKhamLai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhamLai.ForeColor = global::System.Drawing.Color.Black;
			this.txtKhamLai.Location = new global::System.Drawing.Point(106, 355);
			this.txtKhamLai.Name = "txtKhamLai";
			this.txtKhamLai.Size = new global::System.Drawing.Size(259, 21);
			this.txtKhamLai.TabIndex = 18;
			this.txtKhamLai.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSex.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSex.Location = new global::System.Drawing.Point(107, 81);
			this.txtSex.Name = "txtSex";
			this.txtSex.ReadOnly = true;
			this.txtSex.Size = new global::System.Drawing.Size(70, 21);
			this.txtSex.TabIndex = 4;
			this.txtSex.TabStop = false;
			this.txtSex.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(7, 355);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(95, 21);
			this.label7.TabIndex = 76;
			this.label7.Text = "Khám lại :";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(7, 83);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(95, 15);
			this.label20.TabIndex = 56;
			this.label20.Text = "Giới tính";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoiDanBS.BackColor = global::System.Drawing.Color.White;
			this.txtLoiDanBS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoiDanBS.ForeColor = global::System.Drawing.Color.Black;
			this.txtLoiDanBS.Location = new global::System.Drawing.Point(106, 326);
			this.txtLoiDanBS.Name = "txtLoiDanBS";
			this.txtLoiDanBS.Size = new global::System.Drawing.Size(259, 21);
			this.txtLoiDanBS.TabIndex = 17;
			this.txtLoiDanBS.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(107, 57);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(257, 21);
			this.txtPatientName.TabIndex = 3;
			this.txtPatientName.TabStop = false;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayIn.Location = new global::System.Drawing.Point(106, 409);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(115, 21);
			this.dtNgayIn.TabIndex = 16;
			this.dtNgayIn.TabStop = false;
			this.dtNgayIn.Value = new global::System.DateTime(2013, 10, 7, 0, 0, 0, 0);
			this.dtNgayIn.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(7, 302);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(95, 21);
			this.label6.TabIndex = 52;
			this.label6.Text = "Bs kê đơn :";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.Location = new global::System.Drawing.Point(183, 83);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(83, 15);
			this.label23.TabIndex = 58;
			this.label23.Text = "Năm sinh:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectName.Location = new global::System.Drawing.Point(107, 131);
			this.txtObjectName.Name = "txtObjectName";
			this.txtObjectName.ReadOnly = true;
			this.txtObjectName.Size = new global::System.Drawing.Size(256, 21);
			this.txtObjectName.TabIndex = 7;
			this.txtObjectName.TabStop = false;
			this.txtObjectName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(227, 275);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(39, 21);
			this.label5.TabIndex = 50;
			this.label5.Text = "ID";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoDT.BackColor = global::System.Drawing.Color.White;
			this.txtSoDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoDT.Location = new global::System.Drawing.Point(321, 185);
			this.txtSoDT.MaxLength = 3;
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.ReadOnly = true;
			this.txtSoDT.Size = new global::System.Drawing.Size(37, 21);
			this.txtSoDT.TabIndex = 6;
			this.txtSoDT.TabStop = false;
			this.txtSoDT.Visible = false;
			this.txtPres_ID.Enabled = false;
			this.txtPres_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPres_ID.Location = new global::System.Drawing.Point(272, 275);
			this.txtPres_ID.Name = "txtPres_ID";
			this.txtPres_ID.Size = new global::System.Drawing.Size(93, 21);
			this.txtPres_ID.TabIndex = 1;
			this.txtPres_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtAddress.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtAddress.Location = new global::System.Drawing.Point(107, 107);
			this.txtAddress.Name = "txtAddress";
			this.txtAddress.ReadOnly = true;
			this.txtAddress.Size = new global::System.Drawing.Size(256, 21);
			this.txtAddress.TabIndex = 8;
			this.txtAddress.TabStop = false;
			this.txtAddress.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(7, 326);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(95, 21);
			this.label2.TabIndex = 48;
			this.label2.Text = "Lời dặn BS :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.Location = new global::System.Drawing.Point(7, 160);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(95, 15);
			this.label26.TabIndex = 60;
			this.label26.Text = "Số BHYT:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.Visible = false;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.ForeColor = global::System.Drawing.Color.Red;
			this.label25.Location = new global::System.Drawing.Point(7, 273);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(95, 23);
			this.label25.TabIndex = 47;
			this.label25.Text = "Ngày kê đơn:";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.Location = new global::System.Drawing.Point(107, 158);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(256, 21);
			this.txtSoBHYT.TabIndex = 2;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.Visible = false;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(183, 35);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(83, 15);
			this.label1.TabIndex = 70;
			this.label1.Text = "Mã lần khám :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(7, 134);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(95, 15);
			this.label3.TabIndex = 64;
			this.label3.Text = "Đối tượng:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(272, 31);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.ReadOnly = true;
			this.txtPatientCode.Size = new global::System.Drawing.Size(93, 21);
			this.txtPatientCode.TabIndex = 1;
			this.txtPatientCode.TabStop = false;
			this.txtPatientCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(7, 61);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(95, 15);
			this.label4.TabIndex = 66;
			this.label4.Text = "Tên Bệnh nhân:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientID.Location = new global::System.Drawing.Point(107, 31);
			this.txtPatientID.Name = "txtPatientID";
			this.txtPatientID.ReadOnly = true;
			this.txtPatientID.Size = new global::System.Drawing.Size(70, 21);
			this.txtPatientID.TabIndex = 0;
			this.txtPatientID.TabStop = false;
			this.txtPatientID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label30.Location = new global::System.Drawing.Point(28, 409);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(74, 21);
			this.label30.TabIndex = 534;
			this.label30.Text = "Ngày in:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(4, 240);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(359, 22);
			this.vbLine2.TabIndex = 536;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Thông tin đơn vắc xin";
			this.label29.AutoSize = true;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.Location = new global::System.Drawing.Point(269, 239);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(46, 15);
			this.label29.TabIndex = 62;
			this.label29.Text = "Số  ĐT:";
			this.label29.Visible = false;
			this.uiTabPage2.Controls.Add(this.pnlPrint);
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(1006, 683);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Cấu hình";
			this.pnlPrint.Controls.Add(this.chkAskbeforeDeletedrug);
			this.pnlPrint.Controls.Add(this.vbLine5);
			this.pnlPrint.Controls.Add(this.cboLaserPrinters);
			this.pnlPrint.Controls.Add(this.chkSaveAndPrint);
			this.pnlPrint.Controls.Add(this.cboPrintPreview);
			this.pnlPrint.Controls.Add(this.label22);
			this.pnlPrint.Controls.Add(this.cboA4);
			this.pnlPrint.Controls.Add(this.label19);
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
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Xem trước khi in";
			uicomboBoxItem.Value = "0";
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "In ngay";
			uicomboBoxItem2.Value = "1";
			this.cboPrintPreview.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2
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
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "A4";
			uicomboBoxItem3.Value = "A4";
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "A5";
			uicomboBoxItem4.Value = "A5";
			this.cboA4.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem3,
				uicomboBoxItem4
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
			this.txtMota._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtMota._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMota._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMota.AddValues = true;
			this.txtMota.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMota.AutoCompleteList");
			this.txtMota.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMota.CaseSensitive = false;
			this.txtMota.CompareNoID = true;
			this.txtMota.DefaultCode = "-1";
			this.txtMota.DefaultID = "-1";
			this.txtMota.Drug_ID = null;
			this.txtMota.ExtraWidth = 0;
			this.txtMota.FillValueAfterSelect = false;
			this.txtMota.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMota.LOAI_DANHMUC = "TIEMCHUNG_CACHDUNG";
			this.txtMota.Location = new global::System.Drawing.Point(93, 177);
			this.txtMota.MaxHeight = 150;
			this.txtMota.MinTypedCharacters = 2;
			this.txtMota.MyCode = "-1";
			this.txtMota.MyID = "-1";
			this.txtMota.Name = "txtMota";
			this.txtMota.RaiseEvent = false;
			this.txtMota.RaiseEventEnter = false;
			this.txtMota.RaiseEventEnterWhenEmpty = false;
			this.txtMota.SelectedIndex = -1;
			this.txtMota.Size = new global::System.Drawing.Size(530, 21);
			this.txtMota.splitChar = '@';
			this.txtMota.splitCharIDAndCode = '#';
			this.txtMota.TabIndex = 576;
			this.txtMota.TakeCode = false;
			this.txtMota.txtMyCode = null;
			this.txtMota.txtMyCode_Edit = null;
			this.txtMota.txtMyID = null;
			this.txtMota.txtMyID_Edit = null;
			this.txtMota.txtMyName = null;
			this.txtMota.txtMyName_Edit = null;
			this.txtMota.txtNext = null;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.tabKeDonThuoc);
			base.Controls.Add(this.StatusBar);
			base.Controls.Add(this.cmdCauHinh);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_KCB_KeVacxin_Tiemchung";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Kê đơn thuốc";
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.tabKeDonThuoc).EndInit();
			this.tabKeDonThuoc.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			this.pnlKedon.ResumeLayout(false);
			this.pnlKedon.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.pnlChandoanNgoaitru.ResumeLayout(false);
			this.pnlChandoanNgoaitru.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).EndInit();
			this.uiTabPage2.ResumeLayout(false);
			this.pnlPrint.ResumeLayout(false);
			this.pnlPrint.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001CE6 RID: 7398
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001CE7 RID: 7399
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001CE8 RID: 7400
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001CE9 RID: 7401
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelele;

		// Token: 0x04001CEA RID: 7402
		private global::System.Windows.Forms.ToolStripMenuItem mnuThuoctutuc;

		// Token: 0x04001CEB RID: 7403
		private global::Janus.Windows.UI.Tab.UITab tabKeDonThuoc;

		// Token: 0x04001CEC RID: 7404
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04001CED RID: 7405
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001CEE RID: 7406
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04001CEF RID: 7407
		private global::Janus.Windows.EditControls.UICheckBox chkHienthithuoctheonhom;

		// Token: 0x04001CF0 RID: 7408
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04001CF1 RID: 7409
		internal global::Janus.Windows.EditControls.UIButton cmdPrintPres;

		// Token: 0x04001CF2 RID: 7410
		internal global::Janus.Windows.EditControls.UIButton cmdSavePres;

		// Token: 0x04001CF3 RID: 7411
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001CF4 RID: 7412
		private global::System.Windows.Forms.Panel pnlKedon;

		// Token: 0x04001CF5 RID: 7413
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtCachDung;

		// Token: 0x04001CF6 RID: 7414
		internal global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001CF7 RID: 7415
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x04001CF8 RID: 7416
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBietduoc;

		// Token: 0x04001CF9 RID: 7417
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdrugtypeCode;

		// Token: 0x04001CFA RID: 7418
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChiDanDungThuoc;

		// Token: 0x04001CFB RID: 7419
		internal global::System.Windows.Forms.Label label10;

		// Token: 0x04001CFC RID: 7420
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChiDanThem;

		// Token: 0x04001CFD RID: 7421
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x04001CFE RID: 7422
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtdrug;

		// Token: 0x04001CFF RID: 7423
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDrugID;

		// Token: 0x04001D00 RID: 7424
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDrug_Name;

		// Token: 0x04001D01 RID: 7425
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x04001D02 RID: 7426
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSolan;

		// Token: 0x04001D03 RID: 7427
		internal global::System.Windows.Forms.Label label18;

		// Token: 0x04001D04 RID: 7428
		internal global::System.Windows.Forms.Label label21;

		// Token: 0x04001D05 RID: 7429
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04001D06 RID: 7430
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtExpire_Date;

		// Token: 0x04001D07 RID: 7431
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoLuongDung;

		// Token: 0x04001D08 RID: 7432
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonViDung;

		// Token: 0x04001D09 RID: 7433
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x04001D0A RID: 7434
		internal global::System.Windows.Forms.Label label31;

		// Token: 0x04001D0B RID: 7435
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTonKho;

		// Token: 0x04001D0C RID: 7436
		internal global::System.Windows.Forms.Label label12;

		// Token: 0x04001D0D RID: 7437
		private global::System.Windows.Forms.ComboBox cboStock;

		// Token: 0x04001D0E RID: 7438
		internal global::System.Windows.Forms.Label label14;

		// Token: 0x04001D0F RID: 7439
		internal global::System.Windows.Forms.Label label17;

		// Token: 0x04001D10 RID: 7440
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSurcharge;

		// Token: 0x04001D11 RID: 7441
		internal global::System.Windows.Forms.Label label13;

		// Token: 0x04001D12 RID: 7442
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPrice;

		// Token: 0x04001D13 RID: 7443
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown nmrQuantity;

		// Token: 0x04001D14 RID: 7444
		internal global::System.Windows.Forms.Label label11;

		// Token: 0x04001D15 RID: 7445
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x04001D16 RID: 7446
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001D17 RID: 7447
		private global::VNS.UCs.VBLine vbLine4;

		// Token: 0x04001D18 RID: 7448
		private global::Janus.Windows.GridEX.GridEX grd_ICD;

		// Token: 0x04001D19 RID: 7449
		private global::Janus.Windows.EditControls.UIButton cmdSearchBenhChinh;

		// Token: 0x04001D1A RID: 7450
		private global::Janus.Windows.EditControls.UIButton cmdSearchBenhPhu;

		// Token: 0x04001D1B RID: 7451
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtChanDoan;

		// Token: 0x04001D1C RID: 7452
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhPhu;

		// Token: 0x04001D1D RID: 7453
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhChinh;

		// Token: 0x04001D1E RID: 7454
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhChinh;

		// Token: 0x04001D1F RID: 7455
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04001D20 RID: 7456
		private global::System.Windows.Forms.Label label46;

		// Token: 0x04001D21 RID: 7457
		private global::System.Windows.Forms.Label label32;

		// Token: 0x04001D22 RID: 7458
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhphu;

		// Token: 0x04001D23 RID: 7459
		internal global::System.Windows.Forms.Label label24;

		// Token: 0x04001D24 RID: 7460
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdiachiBhyt;

		// Token: 0x04001D25 RID: 7461
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHYT;

		// Token: 0x04001D26 RID: 7462
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04001D27 RID: 7463
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04001D28 RID: 7464
		private global::Janus.Windows.EditControls.UIButton cmdDonThuocDaKe;

		// Token: 0x04001D29 RID: 7465
		private global::Janus.Windows.GridEX.EditControls.EditBox txtYearBirth;

		// Token: 0x04001D2A RID: 7466
		private global::Janus.Windows.EditControls.UIButton cmdMauDonThuoc;

		// Token: 0x04001D2B RID: 7467
		internal global::System.Windows.Forms.Label label28;

		// Token: 0x04001D2C RID: 7468
		private global::Janus.Windows.EditControls.UICheckBox chkNgayTaiKham;

		// Token: 0x04001D2D RID: 7469
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayKhamLai;

		// Token: 0x04001D2E RID: 7470
		internal global::System.Windows.Forms.Label label27;

		// Token: 0x04001D2F RID: 7471
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhamLai;

		// Token: 0x04001D30 RID: 7472
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSex;

		// Token: 0x04001D31 RID: 7473
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x04001D32 RID: 7474
		internal global::System.Windows.Forms.Label label20;

		// Token: 0x04001D33 RID: 7475
		private global::Janus.Windows.GridEX.EditControls.EditBox txtLoiDanBS;

		// Token: 0x04001D34 RID: 7476
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04001D35 RID: 7477
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x04001D36 RID: 7478
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04001D37 RID: 7479
		internal global::System.Windows.Forms.Label label23;

		// Token: 0x04001D38 RID: 7480
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectName;

		// Token: 0x04001D39 RID: 7481
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04001D3A RID: 7482
		internal global::System.Windows.Forms.TextBox txtSoDT;

		// Token: 0x04001D3B RID: 7483
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPres_ID;

		// Token: 0x04001D3C RID: 7484
		private global::Janus.Windows.GridEX.EditControls.EditBox txtAddress;

		// Token: 0x04001D3D RID: 7485
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x04001D3E RID: 7486
		internal global::System.Windows.Forms.Label label26;

		// Token: 0x04001D3F RID: 7487
		internal global::System.Windows.Forms.Label label25;

		// Token: 0x04001D40 RID: 7488
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04001D41 RID: 7489
		internal global::System.Windows.Forms.Label label29;

		// Token: 0x04001D42 RID: 7490
		internal global::System.Windows.Forms.Label label1;

		// Token: 0x04001D43 RID: 7491
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04001D44 RID: 7492
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;

		// Token: 0x04001D45 RID: 7493
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04001D46 RID: 7494
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatientID;

		// Token: 0x04001D47 RID: 7495
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04001D48 RID: 7496
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x04001D49 RID: 7497
		private global::System.Windows.Forms.Panel pnlPrint;

		// Token: 0x04001D4A RID: 7498
		private global::Janus.Windows.EditControls.UICheckBox chkAskbeforeDeletedrug;

		// Token: 0x04001D4B RID: 7499
		private global::VNS.UCs.VBLine vbLine5;

		// Token: 0x04001D4C RID: 7500
		private global::System.Windows.Forms.ComboBox cboLaserPrinters;

		// Token: 0x04001D4D RID: 7501
		private global::Janus.Windows.EditControls.UICheckBox chkSaveAndPrint;

		// Token: 0x04001D4E RID: 7502
		private global::Janus.Windows.EditControls.UIComboBox cboPrintPreview;

		// Token: 0x04001D4F RID: 7503
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04001D50 RID: 7504
		private global::Janus.Windows.EditControls.UIComboBox cboA4;

		// Token: 0x04001D51 RID: 7505
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04001D52 RID: 7506
		private global::Janus.Windows.UI.StatusBar.UIStatusBar StatusBar;

		// Token: 0x04001D53 RID: 7507
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04001D54 RID: 7508
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001D55 RID: 7509
		private global::Janus.Windows.GridEX.EditControls.EditBox txtptramdauthe;

		// Token: 0x04001D56 RID: 7510
		internal global::System.Windows.Forms.Label lblphantramdauthe;

		// Token: 0x04001D57 RID: 7511
		internal global::System.Windows.Forms.Label label33;

		// Token: 0x04001D58 RID: 7512
		private global::System.Windows.Forms.Panel pnlChandoanNgoaitru;

		// Token: 0x04001D59 RID: 7513
		private global::Janus.Windows.EditControls.UICheckBox chkAdditional;

		// Token: 0x04001D5A RID: 7514
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x04001D5B RID: 7515
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTinhchat;

		// Token: 0x04001D5C RID: 7516
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioihanke;

		// Token: 0x04001D5D RID: 7517
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x04001D5E RID: 7518
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSobutconlai;

		// Token: 0x04001D5F RID: 7519
		internal global::System.Windows.Forms.Label label34;

		// Token: 0x04001D60 RID: 7520
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonvichiaBut;

		// Token: 0x04001D61 RID: 7521
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;

		// Token: 0x04001D62 RID: 7522
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04001D63 RID: 7523
		private global::System.Windows.Forms.DateTimePicker dtpHennhaclai;

		// Token: 0x04001D64 RID: 7524
		internal global::System.Windows.Forms.Label label37;

		// Token: 0x04001D65 RID: 7525
		private global::System.Windows.Forms.TextBox txtMuithu;

		// Token: 0x04001D66 RID: 7526
		private global::Janus.Windows.EditControls.UICheckBox chkHennhaclai;

		// Token: 0x04001D67 RID: 7527
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydotiem;

		// Token: 0x04001D68 RID: 7528
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x04001D69 RID: 7529
		internal global::System.Windows.Forms.Label label42;

		// Token: 0x04001D6A RID: 7530
		private global::Janus.Windows.GridEX.EditControls.EditBox txtLoaivacxin;

		// Token: 0x04001D6B RID: 7531
		internal global::System.Windows.Forms.Label label41;

		// Token: 0x04001D6C RID: 7532
		internal global::System.Windows.Forms.Label label39;

		// Token: 0x04001D6D RID: 7533
		internal global::System.Windows.Forms.Label label36;

		// Token: 0x04001D6E RID: 7534
		private global::Janus.Windows.GridEX.EditControls.EditBox txtLieuluong;

		// Token: 0x04001D6F RID: 7535
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu;

		// Token: 0x04001D70 RID: 7536
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem;

		// Token: 0x04001D71 RID: 7537
		private global::Janus.Windows.EditControls.UIButton cmdKecongtiem;

		// Token: 0x04001D72 RID: 7538
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtVitritiem;

		// Token: 0x04001D73 RID: 7539
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

		// Token: 0x04001D74 RID: 7540
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04001D75 RID: 7541
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;

		// Token: 0x04001D76 RID: 7542
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpCreatedDate;

		// Token: 0x04001D77 RID: 7543
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x04001D78 RID: 7544
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtMota;
	}
}
