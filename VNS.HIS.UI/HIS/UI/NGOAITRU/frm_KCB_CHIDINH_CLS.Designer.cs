namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F2 RID: 242
	public partial class frm_KCB_CHIDINH_CLS : global::System.Windows.Forms.Form
	{
		// Token: 0x060017A3 RID: 6051 RVA: 0x002E4018 File Offset: 0x002E2218
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x002E4050 File Offset: 0x002E2250
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_KCB_CHIDINH_CLS));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuTuTuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.janusSuperTip1 = new global::Janus.Windows.Common.JanusSuperTip(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtChanDoan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.grpPhieuChiDinh = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtAssignCode = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtAssign_ID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.dtRegDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label6 = new global::System.Windows.Forms.Label();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.pnlQuickSearch = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtidkham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtidchandoan = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.cmdluuchandoan = new global::Janus.Windows.EditControls.UIButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboDichVu = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtFilterName = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtNhomDichvuCLS = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cmdTaonhom = new global::Janus.Windows.EditControls.UIButton();
			this.chkChiDinhNhanh = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdServiceDetail = new global::Janus.Windows.GridEX.GridEX();
			this.splitContainer4 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdAssignDetail = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox5 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkSaveAndPrint = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInPhieuCLS = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cboServicePrint = new global::System.Windows.Forms.ComboBox();
			this.chkIntach = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtpNgayhentraKQ = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblngayhentraKQ = new global::System.Windows.Forms.Label();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpPhieuChiDinh).BeginInit();
			this.grpPhieuChiDinh.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pnlQuickSearch).BeginInit();
			this.pnlQuickSearch.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).BeginInit();
			this.splitContainer4.Panel1.SuspendLayout();
			this.splitContainer4.Panel2.SuspendLayout();
			this.splitContainer4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).BeginInit();
			this.uiGroupBox5.SuspendLayout();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 665);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+S: Ghi";
			uistatusBarPanel.Width = 74;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+D: Xóa";
			uistatusBarPanel2.Width = 77;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "F4: in phiếu";
			uistatusBarPanel3.Width = 79;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F2: Lọc nhanh";
			uistatusBarPanel4.Width = 93;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc:Thoát ";
			uistatusBarPanel5.Width = 73;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel6.Key = "lblStatus";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "Msg";
			uistatusBarPanel6.Width = 39;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1014, 27);
			this.uiStatusBar1.TabIndex = 5;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripMenuItem1,
				this.mnuDelete,
				this.toolStripMenuItem2,
				this.mnuTuTuc,
				this.toolStripMenuItem3
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(255, 66);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(251, 6);
			this.mnuDelete.Font = new global::System.Drawing.Font("Arial", 10f);
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(254, 22);
			this.mnuDelete.Text = "Xóa chỉ định CLS đang chọn";
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new global::System.Drawing.Size(251, 6);
			this.mnuTuTuc.Font = new global::System.Drawing.Font("Arial", 10f);
			this.mnuTuTuc.Name = "mnuTuTuc";
			this.mnuTuTuc.Size = new global::System.Drawing.Size(254, 22);
			this.mnuTuTuc.Text = "Chuyển sang tự túc";
			this.mnuTuTuc.Click += new global::System.EventHandler(this.mnuTuTuc_Click);
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new global::System.Drawing.Size(251, 6);
			this.janusSuperTip1.AutoPopDelay = 2000;
			this.janusSuperTip1.ImageList = null;
			this.errorProvider1.BlinkStyle = global::System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
			this.errorProvider1.ContainerControl = this;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.txtChanDoan._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtChanDoan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtChanDoan.AddValues = true;
			this.txtChanDoan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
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
			this.txtChanDoan.Location = new global::System.Drawing.Point(694, 17);
			this.txtChanDoan.MaxHeight = 100;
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
			this.txtChanDoan.TabIndex = 530;
			this.txtChanDoan.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtChanDoan, "Nhấn vào đây để xem và bổ sung thêm danh mục chẩn đoán");
			this.txtChanDoan.txtMyCode = null;
			this.txtChanDoan.txtMyCode_Edit = null;
			this.txtChanDoan.txtMyID = null;
			this.txtChanDoan.txtMyID_Edit = null;
			this.txtChanDoan.txtMyName = null;
			this.txtChanDoan.txtMyName_Edit = null;
			this.txtChanDoan.txtNext = null;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.grpPhieuChiDinh);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(1014, 665);
			this.splitContainer1.SplitterDistance = 44;
			this.splitContainer1.TabIndex = 6;
			this.splitContainer1.TabStop = false;
			this.grpPhieuChiDinh.Controls.Add(this.txtAssignCode);
			this.grpPhieuChiDinh.Controls.Add(this.txtAssign_ID);
			this.grpPhieuChiDinh.Controls.Add(this.label2);
			this.grpPhieuChiDinh.Controls.Add(this.txtBacsi);
			this.grpPhieuChiDinh.Controls.Add(this.label3);
			this.grpPhieuChiDinh.Controls.Add(this.label5);
			this.grpPhieuChiDinh.Controls.Add(this.dtRegDate);
			this.grpPhieuChiDinh.Controls.Add(this.label6);
			this.grpPhieuChiDinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpPhieuChiDinh.Location = new global::System.Drawing.Point(0, 0);
			this.grpPhieuChiDinh.Name = "grpPhieuChiDinh";
			this.grpPhieuChiDinh.Size = new global::System.Drawing.Size(1014, 44);
			this.grpPhieuChiDinh.TabIndex = 0;
			this.grpPhieuChiDinh.Text = "Thông tin chỉ định";
			this.grpPhieuChiDinh.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtAssignCode.Location = new global::System.Drawing.Point(263, 16);
			this.txtAssignCode.MaxLength = 10;
			this.txtAssignCode.Name = "txtAssignCode";
			this.txtAssignCode.ReadOnly = true;
			this.txtAssignCode.Size = new global::System.Drawing.Size(113, 21);
			this.txtAssignCode.TabIndex = 528;
			this.txtAssignCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtAssignCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtAssign_ID.Location = new global::System.Drawing.Point(114, 17);
			this.txtAssign_ID.MaxLength = 100;
			this.txtAssign_ID.Name = "txtAssign_ID";
			this.txtAssign_ID.ReadOnly = true;
			this.txtAssign_ID.Size = new global::System.Drawing.Size(77, 21);
			this.txtAssign_ID.TabIndex = 527;
			this.txtAssign_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtAssign_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label2.Location = new global::System.Drawing.Point(47, 19);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(66, 17);
			this.label2.TabIndex = 512;
			this.label2.Text = "ID phiếu:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtBacsi.Location = new global::System.Drawing.Point(694, 16);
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
			this.txtBacsi.Size = new global::System.Drawing.Size(308, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 514;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label3.Location = new global::System.Drawing.Point(200, 19);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(61, 15);
			this.label3.TabIndex = 515;
			this.label3.Text = "Mã phiếu:";
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label5.Location = new global::System.Drawing.Point(617, 16);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(78, 21);
			this.label5.TabIndex = 517;
			this.label5.Text = "Bs chỉ định :";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtRegDate.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtRegDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtRegDate.DropDownCalendar.Name = "";
			this.dtRegDate.DropDownCalendar.Visible = false;
			this.dtRegDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtRegDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtRegDate.Location = new global::System.Drawing.Point(468, 16);
			this.dtRegDate.Name = "dtRegDate";
			this.dtRegDate.ShowUpDown = true;
			this.dtRegDate.Size = new global::System.Drawing.Size(149, 21);
			this.dtRegDate.TabIndex = 513;
			this.dtRegDate.Value = new global::System.DateTime(2014, 5, 11, 0, 0, 0, 0);
			this.dtRegDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label6.Location = new global::System.Drawing.Point(382, 19);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(94, 17);
			this.label6.TabIndex = 516;
			this.label6.Text = "Ngày chỉ định:";
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.pnlQuickSearch);
			this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
			this.splitContainer2.Size = new global::System.Drawing.Size(1014, 617);
			this.splitContainer2.SplitterDistance = 97;
			this.splitContainer2.TabIndex = 0;
			this.splitContainer2.TabStop = false;
			this.pnlQuickSearch.Controls.Add(this.lblngayhentraKQ);
			this.pnlQuickSearch.Controls.Add(this.dtpNgayhentraKQ);
			this.pnlQuickSearch.Controls.Add(this.txtidkham);
			this.pnlQuickSearch.Controls.Add(this.txtidchandoan);
			this.pnlQuickSearch.Controls.Add(this.cmdluuchandoan);
			this.pnlQuickSearch.Controls.Add(this.txtChanDoan);
			this.pnlQuickSearch.Controls.Add(this.label1);
			this.pnlQuickSearch.Controls.Add(this.chkTutuc);
			this.pnlQuickSearch.Controls.Add(this.cboDichVu);
			this.pnlQuickSearch.Controls.Add(this.txtFilterName);
			this.pnlQuickSearch.Controls.Add(this.txtNhomDichvuCLS);
			this.pnlQuickSearch.Controls.Add(this.cmdAccept);
			this.pnlQuickSearch.Controls.Add(this.label8);
			this.pnlQuickSearch.Controls.Add(this.cmdTaonhom);
			this.pnlQuickSearch.Controls.Add(this.chkChiDinhNhanh);
			this.pnlQuickSearch.Controls.Add(this.cmdCauHinh);
			this.pnlQuickSearch.Controls.Add(this.label7);
			this.pnlQuickSearch.Controls.Add(this.label4);
			this.pnlQuickSearch.Controls.Add(this.cmdAddDetail);
			this.pnlQuickSearch.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlQuickSearch.Location = new global::System.Drawing.Point(0, 0);
			this.pnlQuickSearch.Name = "pnlQuickSearch";
			this.pnlQuickSearch.Size = new global::System.Drawing.Size(1014, 97);
			this.pnlQuickSearch.TabIndex = 1;
			this.pnlQuickSearch.Text = "Tùy chọn chỉ định";
			this.pnlQuickSearch.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtidkham.Location = new global::System.Drawing.Point(528, 45);
			this.txtidkham.MaxLength = 100;
			this.txtidkham.Name = "txtidkham";
			this.txtidkham.ReadOnly = true;
			this.txtidkham.Size = new global::System.Drawing.Size(57, 21);
			this.txtidkham.TabIndex = 533;
			this.txtidkham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtidkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtidchandoan.Location = new global::System.Drawing.Point(459, 20);
			this.txtidchandoan.MaxLength = 100;
			this.txtidchandoan.Name = "txtidchandoan";
			this.txtidchandoan.ReadOnly = true;
			this.txtidchandoan.Size = new global::System.Drawing.Size(66, 21);
			this.txtidchandoan.TabIndex = 532;
			this.txtidchandoan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtidchandoan.Visible = false;
			this.txtidchandoan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdluuchandoan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdluuchandoan.Image");
			this.cmdluuchandoan.Location = new global::System.Drawing.Point(972, 16);
			this.cmdluuchandoan.Name = "cmdluuchandoan";
			this.cmdluuchandoan.Size = new global::System.Drawing.Size(30, 23);
			this.cmdluuchandoan.TabIndex = 531;
			this.cmdluuchandoan.ToolTipText = "Lưu chẩn đoán sơ bộ";
			this.cmdluuchandoan.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdluuchandoan.Click += new global::System.EventHandler(this.cmdluuchandoan_Click);
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(582, 20);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(110, 17);
			this.label1.TabIndex = 529;
			this.label1.Text = "Chẩn đoán sơ bộ:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.Location = new global::System.Drawing.Point(459, 68);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(97, 27);
			this.chkTutuc.TabIndex = 528;
			this.chkTutuc.TabStop = false;
			this.chkTutuc.Text = "Dịch vụ tự túc";
			this.chkTutuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cboDichVu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboDichVu.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboDichVu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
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
			this.cboDichVu.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboDichVu.Location = new global::System.Drawing.Point(114, 20);
			this.cboDichVu.Name = "cboDichVu";
			this.cboDichVu.Size = new global::System.Drawing.Size(339, 21);
			this.cboDichVu.TabIndex = 527;
			this.cboDichVu.TabStop = false;
			this.cboDichVu.Text = "Chọn dịch vụ";
			this.cboDichVu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtFilterName.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtFilterName.Location = new global::System.Drawing.Point(114, 69);
			this.txtFilterName.MaxLength = 3267;
			this.txtFilterName.Name = "txtFilterName";
			this.txtFilterName.Size = new global::System.Drawing.Size(339, 23);
			this.txtFilterName.TabIndex = 0;
			this.txtFilterName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtFilterName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNhomDichvuCLS._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNhomDichvuCLS._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhomDichvuCLS._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhomDichvuCLS.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhomDichvuCLS.AutoCompleteList");
			this.txtNhomDichvuCLS.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhomDichvuCLS.CaseSensitive = false;
			this.txtNhomDichvuCLS.CompareNoID = true;
			this.txtNhomDichvuCLS.DefaultCode = "-1";
			this.txtNhomDichvuCLS.DefaultID = "-1";
			this.txtNhomDichvuCLS.Drug_ID = null;
			this.txtNhomDichvuCLS.ExtraWidth = 0;
			this.txtNhomDichvuCLS.FillValueAfterSelect = false;
			this.txtNhomDichvuCLS.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhomDichvuCLS.Location = new global::System.Drawing.Point(114, 44);
			this.txtNhomDichvuCLS.MaxHeight = 150;
			this.txtNhomDichvuCLS.MinTypedCharacters = 2;
			this.txtNhomDichvuCLS.MyCode = "-1";
			this.txtNhomDichvuCLS.MyID = "-1";
			this.txtNhomDichvuCLS.MyText = "";
			this.txtNhomDichvuCLS.Name = "txtNhomDichvuCLS";
			this.txtNhomDichvuCLS.RaiseEvent = false;
			this.txtNhomDichvuCLS.RaiseEventEnter = true;
			this.txtNhomDichvuCLS.RaiseEventEnterWhenEmpty = false;
			this.txtNhomDichvuCLS.SelectedIndex = -1;
			this.txtNhomDichvuCLS.Size = new global::System.Drawing.Size(339, 23);
			this.txtNhomDichvuCLS.splitChar = '@';
			this.txtNhomDichvuCLS.splitCharIDAndCode = '#';
			this.txtNhomDichvuCLS.TabIndex = 2;
			this.txtNhomDichvuCLS.TabStop = false;
			this.txtNhomDichvuCLS.TakeCode = true;
			this.txtNhomDichvuCLS.txtMyCode = null;
			this.txtNhomDichvuCLS.txtMyCode_Edit = null;
			this.txtNhomDichvuCLS.txtMyID = null;
			this.txtNhomDichvuCLS.txtMyID_Edit = null;
			this.txtNhomDichvuCLS.txtMyName = null;
			this.txtNhomDichvuCLS.txtMyName_Edit = null;
			this.txtNhomDichvuCLS.txtNext = this.cmdAccept;
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.Location = new global::System.Drawing.Point(459, 44);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(31, 23);
			this.cmdAccept.TabIndex = 525;
			this.cmdAccept.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(24, 21);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(84, 17);
			this.label8.TabIndex = 521;
			this.label8.Text = "Loại dịch vụ:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdTaonhom.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTaonhom.Image");
			this.cmdTaonhom.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTaonhom.Location = new global::System.Drawing.Point(494, 44);
			this.cmdTaonhom.Name = "cmdTaonhom";
			this.cmdTaonhom.Size = new global::System.Drawing.Size(31, 23);
			this.cmdTaonhom.TabIndex = 524;
			this.cmdTaonhom.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.chkChiDinhNhanh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChiDinhNhanh.Location = new global::System.Drawing.Point(694, 65);
			this.chkChiDinhNhanh.Name = "chkChiDinhNhanh";
			this.chkChiDinhNhanh.Size = new global::System.Drawing.Size(210, 27);
			this.chkChiDinhNhanh.TabIndex = 518;
			this.chkChiDinhNhanh.TabStop = false;
			this.chkChiDinhNhanh.Text = "Thêm ngay dịch vụ sau khi chọn?";
			this.chkChiDinhNhanh.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(951, 63);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(51, 27);
			this.cmdCauHinh.TabIndex = 519;
			this.cmdCauHinh.TabStop = false;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(7, 47);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(105, 19);
			this.label7.TabIndex = 523;
			this.label7.Text = "Chọn nhóm(F3):";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(10, 72);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(102, 18);
			this.label4.TabIndex = 522;
			this.label4.Text = "Tìm nhanh (F2):";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdAddDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.Location = new global::System.Drawing.Point(459, 72);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(10, 23);
			this.cmdAddDetail.TabIndex = 520;
			this.cmdAddDetail.Text = "&Thêm (Ctrl+A)";
			this.cmdAddDetail.ToolTipText = "Nhấn vào đây thực hiện việc thêm dịch vụ vào thông tin cận lâm sàng";
			this.cmdAddDetail.Visible = false;
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Panel1.Controls.Add(this.uiGroupBox3);
			this.splitContainer3.Panel2.Controls.Add(this.splitContainer4);
			this.splitContainer3.Size = new global::System.Drawing.Size(1014, 516);
			this.splitContainer3.SplitterDistance = 524;
			this.splitContainer3.TabIndex = 0;
			this.splitContainer3.TabStop = false;
			this.uiGroupBox3.Controls.Add(this.grdServiceDetail);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(524, 516);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Danh sách chỉ định";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdServiceDetail.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdServiceDetail.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdServiceDetail_DesignTimeLayout.LayoutString");
			this.grdServiceDetail.DesignTimeLayout = gridEXLayout;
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
			this.grdServiceDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.PaleTurquoise;
			this.grdServiceDetail.Size = new global::System.Drawing.Size(518, 496);
			this.grdServiceDetail.TabIndex = 517;
			this.grdServiceDetail.TableSpacing = 0;
			this.grdServiceDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdServiceDetail.UseGroupRowSelector = true;
			this.grdServiceDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.splitContainer4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer4.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer4.IsSplitterFixed = true;
			this.splitContainer4.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer4.Name = "splitContainer4";
			this.splitContainer4.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer4.Panel1.Controls.Add(this.uiGroupBox4);
			this.splitContainer4.Panel2.Controls.Add(this.uiGroupBox5);
			this.splitContainer4.Size = new global::System.Drawing.Size(486, 516);
			this.splitContainer4.SplitterDistance = 450;
			this.splitContainer4.TabIndex = 0;
			this.splitContainer4.TabStop = false;
			this.uiGroupBox4.Controls.Add(this.grdAssignDetail);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(486, 450);
			this.uiGroupBox4.TabIndex = 1;
			this.uiGroupBox4.Text = "Chỉ định đã chọn";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdAssignDetail.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdAssignDetail.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Tổng:|Của</RecordNavigator></LocalizableData>";
			this.grdAssignDetail.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdAssignDetail_DesignTimeLayout.LayoutString");
			this.grdAssignDetail.DesignTimeLayout = gridEXLayout2;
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
			this.grdAssignDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.PaleTurquoise;
			this.grdAssignDetail.Size = new global::System.Drawing.Size(480, 430);
			this.grdAssignDetail.TabIndex = 518;
			this.grdAssignDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdAssignDetail.SelectionChanged += new global::System.EventHandler(this.grdAssignDetail_SelectionChanged);
			this.uiGroupBox5.Controls.Add(this.chkSaveAndPrint);
			this.uiGroupBox5.Controls.Add(this.cmdExit);
			this.uiGroupBox5.Controls.Add(this.cmdInPhieuCLS);
			this.uiGroupBox5.Controls.Add(this.cmdSave);
			this.uiGroupBox5.Controls.Add(this.cmdDelete);
			this.uiGroupBox5.Controls.Add(this.cboServicePrint);
			this.uiGroupBox5.Controls.Add(this.chkIntach);
			this.uiGroupBox5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox5.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox5.Name = "uiGroupBox5";
			this.uiGroupBox5.Size = new global::System.Drawing.Size(486, 62);
			this.uiGroupBox5.TabIndex = 1;
			this.uiGroupBox5.Text = "Chức năng";
			this.uiGroupBox5.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkSaveAndPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSaveAndPrint.Location = new global::System.Drawing.Point(6, 21);
			this.chkSaveAndPrint.Name = "chkSaveAndPrint";
			this.chkSaveAndPrint.Size = new global::System.Drawing.Size(126, 27);
			this.chkSaveAndPrint.TabIndex = 530;
			this.chkSaveAndPrint.TabStop = false;
			this.chkSaveAndPrint.Text = "In ngay sau khi lưu";
			this.chkSaveAndPrint.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(398, 20);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(82, 30);
			this.cmdExit.TabIndex = 18;
			this.cmdExit.Text = "Thoát";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInPhieuCLS.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuCLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuCLS.Image");
			this.cmdInPhieuCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuCLS.Location = new global::System.Drawing.Point(137, 20);
			this.cmdInPhieuCLS.Name = "cmdInPhieuCLS";
			this.cmdInPhieuCLS.Size = new global::System.Drawing.Size(82, 30);
			this.cmdInPhieuCLS.TabIndex = 16;
			this.cmdInPhieuCLS.Text = "In phiếu";
			this.cmdInPhieuCLS.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
			this.cmdInPhieuCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(311, 20);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(82, 30);
			this.cmdSave.TabIndex = 15;
			this.cmdSave.Text = "Cập nhật";
			this.cmdSave.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(224, 20);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(82, 30);
			this.cmdDelete.TabIndex = 17;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.ToolTipText = "Xóa chi tiết dịch vụ cận lâm sàng đang được đánh dấu chọn";
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboServicePrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboServicePrint.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboServicePrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboServicePrint.FormattingEnabled = true;
			this.cboServicePrint.Location = new global::System.Drawing.Point(353, 34);
			this.cboServicePrint.Name = "cboServicePrint";
			this.cboServicePrint.Size = new global::System.Drawing.Size(10, 23);
			this.cboServicePrint.TabIndex = 16;
			this.cboServicePrint.TabStop = false;
			this.cboServicePrint.Visible = false;
			this.chkIntach.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkIntach.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkIntach.Location = new global::System.Drawing.Point(341, 27);
			this.chkIntach.Name = "chkIntach";
			this.chkIntach.Size = new global::System.Drawing.Size(97, 27);
			this.chkIntach.TabIndex = 529;
			this.chkIntach.TabStop = false;
			this.chkIntach.Text = "Dịch vụ tự túc";
			this.chkIntach.Visible = false;
			this.chkIntach.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.dtpNgayhentraKQ.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayhentraKQ.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhentraKQ.DropDownCalendar.Name = "";
			this.dtpNgayhentraKQ.DropDownCalendar.Visible = false;
			this.dtpNgayhentraKQ.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayhentraKQ.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhentraKQ.Location = new global::System.Drawing.Point(694, 43);
			this.dtpNgayhentraKQ.Name = "dtpNgayhentraKQ";
			this.dtpNgayhentraKQ.ShowUpDown = true;
			this.dtpNgayhentraKQ.Size = new global::System.Drawing.Size(149, 21);
			this.dtpNgayhentraKQ.TabIndex = 534;
			this.dtpNgayhentraKQ.Value = new global::System.DateTime(2014, 5, 11, 0, 0, 0, 0);
			this.dtpNgayhentraKQ.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.lblngayhentraKQ.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblngayhentraKQ.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblngayhentraKQ.Location = new global::System.Drawing.Point(592, 46);
			this.lblngayhentraKQ.Name = "lblngayhentraKQ";
			this.lblngayhentraKQ.Size = new global::System.Drawing.Size(101, 17);
			this.lblngayhentraKQ.TabIndex = 535;
			this.lblngayhentraKQ.Text = "Ngày hẹn trả KQ:";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1014, 692);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "frm_KCB_CHIDINH_CLS";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng ký dịch vụ CLS";
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpPhieuChiDinh).EndInit();
			this.grpPhieuChiDinh.ResumeLayout(false);
			this.grpPhieuChiDinh.PerformLayout();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pnlQuickSearch).EndInit();
			this.pnlQuickSearch.ResumeLayout(false);
			this.pnlQuickSearch.PerformLayout();
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).EndInit();
			this.splitContainer4.Panel1.ResumeLayout(false);
			this.splitContainer4.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).EndInit();
			this.splitContainer4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).EndInit();
			this.uiGroupBox5.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04002762 RID: 10082
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002763 RID: 10083
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04002764 RID: 10084
		private global::Janus.Windows.Common.JanusSuperTip janusSuperTip1;

		// Token: 0x04002765 RID: 10085
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002766 RID: 10086
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04002767 RID: 10087
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04002768 RID: 10088
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002769 RID: 10089
		private global::System.Windows.Forms.ToolStripMenuItem mnuTuTuc;

		// Token: 0x0400276A RID: 10090
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400276B RID: 10091
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x0400276C RID: 10092
		private global::Janus.Windows.EditControls.UIGroupBox grpPhieuChiDinh;

		// Token: 0x0400276D RID: 10093
		private global::Janus.Windows.EditControls.UIGroupBox pnlQuickSearch;

		// Token: 0x0400276E RID: 10094
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x0400276F RID: 10095
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04002770 RID: 10096
		private global::System.Windows.Forms.SplitContainer splitContainer4;

		// Token: 0x04002771 RID: 10097
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04002772 RID: 10098
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox5;

		// Token: 0x04002773 RID: 10099
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002774 RID: 10100
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;

		// Token: 0x04002775 RID: 10101
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002776 RID: 10102
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04002777 RID: 10103
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtRegDate;

		// Token: 0x04002778 RID: 10104
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002779 RID: 10105
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x0400277A RID: 10106
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNhomDichvuCLS;

		// Token: 0x0400277B RID: 10107
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x0400277C RID: 10108
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400277D RID: 10109
		private global::Janus.Windows.EditControls.UIButton cmdTaonhom;

		// Token: 0x0400277E RID: 10110
		private global::Janus.Windows.EditControls.UICheckBox chkChiDinhNhanh;

		// Token: 0x0400277F RID: 10111
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04002780 RID: 10112
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002781 RID: 10113
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002782 RID: 10114
		private global::Janus.Windows.GridEX.GridEX grdServiceDetail;

		// Token: 0x04002783 RID: 10115
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x04002784 RID: 10116
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002785 RID: 10117
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuCLS;

		// Token: 0x04002786 RID: 10118
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002787 RID: 10119
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04002788 RID: 10120
		private global::System.Windows.Forms.ComboBox cboServicePrint;

		// Token: 0x04002789 RID: 10121
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtAssignCode;

		// Token: 0x0400278A RID: 10122
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtAssign_ID;

		// Token: 0x0400278B RID: 10123
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtFilterName;

		// Token: 0x0400278C RID: 10124
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x0400278D RID: 10125
		private global::Janus.Windows.EditControls.UIComboBox cboDichVu;

		// Token: 0x0400278E RID: 10126
		private global::Janus.Windows.EditControls.UICheckBox chkSaveAndPrint;

		// Token: 0x0400278F RID: 10127
		private global::Janus.Windows.EditControls.UICheckBox chkIntach;

		// Token: 0x04002790 RID: 10128
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04002791 RID: 10129
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

		// Token: 0x04002792 RID: 10130
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;

		// Token: 0x04002793 RID: 10131
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002794 RID: 10132
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtChanDoan;

		// Token: 0x04002795 RID: 10133
		private global::Janus.Windows.EditControls.UIButton cmdluuchandoan;

		// Token: 0x04002796 RID: 10134
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtidchandoan;

		// Token: 0x04002797 RID: 10135
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtidkham;

		// Token: 0x04002798 RID: 10136
		private global::System.Windows.Forms.Label lblngayhentraKQ;

		// Token: 0x04002799 RID: 10137
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhentraKQ;
	}
}
