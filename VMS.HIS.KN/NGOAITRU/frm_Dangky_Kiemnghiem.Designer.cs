namespace VMS.HIS.KN.NGOAITRU
{
	// Token: 0x02000009 RID: 9
	public partial class frm_Dangky_Kiemnghiem : global::System.Windows.Forms.Form
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00014F54 File Offset: 0x00013154
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00014F8C File Offset: 0x0001318C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KN.NGOAITRU.frm_Dangky_Kiemnghiem));
			global::Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemMoiBN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.chkTudongthemmoi = new global::System.Windows.Forms.CheckBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.lblHoten = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblMaKH = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdThemmoiDiachinh = new global::Janus.Windows.EditControls.UIButton();
			this.lblDiachiBN = new global::System.Windows.Forms.Label();
			this.ctxBOD = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuBOD = new global::System.Windows.Forms.ToolStripMenuItem();
			this.txtEmail = new global::System.Windows.Forms.TextBox();
			this.txtMaBN = new global::System.Windows.Forms.TextBox();
			this.txtMaLankham = new global::System.Windows.Forms.TextBox();
			this.txtSolankham = new global::System.Windows.Forms.TextBox();
			this.pnlMain = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtyeucaukhac = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkuutien = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtTenKH = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.chkSosanh = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkEmail = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkMail = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkFax = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkPhongchuyenmon = new global::Janus.Windows.EditControls.UICheckBox();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtFax = new global::System.Windows.Forms.TextBox();
			this.txtSoDT = new global::System.Windows.Forms.TextBox();
			this.txtNguoiLienhe = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.pnlTieuDe = new global::System.Windows.Forms.Panel();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.lblDoituongKCB = new global::System.Windows.Forms.Label();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.txtDiachi = new global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.ctxBOD.SuspendLayout();
			this.pnlMain.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel1.SuspendLayout();
			this.pnlTieuDe.SuspendLayout();
			this.pnlBottom.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 455);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uiStatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uiStatusBarPanel.Key = "";
			uiStatusBarPanel.ProgressBarValue = 0;
			uiStatusBarPanel.Text = "Ctrl+N: Thêm mới BN";
			uiStatusBarPanel.Width = 133;
			uiStatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel2.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uiStatusBarPanel2.Key = "";
			uiStatusBarPanel2.ProgressBarValue = 0;
			uiStatusBarPanel2.Text = "Ctrl+S: Lưu lại";
			uiStatusBarPanel2.Width = 93;
			uiStatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel3.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uiStatusBarPanel3.Key = "";
			uiStatusBarPanel3.ProgressBarValue = 0;
			uiStatusBarPanel3.Text = "Esc: Thoát Form";
			uiStatusBarPanel3.Width = 105;
			uiStatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uiStatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uiStatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uiStatusBarPanel4.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			uiStatusBarPanel4.Key = "MSG";
			uiStatusBarPanel4.ProgressBarValue = 0;
			uiStatusBarPanel4.Text = "Thông báo:";
			uiStatusBarPanel4.Width = 77;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uiStatusBarPanel,
				uiStatusBarPanel2,
				uiStatusBarPanel3,
				uiStatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(784, 23);
			this.uiStatusBar1.TabIndex = 23;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiGroupBox2.Controls.Add(this.cmdConfig);
			this.uiGroupBox2.Controls.Add(this.cmdThemMoiBN);
			this.uiGroupBox2.Controls.Add(this.cmdSave);
			this.uiGroupBox2.Controls.Add(this.chkTudongthemmoi);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 1);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(784, 53);
			this.uiGroupBox2.TabIndex = 2;
			this.uiGroupBox2.Text = "Chức năng";
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)resources.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(738, 12);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(43, 34);
			this.cmdConfig.TabIndex = 22;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdThemMoiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemMoiBN.Image = (global::System.Drawing.Image)resources.GetObject("cmdThemMoiBN.Image");
			this.cmdThemMoiBN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThemMoiBN.Location = new global::System.Drawing.Point(268, 13);
			this.cmdThemMoiBN.Name = "cmdThemMoiBN";
			this.cmdThemMoiBN.Size = new global::System.Drawing.Size(136, 34);
			this.cmdThemMoiBN.TabIndex = 20;
			this.cmdThemMoiBN.Text = "Thêm mới";
			this.cmdThemMoiBN.ToolTipText = "Nhấn vào đây để thêm mới Khách hàng";
			this.cmdThemMoiBN.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdThemMoiBN.Click += new global::System.EventHandler(this.cmdThemMoiBN_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)resources.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(407, 13);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(145, 34);
			this.cmdSave.TabIndex = 19;
			this.cmdSave.Text = "Ghi (Ctrl+S)";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.chkTudongthemmoi.AutoSize = true;
			this.chkTudongthemmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudongthemmoi.Location = new global::System.Drawing.Point(7, 27);
			this.chkTudongthemmoi.Name = "chkTudongthemmoi";
			this.chkTudongthemmoi.Size = new global::System.Drawing.Size(177, 19);
			this.chkTudongthemmoi.TabIndex = 21;
			this.chkTudongthemmoi.TabStop = false;
			this.chkTudongthemmoi.Text = "Tự động thêm mới liên tục?";
			this.chkTudongthemmoi.UseVisualStyleBackColor = true;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(370, 211);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(56, 21);
			this.label22.TabIndex = 445;
			this.label22.Text = "Email:";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label14.Location = new global::System.Drawing.Point(296, 102);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(94, 21);
			this.label14.TabIndex = 412;
			this.label14.Text = "Lần đăng ký:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(63, 182);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(98, 21);
			this.label9.TabIndex = 401;
			this.label9.Text = "Điện thoại:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblHoten.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblHoten.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblHoten.Location = new global::System.Drawing.Point(53, 128);
			this.lblHoten.Name = "lblHoten";
			this.lblHoten.Size = new global::System.Drawing.Size(108, 21);
			this.lblHoten.TabIndex = 387;
			this.lblHoten.Text = "Tên Khách hàng :";
			this.lblHoten.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label3.Location = new global::System.Drawing.Point(51, 100);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(110, 21);
			this.label3.TabIndex = 385;
			this.label3.Text = "Ngày đăng ký:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtCreateDate.Location = new global::System.Drawing.Point(164, 102);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtCreateDate.TabIndex = 4;
			this.dtCreateDate.TabStop = false;
			this.dtCreateDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtCreateDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label2.Location = new global::System.Drawing.Point(283, 73);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(107, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "Mã đăng ký :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMaKH.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMaKH.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblMaKH.Location = new global::System.Drawing.Point(54, 73);
			this.lblMaKH.Name = "lblMaKH";
			this.lblMaKH.Size = new global::System.Drawing.Size(107, 21);
			this.lblMaKH.TabIndex = 0;
			this.lblMaKH.Text = "ID Khách hàng :";
			this.lblMaKH.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdThemmoiDiachinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemmoiDiachinh.Image = (global::System.Drawing.Image)resources.GetObject("cmdThemmoiDiachinh.Image");
			this.cmdThemmoiDiachinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThemmoiDiachinh.Location = new global::System.Drawing.Point(743, 153);
			this.cmdThemmoiDiachinh.Name = "cmdThemmoiDiachinh";
			this.cmdThemmoiDiachinh.Size = new global::System.Drawing.Size(25, 25);
			this.cmdThemmoiDiachinh.TabIndex = 610;
			this.cmdThemmoiDiachinh.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdThemmoiDiachinh, "Thêm mới địa chính");
			this.cmdThemmoiDiachinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.lblDiachiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBN.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblDiachiBN.Location = new global::System.Drawing.Point(53, 155);
			this.lblDiachiBN.Name = "lblDiachiBN";
			this.lblDiachiBN.Size = new global::System.Drawing.Size(108, 21);
			this.lblDiachiBN.TabIndex = 583;
			this.lblDiachiBN.Text = "Địa chỉ:";
			this.lblDiachiBN.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.ctxBOD.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuBOD
			});
			this.ctxBOD.Name = "ctxBOD";
			this.ctxBOD.Size = new global::System.Drawing.Size(219, 26);
			this.mnuBOD.CheckOnClick = true;
			this.mnuBOD.Name = "mnuBOD";
			this.mnuBOD.Size = new global::System.Drawing.Size(218, 22);
			this.mnuBOD.Text = "Nhập ngày tháng năm sinh";
			this.txtEmail.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtEmail.Location = new global::System.Drawing.Point(431, 211);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new global::System.Drawing.Size(308, 20);
			this.txtEmail.TabIndex = 12;
			this.txtMaBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBN.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaBN.Location = new global::System.Drawing.Point(164, 73);
			this.txtMaBN.MaxLength = 10;
			this.txtMaBN.Name = "txtMaBN";
			this.txtMaBN.Size = new global::System.Drawing.Size(112, 21);
			this.txtMaBN.TabIndex = 0;
			this.txtMaBN.TabStop = false;
			this.txtMaBN.Text = "123456";
			this.txtMaBN.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaLankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaLankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaLankham.Location = new global::System.Drawing.Point(396, 73);
			this.txtMaLankham.MaxLength = 8;
			this.txtMaLankham.Name = "txtMaLankham";
			this.txtMaLankham.Size = new global::System.Drawing.Size(133, 21);
			this.txtMaLankham.TabIndex = 1;
			this.txtMaLankham.TabStop = false;
			this.txtMaLankham.Text = "14000001";
			this.txtMaLankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSolankham.BackColor = global::System.Drawing.Color.White;
			this.txtSolankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSolankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtSolankham.Location = new global::System.Drawing.Point(396, 101);
			this.txtSolankham.MaxLength = 8;
			this.txtSolankham.Name = "txtSolankham";
			this.txtSolankham.ReadOnly = true;
			this.txtSolankham.Size = new global::System.Drawing.Size(133, 21);
			this.txtSolankham.TabIndex = 2;
			this.txtSolankham.TabStop = false;
			this.txtSolankham.Text = "2";
			this.txtSolankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.pnlMain.Controls.Add(this.panel2);
			this.pnlMain.Controls.Add(this.pnlBottom);
			this.pnlMain.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlMain.Location = new global::System.Drawing.Point(0, 0);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new global::System.Drawing.Size(784, 455);
			this.pnlMain.TabIndex = 595;
			this.panel2.Controls.Add(this.label1);
			this.panel2.Controls.Add(this.txtyeucaukhac);
			this.panel2.Controls.Add(this.chkuutien);
			this.panel2.Controls.Add(this.txtTenKH);
			this.panel2.Controls.Add(this.txtMotathem);
			this.panel2.Controls.Add(this.label6);
			this.panel2.Controls.Add(this.chkSosanh);
			this.panel2.Controls.Add(this.chkEmail);
			this.panel2.Controls.Add(this.chkMail);
			this.panel2.Controls.Add(this.chkFax);
			this.panel2.Controls.Add(this.chkPhongchuyenmon);
			this.panel2.Controls.Add(this.vbLine2);
			this.panel2.Controls.Add(this.label5);
			this.panel2.Controls.Add(this.txtFax);
			this.panel2.Controls.Add(this.cmdThemmoiDiachinh);
			this.panel2.Controls.Add(this.txtSoDT);
			this.panel2.Controls.Add(this.txtNguoiLienhe);
			this.panel2.Controls.Add(this.label22);
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.txtEmail);
			this.panel2.Controls.Add(this.dtpInputDate);
			this.panel2.Controls.Add(this.panel1);
			this.panel2.Controls.Add(this.vbLine1);
			this.panel2.Controls.Add(this.label14);
			this.panel2.Controls.Add(this.txtSolankham);
			this.panel2.Controls.Add(this.lblHoten);
			this.panel2.Controls.Add(this.lblDiachiBN);
			this.panel2.Controls.Add(this.txtMaLankham);
			this.panel2.Controls.Add(this.label9);
			this.panel2.Controls.Add(this.txtMaBN);
			this.panel2.Controls.Add(this.txtDiachi);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.lblMaKH);
			this.panel2.Controls.Add(this.dtCreateDate);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(784, 401);
			this.panel2.TabIndex = 600;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(37, 240);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(124, 15);
			this.label1.TabIndex = 623;
			this.label1.Text = "Mô tả thêm:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtyeucaukhac.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtyeucaukhac.Location = new global::System.Drawing.Point(164, 356);
			this.txtyeucaukhac.Name = "txtyeucaukhac";
			this.txtyeucaukhac.Size = new global::System.Drawing.Size(575, 21);
			this.txtyeucaukhac.TabIndex = 622;
			this.txtyeucaukhac.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.chkuutien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkuutien.ForeColor = global::System.Drawing.Color.Black;
			this.chkuutien.Location = new global::System.Drawing.Point(627, 71);
			this.chkuutien.Name = "chkuutien";
			this.chkuutien.Size = new global::System.Drawing.Size(133, 23);
			this.chkuutien.TabIndex = 621;
			this.chkuutien.Text = "Ưu tiên?";
			this.chkuutien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtTenKH._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtTenKH._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenKH._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTenKH.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtTenKH.AutoCompleteList");
			this.txtTenKH.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenKH.CaseSensitive = false;
			this.txtTenKH.CompareNoID = true;
			this.txtTenKH.DefaultCode = "-1";
			this.txtTenKH.DefaultID = "-1";
			this.txtTenKH.Drug_ID = null;
			this.txtTenKH.ExtraWidth = 0;
			this.txtTenKH.FillValueAfterSelect = false;
			this.txtTenKH.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenKH.LOAI_DANHMUC = "KHKIEMNGHIEM";
			this.txtTenKH.Location = new global::System.Drawing.Point(164, 129);
			this.txtTenKH.MaxHeight = -1;
			this.txtTenKH.MinTypedCharacters = 2;
			this.txtTenKH.MyCode = "-1";
			this.txtTenKH.MyID = "-1";
			this.txtTenKH.Name = "txtTenKH";
			this.txtTenKH.RaiseEvent = false;
			this.txtTenKH.RaiseEventEnter = false;
			this.txtTenKH.RaiseEventEnterWhenEmpty = false;
			this.txtTenKH.SelectedIndex = -1;
			this.txtTenKH.Size = new global::System.Drawing.Size(575, 21);
			this.txtTenKH.splitChar = '@';
			this.txtTenKH.splitCharIDAndCode = '#';
			this.txtTenKH.TabIndex = 7;
			this.txtTenKH.TabStop = false;
			this.txtTenKH.TakeCode = false;
			this.txtTenKH.txtMyCode = null;
			this.txtTenKH.txtMyCode_Edit = null;
			this.txtTenKH.txtMyID = null;
			this.txtTenKH.txtMyID_Edit = null;
			this.txtTenKH.txtMyName = null;
			this.txtTenKH.txtMyName_Edit = null;
			this.txtTenKH.txtNext = null;
			this.txtTenKH.Leave += new global::System.EventHandler(this.txtTenKH_Leave);
			this.txtMotathem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMotathem.Location = new global::System.Drawing.Point(164, 237);
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.Size = new global::System.Drawing.Size(575, 21);
			this.txtMotathem.TabIndex = 18;
			this.txtMotathem.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(3, 360);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(124, 15);
			this.label6.TabIndex = 620;
			this.label6.Text = "Các yêu cầu khác:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkSosanh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSosanh.ForeColor = global::System.Drawing.Color.Black;
			this.chkSosanh.Location = new global::System.Drawing.Point(164, 327);
			this.chkSosanh.Name = "chkSosanh";
			this.chkSosanh.Size = new global::System.Drawing.Size(400, 23);
			this.chkSosanh.TabIndex = 17;
			this.chkSosanh.Text = "So sánh kết quả thử nghiệm với QCVN hoặc Quyết định của Bộ Y tế?";
			this.chkSosanh.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkEmail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkEmail.ForeColor = global::System.Drawing.Color.Black;
			this.chkEmail.Location = new global::System.Drawing.Point(535, 298);
			this.chkEmail.Name = "chkEmail";
			this.chkEmail.Size = new global::System.Drawing.Size(68, 23);
			this.chkEmail.TabIndex = 16;
			this.chkEmail.Text = "Email?";
			this.chkEmail.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkMail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMail.ForeColor = global::System.Drawing.Color.Black;
			this.chkMail.Location = new global::System.Drawing.Point(438, 298);
			this.chkMail.Name = "chkMail";
			this.chkMail.Size = new global::System.Drawing.Size(91, 23);
			this.chkMail.TabIndex = 15;
			this.chkMail.Text = "Gửi thư?";
			this.chkMail.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkFax.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkFax.ForeColor = global::System.Drawing.Color.Black;
			this.chkFax.Location = new global::System.Drawing.Point(334, 298);
			this.chkFax.Name = "chkFax";
			this.chkFax.Size = new global::System.Drawing.Size(98, 23);
			this.chkFax.TabIndex = 14;
			this.chkFax.Text = "Fax trước?";
			this.chkFax.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkPhongchuyenmon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPhongchuyenmon.ForeColor = global::System.Drawing.Color.Black;
			this.chkPhongchuyenmon.Location = new global::System.Drawing.Point(164, 298);
			this.chkPhongchuyenmon.Name = "chkPhongchuyenmon";
			this.chkPhongchuyenmon.Size = new global::System.Drawing.Size(168, 23);
			this.chkPhongchuyenmon.TabIndex = 13;
			this.chkPhongchuyenmon.Text = "Tại Phòng Chuyên môn?";
			this.chkPhongchuyenmon.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(5, 271);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(775, 20);
			this.vbLine2.TabIndex = 619;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "YÊU CẦU CỦA KHÁCH HÀNG KHI TRẢ LỜI KẾT QUẢ XÉT NGHIỆM";
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(105, 209);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(56, 21);
			this.label5.TabIndex = 612;
			this.label5.Text = "Fax:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtFax.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFax.Location = new global::System.Drawing.Point(164, 209);
			this.txtFax.Name = "txtFax";
			this.txtFax.Size = new global::System.Drawing.Size(153, 20);
			this.txtFax.TabIndex = 11;
			this.txtSoDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoDT.Location = new global::System.Drawing.Point(164, 183);
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.Size = new global::System.Drawing.Size(153, 20);
			this.txtSoDT.TabIndex = 9;
			this.txtNguoiLienhe.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoiLienhe.Location = new global::System.Drawing.Point(431, 184);
			this.txtNguoiLienhe.Name = "txtNguoiLienhe";
			this.txtNguoiLienhe.Size = new global::System.Drawing.Size(308, 20);
			this.txtNguoiLienhe.TabIndex = 10;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(334, 183);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(91, 21);
			this.label4.TabIndex = 593;
			this.label4.Text = "Người liên hệ:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpInputDate.CustomFormat = "dd/MM/yyyy";
			this.dtpInputDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpInputDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpInputDate.Location = new global::System.Drawing.Point(627, 100);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.ShowUpDown = true;
			this.dtpInputDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtpInputDate.TabIndex = 6;
			this.dtpInputDate.TabStop = false;
			this.dtpInputDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpInputDate.Visible = false;
			this.dtpInputDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.panel1.Controls.Add(this.pnlTieuDe);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 44);
			this.panel1.TabIndex = 599;
			this.pnlTieuDe.Controls.Add(this.lblStatus);
			this.pnlTieuDe.Controls.Add(this.panel4);
			this.pnlTieuDe.Controls.Add(this.lblDoituongKCB);
			this.pnlTieuDe.Controls.Add(this.cboDoituongKCB);
			this.pnlTieuDe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlTieuDe.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTieuDe.Name = "pnlTieuDe";
			this.pnlTieuDe.Size = new global::System.Drawing.Size(784, 44);
			this.pnlTieuDe.TabIndex = 600;
			this.lblStatus.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lblStatus.Font = new global::System.Drawing.Font("Arial", 15.25f, global::System.Drawing.FontStyle.Bold);
			this.lblStatus.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.lblStatus.Location = new global::System.Drawing.Point(73, 0);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new global::System.Drawing.Size(711, 44);
			this.lblStatus.TabIndex = 386;
			this.lblStatus.Text = "ĐĂNG KÝ KIỂM NGHIỆM";
			this.lblStatus.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackgroundImage = (global::System.Drawing.Image)resources.GetObject("panel4.BackgroundImage");
			this.panel4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(73, 44);
			this.panel4.TabIndex = 0;
			this.lblDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDoituongKCB.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblDoituongKCB.Location = new global::System.Drawing.Point(740, 19);
			this.lblDoituongKCB.Name = "lblDoituongKCB";
			this.lblDoituongKCB.Size = new global::System.Drawing.Size(10, 21);
			this.lblDoituongKCB.TabIndex = 402;
			this.lblDoituongKCB.Text = "Đối tượng:";
			this.lblDoituongKCB.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDoituongKCB.Visible = false;
			this.cboDoituongKCB.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uiComboBoxItem.FormatStyle.Alpha = 0;
			uiComboBoxItem.IsSeparator = false;
			uiComboBoxItem.Text = "Nữ";
			uiComboBoxItem.Value = 1;
			uiComboBoxItem2.FormatStyle.Alpha = 0;
			uiComboBoxItem2.IsSeparator = false;
			uiComboBoxItem2.Text = "Nam";
			uiComboBoxItem2.Value = 0;
			uiComboBoxItem3.FormatStyle.Alpha = 0;
			uiComboBoxItem3.IsSeparator = false;
			uiComboBoxItem3.Text = "Khác";
			uiComboBoxItem3.Value = 2;
			this.cboDoituongKCB.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uiComboBoxItem,
				uiComboBoxItem2,
				uiComboBoxItem3
			});
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(756, 19);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(10, 21);
			this.cboDoituongKCB.TabIndex = 5;
			this.cboDoituongKCB.TabStop = false;
			this.cboDoituongKCB.Text = "Đối tượng KCB";
			this.cboDoituongKCB.Visible = false;
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(7, 44);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(764, 22);
			this.vbLine1.TabIndex = 596;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "THÔNG TIN KHÁCH HÀNG";
			this.txtDiachi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDiachi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtDiachi.AutoCompleteList");
			this.txtDiachi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.Drug_ID = null;
			this.txtDiachi.ExtraWidth = 0;
			this.txtDiachi.FillValueAfterSelect = false;
			this.txtDiachi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.Location = new global::System.Drawing.Point(164, 156);
			this.txtDiachi.MaxHeight = 289;
			this.txtDiachi.MinTypedCharacters = 2;
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.RaiseEvent = false;
			this.txtDiachi.SelectedIndex = -1;
			this.txtDiachi.Size = new global::System.Drawing.Size(575, 21);
			this.txtDiachi.splitChar = '\0';
			this.txtDiachi.splitCharIDAndCode = '\0';
			this.txtDiachi.TabIndex = 8;
			this.txtDiachi.txtMyCode = null;
			this.txtDiachi.txtMyCode_Edit = null;
			this.txtDiachi.txtMyID = null;
			this.txtDiachi.txtMyID_Edit = null;
			this.txtDiachi.txtMyName = null;
			this.txtDiachi.txtMyName_Edit = null;
			this.txtDiachi.txtNext = null;
			this.pnlBottom.Controls.Add(this.uiGroupBox2);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 401);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(784, 54);
			this.pnlBottom.TabIndex = 596;
			this.errorProvider1.ContainerControl = this;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(784, 478);
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.uiStatusBar1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Dangky_Kiemnghiem";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng ký mẫu kiểm nghiệm";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.ctxBOD.ResumeLayout(false);
			this.pnlMain.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.pnlTieuDe.ResumeLayout(false);
			this.pnlBottom.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000E0 RID: 224
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000E1 RID: 225
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040000E2 RID: 226
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040000E3 RID: 227
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040000E4 RID: 228
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000E5 RID: 229
		private global::System.Windows.Forms.Label lblMaKH;

		// Token: 0x040000E6 RID: 230
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000E7 RID: 231
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x040000E8 RID: 232
		private global::System.Windows.Forms.Label lblHoten;

		// Token: 0x040000E9 RID: 233
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040000EA RID: 234
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040000EB RID: 235
		private global::Janus.Windows.EditControls.UIButton cmdThemMoiBN;

		// Token: 0x040000EC RID: 236
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040000ED RID: 237
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040000EE RID: 238
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtDiachi;

		// Token: 0x040000EF RID: 239
		private global::System.Windows.Forms.Label lblDiachiBN;

		// Token: 0x040000F0 RID: 240
		private global::System.Windows.Forms.TextBox txtSolankham;

		// Token: 0x040000F1 RID: 241
		private global::System.Windows.Forms.TextBox txtEmail;

		// Token: 0x040000F2 RID: 242
		private global::System.Windows.Forms.Panel pnlMain;

		// Token: 0x040000F3 RID: 243
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x040000F4 RID: 244
		public global::System.Windows.Forms.TextBox txtMaLankham;

		// Token: 0x040000F5 RID: 245
		public global::System.Windows.Forms.TextBox txtMaBN;

		// Token: 0x040000F6 RID: 246
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x040000F7 RID: 247
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040000F8 RID: 248
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040000F9 RID: 249
		private global::System.Windows.Forms.Panel pnlTieuDe;

		// Token: 0x040000FA RID: 250
		private global::System.Windows.Forms.Label lblStatus;

		// Token: 0x040000FB RID: 251
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040000FC RID: 252
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x040000FD RID: 253
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x040000FE RID: 254
		private global::System.Windows.Forms.CheckBox chkTudongthemmoi;

		// Token: 0x040000FF RID: 255
		private global::Janus.Windows.EditControls.UIButton cmdThemmoiDiachinh;

		// Token: 0x04000100 RID: 256
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000101 RID: 257
		private global::System.Windows.Forms.TextBox txtNguoiLienhe;

		// Token: 0x04000102 RID: 258
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000103 RID: 259
		private global::System.Windows.Forms.TextBox txtSoDT;

		// Token: 0x04000104 RID: 260
		private global::System.Windows.Forms.ContextMenuStrip ctxBOD;

		// Token: 0x04000105 RID: 261
		private global::System.Windows.Forms.ToolStripMenuItem mnuBOD;

		// Token: 0x04000106 RID: 262
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000107 RID: 263
		private global::System.Windows.Forms.TextBox txtFax;

		// Token: 0x04000108 RID: 264
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x04000109 RID: 265
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x0400010A RID: 266
		private global::Janus.Windows.EditControls.UICheckBox chkSosanh;

		// Token: 0x0400010B RID: 267
		private global::Janus.Windows.EditControls.UICheckBox chkEmail;

		// Token: 0x0400010C RID: 268
		private global::Janus.Windows.EditControls.UICheckBox chkMail;

		// Token: 0x0400010D RID: 269
		private global::Janus.Windows.EditControls.UICheckBox chkFax;

		// Token: 0x0400010E RID: 270
		private global::Janus.Windows.EditControls.UICheckBox chkPhongchuyenmon;

		// Token: 0x0400010F RID: 271
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04000110 RID: 272
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTenKH;

		// Token: 0x04000111 RID: 273
		private global::System.Windows.Forms.Label lblDoituongKCB;

		// Token: 0x04000112 RID: 274
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000113 RID: 275
		private global::Janus.Windows.EditControls.UICheckBox chkuutien;

		// Token: 0x04000114 RID: 276
		private global::Janus.Windows.GridEX.EditControls.EditBox txtyeucaukhac;

		// Token: 0x04000115 RID: 277
		internal global::System.Windows.Forms.Label label1;
	}
}
