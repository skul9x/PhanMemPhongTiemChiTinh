namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000118 RID: 280
	public partial class frm_phatthuoc_quaythuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06001DDA RID: 7642 RVA: 0x003A32B4 File Offset: 0x003A14B4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x003A32EC File Offset: 0x003A14EC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_phatthuoc_quaythuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.txtPID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromdate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtTenBN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPres_ID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.cmdcauhinh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdPhatThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.cmdKiemTraSoLuong = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuyDonThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintPres = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayPhatThuoc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label9 = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.panel7 = new global::System.Windows.Forms.Panel();
			this.label5 = new global::System.Windows.Forms.Label();
			this.radTatCa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDaXacNhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radChuaXacNhan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.grdPres = new global::Janus.Windows.GridEX.GridEX();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuThayTheLoThuoc = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdChuyenLoThuoc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.panel4.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			this.panel7.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			this.contextMenuThayTheLoThuoc.SuspendLayout();
			base.SuspendLayout();
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 713);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Esc: Thoát Form hiện tại";
			uistatusBarPanel.Width = 148;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Width = 857;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1013, 23);
			this.uiStatusBar2.TabIndex = 3;
			this.uiStatusBar2.TabStop = false;
			this.txtPID.BackColor = global::System.Drawing.Color.White;
			this.txtPID.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPID.Location = new global::System.Drawing.Point(147, 59);
			this.txtPID.MaxLength = 50;
			this.txtPID.Name = "txtPID";
			this.txtPID.Numeric = true;
			this.txtPID.Size = new global::System.Drawing.Size(129, 22);
			this.txtPID.TabIndex = 4;
			this.txtPID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label10.AutoSize = true;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(46, 63);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(95, 16);
			this.label10.TabIndex = 461;
			this.label10.Text = "Mã lượt khám:";
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(385, 31);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(129, 22);
			this.dtToDate.TabIndex = 2;
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.CustomFormat = "dd/MM/yyyy";
			this.dtFromdate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromdate.DropDownCalendar.Name = "";
			this.dtFromdate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromdate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromdate.Location = new global::System.Drawing.Point(147, 30);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.ShowUpDown = true;
			this.dtFromdate.Size = new global::System.Drawing.Size(129, 22);
			this.dtFromdate.TabIndex = 1;
			this.dtFromdate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdSearch.Location = new global::System.Drawing.Point(783, 33);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(153, 43);
			this.cmdSearch.TabIndex = 6;
			this.cmdSearch.Text = "Tìm kiếm (F3)";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(284, 63);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(97, 16);
			this.label2.TabIndex = 4;
			this.label2.Text = "Tên bệnh nhân:";
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkByDate.Location = new global::System.Drawing.Point(22, 30);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(119, 23);
			this.chkByDate.TabIndex = 0;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Ngày kê đơn từ:";
			this.txtTenBN.BackColor = global::System.Drawing.Color.White;
			this.txtTenBN.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtTenBN.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBN.Location = new global::System.Drawing.Point(385, 59);
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.Size = new global::System.Drawing.Size(357, 22);
			this.txtTenBN.TabIndex = 5;
			this.txtTenBN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPres_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPres_ID.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPres_ID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPres_ID.Location = new global::System.Drawing.Point(609, 31);
			this.txtPres_ID.Name = "txtPres_ID";
			this.txtPres_ID.Numeric = true;
			this.txtPres_ID.Size = new global::System.Drawing.Size(133, 22);
			this.txtPres_ID.TabIndex = 3;
			this.txtPres_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPres_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(520, 34);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(87, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "ID đơn thuốc:";
			this.panel4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel4.Controls.Add(this.cmdcauhinh);
			this.panel4.Controls.Add(this.cmdConfig);
			this.panel4.Controls.Add(this.label3);
			this.panel4.Controls.Add(this.txtPID);
			this.panel4.Controls.Add(this.dtToDate);
			this.panel4.Controls.Add(this.dtFromdate);
			this.panel4.Controls.Add(this.label10);
			this.panel4.Controls.Add(this.cmdSearch);
			this.panel4.Controls.Add(this.label1);
			this.panel4.Controls.Add(this.txtPres_ID);
			this.panel4.Controls.Add(this.txtTenBN);
			this.panel4.Controls.Add(this.label2);
			this.panel4.Controls.Add(this.chkByDate);
			this.panel4.Controls.Add(this.vbLine1);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(1013, 93);
			this.panel4.TabIndex = 0;
			this.panel4.TabStop = true;
			this.cmdcauhinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdcauhinh.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdcauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdcauhinh.Image");
			this.cmdcauhinh.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdcauhinh.Location = new global::System.Drawing.Point(969, 42);
			this.cmdcauhinh.Name = "cmdcauhinh";
			this.cmdcauhinh.Size = new global::System.Drawing.Size(39, 33);
			this.cmdcauhinh.TabIndex = 463;
			this.cmdcauhinh.TabStop = false;
			this.cmdcauhinh.ToolTipText = "Cấu hình máy in và khổ giấy";
			this.cmdcauhinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdcauhinh.Click += new global::System.EventHandler(this.cmdcauhinh_Click);
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(969, 3);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(39, 33);
			this.cmdConfig.TabIndex = 16;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.ToolTipText = "Cấu hình dược";
			this.cmdConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(316, 34);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(65, 16);
			this.label3.TabIndex = 462;
			this.label3.Text = "đến ngày:";
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine1.Location = new global::System.Drawing.Point(4, 4);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(962, 22);
			this.vbLine1.TabIndex = 0;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Tìm kiếm đơn thuốc bệnh nhân";
			this.cmdPhatThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPhatThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPhatThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPhatThuoc.Image");
			this.cmdPhatThuoc.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPhatThuoc.Location = new global::System.Drawing.Point(619, 10);
			this.cmdPhatThuoc.Name = "cmdPhatThuoc";
			this.cmdPhatThuoc.Size = new global::System.Drawing.Size(124, 30);
			this.cmdPhatThuoc.TabIndex = 13;
			this.cmdPhatThuoc.Text = "Phát thuốc";
			this.toolTip1.SetToolTip(this.cmdPhatThuoc, "Nhấn vào đây để thực hiện phát thuốc Bệnh nhân(Phím tắt Ctrl+S)");
			this.cmdPhatThuoc.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPhatThuoc.Click += new global::System.EventHandler(this.cmdPhatThuoc_Click);
			this.cmdKiemTraSoLuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdKiemTraSoLuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKiemTraSoLuong.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdKiemTraSoLuong.Image");
			this.cmdKiemTraSoLuong.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdKiemTraSoLuong.Location = new global::System.Drawing.Point(490, 10);
			this.cmdKiemTraSoLuong.Name = "cmdKiemTraSoLuong";
			this.cmdKiemTraSoLuong.Size = new global::System.Drawing.Size(124, 30);
			this.cmdKiemTraSoLuong.TabIndex = 12;
			this.cmdKiemTraSoLuong.Text = "Kiểm tra thuốc";
			this.toolTip1.SetToolTip(this.cmdKiemTraSoLuong, "Nhấn vào đây để kiểm tra thuốc tồn trong kho");
			this.cmdKiemTraSoLuong.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdHuyDonThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdHuyDonThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyDonThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyDonThuoc.Image");
			this.cmdHuyDonThuoc.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuyDonThuoc.Location = new global::System.Drawing.Point(748, 10);
			this.cmdHuyDonThuoc.Name = "cmdHuyDonThuoc";
			this.cmdHuyDonThuoc.Size = new global::System.Drawing.Size(124, 30);
			this.cmdHuyDonThuoc.TabIndex = 14;
			this.cmdHuyDonThuoc.Text = "Hủy phát thuốc";
			this.toolTip1.SetToolTip(this.cmdHuyDonThuoc, "Nhấn vào đây để hủy phát thuốc Bệnh nhân");
			this.cmdHuyDonThuoc.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdHuyDonThuoc.Click += new global::System.EventHandler(this.cmdHuyDonThuoc_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(877, 10);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExit.TabIndex = 15;
			this.cmdExit.Text = "Thoát";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để thoát khỏi chức năng( phím tắt Esc)");
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdPrintPres.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintPres.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdPrintPres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintPres.Image");
			this.cmdPrintPres.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrintPres.Location = new global::System.Drawing.Point(361, 10);
			this.cmdPrintPres.Name = "cmdPrintPres";
			this.cmdPrintPres.Size = new global::System.Drawing.Size(124, 30);
			this.cmdPrintPres.TabIndex = 455;
			this.cmdPrintPres.TabStop = false;
			this.cmdPrintPres.Text = "In đơn thuốc";
			this.toolTip1.SetToolTip(this.cmdPrintPres, "Nhấn vào nts này để in đơn thuốc cho bệnh nhân");
			this.cmdPrintPres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrintPres.Click += new global::System.EventHandler(this.cmdPrintPres_Click);
			this.dtNgayPhatThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayPhatThuoc.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtNgayPhatThuoc.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayPhatThuoc.DropDownCalendar.Name = "";
			this.dtNgayPhatThuoc.DropDownCalendar.Visible = false;
			this.dtNgayPhatThuoc.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayPhatThuoc.Enabled = false;
			this.dtNgayPhatThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayPhatThuoc.Location = new global::System.Drawing.Point(110, 10);
			this.dtNgayPhatThuoc.Name = "dtNgayPhatThuoc";
			this.dtNgayPhatThuoc.ShowUpDown = true;
			this.dtNgayPhatThuoc.Size = new global::System.Drawing.Size(155, 22);
			this.dtNgayPhatThuoc.TabIndex = 11;
			this.dtNgayPhatThuoc.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label9.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(5, 13);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(99, 16);
			this.label9.TabIndex = 454;
			this.label9.Text = "Ngày xác nhận:";
			this.panel3.Controls.Add(this.cmdPrintPres);
			this.panel3.Controls.Add(this.cmdExit);
			this.panel3.Controls.Add(this.label9);
			this.panel3.Controls.Add(this.cmdHuyDonThuoc);
			this.panel3.Controls.Add(this.dtNgayPhatThuoc);
			this.panel3.Controls.Add(this.cmdKiemTraSoLuong);
			this.panel3.Controls.Add(this.cmdPhatThuoc);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel3.Location = new global::System.Drawing.Point(0, 668);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(1013, 45);
			this.panel3.TabIndex = 100;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 93);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1013, 575);
			this.panel1.TabIndex = 101;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer3);
			this.splitContainer1.Size = new global::System.Drawing.Size(1013, 575);
			this.splitContainer1.SplitterDistance = 340;
			this.splitContainer1.TabIndex = 0;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.panel7);
			this.splitContainer2.Panel2.Controls.Add(this.grdPres);
			this.splitContainer2.Size = new global::System.Drawing.Size(340, 575);
			this.splitContainer2.SplitterDistance = 33;
			this.splitContainer2.TabIndex = 0;
			this.panel7.Controls.Add(this.label5);
			this.panel7.Controls.Add(this.radTatCa);
			this.panel7.Controls.Add(this.radDaXacNhan);
			this.panel7.Controls.Add(this.radChuaXacNhan);
			this.panel7.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel7.Location = new global::System.Drawing.Point(0, 0);
			this.panel7.Name = "panel7";
			this.panel7.Size = new global::System.Drawing.Size(340, 32);
			this.panel7.TabIndex = 91;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(6, 8);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(127, 15);
			this.label5.TabIndex = 17;
			this.label5.Text = "Trạng thái đơn thuốc:";
			this.radTatCa.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radTatCa.Location = new global::System.Drawing.Point(152, 4);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(60, 23);
			this.radTatCa.TabIndex = 6;
			this.radTatCa.Text = "Tất cả";
			this.radTatCa.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radDaXacNhan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radDaXacNhan.Location = new global::System.Drawing.Point(316, 4);
			this.radDaXacNhan.Name = "radDaXacNhan";
			this.radDaXacNhan.Size = new global::System.Drawing.Size(83, 23);
			this.radDaXacNhan.TabIndex = 8;
			this.radDaXacNhan.Text = "Đã phát";
			this.radDaXacNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radChuaXacNhan.Checked = true;
			this.radChuaXacNhan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radChuaXacNhan.Location = new global::System.Drawing.Point(218, 4);
			this.radChuaXacNhan.Name = "radChuaXacNhan";
			this.radChuaXacNhan.Size = new global::System.Drawing.Size(92, 23);
			this.radChuaXacNhan.TabIndex = 7;
			this.radChuaXacNhan.TabStop = true;
			this.radChuaXacNhan.Text = "Chưa phát";
			this.radChuaXacNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.grdPres.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Tìm kiếm thông tin đơn thuốc</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPres_DesignTimeLayout.LayoutString");
			this.grdPres.DesignTimeLayout = gridEXLayout;
			this.grdPres.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPres.DynamicFiltering = true;
			this.grdPres.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPres.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdPres.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPres.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPres.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdPres.GroupByBoxVisible = false;
			this.grdPres.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPres.Location = new global::System.Drawing.Point(0, 0);
			this.grdPres.Name = "grdPres";
			this.grdPres.RecordNavigator = true;
			this.grdPres.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPres.Size = new global::System.Drawing.Size(340, 538);
			this.grdPres.TabIndex = 6;
			this.grdPres.TabStop = false;
			this.grdPres.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdPres.SelectionChanged += new global::System.EventHandler(this.grdPres_SelectionChanged);
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer3.Panel1.Controls.Add(this.panel2);
			this.splitContainer3.Panel2.Controls.Add(this.grdPresDetail);
			this.splitContainer3.Size = new global::System.Drawing.Size(669, 575);
			this.splitContainer3.SplitterDistance = 34;
			this.splitContainer3.TabIndex = 0;
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.cboKho);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(669, 32);
			this.panel2.TabIndex = 460;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(14, 8);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(83, 15);
			this.label4.TabIndex = 16;
			this.label4.Text = "Kho thuốc-Vt:";
			this.cboKho.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKho.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKho.Location = new global::System.Drawing.Point(103, 3);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(554, 23);
			this.cboKho.TabIndex = 10;
			this.cboKho.Text = "Kho";
			this.cboKho.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboKho.SelectedIndexChanged += new global::System.EventHandler(this.cboKho_SelectedIndexChanged);
			this.grdPresDetail.AlternatingColors = true;
			this.grdPresDetail.ContextMenuStrip = this.contextMenuThayTheLoThuoc;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout2;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPresDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RecordNavigator = true;
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.Size = new global::System.Drawing.Size(669, 537);
			this.grdPresDetail.TabIndex = 460;
			this.grdPresDetail.TabStop = false;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UpdateMode = global::Janus.Windows.GridEX.UpdateMode.CellUpdate;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.contextMenuThayTheLoThuoc.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdChuyenLoThuoc
			});
			this.contextMenuThayTheLoThuoc.Name = "contextMenuStrip1";
			this.contextMenuThayTheLoThuoc.Size = new global::System.Drawing.Size(163, 48);
			this.cmdChuyenLoThuoc.Name = "cmdChuyenLoThuoc";
			this.cmdChuyenLoThuoc.Size = new global::System.Drawing.Size(162, 22);
			this.cmdChuyenLoThuoc.Text = "Chuyển lô thuốc";
			this.cmdChuyenLoThuoc.ToolTipText = "Chỉ được phép thế các lô cùng giá (Cùng 1 thuốc)";
			this.cmdChuyenLoThuoc.Click += new global::System.EventHandler(this.cmdChuyenLoThuoc_Click);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1013, 736);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.uiStatusBar2);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_phatthuoc_quaythuoc";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phát thuốc bệnh nhân ngoại trú";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			this.panel7.ResumeLayout(false);
			this.panel7.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).EndInit();
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			this.contextMenuThayTheLoThuoc.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400306C RID: 12396
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400306D RID: 12397
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400306E RID: 12398
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400306F RID: 12399
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBN;

		// Token: 0x04003070 RID: 12400
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPres_ID;

		// Token: 0x04003071 RID: 12401
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04003072 RID: 12402
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04003073 RID: 12403
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04003074 RID: 12404
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04003075 RID: 12405
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromdate;

		// Token: 0x04003076 RID: 12406
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPID;

		// Token: 0x04003077 RID: 12407
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04003078 RID: 12408
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04003079 RID: 12409
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x0400307A RID: 12410
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400307B RID: 12411
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400307C RID: 12412
		private global::Janus.Windows.EditControls.UIButton cmdPhatThuoc;

		// Token: 0x0400307D RID: 12413
		private global::Janus.Windows.EditControls.UIButton cmdKiemTraSoLuong;

		// Token: 0x0400307E RID: 12414
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayPhatThuoc;

		// Token: 0x0400307F RID: 12415
		private global::Janus.Windows.EditControls.UIButton cmdHuyDonThuoc;

		// Token: 0x04003080 RID: 12416
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04003081 RID: 12417
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04003082 RID: 12418
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04003083 RID: 12419
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04003084 RID: 12420
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04003085 RID: 12421
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04003086 RID: 12422
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04003087 RID: 12423
		private global::System.Windows.Forms.Panel panel7;

		// Token: 0x04003088 RID: 12424
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04003089 RID: 12425
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x0400308A RID: 12426
		private global::Janus.Windows.EditControls.UIRadioButton radDaXacNhan;

		// Token: 0x0400308B RID: 12427
		private global::Janus.Windows.EditControls.UIRadioButton radChuaXacNhan;

		// Token: 0x0400308C RID: 12428
		private global::Janus.Windows.GridEX.GridEX grdPres;

		// Token: 0x0400308D RID: 12429
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x0400308E RID: 12430
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400308F RID: 12431
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04003090 RID: 12432
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x04003091 RID: 12433
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x04003092 RID: 12434
		private global::Janus.Windows.EditControls.UIButton cmdPrintPres;

		// Token: 0x04003093 RID: 12435
		private global::Janus.Windows.EditControls.UIButton cmdcauhinh;

		// Token: 0x04003094 RID: 12436
		private global::System.Windows.Forms.ContextMenuStrip contextMenuThayTheLoThuoc;

		// Token: 0x04003095 RID: 12437
		private global::System.Windows.Forms.ToolStripMenuItem cmdChuyenLoThuoc;
	}
}
