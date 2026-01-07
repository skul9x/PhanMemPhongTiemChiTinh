namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000075 RID: 117
	public partial class FrmUpdateNgaykham : global::System.Windows.Forms.Form
	{
		// Token: 0x060007D8 RID: 2008 RVA: 0x0010C914 File Offset: 0x0010AB14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0010C94C File Offset: 0x0010AB4C
		private void InitializeComponent()
		{
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.statusBarPanel1 = new global::Janus.Windows.Ribbon.StatusBarPanel();
			this.statusBarPanel2 = new global::Janus.Windows.Ribbon.StatusBarPanel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.txtSoDT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtnoidkkcb = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtnoidongtruso = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtmathe = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboPatientSex = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtNgoaitru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblngayttoan = new global::System.Windows.Forms.Label();
			this.lblngayravien = new global::System.Windows.Forms.Label();
			this.lblngaynhapvien = new global::System.Windows.Forms.Label();
			this.lblngaytiepdon = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtDoiTuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtpNgayTToan = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpNgayRaVien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpNgayNhapVien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpNgayTiepDon = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtHoTen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.txtidbenhnhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.statusBarPanel3 = new global::Janus.Windows.Ribbon.StatusBarPanel();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			base.SuspendLayout();
			this.ribbonStatusBar1.Font = new global::System.Drawing.Font("Arial", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.LeftPanelCommands.AddRange(new global::Janus.Windows.Ribbon.CommandBase[]
			{
				this.statusBarPanel1,
				this.statusBarPanel2,
				this.statusBarPanel3
			});
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 343);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.Empty;
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(417, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 0;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.statusBarPanel1.Key = "statusBarPanel1";
			this.statusBarPanel1.Name = "statusBarPanel1";
			this.statusBarPanel1.SizeStyle = global::Janus.Windows.Ribbon.CommandSizeStyle.Small;
			this.statusBarPanel1.Text = "Ctrl+S: Cập nhật";
			this.statusBarPanel1.Width = 85;
			this.statusBarPanel2.Key = "statusBarPanel2";
			this.statusBarPanel2.Name = "statusBarPanel2";
			this.statusBarPanel2.SizeStyle = global::Janus.Windows.Ribbon.CommandSizeStyle.Small;
			this.statusBarPanel2.Text = "Esc: Thoát";
			this.statusBarPanel2.Width = 70;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.splitContainer1.Panel1.Controls.Add(this.txtSoDT);
			this.splitContainer1.Panel1.Controls.Add(this.label9);
			this.splitContainer1.Panel1.Controls.Add(this.txtnoidkkcb);
			this.splitContainer1.Panel1.Controls.Add(this.label8);
			this.splitContainer1.Panel1.Controls.Add(this.txtnoidongtruso);
			this.splitContainer1.Panel1.Controls.Add(this.txtmathe);
			this.splitContainer1.Panel1.Controls.Add(this.cboPatientSex);
			this.splitContainer1.Panel1.Controls.Add(this.label11);
			this.splitContainer1.Panel1.Controls.Add(this.txtNgoaitru);
			this.splitContainer1.Panel1.Controls.Add(this.lblngayttoan);
			this.splitContainer1.Panel1.Controls.Add(this.lblngayravien);
			this.splitContainer1.Panel1.Controls.Add(this.lblngaynhapvien);
			this.splitContainer1.Panel1.Controls.Add(this.lblngaytiepdon);
			this.splitContainer1.Panel1.Controls.Add(this.label7);
			this.splitContainer1.Panel1.Controls.Add(this.txtDoiTuong);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			this.splitContainer1.Panel1.Controls.Add(this.dtpNgayTToan);
			this.splitContainer1.Panel1.Controls.Add(this.dtpNgayRaVien);
			this.splitContainer1.Panel1.Controls.Add(this.dtpNgayNhapVien);
			this.splitContainer1.Panel1.Controls.Add(this.dtpNgayTiepDon);
			this.splitContainer1.Panel1.Controls.Add(this.txtDiaChi);
			this.splitContainer1.Panel1.Controls.Add(this.txtNamSinh);
			this.splitContainer1.Panel1.Controls.Add(this.txtHoTen);
			this.splitContainer1.Panel1.Controls.Add(this.label6);
			this.splitContainer1.Panel1.Controls.Add(this.label5);
			this.splitContainer1.Panel1.Controls.Add(this.label4);
			this.splitContainer1.Panel1.Controls.Add(this.label3);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			this.splitContainer1.Panel2.BackColor = global::System.Drawing.SystemColors.Control;
			this.splitContainer1.Panel2.Controls.Add(this.txtidbenhnhan);
			this.splitContainer1.Panel2.Controls.Add(this.cmdExit);
			this.splitContainer1.Panel2.Controls.Add(this.cmdUpdate);
			this.splitContainer1.Size = new global::System.Drawing.Size(417, 343);
			this.splitContainer1.SplitterDistance = 273;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 1;
			this.txtSoDT.BackColor = global::System.Drawing.Color.White;
			this.txtSoDT.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoDT.Location = new global::System.Drawing.Point(293, 38);
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.Size = new global::System.Drawing.Size(111, 23);
			this.txtSoDT.TabIndex = 411;
			this.txtSoDT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label9.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(189, 39);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(98, 21);
			this.label9.TabIndex = 412;
			this.label9.Text = "Điện thoại:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtnoidkkcb.Location = new global::System.Drawing.Point(346, 119);
			this.txtnoidkkcb.Name = "txtnoidkkcb";
			this.txtnoidkkcb.Size = new global::System.Drawing.Size(58, 23);
			this.txtnoidkkcb.TabIndex = 410;
			this.txtnoidkkcb.TabStop = false;
			this.txtnoidkkcb.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtnoidkkcb.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(18, 122);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(55, 16);
			this.label8.TabIndex = 409;
			this.label8.Text = "Mã thẻ:";
			this.txtnoidongtruso.Location = new global::System.Drawing.Point(293, 119);
			this.txtnoidongtruso.Name = "txtnoidongtruso";
			this.txtnoidongtruso.Size = new global::System.Drawing.Size(47, 23);
			this.txtnoidongtruso.TabIndex = 408;
			this.txtnoidongtruso.TabStop = false;
			this.txtnoidongtruso.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtnoidongtruso.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtmathe.Location = new global::System.Drawing.Point(96, 119);
			this.txtmathe.Name = "txtmathe";
			this.txtmathe.Size = new global::System.Drawing.Size(191, 23);
			this.txtmathe.TabIndex = 407;
			this.txtmathe.TabStop = false;
			this.txtmathe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cboPatientSex.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPatientSex.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Nam";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nữ";
			uicomboBoxItem2.Value = 1;
			this.cboPatientSex.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2
			});
			this.cboPatientSex.Location = new global::System.Drawing.Point(96, 38);
			this.cboPatientSex.Name = "cboPatientSex";
			this.cboPatientSex.Size = new global::System.Drawing.Size(83, 23);
			this.cboPatientSex.TabIndex = 405;
			this.cboPatientSex.Text = "Giới tính";
			this.cboPatientSex.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label11.Location = new global::System.Drawing.Point(18, 39);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(90, 21);
			this.label11.TabIndex = 406;
			this.label11.Text = "Giới tính:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtNgoaitru.Location = new global::System.Drawing.Point(293, 90);
			this.txtNgoaitru.Name = "txtNgoaitru";
			this.txtNgoaitru.Size = new global::System.Drawing.Size(111, 23);
			this.txtNgoaitru.TabIndex = 19;
			this.txtNgoaitru.TabStop = false;
			this.txtNgoaitru.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNgoaitru.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblngayttoan.ForeColor = global::System.Drawing.Color.Red;
			this.lblngayttoan.Location = new global::System.Drawing.Point(291, 236);
			this.lblngayttoan.Name = "lblngayttoan";
			this.lblngayttoan.Size = new global::System.Drawing.Size(124, 20);
			this.lblngayttoan.TabIndex = 18;
			this.lblngayravien.ForeColor = global::System.Drawing.Color.Red;
			this.lblngayravien.Location = new global::System.Drawing.Point(290, 206);
			this.lblngayravien.Name = "lblngayravien";
			this.lblngayravien.Size = new global::System.Drawing.Size(124, 20);
			this.lblngayravien.TabIndex = 17;
			this.lblngaynhapvien.ForeColor = global::System.Drawing.Color.Red;
			this.lblngaynhapvien.Location = new global::System.Drawing.Point(290, 181);
			this.lblngaynhapvien.Name = "lblngaynhapvien";
			this.lblngaynhapvien.Size = new global::System.Drawing.Size(124, 20);
			this.lblngaynhapvien.TabIndex = 16;
			this.lblngaytiepdon.ForeColor = global::System.Drawing.Color.Red;
			this.lblngaytiepdon.Location = new global::System.Drawing.Point(291, 152);
			this.lblngaytiepdon.Name = "lblngaytiepdon";
			this.lblngaytiepdon.Size = new global::System.Drawing.Size(124, 20);
			this.lblngaytiepdon.TabIndex = 15;
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(18, 95);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(75, 16);
			this.label7.TabIndex = 14;
			this.label7.Text = "Đối tượng:";
			this.txtDoiTuong.Location = new global::System.Drawing.Point(96, 90);
			this.txtDoiTuong.Name = "txtDoiTuong";
			this.txtDoiTuong.Size = new global::System.Drawing.Size(191, 23);
			this.txtDoiTuong.TabIndex = 13;
			this.txtDoiTuong.TabStop = false;
			this.txtDoiTuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(18, 17);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(72, 16);
			this.label1.TabIndex = 7;
			this.label1.Text = "Họ và tên:";
			this.dtpNgayTToan.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayTToan.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayTToan.DropDownCalendar.Name = "";
			this.dtpNgayTToan.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayTToan.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayTToan.IsNullDate = true;
			this.dtpNgayTToan.Location = new global::System.Drawing.Point(125, 234);
			this.dtpNgayTToan.Name = "dtpNgayTToan";
			this.dtpNgayTToan.ShowUpDown = true;
			this.dtpNgayTToan.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayTToan.TabIndex = 6;
			this.dtpNgayTToan.TabStop = false;
			this.dtpNgayTToan.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayRaVien.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayRaVien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayRaVien.DropDownCalendar.Name = "";
			this.dtpNgayRaVien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayRaVien.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayRaVien.IsNullDate = true;
			this.dtpNgayRaVien.Location = new global::System.Drawing.Point(125, 205);
			this.dtpNgayRaVien.Name = "dtpNgayRaVien";
			this.dtpNgayRaVien.ShowUpDown = true;
			this.dtpNgayRaVien.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayRaVien.TabIndex = 5;
			this.dtpNgayRaVien.TabStop = false;
			this.dtpNgayRaVien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayNhapVien.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayNhapVien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayNhapVien.DropDownCalendar.Name = "";
			this.dtpNgayNhapVien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayNhapVien.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayNhapVien.IsNullDate = true;
			this.dtpNgayNhapVien.Location = new global::System.Drawing.Point(125, 178);
			this.dtpNgayNhapVien.Name = "dtpNgayNhapVien";
			this.dtpNgayNhapVien.ShowUpDown = true;
			this.dtpNgayNhapVien.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayNhapVien.TabIndex = 4;
			this.dtpNgayNhapVien.TabStop = false;
			this.dtpNgayNhapVien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayTiepDon.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayTiepDon.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayTiepDon.DropDownCalendar.Name = "";
			this.dtpNgayTiepDon.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayTiepDon.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayTiepDon.IsNullDate = true;
			this.dtpNgayTiepDon.Location = new global::System.Drawing.Point(125, 149);
			this.dtpNgayTiepDon.Name = "dtpNgayTiepDon";
			this.dtpNgayTiepDon.ShowUpDown = true;
			this.dtpNgayTiepDon.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayTiepDon.TabIndex = 3;
			this.dtpNgayTiepDon.TabStop = false;
			this.dtpNgayTiepDon.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtDiaChi.Location = new global::System.Drawing.Point(96, 63);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.Size = new global::System.Drawing.Size(308, 23);
			this.txtDiaChi.TabIndex = 2;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNamSinh.Location = new global::System.Drawing.Point(327, 12);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.Size = new global::System.Drawing.Size(77, 23);
			this.txtNamSinh.TabIndex = 1;
			this.txtNamSinh.TabStop = false;
			this.txtNamSinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNamSinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtHoTen.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHoTen.Location = new global::System.Drawing.Point(96, 12);
			this.txtHoTen.Name = "txtHoTen";
			this.txtHoTen.Size = new global::System.Drawing.Size(226, 23);
			this.txtHoTen.TabIndex = 0;
			this.txtHoTen.TabStop = false;
			this.txtHoTen.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(18, 239);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(80, 16);
			this.label6.TabIndex = 12;
			this.label6.Text = "Ngày ttoán:";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(18, 210);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(91, 16);
			this.label5.TabIndex = 11;
			this.label5.Text = "Ngày ra viện:";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(18, 181);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(110, 16);
			this.label4.TabIndex = 10;
			this.label4.Text = "Ngày nhập viện:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(18, 152);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(99, 16);
			this.label3.TabIndex = 9;
			this.label3.Text = "Ngày tiếp đón:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(18, 68);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(55, 16);
			this.label2.TabIndex = 8;
			this.label2.Text = "Địa chỉ:";
			this.cmdExit.Location = new global::System.Drawing.Point(223, 8);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(99, 32);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "Thoát";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdUpdate.Location = new global::System.Drawing.Point(108, 8);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(99, 32);
			this.cmdUpdate.TabIndex = 0;
			this.cmdUpdate.Text = "Cập nhật";
			this.cmdUpdate.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.txtidbenhnhan.Location = new global::System.Drawing.Point(3, 8);
			this.txtidbenhnhan.Name = "txtidbenhnhan";
			this.txtidbenhnhan.Size = new global::System.Drawing.Size(58, 23);
			this.txtidbenhnhan.TabIndex = 413;
			this.txtidbenhnhan.TabStop = false;
			this.txtidbenhnhan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtidbenhnhan.Visible = false;
			this.txtidbenhnhan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.statusBarPanel3.Key = "statusBarPanel3";
			this.statusBarPanel3.Name = "statusBarPanel3";
			this.statusBarPanel3.SizeStyle = global::Janus.Windows.Ribbon.CommandSizeStyle.Small;
			this.statusBarPanel3.Text = "Sửa thông tin thẻ sẽ không sửa được % thẻ";
			this.statusBarPanel3.Width = 220;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.ClientSize = new global::System.Drawing.Size(417, 366);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.ribbonStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmUpdateNgaykham";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin khám";
			base.Load += new global::System.EventHandler(this.FrmUpdateNgaykham_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.FrmUpdateNgaykham_KeyDown);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.Panel2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000ECA RID: 3786
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000ECB RID: 3787
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x04000ECC RID: 3788
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000ECD RID: 3789
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000ECE RID: 3790
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04000ECF RID: 3791
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04000ED0 RID: 3792
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNamSinh;

		// Token: 0x04000ED1 RID: 3793
		private global::Janus.Windows.GridEX.EditControls.EditBox txtHoTen;

		// Token: 0x04000ED2 RID: 3794
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayTToan;

		// Token: 0x04000ED3 RID: 3795
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayRaVien;

		// Token: 0x04000ED4 RID: 3796
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayNhapVien;

		// Token: 0x04000ED5 RID: 3797
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayTiepDon;

		// Token: 0x04000ED6 RID: 3798
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000ED7 RID: 3799
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000ED8 RID: 3800
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000ED9 RID: 3801
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000EDA RID: 3802
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000EDB RID: 3803
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000EDC RID: 3804
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDoiTuong;

		// Token: 0x04000EDD RID: 3805
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000EDE RID: 3806
		private global::System.Windows.Forms.Label lblngayttoan;

		// Token: 0x04000EDF RID: 3807
		private global::System.Windows.Forms.Label lblngayravien;

		// Token: 0x04000EE0 RID: 3808
		private global::System.Windows.Forms.Label lblngaynhapvien;

		// Token: 0x04000EE1 RID: 3809
		private global::System.Windows.Forms.Label lblngaytiepdon;

		// Token: 0x04000EE2 RID: 3810
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNgoaitru;

		// Token: 0x04000EE3 RID: 3811
		private global::Janus.Windows.Ribbon.StatusBarPanel statusBarPanel1;

		// Token: 0x04000EE4 RID: 3812
		private global::Janus.Windows.Ribbon.StatusBarPanel statusBarPanel2;

		// Token: 0x04000EE5 RID: 3813
		private global::Janus.Windows.EditControls.UIComboBox cboPatientSex;

		// Token: 0x04000EE6 RID: 3814
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000EE7 RID: 3815
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000EE8 RID: 3816
		private global::Janus.Windows.GridEX.EditControls.EditBox txtnoidongtruso;

		// Token: 0x04000EE9 RID: 3817
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmathe;

		// Token: 0x04000EEA RID: 3818
		private global::Janus.Windows.GridEX.EditControls.EditBox txtnoidkkcb;

		// Token: 0x04000EEB RID: 3819
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSoDT;

		// Token: 0x04000EEC RID: 3820
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000EED RID: 3821
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidbenhnhan;

		// Token: 0x04000EEE RID: 3822
		private global::Janus.Windows.Ribbon.StatusBarPanel statusBarPanel3;
	}
}
