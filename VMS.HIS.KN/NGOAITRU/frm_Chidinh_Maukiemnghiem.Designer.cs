namespace VMS.HIS.KN.NGOAITRU
{
	// Token: 0x02000008 RID: 8
	public partial class frm_Chidinh_Maukiemnghiem : global::System.Windows.Forms.Form
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x0000EB54 File Offset: 0x0000CD54
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000EB8C File Offset: 0x0000CD8C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout grdServiceDetail_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KN.NGOAITRU.frm_Chidinh_Maukiemnghiem));
			global::Janus.Windows.GridEX.GridEXLayout grdChitietDichvu_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout grdAssignDetail_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlLeft = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdServiceDetail = new global::Janus.Windows.GridEX.GridEX();
			this.pnlQuickSearch = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.txtChitieuphantich = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkUutien = new global::System.Windows.Forms.CheckBox();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtThetichKhoiluong = new global::MaskedTextBox.MaskedTextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.dtpNgaytraKQ = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtMahoamau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtTinhtrangmau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtMaukiemnghiem = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.rad_TuTuc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.cmdNhom_CLS = new global::System.Windows.Forms.Button();
			this.label13 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.radTheoDoiTuong = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label12 = new global::System.Windows.Forms.Label();
			this.radTrongGoi = new global::Janus.Windows.EditControls.UIRadioButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label6 = new global::System.Windows.Forms.Label();
			this.dtRegDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtAssignCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtAssign_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieuCLS = new global::Janus.Windows.EditControls.UIButton();
			this.chkSaveAndPrint = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.janusSuperTip1 = new global::Janus.Windows.Common.JanusSuperTip(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdChitietDichvu = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdAssignDetail = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pnlLeft).BeginInit();
			this.pnlLeft.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pnlQuickSearch).BeginInit();
			this.pnlQuickSearch.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitietDichvu).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 709);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uiStatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel.Key = "";
			uiStatusBarPanel.ProgressBarValue = 0;
			uiStatusBarPanel.Text = "Ctrl+S: Ghi";
			uiStatusBarPanel.Width = 74;
			uiStatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel2.Key = "";
			uiStatusBarPanel2.ProgressBarValue = 0;
			uiStatusBarPanel2.Text = "Ctrl+D: Xóa";
			uiStatusBarPanel2.Width = 77;
			uiStatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel3.Key = "";
			uiStatusBarPanel3.ProgressBarValue = 0;
			uiStatusBarPanel3.Text = "F4: in phiếu";
			uiStatusBarPanel3.Width = 79;
			uiStatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel4.Key = "";
			uiStatusBarPanel4.ProgressBarValue = 0;
			uiStatusBarPanel4.Text = "F2: Lọc nhanh";
			uiStatusBarPanel4.Width = 93;
			uiStatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel5.Key = "";
			uiStatusBarPanel5.ProgressBarValue = 0;
			uiStatusBarPanel5.Text = "Esc:Thoát ";
			uiStatusBarPanel5.Width = 73;
			uiStatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel6.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uiStatusBarPanel6.Key = "lblStatus";
			uiStatusBarPanel6.ProgressBarValue = 0;
			uiStatusBarPanel6.Text = "Msg";
			uiStatusBarPanel6.Width = 39;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uiStatusBarPanel,
				uiStatusBarPanel2,
				uiStatusBarPanel3,
				uiStatusBarPanel4,
				uiStatusBarPanel5,
				uiStatusBarPanel6
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1014, 27);
			this.uiStatusBar1.TabIndex = 5;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelete
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(224, 26);
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(223, 22);
			this.mnuDelete.Text = "Xóa chỉ định CLS đang chọn";
			this.pnlLeft.Controls.Add(this.grdServiceDetail);
			this.pnlLeft.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pnlLeft.Location = new global::System.Drawing.Point(0, 137);
			this.pnlLeft.Name = "pnlLeft";
			this.pnlLeft.Size = new global::System.Drawing.Size(0, 517);
			this.pnlLeft.TabIndex = 2;
			this.pnlLeft.Text = "Danh sách dịch vụ kiểm nghiệm có trong hệ thống";
			this.grdServiceDetail.BackColor = global::System.Drawing.Color.Silver;
			this.grdServiceDetail.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			grdServiceDetail_DesignTimeLayout.LayoutString = resources.GetString("grdServiceDetail_DesignTimeLayout.LayoutString");
			this.grdServiceDetail.DesignTimeLayout = grdServiceDetail_DesignTimeLayout;
			this.grdServiceDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdServiceDetail.DynamicFiltering = true;
			this.grdServiceDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdServiceDetail.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.LightCyan;
			this.grdServiceDetail.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdServiceDetail.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdServiceDetail.GroupByBoxVisible = false;
			this.grdServiceDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdServiceDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdServiceDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdServiceDetail.Location = new global::System.Drawing.Point(3, 17);
			this.grdServiceDetail.Name = "grdServiceDetail";
			this.grdServiceDetail.RecordNavigator = true;
			this.grdServiceDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdServiceDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdServiceDetail.Size = new global::System.Drawing.Size(0, 497);
			this.grdServiceDetail.TabIndex = 7;
			this.grdServiceDetail.TableSpacing = 0;
			this.grdServiceDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdServiceDetail.UseGroupRowSelector = true;
			this.grdServiceDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlQuickSearch.Controls.Add(this.cmdCauHinh);
			this.pnlQuickSearch.Controls.Add(this.txtChitieuphantich);
			this.pnlQuickSearch.Controls.Add(this.chkUutien);
			this.pnlQuickSearch.Controls.Add(this.cmdAddDetail);
			this.pnlQuickSearch.Controls.Add(this.label11);
			this.pnlQuickSearch.Controls.Add(this.txtThetichKhoiluong);
			this.pnlQuickSearch.Controls.Add(this.label10);
			this.pnlQuickSearch.Controls.Add(this.dtpNgaytraKQ);
			this.pnlQuickSearch.Controls.Add(this.txtMahoamau);
			this.pnlQuickSearch.Controls.Add(this.label7);
			this.pnlQuickSearch.Controls.Add(this.label4);
			this.pnlQuickSearch.Controls.Add(this.txtTinhtrangmau);
			this.pnlQuickSearch.Controls.Add(this.txtMaukiemnghiem);
			this.pnlQuickSearch.Controls.Add(this.label8);
			this.pnlQuickSearch.Controls.Add(this.label9);
			this.pnlQuickSearch.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlQuickSearch.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.pnlQuickSearch.Location = new global::System.Drawing.Point(0, 54);
			this.pnlQuickSearch.Name = "pnlQuickSearch";
			this.pnlQuickSearch.Size = new global::System.Drawing.Size(1014, 83);
			this.pnlQuickSearch.TabIndex = 1;
			this.pnlQuickSearch.Text = "Chi tiết chỉ định mẫu kiểm nghiệm";
			this.pnlQuickSearch.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)resources.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(976, 53);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(35, 30);
			this.cmdCauHinh.TabIndex = 8;
			this.cmdCauHinh.TabStop = false;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtChitieuphantich._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtChitieuphantich._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChitieuphantich._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtChitieuphantich.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtChitieuphantich.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtChitieuphantich.AutoCompleteList");
			this.txtChitieuphantich.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtChitieuphantich.CaseSensitive = false;
			this.txtChitieuphantich.CompareNoID = true;
			this.txtChitieuphantich.DefaultCode = "-1";
			this.txtChitieuphantich.DefaultID = "-1";
			this.txtChitieuphantich.Drug_ID = null;
			this.txtChitieuphantich.ExtraWidth = 0;
			this.txtChitieuphantich.FillValueAfterSelect = false;
			this.txtChitieuphantich.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChitieuphantich.Location = new global::System.Drawing.Point(980, 76);
			this.txtChitieuphantich.MaxHeight = 10;
			this.txtChitieuphantich.MinTypedCharacters = 2;
			this.txtChitieuphantich.MyCode = "-1";
			this.txtChitieuphantich.MyID = "-1";
			this.txtChitieuphantich.MyText = "";
			this.txtChitieuphantich.Name = "txtChitieuphantich";
			this.txtChitieuphantich.RaiseEvent = true;
			this.txtChitieuphantich.RaiseEventEnter = true;
			this.txtChitieuphantich.RaiseEventEnterWhenEmpty = true;
			this.txtChitieuphantich.SelectedIndex = -1;
			this.txtChitieuphantich.Size = new global::System.Drawing.Size(10, 21);
			this.txtChitieuphantich.splitChar = '@';
			this.txtChitieuphantich.splitCharIDAndCode = '#';
			this.txtChitieuphantich.TabIndex = 1;
			this.txtChitieuphantich.TakeCode = false;
			this.txtChitieuphantich.txtMyCode = null;
			this.txtChitieuphantich.txtMyCode_Edit = null;
			this.txtChitieuphantich.txtMyID = null;
			this.txtChitieuphantich.txtMyID_Edit = null;
			this.txtChitieuphantich.txtMyName = null;
			this.txtChitieuphantich.txtMyName_Edit = null;
			this.txtChitieuphantich.txtNext = null;
			this.txtChitieuphantich.Visible = false;
			this.chkUutien.AutoSize = true;
			this.chkUutien.Location = new global::System.Drawing.Point(533, 53);
			this.chkUutien.Name = "chkUutien";
			this.chkUutien.Size = new global::System.Drawing.Size(73, 19);
			this.chkUutien.TabIndex = 10;
			this.chkUutien.Text = "Ưu tiên?";
			this.chkUutien.UseVisualStyleBackColor = true;
			this.cmdAddDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDetail.Image = (global::System.Drawing.Image)resources.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(612, 48);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(105, 25);
			this.cmdAddDetail.TabIndex = 5;
			this.cmdAddDetail.Text = "Chấp nhận";
			this.toolTip1.SetToolTip(this.cmdAddDetail, "Nhấn vào đây để thêm thuốc đang chọn vào chi tiết đơn thuốc(Ctrl+A)");
			this.cmdAddDetail.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdAddDetail.Click += new global::System.EventHandler(this.cmdAddDetail_Click);
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(977, 78);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(10, 26);
			this.label11.TabIndex = 605;
			this.label11.Text = "Chỉ tiêu phân tích";
			this.label11.Visible = false;
			this.txtThetichKhoiluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThetichKhoiluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThetichKhoiluong.Location = new global::System.Drawing.Point(134, 51);
			this.txtThetichKhoiluong.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtThetichKhoiluong.Name = "txtThetichKhoiluong";
			this.txtThetichKhoiluong.Size = new global::System.Drawing.Size(77, 21);
			this.txtThetichKhoiluong.TabIndex = 2;
			this.txtThetichKhoiluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label10.Location = new global::System.Drawing.Point(7, 53);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(121, 17);
			this.label10.TabIndex = 603;
			this.label10.Text = "Thể tích/KL mẫu";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaytraKQ.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaytraKQ.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaytraKQ.DropDownCalendar.Name = "";
			this.dtpNgaytraKQ.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaytraKQ.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytraKQ.Location = new global::System.Drawing.Point(612, 18);
			this.dtpNgaytraKQ.Name = "dtpNgaytraKQ";
			this.dtpNgaytraKQ.ShowUpDown = true;
			this.dtpNgaytraKQ.Size = new global::System.Drawing.Size(102, 21);
			this.dtpNgaytraKQ.TabIndex = 9;
			this.dtpNgaytraKQ.Value = new global::System.DateTime(2014, 5, 11, 0, 0, 0, 0);
			this.dtpNgaytraKQ.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtMahoamau.Enabled = false;
			this.txtMahoamau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMahoamau.Location = new global::System.Drawing.Point(798, 18);
			this.txtMahoamau.Name = "txtMahoamau";
			this.txtMahoamau.Size = new global::System.Drawing.Size(200, 21);
			this.txtMahoamau.TabIndex = 3;
			this.txtMahoamau.TabStop = false;
			this.txtMahoamau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label7.Location = new global::System.Drawing.Point(210, 51);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(103, 21);
			this.label7.TabIndex = 601;
			this.label7.Text = "Tình trạng mẫu";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label4.Location = new global::System.Drawing.Point(9, 22);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(119, 17);
			this.label4.TabIndex = 599;
			this.label4.Text = "Tên mẫu";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTinhtrangmau._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtTinhtrangmau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhtrangmau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTinhtrangmau.AddValues = true;
			this.txtTinhtrangmau.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtTinhtrangmau.AutoCompleteList");
			this.txtTinhtrangmau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhtrangmau.CaseSensitive = false;
			this.txtTinhtrangmau.CompareNoID = true;
			this.txtTinhtrangmau.DefaultCode = "-1";
			this.txtTinhtrangmau.DefaultID = "-1";
			this.txtTinhtrangmau.Drug_ID = null;
			this.txtTinhtrangmau.ExtraWidth = 0;
			this.txtTinhtrangmau.FillValueAfterSelect = false;
			this.txtTinhtrangmau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhtrangmau.LOAI_DANHMUC = "TINHTRANGMAU";
			this.txtTinhtrangmau.Location = new global::System.Drawing.Point(319, 51);
			this.txtTinhtrangmau.MaxHeight = 200;
			this.txtTinhtrangmau.MinTypedCharacters = 2;
			this.txtTinhtrangmau.MyCode = "-1";
			this.txtTinhtrangmau.MyID = "-1";
			this.txtTinhtrangmau.Name = "txtTinhtrangmau";
			this.txtTinhtrangmau.RaiseEvent = false;
			this.txtTinhtrangmau.RaiseEventEnter = false;
			this.txtTinhtrangmau.RaiseEventEnterWhenEmpty = false;
			this.txtTinhtrangmau.SelectedIndex = -1;
			this.txtTinhtrangmau.Size = new global::System.Drawing.Size(208, 21);
			this.txtTinhtrangmau.splitChar = '@';
			this.txtTinhtrangmau.splitCharIDAndCode = '#';
			this.txtTinhtrangmau.TabIndex = 4;
			this.txtTinhtrangmau.TakeCode = false;
			this.txtTinhtrangmau.txtMyCode = null;
			this.txtTinhtrangmau.txtMyCode_Edit = null;
			this.txtTinhtrangmau.txtMyID = null;
			this.txtTinhtrangmau.txtMyID_Edit = null;
			this.txtTinhtrangmau.txtMyName = null;
			this.txtTinhtrangmau.txtMyName_Edit = null;
			this.txtTinhtrangmau.txtNext = null;
			this.txtMaukiemnghiem._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtMaukiemnghiem._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaukiemnghiem._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMaukiemnghiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMaukiemnghiem.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtMaukiemnghiem.AutoCompleteList");
			this.txtMaukiemnghiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaukiemnghiem.CaseSensitive = false;
			this.txtMaukiemnghiem.CompareNoID = true;
			this.txtMaukiemnghiem.DefaultCode = "-1";
			this.txtMaukiemnghiem.DefaultID = "-1";
			this.txtMaukiemnghiem.Drug_ID = null;
			this.txtMaukiemnghiem.ExtraWidth = 0;
			this.txtMaukiemnghiem.FillValueAfterSelect = false;
			this.txtMaukiemnghiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaukiemnghiem.Location = new global::System.Drawing.Point(134, 19);
			this.txtMaukiemnghiem.MaxHeight = 278;
			this.txtMaukiemnghiem.MinTypedCharacters = 2;
			this.txtMaukiemnghiem.MyCode = "-1";
			this.txtMaukiemnghiem.MyID = "-1";
			this.txtMaukiemnghiem.MyText = "";
			this.txtMaukiemnghiem.Name = "txtMaukiemnghiem";
			this.txtMaukiemnghiem.RaiseEvent = true;
			this.txtMaukiemnghiem.RaiseEventEnter = true;
			this.txtMaukiemnghiem.RaiseEventEnterWhenEmpty = true;
			this.txtMaukiemnghiem.SelectedIndex = -1;
			this.txtMaukiemnghiem.Size = new global::System.Drawing.Size(393, 21);
			this.txtMaukiemnghiem.splitChar = '@';
			this.txtMaukiemnghiem.splitCharIDAndCode = '#';
			this.txtMaukiemnghiem.TabIndex = 0;
			this.txtMaukiemnghiem.TakeCode = false;
			this.txtMaukiemnghiem.txtMyCode = null;
			this.txtMaukiemnghiem.txtMyCode_Edit = null;
			this.txtMaukiemnghiem.txtMyID = null;
			this.txtMaukiemnghiem.txtMyID_Edit = null;
			this.txtMaukiemnghiem.txtMyName = null;
			this.txtMaukiemnghiem.txtMyName_Edit = null;
			this.txtMaukiemnghiem.txtNext = null;
			this.txtMaukiemnghiem.TextChanged += new global::System.EventHandler(this.txtMaukiemnghiem_TextChanged);
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label8.Location = new global::System.Drawing.Point(720, 17);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(75, 18);
			this.label8.TabIndex = 600;
			this.label8.Text = "Mã hóa mẫu";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label9.Location = new global::System.Drawing.Point(525, 19);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(81, 17);
			this.label9.TabIndex = 602;
			this.label9.Text = "Ngày trả KQ:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiGroupBox2.BackColor = global::System.Drawing.SystemColors.Control;
			this.uiGroupBox2.Controls.Add(this.txtBacsi);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.lblMessage);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.panel3);
			this.uiGroupBox2.Controls.Add(this.rad_TuTuc);
			this.uiGroupBox2.Controls.Add(this.cmdNhom_CLS);
			this.uiGroupBox2.Controls.Add(this.label13);
			this.uiGroupBox2.Controls.Add(this.panel2);
			this.uiGroupBox2.Controls.Add(this.radTheoDoiTuong);
			this.uiGroupBox2.Controls.Add(this.label12);
			this.uiGroupBox2.Controls.Add(this.radTrongGoi);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.dtRegDate);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.txtAssignCode);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.txtAssign_ID);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox2.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1014, 54);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Thông tin phiếu kiểm nghiệm";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtBacsi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBacsi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBacsi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBacsi.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtBacsi.AutoCompleteList");
			this.txtBacsi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBacsi.CaseSensitive = false;
			this.txtBacsi.CompareNoID = true;
			this.txtBacsi.DefaultCode = "-1";
			this.txtBacsi.DefaultID = "-1";
			this.txtBacsi.Drug_ID = null;
			this.txtBacsi.ExtraWidth = 0;
			this.txtBacsi.FillValueAfterSelect = false;
			this.txtBacsi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi.Location = new global::System.Drawing.Point(772, 26);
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
			this.txtBacsi.Size = new global::System.Drawing.Size(231, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 3;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label5.Location = new global::System.Drawing.Point(675, 25);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(95, 21);
			this.label5.TabIndex = 509;
			this.label5.Text = "Người chỉ định";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMessage.AutoSize = true;
			this.lblMessage.Location = new global::System.Drawing.Point(847, 110);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(41, 15);
			this.lblMessage.TabIndex = 507;
			this.lblMessage.Text = "label5";
			this.lblMessage.Visible = false;
			this.label1.Location = new global::System.Drawing.Point(874, 59);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(14, 17);
			this.label1.TabIndex = 506;
			this.label1.Text = "&Trong gói";
			this.label1.Visible = false;
			this.panel3.BackColor = global::System.Drawing.Color.Navy;
			this.panel3.Location = new global::System.Drawing.Point(846, 59);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(24, 22);
			this.panel3.TabIndex = 505;
			this.panel3.Visible = false;
			this.rad_TuTuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rad_TuTuc.Location = new global::System.Drawing.Point(870, 78);
			this.rad_TuTuc.Name = "rad_TuTuc";
			this.rad_TuTuc.Size = new global::System.Drawing.Size(20, 27);
			this.rad_TuTuc.TabIndex = 14;
			this.rad_TuTuc.Text = "&Tự túc";
			this.rad_TuTuc.Visible = false;
			this.cmdNhom_CLS.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.cmdNhom_CLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNhom_CLS.Image = (global::System.Drawing.Image)resources.GetObject("cmdNhom_CLS.Image");
			this.cmdNhom_CLS.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdNhom_CLS.Location = new global::System.Drawing.Point(951, 78);
			this.cmdNhom_CLS.Name = "cmdNhom_CLS";
			this.cmdNhom_CLS.Size = new global::System.Drawing.Size(39, 33);
			this.cmdNhom_CLS.TabIndex = 14;
			this.cmdNhom_CLS.Text = "&Nhóm CLS";
			this.cmdNhom_CLS.UseVisualStyleBackColor = false;
			this.cmdNhom_CLS.Visible = false;
			this.label13.Location = new global::System.Drawing.Point(1007, 62);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(12, 17);
			this.label13.TabIndex = 504;
			this.label13.Text = "&Đã thực hiện";
			this.label13.Visible = false;
			this.panel2.BackColor = global::System.Drawing.Color.Red;
			this.panel2.Location = new global::System.Drawing.Point(909, 62);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(24, 22);
			this.panel2.TabIndex = 503;
			this.panel2.Visible = false;
			this.radTheoDoiTuong.Checked = true;
			this.radTheoDoiTuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radTheoDoiTuong.Location = new global::System.Drawing.Point(837, 80);
			this.radTheoDoiTuong.Name = "radTheoDoiTuong";
			this.radTheoDoiTuong.Size = new global::System.Drawing.Size(26, 27);
			this.radTheoDoiTuong.TabIndex = 13;
			this.radTheoDoiTuong.TabStop = true;
			this.radTheoDoiTuong.Text = "&Theo đối tượng";
			this.radTheoDoiTuong.Visible = false;
			this.label12.Location = new global::System.Drawing.Point(913, 62);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(12, 17);
			this.label12.TabIndex = 502;
			this.label12.Text = "&Tự túc";
			this.label12.Visible = false;
			this.radTrongGoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radTrongGoi.Location = new global::System.Drawing.Point(903, 78);
			this.radTrongGoi.Name = "radTrongGoi";
			this.radTrongGoi.Size = new global::System.Drawing.Size(12, 27);
			this.radTrongGoi.TabIndex = 12;
			this.radTrongGoi.Text = "&Trong gói";
			this.radTrongGoi.Visible = false;
			this.panel1.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.panel1.Location = new global::System.Drawing.Point(877, 62);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(24, 22);
			this.panel1.TabIndex = 501;
			this.panel1.Visible = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label6.Location = new global::System.Drawing.Point(436, 28);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(94, 17);
			this.label6.TabIndex = 11;
			this.label6.Text = "Ngày chỉ định";
			this.dtRegDate.CustomFormat = "dd/MM/yyyy";
			this.dtRegDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtRegDate.DropDownCalendar.Name = "";
			this.dtRegDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtRegDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtRegDate.Location = new global::System.Drawing.Point(533, 25);
			this.dtRegDate.Name = "dtRegDate";
			this.dtRegDate.ShowUpDown = true;
			this.dtRegDate.Size = new global::System.Drawing.Size(129, 21);
			this.dtRegDate.TabIndex = 2;
			this.dtRegDate.Value = new global::System.DateTime(2014, 5, 11, 0, 0, 0, 0);
			this.dtRegDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label3.Location = new global::System.Drawing.Point(217, 29);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(57, 15);
			this.label3.TabIndex = 3;
			this.label3.Text = "Mã phiếu";
			this.txtAssignCode.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtAssignCode.Enabled = false;
			this.txtAssignCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtAssignCode.Location = new global::System.Drawing.Point(280, 25);
			this.txtAssignCode.Name = "txtAssignCode";
			this.txtAssignCode.Size = new global::System.Drawing.Size(150, 21);
			this.txtAssignCode.TabIndex = 1;
			this.txtAssignCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label2.Location = new global::System.Drawing.Point(9, 25);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(119, 17);
			this.label2.TabIndex = 1;
			this.label2.Text = "ID phiếu";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtAssign_ID.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtAssign_ID.Enabled = false;
			this.txtAssign_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtAssign_ID.Location = new global::System.Drawing.Point(134, 24);
			this.txtAssign_ID.Name = "txtAssign_ID";
			this.txtAssign_ID.Size = new global::System.Drawing.Size(77, 21);
			this.txtAssign_ID.TabIndex = 0;
			this.txtAssign_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.uiGroupBox1.Controls.Add(this.cmdInPhieuCLS);
			this.uiGroupBox1.Controls.Add(this.chkSaveAndPrint);
			this.uiGroupBox1.Controls.Add(this.cmdDelete);
			this.uiGroupBox1.Controls.Add(this.cmdSave);
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.ForeColor = global::System.Drawing.Color.Black;
			this.uiGroupBox1.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 654);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1014, 55);
			this.uiGroupBox1.TabIndex = 4;
			this.cmdInPhieuCLS.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuCLS.Image = (global::System.Drawing.Image)resources.GetObject("cmdInPhieuCLS.Image");
			this.cmdInPhieuCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuCLS.Location = new global::System.Drawing.Point(596, 16);
			this.cmdInPhieuCLS.Name = "cmdInPhieuCLS";
			this.cmdInPhieuCLS.Size = new global::System.Drawing.Size(100, 30);
			this.cmdInPhieuCLS.TabIndex = 10;
			this.cmdInPhieuCLS.Text = "In (F4)";
			this.cmdInPhieuCLS.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
			this.cmdInPhieuCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkSaveAndPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSaveAndPrint.Location = new global::System.Drawing.Point(12, 16);
			this.chkSaveAndPrint.Name = "chkSaveAndPrint";
			this.chkSaveAndPrint.Size = new global::System.Drawing.Size(154, 27);
			this.chkSaveAndPrint.TabIndex = 13;
			this.chkSaveAndPrint.TabStop = false;
			this.chkSaveAndPrint.Text = "In ngay sau khi lưu?";
			this.toolTip1.SetToolTip(this.chkSaveAndPrint, "Chọn mục này nếu muốn ngay sau khi Thêm mới, tính năng in được kích hoạt để in trước khi thoát khỏi chức năng");
			this.chkSaveAndPrint.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)resources.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(702, 16);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(100, 30);
			this.cmdDelete.TabIndex = 11;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.ToolTipText = "Xóa chi tiết dịch vụ cận lâm sàng đang được đánh dấu chọn";
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)resources.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(805, 16);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(100, 30);
			this.cmdSave.TabIndex = 9;
			this.cmdSave.Text = "Ghi(Ctrl+S)";
			this.cmdSave.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)resources.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(911, 16);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(100, 30);
			this.cmdExit.TabIndex = 12;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.janusSuperTip1.AutoPopDelay = 2000;
			this.janusSuperTip1.ImageList = null;
			this.errorProvider1.BlinkStyle = global::System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
			this.errorProvider1.ContainerControl = this;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.panel4.Controls.Add(this.splitContainer1);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(0, 137);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(1014, 517);
			this.panel4.TabIndex = 6;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer1.Size = new global::System.Drawing.Size(1014, 517);
			this.splitContainer1.SplitterDistance = 504;
			this.splitContainer1.TabIndex = 0;
			this.uiGroupBox4.Controls.Add(this.grdChitietDichvu);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(504, 517);
			this.uiGroupBox4.TabIndex = 5;
			this.uiGroupBox4.Text = "Danh sách chỉ tiêu phân tích";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdChitietDichvu.BackColor = global::System.Drawing.Color.Silver;
			this.grdChitietDichvu.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Tổng:|Của</RecordNavigator></LocalizableData>";
			this.grdChitietDichvu.ContextMenuStrip = this.contextMenuStrip1;
			grdChitietDichvu_DesignTimeLayout.LayoutString = resources.GetString("grdChitietDichvu_DesignTimeLayout.LayoutString");
			this.grdChitietDichvu.DesignTimeLayout = grdChitietDichvu_DesignTimeLayout;
			this.grdChitietDichvu.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitietDichvu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitietDichvu.GroupByBoxVisible = false;
			this.grdChitietDichvu.GroupRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdChitietDichvu.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdChitietDichvu.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitietDichvu.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdChitietDichvu.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitietDichvu.Location = new global::System.Drawing.Point(3, 17);
			this.grdChitietDichvu.Name = "grdChitietDichvu";
			this.grdChitietDichvu.RecordNavigator = true;
			this.grdChitietDichvu.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitietDichvu.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdChitietDichvu.Size = new global::System.Drawing.Size(498, 497);
			this.grdChitietDichvu.TabIndex = 509;
			this.grdChitietDichvu.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitietDichvu.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdChitietDichvu.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitietDichvu.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitietDichvu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox3.Controls.Add(this.grdAssignDetail);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(506, 517);
			this.uiGroupBox3.TabIndex = 4;
			this.uiGroupBox3.Text = "Chi tiết chỉ định mẫu kiểm nghiệm";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdAssignDetail.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Tổng:|Của</RecordNavigator></LocalizableData>";
			this.grdAssignDetail.ContextMenuStrip = this.contextMenuStrip1;
			grdAssignDetail_DesignTimeLayout.LayoutString = resources.GetString("grdAssignDetail_DesignTimeLayout.LayoutString");
			this.grdAssignDetail.DesignTimeLayout = grdAssignDetail_DesignTimeLayout;
			this.grdAssignDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdAssignDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdAssignDetail.GroupByBoxVisible = false;
			this.grdAssignDetail.GroupRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdAssignDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdAssignDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdAssignDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdAssignDetail.Location = new global::System.Drawing.Point(3, 17);
			this.grdAssignDetail.Name = "grdAssignDetail";
			this.grdAssignDetail.RecordNavigator = true;
			this.grdAssignDetail.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdAssignDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdAssignDetail.Size = new global::System.Drawing.Size(500, 497);
			this.grdAssignDetail.TabIndex = 509;
			this.grdAssignDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1014, 736);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.pnlLeft);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.pnlQuickSearch);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "frm_Chidinh_Maukiemnghiem";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng ký dịch vụ Kiểm nghiệm";
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pnlLeft).EndInit();
			this.pnlLeft.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pnlQuickSearch).EndInit();
			this.pnlQuickSearch.ResumeLayout(false);
			this.pnlQuickSearch.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel4.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitietDichvu).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400007A RID: 122
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400007B RID: 123
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x0400007C RID: 124
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400007D RID: 125
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400007E RID: 126
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400007F RID: 127
		private global::Janus.Windows.EditControls.UIGroupBox pnlLeft;

		// Token: 0x04000080 RID: 128
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04000081 RID: 129
		private global::Janus.Windows.EditControls.UIGroupBox pnlQuickSearch;

		// Token: 0x04000082 RID: 130
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000083 RID: 131
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000084 RID: 132
		private global::Janus.Windows.GridEX.EditControls.EditBox txtAssignCode;

		// Token: 0x04000085 RID: 133
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000086 RID: 134
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000087 RID: 135
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtRegDate;

		// Token: 0x04000088 RID: 136
		private global::Janus.Windows.Common.JanusSuperTip janusSuperTip1;

		// Token: 0x04000089 RID: 137
		private global::Janus.Windows.GridEX.GridEX grdServiceDetail;

		// Token: 0x0400008A RID: 138
		public global::Janus.Windows.GridEX.EditControls.EditBox txtAssign_ID;

		// Token: 0x0400008B RID: 139
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x0400008C RID: 140
		private global::System.Windows.Forms.Button cmdNhom_CLS;

		// Token: 0x0400008D RID: 141
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x0400008E RID: 142
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x0400008F RID: 143
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04000090 RID: 144
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuCLS;

		// Token: 0x04000091 RID: 145
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000092 RID: 146
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04000093 RID: 147
		internal global::Janus.Windows.EditControls.UIRadioButton rad_TuTuc;

		// Token: 0x04000094 RID: 148
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000095 RID: 149
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000096 RID: 150
		private global::Janus.Windows.EditControls.UIRadioButton radTheoDoiTuong;

		// Token: 0x04000097 RID: 151
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000098 RID: 152
		private global::Janus.Windows.EditControls.UIRadioButton radTrongGoi;

		// Token: 0x04000099 RID: 153
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400009A RID: 154
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x0400009B RID: 155
		private global::Janus.Windows.EditControls.UICheckBox chkSaveAndPrint;

		// Token: 0x0400009C RID: 156
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400009D RID: 157
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x0400009E RID: 158
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;

		// Token: 0x0400009F RID: 159
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040000A0 RID: 160
		private global::MaskedTextBox.MaskedTextBox txtThetichKhoiluong;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040000A2 RID: 162
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaytraKQ;

		// Token: 0x040000A3 RID: 163
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMahoamau;

		// Token: 0x040000A4 RID: 164
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x040000A5 RID: 165
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040000A6 RID: 166
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTinhtrangmau;

		// Token: 0x040000A7 RID: 167
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtMaukiemnghiem;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040000A9 RID: 169
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040000AA RID: 170
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.CheckBox chkUutien;

		// Token: 0x040000AC RID: 172
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtChitieuphantich;

		// Token: 0x040000AD RID: 173
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040000AE RID: 174
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040000AF RID: 175
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x040000B0 RID: 176
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x040000B1 RID: 177
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040000B2 RID: 178
		private global::Janus.Windows.GridEX.GridEX grdChitietDichvu;
	}
}
