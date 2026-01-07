namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E8 RID: 232
	public partial class frm_Chuyengiuong : global::System.Windows.Forms.Form
	{
		// Token: 0x06001673 RID: 5747 RVA: 0x002C5080 File Offset: 0x002C3280
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x002C50B8 File Offset: 0x002C32B8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Chuyengiuong));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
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
			this.editBox1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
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
			this.txtPatientDept_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grpThongTinChuyenKhoa = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtGia = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.txtBedCode = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtRoom_code = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cboGia = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.lblGiaBG = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.txtHour2Cal = new global::MaskedTextBox.MaskedTextBox();
			this.txtTotalHour = new global::MaskedTextBox.MaskedTextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.chkAutoCal = new global::System.Windows.Forms.CheckBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtPhutvao = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtGiovao = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.dtNgayvao = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label21 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.grdBuong = new global::Janus.Windows.GridEX.GridEX();
			this.grdGiuong = new global::Janus.Windows.GridEX.GridEX();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtPhut = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtGio = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.dtNgayChuyen = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHelp = new global::Janus.Windows.EditControls.UIButton();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtsoluongghep = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.chkGhepgiuong = new global::System.Windows.Forms.CheckBox();
			this.lblsoluongghep = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).BeginInit();
			this.grpThongTinBN.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinChuyenKhoa).BeginInit();
			this.grpThongTinChuyenKhoa.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboGia).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuong).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGiuong).BeginInit();
			base.SuspendLayout();
			this.grpThongTinBN.Controls.Add(this.txtDepartment_ID);
			this.grpThongTinBN.Controls.Add(this.label18);
			this.grpThongTinBN.Controls.Add(this.txtPatientSex);
			this.grpThongTinBN.Controls.Add(this.label17);
			this.grpThongTinBN.Controls.Add(this.txtTuoi);
			this.grpThongTinBN.Controls.Add(this.label16);
			this.grpThongTinBN.Controls.Add(this.txtNamSinh);
			this.grpThongTinBN.Controls.Add(this.txtMaLanKham);
			this.grpThongTinBN.Controls.Add(this.label15);
			this.grpThongTinBN.Controls.Add(this.editBox1);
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
			this.grpThongTinBN.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinBN.Location = new global::System.Drawing.Point(6, 1);
			this.grpThongTinBN.Name = "grpThongTinBN";
			this.grpThongTinBN.Size = new global::System.Drawing.Size(772, 173);
			this.grpThongTinBN.TabIndex = 0;
			this.grpThongTinBN.Text = "Thông tin bệnh nhân";
			this.grpThongTinBN.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.VS2005;
			this.txtDepartment_ID.Location = new global::System.Drawing.Point(557, 21);
			this.txtDepartment_ID.Name = "txtDepartment_ID";
			this.txtDepartment_ID.ReadOnly = true;
			this.txtDepartment_ID.Size = new global::System.Drawing.Size(60, 21);
			this.txtDepartment_ID.TabIndex = 1;
			this.txtDepartment_ID.TabStop = false;
			this.txtDepartment_ID.Visible = false;
			this.label18.Location = new global::System.Drawing.Point(467, 75);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(82, 15);
			this.label18.TabIndex = 50;
			this.label18.Text = "Giới tính";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientSex.Location = new global::System.Drawing.Point(557, 73);
			this.txtPatientSex.Name = "txtPatientSex";
			this.txtPatientSex.ReadOnly = true;
			this.txtPatientSex.Size = new global::System.Drawing.Size(174, 21);
			this.txtPatientSex.TabIndex = 1;
			this.txtPatientSex.TabStop = false;
			this.label17.Location = new global::System.Drawing.Point(261, 75);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(59, 15);
			this.label17.TabIndex = 49;
			this.label17.Text = "Tuổi";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTuoi.Location = new global::System.Drawing.Point(326, 73);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(135, 21);
			this.txtTuoi.TabIndex = 1;
			this.txtTuoi.TabStop = false;
			this.label16.Location = new global::System.Drawing.Point(9, 75);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(111, 18);
			this.label16.TabIndex = 48;
			this.label16.Text = "Năm sinh";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNamSinh.Location = new global::System.Drawing.Point(126, 73);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(129, 21);
			this.txtNamSinh.TabIndex = 1;
			this.txtNamSinh.TabStop = false;
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtMaLanKham.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(126, 20);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(129, 21);
			this.txtMaLanKham.TabIndex = 0;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.Navy;
			this.label15.Location = new global::System.Drawing.Point(9, 23);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(111, 15);
			this.label15.TabIndex = 47;
			this.label15.Text = "Mã lượt khám";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.editBox1.Enabled = false;
			this.editBox1.Location = new global::System.Drawing.Point(550, 19);
			this.editBox1.Name = "editBox1";
			this.editBox1.ReadOnly = true;
			this.editBox1.Size = new global::System.Drawing.Size(10, 21);
			this.editBox1.TabIndex = 1;
			this.editBox1.TabStop = false;
			this.editBox1.Visible = false;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(9, 101);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(111, 18);
			this.label7.TabIndex = 46;
			this.label7.Text = "Khoa điều trị";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDepartmentName.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDepartmentName.Location = new global::System.Drawing.Point(126, 102);
			this.txtDepartmentName.Name = "txtDepartmentName";
			this.txtDepartmentName.ReadOnly = true;
			this.txtDepartmentName.Size = new global::System.Drawing.Size(605, 21);
			this.txtDepartmentName.TabIndex = 1;
			this.txtDepartmentName.TabStop = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(467, 129);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(82, 15);
			this.label6.TabIndex = 45;
			this.label6.Text = "Giường";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoGiuong.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoGiuong.Location = new global::System.Drawing.Point(557, 128);
			this.txtSoGiuong.Name = "txtSoGiuong";
			this.txtSoGiuong.ReadOnly = true;
			this.txtSoGiuong.Size = new global::System.Drawing.Size(174, 21);
			this.txtSoGiuong.TabIndex = 1;
			this.txtSoGiuong.TabStop = false;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(9, 129);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(111, 18);
			this.label5.TabIndex = 44;
			this.label5.Text = "Buồng";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoPhong.ButtonFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhong.Location = new global::System.Drawing.Point(126, 128);
			this.txtSoPhong.Name = "txtSoPhong";
			this.txtSoPhong.ReadOnly = true;
			this.txtSoPhong.Size = new global::System.Drawing.Size(335, 21);
			this.txtSoPhong.TabIndex = 1;
			this.txtSoPhong.TabStop = false;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(557, 45);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(174, 21);
			this.txtSoBHYT.TabIndex = 1;
			this.txtSoBHYT.TabStop = false;
			this.label3.Location = new global::System.Drawing.Point(467, 48);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 15);
			this.label3.TabIndex = 43;
			this.label3.Text = "Mã thẻ BHYT";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(126, 45);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(335, 21);
			this.txtPatient_Name.TabIndex = 1;
			this.txtPatient_Name.TabStop = false;
			this.label2.Location = new global::System.Drawing.Point(9, 48);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(111, 18);
			this.label2.TabIndex = 42;
			this.label2.Text = "Họ và tên ";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_ID.Location = new global::System.Drawing.Point(326, 20);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(135, 21);
			this.txtPatient_ID.TabIndex = 1;
			this.txtPatient_ID.TabStop = false;
			this.label1.Location = new global::System.Drawing.Point(261, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 18);
			this.label1.TabIndex = 29;
			this.label1.Text = "Id BN";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientDept_ID.Enabled = false;
			this.txtPatientDept_ID.Location = new global::System.Drawing.Point(752, 19);
			this.txtPatientDept_ID.Name = "txtPatientDept_ID";
			this.txtPatientDept_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtPatientDept_ID.TabIndex = 12;
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtsoluongghep);
			this.grpThongTinChuyenKhoa.Controls.Add(this.chkGhepgiuong);
			this.grpThongTinChuyenKhoa.Controls.Add(this.lblsoluongghep);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtGia);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtBedCode);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtRoom_code);
			this.grpThongTinChuyenKhoa.Controls.Add(this.cboGia);
			this.grpThongTinChuyenKhoa.Controls.Add(this.lblGiaBG);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label13);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label12);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label26);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label25);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label24);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtHour2Cal);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtTotalHour);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label14);
			this.grpThongTinChuyenKhoa.Controls.Add(this.chkAutoCal);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label22);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtSoluong);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label23);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtPhutvao);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label19);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtGiovao);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label20);
			this.grpThongTinChuyenKhoa.Controls.Add(this.dtNgayvao);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label21);
			this.grpThongTinChuyenKhoa.Controls.Add(this.panel1);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label11);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtPhut);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label10);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtGio);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label9);
			this.grpThongTinChuyenKhoa.Controls.Add(this.label8);
			this.grpThongTinChuyenKhoa.Controls.Add(this.dtNgayChuyen);
			this.grpThongTinChuyenKhoa.Controls.Add(this.txtPatientDept_ID);
			this.grpThongTinChuyenKhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinChuyenKhoa.Location = new global::System.Drawing.Point(6, 180);
			this.grpThongTinChuyenKhoa.Name = "grpThongTinChuyenKhoa";
			this.grpThongTinChuyenKhoa.Size = new global::System.Drawing.Size(772, 340);
			this.grpThongTinChuyenKhoa.TabIndex = 1;
			this.grpThongTinChuyenKhoa.Text = "Thông tin chuyển giường";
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
			this.txtGia.Location = new global::System.Drawing.Point(126, 126);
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
			this.txtGia.Size = new global::System.Drawing.Size(81, 21);
			this.txtGia.splitChar = '@';
			this.txtGia.splitCharIDAndCode = '#';
			this.txtGia.TabIndex = 9;
			this.txtGia.TakeCode = true;
			this.txtGia.txtMyCode = null;
			this.txtGia.txtMyCode_Edit = null;
			this.txtGia.txtMyID = null;
			this.txtGia.txtMyID_Edit = null;
			this.txtGia.txtMyName = null;
			this.txtGia.txtMyName_Edit = null;
			this.txtGia.txtNext = this.cmdSave;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(565, 527);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(102, 29);
			this.cmdSave.TabIndex = 10;
			this.cmdSave.Text = "Đồng ý";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click_1);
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
			this.txtBedCode.Location = new global::System.Drawing.Point(521, 99);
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
			this.txtBedCode.Size = new global::System.Drawing.Size(241, 21);
			this.txtBedCode.splitChar = '@';
			this.txtBedCode.splitCharIDAndCode = '#';
			this.txtBedCode.TabIndex = 8;
			this.txtBedCode.TakeCode = false;
			this.txtBedCode.txtMyCode = null;
			this.txtBedCode.txtMyCode_Edit = null;
			this.txtBedCode.txtMyID = null;
			this.txtBedCode.txtMyID_Edit = null;
			this.txtBedCode.txtMyName = null;
			this.txtBedCode.txtMyName_Edit = null;
			this.txtBedCode.txtNext = null;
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
			this.txtRoom_code.Location = new global::System.Drawing.Point(126, 100);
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
			this.txtRoom_code.Size = new global::System.Drawing.Size(290, 21);
			this.txtRoom_code.splitChar = '@';
			this.txtRoom_code.splitCharIDAndCode = '#';
			this.txtRoom_code.TabIndex = 7;
			this.txtRoom_code.TakeCode = false;
			this.txtRoom_code.txtMyCode = null;
			this.txtRoom_code.txtMyCode_Edit = null;
			this.txtRoom_code.txtMyID = null;
			this.txtRoom_code.txtMyID_Edit = null;
			this.txtRoom_code.txtMyName = null;
			this.txtRoom_code.txtMyName_Edit = null;
			this.txtRoom_code.txtNext = null;
			this.cboGia.AllowDrop = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboGia_DesignTimeLayout.LayoutString");
			this.cboGia.DesignTimeLayout = gridEXLayout;
			this.cboGia.DisplayMember = "_name";
			this.cboGia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboGia.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboGia.Location = new global::System.Drawing.Point(210, 126);
			this.cboGia.Name = "cboGia";
			this.cboGia.SelectedIndex = -1;
			this.cboGia.SelectedItem = null;
			this.cboGia.Size = new global::System.Drawing.Size(552, 21);
			this.cboGia.TabIndex = 9;
			this.cboGia.TabStop = false;
			this.cboGia.Text = "CHỌN GIÁ BUỒNG GIƯỜNG";
			this.cboGia.ValueMember = "ID";
			this.cboGia.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.lblGiaBG.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblGiaBG.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblGiaBG.ForeColor = global::System.Drawing.Color.Red;
			this.lblGiaBG.Location = new global::System.Drawing.Point(24, 126);
			this.lblGiaBG.Name = "lblGiaBG";
			this.lblGiaBG.Size = new global::System.Drawing.Size(96, 18);
			this.lblGiaBG.TabIndex = 501;
			this.lblGiaBG.Text = "Chọn giá:";
			this.lblGiaBG.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label13.AutoSize = true;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Red;
			this.label13.Location = new global::System.Drawing.Point(429, 102);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(80, 15);
			this.label13.TabIndex = 500;
			this.label13.Text = "Chọn giường";
			this.label12.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Red;
			this.label12.Location = new global::System.Drawing.Point(24, 99);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(96, 18);
			this.label12.TabIndex = 499;
			this.label12.Text = "Chọn buồng";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.AutoSize = true;
			this.label26.Location = new global::System.Drawing.Point(714, 47);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(32, 15);
			this.label26.TabIndex = 494;
			this.label26.Text = "(giờ)";
			this.label25.AutoSize = true;
			this.label25.Location = new global::System.Drawing.Point(714, 19);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(32, 15);
			this.label25.TabIndex = 493;
			this.label25.Text = "(giờ)";
			this.label24.Location = new global::System.Drawing.Point(519, 19);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(107, 18);
			this.label24.TabIndex = 492;
			this.label24.Text = "Tính tròn ngày >=";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtHour2Cal.BackColor = global::System.Drawing.Color.White;
			this.txtHour2Cal.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHour2Cal.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHour2Cal.ForeColor = global::System.Drawing.Color.Navy;
			this.txtHour2Cal.Location = new global::System.Drawing.Point(632, 17);
			this.txtHour2Cal.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtHour2Cal.Name = "txtHour2Cal";
			this.txtHour2Cal.ReadOnly = true;
			this.txtHour2Cal.Size = new global::System.Drawing.Size(76, 21);
			this.txtHour2Cal.TabIndex = 1;
			this.txtHour2Cal.TabStop = false;
			this.txtHour2Cal.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtTotalHour.BackColor = global::System.Drawing.Color.White;
			this.txtTotalHour.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTotalHour.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTotalHour.ForeColor = global::System.Drawing.Color.Navy;
			this.txtTotalHour.Location = new global::System.Drawing.Point(632, 44);
			this.txtTotalHour.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtTotalHour.Name = "txtTotalHour";
			this.txtTotalHour.ReadOnly = true;
			this.txtTotalHour.Size = new global::System.Drawing.Size(76, 21);
			this.txtTotalHour.TabIndex = 5;
			this.txtTotalHour.TabStop = false;
			this.txtTotalHour.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label14.Location = new global::System.Drawing.Point(554, 47);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(72, 18);
			this.label14.TabIndex = 489;
			this.label14.Text = "Tổng giờ:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkAutoCal.AutoSize = true;
			this.chkAutoCal.Checked = true;
			this.chkAutoCal.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkAutoCal.Location = new global::System.Drawing.Point(253, 75);
			this.chkAutoCal.Name = "chkAutoCal";
			this.chkAutoCal.Size = new global::System.Drawing.Size(199, 19);
			this.chkAutoCal.TabIndex = 7;
			this.chkAutoCal.TabStop = false;
			this.chkAutoCal.Text = "Tự động tính số ngày nằm viện?";
			this.chkAutoCal.UseVisualStyleBackColor = true;
			this.label22.AutoSize = true;
			this.label22.Location = new global::System.Drawing.Point(210, 75);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(41, 15);
			this.label22.TabIndex = 487;
			this.label22.Text = "(ngày)";
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.ForeColor = global::System.Drawing.Color.Navy;
			this.txtSoluong.Location = new global::System.Drawing.Point(126, 73);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(81, 21);
			this.txtSoluong.TabIndex = 6;
			this.txtSoluong.TabStop = false;
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label23.Location = new global::System.Drawing.Point(9, 73);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(111, 18);
			this.label23.TabIndex = 485;
			this.label23.Text = "Tổng số ngày:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhutvao.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtPhutvao.Location = new global::System.Drawing.Point(472, 17);
			this.txtPhutvao.MaxLength = 2;
			this.txtPhutvao.Name = "txtPhutvao";
			this.txtPhutvao.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtPhutvao.ReadOnly = true;
			this.txtPhutvao.Size = new global::System.Drawing.Size(41, 21);
			this.txtPhutvao.TabIndex = 1;
			this.txtPhutvao.TabStop = false;
			this.txtPhutvao.Text = "0";
			this.txtPhutvao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox = this.txtPhutvao;
			int[] bits = new int[4];
			numericEditBox.Value = new decimal(bits);
			this.label19.AutoSize = true;
			this.label19.Location = new global::System.Drawing.Point(429, 19);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(32, 15);
			this.label19.TabIndex = 484;
			this.label19.Text = "Phút";
			this.txtGiovao.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtGiovao.Location = new global::System.Drawing.Point(375, 17);
			this.txtGiovao.MaxLength = 2;
			this.txtGiovao.Name = "txtGiovao";
			this.txtGiovao.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtGiovao.ReadOnly = true;
			this.txtGiovao.Size = new global::System.Drawing.Size(41, 21);
			this.txtGiovao.TabIndex = 1;
			this.txtGiovao.TabStop = false;
			this.txtGiovao.Text = "0";
			this.txtGiovao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox2 = this.txtGiovao;
			bits = new int[4];
			numericEditBox2.Value = new decimal(bits);
			this.label20.AutoSize = true;
			this.label20.Location = new global::System.Drawing.Point(332, 21);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(26, 15);
			this.label20.TabIndex = 483;
			this.label20.Text = "Giờ";
			this.dtNgayvao.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayvao.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayvao.DropDownCalendar.Name = "";
			this.dtNgayvao.Location = new global::System.Drawing.Point(126, 19);
			this.dtNgayvao.Name = "dtNgayvao";
			this.dtNgayvao.ReadOnly = true;
			this.dtNgayvao.ShowUpDown = true;
			this.dtNgayvao.Size = new global::System.Drawing.Size(185, 21);
			this.dtNgayvao.TabIndex = 1;
			this.dtNgayvao.TabStop = false;
			this.dtNgayvao.Value = new global::System.DateTime(2014, 3, 7, 0, 0, 0, 0);
			this.label21.Location = new global::System.Drawing.Point(9, 22);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(111, 18);
			this.label21.TabIndex = 479;
			this.label21.Text = "Ngày vào:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(3, 161);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(766, 176);
			this.panel1.TabIndex = 478;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.grdBuong);
			this.splitContainer1.Panel2.Controls.Add(this.grdGiuong);
			this.splitContainer1.Size = new global::System.Drawing.Size(766, 176);
			this.splitContainer1.SplitterDistance = 387;
			this.splitContainer1.TabIndex = 0;
			this.splitContainer1.TabStop = false;
			this.grdBuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdBuong.AutomaticSort = false;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdBuong_DesignTimeLayout.LayoutString");
			this.grdBuong.DesignTimeLayout = gridEXLayout2;
			this.grdBuong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdBuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdBuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdBuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdBuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdBuong.GroupByBoxVisible = false;
			this.grdBuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdBuong.Location = new global::System.Drawing.Point(0, 0);
			this.grdBuong.Name = "grdBuong";
			this.grdBuong.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdBuong.Size = new global::System.Drawing.Size(387, 176);
			this.grdBuong.TabIndex = 9;
			this.grdBuong.TabStop = false;
			this.grdBuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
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
			this.grdGiuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdGiuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdGiuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdGiuong.GroupByBoxVisible = false;
			this.grdGiuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdGiuong.Location = new global::System.Drawing.Point(0, 0);
			this.grdGiuong.Name = "grdGiuong";
			this.grdGiuong.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdGiuong.Size = new global::System.Drawing.Size(375, 176);
			this.grdGiuong.TabIndex = 10;
			this.grdGiuong.TabStop = false;
			this.grdGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(720, 20);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(19, 15);
			this.label11.TabIndex = 475;
			this.label11.Text = "&ID";
			this.txtPhut.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtPhut.Location = new global::System.Drawing.Point(472, 44);
			this.txtPhut.MaxLength = 2;
			this.txtPhut.Name = "txtPhut";
			this.txtPhut.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtPhut.Size = new global::System.Drawing.Size(41, 21);
			this.txtPhut.TabIndex = 4;
			this.txtPhut.Text = "0";
			this.txtPhut.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox3 = this.txtPhut;
			bits = new int[4];
			numericEditBox3.Value = new decimal(bits);
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(429, 50);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(32, 15);
			this.label10.TabIndex = 12;
			this.label10.Text = "Phút";
			this.txtGio.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtGio.Location = new global::System.Drawing.Point(375, 46);
			this.txtGio.MaxLength = 2;
			this.txtGio.Name = "txtGio";
			this.txtGio.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtGio.Size = new global::System.Drawing.Size(41, 21);
			this.txtGio.TabIndex = 3;
			this.txtGio.Text = "0";
			this.txtGio.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox4 = this.txtGio;
			bits = new int[4];
			numericEditBox4.Value = new decimal(bits);
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(332, 50);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(26, 15);
			this.label9.TabIndex = 10;
			this.label9.Text = "Giờ";
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Red;
			this.label8.Location = new global::System.Drawing.Point(43, 49);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(77, 15);
			this.label8.TabIndex = 1;
			this.label8.Text = "Ngày chuyển";
			this.dtNgayChuyen.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayChuyen.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayChuyen.DropDownCalendar.Name = "";
			this.dtNgayChuyen.Location = new global::System.Drawing.Point(126, 46);
			this.dtNgayChuyen.Name = "dtNgayChuyen";
			this.dtNgayChuyen.ShowUpDown = true;
			this.dtNgayChuyen.Size = new global::System.Drawing.Size(185, 21);
			this.dtNgayChuyen.TabIndex = 2;
			this.dtNgayChuyen.Value = new global::System.DateTime(2014, 4, 6, 0, 0, 0, 0);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(673, 527);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(102, 29);
			this.cmdExit.TabIndex = 12;
			this.cmdExit.Text = "Thoát";
			this.cmdHelp.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHelp.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHelp.Image");
			this.cmdHelp.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHelp.Location = new global::System.Drawing.Point(9, 526);
			this.cmdHelp.Name = "cmdHelp";
			this.cmdHelp.Size = new global::System.Drawing.Size(102, 29);
			this.cmdHelp.TabIndex = 13;
			this.cmdHelp.TabStop = false;
			this.cmdHelp.Text = "Trợ giúp";
			this.cmdHelp.Visible = false;
			this.lblMsg.Location = new global::System.Drawing.Point(117, 527);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(438, 32);
			this.lblMsg.TabIndex = 19;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtsoluongghep.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtsoluongghep.Location = new global::System.Drawing.Point(679, 73);
			this.txtsoluongghep.MaxLength = 2;
			this.txtsoluongghep.Name = "txtsoluongghep";
			this.txtsoluongghep.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtsoluongghep.Size = new global::System.Drawing.Size(83, 21);
			this.txtsoluongghep.TabIndex = 517;
			this.txtsoluongghep.Text = "0";
			this.txtsoluongghep.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox5 = this.txtsoluongghep;
			bits = new int[4];
			numericEditBox5.Value = new decimal(bits);
			this.txtsoluongghep.Visible = false;
			this.txtsoluongghep.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.chkGhepgiuong.AutoSize = true;
			this.chkGhepgiuong.Location = new global::System.Drawing.Point(472, 74);
			this.chkGhepgiuong.Name = "chkGhepgiuong";
			this.chkGhepgiuong.Size = new global::System.Drawing.Size(97, 19);
			this.chkGhepgiuong.TabIndex = 516;
			this.chkGhepgiuong.Text = "Ghép giường";
			this.chkGhepgiuong.UseVisualStyleBackColor = true;
			this.chkGhepgiuong.CheckedChanged += new global::System.EventHandler(this.chkGhepgiuong_CheckedChanged);
			this.lblsoluongghep.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblsoluongghep.AutoSize = true;
			this.lblsoluongghep.ForeColor = global::System.Drawing.Color.Black;
			this.lblsoluongghep.Location = new global::System.Drawing.Point(616, 76);
			this.lblsoluongghep.Name = "lblsoluongghep";
			this.lblsoluongghep.Size = new global::System.Drawing.Size(59, 15);
			this.lblsoluongghep.TabIndex = 518;
			this.lblsoluongghep.Text = "Số lượng:";
			this.lblsoluongghep.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(790, 568);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.grpThongTinChuyenKhoa);
			base.Controls.Add(this.cmdHelp);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.grpThongTinBN);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Chuyengiuong";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển giường khoa điều trị";
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).EndInit();
			this.grpThongTinBN.ResumeLayout(false);
			this.grpThongTinBN.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinChuyenKhoa).EndInit();
			this.grpThongTinChuyenKhoa.ResumeLayout(false);
			this.grpThongTinChuyenKhoa.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboGia).EndInit();
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdBuong).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGiuong).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040025CF RID: 9679
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040025D0 RID: 9680
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinBN;

		// Token: 0x040025D1 RID: 9681
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinChuyenKhoa;

		// Token: 0x040025D2 RID: 9682
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040025D3 RID: 9683
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayChuyen;

		// Token: 0x040025D4 RID: 9684
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040025D5 RID: 9685
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtPhut;

		// Token: 0x040025D6 RID: 9686
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040025D7 RID: 9687
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtGio;

		// Token: 0x040025D8 RID: 9688
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040025D9 RID: 9689
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientDept_ID;

		// Token: 0x040025DA RID: 9690
		private global::Janus.Windows.EditControls.UIButton cmdHelp;

		// Token: 0x040025DB RID: 9691
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040025DC RID: 9692
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040025DD RID: 9693
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040025DE RID: 9694
		private global::Janus.Windows.GridEX.GridEX grdBuong;

		// Token: 0x040025DF RID: 9695
		private global::Janus.Windows.GridEX.GridEX grdGiuong;

		// Token: 0x040025E0 RID: 9696
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtPhutvao;

		// Token: 0x040025E1 RID: 9697
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040025E2 RID: 9698
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtGiovao;

		// Token: 0x040025E3 RID: 9699
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040025E4 RID: 9700
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayvao;

		// Token: 0x040025E5 RID: 9701
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040025E6 RID: 9702
		private global::System.Windows.Forms.CheckBox chkAutoCal;

		// Token: 0x040025E7 RID: 9703
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040025E8 RID: 9704
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x040025E9 RID: 9705
		private global::System.Windows.Forms.Label label23;

		// Token: 0x040025EA RID: 9706
		private global::System.Windows.Forms.Label label26;

		// Token: 0x040025EB RID: 9707
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040025EC RID: 9708
		private global::System.Windows.Forms.Label label24;

		// Token: 0x040025ED RID: 9709
		private global::MaskedTextBox.MaskedTextBox txtHour2Cal;

		// Token: 0x040025EE RID: 9710
		private global::MaskedTextBox.MaskedTextBox txtTotalHour;

		// Token: 0x040025EF RID: 9711
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040025F0 RID: 9712
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040025F1 RID: 9713
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartment_ID;

		// Token: 0x040025F2 RID: 9714
		private global::System.Windows.Forms.Label label18;

		// Token: 0x040025F3 RID: 9715
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientSex;

		// Token: 0x040025F4 RID: 9716
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040025F5 RID: 9717
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x040025F6 RID: 9718
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040025F7 RID: 9719
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNamSinh;

		// Token: 0x040025F8 RID: 9720
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x040025F9 RID: 9721
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040025FA RID: 9722
		public global::Janus.Windows.GridEX.EditControls.EditBox editBox1;

		// Token: 0x040025FB RID: 9723
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040025FC RID: 9724
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartmentName;

		// Token: 0x040025FD RID: 9725
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040025FE RID: 9726
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoGiuong;

		// Token: 0x040025FF RID: 9727
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002600 RID: 9728
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhong;

		// Token: 0x04002601 RID: 9729
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04002602 RID: 9730
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002603 RID: 9731
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04002604 RID: 9732
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002605 RID: 9733
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04002606 RID: 9734
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002607 RID: 9735
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBedCode;

		// Token: 0x04002608 RID: 9736
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtRoom_code;

		// Token: 0x04002609 RID: 9737
		private global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboGia;

		// Token: 0x0400260A RID: 9738
		private global::System.Windows.Forms.Label lblGiaBG;

		// Token: 0x0400260B RID: 9739
		private global::System.Windows.Forms.Label label13;

		// Token: 0x0400260C RID: 9740
		private global::System.Windows.Forms.Label label12;

		// Token: 0x0400260D RID: 9741
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtGia;

		// Token: 0x0400260E RID: 9742
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400260F RID: 9743
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtsoluongghep;

		// Token: 0x04002610 RID: 9744
		private global::System.Windows.Forms.CheckBox chkGhepgiuong;

		// Token: 0x04002611 RID: 9745
		private global::System.Windows.Forms.Label lblsoluongghep;
	}
}
