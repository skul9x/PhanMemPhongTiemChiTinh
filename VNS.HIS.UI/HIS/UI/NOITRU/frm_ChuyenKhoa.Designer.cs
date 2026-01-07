namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E3 RID: 227
	public partial class frm_ChuyenKhoa : global::System.Windows.Forms.Form
	{
		// Token: 0x06001510 RID: 5392 RVA: 0x0029A710 File Offset: 0x00298910
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0029A748 File Offset: 0x00298948
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_ChuyenKhoa));
			this.grpThongTinBN = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtDepartment_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtPatientSex = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaLanKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtPatientDept_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtDepartmentName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtSoGiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtSoPhong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtPhut = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtGio = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.dtNgayChuyen = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.txtHour2Cal = new global::MaskedTextBox.MaskedTextBox();
			this.txtTotalHour = new global::MaskedTextBox.MaskedTextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.chkAutoCal = new global::System.Windows.Forms.CheckBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtPhutvao = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtGiovao = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.dtNgayvao = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label13 = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).BeginInit();
			this.grpThongTinBN.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.grpThongTinBN.Controls.Add(this.label18);
			this.grpThongTinBN.Controls.Add(this.txtPatientSex);
			this.grpThongTinBN.Controls.Add(this.label17);
			this.grpThongTinBN.Controls.Add(this.txtTuoi);
			this.grpThongTinBN.Controls.Add(this.label16);
			this.grpThongTinBN.Controls.Add(this.txtNamSinh);
			this.grpThongTinBN.Controls.Add(this.txtMaLanKham);
			this.grpThongTinBN.Controls.Add(this.label15);
			this.grpThongTinBN.Controls.Add(this.txtPatientDept_ID);
			this.grpThongTinBN.Controls.Add(this.label7);
			this.grpThongTinBN.Controls.Add(this.txtDepartmentName);
			this.grpThongTinBN.Controls.Add(this.label6);
			this.grpThongTinBN.Controls.Add(this.txtSoGiuong);
			this.grpThongTinBN.Controls.Add(this.label5);
			this.grpThongTinBN.Controls.Add(this.txtSoPhong);
			this.grpThongTinBN.Controls.Add(this.txtSoBHYT);
			this.grpThongTinBN.Controls.Add(this.label3);
			this.grpThongTinBN.Controls.Add(this.txtPatient_Name);
			this.grpThongTinBN.Controls.Add(this.label2);
			this.grpThongTinBN.Controls.Add(this.txtPatient_ID);
			this.grpThongTinBN.Controls.Add(this.label1);
			this.grpThongTinBN.Controls.Add(this.txtDepartment_ID);
			this.grpThongTinBN.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpThongTinBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinBN.Location = new global::System.Drawing.Point(0, 0);
			this.grpThongTinBN.Name = "grpThongTinBN";
			this.grpThongTinBN.Size = new global::System.Drawing.Size(790, 172);
			this.grpThongTinBN.TabIndex = 0;
			this.grpThongTinBN.Text = "Thông tin bệnh nhân (F2=Nhập mã lượt khám; F3=Tìm kiếm bệnh nhân)";
			this.grpThongTinBN.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.VS2005;
			this.txtDepartment_ID.Location = new global::System.Drawing.Point(718, 54);
			this.txtDepartment_ID.Name = "txtDepartment_ID";
			this.txtDepartment_ID.ReadOnly = true;
			this.txtDepartment_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtDepartment_ID.TabIndex = 1;
			this.txtDepartment_ID.TabStop = false;
			this.txtDepartment_ID.Visible = false;
			this.label18.Location = new global::System.Drawing.Point(464, 84);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(82, 15);
			this.label18.TabIndex = 28;
			this.label18.Text = "Giới tính";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientSex.Location = new global::System.Drawing.Point(554, 82);
			this.txtPatientSex.Name = "txtPatientSex";
			this.txtPatientSex.ReadOnly = true;
			this.txtPatientSex.Size = new global::System.Drawing.Size(174, 21);
			this.txtPatientSex.TabIndex = 1;
			this.txtPatientSex.TabStop = false;
			this.label17.Location = new global::System.Drawing.Point(258, 84);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(59, 15);
			this.label17.TabIndex = 26;
			this.label17.Text = "Tuổi";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTuoi.Location = new global::System.Drawing.Point(323, 82);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(135, 21);
			this.txtTuoi.TabIndex = 1;
			this.txtTuoi.TabStop = false;
			this.label16.Location = new global::System.Drawing.Point(6, 84);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(111, 18);
			this.label16.TabIndex = 24;
			this.label16.Text = "Năm sinh";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNamSinh.Location = new global::System.Drawing.Point(123, 82);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(129, 21);
			this.txtNamSinh.TabIndex = 1;
			this.txtNamSinh.TabStop = false;
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtMaLanKham.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(123, 29);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(129, 21);
			this.txtMaLanKham.TabIndex = 0;
			this.txtMaLanKham.TextChanged += new global::System.EventHandler(this.txtMaLanKham_TextChanged);
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.Navy;
			this.label15.Location = new global::System.Drawing.Point(6, 32);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(111, 15);
			this.label15.TabIndex = 15;
			this.label15.Text = "Mã lượt khám";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientDept_ID.Enabled = false;
			this.txtPatientDept_ID.Location = new global::System.Drawing.Point(718, 81);
			this.txtPatientDept_ID.Name = "txtPatientDept_ID";
			this.txtPatientDept_ID.ReadOnly = true;
			this.txtPatientDept_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtPatientDept_ID.TabIndex = 1;
			this.txtPatientDept_ID.TabStop = false;
			this.txtPatientDept_ID.Visible = false;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(6, 110);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(111, 18);
			this.label7.TabIndex = 13;
			this.label7.Text = "Khoa điều trị";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDepartmentName.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDepartmentName.Location = new global::System.Drawing.Point(123, 111);
			this.txtDepartmentName.Name = "txtDepartmentName";
			this.txtDepartmentName.ReadOnly = true;
			this.txtDepartmentName.Size = new global::System.Drawing.Size(605, 21);
			this.txtDepartmentName.TabIndex = 1;
			this.txtDepartmentName.TabStop = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(464, 138);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(82, 15);
			this.label6.TabIndex = 11;
			this.label6.Text = "Giường";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoGiuong.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoGiuong.Location = new global::System.Drawing.Point(554, 137);
			this.txtSoGiuong.Name = "txtSoGiuong";
			this.txtSoGiuong.ReadOnly = true;
			this.txtSoGiuong.Size = new global::System.Drawing.Size(174, 21);
			this.txtSoGiuong.TabIndex = 1;
			this.txtSoGiuong.TabStop = false;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(6, 138);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(111, 18);
			this.label5.TabIndex = 9;
			this.label5.Text = "Buồng";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoPhong.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhong.Location = new global::System.Drawing.Point(123, 137);
			this.txtSoPhong.Name = "txtSoPhong";
			this.txtSoPhong.ReadOnly = true;
			this.txtSoPhong.Size = new global::System.Drawing.Size(335, 21);
			this.txtSoPhong.TabIndex = 1;
			this.txtSoPhong.TabStop = false;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(554, 54);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(174, 21);
			this.txtSoBHYT.TabIndex = 1;
			this.txtSoBHYT.TabStop = false;
			this.label3.Location = new global::System.Drawing.Point(464, 57);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 15);
			this.label3.TabIndex = 4;
			this.label3.Text = "Mã thẻ BHYT";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(123, 54);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(335, 21);
			this.txtPatient_Name.TabIndex = 1;
			this.txtPatient_Name.TabStop = false;
			this.label2.Location = new global::System.Drawing.Point(6, 57);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(111, 18);
			this.label2.TabIndex = 2;
			this.label2.Text = "Họ và tên ";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_ID.Location = new global::System.Drawing.Point(323, 29);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(135, 21);
			this.txtPatient_ID.TabIndex = 1;
			this.txtPatient_ID.TabStop = false;
			this.label1.Location = new global::System.Drawing.Point(258, 31);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 18);
			this.label1.TabIndex = 0;
			this.label1.Text = "Id BN";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label11.Location = new global::System.Drawing.Point(6, 125);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(111, 18);
			this.label11.TabIndex = 15;
			this.label11.Text = "Khoa chuyển";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhut.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtPhut.Location = new global::System.Drawing.Point(469, 66);
			this.txtPhut.MaxLength = 2;
			this.txtPhut.Name = "txtPhut";
			this.txtPhut.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtPhut.Size = new global::System.Drawing.Size(41, 21);
			this.txtPhut.TabIndex = 8;
			this.txtPhut.Text = "0";
			this.txtPhut.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox = this.txtPhut;
			int[] bits = new int[4];
			numericEditBox.Value = new decimal(bits);
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(426, 68);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(32, 15);
			this.label10.TabIndex = 12;
			this.label10.Text = "Phút";
			this.txtGio.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtGio.Location = new global::System.Drawing.Point(372, 66);
			this.txtGio.MaxLength = 2;
			this.txtGio.Name = "txtGio";
			this.txtGio.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtGio.Size = new global::System.Drawing.Size(41, 21);
			this.txtGio.TabIndex = 7;
			this.txtGio.Text = "0";
			this.txtGio.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox2 = this.txtGio;
			bits = new int[4];
			numericEditBox2.Value = new decimal(bits);
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(329, 70);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(27, 15);
			this.label9.TabIndex = 10;
			this.label9.Text = "Giờ";
			this.label8.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label8.Location = new global::System.Drawing.Point(6, 67);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(111, 18);
			this.label8.TabIndex = 1;
			this.label8.Text = "Ngày chuyển khoa";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtNgayChuyen.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayChuyen.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayChuyen.DropDownCalendar.Name = "";
			this.dtNgayChuyen.Location = new global::System.Drawing.Point(123, 66);
			this.dtNgayChuyen.Name = "dtNgayChuyen";
			this.dtNgayChuyen.ShowUpDown = true;
			this.dtNgayChuyen.Size = new global::System.Drawing.Size(185, 21);
			this.dtNgayChuyen.TabIndex = 6;
			this.dtNgayChuyen.Value = new global::System.DateTime(2014, 3, 7, 0, 0, 0, 0);
			this.dtNgayChuyen.ValueChanged += new global::System.EventHandler(this.dtNgayChuyen_ValueChanged);
			this.dtNgayChuyen.TextChanged += new global::System.EventHandler(this.dtNgayChuyen_TextChanged);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(408, 523);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(143, 37);
			this.cmdExit.TabIndex = 13;
			this.cmdExit.Text = "Hủy bỏ";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(254, 523);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(143, 37);
			this.cmdSave.TabIndex = 12;
			this.cmdSave.Text = "Chuyển khoa";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.uiGroupBox1.Controls.Add(this.lblMsg);
			this.uiGroupBox1.Controls.Add(this.txtKhoanoitru);
			this.uiGroupBox1.Controls.Add(this.label26);
			this.uiGroupBox1.Controls.Add(this.label25);
			this.uiGroupBox1.Controls.Add(this.label24);
			this.uiGroupBox1.Controls.Add(this.txtHour2Cal);
			this.uiGroupBox1.Controls.Add(this.txtTotalHour);
			this.uiGroupBox1.Controls.Add(this.label14);
			this.uiGroupBox1.Controls.Add(this.chkAutoCal);
			this.uiGroupBox1.Controls.Add(this.label22);
			this.uiGroupBox1.Controls.Add(this.txtSoluong);
			this.uiGroupBox1.Controls.Add(this.label21);
			this.uiGroupBox1.Controls.Add(this.txtPhutvao);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Controls.Add(this.label19);
			this.uiGroupBox1.Controls.Add(this.txtPhut);
			this.uiGroupBox1.Controls.Add(this.txtGiovao);
			this.uiGroupBox1.Controls.Add(this.label10);
			this.uiGroupBox1.Controls.Add(this.label20);
			this.uiGroupBox1.Controls.Add(this.txtGio);
			this.uiGroupBox1.Controls.Add(this.dtNgayvao);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.label13);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.dtNgayChuyen);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 172);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(790, 329);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Thông tin Khoa nội trú chuyển đến";
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 293);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(790, 33);
			this.lblMsg.TabIndex = 502;
			this.lblMsg.Text = "msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtKhoanoitru._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoanoitru._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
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
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(123, 122);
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
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(605, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 11;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = null;
			this.label26.AutoSize = true;
			this.label26.Location = new global::System.Drawing.Point(734, 64);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(33, 15);
			this.label26.TabIndex = 500;
			this.label26.Text = "(giờ)";
			this.label25.AutoSize = true;
			this.label25.Location = new global::System.Drawing.Point(734, 36);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(33, 15);
			this.label25.TabIndex = 499;
			this.label25.Text = "(giờ)";
			this.label24.Location = new global::System.Drawing.Point(516, 36);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(107, 18);
			this.label24.TabIndex = 498;
			this.label24.Text = "Tính tròn ngày >=";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtHour2Cal.BackColor = global::System.Drawing.Color.White;
			this.txtHour2Cal.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHour2Cal.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHour2Cal.ForeColor = global::System.Drawing.Color.Navy;
			this.txtHour2Cal.Location = new global::System.Drawing.Point(629, 34);
			this.txtHour2Cal.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtHour2Cal.Name = "txtHour2Cal";
			this.txtHour2Cal.ReadOnly = true;
			this.txtHour2Cal.Size = new global::System.Drawing.Size(99, 21);
			this.txtHour2Cal.TabIndex = 5;
			this.txtHour2Cal.TabStop = false;
			this.txtHour2Cal.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtTotalHour.BackColor = global::System.Drawing.Color.White;
			this.txtTotalHour.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTotalHour.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTotalHour.ForeColor = global::System.Drawing.Color.Navy;
			this.txtTotalHour.Location = new global::System.Drawing.Point(629, 61);
			this.txtTotalHour.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtTotalHour.Name = "txtTotalHour";
			this.txtTotalHour.ReadOnly = true;
			this.txtTotalHour.Size = new global::System.Drawing.Size(99, 21);
			this.txtTotalHour.TabIndex = 9;
			this.txtTotalHour.TabStop = false;
			this.txtTotalHour.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label14.Location = new global::System.Drawing.Point(551, 64);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(72, 18);
			this.label14.TabIndex = 495;
			this.label14.Text = "Tổng giờ:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkAutoCal.AutoSize = true;
			this.chkAutoCal.Checked = true;
			this.chkAutoCal.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkAutoCal.Location = new global::System.Drawing.Point(372, 96);
			this.chkAutoCal.Name = "chkAutoCal";
			this.chkAutoCal.Size = new global::System.Drawing.Size(201, 19);
			this.chkAutoCal.TabIndex = 6;
			this.chkAutoCal.TabStop = false;
			this.chkAutoCal.Text = "Tự động tính số ngày nằm viện?";
			this.toolTip1.SetToolTip(this.chkAutoCal, "Check mục này nếu muốn hệ thống tự động tính số ngày nằm viện");
			this.chkAutoCal.UseVisualStyleBackColor = true;
			this.label22.AutoSize = true;
			this.label22.Location = new global::System.Drawing.Point(320, 98);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(41, 15);
			this.label22.TabIndex = 26;
			this.label22.Text = "(ngày)";
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.ForeColor = global::System.Drawing.Color.Navy;
			this.txtSoluong.Location = new global::System.Drawing.Point(123, 95);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(185, 21);
			this.txtSoluong.TabIndex = 10;
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label21.Location = new global::System.Drawing.Point(6, 95);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(111, 18);
			this.label21.TabIndex = 17;
			this.label21.Text = "Tổng số ngày:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhutvao.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtPhutvao.Location = new global::System.Drawing.Point(469, 34);
			this.txtPhutvao.MaxLength = 2;
			this.txtPhutvao.Name = "txtPhutvao";
			this.txtPhutvao.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtPhutvao.ReadOnly = true;
			this.txtPhutvao.Size = new global::System.Drawing.Size(41, 21);
			this.txtPhutvao.TabIndex = 4;
			this.txtPhutvao.TabStop = false;
			this.txtPhutvao.Text = "0";
			this.txtPhutvao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox3 = this.txtPhutvao;
			bits = new int[4];
			numericEditBox3.Value = new decimal(bits);
			this.label19.AutoSize = true;
			this.label19.Location = new global::System.Drawing.Point(426, 36);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(32, 15);
			this.label19.TabIndex = 16;
			this.label19.Text = "Phút";
			this.txtGiovao.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtGiovao.Location = new global::System.Drawing.Point(372, 34);
			this.txtGiovao.MaxLength = 2;
			this.txtGiovao.Name = "txtGiovao";
			this.txtGiovao.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtGiovao.ReadOnly = true;
			this.txtGiovao.Size = new global::System.Drawing.Size(41, 21);
			this.txtGiovao.TabIndex = 3;
			this.txtGiovao.TabStop = false;
			this.txtGiovao.Text = "0";
			this.txtGiovao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox4 = this.txtGiovao;
			bits = new int[4];
			numericEditBox4.Value = new decimal(bits);
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(329, 38);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(27, 15);
			this.label20.TabIndex = 15;
			this.label20.Text = "Giờ";
			this.dtNgayvao.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayvao.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayvao.DropDownCalendar.Name = "";
			this.dtNgayvao.Location = new global::System.Drawing.Point(123, 36);
			this.dtNgayvao.Name = "dtNgayvao";
			this.dtNgayvao.ReadOnly = true;
			this.dtNgayvao.ShowUpDown = true;
			this.dtNgayvao.Size = new global::System.Drawing.Size(185, 21);
			this.dtNgayvao.TabIndex = 2;
			this.dtNgayvao.TabStop = false;
			this.dtNgayvao.Value = new global::System.DateTime(2014, 3, 7, 0, 0, 0, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Red;
			this.label13.Location = new global::System.Drawing.Point(6, 36);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(111, 18);
			this.label13.TabIndex = 10;
			this.label13.Text = "Ngày vào khoa:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(790, 568);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.grpThongTinBN);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChuyenKhoa";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển khoa điều trị";
			base.Load += new global::System.EventHandler(this.frm_ChuyenKhoa_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChuyenKhoa_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).EndInit();
			this.grpThongTinBN.ResumeLayout(false);
			this.grpThongTinBN.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040023C2 RID: 9154
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040023C3 RID: 9155
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinBN;

		// Token: 0x040023C4 RID: 9156
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x040023C5 RID: 9157
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040023C6 RID: 9158
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x040023C7 RID: 9159
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040023C8 RID: 9160
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040023C9 RID: 9161
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040023CA RID: 9162
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartmentName;

		// Token: 0x040023CB RID: 9163
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040023CC RID: 9164
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoGiuong;

		// Token: 0x040023CD RID: 9165
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040023CE RID: 9166
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhong;

		// Token: 0x040023CF RID: 9167
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040023D0 RID: 9168
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040023D1 RID: 9169
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayChuyen;

		// Token: 0x040023D2 RID: 9170
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040023D3 RID: 9171
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtPhut;

		// Token: 0x040023D4 RID: 9172
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040023D5 RID: 9173
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtGio;

		// Token: 0x040023D6 RID: 9174
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040023D7 RID: 9175
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040023D8 RID: 9176
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040023D9 RID: 9177
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x040023DA RID: 9178
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x040023DB RID: 9179
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040023DC RID: 9180
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x040023DD RID: 9181
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040023DE RID: 9182
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNamSinh;

		// Token: 0x040023DF RID: 9183
		private global::System.Windows.Forms.Label label18;

		// Token: 0x040023E0 RID: 9184
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientSex;

		// Token: 0x040023E1 RID: 9185
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartment_ID;

		// Token: 0x040023E2 RID: 9186
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040023E3 RID: 9187
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040023E4 RID: 9188
		public global::Janus.Windows.GridEX.EditControls.EditBox txtPatientDept_ID;

		// Token: 0x040023E5 RID: 9189
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040023E6 RID: 9190
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtPhutvao;

		// Token: 0x040023E7 RID: 9191
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040023E8 RID: 9192
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtGiovao;

		// Token: 0x040023E9 RID: 9193
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040023EA RID: 9194
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayvao;

		// Token: 0x040023EB RID: 9195
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040023EC RID: 9196
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x040023ED RID: 9197
		private global::System.Windows.Forms.CheckBox chkAutoCal;

		// Token: 0x040023EE RID: 9198
		private global::System.Windows.Forms.Label label26;

		// Token: 0x040023EF RID: 9199
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040023F0 RID: 9200
		private global::System.Windows.Forms.Label label24;

		// Token: 0x040023F1 RID: 9201
		private global::MaskedTextBox.MaskedTextBox txtHour2Cal;

		// Token: 0x040023F2 RID: 9202
		private global::MaskedTextBox.MaskedTextBox txtTotalHour;

		// Token: 0x040023F3 RID: 9203
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040023F4 RID: 9204
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x040023F5 RID: 9205
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040023F6 RID: 9206
		private global::System.Windows.Forms.Label lblMsg;
	}
}
