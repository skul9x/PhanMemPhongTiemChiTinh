namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C3 RID: 195
	public partial class frm_BienBan_TuChoi : global::System.Windows.Forms.Form
	{
		// Token: 0x0600103F RID: 4159 RVA: 0x001F66FC File Offset: 0x001F48FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x001F6734 File Offset: 0x001F4934
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_BienBan_TuChoi));
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtbengiaomau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtbennhanmau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtlydotuchoi = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtpngaytuchoi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cmdinphieu = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.txtghichu = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtid = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 260);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "F4: In phiếu";
			uistatusBarPanel.Width = 79;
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
			this.uiStatusBar1.Size = new global::System.Drawing.Size(712, 23);
			this.uiStatusBar1.TabIndex = 1;
			this.uiStatusBar1.TabStop = false;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label17.Location = new global::System.Drawing.Point(15, 48);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(90, 37);
			this.label17.TabIndex = 419;
			this.label17.Text = "Đại diện bên giao mẫu:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label1.Location = new global::System.Drawing.Point(15, 93);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(90, 37);
			this.label1.TabIndex = 420;
			this.label1.Text = "Đại diện bên nhận mẫu:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtbengiaomau._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtbengiaomau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtbengiaomau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtbengiaomau.AddValues = true;
			this.txtbengiaomau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtbengiaomau.AutoCompleteList");
			this.txtbengiaomau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtbengiaomau.CaseSensitive = false;
			this.txtbengiaomau.CompareNoID = true;
			this.txtbengiaomau.DefaultCode = "-1";
			this.txtbengiaomau.DefaultID = "-1";
			this.txtbengiaomau.Drug_ID = null;
			this.txtbengiaomau.ExtraWidth = 0;
			this.txtbengiaomau.FillValueAfterSelect = false;
			this.txtbengiaomau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtbengiaomau.LOAI_DANHMUC = "MAU_DAIDIEN";
			this.txtbengiaomau.Location = new global::System.Drawing.Point(108, 46);
			this.txtbengiaomau.MaxHeight = 279;
			this.txtbengiaomau.MinTypedCharacters = 2;
			this.txtbengiaomau.Multiline = true;
			this.txtbengiaomau.MyCode = "-1";
			this.txtbengiaomau.MyID = "-1";
			this.txtbengiaomau.Name = "txtbengiaomau";
			this.txtbengiaomau.RaiseEvent = false;
			this.txtbengiaomau.RaiseEventEnter = false;
			this.txtbengiaomau.RaiseEventEnterWhenEmpty = false;
			this.txtbengiaomau.SelectedIndex = -1;
			this.txtbengiaomau.Size = new global::System.Drawing.Size(556, 41);
			this.txtbengiaomau.splitChar = '@';
			this.txtbengiaomau.splitCharIDAndCode = '#';
			this.txtbengiaomau.TabIndex = 421;
			this.txtbengiaomau.TakeCode = false;
			this.txtbengiaomau.txtMyCode = null;
			this.txtbengiaomau.txtMyCode_Edit = null;
			this.txtbengiaomau.txtMyID = null;
			this.txtbengiaomau.txtMyID_Edit = null;
			this.txtbengiaomau.txtMyName = null;
			this.txtbengiaomau.txtMyName_Edit = null;
			this.txtbengiaomau.txtNext = null;
			this.txtbennhanmau._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtbennhanmau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtbennhanmau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtbennhanmau.AddValues = true;
			this.txtbennhanmau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtbennhanmau.AutoCompleteList");
			this.txtbennhanmau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtbennhanmau.CaseSensitive = false;
			this.txtbennhanmau.CompareNoID = true;
			this.txtbennhanmau.DefaultCode = "-1";
			this.txtbennhanmau.DefaultID = "-1";
			this.txtbennhanmau.Drug_ID = null;
			this.txtbennhanmau.ExtraWidth = 0;
			this.txtbennhanmau.FillValueAfterSelect = false;
			this.txtbennhanmau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtbennhanmau.LOAI_DANHMUC = "MAU_BENNHAN";
			this.txtbennhanmau.Location = new global::System.Drawing.Point(108, 90);
			this.txtbennhanmau.MaxHeight = 279;
			this.txtbennhanmau.MinTypedCharacters = 2;
			this.txtbennhanmau.Multiline = true;
			this.txtbennhanmau.MyCode = "-1";
			this.txtbennhanmau.MyID = "-1";
			this.txtbennhanmau.Name = "txtbennhanmau";
			this.txtbennhanmau.RaiseEvent = false;
			this.txtbennhanmau.RaiseEventEnter = false;
			this.txtbennhanmau.RaiseEventEnterWhenEmpty = false;
			this.txtbennhanmau.SelectedIndex = -1;
			this.txtbennhanmau.Size = new global::System.Drawing.Size(556, 41);
			this.txtbennhanmau.splitChar = '@';
			this.txtbennhanmau.splitCharIDAndCode = '#';
			this.txtbennhanmau.TabIndex = 422;
			this.txtbennhanmau.TakeCode = false;
			this.txtbennhanmau.txtMyCode = null;
			this.txtbennhanmau.txtMyCode_Edit = null;
			this.txtbennhanmau.txtMyID = null;
			this.txtbennhanmau.txtMyID_Edit = null;
			this.txtbennhanmau.txtMyName = null;
			this.txtbennhanmau.txtMyName_Edit = null;
			this.txtbennhanmau.txtNext = null;
			this.txtlydotuchoi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtlydotuchoi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydotuchoi._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtlydotuchoi.AddValues = true;
			this.txtlydotuchoi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtlydotuchoi.AutoCompleteList");
			this.txtlydotuchoi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtlydotuchoi.CaseSensitive = false;
			this.txtlydotuchoi.CompareNoID = true;
			this.txtlydotuchoi.DefaultCode = "-1";
			this.txtlydotuchoi.DefaultID = "-1";
			this.txtlydotuchoi.Drug_ID = null;
			this.txtlydotuchoi.ExtraWidth = 0;
			this.txtlydotuchoi.FillValueAfterSelect = false;
			this.txtlydotuchoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydotuchoi.LOAI_DANHMUC = "MAU_LYDOTUCHOI";
			this.txtlydotuchoi.Location = new global::System.Drawing.Point(108, 134);
			this.txtlydotuchoi.MaxHeight = 279;
			this.txtlydotuchoi.MinTypedCharacters = 2;
			this.txtlydotuchoi.MyCode = "-1";
			this.txtlydotuchoi.MyID = "-1";
			this.txtlydotuchoi.Name = "txtlydotuchoi";
			this.txtlydotuchoi.RaiseEvent = false;
			this.txtlydotuchoi.RaiseEventEnter = false;
			this.txtlydotuchoi.RaiseEventEnterWhenEmpty = false;
			this.txtlydotuchoi.SelectedIndex = -1;
			this.txtlydotuchoi.Size = new global::System.Drawing.Size(556, 21);
			this.txtlydotuchoi.splitChar = '@';
			this.txtlydotuchoi.splitCharIDAndCode = '#';
			this.txtlydotuchoi.TabIndex = 423;
			this.txtlydotuchoi.TakeCode = false;
			this.txtlydotuchoi.txtMyCode = null;
			this.txtlydotuchoi.txtMyCode_Edit = null;
			this.txtlydotuchoi.txtMyID = null;
			this.txtlydotuchoi.txtMyID_Edit = null;
			this.txtlydotuchoi.txtMyName = null;
			this.txtlydotuchoi.txtMyName_Edit = null;
			this.txtlydotuchoi.txtNext = null;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label2.Location = new global::System.Drawing.Point(15, 135);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(90, 21);
			this.label2.TabIndex = 424;
			this.label2.Text = "Lý do từ chối:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 13f, global::System.Drawing.FontStyle.Bold);
			this.label3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label3.Location = new global::System.Drawing.Point(105, 4);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(559, 42);
			this.label3.TabIndex = 425;
			this.label3.Text = "THÔNG BÁO\r\nsadasdads";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.dtpngaytuchoi.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpngaytuchoi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngaytuchoi.DropDownCalendar.Name = "";
			this.dtpngaytuchoi.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpngaytuchoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpngaytuchoi.Location = new global::System.Drawing.Point(108, 161);
			this.dtpngaytuchoi.Name = "dtpngaytuchoi";
			this.dtpngaytuchoi.ShowUpDown = true;
			this.dtpngaytuchoi.Size = new global::System.Drawing.Size(151, 21);
			this.dtpngaytuchoi.TabIndex = 426;
			this.dtpngaytuchoi.TabStop = false;
			this.dtpngaytuchoi.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpngaytuchoi.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label4.Location = new global::System.Drawing.Point(8, 161);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(97, 21);
			this.label4.TabIndex = 427;
			this.label4.Text = "Ngày khám:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdinphieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdinphieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdinphieu.Image");
			this.cmdinphieu.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdinphieu.Location = new global::System.Drawing.Point(240, 223);
			this.cmdinphieu.Name = "cmdinphieu";
			this.cmdinphieu.Size = new global::System.Drawing.Size(120, 31);
			this.cmdinphieu.TabIndex = 429;
			this.cmdinphieu.TabStop = false;
			this.cmdinphieu.Text = "& In phiếu";
			this.cmdinphieu.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdinphieu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdinphieu.Click += new global::System.EventHandler(this.cmdinphieu_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(366, 223);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(129, 31);
			this.cmdSave.TabIndex = 428;
			this.cmdSave.Text = "Cập Nhật";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.txtghichu._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtghichu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtghichu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtghichu.AddValues = true;
			this.txtghichu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtghichu.AutoCompleteList");
			this.txtghichu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtghichu.CaseSensitive = false;
			this.txtghichu.CompareNoID = true;
			this.txtghichu.DefaultCode = "-1";
			this.txtghichu.DefaultID = "-1";
			this.txtghichu.Drug_ID = null;
			this.txtghichu.ExtraWidth = 0;
			this.txtghichu.FillValueAfterSelect = false;
			this.txtghichu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtghichu.LOAI_DANHMUC = "MAU_BENNHAN";
			this.txtghichu.Location = new global::System.Drawing.Point(108, 186);
			this.txtghichu.MaxHeight = 279;
			this.txtghichu.MinTypedCharacters = 2;
			this.txtghichu.Multiline = true;
			this.txtghichu.MyCode = "-1";
			this.txtghichu.MyID = "-1";
			this.txtghichu.Name = "txtghichu";
			this.txtghichu.RaiseEvent = false;
			this.txtghichu.RaiseEventEnter = false;
			this.txtghichu.RaiseEventEnterWhenEmpty = false;
			this.txtghichu.SelectedIndex = -1;
			this.txtghichu.Size = new global::System.Drawing.Size(556, 29);
			this.txtghichu.splitChar = '@';
			this.txtghichu.splitCharIDAndCode = '#';
			this.txtghichu.TabIndex = 430;
			this.txtghichu.TakeCode = false;
			this.txtghichu.txtMyCode = null;
			this.txtghichu.txtMyCode_Edit = null;
			this.txtghichu.txtMyID = null;
			this.txtghichu.txtMyID_Edit = null;
			this.txtghichu.txtMyName = null;
			this.txtghichu.txtMyName_Edit = null;
			this.txtghichu.txtNext = null;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label5.Location = new global::System.Drawing.Point(8, 191);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(97, 21);
			this.label5.TabIndex = 431;
			this.label5.Text = "Ghi chú:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtid.BackColor = global::System.Drawing.Color.White;
			this.txtid.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtid.Location = new global::System.Drawing.Point(575, 221);
			this.txtid.Name = "txtid";
			this.txtid.Size = new global::System.Drawing.Size(89, 21);
			this.txtid.TabIndex = 610;
			this.txtid.TabStop = false;
			this.txtid.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtid.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label6.Location = new global::System.Drawing.Point(290, 162);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(165, 18);
			this.label6.TabIndex = 612;
			this.label6.Text = "Nhân viên từ chối:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtBacsi.Location = new global::System.Drawing.Point(455, 160);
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
			this.txtBacsi.Size = new global::System.Drawing.Size(209, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 613;
			this.txtBacsi.TabStop = false;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(712, 283);
			base.Controls.Add(this.txtBacsi);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.txtid);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.txtghichu);
			base.Controls.Add(this.cmdinphieu);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.dtpngaytuchoi);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.txtlydotuchoi);
			base.Controls.Add(this.txtbennhanmau);
			base.Controls.Add(this.txtbengiaomau);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.label17);
			base.Controls.Add(this.uiStatusBar1);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_BienBan_TuChoi";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Biên bản từ chối";
			base.Load += new global::System.EventHandler(this.frm_BienBan_TuChoi_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001B7E RID: 7038
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001B7F RID: 7039
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001B80 RID: 7040
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04001B81 RID: 7041
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001B82 RID: 7042
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtbengiaomau;

		// Token: 0x04001B83 RID: 7043
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtbennhanmau;

		// Token: 0x04001B84 RID: 7044
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtlydotuchoi;

		// Token: 0x04001B85 RID: 7045
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001B86 RID: 7046
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001B87 RID: 7047
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpngaytuchoi;

		// Token: 0x04001B88 RID: 7048
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001B89 RID: 7049
		private global::Janus.Windows.EditControls.UIButton cmdinphieu;

		// Token: 0x04001B8A RID: 7050
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001B8B RID: 7051
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtghichu;

		// Token: 0x04001B8C RID: 7052
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001B8D RID: 7053
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtid;

		// Token: 0x04001B8E RID: 7054
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001B8F RID: 7055
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;
	}
}
