namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AF RID: 175
	public partial class frm_PhieuTrathuocthua : global::System.Windows.Forms.Form
	{
		// Token: 0x06000E68 RID: 3688 RVA: 0x001C4820 File Offset: 0x001C2A20
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x001C4858 File Offset: 0x001C2A58
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuTrathuocthua));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemPhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdUpdatePhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXoaPhieuNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdNhapKho = new global::System.Windows.Forms.ToolStripButton();
			this.cmdHuychuyenkho = new global::System.Windows.Forms.ToolStripButton();
			this.cmdInphieu = new global::System.Windows.Forms.ToolStripButton();
			this.cmdConfig = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtKhothuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoinhan = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoitra = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.chkTheongaytra = new global::Janus.Windows.EditControls.UICheckBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.optChuaxacnhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optDaxacnhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optAll = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.dtToDate = new global::System.Windows.Forms.DateTimePicker();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtFromdate = new global::System.Windows.Forms.DateTimePicker();
			this.txtId = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdDetail = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuViewDetail = new global::System.Windows.Forms.ToolStripMenuItem();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.toolStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDetail).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 506);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: Thêm phiếu";
			uistatusBarPanel.Width = 121;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Sửa phiếu";
			uistatusBarPanel2.Width = 71;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D:Xóa phiếu";
			uistatusBarPanel3.Width = 108;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc: Thoát Form hiện tại";
			uistatusBarPanel4.Width = 147;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel5.FormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			uistatusBarPanel5.Key = "MSG";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Thông báo:";
			uistatusBarPanel5.Width = 87;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 23);
			this.uiStatusBar2.TabIndex = 4;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Font = new global::System.Drawing.Font("Segoe UI", 9f);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemPhieuNhap,
				this.cmdUpdatePhieuNhap,
				this.cmdXoaPhieuNhap,
				this.cmdNhapKho,
				this.cmdHuychuyenkho,
				this.cmdInphieu,
				this.cmdConfig,
				this.cmdExit
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1008, 39);
			this.toolStrip1.TabIndex = 5;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(107, 36);
			this.cmdThemPhieuNhap.Text = "Thêm phiếu";
			this.cmdThemPhieuNhap.Click += new global::System.EventHandler(this.cmdThemPhieuNhap_Click);
			this.cmdUpdatePhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdatePhieuNhap.Image");
			this.cmdUpdatePhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdatePhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdatePhieuNhap.Name = "cmdUpdatePhieuNhap";
			this.cmdUpdatePhieuNhap.Size = new global::System.Drawing.Size(98, 36);
			this.cmdUpdatePhieuNhap.Text = "Sửa phiếu ";
			this.cmdUpdatePhieuNhap.Click += new global::System.EventHandler(this.cmdUpdatePhieuNhap_Click);
			this.cmdXoaPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaPhieuNhap.Image");
			this.cmdXoaPhieuNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaPhieuNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaPhieuNhap.Name = "cmdXoaPhieuNhap";
			this.cmdXoaPhieuNhap.Size = new global::System.Drawing.Size(96, 36);
			this.cmdXoaPhieuNhap.Text = "Xóa phiếu";
			this.cmdXoaPhieuNhap.Click += new global::System.EventHandler(this.cmdXoaPhieuNhap_Click);
			this.cmdNhapKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapKho.Image");
			this.cmdNhapKho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNhapKho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNhapKho.Name = "cmdNhapKho";
			this.cmdNhapKho.Size = new global::System.Drawing.Size(92, 36);
			this.cmdNhapKho.Text = "Xác nhận";
			this.cmdNhapKho.Click += new global::System.EventHandler(this.cmdNhapKho_Click);
			this.cmdHuychuyenkho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuychuyenkho.Image");
			this.cmdHuychuyenkho.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdHuychuyenkho.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdHuychuyenkho.Name = "cmdHuychuyenkho";
			this.cmdHuychuyenkho.Size = new global::System.Drawing.Size(115, 36);
			this.cmdHuychuyenkho.Text = "Hủy xác nhận";
			this.cmdHuychuyenkho.Click += new global::System.EventHandler(this.cmdHuychuyenkho_Click);
			this.cmdInphieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieu.Image");
			this.cmdInphieu.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdInphieu.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInphieu.Name = "cmdInphieu";
			this.cmdInphieu.Size = new global::System.Drawing.Size(78, 36);
			this.cmdInphieu.Text = "In phiếu";
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdConfig.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(91, 36);
			this.cmdConfig.Text = "Cấu hình";
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(99, 36);
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.uiGroupBox1.Controls.Add(this.txtKhothuoc);
			this.uiGroupBox1.Controls.Add(this.txtKhoanoitru);
			this.uiGroupBox1.Controls.Add(this.txtNguoinhan);
			this.uiGroupBox1.Controls.Add(this.txtNguoitra);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.chkTheongaytra);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.optChuaxacnhan);
			this.uiGroupBox1.Controls.Add(this.optDaxacnhan);
			this.uiGroupBox1.Controls.Add(this.optAll);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
			this.uiGroupBox1.Controls.Add(this.txtId);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 128);
			this.uiGroupBox1.TabIndex = 6;
			this.uiGroupBox1.Text = "Tìm kiếm thông tin ";
			this.txtKhothuoc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhothuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhothuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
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
			this.txtKhothuoc.Location = new global::System.Drawing.Point(80, 43);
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
			this.txtKhothuoc.Size = new global::System.Drawing.Size(152, 21);
			this.txtKhothuoc.splitChar = '@';
			this.txtKhothuoc.splitCharIDAndCode = '#';
			this.txtKhothuoc.TabIndex = 4;
			this.txtKhothuoc.TakeCode = false;
			this.txtKhothuoc.txtMyCode = null;
			this.txtKhothuoc.txtMyCode_Edit = null;
			this.txtKhothuoc.txtMyID = null;
			this.txtKhothuoc.txtMyID_Edit = null;
			this.txtKhothuoc.txtMyName = null;
			this.txtKhothuoc.txtMyName_Edit = null;
			this.txtKhothuoc.txtNext = null;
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
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(308, 44);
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
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(482, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 5;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = null;
			this.txtNguoinhan._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoinhan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoinhan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoinhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoinhan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoinhan.AutoCompleteList");
			this.txtNguoinhan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoinhan.CaseSensitive = false;
			this.txtNguoinhan.CompareNoID = true;
			this.txtNguoinhan.DefaultCode = "-1";
			this.txtNguoinhan.DefaultID = "-1";
			this.txtNguoinhan.Drug_ID = null;
			this.txtNguoinhan.ExtraWidth = 0;
			this.txtNguoinhan.FillValueAfterSelect = false;
			this.txtNguoinhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoinhan.Location = new global::System.Drawing.Point(591, 18);
			this.txtNguoinhan.MaxHeight = 289;
			this.txtNguoinhan.MinTypedCharacters = 2;
			this.txtNguoinhan.MyCode = "-1";
			this.txtNguoinhan.MyID = "-1";
			this.txtNguoinhan.MyText = "";
			this.txtNguoinhan.Name = "txtNguoinhan";
			this.txtNguoinhan.RaiseEvent = true;
			this.txtNguoinhan.RaiseEventEnter = true;
			this.txtNguoinhan.RaiseEventEnterWhenEmpty = true;
			this.txtNguoinhan.SelectedIndex = -1;
			this.txtNguoinhan.Size = new global::System.Drawing.Size(199, 21);
			this.txtNguoinhan.splitChar = '@';
			this.txtNguoinhan.splitCharIDAndCode = '#';
			this.txtNguoinhan.TabIndex = 3;
			this.txtNguoinhan.TakeCode = false;
			this.txtNguoinhan.txtMyCode = null;
			this.txtNguoinhan.txtMyCode_Edit = null;
			this.txtNguoinhan.txtMyID = null;
			this.txtNguoinhan.txtMyID_Edit = null;
			this.txtNguoinhan.txtMyName = null;
			this.txtNguoinhan.txtMyName_Edit = null;
			this.txtNguoinhan.txtNext = null;
			this.txtNguoitra._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitra._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitra._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitra.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitra.AutoCompleteList");
			this.txtNguoitra.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitra.CaseSensitive = false;
			this.txtNguoitra.CompareNoID = true;
			this.txtNguoitra.DefaultCode = "-1";
			this.txtNguoitra.DefaultID = "-1";
			this.txtNguoitra.Drug_ID = null;
			this.txtNguoitra.ExtraWidth = 0;
			this.txtNguoitra.FillValueAfterSelect = false;
			this.txtNguoitra.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitra.Location = new global::System.Drawing.Point(308, 19);
			this.txtNguoitra.MaxHeight = 289;
			this.txtNguoitra.MinTypedCharacters = 2;
			this.txtNguoitra.MyCode = "-1";
			this.txtNguoitra.MyID = "-1";
			this.txtNguoitra.MyText = "";
			this.txtNguoitra.Name = "txtNguoitra";
			this.txtNguoitra.RaiseEvent = true;
			this.txtNguoitra.RaiseEventEnter = true;
			this.txtNguoitra.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitra.SelectedIndex = -1;
			this.txtNguoitra.Size = new global::System.Drawing.Size(199, 21);
			this.txtNguoitra.splitChar = '@';
			this.txtNguoitra.splitCharIDAndCode = '#';
			this.txtNguoitra.TabIndex = 2;
			this.txtNguoitra.TakeCode = false;
			this.txtNguoitra.txtMyCode = null;
			this.txtNguoitra.txtMyCode_Edit = null;
			this.txtNguoitra.txtMyID = null;
			this.txtNguoitra.txtMyID_Edit = null;
			this.txtNguoitra.txtMyName = null;
			this.txtNguoitra.txtMyName_Edit = null;
			this.txtNguoitra.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(8, 101);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(67, 15);
			this.label6.TabIndex = 20;
			this.label6.Text = "Trạng thái:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(513, 24);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(73, 15);
			this.label4.TabIndex = 19;
			this.label4.Text = "Người nhận";
			this.chkTheongaytra.Checked = true;
			this.chkTheongaytra.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTheongaytra.Location = new global::System.Drawing.Point(401, 69);
			this.chkTheongaytra.Name = "chkTheongaytra";
			this.chkTheongaytra.Size = new global::System.Drawing.Size(117, 23);
			this.chkTheongaytra.TabIndex = 10;
			this.chkTheongaytra.TabStop = false;
			this.chkTheongaytra.Text = "Theo ngày trả?";
			this.toolTip1.SetToolTip(this.chkTheongaytra, "Chọn mục này nếu muốn tìm theo ngày trả thuốc. Bỏ chọn sẽ tìm theo ngày lập phiếu");
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(242, 48);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(53, 15);
			this.label5.TabIndex = 16;
			this.label5.Text = "Khoa trả";
			this.label3.Location = new global::System.Drawing.Point(8, 49);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(67, 15);
			this.label3.TabIndex = 12;
			this.label3.Text = "Kho nhận";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.optChuaxacnhan.Location = new global::System.Drawing.Point(279, 98);
			this.optChuaxacnhan.Name = "optChuaxacnhan";
			this.optChuaxacnhan.Size = new global::System.Drawing.Size(108, 23);
			this.optChuaxacnhan.TabIndex = 13;
			this.optChuaxacnhan.Text = "Chưa trả";
			this.optDaxacnhan.Location = new global::System.Drawing.Point(169, 99);
			this.optDaxacnhan.Name = "optDaxacnhan";
			this.optDaxacnhan.Size = new global::System.Drawing.Size(104, 23);
			this.optDaxacnhan.TabIndex = 12;
			this.optDaxacnhan.Text = "Đã trả";
			this.optAll.Checked = true;
			this.optAll.Location = new global::System.Drawing.Point(81, 98);
			this.optAll.Name = "optAll";
			this.optAll.Size = new global::System.Drawing.Size(76, 23);
			this.optAll.TabIndex = 11;
			this.optAll.TabStop = true;
			this.optAll.Text = "Tất cả";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(240, 22);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(59, 15);
			this.label2.TabIndex = 7;
			this.label2.Text = "Người trả";
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(827, 20);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(169, 49);
			this.cmdSearch.TabIndex = 6;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(239, 71);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.Size = new global::System.Drawing.Size(156, 21);
			this.dtToDate.TabIndex = 9;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(7, 69);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(68, 23);
			this.chkByDate.TabIndex = 7;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.dtFromdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromdate.Location = new global::System.Drawing.Point(81, 71);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.Size = new global::System.Drawing.Size(152, 21);
			this.dtFromdate.TabIndex = 8;
			this.txtId.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtId.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtId.Location = new global::System.Drawing.Point(80, 19);
			this.txtId.Name = "txtId";
			this.txtId.Size = new global::System.Drawing.Size(152, 21);
			this.txtId.TabIndex = 1;
			this.txtId.TextChanged += new global::System.EventHandler(this.txtSoPhieu_TextChanged);
			this.txtId.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
			this.label1.Location = new global::System.Drawing.Point(8, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(67, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "Id phiếu";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 167);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 339);
			this.splitContainer1.SplitterDistance = 549;
			this.splitContainer1.TabIndex = 7;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(547, 337);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Danh sách các phiếu trả thuốc thừa";
			this.grdList.AlternatingColors = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin phiếu nhập khoa</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(541, 317);
			this.grdList.TabIndex = 3;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox4.Controls.Add(this.panel1);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(453, 337);
			this.uiGroupBox4.TabIndex = 2;
			this.uiGroupBox4.Text = "Thông tin thuốc trả lại";
			this.panel1.Controls.Add(this.grdDetail);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(3, 17);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(447, 317);
			this.panel1.TabIndex = 17;
			this.grdDetail.ContextMenuStrip = this.contextMenuStrip1;
			this.grdDetail.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdDetail_DesignTimeLayout.LayoutString");
			this.grdDetail.DesignTimeLayout = gridEXLayout2;
			this.grdDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDetail.DynamicFiltering = true;
			this.grdDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdDetail.FrozenColumns = 1;
			this.grdDetail.GroupByBoxVisible = false;
			this.grdDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdDetail.Name = "grdDetail";
			this.grdDetail.RecordNavigator = true;
			this.grdDetail.Size = new global::System.Drawing.Size(447, 317);
			this.grdDetail.TabIndex = 14;
			this.grdDetail.TabKeyBehavior = global::Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
			this.toolTip1.SetToolTip(this.grdDetail, "Nháy chuột phải để chọn xem chi tiết thuốc trả lại");
			this.grdDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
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
			this.grdChitiet.ContextMenuStrip = this.contextMenuStrip1;
			this.grdChitiet.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout3;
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
			this.grdChitiet.Size = new global::System.Drawing.Size(447, 317);
			this.grdChitiet.TabIndex = 13;
			this.grdChitiet.TabKeyBehavior = global::Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
			this.toolTip1.SetToolTip(this.grdChitiet, "Nháy chuột phải để xem số liệu tổng hợp thuốc trả lại");
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 529);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.uiStatusBar2);
			base.KeyPreview = true;
			base.Name = "frm_PhieuTrathuocthua";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý phiếu trả thuốc thừa từ Khoa nội trú về kho";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieuCapphatThuocTonghop_Load);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDetail).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001868 RID: 6248
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001869 RID: 6249
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400186A RID: 6250
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400186B RID: 6251
		private global::System.Windows.Forms.ToolStripButton cmdThemPhieuNhap;

		// Token: 0x0400186C RID: 6252
		private global::System.Windows.Forms.ToolStripButton cmdUpdatePhieuNhap;

		// Token: 0x0400186D RID: 6253
		private global::System.Windows.Forms.ToolStripButton cmdXoaPhieuNhap;

		// Token: 0x0400186E RID: 6254
		private global::System.Windows.Forms.ToolStripButton cmdNhapKho;

		// Token: 0x0400186F RID: 6255
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001870 RID: 6256
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001871 RID: 6257
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001872 RID: 6258
		private global::Janus.Windows.EditControls.UIRadioButton optChuaxacnhan;

		// Token: 0x04001873 RID: 6259
		private global::Janus.Windows.EditControls.UIRadioButton optDaxacnhan;

		// Token: 0x04001874 RID: 6260
		private global::Janus.Windows.EditControls.UIRadioButton optAll;

		// Token: 0x04001875 RID: 6261
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001876 RID: 6262
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001877 RID: 6263
		private global::System.Windows.Forms.DateTimePicker dtToDate;

		// Token: 0x04001878 RID: 6264
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001879 RID: 6265
		private global::System.Windows.Forms.DateTimePicker dtFromdate;

		// Token: 0x0400187A RID: 6266
		private global::Janus.Windows.GridEX.EditControls.EditBox txtId;

		// Token: 0x0400187B RID: 6267
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400187C RID: 6268
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400187D RID: 6269
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400187E RID: 6270
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x0400187F RID: 6271
		private global::System.Windows.Forms.ToolStripButton cmdHuychuyenkho;

		// Token: 0x04001880 RID: 6272
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001881 RID: 6273
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001882 RID: 6274
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001883 RID: 6275
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04001884 RID: 6276
		private global::Janus.Windows.GridEX.GridEX grdDetail;

		// Token: 0x04001885 RID: 6277
		private global::Janus.Windows.EditControls.UICheckBox chkTheongaytra;

		// Token: 0x04001886 RID: 6278
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001887 RID: 6279
		private global::System.Windows.Forms.ToolStripMenuItem mnuViewDetail;

		// Token: 0x04001888 RID: 6280
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001889 RID: 6281
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400188A RID: 6282
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400188B RID: 6283
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhothuoc;

		// Token: 0x0400188C RID: 6284
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x0400188D RID: 6285
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoinhan;

		// Token: 0x0400188E RID: 6286
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitra;

		// Token: 0x0400188F RID: 6287
		private global::System.Windows.Forms.ToolStripButton cmdConfig;

		// Token: 0x04001890 RID: 6288
		private global::System.Windows.Forms.ToolStripButton cmdInphieu;
	}
}
