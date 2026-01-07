namespace VMS.HIS.KN.QuanlyMauKiemnghiem
{
	// Token: 0x0200000E RID: 14
	public partial class FrmQuanlyKetquaMaukiemnghiem : global::System.Windows.Forms.Form
	{
		// Token: 0x06000108 RID: 264 RVA: 0x0001A63C File Offset: 0x0001883C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0001A674 File Offset: 0x00018874
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KN.QuanlyMauKiemnghiem.FrmQuanlyKetquaMaukiemnghiem));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout grdDetail_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdNhanmau = new global::System.Windows.Forms.ToolStripButton();
			this.cmdNhapKQ = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXacnhanKQ = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.optDaXacnhanKQ = new global::System.Windows.Forms.RadioButton();
			this.optDanhapKQ = new global::System.Windows.Forms.RadioButton();
			this.optChuacoKQ = new global::System.Windows.Forms.RadioButton();
			this.optAll = new global::System.Windows.Forms.RadioButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtMauKn = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtDichvuKn = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtmTo = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtmFrom = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::System.Windows.Forms.CheckBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdDetail = new global::Janus.Windows.GridEX.GridEX();
			this.toolStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDetail).BeginInit();
			base.SuspendLayout();
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNhanmau,
				this.cmdNhapKQ,
				this.cmdXacnhanKQ,
				this.cmdExit
			});
			this.toolStrip1.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1086, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdNhanmau.Image = (global::System.Drawing.Image)resources.GetObject("cmdNhanmau.Image");
			this.cmdNhanmau.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhanmau.Name = "cmdNhanmau";
			this.cmdNhanmau.Size = new global::System.Drawing.Size(92, 22);
			this.cmdNhanmau.Tag = "0";
			this.cmdNhanmau.Text = "Nhận mẫu";
			this.cmdNhapKQ.Image = (global::System.Drawing.Image)resources.GetObject("cmdNhapKQ.Image");
			this.cmdNhapKQ.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKQ.Name = "cmdNhapKQ";
			this.cmdNhapKQ.Size = new global::System.Drawing.Size(112, 22);
			this.cmdNhapKQ.Text = "Nhập kết quả";
			this.cmdXacnhanKQ.Image = (global::System.Drawing.Image)resources.GetObject("cmdXacnhanKQ.Image");
			this.cmdXacnhanKQ.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXacnhanKQ.Name = "cmdXacnhanKQ";
			this.cmdXacnhanKQ.Size = new global::System.Drawing.Size(138, 22);
			this.cmdXacnhanKQ.Tag = "0";
			this.cmdXacnhanKQ.Text = "Xác nhận kết quả";
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)resources.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(65, 22);
			this.cmdExit.Text = "Thoát";
			this.cmdExit.ToolTipText = "Nhấn nút này để thoát khỏi chức năng ";
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 713);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uiStatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel.Key = "";
			uiStatusBarPanel.ProgressBarValue = 0;
			uiStatusBarPanel.Text = "Ctrl+N: Nhập kết quả";
			uiStatusBarPanel.Width = 129;
			uiStatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel2.Key = "";
			uiStatusBarPanel2.ProgressBarValue = 0;
			uiStatusBarPanel2.Text = "Ctrl+X: Xác nhận kết quả";
			uiStatusBarPanel2.Width = 148;
			uiStatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel3.Key = "";
			uiStatusBarPanel3.ProgressBarValue = 0;
			uiStatusBarPanel3.Text = "Esc: Thoát Form";
			uiStatusBarPanel3.Width = 105;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uiStatusBarPanel,
				uiStatusBarPanel2,
				uiStatusBarPanel3
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1086, 27);
			this.uiStatusBar1.TabIndex = 7;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiGroupBox1.Controls.Add(this.optDaXacnhanKQ);
			this.uiGroupBox1.Controls.Add(this.optDanhapKQ);
			this.uiGroupBox1.Controls.Add(this.optChuacoKQ);
			this.uiGroupBox1.Controls.Add(this.optAll);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.txtMauKn);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtDichvuKn);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtPatient_ID);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.dtmTo);
			this.uiGroupBox1.Controls.Add(this.dtmFrom);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.Label1);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 25);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1086, 123);
			this.uiGroupBox1.TabIndex = 1;
			this.optDaXacnhanKQ.AutoSize = true;
			this.optDaXacnhanKQ.Location = new global::System.Drawing.Point(551, 97);
			this.optDaXacnhanKQ.Name = "optDaXacnhanKQ";
			this.optDaXacnhanKQ.Size = new global::System.Drawing.Size(156, 20);
			this.optDaXacnhanKQ.TabIndex = 608;
			this.optDaXacnhanKQ.Text = "Đã xác nhận kết quả";
			this.optDaXacnhanKQ.UseVisualStyleBackColor = true;
			this.optDanhapKQ.AutoSize = true;
			this.optDanhapKQ.Location = new global::System.Drawing.Point(373, 97);
			this.optDanhapKQ.Name = "optDanhapKQ";
			this.optDanhapKQ.Size = new global::System.Drawing.Size(131, 20);
			this.optDanhapKQ.TabIndex = 607;
			this.optDanhapKQ.Text = "Đã nhập kết quả";
			this.optDanhapKQ.UseVisualStyleBackColor = true;
			this.optChuacoKQ.AutoSize = true;
			this.optChuacoKQ.Location = new global::System.Drawing.Point(222, 96);
			this.optChuacoKQ.Name = "optChuacoKQ";
			this.optChuacoKQ.Size = new global::System.Drawing.Size(131, 20);
			this.optChuacoKQ.TabIndex = 606;
			this.optChuacoKQ.Text = "Chưa có kết quả";
			this.optChuacoKQ.UseVisualStyleBackColor = true;
			this.optAll.AutoSize = true;
			this.optAll.Checked = true;
			this.optAll.Location = new global::System.Drawing.Point(137, 96);
			this.optAll.Name = "optAll";
			this.optAll.Size = new global::System.Drawing.Size(66, 20);
			this.optAll.TabIndex = 605;
			this.optAll.TabStop = true;
			this.optAll.Text = "Tất cả";
			this.optAll.UseVisualStyleBackColor = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(12, 98);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(119, 17);
			this.label7.TabIndex = 604;
			this.label7.Text = "Trạng thái:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Black;
			this.label6.Location = new global::System.Drawing.Point(460, 72);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(85, 17);
			this.label6.TabIndex = 603;
			this.label6.Text = "Mẫu KN:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMauKn._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtMauKn._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKn._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMauKn.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMauKn.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtMauKn.AutoCompleteList");
			this.txtMauKn.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMauKn.CaseSensitive = false;
			this.txtMauKn.CompareNoID = true;
			this.txtMauKn.DefaultCode = "-1";
			this.txtMauKn.DefaultID = "-1";
			this.txtMauKn.Drug_ID = null;
			this.txtMauKn.ExtraWidth = 0;
			this.txtMauKn.FillValueAfterSelect = false;
			this.txtMauKn.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKn.Location = new global::System.Drawing.Point(551, 69);
			this.txtMauKn.MaxHeight = 289;
			this.txtMauKn.MinTypedCharacters = 2;
			this.txtMauKn.MyCode = "-1";
			this.txtMauKn.MyID = "-1";
			this.txtMauKn.MyText = "";
			this.txtMauKn.Name = "txtMauKn";
			this.txtMauKn.RaiseEvent = true;
			this.txtMauKn.RaiseEventEnter = true;
			this.txtMauKn.RaiseEventEnterWhenEmpty = true;
			this.txtMauKn.SelectedIndex = -1;
			this.txtMauKn.Size = new global::System.Drawing.Size(369, 21);
			this.txtMauKn.splitChar = '@';
			this.txtMauKn.splitCharIDAndCode = '#';
			this.txtMauKn.TabIndex = 602;
			this.txtMauKn.TakeCode = false;
			this.txtMauKn.txtMyCode = null;
			this.txtMauKn.txtMyCode_Edit = null;
			this.txtMauKn.txtMyID = null;
			this.txtMauKn.txtMyID_Edit = null;
			this.txtMauKn.txtMyName = null;
			this.txtMauKn.txtMyName_Edit = null;
			this.txtMauKn.txtNext = null;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(12, 72);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(119, 17);
			this.label5.TabIndex = 601;
			this.label5.Text = "Dịch vụ KN:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDichvuKn._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDichvuKn._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvuKn._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDichvuKn.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtDichvuKn.AutoCompleteList");
			this.txtDichvuKn.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDichvuKn.CaseSensitive = false;
			this.txtDichvuKn.CompareNoID = true;
			this.txtDichvuKn.DefaultCode = "-1";
			this.txtDichvuKn.DefaultID = "-1";
			this.txtDichvuKn.Drug_ID = null;
			this.txtDichvuKn.ExtraWidth = 0;
			this.txtDichvuKn.FillValueAfterSelect = false;
			this.txtDichvuKn.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvuKn.Location = new global::System.Drawing.Point(137, 69);
			this.txtDichvuKn.MaxHeight = 289;
			this.txtDichvuKn.MinTypedCharacters = 2;
			this.txtDichvuKn.MyCode = "-1";
			this.txtDichvuKn.MyID = "-1";
			this.txtDichvuKn.MyText = "";
			this.txtDichvuKn.Name = "txtDichvuKn";
			this.txtDichvuKn.RaiseEvent = true;
			this.txtDichvuKn.RaiseEventEnter = true;
			this.txtDichvuKn.RaiseEventEnterWhenEmpty = true;
			this.txtDichvuKn.SelectedIndex = -1;
			this.txtDichvuKn.Size = new global::System.Drawing.Size(313, 21);
			this.txtDichvuKn.splitChar = '@';
			this.txtDichvuKn.splitCharIDAndCode = '#';
			this.txtDichvuKn.TabIndex = 600;
			this.txtDichvuKn.TakeCode = false;
			this.txtDichvuKn.txtMyCode = null;
			this.txtDichvuKn.txtMyCode_Edit = null;
			this.txtDichvuKn.txtMyID = null;
			this.txtDichvuKn.txtMyID_Edit = null;
			this.txtDichvuKn.txtMyName = null;
			this.txtDichvuKn.txtMyName_Edit = null;
			this.txtDichvuKn.txtNext = null;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(631, 18);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(68, 15);
			this.label4.TabIndex = 518;
			this.label4.Text = "Mã đăng ký";
			this.txtPatientCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPatientCode.BackColor = global::System.Drawing.Color.White;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(714, 14);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.Size = new global::System.Drawing.Size(206, 21);
			this.txtPatientCode.TabIndex = 3;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(457, 18);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(88, 15);
			this.label2.TabIndex = 516;
			this.label2.Text = "ID Khách hàng";
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(551, 14);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.Numeric = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(76, 21);
			this.txtPatient_ID.TabIndex = 2;
			this.txtPatient_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(137, 40);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new global::System.Drawing.Size(783, 23);
			this.txtPatientName.TabIndex = 4;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Black;
			this.label3.Location = new global::System.Drawing.Point(28, 46);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(103, 15);
			this.label3.TabIndex = 511;
			this.label3.Text = "Tên Khách hàng :";
			this.dtmTo.CustomFormat = "dd/MM/yyyy";
			this.dtmTo.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmTo.DropDownCalendar.Name = "";
			this.dtmTo.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtmTo.Location = new global::System.Drawing.Point(320, 15);
			this.dtmTo.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmTo.Name = "dtmTo";
			this.dtmTo.ShowUpDown = true;
			this.dtmTo.Size = new global::System.Drawing.Size(130, 23);
			this.dtmTo.TabIndex = 1;
			this.dtmTo.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmTo.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtmFrom.CustomFormat = "dd/MM/yyyy";
			this.dtmFrom.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmFrom.DropDownCalendar.Name = "";
			this.dtmFrom.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtmFrom.Location = new global::System.Drawing.Point(137, 15);
			this.dtmFrom.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmFrom.Name = "dtmFrom";
			this.dtmFrom.ShowUpDown = true;
			this.dtmFrom.Size = new global::System.Drawing.Size(117, 23);
			this.dtmFrom.TabIndex = 0;
			this.dtmFrom.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmFrom.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.chkByDate.AutoSize = true;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(32, 15);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(99, 20);
			this.chkByDate.TabIndex = 241;
			this.chkByDate.Text = "Ngày nhận:";
			this.chkByDate.UseVisualStyleBackColor = true;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.Black;
			this.Label1.Location = new global::System.Drawing.Point(260, 20);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(59, 15);
			this.Label1.TabIndex = 240;
			this.Label1.Text = "Đến ngày";
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)resources.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(932, 29);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(148, 51);
			this.cmdTimKiem.TabIndex = 6;
			this.cmdTimKiem.Text = "Tìm kiếm (F3)";
			this.cmdTimKiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.errorProvider1.ContainerControl = this;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.panel2.Controls.Add(this.grdDetail);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 148);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1086, 565);
			this.panel2.TabIndex = 548;
			this.grdDetail.BackColor = global::System.Drawing.Color.Silver;
			this.grdDetail.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Tổng:|Của</RecordNavigator></LocalizableData>";
			grdDetail_DesignTimeLayout.LayoutString = resources.GetString("grdDetail_DesignTimeLayout.LayoutString");
			this.grdDetail.DesignTimeLayout = grdDetail_DesignTimeLayout;
			this.grdDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdDetail.GroupByBoxVisible = false;
			this.grdDetail.GroupRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdDetail.Name = "grdDetail";
			this.grdDetail.RecordNavigator = true;
			this.grdDetail.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdDetail.Size = new global::System.Drawing.Size(1086, 565);
			this.grdDetail.TabIndex = 510;
			this.grdDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1086, 740);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmQuanlyKetquaMaukiemnghiem";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý kết quả kiểm nghiệm";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDetail).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000139 RID: 313
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400013A RID: 314
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400013B RID: 315
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400013C RID: 316
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x0400013D RID: 317
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x0400013E RID: 318
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmTo;

		// Token: 0x0400013F RID: 319
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmFrom;

		// Token: 0x04000140 RID: 320
		private global::System.Windows.Forms.CheckBox chkByDate;

		// Token: 0x04000141 RID: 321
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04000142 RID: 322
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04000143 RID: 323
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04000144 RID: 324
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04000145 RID: 325
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPatientCode;

		// Token: 0x04000146 RID: 326
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x04000147 RID: 327
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPatient_ID;

		// Token: 0x04000148 RID: 328
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04000149 RID: 329
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x0400014A RID: 330
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400014B RID: 331
		private global::System.Windows.Forms.ToolStripButton cmdNhapKQ;

		// Token: 0x0400014C RID: 332
		private global::System.Windows.Forms.ToolStripButton cmdXacnhanKQ;

		// Token: 0x0400014D RID: 333
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400014E RID: 334
		private global::Janus.Windows.GridEX.GridEX grdDetail;

		// Token: 0x0400014F RID: 335
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000150 RID: 336
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtMauKn;

		// Token: 0x04000151 RID: 337
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000152 RID: 338
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtDichvuKn;

		// Token: 0x04000153 RID: 339
		private global::System.Windows.Forms.RadioButton optDaXacnhanKQ;

		// Token: 0x04000154 RID: 340
		private global::System.Windows.Forms.RadioButton optDanhapKQ;

		// Token: 0x04000155 RID: 341
		private global::System.Windows.Forms.RadioButton optChuacoKQ;

		// Token: 0x04000156 RID: 342
		private global::System.Windows.Forms.RadioButton optAll;

		// Token: 0x04000157 RID: 343
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000158 RID: 344
		private global::System.Windows.Forms.ToolStripButton cmdNhanmau;
	}
}
