namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B0 RID: 176
	public partial class frm_themmoi_phieutrathuocthua : global::System.Windows.Forms.Form
	{
		// Token: 0x06000E89 RID: 3721 RVA: 0x001C834C File Offset: 0x001C654C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x001C8384 File Offset: 0x001C6584
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_phieutrathuocthua));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtKhothuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdCheck = new global::Janus.Windows.EditControls.UIButton();
			this.lblKhoxuat = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label9 = new global::System.Windows.Forms.Label();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuViewDetail = new global::System.Windows.Forms.ToolStripMenuItem();
			this.grdPres = new global::Janus.Windows.GridEX.GridEX();
			this.grpAct = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkInngaysaukhiluu = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuTonghoplai = new global::System.Windows.Forms.ToolStripMenuItem();
			this.lnkTonghoplai = new global::System.Windows.Forms.LinkLabel();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grpAct).BeginInit();
			this.grpAct.SuspendLayout();
			this.contextMenuStrip2.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.lnkTonghoplai);
			this.uiGroupBox1.Controls.Add(this.txtKhothuoc);
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.txtKhoanoitru);
			this.uiGroupBox1.Controls.Add(this.cmdCheck);
			this.uiGroupBox1.Controls.Add(this.cmdAccept);
			this.uiGroupBox1.Controls.Add(this.lblKhoxuat);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.dtpInputDate);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 96);
			this.uiGroupBox1.TabIndex = 7;
			this.txtKhothuoc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhothuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhothuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhothuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtKhothuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhothuoc.AutoCompleteList");
			this.txtKhothuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhothuoc.CaseSensitive = false;
			this.txtKhothuoc.CompareNoID = true;
			this.txtKhothuoc.DefaultCode = "-1";
			this.txtKhothuoc.DefaultID = "-1";
			this.txtKhothuoc.Drug_ID = null;
			this.txtKhothuoc.ExtraWidth = 0;
			this.txtKhothuoc.FillValueAfterSelect = false;
			this.txtKhothuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhothuoc.Location = new global::System.Drawing.Point(141, 63);
			this.txtKhothuoc.MaxHeight = 289;
			this.txtKhothuoc.MinTypedCharacters = 2;
			this.txtKhothuoc.MyCode = "-1";
			this.txtKhothuoc.MyID = "-1";
			this.txtKhothuoc.MyText = "";
			this.txtKhothuoc.Name = "txtKhothuoc";
			this.txtKhothuoc.RaiseEvent = true;
			this.txtKhothuoc.RaiseEventEnter = true;
			this.txtKhothuoc.RaiseEventEnterWhenEmpty = true;
			this.txtKhothuoc.SelectedIndex = -1;
			this.txtKhothuoc.Size = new global::System.Drawing.Size(533, 21);
			this.txtKhothuoc.splitChar = '@';
			this.txtKhothuoc.splitCharIDAndCode = '#';
			this.txtKhothuoc.TabIndex = 3;
			this.txtKhothuoc.TakeCode = false;
			this.txtKhothuoc.txtMyCode = null;
			this.txtKhothuoc.txtMyCode_Edit = null;
			this.txtKhothuoc.txtMyID = null;
			this.txtKhothuoc.txtMyID_Edit = null;
			this.txtKhothuoc.txtMyName = null;
			this.txtKhothuoc.txtMyName_Edit = null;
			this.txtKhothuoc.txtNext = this.cmdAccept;
			this.cmdAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAccept.ContextMenuStrip = this.contextMenuStrip2;
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAccept.Location = new global::System.Drawing.Point(854, 15);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(148, 45);
			this.cmdAccept.TabIndex = 4;
			this.cmdAccept.Tag = "0";
			this.cmdAccept.Text = "Chấp nhận";
			this.txtNhanvien._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhanvien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.Location = new global::System.Drawing.Point(395, 15);
			this.txtNhanvien.MaxHeight = 289;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.MyText = "";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = true;
			this.txtNhanvien.RaiseEventEnter = true;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = true;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(279, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 1;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = this.txtKhoanoitru;
			this.txtKhoanoitru._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoanoitru._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoanoitru.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtKhoanoitru.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoanoitru.AutoCompleteList");
			this.txtKhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoanoitru.CaseSensitive = false;
			this.txtKhoanoitru.CompareNoID = true;
			this.txtKhoanoitru.DefaultCode = "-1";
			this.txtKhoanoitru.DefaultID = "-1";
			this.txtKhoanoitru.Drug_ID = null;
			this.txtKhoanoitru.ExtraWidth = 0;
			this.txtKhoanoitru.FillValueAfterSelect = false;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(141, 39);
			this.txtKhoanoitru.MaxHeight = 289;
			this.txtKhoanoitru.MinTypedCharacters = 2;
			this.txtKhoanoitru.MyCode = "-1";
			this.txtKhoanoitru.MyID = "-1";
			this.txtKhoanoitru.MyText = "";
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.RaiseEvent = true;
			this.txtKhoanoitru.RaiseEventEnter = true;
			this.txtKhoanoitru.RaiseEventEnterWhenEmpty = true;
			this.txtKhoanoitru.SelectedIndex = -1;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(533, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 2;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = this.txtKhothuoc;
			this.cmdCheck.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCheck.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCheck.Image");
			this.cmdCheck.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdCheck.Location = new global::System.Drawing.Point(695, 15);
			this.cmdCheck.Name = "cmdCheck";
			this.cmdCheck.Size = new global::System.Drawing.Size(148, 45);
			this.cmdCheck.TabIndex = 5;
			this.cmdCheck.TabStop = false;
			this.cmdCheck.Text = "Kiểm tra thuốc thừa";
			this.toolTip1.SetToolTip(this.cmdCheck, "Kiểm tra thuốc thừa tại các khoa nội trú(Có thể không chọn khoa để xem tất cả các khoa)");
			this.lblKhoxuat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblKhoxuat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoxuat.ForeColor = global::System.Drawing.Color.Red;
			this.lblKhoxuat.Location = new global::System.Drawing.Point(22, 68);
			this.lblKhoxuat.Name = "lblKhoxuat";
			this.lblKhoxuat.Size = new global::System.Drawing.Size(113, 16);
			this.lblKhoxuat.TabIndex = 63;
			this.lblKhoxuat.Text = "Kho nhận trả lại";
			this.lblKhoxuat.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(22, 41);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(113, 16);
			this.label7.TabIndex = 57;
			this.label7.Text = "Khoa trả thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Red;
			this.label8.Location = new global::System.Drawing.Point(293, 15);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(96, 15);
			this.label8.TabIndex = 55;
			this.label8.Text = "Người lập phiếu";
			this.dtpInputDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 2, 1, 0, 0, 0, 0);
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.Location = new global::System.Drawing.Point(141, 12);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.Size = new global::System.Drawing.Size(146, 21);
			this.dtpInputDate.TabIndex = 0;
			this.toolTip1.SetToolTip(this.dtpInputDate, "Ngày lập phiếu");
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Red;
			this.label9.Location = new global::System.Drawing.Point(22, 15);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(113, 16);
			this.label9.TabIndex = 53;
			this.label9.Text = "Ngày lập phiếu";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 707);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+S: Lưu thông tin";
			uistatusBarPanel.Width = 125;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+P: Lưu và in";
			uistatusBarPanel2.Width = 103;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc: Thoát khỏi chức năng";
			uistatusBarPanel3.Width = 158;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel4.Key = "Msg";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Thông báo:";
			uistatusBarPanel4.Width = 87;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 23);
			this.uiStatusBar2.TabIndex = 12;
			this.uiStatusBar2.TabStop = false;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.grpAct);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 96);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 611);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin đơn thuốc";
			this.panel1.Controls.Add(this.grdPres);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(3, 17);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1002, 538);
			this.panel1.TabIndex = 16;
			this.grdChitiet.ContextMenuStrip = this.contextMenuStrip1;
			this.grdChitiet.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.DynamicFiltering = true;
			this.grdChitiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChitiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdChitiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.FrozenColumns = 1;
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.Size = new global::System.Drawing.Size(1002, 538);
			this.grdChitiet.TabIndex = 13;
			this.grdChitiet.TabKeyBehavior = global::Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
			this.grdChitiet.UseGroupRowSelector = true;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuViewDetail
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(138, 26);
			this.mnuViewDetail.CheckOnClick = true;
			this.mnuViewDetail.Name = "mnuViewDetail";
			this.mnuViewDetail.Size = new global::System.Drawing.Size(137, 22);
			this.mnuViewDetail.Text = "Xem chi tiết";
			this.grdPres.ContextMenuStrip = this.contextMenuStrip1;
			this.grdPres.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPres_DesignTimeLayout.LayoutString");
			this.grdPres.DesignTimeLayout = gridEXLayout2;
			this.grdPres.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPres.DynamicFiltering = true;
			this.grdPres.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPres.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPres.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPres.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPres.FrozenColumns = 1;
			this.grdPres.GroupByBoxVisible = false;
			this.grdPres.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPres.Location = new global::System.Drawing.Point(0, 0);
			this.grdPres.Name = "grdPres";
			this.grdPres.RecordNavigator = true;
			this.grdPres.Size = new global::System.Drawing.Size(1002, 538);
			this.grdPres.TabIndex = 14;
			this.grdPres.TabKeyBehavior = global::Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
			this.grdPres.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grpAct.Controls.Add(this.cmdConfig);
			this.grpAct.Controls.Add(this.chkInngaysaukhiluu);
			this.grpAct.Controls.Add(this.cmdPrint);
			this.grpAct.Controls.Add(this.cmdSave);
			this.grpAct.Controls.Add(this.cmdExit);
			this.grpAct.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grpAct.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpAct.Location = new global::System.Drawing.Point(3, 555);
			this.grpAct.Name = "grpAct";
			this.grpAct.Size = new global::System.Drawing.Size(1002, 53);
			this.grpAct.TabIndex = 10;
			this.grpAct.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkInngaysaukhiluu.Checked = true;
			this.chkInngaysaukhiluu.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkInngaysaukhiluu.Location = new global::System.Drawing.Point(64, 24);
			this.chkInngaysaukhiluu.Name = "chkInngaysaukhiluu";
			this.chkInngaysaukhiluu.Size = new global::System.Drawing.Size(197, 23);
			this.chkInngaysaukhiluu.TabIndex = 10;
			this.chkInngaysaukhiluu.TabStop = false;
			this.chkInngaysaukhiluu.Text = "In ngay sau khi Lưu?";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(554, 11);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(141, 37);
			this.cmdPrint.TabIndex = 7;
			this.cmdPrint.Text = "In phiếu(Ctrl+P)";
			this.toolTip1.SetToolTip(this.cmdPrint, "Lưu và in phiếu trả lại");
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(701, 11);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(141, 37);
			this.cmdSave.TabIndex = 8;
			this.cmdSave.Text = "Lưu (Ctrl + S)";
			this.toolTip1.SetToolTip(this.cmdSave, "Lưu phiếu trả thuốc thừa");
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(851, 11);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(141, 37);
			this.cmdExit.TabIndex = 9;
			this.cmdExit.Text = "Thoát (Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Thoát khỏi chức năng");
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(9, 11);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(43, 37);
			this.cmdConfig.TabIndex = 11;
			this.cmdConfig.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdConfig, "Cấu hình");
			this.contextMenuStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuTonghoplai
			});
			this.contextMenuStrip2.Name = "contextMenuStrip1";
			this.contextMenuStrip2.Size = new global::System.Drawing.Size(371, 26);
			this.mnuTonghoplai.CheckOnClick = true;
			this.mnuTonghoplai.Name = "mnuTonghoplai";
			this.mnuTonghoplai.Size = new global::System.Drawing.Size(370, 22);
			this.mnuTonghoplai.Text = "Chọn lại chi tiết trả thuốc thừa cho phiếu đang cập nhật";
			this.lnkTonghoplai.AutoSize = true;
			this.lnkTonghoplai.Location = new global::System.Drawing.Point(699, 69);
			this.lnkTonghoplai.Name = "lnkTonghoplai";
			this.lnkTonghoplai.Size = new global::System.Drawing.Size(76, 15);
			this.lnkTonghoplai.TabIndex = 64;
			this.lnkTonghoplai.TabStop = true;
			this.lnkTonghoplai.Text = "Tổng hợp lại";
			this.toolTip1.SetToolTip(this.lnkTonghoplai, "Bạn có thể chọn lại chi tiết trả thuốc thừa khi đang ở trạng thái Cập nhật phiếu bằng cách nhấn Tổng hợp lại");
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiStatusBar2);
			base.Controls.Add(this.uiGroupBox1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_phieutrathuocthua";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Lập phiếu trả thuốc thừa từ khoa Nội trú về kho";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grpAct).EndInit();
			this.grpAct.ResumeLayout(false);
			this.contextMenuStrip2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400189A RID: 6298
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400189B RID: 6299
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400189C RID: 6300
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400189D RID: 6301
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400189E RID: 6302
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400189F RID: 6303
		private global::System.Windows.Forms.Label lblKhoxuat;

		// Token: 0x040018A0 RID: 6304
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040018A1 RID: 6305
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040018A2 RID: 6306
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x040018A3 RID: 6307
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040018A4 RID: 6308
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x040018A5 RID: 6309
		private global::Janus.Windows.EditControls.UIButton cmdCheck;

		// Token: 0x040018A6 RID: 6310
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x040018A7 RID: 6311
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040018A8 RID: 6312
		private global::Janus.Windows.GridEX.GridEX grdPres;

		// Token: 0x040018A9 RID: 6313
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x040018AA RID: 6314
		private global::Janus.Windows.EditControls.UIGroupBox grpAct;

		// Token: 0x040018AB RID: 6315
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x040018AC RID: 6316
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040018AD RID: 6317
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040018AE RID: 6318
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x040018AF RID: 6319
		private global::System.Windows.Forms.ToolStripMenuItem mnuViewDetail;

		// Token: 0x040018B0 RID: 6320
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhothuoc;

		// Token: 0x040018B1 RID: 6321
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNhanvien;

		// Token: 0x040018B2 RID: 6322
		private global::Janus.Windows.EditControls.UICheckBox chkInngaysaukhiluu;

		// Token: 0x040018B3 RID: 6323
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x040018B4 RID: 6324
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x040018B5 RID: 6325
		private global::System.Windows.Forms.ToolStripMenuItem mnuTonghoplai;

		// Token: 0x040018B6 RID: 6326
		private global::System.Windows.Forms.LinkLabel lnkTonghoplai;
	}
}
