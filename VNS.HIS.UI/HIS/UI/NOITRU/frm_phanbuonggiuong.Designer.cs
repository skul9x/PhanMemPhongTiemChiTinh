namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E7 RID: 231
	public partial class frm_phanbuonggiuong : global::System.Windows.Forms.Form
	{
		// Token: 0x0600164B RID: 5707 RVA: 0x002C0464 File Offset: 0x002BE664
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x002C049C File Offset: 0x002BE69C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_phanbuonggiuong));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdHelp = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.grpThongTinBN = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtphantramhuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdChonBNmoi = new global::Janus.Windows.EditControls.UIButton();
			this.editBox1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtPatientSex = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaLanKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.editBox3 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtKhoadieutri = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtSoGiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtSoPhong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.grpThongTinChuyenKhoa = new global::Janus.Windows.EditControls.UIGroupBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtDepartment_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDepartmentName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtsoluongghep = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.chkGhepgiuong = new global::System.Windows.Forms.CheckBox();
			this.txtGia = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtRoom_code = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtBedCode = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cboGia = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.lblGiaBG = new global::System.Windows.Forms.Label();
			this.dtNgayChuyen = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtPhut = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtGio = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.lblsoluongghep = new global::System.Windows.Forms.Label();
			this.txtPatientDept_ID = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.grdBuong = new global::Janus.Windows.GridEX.GridEX();
			this.grdGiuong = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).BeginInit();
			this.grpThongTinBN.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinChuyenKhoa).BeginInit();
			this.grpThongTinChuyenKhoa.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboGia).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuong).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGiuong).BeginInit();
			base.SuspendLayout();
			this.cmdHelp.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHelp.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHelp.Image");
			this.cmdHelp.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHelp.Location = new global::System.Drawing.Point(680, 10);
			this.cmdHelp.Name = "cmdHelp";
			this.cmdHelp.Size = new global::System.Drawing.Size(102, 29);
			this.cmdHelp.TabIndex = 11;
			this.cmdHelp.TabStop = false;
			this.cmdHelp.Text = "Trợ giúp";
			this.cmdHelp.Visible = false;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(636, 40);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(115, 29);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(516, 40);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(114, 29);
			this.cmdSave.TabIndex = 10;
			this.cmdSave.Text = "Chấp nhận";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.grpThongTinBN.Controls.Add(this.txtphantramhuong);
			this.grpThongTinBN.Controls.Add(this.lblMsg);
			this.grpThongTinBN.Controls.Add(this.cmdChonBNmoi);
			this.grpThongTinBN.Controls.Add(this.cmdHelp);
			this.grpThongTinBN.Controls.Add(this.editBox1);
			this.grpThongTinBN.Controls.Add(this.cmdExit);
			this.grpThongTinBN.Controls.Add(this.cmdSave);
			this.grpThongTinBN.Controls.Add(this.label18);
			this.grpThongTinBN.Controls.Add(this.txtPatientSex);
			this.grpThongTinBN.Controls.Add(this.label17);
			this.grpThongTinBN.Controls.Add(this.txtTuoi);
			this.grpThongTinBN.Controls.Add(this.label16);
			this.grpThongTinBN.Controls.Add(this.txtNamSinh);
			this.grpThongTinBN.Controls.Add(this.txtMaLanKham);
			this.grpThongTinBN.Controls.Add(this.label15);
			this.grpThongTinBN.Controls.Add(this.editBox3);
			this.grpThongTinBN.Controls.Add(this.label7);
			this.grpThongTinBN.Controls.Add(this.txtKhoadieutri);
			this.grpThongTinBN.Controls.Add(this.label6);
			this.grpThongTinBN.Controls.Add(this.txtSoGiuong);
			this.grpThongTinBN.Controls.Add(this.label5);
			this.grpThongTinBN.Controls.Add(this.txtSoPhong);
			this.grpThongTinBN.Controls.Add(this.txtSoBHYT);
			this.grpThongTinBN.Controls.Add(this.label3);
			this.grpThongTinBN.Controls.Add(this.txtPatient_Name);
			this.grpThongTinBN.Controls.Add(this.label2);
			this.grpThongTinBN.Controls.Add(this.txtPatient_ID);
			this.grpThongTinBN.Controls.Add(this.label4);
			this.grpThongTinBN.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpThongTinBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinBN.Location = new global::System.Drawing.Point(0, 0);
			this.grpThongTinBN.Name = "grpThongTinBN";
			this.grpThongTinBN.Size = new global::System.Drawing.Size(794, 100);
			this.grpThongTinBN.TabIndex = 0;
			this.grpThongTinBN.Text = "Thông tin Bệnh nhân";
			this.grpThongTinBN.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtphantramhuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtphantramhuong.Location = new global::System.Drawing.Point(341, 74);
			this.txtphantramhuong.Name = "txtphantramhuong";
			this.txtphantramhuong.ReadOnly = true;
			this.txtphantramhuong.Size = new global::System.Drawing.Size(93, 22);
			this.txtphantramhuong.TabIndex = 556;
			this.txtphantramhuong.TabStop = false;
			this.txtphantramhuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(441, 73);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(344, 22);
			this.lblMsg.TabIndex = 555;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdChonBNmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChonBNmoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChonBNmoi.Image");
			this.cmdChonBNmoi.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChonBNmoi.Location = new global::System.Drawing.Point(615, 10);
			this.cmdChonBNmoi.Name = "cmdChonBNmoi";
			this.cmdChonBNmoi.Size = new global::System.Drawing.Size(164, 29);
			this.cmdChonBNmoi.TabIndex = 1;
			this.cmdChonBNmoi.TabStop = false;
			this.cmdChonBNmoi.Text = "Chọn Bệnh nhân mới";
			this.cmdChonBNmoi.Visible = false;
			this.editBox1.Location = new global::System.Drawing.Point(537, 19);
			this.editBox1.Name = "editBox1";
			this.editBox1.ReadOnly = true;
			this.editBox1.Size = new global::System.Drawing.Size(10, 21);
			this.editBox1.TabIndex = 38;
			this.editBox1.TabStop = false;
			this.editBox1.Visible = false;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(537, 24);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(10, 10);
			this.label18.TabIndex = 50;
			this.label18.Text = "Giới tính";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Visible = false;
			this.txtPatientSex.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientSex.Location = new global::System.Drawing.Point(341, 46);
			this.txtPatientSex.Name = "txtPatientSex";
			this.txtPatientSex.ReadOnly = true;
			this.txtPatientSex.Size = new global::System.Drawing.Size(38, 22);
			this.txtPatientSex.TabIndex = 1;
			this.txtPatientSex.TabStop = false;
			this.txtPatientSex.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(553, 17);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(10, 10);
			this.label17.TabIndex = 49;
			this.label17.Text = "Tuổi";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Visible = false;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuoi.Location = new global::System.Drawing.Point(585, 10);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(13, 22);
			this.txtTuoi.TabIndex = 1;
			this.txtTuoi.TabStop = false;
			this.txtTuoi.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(553, 10);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(10, 18);
			this.label16.TabIndex = 48;
			this.label16.Text = "Năm sinh";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Visible = false;
			this.txtNamSinh.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNamSinh.Location = new global::System.Drawing.Point(382, 46);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(52, 22);
			this.txtNamSinh.TabIndex = 1;
			this.txtNamSinh.TabStop = false;
			this.txtNamSinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaLanKham.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(126, 18);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.ReadOnly = true;
			this.txtMaLanKham.Size = new global::System.Drawing.Size(156, 24);
			this.txtMaLanKham.TabIndex = 0;
			this.txtMaLanKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLanKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label15.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label15.Location = new global::System.Drawing.Point(11, 21);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(111, 19);
			this.label15.TabIndex = 47;
			this.label15.Text = "Mã lượt khám";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.editBox3.Enabled = false;
			this.editBox3.Location = new global::System.Drawing.Point(537, 18);
			this.editBox3.Name = "editBox3";
			this.editBox3.ReadOnly = true;
			this.editBox3.Size = new global::System.Drawing.Size(10, 21);
			this.editBox3.TabIndex = 37;
			this.editBox3.TabStop = false;
			this.editBox3.Visible = false;
			this.label7.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(9, 105);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(111, 18);
			this.label7.TabIndex = 46;
			this.label7.Text = "Khoa điều trị";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.UseCompatibleTextRendering = true;
			this.label7.Visible = false;
			this.txtKhoadieutri.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoadieutri.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoadieutri.Location = new global::System.Drawing.Point(126, 102);
			this.txtKhoadieutri.Name = "txtKhoadieutri";
			this.txtKhoadieutri.ReadOnly = true;
			this.txtKhoadieutri.Size = new global::System.Drawing.Size(653, 22);
			this.txtKhoadieutri.TabIndex = 1;
			this.txtKhoadieutri.TabStop = false;
			this.txtKhoadieutri.UseCompatibleTextRendering = true;
			this.txtKhoadieutri.Visible = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(434, 129);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(82, 21);
			this.label6.TabIndex = 45;
			this.label6.Text = "Giường";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.UseCompatibleTextRendering = true;
			this.label6.Visible = false;
			this.txtSoGiuong.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoGiuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoGiuong.Location = new global::System.Drawing.Point(522, 128);
			this.txtSoGiuong.Name = "txtSoGiuong";
			this.txtSoGiuong.ReadOnly = true;
			this.txtSoGiuong.Size = new global::System.Drawing.Size(257, 22);
			this.txtSoGiuong.TabIndex = 1;
			this.txtSoGiuong.TabStop = false;
			this.txtSoGiuong.UseCompatibleTextRendering = true;
			this.txtSoGiuong.Visible = false;
			this.label5.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(11, 129);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(111, 18);
			this.label5.TabIndex = 44;
			this.label5.Text = "Buồng";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.UseCompatibleTextRendering = true;
			this.label5.Visible = false;
			this.txtSoPhong.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhong.Location = new global::System.Drawing.Point(126, 128);
			this.txtSoPhong.Name = "txtSoPhong";
			this.txtSoPhong.ReadOnly = true;
			this.txtSoPhong.Size = new global::System.Drawing.Size(308, 22);
			this.txtSoPhong.TabIndex = 1;
			this.txtSoPhong.TabStop = false;
			this.txtSoPhong.UseCompatibleTextRendering = true;
			this.txtSoPhong.Visible = false;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.Location = new global::System.Drawing.Point(126, 74);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(209, 22);
			this.txtSoBHYT.TabIndex = 1;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtSoBHYT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label3.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(40, 79);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 15);
			this.label3.TabIndex = 43;
			this.label3.Text = "Mã thẻ BHYT";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Name.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Name.Location = new global::System.Drawing.Point(126, 45);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(209, 23);
			this.txtPatient_Name.TabIndex = 1;
			this.txtPatient_Name.TabStop = false;
			this.txtPatient_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(11, 48);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(111, 18);
			this.label2.TabIndex = 42;
			this.label2.Text = "Họ và tên ";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_ID.Location = new global::System.Drawing.Point(341, 20);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(93, 21);
			this.txtPatient_ID.TabIndex = 1;
			this.txtPatient_ID.TabStop = false;
			this.txtPatient_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label4.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(287, 22);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(53, 18);
			this.label4.TabIndex = 29;
			this.label4.Text = "Id BN:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 563);
			this.uiStatusBar1.Name = "uiStatusBar1";
			this.uiStatusBar1.Size = new global::System.Drawing.Size(794, 23);
			this.uiStatusBar1.TabIndex = 2;
			this.grpThongTinChuyenKhoa.Controls.Add(this.splitContainer1);
			this.grpThongTinChuyenKhoa.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpThongTinChuyenKhoa.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinChuyenKhoa.Location = new global::System.Drawing.Point(0, 100);
			this.grpThongTinChuyenKhoa.Name = "grpThongTinChuyenKhoa";
			this.grpThongTinChuyenKhoa.Size = new global::System.Drawing.Size(794, 463);
			this.grpThongTinChuyenKhoa.TabIndex = 3;
			this.grpThongTinChuyenKhoa.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(3, 8);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(788, 452);
			this.splitContainer1.SplitterDistance = 122;
			this.splitContainer1.TabIndex = 495;
			this.uiGroupBox1.Controls.Add(this.txtDepartment_ID);
			this.uiGroupBox1.Controls.Add(this.txtDepartmentName);
			this.uiGroupBox1.Controls.Add(this.txtsoluongghep);
			this.uiGroupBox1.Controls.Add(this.label12);
			this.uiGroupBox1.Controls.Add(this.chkGhepgiuong);
			this.uiGroupBox1.Controls.Add(this.txtGia);
			this.uiGroupBox1.Controls.Add(this.txtRoom_code);
			this.uiGroupBox1.Controls.Add(this.txtBedCode);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Controls.Add(this.cboGia);
			this.uiGroupBox1.Controls.Add(this.lblGiaBG);
			this.uiGroupBox1.Controls.Add(this.dtNgayChuyen);
			this.uiGroupBox1.Controls.Add(this.txtPhut);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.label10);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.txtGio);
			this.uiGroupBox1.Controls.Add(this.label13);
			this.uiGroupBox1.Controls.Add(this.lblsoluongghep);
			this.uiGroupBox1.Controls.Add(this.txtPatientDept_ID);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(788, 122);
			this.uiGroupBox1.TabIndex = 554;
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.txtDepartment_ID.Location = new global::System.Drawing.Point(123, 11);
			this.txtDepartment_ID.Name = "txtDepartment_ID";
			this.txtDepartment_ID.ReadOnly = true;
			this.txtDepartment_ID.Size = new global::System.Drawing.Size(84, 23);
			this.txtDepartment_ID.TabIndex = 517;
			this.txtDepartment_ID.TabStop = false;
			this.txtDepartment_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDepartmentName.Location = new global::System.Drawing.Point(210, 11);
			this.txtDepartmentName.Name = "txtDepartmentName";
			this.txtDepartmentName.ReadOnly = true;
			this.txtDepartmentName.Size = new global::System.Drawing.Size(572, 23);
			this.txtDepartmentName.TabIndex = 516;
			this.txtDepartmentName.TabStop = false;
			this.txtDepartmentName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtsoluongghep.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtsoluongghep.Location = new global::System.Drawing.Point(728, 40);
			this.txtsoluongghep.MaxLength = 2;
			this.txtsoluongghep.Name = "txtsoluongghep";
			this.txtsoluongghep.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtsoluongghep.Size = new global::System.Drawing.Size(54, 23);
			this.txtsoluongghep.TabIndex = 514;
			this.txtsoluongghep.Text = "0";
			this.txtsoluongghep.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox = this.txtsoluongghep;
			int[] bits = new int[4];
			numericEditBox.Value = new decimal(bits);
			this.txtsoluongghep.Visible = false;
			this.txtsoluongghep.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label12.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label12.Location = new global::System.Drawing.Point(26, 68);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(96, 18);
			this.label12.TabIndex = 505;
			this.label12.Text = "Chọn buồng:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkGhepgiuong.AutoSize = true;
			this.chkGhepgiuong.Location = new global::System.Drawing.Point(521, 41);
			this.chkGhepgiuong.Name = "chkGhepgiuong";
			this.chkGhepgiuong.Size = new global::System.Drawing.Size(111, 20);
			this.chkGhepgiuong.TabIndex = 513;
			this.chkGhepgiuong.Text = "Ghép giường";
			this.chkGhepgiuong.UseVisualStyleBackColor = true;
			this.chkGhepgiuong.CheckedChanged += new global::System.EventHandler(this.chkGhepgiuong_CheckedChanged);
			this.txtGia._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtGia._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGia._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtGia.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtGia.AutoCompleteList");
			this.txtGia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGia.CaseSensitive = false;
			this.txtGia.CompareNoID = true;
			this.txtGia.DefaultCode = "-1";
			this.txtGia.DefaultID = "-1";
			this.txtGia.Drug_ID = null;
			this.txtGia.ExtraWidth = 0;
			this.txtGia.FillValueAfterSelect = false;
			this.txtGia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGia.Location = new global::System.Drawing.Point(123, 93);
			this.txtGia.MaxHeight = 289;
			this.txtGia.MinTypedCharacters = 2;
			this.txtGia.MyCode = "-1";
			this.txtGia.MyID = "-1";
			this.txtGia.MyText = "";
			this.txtGia.Name = "txtGia";
			this.txtGia.RaiseEvent = true;
			this.txtGia.RaiseEventEnter = false;
			this.txtGia.RaiseEventEnterWhenEmpty = false;
			this.txtGia.SelectedIndex = -1;
			this.txtGia.Size = new global::System.Drawing.Size(84, 21);
			this.txtGia.splitChar = '@';
			this.txtGia.splitCharIDAndCode = '#';
			this.txtGia.TabIndex = 503;
			this.txtGia.TakeCode = true;
			this.txtGia.txtMyCode = null;
			this.txtGia.txtMyCode_Edit = null;
			this.txtGia.txtMyID = null;
			this.txtGia.txtMyID_Edit = null;
			this.txtGia.txtMyName = null;
			this.txtGia.txtMyName_Edit = null;
			this.txtGia.txtNext = null;
			this.txtRoom_code._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtRoom_code._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtRoom_code._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtRoom_code.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtRoom_code.AutoCompleteList");
			this.txtRoom_code.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtRoom_code.CaseSensitive = false;
			this.txtRoom_code.CompareNoID = true;
			this.txtRoom_code.DefaultCode = "-1";
			this.txtRoom_code.DefaultID = "-1";
			this.txtRoom_code.Drug_ID = null;
			this.txtRoom_code.ExtraWidth = 0;
			this.txtRoom_code.FillValueAfterSelect = false;
			this.txtRoom_code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtRoom_code.Location = new global::System.Drawing.Point(123, 66);
			this.txtRoom_code.MaxHeight = 289;
			this.txtRoom_code.MinTypedCharacters = 2;
			this.txtRoom_code.MyCode = "-1";
			this.txtRoom_code.MyID = "-1";
			this.txtRoom_code.MyText = "";
			this.txtRoom_code.Name = "txtRoom_code";
			this.txtRoom_code.RaiseEvent = true;
			this.txtRoom_code.RaiseEventEnter = true;
			this.txtRoom_code.RaiseEventEnterWhenEmpty = true;
			this.txtRoom_code.SelectedIndex = -1;
			this.txtRoom_code.Size = new global::System.Drawing.Size(311, 21);
			this.txtRoom_code.splitChar = '@';
			this.txtRoom_code.splitCharIDAndCode = '#';
			this.txtRoom_code.TabIndex = 501;
			this.txtRoom_code.TakeCode = false;
			this.txtRoom_code.txtMyCode = null;
			this.txtRoom_code.txtMyCode_Edit = null;
			this.txtRoom_code.txtMyID = null;
			this.txtRoom_code.txtMyID_Edit = null;
			this.txtRoom_code.txtMyName = null;
			this.txtRoom_code.txtMyName_Edit = null;
			this.txtRoom_code.txtNext = null;
			this.txtBedCode._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBedCode._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBedCode._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBedCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBedCode.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBedCode.AutoCompleteList");
			this.txtBedCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBedCode.CaseSensitive = false;
			this.txtBedCode.CompareNoID = true;
			this.txtBedCode.DefaultCode = "-1";
			this.txtBedCode.DefaultID = "-1";
			this.txtBedCode.Drug_ID = null;
			this.txtBedCode.ExtraWidth = 0;
			this.txtBedCode.FillValueAfterSelect = false;
			this.txtBedCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBedCode.Location = new global::System.Drawing.Point(521, 66);
			this.txtBedCode.MaxHeight = 289;
			this.txtBedCode.MinTypedCharacters = 2;
			this.txtBedCode.MyCode = "-1";
			this.txtBedCode.MyID = "-1";
			this.txtBedCode.MyText = "";
			this.txtBedCode.Name = "txtBedCode";
			this.txtBedCode.RaiseEvent = true;
			this.txtBedCode.RaiseEventEnter = true;
			this.txtBedCode.RaiseEventEnterWhenEmpty = true;
			this.txtBedCode.SelectedIndex = -1;
			this.txtBedCode.Size = new global::System.Drawing.Size(261, 21);
			this.txtBedCode.splitChar = '@';
			this.txtBedCode.splitCharIDAndCode = '#';
			this.txtBedCode.TabIndex = 502;
			this.txtBedCode.TakeCode = false;
			this.txtBedCode.txtMyCode = null;
			this.txtBedCode.txtMyCode_Edit = null;
			this.txtBedCode.txtMyID = null;
			this.txtBedCode.txtMyID_Edit = null;
			this.txtBedCode.txtMyName = null;
			this.txtBedCode.txtMyName_Edit = null;
			this.txtBedCode.txtNext = null;
			this.label11.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label11.Location = new global::System.Drawing.Point(11, 12);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(111, 18);
			this.label11.TabIndex = 508;
			this.label11.Text = "Khoa nội trú:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboGia.AllowDrop = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboGia_DesignTimeLayout.LayoutString");
			this.cboGia.DesignTimeLayout = gridEXLayout;
			this.cboGia.DisplayMember = "_name";
			this.cboGia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboGia.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboGia.Location = new global::System.Drawing.Point(210, 93);
			this.cboGia.Name = "cboGia";
			this.cboGia.SelectedIndex = -1;
			this.cboGia.SelectedItem = null;
			this.cboGia.Size = new global::System.Drawing.Size(572, 21);
			this.cboGia.TabIndex = 504;
			this.cboGia.Text = "CHỌN GIÁ BUỒNG GIƯỜNG";
			this.cboGia.ValueMember = "ID";
			this.cboGia.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblGiaBG.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblGiaBG.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblGiaBG.Location = new global::System.Drawing.Point(26, 96);
			this.lblGiaBG.Name = "lblGiaBG";
			this.lblGiaBG.Size = new global::System.Drawing.Size(96, 18);
			this.lblGiaBG.TabIndex = 512;
			this.lblGiaBG.Text = "Chọn giá:";
			this.lblGiaBG.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtNgayChuyen.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtNgayChuyen.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayChuyen.DropDownCalendar.Name = "";
			this.dtNgayChuyen.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayChuyen.Location = new global::System.Drawing.Point(123, 38);
			this.dtNgayChuyen.Name = "dtNgayChuyen";
			this.dtNgayChuyen.ShowUpDown = true;
			this.dtNgayChuyen.Size = new global::System.Drawing.Size(162, 23);
			this.dtNgayChuyen.TabIndex = 497;
			this.dtNgayChuyen.Value = new global::System.DateTime(2014, 3, 7, 0, 0, 0, 0);
			this.dtNgayChuyen.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.txtPhut.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtPhut.Location = new global::System.Drawing.Point(398, 38);
			this.txtPhut.MaxLength = 2;
			this.txtPhut.Name = "txtPhut";
			this.txtPhut.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtPhut.Size = new global::System.Drawing.Size(36, 23);
			this.txtPhut.TabIndex = 499;
			this.txtPhut.Text = "0";
			this.txtPhut.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox2 = this.txtPhut;
			bits = new int[4];
			numericEditBox2.Value = new decimal(bits);
			this.txtPhut.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label8.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label8.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label8.Location = new global::System.Drawing.Point(11, 33);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(111, 18);
			this.label8.TabIndex = 509;
			this.label8.Text = "Ngày vào:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.AutoSize = true;
			this.label10.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label10.Location = new global::System.Drawing.Point(359, 42);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(37, 16);
			this.label10.TabIndex = 511;
			this.label10.Text = "Phút";
			this.label9.AutoSize = true;
			this.label9.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label9.Location = new global::System.Drawing.Point(291, 41);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(31, 16);
			this.label9.TabIndex = 510;
			this.label9.Text = "Giờ";
			this.txtGio.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtGio.Location = new global::System.Drawing.Point(326, 38);
			this.txtGio.MaxLength = 2;
			this.txtGio.Name = "txtGio";
			this.txtGio.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtGio.Size = new global::System.Drawing.Size(33, 23);
			this.txtGio.TabIndex = 498;
			this.txtGio.Text = "0";
			this.txtGio.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox3 = this.txtGio;
			bits = new int[4];
			numericEditBox3.Value = new decimal(bits);
			this.txtGio.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label13.AutoSize = true;
			this.label13.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label13.Location = new global::System.Drawing.Point(431, 68);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(95, 16);
			this.label13.TabIndex = 506;
			this.label13.Text = "Chọn giường:";
			this.lblsoluongghep.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblsoluongghep.AutoSize = true;
			this.lblsoluongghep.ForeColor = global::System.Drawing.Color.Black;
			this.lblsoluongghep.Location = new global::System.Drawing.Point(658, 43);
			this.lblsoluongghep.Name = "lblsoluongghep";
			this.lblsoluongghep.Size = new global::System.Drawing.Size(70, 16);
			this.lblsoluongghep.TabIndex = 515;
			this.lblsoluongghep.Text = "Số lượng:";
			this.lblsoluongghep.Visible = false;
			this.txtPatientDept_ID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPatientDept_ID.Enabled = false;
			this.txtPatientDept_ID.Location = new global::System.Drawing.Point(746, 41);
			this.txtPatientDept_ID.Name = "txtPatientDept_ID";
			this.txtPatientDept_ID.Size = new global::System.Drawing.Size(36, 23);
			this.txtPatientDept_ID.TabIndex = 500;
			this.txtPatientDept_ID.TabStop = false;
			this.txtPatientDept_ID.Visible = false;
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(763, 50);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(21, 16);
			this.label1.TabIndex = 507;
			this.label1.Text = "ID";
			this.label1.Visible = false;
			this.uiGroupBox2.Controls.Add(this.splitContainer2);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(788, 326);
			this.uiGroupBox2.TabIndex = 554;
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.Location = new global::System.Drawing.Point(3, 8);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Panel1.Controls.Add(this.grdBuong);
			this.splitContainer2.Panel2.Controls.Add(this.grdGiuong);
			this.splitContainer2.Size = new global::System.Drawing.Size(782, 315);
			this.splitContainer2.SplitterDistance = 431;
			this.splitContainer2.TabIndex = 0;
			this.grdBuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdBuong.AutomaticSort = false;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdBuong_DesignTimeLayout.LayoutString");
			this.grdBuong.DesignTimeLayout = gridEXLayout2;
			this.grdBuong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdBuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdBuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdBuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdBuong.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdBuong.GroupByBoxVisible = false;
			this.grdBuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdBuong.Location = new global::System.Drawing.Point(0, 0);
			this.grdBuong.Name = "grdBuong";
			this.grdBuong.RecordNavigator = true;
			this.grdBuong.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdBuong.Size = new global::System.Drawing.Size(431, 315);
			this.grdBuong.TabIndex = 552;
			this.grdBuong.TabStop = false;
			this.grdBuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdGiuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdGiuong.AutomaticSort = false;
			this.grdGiuong.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdGiuong_DesignTimeLayout.LayoutString");
			this.grdGiuong.DesignTimeLayout = gridEXLayout3;
			this.grdGiuong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdGiuong.DynamicFiltering = true;
			this.grdGiuong.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdGiuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdGiuong.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdGiuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdGiuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdGiuong.Font = new global::System.Drawing.Font("Arial", 10f);
			this.grdGiuong.GroupByBoxVisible = false;
			this.grdGiuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdGiuong.Location = new global::System.Drawing.Point(0, 0);
			this.grdGiuong.Name = "grdGiuong";
			this.grdGiuong.RecordNavigator = true;
			this.grdGiuong.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdGiuong.Size = new global::System.Drawing.Size(347, 315);
			this.grdGiuong.TabIndex = 553;
			this.grdGiuong.TabStop = false;
			this.grdGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(794, 586);
			base.Controls.Add(this.grpThongTinChuyenKhoa);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.grpThongTinBN);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_phanbuonggiuong";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển bệnh nhân vào giường";
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).EndInit();
			this.grpThongTinBN.ResumeLayout(false);
			this.grpThongTinBN.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinChuyenKhoa).EndInit();
			this.grpThongTinChuyenKhoa.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboGia).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdBuong).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGiuong).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002588 RID: 9608
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002589 RID: 9609
		private global::Janus.Windows.EditControls.UIButton cmdHelp;

		// Token: 0x0400258A RID: 9610
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400258B RID: 9611
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400258C RID: 9612
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinBN;

		// Token: 0x0400258D RID: 9613
		private global::Janus.Windows.EditControls.UIButton cmdChonBNmoi;

		// Token: 0x0400258E RID: 9614
		private global::Janus.Windows.GridEX.EditControls.EditBox editBox1;

		// Token: 0x0400258F RID: 9615
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04002590 RID: 9616
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientSex;

		// Token: 0x04002591 RID: 9617
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04002592 RID: 9618
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04002593 RID: 9619
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002594 RID: 9620
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNamSinh;

		// Token: 0x04002595 RID: 9621
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x04002596 RID: 9622
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04002597 RID: 9623
		public global::Janus.Windows.GridEX.EditControls.EditBox editBox3;

		// Token: 0x04002598 RID: 9624
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002599 RID: 9625
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhoadieutri;

		// Token: 0x0400259A RID: 9626
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400259B RID: 9627
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoGiuong;

		// Token: 0x0400259C RID: 9628
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400259D RID: 9629
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhong;

		// Token: 0x0400259E RID: 9630
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x0400259F RID: 9631
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040025A0 RID: 9632
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x040025A1 RID: 9633
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040025A2 RID: 9634
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x040025A3 RID: 9635
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040025A4 RID: 9636
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040025A5 RID: 9637
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040025A6 RID: 9638
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinChuyenKhoa;

		// Token: 0x040025A7 RID: 9639
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040025A8 RID: 9640
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040025A9 RID: 9641
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDepartment_ID;

		// Token: 0x040025AA RID: 9642
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDepartmentName;

		// Token: 0x040025AB RID: 9643
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtsoluongghep;

		// Token: 0x040025AC RID: 9644
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040025AD RID: 9645
		private global::System.Windows.Forms.CheckBox chkGhepgiuong;

		// Token: 0x040025AE RID: 9646
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtGia;

		// Token: 0x040025AF RID: 9647
		public global::System.Windows.Forms.TextBox txtPatientDept_ID;

		// Token: 0x040025B0 RID: 9648
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtRoom_code;

		// Token: 0x040025B1 RID: 9649
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040025B2 RID: 9650
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBedCode;

		// Token: 0x040025B3 RID: 9651
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040025B4 RID: 9652
		private global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboGia;

		// Token: 0x040025B5 RID: 9653
		private global::System.Windows.Forms.Label lblGiaBG;

		// Token: 0x040025B6 RID: 9654
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayChuyen;

		// Token: 0x040025B7 RID: 9655
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtPhut;

		// Token: 0x040025B8 RID: 9656
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040025B9 RID: 9657
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040025BA RID: 9658
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040025BB RID: 9659
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtGio;

		// Token: 0x040025BC RID: 9660
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040025BD RID: 9661
		private global::System.Windows.Forms.Label lblsoluongghep;

		// Token: 0x040025BE RID: 9662
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040025BF RID: 9663
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x040025C0 RID: 9664
		private global::Janus.Windows.GridEX.GridEX grdBuong;

		// Token: 0x040025C1 RID: 9665
		private global::Janus.Windows.GridEX.GridEX grdGiuong;

		// Token: 0x040025C2 RID: 9666
		private global::Janus.Windows.GridEX.EditControls.EditBox txtphantramhuong;
	}
}
