namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D7 RID: 215
	public partial class frm_TonghopRavien : global::System.Windows.Forms.Form
	{
		// Token: 0x06001412 RID: 5138 RVA: 0x0027DB4C File Offset: 0x0027BD4C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0027DB84 File Offset: 0x0027BD84
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_TonghopRavien));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.Common.Layouts.JanusLayoutReference janusLayoutReference = new global::Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.ButtonImage");
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout6 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout7 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout8 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout9 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.ctxTronggoi_tutuc = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuTronggoi = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuTutuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuCancel = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnughepgiuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdthemmoi = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdketThucgiuong = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.grdAssignDetail = new global::Janus.Windows.GridEX.GridEX();
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.cmdIngoiDV = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXoagoiDV = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSuagoiDV = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemgoiDV = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyengoi = new global::Janus.Windows.EditControls.UIButton();
			this.lnkSize = new global::System.Windows.Forms.LinkLabel();
			this.cmdTonghop = new global::Janus.Windows.EditControls.UIButton();
			this.chkXacnhan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdInphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXacnhan = new global::Janus.Windows.EditControls.UIButton();
			this.grdGoidichvu = new global::Janus.Windows.GridEX.GridEX();
			this.uiButton1 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdXoachiphithem = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSuachiphithem = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemchiphithem = new global::Janus.Windows.EditControls.UIButton();
			this.grdChiphithem = new global::Janus.Windows.GridEX.GridEX();
			this.lnkViewAll = new global::System.Windows.Forms.LinkLabel();
			this.cmdconfig2 = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.panel5 = new global::System.Windows.Forms.Panel();
			this.grdPhieudieutri = new global::Janus.Windows.GridEX.GridEX();
			this.panel7 = new global::System.Windows.Forms.Panel();
			this.label37 = new global::System.Windows.Forms.Label();
			this.label36 = new global::System.Windows.Forms.Label();
			this.label35 = new global::System.Windows.Forms.Label();
			this.label31 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label27 = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.label22 = new global::System.Windows.Forms.Label();
			this.lblBNNop = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.lblBNChiTra = new global::System.Windows.Forms.Label();
			this.lblTuTuc = new global::System.Windows.Forms.Label();
			this.lblBHYTChiTra = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lblChenhlech = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.lblTongtamung = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.lblChiphithem = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.lblTongChiphi = new global::System.Windows.Forms.Label();
			this.lblBuonggiuong = new global::System.Windows.Forms.Label();
			this.cmdRavien = new global::Janus.Windows.EditControls.UIButton();
			this.lblVTTH = new global::System.Windows.Forms.Label();
			this.lblDichvu = new global::System.Windows.Forms.Label();
			this.label28 = new global::System.Windows.Forms.Label();
			this.lblThuoc = new global::System.Windows.Forms.Label();
			this.label29 = new global::System.Windows.Forms.Label();
			this.lblCLS = new global::System.Windows.Forms.Label();
			this.label33 = new global::System.Windows.Forms.Label();
			this.label42 = new global::System.Windows.Forms.Label();
			this.label34 = new global::System.Windows.Forms.Label();
			this.label41 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label38 = new global::System.Windows.Forms.Label();
			this.label32 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.tabDiagInfo = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPageChiDinhCLS = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlChidinh = new global::System.Windows.Forms.Panel();
			this.uiTabKqCls = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPhieuDieuTri = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlXQ = new global::System.Windows.Forms.Panel();
			this.pnlDynamicValues = new global::System.Windows.Forms.FlowLayoutPanel();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.txtMauKQ = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label9 = new global::System.Windows.Forms.Label();
			this.pnlXN = new global::System.Windows.Forms.Panel();
			this.grdKetqua = new global::Janus.Windows.GridEX.GridEX();
			this.tabPageChidinhThuoc = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnltabkedon = new global::System.Windows.Forms.Panel();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.TabPageVTTH = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdVTTH = new global::Janus.Windows.GridEX.GridEX();
			this.pnlVTTH = new global::System.Windows.Forms.Panel();
			this.tabPageCauhinh = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdBuongGiuong = new global::Janus.Windows.GridEX.GridEX();
			this.tabPagegoimo = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlKetluan = new global::System.Windows.Forms.Panel();
			this.pnlGoiDV = new global::System.Windows.Forms.Panel();
			this.chkintachgoidichvu = new global::System.Windows.Forms.CheckBox();
			this.uiTabPage3 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.checkBox1 = new global::System.Windows.Forms.CheckBox();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel11 = new global::System.Windows.Forms.Panel();
			this.grdTamung = new global::Janus.Windows.GridEX.GridEX();
			this.pnlThongtinBNKCB = new global::System.Windows.Forms.Panel();
			this.uiTabThongtinBN = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage6 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.pnlPatientInfor = new global::System.Windows.Forms.Panel();
			this.cboKhoanoitru = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtIdPhieudieutri = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKhoanoitru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBHTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblKhoatonghop = new global::System.Windows.Forms.Label();
			this.dtpNgaynhapvien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.ucError1 = new global::VNS.HIS.UCs.UCError();
			this.txtGiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpNgayhethanBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.ctxTronggoi_tutuc.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGoidichvu).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChiphithem).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieudieutri).BeginInit();
			this.panel7.SuspendLayout();
			this.panel4.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabDiagInfo).BeginInit();
			this.tabDiagInfo.SuspendLayout();
			this.tabPageChiDinhCLS.SuspendLayout();
			this.pnlChidinh.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTabKqCls).BeginInit();
			this.uiTabKqCls.SuspendLayout();
			this.tabPhieuDieuTri.SuspendLayout();
			this.pnlXQ.SuspendLayout();
			this.panel3.SuspendLayout();
			this.pnlXN.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKetqua).BeginInit();
			this.tabPageChidinhThuoc.SuspendLayout();
			this.pnltabkedon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			this.TabPageVTTH.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH).BeginInit();
			this.pnlVTTH.SuspendLayout();
			this.tabPageCauhinh.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuongGiuong).BeginInit();
			this.tabPagegoimo.SuspendLayout();
			this.pnlKetluan.SuspendLayout();
			this.pnlGoiDV.SuspendLayout();
			this.uiTabPage3.SuspendLayout();
			this.panel2.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			this.panel11.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdTamung).BeginInit();
			this.pnlThongtinBNKCB.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTabThongtinBN).BeginInit();
			this.uiTabThongtinBN.SuspendLayout();
			this.uiTabPage6.SuspendLayout();
			this.pnlPatientInfor.SuspendLayout();
			base.SuspendLayout();
			this.ctxTronggoi_tutuc.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuTronggoi,
				this.mnuTutuc,
				this.toolStripMenuItem1,
				this.mnuCancel,
				this.mnughepgiuong,
				this.cmdthemmoi,
				this.cmdketThucgiuong
			});
			this.ctxTronggoi_tutuc.Name = "ctxDelCLS";
			this.ctxTronggoi_tutuc.Size = new global::System.Drawing.Size(167, 142);
			this.mnuTronggoi.Name = "mnuTronggoi";
			this.mnuTronggoi.Size = new global::System.Drawing.Size(166, 22);
			this.mnuTronggoi.Tag = "0";
			this.mnuTronggoi.Text = "Trong gói";
			this.mnuTutuc.Name = "mnuTutuc";
			this.mnuTutuc.Size = new global::System.Drawing.Size(166, 22);
			this.mnuTutuc.Tag = "0";
			this.mnuTutuc.Text = "Tự túc";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(163, 6);
			this.mnuCancel.Name = "mnuCancel";
			this.mnuCancel.Size = new global::System.Drawing.Size(166, 22);
			this.mnuCancel.Tag = "0";
			this.mnuCancel.Text = "Trả lại(hủy)";
			this.mnughepgiuong.Name = "mnughepgiuong";
			this.mnughepgiuong.Size = new global::System.Drawing.Size(166, 22);
			this.mnughepgiuong.Text = "Giường ghép";
			this.mnughepgiuong.Visible = false;
			this.mnughepgiuong.Click += new global::System.EventHandler(this.mnughepgiuong_Click);
			this.cmdthemmoi.Name = "cmdthemmoi";
			this.cmdthemmoi.Size = new global::System.Drawing.Size(166, 22);
			this.cmdthemmoi.Text = "Tạo giường động";
			this.cmdketThucgiuong.Name = "cmdketThucgiuong";
			this.cmdketThucgiuong.Size = new global::System.Drawing.Size(166, 22);
			this.cmdketThucgiuong.Text = "Kết thúc giường";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.grdAssignDetail.AlternatingColors = true;
			this.grdAssignDetail.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			this.grdAssignDetail.ContextMenuStrip = this.ctxTronggoi_tutuc;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdAssignDetail_DesignTimeLayout.LayoutString");
			this.grdAssignDetail.DesignTimeLayout = gridEXLayout;
			this.grdAssignDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdAssignDetail.DynamicFiltering = true;
			this.grdAssignDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdAssignDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdAssignDetail.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdAssignDetail.GroupByBoxVisible = false;
			this.grdAssignDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdAssignDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdAssignDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdAssignDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdAssignDetail.Name = "grdAssignDetail";
			this.grdAssignDetail.RecordNavigator = true;
			this.grdAssignDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdAssignDetail.Size = new global::System.Drawing.Size(579, 484);
			this.grdAssignDetail.TabIndex = 253;
			this.toolTip1.SetToolTip(this.grdAssignDetail, "Nhấn chuột phải để xóa từng chi tiết cận lâm sàng đang chọn");
			this.grdAssignDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.UseGroupRowSelector = true;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(100, 8);
			this.txtPatient_Code.MaxLength = 8;
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.Size = new global::System.Drawing.Size(178, 22);
			this.txtPatient_Code.TabIndex = 0;
			this.txtPatient_Code.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtPatient_Code, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label18.Location = new global::System.Drawing.Point(2, 7);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(99, 21);
			this.label18.TabIndex = 9;
			this.label18.Text = "Mã lượt khám:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label18, "Bạn có thể gõ mã lần khám của Bệnh nhân để tìm kiếm nhanh(Phím tắt F6)");
			this.cmdIngoiDV.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdIngoiDV.Enabled = false;
			this.cmdIngoiDV.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdIngoiDV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdIngoiDV.Image");
			this.cmdIngoiDV.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdIngoiDV.Location = new global::System.Drawing.Point(495, 6);
			this.cmdIngoiDV.Name = "cmdIngoiDV";
			this.cmdIngoiDV.Size = new global::System.Drawing.Size(79, 25);
			this.cmdIngoiDV.TabIndex = 3;
			this.cmdIngoiDV.TabStop = false;
			this.cmdIngoiDV.Text = "In";
			this.toolTip1.SetToolTip(this.cmdIngoiDV, "Nhấn vào nts này để in đơn thuốc cho bệnh nhân");
			this.cmdIngoiDV.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdXoagoiDV.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoagoiDV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoagoiDV.Image");
			this.cmdXoagoiDV.Location = new global::System.Drawing.Point(175, 6);
			this.cmdXoagoiDV.Name = "cmdXoagoiDV";
			this.cmdXoagoiDV.Size = new global::System.Drawing.Size(83, 25);
			this.cmdXoagoiDV.TabIndex = 2;
			this.cmdXoagoiDV.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdXoagoiDV, "Nhấn vào nút này để xóa các thuốc đang chọn trên lưới");
			this.cmdXoagoiDV.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSuagoiDV.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSuagoiDV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSuagoiDV.Image");
			this.cmdSuagoiDV.Location = new global::System.Drawing.Point(90, 6);
			this.cmdSuagoiDV.Name = "cmdSuagoiDV";
			this.cmdSuagoiDV.Size = new global::System.Drawing.Size(83, 25);
			this.cmdSuagoiDV.TabIndex = 1;
			this.cmdSuagoiDV.Text = "Sửa";
			this.toolTip1.SetToolTip(this.cmdSuagoiDV, "Nhấn vào đây để sửa đơn thuốc");
			this.cmdSuagoiDV.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdThemgoiDV.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemgoiDV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemgoiDV.Image");
			this.cmdThemgoiDV.Location = new global::System.Drawing.Point(5, 6);
			this.cmdThemgoiDV.Name = "cmdThemgoiDV";
			this.cmdThemgoiDV.Size = new global::System.Drawing.Size(83, 25);
			this.cmdThemgoiDV.TabIndex = 0;
			this.cmdThemgoiDV.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdThemgoiDV, "Nhấn vào đây để thêm mới đơn thuốc");
			this.cmdThemgoiDV.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdChuyengoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChuyengoi.Enabled = false;
			this.cmdChuyengoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyengoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyengoi.Image");
			this.cmdChuyengoi.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChuyengoi.Location = new global::System.Drawing.Point(5, 5);
			this.cmdChuyengoi.Name = "cmdChuyengoi";
			this.cmdChuyengoi.Size = new global::System.Drawing.Size(143, 25);
			this.cmdChuyengoi.TabIndex = 4;
			this.cmdChuyengoi.TabStop = false;
			this.cmdChuyengoi.Text = "Chuyển vào gói";
			this.toolTip1.SetToolTip(this.cmdChuyengoi, "Nhấn vào đây để thực hiện chuyển VTTH vào trong các gói dịch vụ");
			this.cmdChuyengoi.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.lnkSize.AutoSize = true;
			this.lnkSize.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lnkSize.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkSize.Location = new global::System.Drawing.Point(0, 443);
			this.lnkSize.Name = "lnkSize";
			this.lnkSize.Size = new global::System.Drawing.Size(127, 16);
			this.lnkSize.TabIndex = 502;
			this.lnkSize.TabStop = true;
			this.lnkSize.Text = "Cấu hình kích thước";
			this.toolTip1.SetToolTip(this.lnkSize, "Nhấn vào đây để cấu hình kích thước cho các đối tượng nhập kết quả");
			this.cmdTonghop.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdTonghop.Enabled = false;
			this.cmdTonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTonghop.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTonghop.Location = new global::System.Drawing.Point(18, 214);
			this.cmdTonghop.Name = "cmdTonghop";
			this.cmdTonghop.Size = new global::System.Drawing.Size(93, 25);
			this.cmdTonghop.TabIndex = 6;
			this.cmdTonghop.Text = "Tổng hợp";
			this.toolTip1.SetToolTip(this.cmdTonghop, "Nhấn vào đây để thêm phiếu chỉ định cận lâm sàng");
			this.cmdTonghop.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkXacnhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkXacnhan.Checked = true;
			this.chkXacnhan.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkXacnhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkXacnhan.ForeColor = global::System.Drawing.Color.Maroon;
			this.chkXacnhan.Location = new global::System.Drawing.Point(14, 192);
			this.chkXacnhan.Name = "chkXacnhan";
			this.chkXacnhan.Size = new global::System.Drawing.Size(189, 18);
			this.chkXacnhan.TabIndex = 414;
			this.chkXacnhan.TabStop = false;
			this.chkXacnhan.Text = "Duyệt dữ liệu nội trú?";
			this.toolTip1.SetToolTip(this.chkXacnhan, "Hiển thị tất cả các phiếu điều trị của Bệnh nhân");
			this.cmdInphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphoiBHYT.Enabled = false;
			this.cmdInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphoiBHYT.Location = new global::System.Drawing.Point(119, 214);
			this.cmdInphoiBHYT.Name = "cmdInphoiBHYT";
			this.cmdInphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphoiBHYT.Size = new global::System.Drawing.Size(93, 25);
			this.cmdInphoiBHYT.TabIndex = 415;
			this.cmdInphoiBHYT.Text = "In phôi BHYT";
			this.toolTip1.SetToolTip(this.cmdInphoiBHYT, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInphoiBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdXacnhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdXacnhan.Enabled = false;
			this.cmdXacnhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXacnhan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdXacnhan.Location = new global::System.Drawing.Point(220, 214);
			this.cmdXacnhan.Name = "cmdXacnhan";
			this.cmdXacnhan.Size = new global::System.Drawing.Size(93, 25);
			this.cmdXacnhan.TabIndex = 416;
			this.cmdXacnhan.Text = "Xác nhận";
			this.toolTip1.SetToolTip(this.cmdXacnhan, "Nhấn vào đây để thêm phiếu chỉ định cận lâm sàng");
			this.cmdXacnhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.grdGoidichvu.AlternatingColors = true;
			this.grdGoidichvu.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdGoidichvu_DesignTimeLayout.LayoutString");
			this.grdGoidichvu.DesignTimeLayout = gridEXLayout2;
			this.grdGoidichvu.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdGoidichvu.DynamicFiltering = true;
			this.grdGoidichvu.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdGoidichvu.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdGoidichvu.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdGoidichvu.GroupByBoxVisible = false;
			this.grdGoidichvu.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdGoidichvu.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdGoidichvu.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdGoidichvu.Location = new global::System.Drawing.Point(0, 0);
			this.grdGoidichvu.Name = "grdGoidichvu";
			this.grdGoidichvu.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdGoidichvu.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdGoidichvu.Size = new global::System.Drawing.Size(579, 446);
			this.grdGoidichvu.TabIndex = 446;
			this.toolTip1.SetToolTip(this.grdGoidichvu, "Nhấn chuột phải để xóa từng chi tiết cận lâm sàng đang chọn");
			this.grdGoidichvu.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdGoidichvu.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdGoidichvu.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdGoidichvu.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdGoidichvu.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdGoidichvu.UseGroupRowSelector = true;
			this.grdGoidichvu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiButton1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiButton1.Enabled = false;
			this.uiButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiButton1.Image");
			this.uiButton1.ImageSize = new global::System.Drawing.Size(18, 18);
			this.uiButton1.Location = new global::System.Drawing.Point(484, 7);
			this.uiButton1.Name = "uiButton1";
			this.uiButton1.Size = new global::System.Drawing.Size(84, 25);
			this.uiButton1.TabIndex = 3;
			this.uiButton1.TabStop = false;
			this.uiButton1.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.uiButton1, "Nhấn vào nts này để in đơn thuốc cho bệnh nhân");
			this.uiButton1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdXoachiphithem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoachiphithem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoachiphithem.Image");
			this.cmdXoachiphithem.Location = new global::System.Drawing.Point(175, 7);
			this.cmdXoachiphithem.Name = "cmdXoachiphithem";
			this.cmdXoachiphithem.Size = new global::System.Drawing.Size(84, 25);
			this.cmdXoachiphithem.TabIndex = 2;
			this.cmdXoachiphithem.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdXoachiphithem, "Nhấn vào nút này để xóa các thuốc đang chọn trên lưới");
			this.cmdXoachiphithem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSuachiphithem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSuachiphithem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSuachiphithem.Image");
			this.cmdSuachiphithem.Location = new global::System.Drawing.Point(90, 7);
			this.cmdSuachiphithem.Name = "cmdSuachiphithem";
			this.cmdSuachiphithem.Size = new global::System.Drawing.Size(84, 25);
			this.cmdSuachiphithem.TabIndex = 1;
			this.cmdSuachiphithem.Text = "Sửa";
			this.toolTip1.SetToolTip(this.cmdSuachiphithem, "Nhấn vào đây để sửa đơn thuốc");
			this.cmdSuachiphithem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdThemchiphithem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemchiphithem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemchiphithem.Image");
			this.cmdThemchiphithem.Location = new global::System.Drawing.Point(5, 7);
			this.cmdThemchiphithem.Name = "cmdThemchiphithem";
			this.cmdThemchiphithem.Size = new global::System.Drawing.Size(84, 25);
			this.cmdThemchiphithem.TabIndex = 0;
			this.cmdThemchiphithem.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdThemchiphithem, "Nhấn vào đây để thêm mới đơn thuốc");
			this.cmdThemchiphithem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.grdChiphithem.AlternatingColors = true;
			this.grdChiphithem.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			this.grdChiphithem.ContextMenuStrip = this.ctxTronggoi_tutuc;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdChiphithem_DesignTimeLayout.LayoutString");
			this.grdChiphithem.DesignTimeLayout = gridEXLayout3;
			this.grdChiphithem.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChiphithem.DynamicFiltering = true;
			this.grdChiphithem.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChiphithem.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdChiphithem.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdChiphithem.GroupByBoxVisible = false;
			this.grdChiphithem.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdChiphithem.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdChiphithem.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChiphithem.Location = new global::System.Drawing.Point(0, 0);
			this.grdChiphithem.Name = "grdChiphithem";
			this.grdChiphithem.RecordNavigator = true;
			this.grdChiphithem.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChiphithem.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdChiphithem.Size = new global::System.Drawing.Size(579, 446);
			this.grdChiphithem.TabIndex = 447;
			this.toolTip1.SetToolTip(this.grdChiphithem, "Nhấn chuột phải để xóa từng chi tiết cận lâm sàng đang chọn");
			this.grdChiphithem.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChiphithem.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdChiphithem.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChiphithem.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdChiphithem.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChiphithem.UseGroupRowSelector = true;
			this.grdChiphithem.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.lnkViewAll.AutoSize = true;
			this.lnkViewAll.Location = new global::System.Drawing.Point(335, 192);
			this.lnkViewAll.Name = "lnkViewAll";
			this.lnkViewAll.Size = new global::System.Drawing.Size(71, 15);
			this.lnkViewAll.TabIndex = 424;
			this.lnkViewAll.TabStop = true;
			this.lnkViewAll.Text = "Xem tất cả?";
			this.toolTip1.SetToolTip(this.lnkViewAll, "Nhấn vào đây xem dữ liệu của tất cả các phiếu điều trị");
			this.cmdconfig2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdconfig2.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdconfig2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdconfig2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdconfig2.Image");
			this.cmdconfig2.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdconfig2.Location = new global::System.Drawing.Point(976, 0);
			this.cmdconfig2.Name = "cmdconfig2";
			this.cmdconfig2.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdconfig2.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdconfig2.Size = new global::System.Drawing.Size(30, 27);
			this.cmdconfig2.TabIndex = 469;
			this.toolTip1.SetToolTip(this.cmdconfig2, "Nhấn vào đây để lưu lại thông tin ngày in phôi BHYT");
			this.cmdconfig2.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdconfig2.Click += new global::System.EventHandler(this.cmdconfig2_Click);
			this.uiGroupBox2.Controls.Add(this.panel5);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(427, 509);
			this.uiGroupBox2.TabIndex = 11;
			this.uiGroupBox2.Text = "Thông tin phiếu điều trị";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.panel5.Controls.Add(this.grdPhieudieutri);
			this.panel5.Controls.Add(this.panel7);
			this.panel5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel5.Location = new global::System.Drawing.Point(0, 17);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(427, 489);
			this.panel5.TabIndex = 7;
			this.grdPhieudieutri.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdPhieudieutri.AutomaticSort = false;
			this.grdPhieudieutri.BackColor = global::System.Drawing.SystemColors.GradientActiveCaption;
			janusLayoutReference.Instance = componentResourceManager.GetObject("grdPhieudieutri_DesignTimeLayout_Reference_0.Instance");
			gridEXLayout4.LayoutReferences.AddRange(new global::Janus.Windows.Common.Layouts.JanusLayoutReference[]
			{
				janusLayoutReference
			});
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdPhieudieutri_DesignTimeLayout.LayoutString");
			this.grdPhieudieutri.DesignTimeLayout = gridEXLayout4;
			this.grdPhieudieutri.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieudieutri.DynamicFiltering = true;
			this.grdPhieudieutri.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPhieudieutri.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieudieutri.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdPhieudieutri.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieudieutri.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPhieudieutri.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold);
			this.grdPhieudieutri.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieudieutri.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdPhieudieutri.FrozenColumns = -1;
			this.grdPhieudieutri.GroupByBoxVisible = false;
			this.grdPhieudieutri.LinkFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdPhieudieutri.Location = new global::System.Drawing.Point(0, 0);
			this.grdPhieudieutri.Name = "grdPhieudieutri";
			this.grdPhieudieutri.RecordNavigator = true;
			this.grdPhieudieutri.SelectedFormatStyle.Alpha = 2;
			this.grdPhieudieutri.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPhieudieutri.SelectedFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPhieudieutri.SelectedFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPhieudieutri.SelectedFormatStyle.ForeColor = global::System.Drawing.Color.White;
			this.grdPhieudieutri.SelectedInactiveFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdPhieudieutri.Size = new global::System.Drawing.Size(427, 245);
			this.grdPhieudieutri.TabIndex = 10;
			this.grdPhieudieutri.TabStop = false;
			this.grdPhieudieutri.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel7.Controls.Add(this.label37);
			this.panel7.Controls.Add(this.label36);
			this.panel7.Controls.Add(this.label35);
			this.panel7.Controls.Add(this.label31);
			this.panel7.Controls.Add(this.label26);
			this.panel7.Controls.Add(this.label25);
			this.panel7.Controls.Add(this.label27);
			this.panel7.Controls.Add(this.label24);
			this.panel7.Controls.Add(this.label23);
			this.panel7.Controls.Add(this.label22);
			this.panel7.Controls.Add(this.lblBNNop);
			this.panel7.Controls.Add(this.label21);
			this.panel7.Controls.Add(this.label14);
			this.panel7.Controls.Add(this.lblBNChiTra);
			this.panel7.Controls.Add(this.lblTuTuc);
			this.panel7.Controls.Add(this.lblBHYTChiTra);
			this.panel7.Controls.Add(this.label12);
			this.panel7.Controls.Add(this.label11);
			this.panel7.Controls.Add(this.label1);
			this.panel7.Controls.Add(this.lnkViewAll);
			this.panel7.Controls.Add(this.lblChenhlech);
			this.panel7.Controls.Add(this.label10);
			this.panel7.Controls.Add(this.lblTongtamung);
			this.panel7.Controls.Add(this.label3);
			this.panel7.Controls.Add(this.lblChiphithem);
			this.panel7.Controls.Add(this.cmdXacnhan);
			this.panel7.Controls.Add(this.label6);
			this.panel7.Controls.Add(this.cmdInphoiBHYT);
			this.panel7.Controls.Add(this.lblTongChiphi);
			this.panel7.Controls.Add(this.chkXacnhan);
			this.panel7.Controls.Add(this.lblBuonggiuong);
			this.panel7.Controls.Add(this.cmdRavien);
			this.panel7.Controls.Add(this.lblVTTH);
			this.panel7.Controls.Add(this.cmdTonghop);
			this.panel7.Controls.Add(this.lblDichvu);
			this.panel7.Controls.Add(this.label28);
			this.panel7.Controls.Add(this.lblThuoc);
			this.panel7.Controls.Add(this.label29);
			this.panel7.Controls.Add(this.lblCLS);
			this.panel7.Controls.Add(this.label33);
			this.panel7.Controls.Add(this.label42);
			this.panel7.Controls.Add(this.label34);
			this.panel7.Controls.Add(this.label41);
			this.panel7.Controls.Add(this.label13);
			this.panel7.Controls.Add(this.label38);
			this.panel7.Controls.Add(this.label32);
			this.panel7.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel7.Location = new global::System.Drawing.Point(0, 245);
			this.panel7.Name = "panel7";
			this.panel7.Size = new global::System.Drawing.Size(427, 244);
			this.panel7.TabIndex = 6;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.ForeColor = global::System.Drawing.Color.Navy;
			this.label37.Location = new global::System.Drawing.Point(393, 147);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(30, 23);
			this.label37.TabIndex = 443;
			this.label37.Text = "(10)";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label36.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label36.ForeColor = global::System.Drawing.Color.Navy;
			this.label36.Location = new global::System.Drawing.Point(397, 118);
			this.label36.Name = "label36";
			this.label36.Size = new global::System.Drawing.Size(25, 23);
			this.label36.TabIndex = 442;
			this.label36.Text = "(9)";
			this.label36.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label35.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label35.ForeColor = global::System.Drawing.Color.Navy;
			this.label35.Location = new global::System.Drawing.Point(397, 8);
			this.label35.Name = "label35";
			this.label35.Size = new global::System.Drawing.Size(25, 23);
			this.label35.TabIndex = 441;
			this.label35.Text = "(8)";
			this.label35.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label31.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.ForeColor = global::System.Drawing.Color.Navy;
			this.label31.Location = new global::System.Drawing.Point(191, 123);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(25, 23);
			this.label31.TabIndex = 439;
			this.label31.Text = "(6)";
			this.label31.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.ForeColor = global::System.Drawing.Color.Navy;
			this.label26.Location = new global::System.Drawing.Point(191, 77);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(25, 23);
			this.label26.TabIndex = 438;
			this.label26.Text = "(4)";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.ForeColor = global::System.Drawing.Color.Navy;
			this.label25.Location = new global::System.Drawing.Point(191, 54);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(25, 23);
			this.label25.TabIndex = 437;
			this.label25.Text = "(3)";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.ForeColor = global::System.Drawing.Color.Navy;
			this.label27.Location = new global::System.Drawing.Point(191, 100);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(25, 23);
			this.label27.TabIndex = 437;
			this.label27.Text = "(5)";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label24.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.ForeColor = global::System.Drawing.Color.Navy;
			this.label24.Location = new global::System.Drawing.Point(191, 147);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(25, 23);
			this.label24.TabIndex = 437;
			this.label24.Text = "(7)";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = global::System.Drawing.Color.Navy;
			this.label23.Location = new global::System.Drawing.Point(191, 31);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(25, 23);
			this.label23.TabIndex = 436;
			this.label23.Text = "(2)";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.Color.Navy;
			this.label22.Location = new global::System.Drawing.Point(191, 8);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(25, 23);
			this.label22.TabIndex = 435;
			this.label22.Text = "(1)";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblBNNop.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBNNop.ForeColor = global::System.Drawing.Color.Red;
			this.lblBNNop.Location = new global::System.Drawing.Point(297, 150);
			this.lblBNNop.Name = "lblBNNop";
			this.lblBNNop.Size = new global::System.Drawing.Size(120, 20);
			this.lblBNNop.TabIndex = 434;
			this.lblBNNop.Text = "0";
			this.lblBNNop.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Navy;
			this.label21.Location = new global::System.Drawing.Point(216, 150);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(87, 20);
			this.label21.TabIndex = 433;
			this.label21.Text = "BN nộp:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Navy;
			this.label14.Location = new global::System.Drawing.Point(297, 137);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(92, 31);
			this.label14.TabIndex = 432;
			this.label14.Text = "------------------------";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblBNChiTra.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBNChiTra.ForeColor = global::System.Drawing.Color.Navy;
			this.lblBNChiTra.Location = new global::System.Drawing.Point(297, 120);
			this.lblBNChiTra.Name = "lblBNChiTra";
			this.lblBNChiTra.Size = new global::System.Drawing.Size(120, 23);
			this.lblBNChiTra.TabIndex = 431;
			this.lblBNChiTra.Text = "0";
			this.lblBNChiTra.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblTuTuc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTuTuc.ForeColor = global::System.Drawing.Color.Navy;
			this.lblTuTuc.Location = new global::System.Drawing.Point(297, 97);
			this.lblTuTuc.Name = "lblTuTuc";
			this.lblTuTuc.Size = new global::System.Drawing.Size(120, 23);
			this.lblTuTuc.TabIndex = 430;
			this.lblTuTuc.Text = "0";
			this.lblTuTuc.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblBHYTChiTra.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBHYTChiTra.ForeColor = global::System.Drawing.Color.Navy;
			this.lblBHYTChiTra.Location = new global::System.Drawing.Point(297, 74);
			this.lblBHYTChiTra.Name = "lblBHYTChiTra";
			this.lblBHYTChiTra.Size = new global::System.Drawing.Size(120, 23);
			this.lblBHYTChiTra.TabIndex = 429;
			this.lblBHYTChiTra.Text = "0";
			this.lblBHYTChiTra.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Navy;
			this.label12.Location = new global::System.Drawing.Point(216, 123);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(87, 23);
			this.label12.TabIndex = 427;
			this.label12.Text = "BN trả:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Navy;
			this.label11.Location = new global::System.Drawing.Point(216, 100);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(87, 23);
			this.label11.TabIndex = 426;
			this.label11.Text = "Tự túc:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Navy;
			this.label1.Location = new global::System.Drawing.Point(216, 77);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(87, 23);
			this.label1.TabIndex = 425;
			this.label1.Text = "BHYT trả:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblChenhlech.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblChenhlech.ForeColor = global::System.Drawing.Color.Navy;
			this.lblChenhlech.Location = new global::System.Drawing.Point(297, 31);
			this.lblChenhlech.Name = "lblChenhlech";
			this.lblChenhlech.Size = new global::System.Drawing.Size(120, 23);
			this.lblChenhlech.TabIndex = 423;
			this.lblChenhlech.Text = "0";
			this.lblChenhlech.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblChenhlech.Visible = false;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.Navy;
			this.label10.Location = new global::System.Drawing.Point(216, 31);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(87, 23);
			this.label10.TabIndex = 421;
			this.label10.Text = "Chênh lệch:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label10.Visible = false;
			this.lblTongtamung.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTongtamung.ForeColor = global::System.Drawing.Color.Navy;
			this.lblTongtamung.Location = new global::System.Drawing.Point(297, 8);
			this.lblTongtamung.Name = "lblTongtamung";
			this.lblTongtamung.Size = new global::System.Drawing.Size(121, 23);
			this.lblTongtamung.TabIndex = 420;
			this.lblTongtamung.Text = "0";
			this.lblTongtamung.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Navy;
			this.label3.Location = new global::System.Drawing.Point(216, 8);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(109, 23);
			this.label3.TabIndex = 419;
			this.label3.Text = "Tạm ứng:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblChiphithem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblChiphithem.ForeColor = global::System.Drawing.Color.Navy;
			this.lblChiphithem.Location = new global::System.Drawing.Point(122, 123);
			this.lblChiphithem.Name = "lblChiphithem";
			this.lblChiphithem.Size = new global::System.Drawing.Size(92, 23);
			this.lblChiphithem.TabIndex = 94;
			this.lblChiphithem.Text = "0";
			this.lblChiphithem.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Navy;
			this.label6.Location = new global::System.Drawing.Point(7, 123);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(109, 23);
			this.label6.TabIndex = 93;
			this.label6.Text = "Chi phí thêm:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblTongChiphi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTongChiphi.ForeColor = global::System.Drawing.Color.Navy;
			this.lblTongChiphi.Location = new global::System.Drawing.Point(122, 150);
			this.lblTongChiphi.Name = "lblTongChiphi";
			this.lblTongChiphi.Size = new global::System.Drawing.Size(92, 20);
			this.lblTongChiphi.TabIndex = 92;
			this.lblTongChiphi.Text = "0";
			this.lblTongChiphi.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblBuonggiuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBuonggiuong.ForeColor = global::System.Drawing.Color.Navy;
			this.lblBuonggiuong.Location = new global::System.Drawing.Point(122, 100);
			this.lblBuonggiuong.Name = "lblBuonggiuong";
			this.lblBuonggiuong.Size = new global::System.Drawing.Size(92, 23);
			this.lblBuonggiuong.TabIndex = 91;
			this.lblBuonggiuong.Text = "0";
			this.lblBuonggiuong.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdRavien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdRavien.Enabled = false;
			this.cmdRavien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdRavien.Location = new global::System.Drawing.Point(321, 214);
			this.cmdRavien.Name = "cmdRavien";
			this.cmdRavien.Size = new global::System.Drawing.Size(93, 25);
			this.cmdRavien.TabIndex = 7;
			this.cmdRavien.Text = "Xuất viện";
			this.cmdRavien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.lblVTTH.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblVTTH.ForeColor = global::System.Drawing.Color.Navy;
			this.lblVTTH.Location = new global::System.Drawing.Point(122, 77);
			this.lblVTTH.Name = "lblVTTH";
			this.lblVTTH.Size = new global::System.Drawing.Size(92, 23);
			this.lblVTTH.TabIndex = 90;
			this.lblVTTH.Text = "0";
			this.lblVTTH.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblDichvu.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDichvu.ForeColor = global::System.Drawing.Color.Navy;
			this.lblDichvu.Location = new global::System.Drawing.Point(122, 54);
			this.lblDichvu.Name = "lblDichvu";
			this.lblDichvu.Size = new global::System.Drawing.Size(92, 23);
			this.lblDichvu.TabIndex = 89;
			this.lblDichvu.Text = "0";
			this.lblDichvu.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = global::System.Drawing.Color.Navy;
			this.label28.Location = new global::System.Drawing.Point(7, 8);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(109, 23);
			this.label28.TabIndex = 81;
			this.label28.Text = "Chi phí CLS: ";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblThuoc.ForeColor = global::System.Drawing.Color.Navy;
			this.lblThuoc.Location = new global::System.Drawing.Point(122, 31);
			this.lblThuoc.Name = "lblThuoc";
			this.lblThuoc.Size = new global::System.Drawing.Size(92, 23);
			this.lblThuoc.TabIndex = 88;
			this.lblThuoc.Text = "0";
			this.lblThuoc.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.ForeColor = global::System.Drawing.Color.Navy;
			this.label29.Location = new global::System.Drawing.Point(7, 31);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(109, 23);
			this.label29.TabIndex = 82;
			this.label29.Text = "Chi phí thuốc: ";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblCLS.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblCLS.ForeColor = global::System.Drawing.Color.Navy;
			this.lblCLS.Location = new global::System.Drawing.Point(122, 8);
			this.lblCLS.Name = "lblCLS";
			this.lblCLS.Size = new global::System.Drawing.Size(92, 23);
			this.lblCLS.TabIndex = 87;
			this.lblCLS.Text = "0";
			this.lblCLS.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label33.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label33.ForeColor = global::System.Drawing.Color.Navy;
			this.label33.Location = new global::System.Drawing.Point(7, 77);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(109, 23);
			this.label33.TabIndex = 83;
			this.label33.Text = "Chi phí VTTH:";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label42.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.ForeColor = global::System.Drawing.Color.Navy;
			this.label42.Location = new global::System.Drawing.Point(7, 100);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(109, 23);
			this.label42.TabIndex = 86;
			this.label42.Text = "Buồng- giường:";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label34.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label34.ForeColor = global::System.Drawing.Color.Navy;
			this.label34.Location = new global::System.Drawing.Point(7, 150);
			this.label34.Name = "label34";
			this.label34.Size = new global::System.Drawing.Size(109, 20);
			this.label34.TabIndex = 84;
			this.label34.Text = "Tổng chi phí:";
			this.label34.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label41.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label41.ForeColor = global::System.Drawing.Color.Navy;
			this.label41.Location = new global::System.Drawing.Point(7, 54);
			this.label41.Name = "label41";
			this.label41.Size = new global::System.Drawing.Size(109, 23);
			this.label41.TabIndex = 85;
			this.label41.Text = "Gói dịch vụ: ";
			this.label41.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Navy;
			this.label13.Location = new global::System.Drawing.Point(107, 137);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(92, 31);
			this.label13.TabIndex = 428;
			this.label13.Text = "------------------------";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label38.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label38.ForeColor = global::System.Drawing.Color.Navy;
			this.label38.Location = new global::System.Drawing.Point(217, 170);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(104, 15);
			this.label38.TabIndex = 444;
			this.label38.Text = "(10) = (9) - (8)";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.ForeColor = global::System.Drawing.Color.Navy;
			this.label32.Location = new global::System.Drawing.Point(5, 170);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(205, 15);
			this.label32.TabIndex = 440;
			this.label32.Text = "(7) = (1)+(2)+(3)+(4)+(5)+(6)";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.panel4.Controls.Add(this.panel1);
			this.panel4.Controls.Add(this.pnlThongtinBNKCB);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(1008, 641);
			this.panel4.TabIndex = 0;
			this.panel4.TabStop = true;
			this.panel1.Controls.Add(this.tabDiagInfo);
			this.panel1.Controls.Add(this.uiGroupBox2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 132);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 509);
			this.panel1.TabIndex = 74;
			this.tabDiagInfo.ContextMenuStrip = this.ctxTronggoi_tutuc;
			this.tabDiagInfo.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabDiagInfo.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabDiagInfo.Location = new global::System.Drawing.Point(427, 0);
			this.tabDiagInfo.Name = "tabDiagInfo";
			this.tabDiagInfo.Size = new global::System.Drawing.Size(581, 509);
			this.tabDiagInfo.TabIndex = 66;
			this.tabDiagInfo.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPageChiDinhCLS,
				this.tabPageChidinhThuoc,
				this.TabPageVTTH,
				this.tabPageCauhinh,
				this.tabPagegoimo,
				this.uiTabPage3,
				this.uiTabPage1
			});
			this.tabDiagInfo.TabStop = false;
			this.tabDiagInfo.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.tabDiagInfo.SelectedTabChanged += new global::Janus.Windows.UI.Tab.TabEventHandler(this.tabDiagInfo_SelectedTabChanged);
			this.tabPageChiDinhCLS.Controls.Add(this.pnlChidinh);
			this.tabPageChiDinhCLS.Font = new global::System.Drawing.Font("Arial", 9f);
			this.tabPageChiDinhCLS.Location = new global::System.Drawing.Point(1, 24);
			this.tabPageChiDinhCLS.Name = "tabPageChiDinhCLS";
			this.tabPageChiDinhCLS.Size = new global::System.Drawing.Size(579, 484);
			this.tabPageChiDinhCLS.TabStop = true;
			this.tabPageChiDinhCLS.Text = "Cận lâm sàng";
			this.pnlChidinh.Controls.Add(this.uiTabKqCls);
			this.pnlChidinh.Controls.Add(this.grdAssignDetail);
			this.pnlChidinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlChidinh.Location = new global::System.Drawing.Point(0, 0);
			this.pnlChidinh.Name = "pnlChidinh";
			this.pnlChidinh.Size = new global::System.Drawing.Size(579, 484);
			this.pnlChidinh.TabIndex = 8;
			this.uiTabKqCls.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiTabKqCls.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTabKqCls.Location = new global::System.Drawing.Point(579, 0);
			this.uiTabKqCls.Name = "uiTabKqCls";
			this.uiTabKqCls.Size = new global::System.Drawing.Size(0, 484);
			this.uiTabKqCls.TabIndex = 255;
			this.uiTabKqCls.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPhieuDieuTri
			});
			this.uiTabKqCls.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.tabPhieuDieuTri.Controls.Add(this.pnlXQ);
			this.tabPhieuDieuTri.Controls.Add(this.pnlXN);
			this.tabPhieuDieuTri.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabPhieuDieuTri.Location = new global::System.Drawing.Point(1, 24);
			this.tabPhieuDieuTri.Name = "tabPhieuDieuTri";
			this.tabPhieuDieuTri.Size = new global::System.Drawing.Size(0, 459);
			this.tabPhieuDieuTri.TabStop = true;
			this.tabPhieuDieuTri.Text = "Kết quả CLS";
			this.pnlXQ.Controls.Add(this.pnlDynamicValues);
			this.pnlXQ.Controls.Add(this.panel3);
			this.pnlXQ.Controls.Add(this.lnkSize);
			this.pnlXQ.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlXQ.Location = new global::System.Drawing.Point(0, 0);
			this.pnlXQ.Name = "pnlXQ";
			this.pnlXQ.Size = new global::System.Drawing.Size(0, 459);
			this.pnlXQ.TabIndex = 22;
			this.pnlDynamicValues.AutoScroll = true;
			this.pnlDynamicValues.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlDynamicValues.Location = new global::System.Drawing.Point(0, 28);
			this.pnlDynamicValues.Name = "pnlDynamicValues";
			this.pnlDynamicValues.Size = new global::System.Drawing.Size(0, 415);
			this.pnlDynamicValues.TabIndex = 511;
			this.pnlDynamicValues.TabStop = true;
			this.panel3.Controls.Add(this.txtMauKQ);
			this.panel3.Controls.Add(this.label9);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(0, 28);
			this.panel3.TabIndex = 510;
			this.txtMauKQ._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtMauKQ._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKQ._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMauKQ.AddValues = true;
			this.txtMauKQ.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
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
			this.txtMauKQ.LOAI_DANHMUC = "MAUKETQUA";
			this.txtMauKQ.Location = new global::System.Drawing.Point(67, 3);
			this.txtMauKQ.MaxHeight = -1;
			this.txtMauKQ.MinTypedCharacters = 2;
			this.txtMauKQ.MyCode = "-1";
			this.txtMauKQ.MyID = "-1";
			this.txtMauKQ.Name = "txtMauKQ";
			this.txtMauKQ.RaiseEvent = false;
			this.txtMauKQ.RaiseEventEnter = true;
			this.txtMauKQ.RaiseEventEnterWhenEmpty = false;
			this.txtMauKQ.SelectedIndex = -1;
			this.txtMauKQ.Size = new global::System.Drawing.Size(0, 21);
			this.txtMauKQ.splitChar = '@';
			this.txtMauKQ.splitCharIDAndCode = '#';
			this.txtMauKQ.TabIndex = 507;
			this.txtMauKQ.TakeCode = false;
			this.txtMauKQ.txtMyCode = null;
			this.txtMauKQ.txtMyCode_Edit = null;
			this.txtMauKQ.txtMyID = null;
			this.txtMauKQ.txtMyID_Edit = null;
			this.txtMauKQ.txtMyName = null;
			this.txtMauKQ.txtMyName_Edit = null;
			this.txtMauKQ.txtNext = null;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(2, 3);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(59, 21);
			this.label9.TabIndex = 508;
			this.label9.Text = "Mẫu KQ:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlXN.Controls.Add(this.grdKetqua);
			this.pnlXN.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlXN.Location = new global::System.Drawing.Point(0, 0);
			this.pnlXN.Name = "pnlXN";
			this.pnlXN.Size = new global::System.Drawing.Size(0, 459);
			this.pnlXN.TabIndex = 0;
			this.grdKetqua.AlternatingColors = true;
			this.grdKetqua.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout5.LayoutString = componentResourceManager.GetString("grdKetqua_DesignTimeLayout.LayoutString");
			this.grdKetqua.DesignTimeLayout = gridEXLayout5;
			this.grdKetqua.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKetqua.DynamicFiltering = true;
			this.grdKetqua.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKetqua.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKetqua.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdKetqua.GroupByBoxVisible = false;
			this.grdKetqua.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdKetqua.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdKetqua.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdKetqua.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKetqua.Location = new global::System.Drawing.Point(0, 0);
			this.grdKetqua.Name = "grdKetqua";
			this.grdKetqua.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetqua.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdKetqua.Size = new global::System.Drawing.Size(0, 459);
			this.grdKetqua.TabIndex = 256;
			this.grdKetqua.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetqua.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdKetqua.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKetqua.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdKetqua.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKetqua.UseGroupRowSelector = true;
			this.grdKetqua.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPageChidinhThuoc.Controls.Add(this.pnltabkedon);
			this.tabPageChidinhThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabPageChidinhThuoc.Location = new global::System.Drawing.Point(1, 24);
			this.tabPageChidinhThuoc.Name = "tabPageChidinhThuoc";
			this.tabPageChidinhThuoc.Size = new global::System.Drawing.Size(579, 484);
			this.tabPageChidinhThuoc.TabStop = true;
			this.tabPageChidinhThuoc.Text = "Đơn thuốc";
			this.pnltabkedon.Controls.Add(this.grdPresDetail);
			this.pnltabkedon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnltabkedon.Location = new global::System.Drawing.Point(0, 0);
			this.pnltabkedon.Name = "pnltabkedon";
			this.pnltabkedon.Size = new global::System.Drawing.Size(579, 484);
			this.pnltabkedon.TabIndex = 9;
			this.grdPresDetail.AlternatingColors = true;
			this.grdPresDetail.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			this.grdPresDetail.ContextMenuStrip = this.ctxTronggoi_tutuc;
			gridEXLayout6.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout6;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.DynamicFiltering = true;
			this.grdPresDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPresDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPresDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RecordNavigator = true;
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPresDetail.Size = new global::System.Drawing.Size(579, 484);
			this.grdPresDetail.TabIndex = 2;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.TabPageVTTH.Controls.Add(this.grdVTTH);
			this.TabPageVTTH.Controls.Add(this.pnlVTTH);
			this.TabPageVTTH.Location = new global::System.Drawing.Point(1, 24);
			this.TabPageVTTH.Name = "TabPageVTTH";
			this.TabPageVTTH.Size = new global::System.Drawing.Size(579, 484);
			this.TabPageVTTH.TabStop = true;
			this.TabPageVTTH.Text = "Vật tư y tế";
			this.grdVTTH.AlternatingColors = true;
			this.grdVTTH.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			this.grdVTTH.ContextMenuStrip = this.ctxTronggoi_tutuc;
			gridEXLayout7.LayoutString = componentResourceManager.GetString("grdVTTH_DesignTimeLayout.LayoutString");
			this.grdVTTH.DesignTimeLayout = gridEXLayout7;
			this.grdVTTH.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdVTTH.DynamicFiltering = true;
			this.grdVTTH.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdVTTH.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdVTTH.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdVTTH.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH.GroupByBoxVisible = false;
			this.grdVTTH.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdVTTH.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdVTTH.Location = new global::System.Drawing.Point(0, 0);
			this.grdVTTH.Name = "grdVTTH";
			this.grdVTTH.RecordNavigator = true;
			this.grdVTTH.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdVTTH.Size = new global::System.Drawing.Size(579, 448);
			this.grdVTTH.TabIndex = 3;
			this.grdVTTH.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdVTTH.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdVTTH.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdVTTH.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdVTTH.UseGroupRowSelector = true;
			this.grdVTTH.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.pnlVTTH.Controls.Add(this.cmdChuyengoi);
			this.pnlVTTH.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlVTTH.Location = new global::System.Drawing.Point(0, 448);
			this.pnlVTTH.Name = "pnlVTTH";
			this.pnlVTTH.Size = new global::System.Drawing.Size(579, 36);
			this.pnlVTTH.TabIndex = 2;
			this.tabPageCauhinh.Controls.Add(this.grdBuongGiuong);
			this.tabPageCauhinh.Location = new global::System.Drawing.Point(1, 24);
			this.tabPageCauhinh.Name = "tabPageCauhinh";
			this.tabPageCauhinh.Size = new global::System.Drawing.Size(579, 484);
			this.tabPageCauhinh.TabStop = true;
			this.tabPageCauhinh.Text = "Buồng giường";
			this.grdBuongGiuong.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			gridEXLayout8.LayoutString = componentResourceManager.GetString("grdBuongGiuong_DesignTimeLayout.LayoutString");
			this.grdBuongGiuong.DesignTimeLayout = gridEXLayout8;
			this.grdBuongGiuong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdBuongGiuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdBuongGiuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdBuongGiuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdBuongGiuong.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdBuongGiuong.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdBuongGiuong.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdBuongGiuong.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdBuongGiuong.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdBuongGiuong.GroupByBoxVisible = false;
			this.grdBuongGiuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdBuongGiuong.Location = new global::System.Drawing.Point(0, 0);
			this.grdBuongGiuong.Name = "grdBuongGiuong";
			this.grdBuongGiuong.RecordNavigator = true;
			this.grdBuongGiuong.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdBuongGiuong.Size = new global::System.Drawing.Size(579, 484);
			this.grdBuongGiuong.TabIndex = 6;
			this.grdBuongGiuong.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdBuongGiuong.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdBuongGiuong.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdBuongGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.tabPagegoimo.Controls.Add(this.pnlKetluan);
			this.tabPagegoimo.Font = new global::System.Drawing.Font("Arial", 9f);
			this.tabPagegoimo.Location = new global::System.Drawing.Point(1, 24);
			this.tabPagegoimo.Name = "tabPagegoimo";
			this.tabPagegoimo.Size = new global::System.Drawing.Size(579, 484);
			this.tabPagegoimo.TabStop = true;
			this.tabPagegoimo.TabVisible = false;
			this.tabPagegoimo.Text = "Gói dịch vụ";
			this.pnlKetluan.Controls.Add(this.grdGoidichvu);
			this.pnlKetluan.Controls.Add(this.pnlGoiDV);
			this.pnlKetluan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlKetluan.Location = new global::System.Drawing.Point(0, 0);
			this.pnlKetluan.Name = "pnlKetluan";
			this.pnlKetluan.Size = new global::System.Drawing.Size(579, 484);
			this.pnlKetluan.TabIndex = 6;
			this.pnlGoiDV.Controls.Add(this.chkintachgoidichvu);
			this.pnlGoiDV.Controls.Add(this.cmdIngoiDV);
			this.pnlGoiDV.Controls.Add(this.cmdXoagoiDV);
			this.pnlGoiDV.Controls.Add(this.cmdSuagoiDV);
			this.pnlGoiDV.Controls.Add(this.cmdThemgoiDV);
			this.pnlGoiDV.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlGoiDV.Location = new global::System.Drawing.Point(0, 446);
			this.pnlGoiDV.Name = "pnlGoiDV";
			this.pnlGoiDV.Size = new global::System.Drawing.Size(579, 38);
			this.pnlGoiDV.TabIndex = 445;
			this.chkintachgoidichvu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkintachgoidichvu.AutoSize = true;
			this.chkintachgoidichvu.Location = new global::System.Drawing.Point(423, 10);
			this.chkintachgoidichvu.Name = "chkintachgoidichvu";
			this.chkintachgoidichvu.Size = new global::System.Drawing.Size(69, 19);
			this.chkintachgoidichvu.TabIndex = 17;
			this.chkintachgoidichvu.Text = "In tách?";
			this.chkintachgoidichvu.UseVisualStyleBackColor = true;
			this.uiTabPage3.Controls.Add(this.grdChiphithem);
			this.uiTabPage3.Controls.Add(this.panel2);
			this.uiTabPage3.Key = "CHIPHITHEM";
			this.uiTabPage3.Location = new global::System.Drawing.Point(1, 24);
			this.uiTabPage3.Name = "uiTabPage3";
			this.uiTabPage3.Size = new global::System.Drawing.Size(579, 484);
			this.uiTabPage3.TabStop = true;
			this.uiTabPage3.TabVisible = false;
			this.uiTabPage3.Text = "Chi phí thêm";
			this.panel2.Controls.Add(this.checkBox1);
			this.panel2.Controls.Add(this.uiButton1);
			this.panel2.Controls.Add(this.cmdXoachiphithem);
			this.panel2.Controls.Add(this.cmdSuachiphithem);
			this.panel2.Controls.Add(this.cmdThemchiphithem);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(0, 446);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(579, 38);
			this.panel2.TabIndex = 446;
			this.checkBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.checkBox1.AutoSize = true;
			this.checkBox1.Checked = true;
			this.checkBox1.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.checkBox1.Location = new global::System.Drawing.Point(366, 10);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new global::System.Drawing.Size(116, 20);
			this.checkBox1.TabIndex = 17;
			this.checkBox1.Text = "In tách phiếu?";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.uiTabPage1.Controls.Add(this.panel11);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 24);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(579, 484);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.TabVisible = false;
			this.uiTabPage1.Text = "Tạm ứng";
			this.panel11.Controls.Add(this.grdTamung);
			this.panel11.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel11.Location = new global::System.Drawing.Point(0, 0);
			this.panel11.Name = "panel11";
			this.panel11.Size = new global::System.Drawing.Size(579, 484);
			this.panel11.TabIndex = 1;
			this.grdTamung.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdTamung.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			this.grdTamung.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin tiền tạm ứng</FilterRowInfoText></LocalizableData>";
			gridEXLayout9.LayoutString = componentResourceManager.GetString("grdTamung_DesignTimeLayout.LayoutString");
			this.grdTamung.DesignTimeLayout = gridEXLayout9;
			this.grdTamung.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdTamung.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdTamung.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdTamung.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdTamung.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdTamung.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdTamung.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdTamung.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdTamung.GroupByBoxVisible = false;
			this.grdTamung.GroupTotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdTamung.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdTamung.Location = new global::System.Drawing.Point(0, 0);
			this.grdTamung.Name = "grdTamung";
			this.grdTamung.RecordNavigator = true;
			this.grdTamung.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTamung.Size = new global::System.Drawing.Size(579, 484);
			this.grdTamung.TabIndex = 38;
			this.grdTamung.TabStop = false;
			this.grdTamung.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTamung.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Beige;
			this.grdTamung.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdTamung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.pnlThongtinBNKCB.Controls.Add(this.uiTabThongtinBN);
			this.pnlThongtinBNKCB.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlThongtinBNKCB.Location = new global::System.Drawing.Point(0, 0);
			this.pnlThongtinBNKCB.Name = "pnlThongtinBNKCB";
			this.pnlThongtinBNKCB.Size = new global::System.Drawing.Size(1008, 132);
			this.pnlThongtinBNKCB.TabIndex = 0;
			this.pnlThongtinBNKCB.TabStop = true;
			this.uiTabThongtinBN.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTabThongtinBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTabThongtinBN.Location = new global::System.Drawing.Point(0, 0);
			this.uiTabThongtinBN.Name = "uiTabThongtinBN";
			this.uiTabThongtinBN.Size = new global::System.Drawing.Size(1008, 132);
			this.uiTabThongtinBN.TabIndex = 469;
			this.uiTabThongtinBN.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage6
			});
			this.uiTabThongtinBN.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage6.Controls.Add(this.pnlPatientInfor);
			this.uiTabPage6.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage6.Name = "uiTabPage6";
			this.uiTabPage6.Size = new global::System.Drawing.Size(1006, 108);
			this.uiTabPage6.TabStop = true;
			this.uiTabPage6.Text = "Thông tin Bệnh nhân";
			this.pnlPatientInfor.Controls.Add(this.cboKhoanoitru);
			this.pnlPatientInfor.Controls.Add(this.cmdconfig2);
			this.pnlPatientInfor.Controls.Add(this.txtIdPhieudieutri);
			this.pnlPatientInfor.Controls.Add(this.txtKhoanoitru);
			this.pnlPatientInfor.Controls.Add(this.txtPatient_ID);
			this.pnlPatientInfor.Controls.Add(this.txtTuoi);
			this.pnlPatientInfor.Controls.Add(this.txtBHTT);
			this.pnlPatientInfor.Controls.Add(this.txtDiaChi);
			this.pnlPatientInfor.Controls.Add(this.lblKhoatonghop);
			this.pnlPatientInfor.Controls.Add(this.dtpNgaynhapvien);
			this.pnlPatientInfor.Controls.Add(this.ucError1);
			this.pnlPatientInfor.Controls.Add(this.txtGiuong);
			this.pnlPatientInfor.Controls.Add(this.label8);
			this.pnlPatientInfor.Controls.Add(this.label7);
			this.pnlPatientInfor.Controls.Add(this.label5);
			this.pnlPatientInfor.Controls.Add(this.txtSoBHYT);
			this.pnlPatientInfor.Controls.Add(this.label30);
			this.pnlPatientInfor.Controls.Add(this.txtPatient_Name);
			this.pnlPatientInfor.Controls.Add(this.dtpNgayhethanBHYT);
			this.pnlPatientInfor.Controls.Add(this.label20);
			this.pnlPatientInfor.Controls.Add(this.label4);
			this.pnlPatientInfor.Controls.Add(this.label17);
			this.pnlPatientInfor.Controls.Add(this.label16);
			this.pnlPatientInfor.Controls.Add(this.txtObjectType_Name);
			this.pnlPatientInfor.Controls.Add(this.txtGioitinh);
			this.pnlPatientInfor.Controls.Add(this.txtBuong);
			this.pnlPatientInfor.Controls.Add(this.label15);
			this.pnlPatientInfor.Controls.Add(this.dtInput_Date);
			this.pnlPatientInfor.Controls.Add(this.txtPatient_Code);
			this.pnlPatientInfor.Controls.Add(this.label2);
			this.pnlPatientInfor.Controls.Add(this.label19);
			this.pnlPatientInfor.Controls.Add(this.label18);
			this.pnlPatientInfor.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlPatientInfor.Location = new global::System.Drawing.Point(0, 0);
			this.pnlPatientInfor.Name = "pnlPatientInfor";
			this.pnlPatientInfor.Size = new global::System.Drawing.Size(1006, 108);
			this.pnlPatientInfor.TabIndex = 468;
			this.pnlPatientInfor.Paint += new global::System.Windows.Forms.PaintEventHandler(this.pnlPatientInfor_Paint);
			this.cboKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoanoitru.Location = new global::System.Drawing.Point(523, 9);
			this.cboKhoanoitru.Name = "cboKhoanoitru";
			this.cboKhoanoitru.Size = new global::System.Drawing.Size(379, 21);
			this.cboKhoanoitru.TabIndex = 470;
			this.cboKhoanoitru.Text = "Khoa tổng hợp";
			this.cboKhoanoitru.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtIdPhieudieutri.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdPhieudieutri.Location = new global::System.Drawing.Point(828, 57);
			this.txtIdPhieudieutri.Name = "txtIdPhieudieutri";
			this.txtIdPhieudieutri.ReadOnly = true;
			this.txtIdPhieudieutri.Size = new global::System.Drawing.Size(74, 21);
			this.txtIdPhieudieutri.TabIndex = 461;
			this.txtIdPhieudieutri.TabStop = false;
			this.txtIdPhieudieutri.Visible = false;
			this.txtIdPhieudieutri.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(523, 57);
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.ReadOnly = true;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(379, 21);
			this.txtKhoanoitru.TabIndex = 62;
			this.txtKhoanoitru.TabStop = false;
			this.txtKhoanoitru.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(322, 8);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.Size = new global::System.Drawing.Size(107, 21);
			this.txtPatient_ID.TabIndex = 11;
			this.txtPatient_ID.TabStop = false;
			this.txtPatient_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTuoi.BackColor = global::System.Drawing.Color.White;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtTuoi.Location = new global::System.Drawing.Point(322, 33);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(107, 21);
			this.txtTuoi.TabIndex = 455;
			this.txtTuoi.TabStop = false;
			this.txtTuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtTuoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtBHTT.BackColor = global::System.Drawing.Color.White;
			this.txtBHTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBHTT.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.txtBHTT.Location = new global::System.Drawing.Point(279, 82);
			this.txtBHTT.Name = "txtBHTT";
			this.txtBHTT.ReadOnly = true;
			this.txtBHTT.Size = new global::System.Drawing.Size(41, 21);
			this.txtBHTT.TabIndex = 12;
			this.txtBHTT.TabStop = false;
			this.txtBHTT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtBHTT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(100, 57);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(329, 21);
			this.txtDiaChi.TabIndex = 12;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblKhoatonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoatonghop.Location = new global::System.Drawing.Point(423, 6);
			this.lblKhoatonghop.Name = "lblKhoatonghop";
			this.lblKhoatonghop.Size = new global::System.Drawing.Size(99, 23);
			this.lblKhoatonghop.TabIndex = 468;
			this.lblKhoatonghop.Text = "Khoa tổng hợp:";
			this.lblKhoatonghop.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaynhapvien.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgaynhapvien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaynhapvien.DropDownCalendar.Name = "";
			this.dtpNgaynhapvien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaynhapvien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtpNgaynhapvien.Location = new global::System.Drawing.Point(757, 32);
			this.dtpNgaynhapvien.Name = "dtpNgaynhapvien";
			this.dtpNgaynhapvien.ReadOnly = true;
			this.dtpNgaynhapvien.ShowUpDown = true;
			this.dtpNgaynhapvien.Size = new global::System.Drawing.Size(145, 21);
			this.dtpNgaynhapvien.TabIndex = 465;
			this.dtpNgaynhapvien.TabStop = false;
			this.dtpNgaynhapvien.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpNgaynhapvien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.ucError1.Color1 = global::System.Drawing.Color.Yellow;
			this.ucError1.Color2 = global::System.Drawing.Color.Red;
			this.ucError1.EllapsedTime = 1000;
			this.ucError1.ErrText = "";
			this.ucError1.Location = new global::System.Drawing.Point(3, 123);
			this.ucError1.Name = "ucError1";
			this.ucError1.NumberofBrlink = 5;
			this.ucError1.Size = new global::System.Drawing.Size(20, 20);
			this.ucError1.TabIndex = 463;
			this.ucError1.Visible = false;
			this.txtGiuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGiuong.Location = new global::System.Drawing.Point(731, 82);
			this.txtGiuong.Name = "txtGiuong";
			this.txtGiuong.ReadOnly = true;
			this.txtGiuong.Size = new global::System.Drawing.Size(171, 21);
			this.txtGiuong.TabIndex = 460;
			this.txtGiuong.TabStop = false;
			this.txtGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtGiuong.TextChanged += new global::System.EventHandler(this.txtGiuong_TextChanged);
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(671, 83);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(59, 21);
			this.label8.TabIndex = 459;
			this.label8.Text = "Giường:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Click += new global::System.EventHandler(this.label8_Click);
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(457, 83);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(65, 21);
			this.label7.TabIndex = 458;
			this.label7.Text = "Buồng:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(423, 57);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(99, 21);
			this.label5.TabIndex = 431;
			this.label5.Text = "Khoa hiện tại:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(100, 82);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(178, 21);
			this.txtSoBHYT.TabIndex = 12;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label30.Location = new global::System.Drawing.Point(423, 31);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(99, 21);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày khám:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Name.ForeColor = global::System.Drawing.Color.Black;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(100, 33);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(178, 21);
			this.txtPatient_Name.TabIndex = 12;
			this.txtPatient_Name.TabStop = false;
			this.txtPatient_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtpNgayhethanBHYT.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayhethanBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhethanBHYT.DropDownCalendar.Name = "";
			this.dtpNgayhethanBHYT.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayhethanBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhethanBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.dtpNgayhethanBHYT.Location = new global::System.Drawing.Point(322, 82);
			this.dtpNgayhethanBHYT.Name = "dtpNgayhethanBHYT";
			this.dtpNgayhethanBHYT.ReadOnly = true;
			this.dtpNgayhethanBHYT.ShowUpDown = true;
			this.dtpNgayhethanBHYT.Size = new global::System.Drawing.Size(107, 21);
			this.dtpNgayhethanBHYT.TabIndex = 457;
			this.dtpNgayhethanBHYT.TabStop = false;
			this.dtpNgayhethanBHYT.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtpNgayhethanBHYT.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label20.Location = new global::System.Drawing.Point(2, 33);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(99, 21);
			this.label20.TabIndex = 5;
			this.label20.Text = "Họ  và tên:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.Location = new global::System.Drawing.Point(2, 83);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(99, 21);
			this.label4.TabIndex = 17;
			this.label4.Text = "Mã thẻ BHYT:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label17.ForeColor = global::System.Drawing.Color.Navy;
			this.label17.Location = new global::System.Drawing.Point(908, 121);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(99, 21);
			this.label17.TabIndex = 456;
			this.label17.Text = "Hạn BHYT:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label16.Location = new global::System.Drawing.Point(987, 121);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(16, 21);
			this.label16.TabIndex = 13;
			this.label16.Text = "Đối tượng :";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Visible = false;
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(990, 121);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(10, 21);
			this.txtObjectType_Name.TabIndex = 12;
			this.txtObjectType_Name.TabStop = false;
			this.txtObjectType_Name.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtObjectType_Name.Visible = false;
			this.txtGioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtGioitinh.Location = new global::System.Drawing.Point(277, 33);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(43, 21);
			this.txtGioitinh.TabIndex = 12;
			this.txtGioitinh.TabStop = false;
			this.txtGioitinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtGioitinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtBuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtBuong.Location = new global::System.Drawing.Point(523, 82);
			this.txtBuong.Name = "txtBuong";
			this.txtBuong.ReadOnly = true;
			this.txtBuong.Size = new global::System.Drawing.Size(141, 21);
			this.txtBuong.TabIndex = 62;
			this.txtBuong.TabStop = false;
			this.txtBuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.Location = new global::System.Drawing.Point(2, 57);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(99, 21);
			this.label15.TabIndex = 45;
			this.label15.Text = "Địa chỉ BN:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtInput_Date.Location = new global::System.Drawing.Point(523, 32);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(141, 21);
			this.dtInput_Date.TabIndex = 12;
			this.dtInput_Date.TabStop = false;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.dtInput_Date.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.Location = new global::System.Drawing.Point(662, 31);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(97, 21);
			this.label2.TabIndex = 466;
			this.label2.Text = "Ngày nhập viện:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label19.Location = new global::System.Drawing.Point(278, 8);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(43, 21);
			this.label19.TabIndex = 7;
			this.label19.Text = "ID BN";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = global::System.Drawing.SystemColors.ButtonFace;
			base.ClientSize = new global::System.Drawing.Size(1008, 641);
			base.Controls.Add(this.panel4);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "frm_TonghopRavien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Duyệt tổng hợp dữ liệu nội trú trước khi thanh toán ra viện";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.frm_TonghopRavien_FormClosed);
			this.ctxTronggoi_tutuc.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGoidichvu).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChiphithem).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.panel5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieudieutri).EndInit();
			this.panel7.ResumeLayout(false);
			this.panel7.PerformLayout();
			this.panel4.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabDiagInfo).EndInit();
			this.tabDiagInfo.ResumeLayout(false);
			this.tabPageChiDinhCLS.ResumeLayout(false);
			this.pnlChidinh.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTabKqCls).EndInit();
			this.uiTabKqCls.ResumeLayout(false);
			this.tabPhieuDieuTri.ResumeLayout(false);
			this.pnlXQ.ResumeLayout(false);
			this.pnlXQ.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.pnlXN.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKetqua).EndInit();
			this.tabPageChidinhThuoc.ResumeLayout(false);
			this.pnltabkedon.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			this.TabPageVTTH.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH).EndInit();
			this.pnlVTTH.ResumeLayout(false);
			this.tabPageCauhinh.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdBuongGiuong).EndInit();
			this.tabPagegoimo.ResumeLayout(false);
			this.pnlKetluan.ResumeLayout(false);
			this.pnlGoiDV.ResumeLayout(false);
			this.pnlGoiDV.PerformLayout();
			this.uiTabPage3.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.uiTabPage1.ResumeLayout(false);
			this.panel11.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdTamung).EndInit();
			this.pnlThongtinBNKCB.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTabThongtinBN).EndInit();
			this.uiTabThongtinBN.ResumeLayout(false);
			this.uiTabPage6.ResumeLayout(false);
			this.pnlPatientInfor.ResumeLayout(false);
			this.pnlPatientInfor.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040021FF RID: 8703
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002200 RID: 8704
		private global::System.Windows.Forms.ContextMenuStrip ctxTronggoi_tutuc;

		// Token: 0x04002201 RID: 8705
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002202 RID: 8706
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04002203 RID: 8707
		private global::Janus.Windows.UI.Tab.UITab tabDiagInfo;

		// Token: 0x04002204 RID: 8708
		private global::Janus.Windows.UI.Tab.UITabPage tabPagegoimo;

		// Token: 0x04002205 RID: 8709
		private global::System.Windows.Forms.Panel pnlKetluan;

		// Token: 0x04002206 RID: 8710
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChiDinhCLS;

		// Token: 0x04002207 RID: 8711
		private global::Janus.Windows.UI.Tab.UITabPage tabPageChidinhThuoc;

		// Token: 0x04002208 RID: 8712
		private global::Janus.Windows.UI.Tab.UITabPage tabPageCauhinh;

		// Token: 0x04002209 RID: 8713
		private global::System.Windows.Forms.Panel pnlThongtinBNKCB;

		// Token: 0x0400220A RID: 8714
		private global::System.Windows.Forms.Panel pnlChidinh;

		// Token: 0x0400220B RID: 8715
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x0400220C RID: 8716
		private global::System.Windows.Forms.Panel pnltabkedon;

		// Token: 0x0400220D RID: 8717
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x0400220E RID: 8718
		private global::Janus.Windows.UI.Tab.UITabPage TabPageVTTH;

		// Token: 0x0400220F RID: 8719
		private global::Janus.Windows.GridEX.GridEX grdVTTH;

		// Token: 0x04002210 RID: 8720
		private global::System.Windows.Forms.Panel pnlVTTH;

		// Token: 0x04002211 RID: 8721
		private global::Janus.Windows.UI.Tab.UITab uiTabThongtinBN;

		// Token: 0x04002212 RID: 8722
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage6;

		// Token: 0x04002213 RID: 8723
		private global::System.Windows.Forms.Panel pnlPatientInfor;

		// Token: 0x04002214 RID: 8724
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGiuong;

		// Token: 0x04002215 RID: 8725
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04002216 RID: 8726
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002217 RID: 8727
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002218 RID: 8728
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002219 RID: 8729
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x0400221A RID: 8730
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhoanoitru;

		// Token: 0x0400221B RID: 8731
		private global::System.Windows.Forms.Label label30;

		// Token: 0x0400221C RID: 8732
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x0400221D RID: 8733
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhethanBHYT;

		// Token: 0x0400221E RID: 8734
		private global::System.Windows.Forms.Label label20;

		// Token: 0x0400221F RID: 8735
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002220 RID: 8736
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04002221 RID: 8737
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04002222 RID: 8738
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002223 RID: 8739
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04002224 RID: 8740
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x04002225 RID: 8741
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x04002226 RID: 8742
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBuong;

		// Token: 0x04002227 RID: 8743
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04002228 RID: 8744
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04002229 RID: 8745
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x0400222A RID: 8746
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x0400222B RID: 8747
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x0400222C RID: 8748
		private global::System.Windows.Forms.Panel pnlGoiDV;

		// Token: 0x0400222D RID: 8749
		private global::System.Windows.Forms.CheckBox chkintachgoidichvu;

		// Token: 0x0400222E RID: 8750
		private global::Janus.Windows.EditControls.UIButton cmdIngoiDV;

		// Token: 0x0400222F RID: 8751
		private global::Janus.Windows.EditControls.UIButton cmdXoagoiDV;

		// Token: 0x04002230 RID: 8752
		private global::Janus.Windows.EditControls.UIButton cmdSuagoiDV;

		// Token: 0x04002231 RID: 8753
		private global::Janus.Windows.EditControls.UIButton cmdThemgoiDV;

		// Token: 0x04002232 RID: 8754
		private global::Janus.Windows.EditControls.UIButton cmdChuyengoi;

		// Token: 0x04002233 RID: 8755
		private global::Janus.Windows.UI.Tab.UITab uiTabKqCls;

		// Token: 0x04002234 RID: 8756
		private global::Janus.Windows.UI.Tab.UITabPage tabPhieuDieuTri;

		// Token: 0x04002235 RID: 8757
		private global::System.Windows.Forms.Panel pnlXN;

		// Token: 0x04002236 RID: 8758
		private global::Janus.Windows.GridEX.GridEX grdKetqua;

		// Token: 0x04002237 RID: 8759
		private global::System.Windows.Forms.Panel pnlXQ;

		// Token: 0x04002238 RID: 8760
		private global::System.Windows.Forms.LinkLabel lnkSize;

		// Token: 0x04002239 RID: 8761
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400223A RID: 8762
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x0400223B RID: 8763
		private global::System.Windows.Forms.Panel panel7;

		// Token: 0x0400223C RID: 8764
		private global::Janus.Windows.EditControls.UIButton cmdRavien;

		// Token: 0x0400223D RID: 8765
		private global::Janus.Windows.EditControls.UIButton cmdTonghop;

		// Token: 0x0400223E RID: 8766
		private global::Janus.Windows.GridEX.GridEX grdBuongGiuong;

		// Token: 0x0400223F RID: 8767
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04002240 RID: 8768
		private global::System.Windows.Forms.Panel panel11;

		// Token: 0x04002241 RID: 8769
		private global::Janus.Windows.GridEX.GridEX grdTamung;

		// Token: 0x04002242 RID: 8770
		private global::System.Windows.Forms.Label lblTongChiphi;

		// Token: 0x04002243 RID: 8771
		private global::System.Windows.Forms.Label lblBuonggiuong;

		// Token: 0x04002244 RID: 8772
		private global::System.Windows.Forms.Label lblVTTH;

		// Token: 0x04002245 RID: 8773
		private global::System.Windows.Forms.Label lblDichvu;

		// Token: 0x04002246 RID: 8774
		private global::System.Windows.Forms.Label lblThuoc;

		// Token: 0x04002247 RID: 8775
		private global::System.Windows.Forms.Label lblCLS;

		// Token: 0x04002248 RID: 8776
		private global::System.Windows.Forms.Label label42;

		// Token: 0x04002249 RID: 8777
		private global::System.Windows.Forms.Label label41;

		// Token: 0x0400224A RID: 8778
		private global::System.Windows.Forms.Label label34;

		// Token: 0x0400224B RID: 8779
		private global::System.Windows.Forms.Label label33;

		// Token: 0x0400224C RID: 8780
		private global::System.Windows.Forms.Label label29;

		// Token: 0x0400224D RID: 8781
		private global::System.Windows.Forms.Label label28;

		// Token: 0x0400224E RID: 8782
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage3;

		// Token: 0x0400224F RID: 8783
		private global::Janus.Windows.EditControls.UICheckBox chkXacnhan;

		// Token: 0x04002250 RID: 8784
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIdPhieudieutri;

		// Token: 0x04002251 RID: 8785
		private global::VNS.HIS.UCs.UCError ucError1;

		// Token: 0x04002252 RID: 8786
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002253 RID: 8787
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002254 RID: 8788
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaynhapvien;

		// Token: 0x04002255 RID: 8789
		private global::Janus.Windows.EditControls.UIButton cmdXacnhan;

		// Token: 0x04002256 RID: 8790
		private global::Janus.Windows.EditControls.UIButton cmdInphoiBHYT;

		// Token: 0x04002257 RID: 8791
		private global::Janus.Windows.GridEX.GridEX grdGoidichvu;

		// Token: 0x04002258 RID: 8792
		private global::Janus.Windows.GridEX.GridEX grdChiphithem;

		// Token: 0x04002259 RID: 8793
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400225A RID: 8794
		private global::System.Windows.Forms.CheckBox checkBox1;

		// Token: 0x0400225B RID: 8795
		private global::Janus.Windows.EditControls.UIButton uiButton1;

		// Token: 0x0400225C RID: 8796
		private global::Janus.Windows.EditControls.UIButton cmdXoachiphithem;

		// Token: 0x0400225D RID: 8797
		private global::Janus.Windows.EditControls.UIButton cmdSuachiphithem;

		// Token: 0x0400225E RID: 8798
		private global::Janus.Windows.EditControls.UIButton cmdThemchiphithem;

		// Token: 0x0400225F RID: 8799
		private global::System.Windows.Forms.Label lblChiphithem;

		// Token: 0x04002260 RID: 8800
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002261 RID: 8801
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04002262 RID: 8802
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002263 RID: 8803
		private global::System.Windows.Forms.LinkLabel lnkViewAll;

		// Token: 0x04002264 RID: 8804
		private global::System.Windows.Forms.ToolStripMenuItem mnuTronggoi;

		// Token: 0x04002265 RID: 8805
		private global::System.Windows.Forms.ToolStripMenuItem mnuTutuc;

		// Token: 0x04002266 RID: 8806
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04002267 RID: 8807
		private global::System.Windows.Forms.ToolStripMenuItem mnuCancel;

		// Token: 0x04002268 RID: 8808
		private global::System.Windows.Forms.Label lblKhoatonghop;

		// Token: 0x04002269 RID: 8809
		private global::System.Windows.Forms.FlowLayoutPanel pnlDynamicValues;

		// Token: 0x0400226A RID: 8810
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400226B RID: 8811
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtMauKQ;

		// Token: 0x0400226C RID: 8812
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400226D RID: 8813
		private global::System.Windows.Forms.ToolStripMenuItem mnughepgiuong;

		// Token: 0x0400226E RID: 8814
		private global::Janus.Windows.EditControls.UIButton cmdconfig2;

		// Token: 0x0400226F RID: 8815
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHTT;

		// Token: 0x04002270 RID: 8816
		private global::System.Windows.Forms.Label lblBNChiTra;

		// Token: 0x04002271 RID: 8817
		private global::System.Windows.Forms.Label lblTuTuc;

		// Token: 0x04002272 RID: 8818
		private global::System.Windows.Forms.Label lblBHYTChiTra;

		// Token: 0x04002273 RID: 8819
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04002274 RID: 8820
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04002275 RID: 8821
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002276 RID: 8822
		private global::System.Windows.Forms.Label lblChenhlech;

		// Token: 0x04002277 RID: 8823
		private global::System.Windows.Forms.Label lblTongtamung;

		// Token: 0x04002278 RID: 8824
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04002279 RID: 8825
		private global::System.Windows.Forms.Label lblBNNop;

		// Token: 0x0400227A RID: 8826
		private global::System.Windows.Forms.Label label21;

		// Token: 0x0400227B RID: 8827
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400227C RID: 8828
		private global::System.Windows.Forms.Label label38;

		// Token: 0x0400227D RID: 8829
		private global::System.Windows.Forms.Label label37;

		// Token: 0x0400227E RID: 8830
		private global::System.Windows.Forms.Label label36;

		// Token: 0x0400227F RID: 8831
		private global::System.Windows.Forms.Label label35;

		// Token: 0x04002280 RID: 8832
		private global::System.Windows.Forms.Label label32;

		// Token: 0x04002281 RID: 8833
		private global::System.Windows.Forms.Label label31;

		// Token: 0x04002282 RID: 8834
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04002283 RID: 8835
		private global::System.Windows.Forms.Label label25;

		// Token: 0x04002284 RID: 8836
		private global::System.Windows.Forms.Label label27;

		// Token: 0x04002285 RID: 8837
		private global::System.Windows.Forms.Label label24;

		// Token: 0x04002286 RID: 8838
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04002287 RID: 8839
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04002288 RID: 8840
		private global::System.Windows.Forms.ToolStripMenuItem cmdthemmoi;

		// Token: 0x04002289 RID: 8841
		private global::System.Windows.Forms.ToolStripMenuItem cmdketThucgiuong;

		// Token: 0x0400228A RID: 8842
		private global::Janus.Windows.EditControls.UIComboBox cboKhoanoitru;

		// Token: 0x0400228B RID: 8843
		private global::Janus.Windows.GridEX.GridEX grdPhieudieutri;
	}
}
