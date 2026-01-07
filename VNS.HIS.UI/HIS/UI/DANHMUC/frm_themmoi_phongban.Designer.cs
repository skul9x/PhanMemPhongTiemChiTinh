namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010D RID: 269
	public partial class frm_themmoi_phongban : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C35 RID: 7221 RVA: 0x00375A34 File Offset: 0x00373C34
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00375A6C File Offset: 0x00373C6C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_phongban));
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.cmdGhi = new global::System.Windows.Forms.Button();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtTIEN_TAM_UNG = new global::MaskedTextBox.MaskedTextBox();
			this.txtDeptFee = new global::MaskedTextBox.MaskedTextBox();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.optKhac = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optNgoaitru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optNoitru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.optChuyenmon = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optChucnang = new global::Janus.Windows.EditControls.UIRadioButton();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtDonvitinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.optKhoa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optPhong = new global::Janus.Windows.EditControls.UIRadioButton();
			this.txtMaphongXepStt = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtPhong_Thien = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.chkKhoaCapCuu = new global::Janus.Windows.EditControls.UICheckBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.chkParent = new global::Janus.Windows.EditControls.UICheckBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtDepartment_Code = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtintOrder = new global::System.Windows.Forms.NumericUpDown();
			this.cboParent_ID = new global::System.Windows.Forms.ComboBox();
			this.lblintOrder = new global::System.Windows.Forms.Label();
			this.txtDepartment_Name = new global::System.Windows.Forms.TextBox();
			this.lblDepartment_Name = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txtintOrder).BeginInit();
			base.SuspendLayout();
			this.cmdThoat.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdThoat.Location = new global::System.Drawing.Point(337, 397);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(129, 31);
			this.cmdThoat.TabIndex = 16;
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.cmdGhi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdGhi.Location = new global::System.Drawing.Point(202, 397);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new global::System.Drawing.Size(129, 31);
			this.cmdGhi.TabIndex = 15;
			this.cmdGhi.Text = "Lưu(Ctrl+S)";
			this.cmdGhi.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdGhi.UseVisualStyleBackColor = true;
			this.cmdGhi.Click += new global::System.EventHandler(this.cmdGhi_Click);
			this.uiGroupBox1.Controls.Add(this.txtTIEN_TAM_UNG);
			this.uiGroupBox1.Controls.Add(this.txtDeptFee);
			this.uiGroupBox1.Controls.Add(this.groupBox3);
			this.uiGroupBox1.Controls.Add(this.groupBox1);
			this.uiGroupBox1.Controls.Add(this.lblMsg);
			this.uiGroupBox1.Controls.Add(this.txtDonvitinh);
			this.uiGroupBox1.Controls.Add(this.groupBox2);
			this.uiGroupBox1.Controls.Add(this.txtMaphongXepStt);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.txtPhong_Thien);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.chkKhoaCapCuu);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.chkParent);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtDepartment_Code);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtDesc);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtID);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtintOrder);
			this.uiGroupBox1.Controls.Add(this.cboParent_ID);
			this.uiGroupBox1.Controls.Add(this.lblintOrder);
			this.uiGroupBox1.Controls.Add(this.txtDepartment_Name);
			this.uiGroupBox1.Controls.Add(this.lblDepartment_Name);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(625, 369);
			this.uiGroupBox1.TabIndex = 3;
			this.uiGroupBox1.Text = "Thông tin khoa phòng";
			this.txtTIEN_TAM_UNG.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTIEN_TAM_UNG.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTIEN_TAM_UNG.Location = new global::System.Drawing.Point(594, 29);
			this.txtTIEN_TAM_UNG.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtTIEN_TAM_UNG.Name = "txtTIEN_TAM_UNG";
			this.txtTIEN_TAM_UNG.Size = new global::System.Drawing.Size(10, 21);
			this.txtTIEN_TAM_UNG.TabIndex = 7;
			this.txtTIEN_TAM_UNG.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtTIEN_TAM_UNG.Visible = false;
			this.txtDeptFee.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDeptFee.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeptFee.Location = new global::System.Drawing.Point(610, 5);
			this.txtDeptFee.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDeptFee.Name = "txtDeptFee";
			this.txtDeptFee.Size = new global::System.Drawing.Size(10, 21);
			this.txtDeptFee.TabIndex = 6;
			this.txtDeptFee.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDeptFee.Visible = false;
			this.groupBox3.Controls.Add(this.optKhac);
			this.groupBox3.Controls.Add(this.optNgoaitru);
			this.groupBox3.Controls.Add(this.optNoitru);
			this.groupBox3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox3.Location = new global::System.Drawing.Point(158, 139);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(308, 45);
			this.groupBox3.TabIndex = 82;
			this.groupBox3.TabStop = false;
			this.optKhac.Location = new global::System.Drawing.Point(206, 16);
			this.optKhac.Name = "optKhac";
			this.optKhac.Size = new global::System.Drawing.Size(98, 23);
			this.optKhac.TabIndex = 9;
			this.optKhac.Text = "Khác?";
			this.optNgoaitru.Checked = true;
			this.optNgoaitru.Location = new global::System.Drawing.Point(10, 16);
			this.optNgoaitru.Name = "optNgoaitru";
			this.optNgoaitru.Size = new global::System.Drawing.Size(97, 23);
			this.optNgoaitru.TabIndex = 9;
			this.optNgoaitru.TabStop = true;
			this.optNgoaitru.Text = "Ngoại trú?";
			this.optNoitru.Location = new global::System.Drawing.Point(113, 16);
			this.optNoitru.Name = "optNoitru";
			this.optNoitru.Size = new global::System.Drawing.Size(98, 23);
			this.optNoitru.TabIndex = 9;
			this.optNoitru.Text = "Nội trú?";
			this.groupBox1.Controls.Add(this.optChuyenmon);
			this.groupBox1.Controls.Add(this.optChucnang);
			this.groupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(392, 189);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(215, 48);
			this.groupBox1.TabIndex = 81;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Phân loại";
			this.optChuyenmon.Checked = true;
			this.optChuyenmon.Location = new global::System.Drawing.Point(10, 18);
			this.optChuyenmon.Name = "optChuyenmon";
			this.optChuyenmon.Size = new global::System.Drawing.Size(97, 23);
			this.optChuyenmon.TabIndex = 12;
			this.optChuyenmon.TabStop = true;
			this.optChuyenmon.Text = "Chuyên môn";
			this.toolTip1.SetToolTip(this.optChuyenmon, "Chọn mục này nếu đó là các khoa phòng liên quan đến việc khám chữa bệnh trực tiếp cho bệnh nhân");
			this.optChucnang.Location = new global::System.Drawing.Point(113, 18);
			this.optChucnang.Name = "optChucnang";
			this.optChucnang.Size = new global::System.Drawing.Size(98, 23);
			this.optChucnang.TabIndex = 12;
			this.optChucnang.Text = "Chức năng?";
			this.toolTip1.SetToolTip(this.optChucnang, "Chọn mục này nếu đó là các phòng chức năng. Ví dụ: Phòng tài chính, khoa Dược,...");
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(316, 306);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(288, 28);
			this.lblMsg.TabIndex = 80;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDonvitinh._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtDonvitinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDonvitinh.AddValues = true;
			this.txtDonvitinh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDonvitinh.AutoCompleteList");
			this.txtDonvitinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDonvitinh.CaseSensitive = false;
			this.txtDonvitinh.CompareNoID = true;
			this.txtDonvitinh.DefaultCode = "-1";
			this.txtDonvitinh.DefaultID = "-1";
			this.txtDonvitinh.Drug_ID = null;
			this.txtDonvitinh.ExtraWidth = 0;
			this.txtDonvitinh.FillValueAfterSelect = false;
			this.txtDonvitinh.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh.LOAI_DANHMUC = "DONVITINH";
			this.txtDonvitinh.Location = new global::System.Drawing.Point(158, 278);
			this.txtDonvitinh.MaxHeight = -1;
			this.txtDonvitinh.MinTypedCharacters = 2;
			this.txtDonvitinh.MyCode = "-1";
			this.txtDonvitinh.MyID = "-1";
			this.txtDonvitinh.Name = "txtDonvitinh";
			this.txtDonvitinh.RaiseEvent = false;
			this.txtDonvitinh.RaiseEventEnter = false;
			this.txtDonvitinh.RaiseEventEnterWhenEmpty = false;
			this.txtDonvitinh.SelectedIndex = -1;
			this.txtDonvitinh.Size = new global::System.Drawing.Size(452, 22);
			this.txtDonvitinh.splitChar = '@';
			this.txtDonvitinh.splitCharIDAndCode = '#';
			this.txtDonvitinh.TabIndex = 14;
			this.txtDonvitinh.TakeCode = false;
			this.txtDonvitinh.txtMyCode = null;
			this.txtDonvitinh.txtMyCode_Edit = null;
			this.txtDonvitinh.txtMyID = null;
			this.txtDonvitinh.txtMyID_Edit = null;
			this.txtDonvitinh.txtMyName = null;
			this.txtDonvitinh.txtMyName_Edit = null;
			this.txtDonvitinh.txtNext = null;
			this.groupBox2.Controls.Add(this.optKhoa);
			this.groupBox2.Controls.Add(this.optPhong);
			this.groupBox2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox2.Location = new global::System.Drawing.Point(158, 189);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(215, 48);
			this.groupBox2.TabIndex = 78;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Kiểu khoa-phòng";
			this.optKhoa.Checked = true;
			this.optKhoa.Location = new global::System.Drawing.Point(10, 18);
			this.optKhoa.Name = "optKhoa";
			this.optKhoa.Size = new global::System.Drawing.Size(97, 23);
			this.optKhoa.TabIndex = 11;
			this.optKhoa.TabStop = true;
			this.optKhoa.Text = "Là Khoa?";
			this.optPhong.Location = new global::System.Drawing.Point(113, 18);
			this.optPhong.Name = "optPhong";
			this.optPhong.Size = new global::System.Drawing.Size(98, 23);
			this.optPhong.TabIndex = 11;
			this.optPhong.Text = "Là phòng?";
			this.txtMaphongXepStt.BackColor = global::System.Drawing.Color.White;
			this.txtMaphongXepStt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaphongXepStt.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaphongXepStt.Location = new global::System.Drawing.Point(158, 306);
			this.txtMaphongXepStt.MaxLength = 99999;
			this.txtMaphongXepStt.Name = "txtMaphongXepStt";
			this.txtMaphongXepStt.Size = new global::System.Drawing.Size(133, 22);
			this.txtMaphongXepStt.TabIndex = 3;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(12, 309);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 16);
			this.label9.TabIndex = 76;
			this.label9.Text = "Mã phòng xếp STT";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhong_Thien.BackColor = global::System.Drawing.Color.White;
			this.txtPhong_Thien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhong_Thien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhong_Thien.Location = new global::System.Drawing.Point(451, 4);
			this.txtPhong_Thien.MaxLength = 99999;
			this.txtPhong_Thien.Name = "txtPhong_Thien";
			this.txtPhong_Thien.Size = new global::System.Drawing.Size(10, 22);
			this.txtPhong_Thien.TabIndex = 2;
			this.txtPhong_Thien.Visible = false;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(304, 9);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(142, 16);
			this.label8.TabIndex = 74;
			this.label8.Text = "Nơi thực hiện";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Visible = false;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(10, 285);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(143, 13);
			this.label7.TabIndex = 69;
			this.label7.Text = "&Đơn vị tính";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkKhoaCapCuu.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkKhoaCapCuu.ForeColor = global::System.Drawing.Color.Red;
			this.chkKhoaCapCuu.Location = new global::System.Drawing.Point(484, 155);
			this.chkKhoaCapCuu.Name = "chkKhoaCapCuu";
			this.chkKhoaCapCuu.Size = new global::System.Drawing.Size(123, 23);
			this.chkKhoaCapCuu.TabIndex = 10;
			this.chkKhoaCapCuu.Text = "Khoa cấp cứu?";
			this.label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(502, 34);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(86, 16);
			this.label6.TabIndex = 65;
			this.label6.Text = "&Tiền tạm ứng";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.Visible = false;
			this.chkParent.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkParent.Location = new global::System.Drawing.Point(10, 89);
			this.chkParent.Name = "chkParent";
			this.chkParent.Size = new global::System.Drawing.Size(143, 23);
			this.chkParent.TabIndex = 4;
			this.chkParent.Text = "Khoa/phòng cấp trên:";
			this.chkParent.CheckedChanged += new global::System.EventHandler(this.chkParent_CheckedChanged);
			this.label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(10, 40);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(143, 16);
			this.label5.TabIndex = 64;
			this.label5.Text = "Mã phòng";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDepartment_Code.BackColor = global::System.Drawing.Color.White;
			this.txtDepartment_Code.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDepartment_Code.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtDepartment_Code.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDepartment_Code.Location = new global::System.Drawing.Point(158, 30);
			this.txtDepartment_Code.Name = "txtDepartment_Code";
			this.txtDepartment_Code.Size = new global::System.Drawing.Size(133, 22);
			this.txtDepartment_Code.TabIndex = 0;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(465, 10);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(142, 16);
			this.label4.TabIndex = 63;
			this.label4.Text = "Đơn giá";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Visible = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(10, 249);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(143, 16);
			this.label3.TabIndex = 62;
			this.label3.Text = "Mô tả thêm";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDesc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDesc.Location = new global::System.Drawing.Point(158, 243);
			this.txtDesc.Multiline = true;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(452, 29);
			this.txtDesc.TabIndex = 13;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(10, 156);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(143, 16);
			this.label1.TabIndex = 61;
			this.label1.Text = "Nội trú/ngoại trú";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Enabled = false;
			this.txtID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID.Location = new global::System.Drawing.Point(158, 30);
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(133, 22);
			this.txtID.TabIndex = 49;
			this.txtID.Visible = false;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Blue;
			this.label2.Location = new global::System.Drawing.Point(258, 120);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(52, 16);
			this.label2.TabIndex = 60;
			this.label2.Text = "Tự sinh";
			this.txtintOrder.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtintOrder.Location = new global::System.Drawing.Point(158, 118);
			this.txtintOrder.Name = "txtintOrder";
			this.txtintOrder.Size = new global::System.Drawing.Size(94, 22);
			this.txtintOrder.TabIndex = 8;
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.txtintOrder;
			int[] array = new int[4];
			array[0] = 1;
			numericUpDown.Value = new decimal(array);
			this.cboParent_ID.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboParent_ID.Enabled = false;
			this.cboParent_ID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboParent_ID.FormattingEnabled = true;
			this.cboParent_ID.Items.AddRange(new object[]
			{
				"01",
				"02",
				"03"
			});
			this.cboParent_ID.Location = new global::System.Drawing.Point(158, 87);
			this.cboParent_ID.Name = "cboParent_ID";
			this.cboParent_ID.Size = new global::System.Drawing.Size(449, 24);
			this.cboParent_ID.TabIndex = 5;
			this.cboParent_ID.SelectedIndexChanged += new global::System.EventHandler(this.cboParent_ID_SelectedIndexChanged);
			this.lblintOrder.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblintOrder.ForeColor = global::System.Drawing.Color.Red;
			this.lblintOrder.Location = new global::System.Drawing.Point(9, 121);
			this.lblintOrder.Name = "lblintOrder";
			this.lblintOrder.Size = new global::System.Drawing.Size(143, 16);
			this.lblintOrder.TabIndex = 54;
			this.lblintOrder.Text = "Số thứ tự";
			this.lblintOrder.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDepartment_Name.BackColor = global::System.Drawing.Color.White;
			this.txtDepartment_Name.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDepartment_Name.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDepartment_Name.Location = new global::System.Drawing.Point(158, 59);
			this.txtDepartment_Name.MaxLength = 99999;
			this.txtDepartment_Name.Name = "txtDepartment_Name";
			this.txtDepartment_Name.Size = new global::System.Drawing.Size(449, 22);
			this.txtDepartment_Name.TabIndex = 1;
			this.lblDepartment_Name.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDepartment_Name.ForeColor = global::System.Drawing.Color.Red;
			this.lblDepartment_Name.Location = new global::System.Drawing.Point(10, 63);
			this.lblDepartment_Name.Name = "lblDepartment_Name";
			this.lblDepartment_Name.Size = new global::System.Drawing.Size(143, 16);
			this.lblDepartment_Name.TabIndex = 48;
			this.lblDepartment_Name.Text = "Tên khoa, phòng";
			this.lblDepartment_Name.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(625, 442);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdGhi);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_phongban";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THÔNG TIN KHOA(PHÒNG)";
			base.Load += new global::System.EventHandler(this.frm_themmoi_phongban_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.txtintOrder).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002E19 RID: 11801
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002E1A RID: 11802
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x04002E1B RID: 11803
		private global::System.Windows.Forms.Button cmdGhi;

		// Token: 0x04002E1C RID: 11804
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002E1D RID: 11805
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002E1E RID: 11806
		private global::Janus.Windows.EditControls.UICheckBox chkParent;

		// Token: 0x04002E1F RID: 11807
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002E20 RID: 11808
		private global::System.Windows.Forms.TextBox txtDepartment_Code;

		// Token: 0x04002E21 RID: 11809
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002E22 RID: 11810
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002E23 RID: 11811
		private global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04002E24 RID: 11812
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002E25 RID: 11813
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04002E26 RID: 11814
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002E27 RID: 11815
		private global::System.Windows.Forms.NumericUpDown txtintOrder;

		// Token: 0x04002E28 RID: 11816
		private global::System.Windows.Forms.ComboBox cboParent_ID;

		// Token: 0x04002E29 RID: 11817
		private global::System.Windows.Forms.Label lblintOrder;

		// Token: 0x04002E2A RID: 11818
		private global::System.Windows.Forms.TextBox txtDepartment_Name;

		// Token: 0x04002E2B RID: 11819
		private global::System.Windows.Forms.Label lblDepartment_Name;

		// Token: 0x04002E2C RID: 11820
		private global::Janus.Windows.EditControls.UICheckBox chkKhoaCapCuu;

		// Token: 0x04002E2D RID: 11821
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002E2E RID: 11822
		private global::System.Windows.Forms.TextBox txtMaphongXepStt;

		// Token: 0x04002E2F RID: 11823
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002E30 RID: 11824
		private global::System.Windows.Forms.TextBox txtPhong_Thien;

		// Token: 0x04002E31 RID: 11825
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002E32 RID: 11826
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04002E33 RID: 11827
		private global::Janus.Windows.EditControls.UIRadioButton optKhoa;

		// Token: 0x04002E34 RID: 11828
		private global::Janus.Windows.EditControls.UIRadioButton optPhong;

		// Token: 0x04002E35 RID: 11829
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDonvitinh;

		// Token: 0x04002E36 RID: 11830
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002E37 RID: 11831
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x04002E38 RID: 11832
		private global::Janus.Windows.EditControls.UIRadioButton optNgoaitru;

		// Token: 0x04002E39 RID: 11833
		private global::Janus.Windows.EditControls.UIRadioButton optNoitru;

		// Token: 0x04002E3A RID: 11834
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002E3B RID: 11835
		private global::Janus.Windows.EditControls.UIRadioButton optChuyenmon;

		// Token: 0x04002E3C RID: 11836
		private global::Janus.Windows.EditControls.UIRadioButton optChucnang;

		// Token: 0x04002E3D RID: 11837
		private global::Janus.Windows.EditControls.UIRadioButton optKhac;

		// Token: 0x04002E3E RID: 11838
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002E3F RID: 11839
		private global::MaskedTextBox.MaskedTextBox txtTIEN_TAM_UNG;

		// Token: 0x04002E40 RID: 11840
		private global::MaskedTextBox.MaskedTextBox txtDeptFee;
	}
}
