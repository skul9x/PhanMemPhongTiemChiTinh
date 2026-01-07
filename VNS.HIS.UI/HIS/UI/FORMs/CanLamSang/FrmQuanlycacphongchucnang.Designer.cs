namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x020000B6 RID: 182
	public partial class FrmQuanlycacphongchucnang : global::System.Windows.Forms.Form
	{
		// Token: 0x06000F47 RID: 3911 RVA: 0x001D768C File Offset: 0x001D588C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x001D76C4 File Offset: 0x001D58C4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.CanLamSang.FrmQuanlycacphongchucnang));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel2 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel3 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.lblMsg = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.TabInfo = new global::Janus.Windows.UI.Tab.UITab();
			this.tabCapNhap = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grpChiDinhCLS = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lnkMore = new global::System.Windows.Forms.LinkLabel();
			this.flowDynamics = new global::System.Windows.Forms.FlowLayoutPanel();
			this.cmdPrintOld = new global::Janus.Windows.EditControls.UIButton();
			this.txtketluan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label17 = new global::System.Windows.Forms.Label();
			this.pic1 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox1 = new global::WPF.UCs.ImgBox();
			this.ctxImage = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuBrowseImage = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuDeleteImage = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuView = new global::System.Windows.Forms.ToolStripMenuItem();
			this.label9 = new global::System.Windows.Forms.Label();
			this.cboLaserPrinters = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lnkDelFTPImages = new global::System.Windows.Forms.LinkLabel();
			this.lnkGetImagesFromFTP = new global::System.Windows.Forms.LinkLabel();
			this.lnkAutoCorrect = new global::System.Windows.Forms.LinkLabel();
			this.txtMauchuan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.chkInsaukhiluu = new global::Janus.Windows.EditControls.UICheckBox();
			this.lnkSize = new global::System.Windows.Forms.LinkLabel();
			this.chkPreview = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdBrowseMauChuan = new global::Janus.Windows.EditControls.UIButton();
			this.label35 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.chkSaveImg = new global::Janus.Windows.EditControls.UICheckBox();
			this.pic4 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox4 = new global::WPF.UCs.ImgBox();
			this.pic3 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox3 = new global::WPF.UCs.ImgBox();
			this.pic2 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox2 = new global::WPF.UCs.ImgBox();
			this.txtBSChidinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtIdKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGhiChu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label33 = new global::System.Windows.Forms.Label();
			this.cmdSaveBookMark = new global::Janus.Windows.EditControls.UIButton();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtidchidinhchitiet = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtChanDoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtPhongchidinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtIdDichvuChitiet = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTendichvu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtMauKQ = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.grb1 = new global::System.Windows.Forms.GroupBox();
			this.uiButton1 = new global::Janus.Windows.EditControls.UIButton();
			this.label6 = new global::System.Windows.Forms.Label();
			this.dtpNgayhethanBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtTenBN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtIdBenhnhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtram = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtMaluotkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label27 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.uiGroupBox8 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.dtpPrintDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSaveAndAccept = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintRadio = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.chkXacnhan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.tabDanhsach = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolChooseBN = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolAccept = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolUnAccept = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolPrintRadio = new global::System.Windows.Forms.ToolStripMenuItem();
			this.grpTimKiem = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label31 = new global::System.Windows.Forms.Label();
			this.cboObjectType = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtMaluotkham_tk = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtIdBenhnhan_tk = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.txtTenbenhnhan_tk = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label29 = new global::System.Windows.Forms.Label();
			this.dtmTo = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtmFrom = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::System.Windows.Forms.CheckBox();
			this.label34 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.radDaXacNhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radChoXacNhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radChuaXacNhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboPatientSex = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.rtxtLogs = new global::System.Windows.Forms.RichTextBox();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.gridEXExporter2 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.uiGroupBox13 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.statusStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.TabInfo).BeginInit();
			this.TabInfo.SuspendLayout();
			this.tabCapNhap.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpChiDinhCLS).BeginInit();
			this.grpChiDinhCLS.SuspendLayout();
			this.ctxImage.SuspendLayout();
			this.grb1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox8).BeginInit();
			this.uiGroupBox8.SuspendLayout();
			this.tabDanhsach.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpTimKiem).BeginInit();
			this.grpTimKiem.SuspendLayout();
			this.panel2.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox13).BeginInit();
			base.SuspendLayout();
			this.statusStrip1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1,
				this.toolStripStatusLabel2,
				this.toolStripStatusLabel3,
				this.lblMsg
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 724);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(1014, 22);
			this.statusStrip1.TabIndex = 2;
			this.statusStrip1.Text = "statusStrip1";
			this.toolStripStatusLabel1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(95, 17);
			this.toolStripStatusLabel1.Text = "F4: In phiếu        ";
			this.toolStripStatusLabel2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
			this.toolStripStatusLabel2.Size = new global::System.Drawing.Size(69, 17);
			this.toolStripStatusLabel2.Text = "Ctrl+S: Lưu";
			this.toolStripStatusLabel3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
			this.toolStripStatusLabel3.Size = new global::System.Drawing.Size(152, 17);
			this.toolStripStatusLabel3.Text = "Esc: Thoát khỏi chức năng";
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(683, 17);
			this.lblMsg.Spring = true;
			this.lblMsg.Text = "Thông báo";
			this.TabInfo.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.TabInfo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TabInfo.ImageSize = new global::System.Drawing.Size(20, 20);
			this.TabInfo.Location = new global::System.Drawing.Point(0, 0);
			this.TabInfo.Name = "TabInfo";
			this.TabInfo.Size = new global::System.Drawing.Size(1014, 724);
			this.TabInfo.TabIndex = 0;
			this.TabInfo.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabCapNhap,
				this.tabDanhsach,
				this.uiTabPage1
			});
			this.TabInfo.TabStop = false;
			this.TabInfo.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.TabInfo.SelectedTabChanged += new global::Janus.Windows.UI.Tab.TabEventHandler(this.TabInfo_SelectedTabChanged);
			this.TabInfo.ChangingSelectedTab += new global::Janus.Windows.UI.Tab.TabCancelEventHandler(this.TabInfo_ChangingSelectedTab);
			this.TabInfo.TabIndexChanged += new global::System.EventHandler(this.TabInfo_TabIndexChanged);
			this.tabCapNhap.Controls.Add(this.grpChiDinhCLS);
			this.tabCapNhap.Controls.Add(this.grb1);
			this.tabCapNhap.Controls.Add(this.uiGroupBox8);
			this.tabCapNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("tabCapNhap.Image");
			this.tabCapNhap.Location = new global::System.Drawing.Point(1, 27);
			this.tabCapNhap.Name = "tabCapNhap";
			this.tabCapNhap.Size = new global::System.Drawing.Size(1012, 696);
			this.tabCapNhap.TabStop = true;
			this.tabCapNhap.Text = "Cập nhập thông tin";
			this.grpChiDinhCLS.Controls.Add(this.lnkMore);
			this.grpChiDinhCLS.Controls.Add(this.flowDynamics);
			this.grpChiDinhCLS.Controls.Add(this.cmdPrintOld);
			this.grpChiDinhCLS.Controls.Add(this.txtketluan);
			this.grpChiDinhCLS.Controls.Add(this.label17);
			this.grpChiDinhCLS.Controls.Add(this.pic1);
			this.grpChiDinhCLS.Controls.Add(this.label9);
			this.grpChiDinhCLS.Controls.Add(this.label1);
			this.grpChiDinhCLS.Controls.Add(this.lnkDelFTPImages);
			this.grpChiDinhCLS.Controls.Add(this.lnkGetImagesFromFTP);
			this.grpChiDinhCLS.Controls.Add(this.lnkAutoCorrect);
			this.grpChiDinhCLS.Controls.Add(this.txtMauchuan);
			this.grpChiDinhCLS.Controls.Add(this.label8);
			this.grpChiDinhCLS.Controls.Add(this.chkInsaukhiluu);
			this.grpChiDinhCLS.Controls.Add(this.lnkSize);
			this.grpChiDinhCLS.Controls.Add(this.chkPreview);
			this.grpChiDinhCLS.Controls.Add(this.cmdBrowseMauChuan);
			this.grpChiDinhCLS.Controls.Add(this.label35);
			this.grpChiDinhCLS.Controls.Add(this.label15);
			this.grpChiDinhCLS.Controls.Add(this.chkSaveImg);
			this.grpChiDinhCLS.Controls.Add(this.pic4);
			this.grpChiDinhCLS.Controls.Add(this.pic3);
			this.grpChiDinhCLS.Controls.Add(this.pic2);
			this.grpChiDinhCLS.Controls.Add(this.txtBSChidinh);
			this.grpChiDinhCLS.Controls.Add(this.txtIdKham);
			this.grpChiDinhCLS.Controls.Add(this.txtGhiChu);
			this.grpChiDinhCLS.Controls.Add(this.label33);
			this.grpChiDinhCLS.Controls.Add(this.cmdSaveBookMark);
			this.grpChiDinhCLS.Controls.Add(this.label19);
			this.grpChiDinhCLS.Controls.Add(this.txtidchidinhchitiet);
			this.grpChiDinhCLS.Controls.Add(this.txtChanDoan);
			this.grpChiDinhCLS.Controls.Add(this.label18);
			this.grpChiDinhCLS.Controls.Add(this.txtPhongchidinh);
			this.grpChiDinhCLS.Controls.Add(this.label16);
			this.grpChiDinhCLS.Controls.Add(this.txtIdDichvuChitiet);
			this.grpChiDinhCLS.Controls.Add(this.txtTendichvu);
			this.grpChiDinhCLS.Controls.Add(this.label10);
			this.grpChiDinhCLS.Controls.Add(this.label11);
			this.grpChiDinhCLS.Controls.Add(this.dtInputDate);
			this.grpChiDinhCLS.Controls.Add(this.label12);
			this.grpChiDinhCLS.Controls.Add(this.txtMauKQ);
			this.grpChiDinhCLS.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpChiDinhCLS.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpChiDinhCLS.Location = new global::System.Drawing.Point(0, 99);
			this.grpChiDinhCLS.Name = "grpChiDinhCLS";
			this.grpChiDinhCLS.Size = new global::System.Drawing.Size(1012, 551);
			this.grpChiDinhCLS.TabIndex = 1;
			this.grpChiDinhCLS.Text = "Thông tin kết quả";
			this.grpChiDinhCLS.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.lnkMore.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkMore.Location = new global::System.Drawing.Point(20, 91);
			this.lnkMore.Name = "lnkMore";
			this.lnkMore.Size = new global::System.Drawing.Size(83, 23);
			this.lnkMore.TabIndex = 500;
			this.lnkMore.TabStop = true;
			this.lnkMore.Text = "Thêm giá trị";
			this.toolTip1.SetToolTip(this.lnkMore, "Nhấn vào đây để thêm các giá trị kết quả ứng với dịch vụ CĐHA đang chọn(Có thể thực hiện ở cả danh mục dịch vụ Cận lâm sàng chi tiết)");
			this.flowDynamics.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.flowDynamics.AutoScroll = true;
			this.flowDynamics.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.flowDynamics.Location = new global::System.Drawing.Point(108, 70);
			this.flowDynamics.Name = "flowDynamics";
			this.flowDynamics.Size = new global::System.Drawing.Size(721, 425);
			this.flowDynamics.TabIndex = 19;
			this.flowDynamics.TabStop = true;
			this.cmdPrintOld.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintOld.Image");
			this.cmdPrintOld.Location = new global::System.Drawing.Point(31, 240);
			this.cmdPrintOld.Name = "cmdPrintOld";
			this.cmdPrintOld.Size = new global::System.Drawing.Size(32, 23);
			this.cmdPrintOld.TabIndex = 516;
			this.cmdPrintOld.TabStop = false;
			this.cmdPrintOld.Visible = false;
			this.cmdPrintOld.Click += new global::System.EventHandler(this.cmdPrintOld_Click);
			this.txtketluan._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtketluan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtketluan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtketluan.AddValues = true;
			this.txtketluan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.txtketluan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtketluan.AutoCompleteList");
			this.txtketluan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtketluan.CaseSensitive = false;
			this.txtketluan.CompareNoID = true;
			this.txtketluan.DefaultCode = "-1";
			this.txtketluan.DefaultID = "-1";
			this.txtketluan.Drug_ID = null;
			this.txtketluan.ExtraWidth = 0;
			this.txtketluan.FillValueAfterSelect = false;
			this.txtketluan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtketluan.LOAI_DANHMUC = null;
			this.txtketluan.Location = new global::System.Drawing.Point(108, 500);
			this.txtketluan.MaxHeight = 200;
			this.txtketluan.MinTypedCharacters = 2;
			this.txtketluan.Multiline = true;
			this.txtketluan.MyCode = "-1";
			this.txtketluan.MyID = "-1";
			this.txtketluan.Name = "txtketluan";
			this.txtketluan.RaiseEvent = false;
			this.txtketluan.RaiseEventEnter = false;
			this.txtketluan.RaiseEventEnterWhenEmpty = false;
			this.txtketluan.SelectedIndex = -1;
			this.txtketluan.Size = new global::System.Drawing.Size(721, 45);
			this.txtketluan.splitChar = '@';
			this.txtketluan.splitCharIDAndCode = '#';
			this.txtketluan.TabIndex = 513;
			this.txtketluan.TakeCode = false;
			this.txtketluan.txtMyCode = null;
			this.txtketluan.txtMyCode_Edit = null;
			this.txtketluan.txtMyID = null;
			this.txtketluan.txtMyID_Edit = null;
			this.txtketluan.txtMyName = null;
			this.txtketluan.txtMyName_Edit = null;
			this.txtketluan.txtNext = null;
			this.label17.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(6, 498);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(97, 21);
			this.label17.TabIndex = 512;
			this.label17.Text = "Kết luận:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pic1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic1.ContextMenuStrip = this.ctxImage;
			this.pic1.Location = new global::System.Drawing.Point(835, 18);
			this.pic1.Name = "pic1";
			this.pic1.Size = new global::System.Drawing.Size(166, 122);
			this.pic1.TabIndex = 477;
			this.pic1.TabStop = false;
			this.pic1.Text = "elementHost1";
			this.pic1.Child = this.imgBox1;
			this.ctxImage.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuBrowseImage,
				this.mnuDeleteImage,
				this.toolStripMenuItem1,
				this.mnuView
			});
			this.ctxImage.Name = "contextMenuStrip1";
			this.ctxImage.Size = new global::System.Drawing.Size(127, 76);
			this.mnuBrowseImage.Name = "mnuBrowseImage";
			this.mnuBrowseImage.Size = new global::System.Drawing.Size(126, 22);
			this.mnuBrowseImage.Text = "Chọn ảnh";
			this.mnuDeleteImage.Name = "mnuDeleteImage";
			this.mnuDeleteImage.Size = new global::System.Drawing.Size(126, 22);
			this.mnuDeleteImage.Text = "Hủy ảnh";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(123, 6);
			this.mnuView.Name = "mnuView";
			this.mnuView.Size = new global::System.Drawing.Size(126, 22);
			this.mnuView.Text = "View ảnh";
			this.label9.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Black;
			this.label9.Location = new global::System.Drawing.Point(12, 320);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(80, 21);
			this.label9.TabIndex = 511;
			this.label9.Text = "Chọn máy in:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Visible = false;
			this.cboLaserPrinters.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboLaserPrinters.BackColor = global::System.Drawing.Color.White;
			this.cboLaserPrinters.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLaserPrinters.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboLaserPrinters.FormattingEnabled = true;
			this.cboLaserPrinters.Location = new global::System.Drawing.Point(835, 15);
			this.cboLaserPrinters.Name = "cboLaserPrinters";
			this.cboLaserPrinters.Size = new global::System.Drawing.Size(166, 22);
			this.cboLaserPrinters.TabIndex = 510;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.ForeColor = global::System.Drawing.Color.Navy;
			this.label1.Location = new global::System.Drawing.Point(46, 266);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(10, 21);
			this.label1.TabIndex = 474;
			this.label1.Text = "Ngày hết hạn BHYT:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Visible = false;
			this.lnkDelFTPImages.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lnkDelFTPImages.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkDelFTPImages.Location = new global::System.Drawing.Point(4, 378);
			this.lnkDelFTPImages.Name = "lnkDelFTPImages";
			this.lnkDelFTPImages.Size = new global::System.Drawing.Size(88, 16);
			this.lnkDelFTPImages.TabIndex = 509;
			this.lnkDelFTPImages.TabStop = true;
			this.lnkDelFTPImages.Text = "Xóa ảnh download từ FTP?";
			this.lnkDelFTPImages.Visible = false;
			this.lnkGetImagesFromFTP.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lnkGetImagesFromFTP.AutoSize = true;
			this.lnkGetImagesFromFTP.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkGetImagesFromFTP.Location = new global::System.Drawing.Point(6, 349);
			this.lnkGetImagesFromFTP.Name = "lnkGetImagesFromFTP";
			this.lnkGetImagesFromFTP.Size = new global::System.Drawing.Size(99, 16);
			this.lnkGetImagesFromFTP.TabIndex = 508;
			this.lnkGetImagesFromFTP.TabStop = true;
			this.lnkGetImagesFromFTP.Text = "Lấy ảnh từ FTP";
			this.lnkGetImagesFromFTP.Visible = false;
			this.lnkAutoCorrect.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.lnkAutoCorrect.AutoSize = true;
			this.lnkAutoCorrect.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkAutoCorrect.Location = new global::System.Drawing.Point(6, 399);
			this.lnkAutoCorrect.Name = "lnkAutoCorrect";
			this.lnkAutoCorrect.Size = new global::System.Drawing.Size(77, 16);
			this.lnkAutoCorrect.TabIndex = 507;
			this.lnkAutoCorrect.TabStop = true;
			this.lnkAutoCorrect.Text = "AutoCorrect";
			this.lnkAutoCorrect.Visible = false;
			this.txtMauchuan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauchuan.Location = new global::System.Drawing.Point(510, 43);
			this.txtMauchuan.Name = "txtMauchuan";
			this.txtMauchuan.ReadOnly = true;
			this.txtMauchuan.Size = new global::System.Drawing.Size(319, 21);
			this.txtMauchuan.TabIndex = 90;
			this.txtMauchuan.TabStop = false;
			this.txtMauchuan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(10, 43);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(94, 21);
			this.label8.TabIndex = 506;
			this.label8.Text = "Loại kết quả:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkInsaukhiluu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkInsaukhiluu.Checked = true;
			this.chkInsaukhiluu.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkInsaukhiluu.Location = new global::System.Drawing.Point(53, 281);
			this.chkInsaukhiluu.Name = "chkInsaukhiluu";
			this.chkInsaukhiluu.Size = new global::System.Drawing.Size(10, 23);
			this.chkInsaukhiluu.TabIndex = 502;
			this.chkInsaukhiluu.TabStop = false;
			this.chkInsaukhiluu.Text = "In ngay sau khi lưu";
			this.chkInsaukhiluu.Visible = false;
			this.chkInsaukhiluu.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.lnkSize.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.lnkSize.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkSize.Location = new global::System.Drawing.Point(53, 252);
			this.lnkSize.Name = "lnkSize";
			this.lnkSize.Size = new global::System.Drawing.Size(10, 14);
			this.lnkSize.TabIndex = 501;
			this.lnkSize.TabStop = true;
			this.lnkSize.Text = "Cấu hình kích thước";
			this.toolTip1.SetToolTip(this.lnkSize, "Nhấn vào đây để cấu hình kích thước cho các đối tượng nhập kết quả");
			this.lnkSize.Visible = false;
			this.chkPreview.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkPreview.Checked = true;
			this.chkPreview.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkPreview.Location = new global::System.Drawing.Point(53, 310);
			this.chkPreview.Name = "chkPreview";
			this.chkPreview.Size = new global::System.Drawing.Size(10, 23);
			this.chkPreview.TabIndex = 499;
			this.chkPreview.TabStop = false;
			this.chkPreview.Text = "Xem trước khi in?";
			this.chkPreview.Visible = false;
			this.chkPreview.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdBrowseMauChuan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdBrowseMauChuan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBrowseMauChuan.Image");
			this.cmdBrowseMauChuan.Location = new global::System.Drawing.Point(24, 252);
			this.cmdBrowseMauChuan.Name = "cmdBrowseMauChuan";
			this.cmdBrowseMauChuan.Size = new global::System.Drawing.Size(32, 23);
			this.cmdBrowseMauChuan.TabIndex = 497;
			this.cmdBrowseMauChuan.TabStop = false;
			this.cmdBrowseMauChuan.Visible = false;
			this.label35.AutoSize = true;
			this.label35.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label35.Location = new global::System.Drawing.Point(409, 46);
			this.label35.Name = "label35";
			this.label35.Size = new global::System.Drawing.Size(99, 15);
			this.label35.TabIndex = 496;
			this.label35.Text = "Tên file mẫu KQ:";
			this.toolTip1.SetToolTip(this.label35, "Là mẫu in chuẩn do nhà cung cấp phần mềm cấu hình");
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(8, 70);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(97, 21);
			this.label15.TabIndex = 488;
			this.label15.Text = "Nhập kết quả:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkSaveImg.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkSaveImg.Checked = true;
			this.chkSaveImg.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkSaveImg.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSaveImg.ForeColor = global::System.Drawing.Color.Navy;
			this.chkSaveImg.Location = new global::System.Drawing.Point(835, 517);
			this.chkSaveImg.Name = "chkSaveImg";
			this.chkSaveImg.Size = new global::System.Drawing.Size(171, 27);
			this.chkSaveImg.TabIndex = 6;
			this.chkSaveImg.TabStop = false;
			this.chkSaveImg.Text = "Lưu lại hình ảnh? ";
			this.toolTip1.SetToolTip(this.chkSaveImg, "Chọn mục này nếu muốn khi nhấn Lưu thì sẽ cập nhật lại cả phần hình ảnh. Nếu không chọn thì chỉ cập nhật thông tin kết quả");
			this.chkSaveImg.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.pic4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic4.ContextMenuStrip = this.ctxImage;
			this.pic4.Location = new global::System.Drawing.Point(835, 272);
			this.pic4.Name = "pic4";
			this.pic4.Size = new global::System.Drawing.Size(166, 122);
			this.pic4.TabIndex = 480;
			this.pic4.TabStop = false;
			this.pic4.Text = "elementHost3";
			this.pic4.Child = this.imgBox4;
			this.pic3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic3.ContextMenuStrip = this.ctxImage;
			this.pic3.Location = new global::System.Drawing.Point(835, 145);
			this.pic3.Name = "pic3";
			this.pic3.Size = new global::System.Drawing.Size(166, 122);
			this.pic3.TabIndex = 479;
			this.pic3.TabStop = false;
			this.pic3.Text = "elementHost4";
			this.pic3.Child = this.imgBox3;
			this.pic2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic2.ContextMenuStrip = this.ctxImage;
			this.pic2.Location = new global::System.Drawing.Point(835, 399);
			this.pic2.Name = "pic2";
			this.pic2.Size = new global::System.Drawing.Size(166, 116);
			this.pic2.TabIndex = 478;
			this.pic2.TabStop = false;
			this.pic2.Text = "elementHost2";
			this.pic2.Child = this.imgBox2;
			this.txtBSChidinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBSChidinh.Location = new global::System.Drawing.Point(510, 18);
			this.txtBSChidinh.Name = "txtBSChidinh";
			this.txtBSChidinh.ReadOnly = true;
			this.txtBSChidinh.Size = new global::System.Drawing.Size(319, 21);
			this.txtBSChidinh.TabIndex = 14;
			this.txtBSChidinh.TabStop = false;
			this.txtBSChidinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtIdKham.BackColor = global::System.Drawing.Color.White;
			this.txtIdKham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdKham.Location = new global::System.Drawing.Point(94, 220);
			this.txtIdKham.Name = "txtIdKham";
			this.txtIdKham.ReadOnly = true;
			this.txtIdKham.Size = new global::System.Drawing.Size(10, 21);
			this.txtIdKham.TabIndex = 476;
			this.txtIdKham.TabStop = false;
			this.txtIdKham.Text = "999999";
			this.txtIdKham.Visible = false;
			this.txtGhiChu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtGhiChu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGhiChu.Location = new global::System.Drawing.Point(53, 218);
			this.txtGhiChu.Name = "txtGhiChu";
			this.txtGhiChu.Size = new global::System.Drawing.Size(10, 21);
			this.txtGhiChu.TabIndex = 18;
			this.txtGhiChu.TabStop = false;
			this.txtGhiChu.Visible = false;
			this.label33.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label33.Location = new global::System.Drawing.Point(78, 298);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(10, 21);
			this.label33.TabIndex = 33;
			this.label33.Text = "Ghi chú";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label33.Visible = false;
			this.cmdSaveBookMark.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaveBookMark.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveBookMark.Image");
			this.cmdSaveBookMark.Location = new global::System.Drawing.Point(1075, 469);
			this.cmdSaveBookMark.Name = "cmdSaveBookMark";
			this.cmdSaveBookMark.Size = new global::System.Drawing.Size(106, 27);
			this.cmdSaveBookMark.TabIndex = 27;
			this.cmdSaveBookMark.TabStop = false;
			this.cmdSaveBookMark.Text = "&Lưu sổ tay";
			this.label19.AutoSize = true;
			this.label19.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(13, 297);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(17, 15);
			this.label19.TabIndex = 24;
			this.label19.Text = "Id";
			this.label19.Visible = false;
			this.txtidchidinhchitiet.Enabled = false;
			this.txtidchidinhchitiet.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtidchidinhchitiet.Location = new global::System.Drawing.Point(69, 218);
			this.txtidchidinhchitiet.Name = "txtidchidinhchitiet";
			this.txtidchidinhchitiet.ReadOnly = true;
			this.txtidchidinhchitiet.Size = new global::System.Drawing.Size(10, 23);
			this.txtidchidinhchitiet.TabIndex = 13;
			this.txtidchidinhchitiet.TabStop = false;
			this.txtidchidinhchitiet.Visible = false;
			this.txtChanDoan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan.Location = new global::System.Drawing.Point(23, 218);
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.ReadOnly = true;
			this.txtChanDoan.Size = new global::System.Drawing.Size(10, 21);
			this.txtChanDoan.TabIndex = 17;
			this.txtChanDoan.TabStop = false;
			this.txtChanDoan.Visible = false;
			this.label18.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(61, 298);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(10, 21);
			this.label18.TabIndex = 21;
			this.label18.Text = "Chẩn đoán";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Visible = false;
			this.txtPhongchidinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPhongchidinh.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhongchidinh.Location = new global::System.Drawing.Point(37, 218);
			this.txtPhongchidinh.Name = "txtPhongchidinh";
			this.txtPhongchidinh.ReadOnly = true;
			this.txtPhongchidinh.Size = new global::System.Drawing.Size(10, 21);
			this.txtPhongchidinh.TabIndex = 16;
			this.txtPhongchidinh.TabStop = false;
			this.txtPhongchidinh.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(69, 277);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(10, 21);
			this.label16.TabIndex = 16;
			this.label16.Text = "Phòng chỉ định";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Visible = false;
			this.txtIdDichvuChitiet.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIdDichvuChitiet.Location = new global::System.Drawing.Point(82, 220);
			this.txtIdDichvuChitiet.Name = "txtIdDichvuChitiet";
			this.txtIdDichvuChitiet.Size = new global::System.Drawing.Size(10, 21);
			this.txtIdDichvuChitiet.TabIndex = 476;
			this.txtIdDichvuChitiet.TabStop = false;
			this.txtIdDichvuChitiet.Visible = false;
			this.txtTendichvu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTendichvu.ForeColor = global::System.Drawing.Color.Navy;
			this.txtTendichvu.Location = new global::System.Drawing.Point(108, 18);
			this.txtTendichvu.Name = "txtTendichvu";
			this.txtTendichvu.ReadOnly = true;
			this.txtTendichvu.Size = new global::System.Drawing.Size(296, 21);
			this.txtTendichvu.TabIndex = 15;
			this.txtTendichvu.TabStop = false;
			this.txtTendichvu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(409, 19);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(102, 21);
			this.label10.TabIndex = 5;
			this.label10.Text = "Bác sỹ chỉ định:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(9, 19);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(95, 21);
			this.label11.TabIndex = 2;
			this.label11.Text = "Tên dịch vụ:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInputDate.CustomFormat = "dd/MM/yyyy";
			this.dtInputDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInputDate.DropDownCalendar.Name = "";
			this.dtInputDate.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInputDate.Location = new global::System.Drawing.Point(7, 217);
			this.dtInputDate.Name = "dtInputDate";
			this.dtInputDate.ShowUpDown = true;
			this.dtInputDate.Size = new global::System.Drawing.Size(10, 21);
			this.dtInputDate.TabIndex = 12;
			this.dtInputDate.TabStop = false;
			this.dtInputDate.Value = new global::System.DateTime(2014, 10, 19, 0, 0, 0, 0);
			this.dtInputDate.Visible = false;
			this.label12.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(28, 299);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(10, 21);
			this.label12.TabIndex = 0;
			this.label12.Text = "Ngày thực hiện";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Visible = false;
			this.txtMauKQ._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtMauKQ._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKQ._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMauKQ.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMauKQ.AutoCompleteList");
			this.txtMauKQ.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMauKQ.CaseSensitive = false;
			this.txtMauKQ.CompareNoID = true;
			this.txtMauKQ.DefaultCode = "-1";
			this.txtMauKQ.DefaultID = "-1";
			this.txtMauKQ.Drug_ID = null;
			this.txtMauKQ.ExtraWidth = 0;
			this.txtMauKQ.FillValueAfterSelect = false;
			this.txtMauKQ.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKQ.Location = new global::System.Drawing.Point(108, 43);
			this.txtMauKQ.MaxHeight = 289;
			this.txtMauKQ.MinTypedCharacters = 2;
			this.txtMauKQ.MyCode = "-1";
			this.txtMauKQ.MyID = "-1";
			this.txtMauKQ.MyText = "";
			this.txtMauKQ.Name = "txtMauKQ";
			this.txtMauKQ.RaiseEvent = true;
			this.txtMauKQ.RaiseEventEnter = true;
			this.txtMauKQ.RaiseEventEnterWhenEmpty = false;
			this.txtMauKQ.SelectedIndex = -1;
			this.txtMauKQ.Size = new global::System.Drawing.Size(296, 21);
			this.txtMauKQ.splitChar = '@';
			this.txtMauKQ.splitCharIDAndCode = '#';
			this.txtMauKQ.TabIndex = 18;
			this.txtMauKQ.TakeCode = false;
			this.txtMauKQ.txtMyCode = null;
			this.txtMauKQ.txtMyCode_Edit = null;
			this.txtMauKQ.txtMyID = null;
			this.txtMauKQ.txtMyID_Edit = null;
			this.txtMauKQ.txtMyName = null;
			this.txtMauKQ.txtMyName_Edit = null;
			this.txtMauKQ.txtNext = null;
			this.grb1.BackColor = global::System.Drawing.SystemColors.Control;
			this.grb1.Controls.Add(this.uiButton1);
			this.grb1.Controls.Add(this.label6);
			this.grb1.Controls.Add(this.dtpNgayhethanBHYT);
			this.grb1.Controls.Add(this.txtDiaChi);
			this.grb1.Controls.Add(this.txtGioitinh);
			this.grb1.Controls.Add(this.txtTuoi);
			this.grb1.Controls.Add(this.txtDiachiBHYT);
			this.grb1.Controls.Add(this.label13);
			this.grb1.Controls.Add(this.txtTenBN);
			this.grb1.Controls.Add(this.label20);
			this.grb1.Controls.Add(this.txtIdBenhnhan);
			this.grb1.Controls.Add(this.txtPtram);
			this.grb1.Controls.Add(this.label14);
			this.grb1.Controls.Add(this.txtMaluotkham);
			this.grb1.Controls.Add(this.label23);
			this.grb1.Controls.Add(this.txtObjectType_Name);
			this.grb1.Controls.Add(this.label26);
			this.grb1.Controls.Add(this.label27);
			this.grb1.Controls.Add(this.txtSoBHYT);
			this.grb1.Controls.Add(this.label22);
			this.grb1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grb1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grb1.Location = new global::System.Drawing.Point(0, 0);
			this.grb1.Name = "grb1";
			this.grb1.Size = new global::System.Drawing.Size(1012, 99);
			this.grb1.TabIndex = 4;
			this.grb1.TabStop = false;
			this.grb1.Text = "Thông tin Bệnh nhân";
			this.uiButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiButton1.Image");
			this.uiButton1.ImageSize = new global::System.Drawing.Size(20, 20);
			this.uiButton1.Location = new global::System.Drawing.Point(252, 19);
			this.uiButton1.Name = "uiButton1";
			this.uiButton1.Size = new global::System.Drawing.Size(30, 26);
			this.uiButton1.TabIndex = 476;
			this.uiButton1.TabStop = false;
			this.uiButton1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label6.ForeColor = global::System.Drawing.Color.Navy;
			this.label6.Location = new global::System.Drawing.Point(3, 72);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(102, 21);
			this.label6.TabIndex = 477;
			this.label6.Text = "Địa chỉ thẻ BHYT:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhethanBHYT.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayhethanBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhethanBHYT.DropDownCalendar.Name = "";
			this.dtpNgayhethanBHYT.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayhethanBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhethanBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.dtpNgayhethanBHYT.Location = new global::System.Drawing.Point(725, 71);
			this.dtpNgayhethanBHYT.Name = "dtpNgayhethanBHYT";
			this.dtpNgayhethanBHYT.ReadOnly = true;
			this.dtpNgayhethanBHYT.ShowUpDown = true;
			this.dtpNgayhethanBHYT.Size = new global::System.Drawing.Size(104, 21);
			this.dtpNgayhethanBHYT.TabIndex = 11;
			this.dtpNgayhethanBHYT.TabStop = false;
			this.dtpNgayhethanBHYT.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpNgayhethanBHYT.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(108, 47);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(296, 21);
			this.txtDiaChi.TabIndex = 6;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtGioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGioitinh.Location = new global::System.Drawing.Point(722, 21);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(35, 21);
			this.txtGioitinh.TabIndex = 4;
			this.txtGioitinh.TabStop = false;
			this.txtGioitinh.Text = "Nam";
			this.txtGioitinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTuoi.BackColor = global::System.Drawing.Color.White;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTuoi.Location = new global::System.Drawing.Point(761, 21);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(68, 21);
			this.txtTuoi.TabIndex = 5;
			this.txtTuoi.TabStop = false;
			this.txtTuoi.Text = "47 tuổi";
			this.txtTuoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(108, 72);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(296, 21);
			this.txtDiachiBHYT.TabIndex = 8;
			this.txtDiachiBHYT.TabStop = false;
			this.txtDiachiBHYT.Text = "Địa chỉ thẻ BHYT";
			this.txtDiachiBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label13.Location = new global::System.Drawing.Point(20, 20);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(86, 21);
			this.label13.TabIndex = 461;
			this.label13.Text = "Mã lần khám:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label13, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.txtTenBN.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBN.ForeColor = global::System.Drawing.Color.Black;
			this.txtTenBN.Location = new global::System.Drawing.Point(510, 20);
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.ReadOnly = true;
			this.txtTenBN.Size = new global::System.Drawing.Size(209, 23);
			this.txtTenBN.TabIndex = 3;
			this.txtTenBN.TabStop = false;
			this.txtTenBN.Text = "Nguyễn Thị Huyền Trang";
			this.txtTenBN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label20.Location = new global::System.Drawing.Point(405, 21);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(99, 21);
			this.label20.TabIndex = 459;
			this.label20.Text = "Tên Bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIdBenhnhan.BackColor = global::System.Drawing.Color.White;
			this.txtIdBenhnhan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdBenhnhan.Location = new global::System.Drawing.Point(337, 21);
			this.txtIdBenhnhan.Name = "txtIdBenhnhan";
			this.txtIdBenhnhan.ReadOnly = true;
			this.txtIdBenhnhan.Size = new global::System.Drawing.Size(67, 21);
			this.txtIdBenhnhan.TabIndex = 2;
			this.txtIdBenhnhan.TabStop = false;
			this.txtIdBenhnhan.Text = "999999";
			this.txtIdBenhnhan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtIdBenhnhan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPtram.BackColor = global::System.Drawing.Color.White;
			this.txtPtram.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtram.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.txtPtram.Location = new global::System.Drawing.Point(672, 71);
			this.txtPtram.Name = "txtPtram";
			this.txtPtram.ReadOnly = true;
			this.txtPtram.Size = new global::System.Drawing.Size(47, 21);
			this.txtPtram.TabIndex = 10;
			this.txtPtram.TabStop = false;
			this.txtPtram.Text = "100%";
			this.txtPtram.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label14.Location = new global::System.Drawing.Point(288, 21);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(43, 21);
			this.label14.TabIndex = 460;
			this.label14.Text = "Mã BN";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaluotkham.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaluotkham.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaluotkham.Location = new global::System.Drawing.Point(108, 19);
			this.txtMaluotkham.MaxLength = 8;
			this.txtMaluotkham.Name = "txtMaluotkham";
			this.txtMaluotkham.Size = new global::System.Drawing.Size(141, 26);
			this.txtMaluotkham.TabIndex = 0;
			this.txtMaluotkham.Text = "14023674";
			this.txtMaluotkham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtMaluotkham, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.txtMaluotkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaluotkham.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtPatient_Code_KeyDown);
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label23.Location = new global::System.Drawing.Point(2, 47);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(102, 21);
			this.label23.TabIndex = 472;
			this.label23.Text = "Địa chỉ BN:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(510, 47);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(319, 21);
			this.txtObjectType_Name.TabIndex = 7;
			this.txtObjectType_Name.TabStop = false;
			this.txtObjectType_Name.Text = "Bảo hiểm Y tế";
			this.txtObjectType_Name.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtObjectType_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label26.Location = new global::System.Drawing.Point(405, 46);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(99, 21);
			this.label26.TabIndex = 470;
			this.label26.Text = "Đối tượng KCB:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label27.ForeColor = global::System.Drawing.Color.Navy;
			this.label27.Location = new global::System.Drawing.Point(405, 72);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(99, 21);
			this.label27.TabIndex = 471;
			this.label27.Text = "Mã thẻ BHYT:";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(510, 71);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(156, 21);
			this.txtSoBHYT.TabIndex = 9;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.Text = "GD7370100102598";
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label22.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label22.AutoSize = true;
			this.label22.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.Color.Red;
			this.label22.Location = new global::System.Drawing.Point(1626, 160);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(11, 14);
			this.label22.TabIndex = 31;
			this.label22.Text = "*";
			this.uiGroupBox8.Controls.Add(this.label7);
			this.uiGroupBox8.Controls.Add(this.dtpPrintDate);
			this.uiGroupBox8.Controls.Add(this.cmdExit);
			this.uiGroupBox8.Controls.Add(this.cmdSaveAndAccept);
			this.uiGroupBox8.Controls.Add(this.cmdPrintRadio);
			this.uiGroupBox8.Controls.Add(this.cmdSave);
			this.uiGroupBox8.Controls.Add(this.chkXacnhan);
			this.uiGroupBox8.Controls.Add(this.cboLaserPrinters);
			this.uiGroupBox8.Controls.Add(this.cmdConfig);
			this.uiGroupBox8.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox8.Location = new global::System.Drawing.Point(0, 650);
			this.uiGroupBox8.Name = "uiGroupBox8";
			this.uiGroupBox8.Size = new global::System.Drawing.Size(1012, 46);
			this.uiGroupBox8.TabIndex = 2;
			this.uiGroupBox8.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(58, 14);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(52, 21);
			this.label7.TabIndex = 33;
			this.label7.Text = "Ngày in:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpPrintDate.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpPrintDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpPrintDate.DropDownCalendar.Name = "";
			this.dtpPrintDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpPrintDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpPrintDate.Location = new global::System.Drawing.Point(113, 14);
			this.dtpPrintDate.Name = "dtpPrintDate";
			this.dtpPrintDate.ShowUpDown = true;
			this.dtpPrintDate.Size = new global::System.Drawing.Size(142, 21);
			this.dtpPrintDate.TabIndex = 94;
			this.dtpPrintDate.TabStop = false;
			this.dtpPrintDate.Value = new global::System.DateTime(2014, 10, 19, 0, 0, 0, 0);
			this.dtpPrintDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(1074, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(106, 27);
			this.cmdExit.TabIndex = 95;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdSaveAndAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSaveAndAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveAndAccept.Image");
			this.cmdSaveAndAccept.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveAndAccept.Location = new global::System.Drawing.Point(555, 11);
			this.cmdSaveAndAccept.Name = "cmdSaveAndAccept";
			this.cmdSaveAndAccept.Size = new global::System.Drawing.Size(133, 30);
			this.cmdSaveAndAccept.TabIndex = 92;
			this.cmdSaveAndAccept.Text = "Duyệt kết quả";
			this.cmdSaveAndAccept.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSaveAndAccept.Click += new global::System.EventHandler(this.cmdSaveAndAccept_Click);
			this.cmdPrintRadio.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrintRadio.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintRadio.Image");
			this.cmdPrintRadio.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrintRadio.Location = new global::System.Drawing.Point(694, 11);
			this.cmdPrintRadio.Name = "cmdPrintRadio";
			this.cmdPrintRadio.Size = new global::System.Drawing.Size(133, 30);
			this.cmdPrintRadio.TabIndex = 93;
			this.cmdPrintRadio.Text = "In kết quả(F4)";
			this.cmdPrintRadio.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrintRadio.Click += new global::System.EventHandler(this.cmdPrintRadio_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(416, 11);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(133, 30);
			this.cmdSave.TabIndex = 91;
			this.cmdSave.Text = "Lưu và in(Ctrl+S)";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.chkXacnhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkXacnhan.ForeColor = global::System.Drawing.Color.Navy;
			this.chkXacnhan.Location = new global::System.Drawing.Point(262, 14);
			this.chkXacnhan.Name = "chkXacnhan";
			this.chkXacnhan.Size = new global::System.Drawing.Size(171, 23);
			this.chkXacnhan.TabIndex = 7;
			this.chkXacnhan.TabStop = false;
			this.chkXacnhan.Text = "Đã xác nhận kết quả?";
			this.toolTip1.SetToolTip(this.chkXacnhan, "Chọn mục này nếu muốn kết thúc nhập kết quả cho cận lâm sàng đang chọn(Nếu kết thúc, các bác sĩ ở phòng khám có thể xem kết quả này)");
			this.chkXacnhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.Location = new global::System.Drawing.Point(5, 11);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(42, 29);
			this.cmdConfig.TabIndex = 504;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.tabDanhsach.Controls.Add(this.grdList);
			this.tabDanhsach.Controls.Add(this.grpTimKiem);
			this.tabDanhsach.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("tabDanhsach.Image");
			this.tabDanhsach.Location = new global::System.Drawing.Point(1, 27);
			this.tabDanhsach.Name = "tabDanhsach";
			this.tabDanhsach.Size = new global::System.Drawing.Size(1012, 696);
			this.tabDanhsach.TabStop = true;
			this.tabDanhsach.Text = "Danh sách bệnh nhân chờ";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.AutoEdit = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân làm chỉ định cận lâm sàng</FilterRowInfoText></LocalizableData>";
			this.grdList.ContextMenuStrip = this.contextMenuStrip1;
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 128);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1012, 568);
			this.grdList.TabIndex = 1;
			this.grdList.TabStop = false;
			this.toolTip1.SetToolTip(this.grdList, "Nhấn nút cập nhật hoặc Kích đúp chuột vào dịch vụ để bắt đầu nhập kết quả");
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdList.ColumnButtonClick += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdList_ColumnButtonClick);
			this.grdList.ApplyingFilter += new global::System.ComponentModel.CancelEventHandler(this.grdList_ApplyingFilter);
			this.grdList.DoubleClick += new global::System.EventHandler(this.grdList_DoubleClick);
			this.contextMenuStrip1.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolChooseBN,
				this.toolAccept,
				this.toolUnAccept,
				this.toolPrintRadio
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(181, 108);
			this.toolChooseBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolChooseBN.Image");
			this.toolChooseBN.Name = "toolChooseBN";
			this.toolChooseBN.Size = new global::System.Drawing.Size(180, 26);
			this.toolChooseBN.Text = "Nhập kết quả";
			this.toolChooseBN.Click += new global::System.EventHandler(this.toolChooseBN_Click);
			this.toolAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolAccept.Image");
			this.toolAccept.Name = "toolAccept";
			this.toolAccept.Size = new global::System.Drawing.Size(180, 26);
			this.toolAccept.Text = "Xác nhận thực hiện";
			this.toolAccept.Click += new global::System.EventHandler(this.toolAccept_Click);
			this.toolUnAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolUnAccept.Image");
			this.toolUnAccept.Name = "toolUnAccept";
			this.toolUnAccept.Size = new global::System.Drawing.Size(180, 26);
			this.toolUnAccept.Text = "Hủy xác nhận";
			this.toolUnAccept.Click += new global::System.EventHandler(this.toolUnAccept_Click);
			this.toolPrintRadio.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolPrintRadio.Image");
			this.toolPrintRadio.Name = "toolPrintRadio";
			this.toolPrintRadio.Size = new global::System.Drawing.Size(180, 26);
			this.toolPrintRadio.Text = "In phiếu kết quả";
			this.toolPrintRadio.Click += new global::System.EventHandler(this.toolPrintRadio_Click);
			this.grpTimKiem.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpTimKiem.Controls.Add(this.label31);
			this.grpTimKiem.Controls.Add(this.cboObjectType);
			this.grpTimKiem.Controls.Add(this.label4);
			this.grpTimKiem.Controls.Add(this.txtMaluotkham_tk);
			this.grpTimKiem.Controls.Add(this.label2);
			this.grpTimKiem.Controls.Add(this.txtIdBenhnhan_tk);
			this.grpTimKiem.Controls.Add(this.label28);
			this.grpTimKiem.Controls.Add(this.txtTenbenhnhan_tk);
			this.grpTimKiem.Controls.Add(this.label29);
			this.grpTimKiem.Controls.Add(this.dtmTo);
			this.grpTimKiem.Controls.Add(this.dtmFrom);
			this.grpTimKiem.Controls.Add(this.chkByDate);
			this.grpTimKiem.Controls.Add(this.label34);
			this.grpTimKiem.Controls.Add(this.panel2);
			this.grpTimKiem.Controls.Add(this.label5);
			this.grpTimKiem.Controls.Add(this.label3);
			this.grpTimKiem.Controls.Add(this.cboPatientSex);
			this.grpTimKiem.Controls.Add(this.cmdSearch);
			this.grpTimKiem.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpTimKiem.Image");
			this.grpTimKiem.Location = new global::System.Drawing.Point(0, 0);
			this.grpTimKiem.Name = "grpTimKiem";
			this.grpTimKiem.Size = new global::System.Drawing.Size(1012, 128);
			this.grpTimKiem.TabIndex = 0;
			this.grpTimKiem.Text = "&Tìm kiếm nhanh";
			this.grpTimKiem.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label31.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.label31.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label31.Location = new global::System.Drawing.Point(3, 110);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(1006, 15);
			this.label31.TabIndex = 531;
			this.label31.Text = "Chú ý: Các Bệnh nhân ngoài BHYT cần phải thanh toán dịch vụ mới được xuất hiện tại chức năng này";
			this.label31.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboObjectType.DropListFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboObjectType.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboObjectType.Location = new global::System.Drawing.Point(662, 51);
			this.cboObjectType.Name = "cboObjectType";
			this.cboObjectType.Size = new global::System.Drawing.Size(138, 23);
			this.cboObjectType.TabIndex = 6;
			this.cboObjectType.Text = "Đối tượng";
			this.cboObjectType.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(579, 27);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(80, 15);
			this.label4.TabIndex = 530;
			this.label4.Text = "Mã lần khám:";
			this.txtMaluotkham_tk.BackColor = global::System.Drawing.Color.White;
			this.txtMaluotkham_tk.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaluotkham_tk.Location = new global::System.Drawing.Point(662, 24);
			this.txtMaluotkham_tk.Name = "txtMaluotkham_tk";
			this.txtMaluotkham_tk.Size = new global::System.Drawing.Size(138, 23);
			this.txtMaluotkham_tk.TabIndex = 4;
			this.txtMaluotkham_tk.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaluotkham_tk.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaluotkham_tk.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaluotkham_tk_KeyDown);
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(405, 27);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(46, 15);
			this.label2.TabIndex = 529;
			this.label2.Text = "Mã BN:";
			this.txtIdBenhnhan_tk.BackColor = global::System.Drawing.Color.White;
			this.txtIdBenhnhan_tk.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIdBenhnhan_tk.Location = new global::System.Drawing.Point(473, 24);
			this.txtIdBenhnhan_tk.Name = "txtIdBenhnhan_tk";
			this.txtIdBenhnhan_tk.Numeric = true;
			this.txtIdBenhnhan_tk.Size = new global::System.Drawing.Size(102, 23);
			this.txtIdBenhnhan_tk.TabIndex = 3;
			this.txtIdBenhnhan_tk.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtIdBenhnhan_tk.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label28.AutoSize = true;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.Location = new global::System.Drawing.Point(594, 55);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(65, 15);
			this.label28.TabIndex = 528;
			this.label28.Text = "Đối tượng:";
			this.txtTenbenhnhan_tk.BackColor = global::System.Drawing.Color.White;
			this.txtTenbenhnhan_tk.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenbenhnhan_tk.Location = new global::System.Drawing.Point(85, 51);
			this.txtTenbenhnhan_tk.Name = "txtTenbenhnhan_tk";
			this.txtTenbenhnhan_tk.Size = new global::System.Drawing.Size(313, 23);
			this.txtTenbenhnhan_tk.TabIndex = 5;
			this.txtTenbenhnhan_tk.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label29.AutoSize = true;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.ForeColor = global::System.Drawing.Color.Black;
			this.label29.Location = new global::System.Drawing.Point(26, 55);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(54, 15);
			this.label29.TabIndex = 527;
			this.label29.Text = "Tên BN :";
			this.dtmTo.CustomFormat = "dd/MM/yyyy";
			this.dtmTo.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmTo.DropDownCalendar.Name = "";
			this.dtmTo.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtmTo.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtmTo.Location = new global::System.Drawing.Point(268, 24);
			this.dtmTo.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmTo.Name = "dtmTo";
			this.dtmTo.ShowUpDown = true;
			this.dtmTo.Size = new global::System.Drawing.Size(130, 23);
			this.dtmTo.TabIndex = 2;
			this.dtmTo.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmTo.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtmFrom.CustomFormat = "dd/MM/yyyy";
			this.dtmFrom.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmFrom.DropDownCalendar.Name = "";
			this.dtmFrom.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtmFrom.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtmFrom.Location = new global::System.Drawing.Point(85, 24);
			this.dtmFrom.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmFrom.Name = "dtmFrom";
			this.dtmFrom.ShowUpDown = true;
			this.dtmFrom.Size = new global::System.Drawing.Size(117, 23);
			this.dtmFrom.TabIndex = 1;
			this.dtmFrom.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmFrom.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.AutoSize = true;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(9, 25);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(75, 19);
			this.chkByDate.TabIndex = 0;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Từ ngày :";
			this.chkByDate.UseVisualStyleBackColor = true;
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkBydate_CheckedChanged);
			this.label34.AutoSize = true;
			this.label34.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label34.ForeColor = global::System.Drawing.Color.Black;
			this.label34.Location = new global::System.Drawing.Point(206, 27);
			this.label34.Name = "label34";
			this.label34.Size = new global::System.Drawing.Size(57, 15);
			this.label34.TabIndex = 525;
			this.label34.Text = "đến ngày";
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.radDaXacNhan);
			this.panel2.Controls.Add(this.radChoXacNhan);
			this.panel2.Controls.Add(this.radChuaXacNhan);
			this.panel2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel2.Location = new global::System.Drawing.Point(85, 79);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(494, 30);
			this.panel2.TabIndex = 2;
			this.radDaXacNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radDaXacNhan.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.radDaXacNhan.Location = new global::System.Drawing.Point(245, 3);
			this.radDaXacNhan.Name = "radDaXacNhan";
			this.radDaXacNhan.Size = new global::System.Drawing.Size(207, 23);
			this.radDaXacNhan.TabIndex = 2;
			this.radDaXacNhan.Text = "Đã kết thúc(Xác nhận kết quả)";
			this.radDaXacNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDaXacNhan.CheckedChanged += new global::System.EventHandler(this.radDaXacNhan_CheckedChanged);
			this.radChoXacNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radChoXacNhan.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.radChoXacNhan.Location = new global::System.Drawing.Point(129, 3);
			this.radChoXacNhan.Name = "radChoXacNhan";
			this.radChoXacNhan.Size = new global::System.Drawing.Size(104, 23);
			this.radChoXacNhan.TabIndex = 1;
			this.radChoXacNhan.TabStop = true;
			this.radChoXacNhan.Text = "Đang thực hiện";
			this.radChoXacNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radChoXacNhan.CheckedChanged += new global::System.EventHandler(this.radChoXacNhan_CheckedChanged);
			this.radChuaXacNhan.Checked = true;
			this.radChuaXacNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radChuaXacNhan.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.radChuaXacNhan.Location = new global::System.Drawing.Point(3, 3);
			this.radChuaXacNhan.Name = "radChuaXacNhan";
			this.radChuaXacNhan.Size = new global::System.Drawing.Size(120, 23);
			this.radChuaXacNhan.TabIndex = 0;
			this.radChuaXacNhan.TabStop = true;
			this.radChuaXacNhan.Text = "Chưa thực hiện";
			this.radChuaXacNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radChuaXacNhan.CheckedChanged += new global::System.EventHandler(this.radChuaXacNhan_CheckedChanged);
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(11, 86);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(68, 15);
			this.label5.TabIndex = 18;
			this.label5.Text = "&Trạng thái :";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(409, 54);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(58, 15);
			this.label3.TabIndex = 8;
			this.label3.Text = "Giới tính :";
			this.cboPatientSex.DropListFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboPatientSex.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Giới tính";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nam(Male)";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nữ(Female)";
			uicomboBoxItem3.Value = 1;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Khác";
			uicomboBoxItem4.Value = 2;
			this.cboPatientSex.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboPatientSex.Location = new global::System.Drawing.Point(473, 51);
			this.cboPatientSex.Name = "cboPatientSex";
			this.cboPatientSex.SelectedIndex = 0;
			this.cboPatientSex.Size = new global::System.Drawing.Size(102, 23);
			this.cboPatientSex.TabIndex = 7;
			this.cboPatientSex.Text = "Giới tính";
			this.cboPatientSex.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdSearch.Location = new global::System.Drawing.Point(836, 24);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(165, 52);
			this.cmdSearch.TabIndex = 8;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.uiTabPage1.Controls.Add(this.rtxtLogs);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 27);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(1012, 696);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Tab Log";
			this.rtxtLogs.BackColor = global::System.Drawing.SystemColors.InactiveBorder;
			this.rtxtLogs.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtxtLogs.Location = new global::System.Drawing.Point(0, 0);
			this.rtxtLogs.Name = "rtxtLogs";
			this.rtxtLogs.Size = new global::System.Drawing.Size(1012, 696);
			this.rtxtLogs.TabIndex = 3;
			this.rtxtLogs.Text = "";
			this.uiGroupBox13.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox13.Location = new global::System.Drawing.Point(0, 586);
			this.uiGroupBox13.Name = "uiGroupBox13";
			this.uiGroupBox13.Size = new global::System.Drawing.Size(1057, 56);
			this.uiGroupBox13.TabIndex = 1;
			this.uiGroupBox13.Text = "&Chức năng";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1014, 746);
			base.Controls.Add(this.TabInfo);
			base.Controls.Add(this.statusStrip1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "FrmQuanlycacphongchucnang";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý thông tin chẩn đoán hình ảnh";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.frm_quanlycacphongchucnang_FormClosing);
			base.Load += new global::System.EventHandler(this.frm_quanlycacphongchucnang_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_quanlycacphongchucnang_KeyDown);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.TabInfo).EndInit();
			this.TabInfo.ResumeLayout(false);
			this.tabCapNhap.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpChiDinhCLS).EndInit();
			this.grpChiDinhCLS.ResumeLayout(false);
			this.grpChiDinhCLS.PerformLayout();
			this.ctxImage.ResumeLayout(false);
			this.grb1.ResumeLayout(false);
			this.grb1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox8).EndInit();
			this.uiGroupBox8.ResumeLayout(false);
			this.uiGroupBox8.PerformLayout();
			this.tabDanhsach.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpTimKiem).EndInit();
			this.grpTimKiem.ResumeLayout(false);
			this.grpTimKiem.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox13).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400194A RID: 6474
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400194B RID: 6475
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x0400194C RID: 6476
		private global::Janus.Windows.UI.Tab.UITab TabInfo;

		// Token: 0x0400194D RID: 6477
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400194E RID: 6478
		private global::Janus.Windows.EditControls.UIGroupBox grpTimKiem;

		// Token: 0x0400194F RID: 6479
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001950 RID: 6480
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001951 RID: 6481
		private global::Janus.Windows.EditControls.UIComboBox cboPatientSex;

		// Token: 0x04001952 RID: 6482
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x04001953 RID: 6483
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;

		// Token: 0x04001954 RID: 6484
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;

		// Token: 0x04001955 RID: 6485
		private global::Janus.Windows.UI.Tab.UITabPage tabCapNhap;

		// Token: 0x04001956 RID: 6486
		private global::Janus.Windows.EditControls.UIGroupBox grpChiDinhCLS;

		// Token: 0x04001957 RID: 6487
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIdDichvuChitiet;

		// Token: 0x04001958 RID: 6488
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTendichvu;

		// Token: 0x04001959 RID: 6489
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400195A RID: 6490
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400195B RID: 6491
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInputDate;

		// Token: 0x0400195C RID: 6492
		private global::System.Windows.Forms.Label label12;

		// Token: 0x0400195D RID: 6493
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox8;

		// Token: 0x0400195E RID: 6494
		private global::Janus.Windows.EditControls.UIButton cmdPrintRadio;

		// Token: 0x0400195F RID: 6495
		internal global::System.Windows.Forms.GroupBox grb1;

		// Token: 0x04001960 RID: 6496
		internal global::System.Windows.Forms.Label label22;

		// Token: 0x04001961 RID: 6497
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhongchidinh;

		// Token: 0x04001962 RID: 6498
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04001963 RID: 6499
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChanDoan;

		// Token: 0x04001964 RID: 6500
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04001965 RID: 6501
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001966 RID: 6502
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04001967 RID: 6503
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001968 RID: 6504
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001969 RID: 6505
		private global::System.Windows.Forms.ToolStripMenuItem toolAccept;

		// Token: 0x0400196A RID: 6506
		private global::System.Windows.Forms.ToolStripMenuItem toolChooseBN;

		// Token: 0x0400196B RID: 6507
		private global::System.Windows.Forms.ToolStripMenuItem toolPrintRadio;

		// Token: 0x0400196C RID: 6508
		private global::System.Windows.Forms.ToolStripMenuItem toolUnAccept;

		// Token: 0x0400196D RID: 6509
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x0400196E RID: 6510
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x0400196F RID: 6511
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter2;

		// Token: 0x04001970 RID: 6512
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox13;

		// Token: 0x04001971 RID: 6513
		private global::Janus.Windows.EditControls.UICheckBox chkXacnhan;

		// Token: 0x04001972 RID: 6514
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGhiChu;

		// Token: 0x04001973 RID: 6515
		private global::System.Windows.Forms.Label label33;

		// Token: 0x04001974 RID: 6516
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001975 RID: 6517
		private global::Janus.Windows.EditControls.UIRadioButton radChuaXacNhan;

		// Token: 0x04001976 RID: 6518
		private global::Janus.Windows.EditControls.UIRadioButton radDaXacNhan;

		// Token: 0x04001977 RID: 6519
		private global::Janus.Windows.EditControls.UIRadioButton radChoXacNhan;

		// Token: 0x04001978 RID: 6520
		public global::Janus.Windows.GridEX.EditControls.EditBox txtidchidinhchitiet;

		// Token: 0x04001979 RID: 6521
		public global::Janus.Windows.UI.Tab.UITabPage tabDanhsach;

		// Token: 0x0400197A RID: 6522
		public global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400197B RID: 6523
		public global::Janus.Windows.EditControls.UIButton cmdSaveAndAccept;

		// Token: 0x0400197C RID: 6524
		public global::Janus.Windows.EditControls.UIButton cmdSaveBookMark;

		// Token: 0x0400197D RID: 6525
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400197E RID: 6526
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhethanBHYT;

		// Token: 0x0400197F RID: 6527
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001980 RID: 6528
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04001981 RID: 6529
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x04001982 RID: 6530
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04001983 RID: 6531
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x04001984 RID: 6532
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04001985 RID: 6533
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBN;

		// Token: 0x04001986 RID: 6534
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04001987 RID: 6535
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIdBenhnhan;

		// Token: 0x04001988 RID: 6536
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtram;

		// Token: 0x04001989 RID: 6537
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400198A RID: 6538
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaluotkham;

		// Token: 0x0400198B RID: 6539
		private global::System.Windows.Forms.Label label23;

		// Token: 0x0400198C RID: 6540
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x0400198D RID: 6541
		private global::System.Windows.Forms.Label label26;

		// Token: 0x0400198E RID: 6542
		private global::System.Windows.Forms.Label label27;

		// Token: 0x0400198F RID: 6543
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04001990 RID: 6544
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType;

		// Token: 0x04001991 RID: 6545
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04001992 RID: 6546
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaluotkham_tk;

		// Token: 0x04001993 RID: 6547
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x04001994 RID: 6548
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtIdBenhnhan_tk;

		// Token: 0x04001995 RID: 6549
		internal global::System.Windows.Forms.Label label28;

		// Token: 0x04001996 RID: 6550
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenbenhnhan_tk;

		// Token: 0x04001997 RID: 6551
		internal global::System.Windows.Forms.Label label29;

		// Token: 0x04001998 RID: 6552
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmTo;

		// Token: 0x04001999 RID: 6553
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmFrom;

		// Token: 0x0400199A RID: 6554
		private global::System.Windows.Forms.CheckBox chkByDate;

		// Token: 0x0400199B RID: 6555
		internal global::System.Windows.Forms.Label label34;

		// Token: 0x0400199C RID: 6556
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIdKham;

		// Token: 0x0400199D RID: 6557
		private global::System.Windows.Forms.ContextMenuStrip ctxImage;

		// Token: 0x0400199E RID: 6558
		private global::System.Windows.Forms.ToolStripMenuItem mnuBrowseImage;

		// Token: 0x0400199F RID: 6559
		private global::System.Windows.Forms.ToolStripMenuItem mnuDeleteImage;

		// Token: 0x040019A0 RID: 6560
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040019A1 RID: 6561
		private global::Janus.Windows.EditControls.UIButton uiButton1;

		// Token: 0x040019A2 RID: 6562
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBSChidinh;

		// Token: 0x040019A3 RID: 6563
		private global::System.Windows.Forms.ToolStripStatusLabel lblMsg;

		// Token: 0x040019A4 RID: 6564
		private global::System.Windows.Forms.Integration.ElementHost pic4;

		// Token: 0x040019A5 RID: 6565
		private global::System.Windows.Forms.Integration.ElementHost pic3;

		// Token: 0x040019A6 RID: 6566
		private global::System.Windows.Forms.Integration.ElementHost pic2;

		// Token: 0x040019A7 RID: 6567
		private global::System.Windows.Forms.Integration.ElementHost pic1;

		// Token: 0x040019A8 RID: 6568
		private global::WPF.UCs.ImgBox imgBox1;

		// Token: 0x040019A9 RID: 6569
		private global::WPF.UCs.ImgBox imgBox4;

		// Token: 0x040019AA RID: 6570
		private global::WPF.UCs.ImgBox imgBox2;

		// Token: 0x040019AB RID: 6571
		private global::Janus.Windows.EditControls.UICheckBox chkSaveImg;

		// Token: 0x040019AC RID: 6572
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpPrintDate;

		// Token: 0x040019AD RID: 6573
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040019AE RID: 6574
		private global::WPF.UCs.ImgBox imgBox3;

		// Token: 0x040019AF RID: 6575
		private global::System.Windows.Forms.Label label31;

		// Token: 0x040019B0 RID: 6576
		private global::System.Windows.Forms.FlowLayoutPanel flowDynamics;

		// Token: 0x040019B1 RID: 6577
		public global::Janus.Windows.EditControls.UIButton cmdBrowseMauChuan;

		// Token: 0x040019B2 RID: 6578
		private global::System.Windows.Forms.Label label35;

		// Token: 0x040019B3 RID: 6579
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauchuan;

		// Token: 0x040019B4 RID: 6580
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040019B5 RID: 6581
		private global::Janus.Windows.EditControls.UICheckBox chkPreview;

		// Token: 0x040019B6 RID: 6582
		private global::System.Windows.Forms.LinkLabel lnkMore;

		// Token: 0x040019B7 RID: 6583
		private global::System.Windows.Forms.LinkLabel lnkSize;

		// Token: 0x040019B8 RID: 6584
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x040019B9 RID: 6585
		private global::System.Windows.Forms.ToolStripMenuItem mnuView;

		// Token: 0x040019BA RID: 6586
		private global::Janus.Windows.EditControls.UICheckBox chkInsaukhiluu;

		// Token: 0x040019BB RID: 6587
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x040019BC RID: 6588
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040019BD RID: 6589
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtMauKQ;

		// Token: 0x040019BE RID: 6590
		private global::System.Windows.Forms.LinkLabel lnkAutoCorrect;

		// Token: 0x040019BF RID: 6591
		private global::System.Windows.Forms.LinkLabel lnkDelFTPImages;

		// Token: 0x040019C0 RID: 6592
		private global::System.Windows.Forms.LinkLabel lnkGetImagesFromFTP;

		// Token: 0x040019C1 RID: 6593
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040019C2 RID: 6594
		private global::System.Windows.Forms.ComboBox cboLaserPrinters;

		// Token: 0x040019C3 RID: 6595
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x040019C4 RID: 6596
		private global::System.Windows.Forms.RichTextBox rtxtLogs;

		// Token: 0x040019C5 RID: 6597
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtketluan;

		// Token: 0x040019C6 RID: 6598
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040019C7 RID: 6599
		public global::Janus.Windows.EditControls.UIButton cmdPrintOld;
	}
}
