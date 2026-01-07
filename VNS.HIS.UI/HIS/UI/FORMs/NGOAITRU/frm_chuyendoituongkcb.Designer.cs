namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000EE RID: 238
	public partial class frm_chuyendoituongkcb : global::System.Windows.Forms.Form
	{
		// Token: 0x06001711 RID: 5905 RVA: 0x002D4A48 File Offset: 0x002D2C48
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x002D4A80 File Offset: 0x002D2C80
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_chuyendoituongkcb));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.pnlBHYT = new global::System.Windows.Forms.Panel();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtMaDTsinhsong = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkGiayBHYT = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkTraiTuyen = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkChuyenVien = new global::Janus.Windows.EditControls.UICheckBox();
			this.label39 = new global::System.Windows.Forms.Label();
			this.txtDiachi_bhyt = new global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
			this.dtInsToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label40 = new global::System.Windows.Forms.Label();
			this.lblMatheBHYT = new global::System.Windows.Forms.Label();
			this.dtInsFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label20 = new global::System.Windows.Forms.Label();
			this.lnkThem = new global::System.Windows.Forms.LinkLabel();
			this.lblClinicName = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.lblNoiCapThe = new global::System.Windows.Forms.Label();
			this.lblDiachiBHYT = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.txtOldName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtptramDauthe = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtPtramBHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtNoiDKKCBBD = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNoiDongtrusoKCBBD = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtOthu6 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtOthu5 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtOthu4 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNoiphattheBHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaQuyenloi_BHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaDtuong_BHYT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.labelCommand1 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand2 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.txtTEN_BN = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtGioiTinh = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.separatorCommand1 = new global::Janus.Windows.Ribbon.SeparatorCommand();
			this.panel1.SuspendLayout();
			this.panel4.SuspendLayout();
			this.pnlBHYT.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(616, 78);
			this.panel1.TabIndex = 2;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(90, 41);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(450, 26);
			this.label2.TabIndex = 542;
			this.label2.Text = "Điều kiện chuyển đổi là Bệnh nhân chưa được thanh toán dịch vụ nào...";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(90, 11);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(450, 26);
			this.label1.TabIndex = 541;
			this.label1.Text = "Chuyển đổi đối tượng khám chữa bệnh";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(83, 78);
			this.panel2.TabIndex = 0;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(186, 338);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(116, 37);
			this.cmdSave.TabIndex = 16;
			this.cmdSave.Text = "Đồng ý (Ctrl+S)";
			this.cmdSave.ToolTipText = "Nhấn vào đây để thực hiện chuyển đổi đối tượng";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose.Location = new global::System.Drawing.Point(308, 338);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(116, 37);
			this.cmdClose.TabIndex = 17;
			this.cmdClose.Text = "Thoát(Esc)";
			this.cmdClose.ToolTipText = "Nhấn vào đây để thoát khỏi chức năng";
			this.cmdClose.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.panel4.Controls.Add(this.txtOldName);
			this.panel4.Controls.Add(this.cboDoituongKCB);
			this.panel4.Controls.Add(this.label10);
			this.panel4.Controls.Add(this.label3);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel4.Location = new global::System.Drawing.Point(0, 78);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(616, 39);
			this.panel4.TabIndex = 0;
			this.panel4.TabStop = true;
			this.cboDoituongKCB.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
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
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(378, 10);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(188, 23);
			this.cboDoituongKCB.TabIndex = 601;
			this.cboDoituongKCB.Text = "Đối tượng KCB";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(274, 7);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(105, 26);
			this.label10.TabIndex = 540;
			this.label10.Text = "Đối tượng mới:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label3.Location = new global::System.Drawing.Point(8, 7);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(107, 26);
			this.label3.TabIndex = 542;
			this.label3.Text = "Đối tượng cũ:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlBHYT.Controls.Add(this.label4);
			this.pnlBHYT.Controls.Add(this.txtGioiTinh);
			this.pnlBHYT.Controls.Add(this.txtNamSinh);
			this.pnlBHYT.Controls.Add(this.txtTEN_BN);
			this.pnlBHYT.Controls.Add(this.txtNoiDKKCBBD);
			this.pnlBHYT.Controls.Add(this.txtNoiDongtrusoKCBBD);
			this.pnlBHYT.Controls.Add(this.txtOthu6);
			this.pnlBHYT.Controls.Add(this.txtOthu5);
			this.pnlBHYT.Controls.Add(this.txtOthu4);
			this.pnlBHYT.Controls.Add(this.txtNoiphattheBHYT);
			this.pnlBHYT.Controls.Add(this.txtMaQuyenloi_BHYT);
			this.pnlBHYT.Controls.Add(this.txtMaDtuong_BHYT);
			this.pnlBHYT.Controls.Add(this.label5);
			this.pnlBHYT.Controls.Add(this.txtptramDauthe);
			this.pnlBHYT.Controls.Add(this.txtPtramBHYT);
			this.pnlBHYT.Controls.Add(this.label14);
			this.pnlBHYT.Controls.Add(this.label13);
			this.pnlBHYT.Controls.Add(this.txtMaDTsinhsong);
			this.pnlBHYT.Controls.Add(this.chkGiayBHYT);
			this.pnlBHYT.Controls.Add(this.chkTraiTuyen);
			this.pnlBHYT.Controls.Add(this.chkChuyenVien);
			this.pnlBHYT.Controls.Add(this.label39);
			this.pnlBHYT.Controls.Add(this.txtDiachi_bhyt);
			this.pnlBHYT.Controls.Add(this.dtInsToDate);
			this.pnlBHYT.Controls.Add(this.lblMatheBHYT);
			this.pnlBHYT.Controls.Add(this.dtInsFromDate);
			this.pnlBHYT.Controls.Add(this.label20);
			this.pnlBHYT.Controls.Add(this.lblClinicName);
			this.pnlBHYT.Controls.Add(this.label24);
			this.pnlBHYT.Controls.Add(this.lblNoiCapThe);
			this.pnlBHYT.Controls.Add(this.lblDiachiBHYT);
			this.pnlBHYT.Controls.Add(this.label40);
			this.pnlBHYT.Controls.Add(this.lnkThem);
			this.pnlBHYT.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlBHYT.Location = new global::System.Drawing.Point(0, 117);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new global::System.Drawing.Size(616, 215);
			this.pnlBHYT.TabIndex = 1;
			this.pnlBHYT.TabStop = true;
			this.label13.BackColor = global::System.Drawing.Color.Transparent;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(7, 125);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(104, 26);
			this.label13.TabIndex = 544;
			this.label13.Text = "Mã ĐT sinh sống:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaDTsinhsong._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtMaDTsinhsong._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDTsinhsong._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMaDTsinhsong.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMaDTsinhsong.AutoCompleteList");
			this.txtMaDTsinhsong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaDTsinhsong.CaseSensitive = false;
			this.txtMaDTsinhsong.CompareNoID = true;
			this.txtMaDTsinhsong.DefaultCode = "-1";
			this.txtMaDTsinhsong.DefaultID = "-1";
			this.txtMaDTsinhsong.Drug_ID = null;
			this.txtMaDTsinhsong.ExtraWidth = 0;
			this.txtMaDTsinhsong.FillValueAfterSelect = false;
			this.txtMaDTsinhsong.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDTsinhsong.LOAI_DANHMUC = "MADOITUONGSINHSONG";
			this.txtMaDTsinhsong.Location = new global::System.Drawing.Point(115, 129);
			this.txtMaDTsinhsong.MaxHeight = -1;
			this.txtMaDTsinhsong.MinTypedCharacters = 2;
			this.txtMaDTsinhsong.MyCode = "-1";
			this.txtMaDTsinhsong.MyID = "-1";
			this.txtMaDTsinhsong.Name = "txtMaDTsinhsong";
			this.txtMaDTsinhsong.RaiseEvent = false;
			this.txtMaDTsinhsong.RaiseEventEnter = true;
			this.txtMaDTsinhsong.RaiseEventEnterWhenEmpty = false;
			this.txtMaDTsinhsong.SelectedIndex = -1;
			this.txtMaDTsinhsong.Size = new global::System.Drawing.Size(348, 23);
			this.txtMaDTsinhsong.splitChar = '@';
			this.txtMaDTsinhsong.splitCharIDAndCode = '#';
			this.txtMaDTsinhsong.TabIndex = 543;
			this.txtMaDTsinhsong.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtMaDTsinhsong, "Mã đối tượng sinh sống");
			this.txtMaDTsinhsong.txtMyCode = null;
			this.txtMaDTsinhsong.txtMyCode_Edit = null;
			this.txtMaDTsinhsong.txtMyID = null;
			this.txtMaDTsinhsong.txtMyID_Edit = null;
			this.txtMaDTsinhsong.txtMyName = null;
			this.txtMaDTsinhsong.txtMyName_Edit = null;
			this.txtMaDTsinhsong.txtNext = null;
			this.chkGiayBHYT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.chkGiayBHYT.Location = new global::System.Drawing.Point(480, 97);
			this.chkGiayBHYT.Name = "chkGiayBHYT";
			this.chkGiayBHYT.Size = new global::System.Drawing.Size(133, 29);
			this.chkGiayBHYT.TabIndex = 542;
			this.chkGiayBHYT.TabStop = false;
			this.chkGiayBHYT.Text = "Có giấy BHYT?";
			this.chkGiayBHYT.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkTraiTuyen.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTraiTuyen.Location = new global::System.Drawing.Point(480, 125);
			this.chkTraiTuyen.Name = "chkTraiTuyen";
			this.chkTraiTuyen.Size = new global::System.Drawing.Size(132, 29);
			this.chkTraiTuyen.TabIndex = 13;
			this.chkTraiTuyen.TabStop = false;
			this.chkTraiTuyen.Text = "Trái tuyến?";
			this.chkTraiTuyen.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkChuyenVien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuyenVien.Location = new global::System.Drawing.Point(480, 69);
			this.chkChuyenVien.Name = "chkChuyenVien";
			this.chkChuyenVien.Size = new global::System.Drawing.Size(128, 29);
			this.chkChuyenVien.TabIndex = 14;
			this.chkChuyenVien.TabStop = false;
			this.chkChuyenVien.Text = "Chuyển viện?";
			this.chkChuyenVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label39.BackColor = global::System.Drawing.Color.Transparent;
			this.label39.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label39.ForeColor = global::System.Drawing.Color.Black;
			this.label39.Location = new global::System.Drawing.Point(7, 71);
			this.label39.Name = "label39";
			this.label39.Size = new global::System.Drawing.Size(104, 26);
			this.label39.TabIndex = 432;
			this.label39.Text = "Ngày bắt đầu:";
			this.label39.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDiachi_bhyt._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtDiachi_bhyt._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi_bhyt.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDiachi_bhyt.AutoCompleteList");
			this.txtDiachi_bhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi_bhyt.CaseSensitive = false;
			this.txtDiachi_bhyt.Drug_ID = null;
			this.txtDiachi_bhyt.ExtraWidth = 0;
			this.txtDiachi_bhyt.FillValueAfterSelect = false;
			this.txtDiachi_bhyt.Location = new global::System.Drawing.Point(115, 100);
			this.txtDiachi_bhyt.MaxHeight = 289;
			this.txtDiachi_bhyt.MinTypedCharacters = 2;
			this.txtDiachi_bhyt.Name = "txtDiachi_bhyt";
			this.txtDiachi_bhyt.RaiseEvent = false;
			this.txtDiachi_bhyt.SelectedIndex = -1;
			this.txtDiachi_bhyt.Size = new global::System.Drawing.Size(348, 23);
			this.txtDiachi_bhyt.splitChar = '\0';
			this.txtDiachi_bhyt.splitCharIDAndCode = '\0';
			this.txtDiachi_bhyt.TabIndex = 12;
			this.txtDiachi_bhyt.txtMyCode = null;
			this.txtDiachi_bhyt.txtMyCode_Edit = null;
			this.txtDiachi_bhyt.txtMyID = null;
			this.txtDiachi_bhyt.txtMyID_Edit = null;
			this.txtDiachi_bhyt.txtMyName = null;
			this.txtDiachi_bhyt.txtMyName_Edit = null;
			this.txtDiachi_bhyt.txtNext = null;
			this.dtInsToDate.CustomFormat = "dd/MM/yyyy";
			this.dtInsToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInsToDate.DropDownCalendar.Name = "";
			this.dtInsToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInsToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInsToDate.Location = new global::System.Drawing.Point(338, 72);
			this.dtInsToDate.Name = "dtInsToDate";
			this.dtInsToDate.ShowUpDown = true;
			this.dtInsToDate.Size = new global::System.Drawing.Size(125, 23);
			this.dtInsToDate.TabIndex = 11;
			this.dtInsToDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtInsToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label40.BackColor = global::System.Drawing.SystemColors.Control;
			this.label40.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label40.ForeColor = global::System.Drawing.Color.Black;
			this.label40.Location = new global::System.Drawing.Point(246, 71);
			this.label40.Name = "label40";
			this.label40.Size = new global::System.Drawing.Size(91, 26);
			this.label40.TabIndex = 433;
			this.label40.Text = "Ngày kết thúc:";
			this.label40.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMatheBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMatheBHYT.ForeColor = global::System.Drawing.Color.Black;
			this.lblMatheBHYT.Location = new global::System.Drawing.Point(7, 38);
			this.lblMatheBHYT.Name = "lblMatheBHYT";
			this.lblMatheBHYT.Size = new global::System.Drawing.Size(104, 26);
			this.lblMatheBHYT.TabIndex = 421;
			this.lblMatheBHYT.Text = "Mã thẻ BHYT:";
			this.lblMatheBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInsFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtInsFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInsFromDate.DropDownCalendar.Name = "";
			this.dtInsFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtInsFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtInsFromDate.Location = new global::System.Drawing.Point(115, 72);
			this.dtInsFromDate.Name = "dtInsFromDate";
			this.dtInsFromDate.ShowUpDown = true;
			this.dtInsFromDate.Size = new global::System.Drawing.Size(125, 23);
			this.dtInsFromDate.TabIndex = 10;
			this.dtInsFromDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtInsFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(8, 157);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(104, 22);
			this.label20.TabIndex = 438;
			this.label20.Text = "Nơi cấp thẻ :";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lnkThem.AutoSize = true;
			this.lnkThem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkThem.Location = new global::System.Drawing.Point(122, 189);
			this.lnkThem.Name = "lnkThem";
			this.lnkThem.Size = new global::System.Drawing.Size(130, 15);
			this.lnkThem.TabIndex = 15;
			this.lnkThem.TabStop = true;
			this.lnkThem.Text = "Thêm mới nơi KCBBĐ";
			this.lnkThem.Visible = false;
			this.lblClinicName.Location = new global::System.Drawing.Point(111, 185);
			this.lblClinicName.Name = "lblClinicName";
			this.lblClinicName.Size = new global::System.Drawing.Size(485, 22);
			this.lblClinicName.TabIndex = 439;
			this.lblClinicName.Text = "ClinicName";
			this.lblClinicName.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblClinicName.Visible = false;
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new global::System.Drawing.Point(8, 185);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(104, 22);
			this.label24.TabIndex = 440;
			this.label24.Text = "Nơi ĐKKCBBĐ :";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblNoiCapThe.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNoiCapThe.Location = new global::System.Drawing.Point(111, 157);
			this.lblNoiCapThe.Name = "lblNoiCapThe";
			this.lblNoiCapThe.Size = new global::System.Drawing.Size(495, 22);
			this.lblNoiCapThe.TabIndex = 441;
			this.lblNoiCapThe.Text = "Hà Nội";
			this.lblNoiCapThe.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblNoiCapThe.Visible = false;
			this.lblDiachiBHYT.BackColor = global::System.Drawing.Color.Transparent;
			this.lblDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBHYT.Location = new global::System.Drawing.Point(7, 98);
			this.lblDiachiBHYT.Name = "lblDiachiBHYT";
			this.lblDiachiBHYT.Size = new global::System.Drawing.Size(104, 26);
			this.lblDiachiBHYT.TabIndex = 537;
			this.lblDiachiBHYT.Text = "Địa chỉ BHYT:";
			this.lblDiachiBHYT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.errorProvider1.ContainerControl = this;
			this.txtOldName.BackColor = global::System.Drawing.Color.White;
			this.txtOldName.ButtonFont = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOldName.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOldName.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.txtOldName.Location = new global::System.Drawing.Point(115, 10);
			this.txtOldName.Name = "txtOldName";
			this.txtOldName.ReadOnly = true;
			this.txtOldName.Size = new global::System.Drawing.Size(157, 23);
			this.txtOldName.TabIndex = 551;
			this.txtOldName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOldName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label5.BackColor = global::System.Drawing.Color.Transparent;
			this.label5.Font = new global::System.Drawing.Font("Arial", 14f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(553, 40);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(12, 21);
			this.label5.TabIndex = 616;
			this.label5.Text = "/";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtptramDauthe.BackColor = global::System.Drawing.Color.White;
			this.txtptramDauthe.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtptramDauthe.Location = new global::System.Drawing.Point(566, 38);
			this.txtptramDauthe.Name = "txtptramDauthe";
			this.txtptramDauthe.ReadOnly = true;
			this.txtptramDauthe.Size = new global::System.Drawing.Size(36, 26);
			this.txtptramDauthe.TabIndex = 615;
			this.txtptramDauthe.TabStop = false;
			this.txtptramDauthe.Text = "100";
			this.txtptramDauthe.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtptramDauthe, "Phần trăm theo đầu thẻ");
			this.txtptramDauthe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPtramBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHYT.Location = new global::System.Drawing.Point(515, 38);
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new global::System.Drawing.Size(36, 26);
			this.txtPtramBHYT.TabIndex = 614;
			this.txtPtramBHYT.TabStop = false;
			this.txtPtramBHYT.Text = "100";
			this.txtPtramBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.toolTip1.SetToolTip(this.txtPtramBHYT, "Phần trăm hưởng của bệnh nhân");
			this.txtPtramBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label14.BackColor = global::System.Drawing.Color.Transparent;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(459, 40);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(54, 21);
			this.label14.TabIndex = 613;
			this.label14.Text = "Hưởng:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNoiDKKCBBD.BackColor = global::System.Drawing.Color.White;
			this.txtNoiDKKCBBD.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNoiDKKCBBD.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiDKKCBBD.Location = new global::System.Drawing.Point(402, 38);
			this.txtNoiDKKCBBD.Name = "txtNoiDKKCBBD";
			this.txtNoiDKKCBBD.Size = new global::System.Drawing.Size(61, 26);
			this.txtNoiDKKCBBD.TabIndex = 624;
			this.txtNoiDKKCBBD.Text = "010";
			this.txtNoiDKKCBBD.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNoiDKKCBBD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNoiDongtrusoKCBBD.BackColor = global::System.Drawing.Color.White;
			this.txtNoiDongtrusoKCBBD.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNoiDongtrusoKCBBD.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiDongtrusoKCBBD.Location = new global::System.Drawing.Point(373, 38);
			this.txtNoiDongtrusoKCBBD.Name = "txtNoiDongtrusoKCBBD";
			this.txtNoiDongtrusoKCBBD.Size = new global::System.Drawing.Size(28, 26);
			this.txtNoiDongtrusoKCBBD.TabIndex = 623;
			this.txtNoiDongtrusoKCBBD.Text = "01";
			this.txtNoiDongtrusoKCBBD.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNoiDongtrusoKCBBD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtOthu6.BackColor = global::System.Drawing.Color.White;
			this.txtOthu6.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtOthu6.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOthu6.Location = new global::System.Drawing.Point(310, 38);
			this.txtOthu6.Name = "txtOthu6";
			this.txtOthu6.Size = new global::System.Drawing.Size(62, 26);
			this.txtOthu6.TabIndex = 622;
			this.txtOthu6.Text = "15262";
			this.txtOthu6.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOthu6.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtOthu5.BackColor = global::System.Drawing.Color.White;
			this.txtOthu5.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtOthu5.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOthu5.Location = new global::System.Drawing.Point(270, 38);
			this.txtOthu5.Name = "txtOthu5";
			this.txtOthu5.Size = new global::System.Drawing.Size(38, 26);
			this.txtOthu5.TabIndex = 621;
			this.txtOthu5.Text = "67";
			this.txtOthu5.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOthu5.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtOthu4.BackColor = global::System.Drawing.Color.White;
			this.txtOthu4.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtOthu4.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOthu4.Location = new global::System.Drawing.Point(231, 38);
			this.txtOthu4.Name = "txtOthu4";
			this.txtOthu4.Size = new global::System.Drawing.Size(38, 26);
			this.txtOthu4.TabIndex = 620;
			this.txtOthu4.Text = "987";
			this.txtOthu4.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtOthu4.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNoiphattheBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtNoiphattheBHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNoiphattheBHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoiphattheBHYT.Location = new global::System.Drawing.Point(201, 38);
			this.txtNoiphattheBHYT.Name = "txtNoiphattheBHYT";
			this.txtNoiphattheBHYT.Size = new global::System.Drawing.Size(28, 26);
			this.txtNoiphattheBHYT.TabIndex = 619;
			this.txtNoiphattheBHYT.Text = "01";
			this.txtNoiphattheBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNoiphattheBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaQuyenloi_BHYT.BackColor = global::System.Drawing.Color.White;
			this.txtMaQuyenloi_BHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaQuyenloi_BHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQuyenloi_BHYT.Location = new global::System.Drawing.Point(175, 38);
			this.txtMaQuyenloi_BHYT.Name = "txtMaQuyenloi_BHYT";
			this.txtMaQuyenloi_BHYT.Size = new global::System.Drawing.Size(24, 26);
			this.txtMaQuyenloi_BHYT.TabIndex = 618;
			this.txtMaQuyenloi_BHYT.Text = "4";
			this.txtMaQuyenloi_BHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaQuyenloi_BHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaDtuong_BHYT.BackColor = global::System.Drawing.Color.White;
			this.txtMaDtuong_BHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaDtuong_BHYT.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT.Location = new global::System.Drawing.Point(115, 38);
			this.txtMaDtuong_BHYT.Name = "txtMaDtuong_BHYT";
			this.txtMaDtuong_BHYT.Size = new global::System.Drawing.Size(58, 26);
			this.txtMaDtuong_BHYT.TabIndex = 617;
			this.txtMaDtuong_BHYT.Text = "GD";
			this.txtMaDtuong_BHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaDtuong_BHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.LeftPanelCommands.AddRange(new global::Janus.Windows.Ribbon.CommandBase[]
			{
				this.labelCommand1,
				this.labelCommand2,
				this.separatorCommand1
			});
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 379);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.Empty;
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(616, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 3;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.labelCommand1.Key = "labelCommand1";
			this.labelCommand1.Name = "labelCommand1";
			this.labelCommand1.Text = "Ctrl+S: Lưu lại";
			this.labelCommand2.Key = "labelCommand2";
			this.labelCommand2.Name = "labelCommand2";
			this.labelCommand2.Text = "Esc:Thoát";
			this.txtTEN_BN.BackColor = global::System.Drawing.Color.White;
			this.txtTEN_BN.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTEN_BN.Location = new global::System.Drawing.Point(115, 6);
			this.txtTEN_BN.Name = "txtTEN_BN";
			this.txtTEN_BN.ReadOnly = true;
			this.txtTEN_BN.Size = new global::System.Drawing.Size(257, 26);
			this.txtTEN_BN.TabIndex = 625;
			this.txtTEN_BN.Text = "Nguyễn Thị Phương Mai";
			this.txtTEN_BN.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtTEN_BN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNamSinh.BackColor = global::System.Drawing.Color.White;
			this.txtNamSinh.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtNamSinh.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNamSinh.Location = new global::System.Drawing.Point(419, 6);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(44, 26);
			this.txtNamSinh.TabIndex = 626;
			this.txtNamSinh.Text = "1990";
			this.txtNamSinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNamSinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtGioiTinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioiTinh.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGioiTinh.Location = new global::System.Drawing.Point(373, 6);
			this.txtGioiTinh.Name = "txtGioiTinh";
			this.txtGioiTinh.ReadOnly = true;
			this.txtGioiTinh.Size = new global::System.Drawing.Size(45, 26);
			this.txtGioiTinh.TabIndex = 627;
			this.txtGioiTinh.Text = "Nam";
			this.txtGioiTinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtGioiTinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(7, 6);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 26);
			this.label4.TabIndex = 628;
			this.label4.Text = "Họ và tên:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.separatorCommand1.Key = "separatorCommand1";
			this.separatorCommand1.Name = "separatorCommand1";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(616, 402);
			base.Controls.Add(this.ribbonStatusBar1);
			base.Controls.Add(this.pnlBHYT);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_chuyendoituongkcb";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển đối tượng khám chữa bệnh";
			this.panel1.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.pnlBHYT.ResumeLayout(false);
			this.pnlBHYT.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040026B2 RID: 9906
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040026B3 RID: 9907
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040026B4 RID: 9908
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040026B5 RID: 9909
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040026B6 RID: 9910
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x040026B7 RID: 9911
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040026B8 RID: 9912
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040026B9 RID: 9913
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040026BA RID: 9914
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040026BB RID: 9915
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040026BC RID: 9916
		private global::System.Windows.Forms.Panel pnlBHYT;

		// Token: 0x040026BD RID: 9917
		private global::System.Windows.Forms.Label label39;

		// Token: 0x040026BE RID: 9918
		private global::System.Windows.Forms.Label lblMatheBHYT;

		// Token: 0x040026BF RID: 9919
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040026C0 RID: 9920
		private global::System.Windows.Forms.Label label24;

		// Token: 0x040026C1 RID: 9921
		private global::System.Windows.Forms.Label lblDiachiBHYT;

		// Token: 0x040026C2 RID: 9922
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040026C3 RID: 9923
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040026C4 RID: 9924
		public global::Janus.Windows.EditControls.UICheckBox chkTraiTuyen;

		// Token: 0x040026C5 RID: 9925
		public global::Janus.Windows.EditControls.UICheckBox chkChuyenVien;

		// Token: 0x040026C6 RID: 9926
		public global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtDiachi_bhyt;

		// Token: 0x040026C7 RID: 9927
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtInsToDate;

		// Token: 0x040026C8 RID: 9928
		public global::System.Windows.Forms.Label label40;

		// Token: 0x040026C9 RID: 9929
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtInsFromDate;

		// Token: 0x040026CA RID: 9930
		public global::System.Windows.Forms.LinkLabel lnkThem;

		// Token: 0x040026CB RID: 9931
		public global::System.Windows.Forms.Label lblClinicName;

		// Token: 0x040026CC RID: 9932
		public global::System.Windows.Forms.Label lblNoiCapThe;

		// Token: 0x040026CD RID: 9933
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x040026CE RID: 9934
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040026CF RID: 9935
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtMaDTsinhsong;

		// Token: 0x040026D0 RID: 9936
		private global::Janus.Windows.EditControls.UICheckBox chkGiayBHYT;

		// Token: 0x040026D1 RID: 9937
		public global::Janus.Windows.GridEX.EditControls.EditBox txtOldName;

		// Token: 0x040026D2 RID: 9938
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040026D3 RID: 9939
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtptramDauthe;

		// Token: 0x040026D4 RID: 9940
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPtramBHYT;

		// Token: 0x040026D5 RID: 9941
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040026D6 RID: 9942
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiDKKCBBD;

		// Token: 0x040026D7 RID: 9943
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiDongtrusoKCBBD;

		// Token: 0x040026D8 RID: 9944
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtOthu6;

		// Token: 0x040026D9 RID: 9945
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtOthu5;

		// Token: 0x040026DA RID: 9946
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtOthu4;

		// Token: 0x040026DB RID: 9947
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNoiphattheBHYT;

		// Token: 0x040026DC RID: 9948
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaQuyenloi_BHYT;

		// Token: 0x040026DD RID: 9949
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaDtuong_BHYT;

		// Token: 0x040026DE RID: 9950
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x040026DF RID: 9951
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand1;

		// Token: 0x040026E0 RID: 9952
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand2;

		// Token: 0x040026E1 RID: 9953
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTEN_BN;

		// Token: 0x040026E2 RID: 9954
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNamSinh;

		// Token: 0x040026E3 RID: 9955
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtGioiTinh;

		// Token: 0x040026E4 RID: 9956
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040026E5 RID: 9957
		private global::Janus.Windows.Ribbon.SeparatorCommand separatorCommand1;
	}
}
