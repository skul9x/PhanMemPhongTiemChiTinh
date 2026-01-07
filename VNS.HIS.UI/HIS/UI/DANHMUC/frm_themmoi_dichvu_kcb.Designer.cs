namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010B RID: 267
	public partial class frm_themmoi_dichvu_kcb : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C06 RID: 7174 RVA: 0x00370924 File Offset: 0x0036EB24
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0037095C File Offset: 0x0036EB5C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_dichvu_kcb));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtMaBhyt = new global::System.Windows.Forms.TextBox();
			this.nmrSTT = new global::System.Windows.Forms.NumericUpDown();
			this.lblIntOrder = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtPhuthungoaigio = new global::MaskedTextBox.MaskedTextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtGiangoaigio = new global::MaskedTextBox.MaskedTextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtPTTT = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTDT = new global::MaskedTextBox.MaskedTextBox();
			this.txtDongia = new global::MaskedTextBox.MaskedTextBox();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtName = new global::System.Windows.Forms.TextBox();
			this.txtCode = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboRoomDept = new global::System.Windows.Forms.ComboBox();
			this.txtInsObject_ID = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboDepartment1 = new global::System.Windows.Forms.ComboBox();
			this.cboLoaiKham = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboDoituong = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboBacSy = new global::System.Windows.Forms.ComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtmagiabhyt = new global::System.Windows.Forms.TextBox();
			this.chkhoatdong = new global::Janus.Windows.EditControls.UICheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrSTT).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.chkhoatdong);
			this.uiGroupBox1.Controls.Add(this.txtmagiabhyt);
			this.uiGroupBox1.Controls.Add(this.label13);
			this.uiGroupBox1.Controls.Add(this.label12);
			this.uiGroupBox1.Controls.Add(this.txtMaBhyt);
			this.uiGroupBox1.Controls.Add(this.nmrSTT);
			this.uiGroupBox1.Controls.Add(this.lblIntOrder);
			this.uiGroupBox1.Controls.Add(this.txtDesc);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Controls.Add(this.txtPhuthungoaigio);
			this.uiGroupBox1.Controls.Add(this.label10);
			this.uiGroupBox1.Controls.Add(this.txtGiangoaigio);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.txtPTTT);
			this.uiGroupBox1.Controls.Add(this.txtPTDT);
			this.uiGroupBox1.Controls.Add(this.txtDongia);
			this.uiGroupBox1.Controls.Add(this.chkTutuc);
			this.uiGroupBox1.Controls.Add(this.lblMsg);
			this.uiGroupBox1.Controls.Add(this.label17);
			this.uiGroupBox1.Controls.Add(this.label16);
			this.uiGroupBox1.Controls.Add(this.txtName);
			this.uiGroupBox1.Controls.Add(this.txtCode);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboRoomDept);
			this.uiGroupBox1.Controls.Add(this.txtInsObject_ID);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboDepartment1);
			this.uiGroupBox1.Controls.Add(this.cboLoaiKham);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.cboDoituong);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.cboBacSy);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(609, 397);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin cần nhập";
			this.label12.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label12.Location = new global::System.Drawing.Point(333, 34);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(86, 21);
			this.label12.TabIndex = 139;
			this.label12.Text = "Mã BHYT:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaBhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBhyt.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBhyt.Location = new global::System.Drawing.Point(422, 34);
			this.txtMaBhyt.Name = "txtMaBhyt";
			this.txtMaBhyt.Size = new global::System.Drawing.Size(149, 22);
			this.txtMaBhyt.TabIndex = 1;
			this.nmrSTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.nmrSTT.Location = new global::System.Drawing.Point(125, 315);
			this.nmrSTT.Name = "nmrSTT";
			this.nmrSTT.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.nmrSTT.Size = new global::System.Drawing.Size(188, 22);
			this.nmrSTT.TabIndex = 15;
			this.nmrSTT.UpDownAlign = global::System.Windows.Forms.LeftRightAlignment.Left;
			this.lblIntOrder.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblIntOrder.Location = new global::System.Drawing.Point(35, 318);
			this.lblIntOrder.Name = "lblIntOrder";
			this.lblIntOrder.Size = new global::System.Drawing.Size(87, 25);
			this.lblIntOrder.TabIndex = 137;
			this.lblIntOrder.Text = "STT hiển thị:";
			this.lblIntOrder.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDesc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDesc.Location = new global::System.Drawing.Point(125, 340);
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(446, 22);
			this.txtDesc.TabIndex = 17;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(23, 344);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(98, 18);
			this.label11.TabIndex = 135;
			this.label11.Text = "Mô tả thêm:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhuthungoaigio.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhuthungoaigio.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuthungoaigio.Location = new global::System.Drawing.Point(125, 292);
			this.txtPhuthungoaigio.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPhuthungoaigio.Name = "txtPhuthungoaigio";
			this.txtPhuthungoaigio.Size = new global::System.Drawing.Size(188, 21);
			this.txtPhuthungoaigio.TabIndex = 13;
			this.txtPhuthungoaigio.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(26, 294);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(95, 18);
			this.label10.TabIndex = 133;
			this.label10.Text = "PT ngoài giờ:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtGiangoaigio.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiangoaigio.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiangoaigio.Location = new global::System.Drawing.Point(422, 240);
			this.txtGiangoaigio.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiangoaigio.Name = "txtGiangoaigio";
			this.txtGiangoaigio.Size = new global::System.Drawing.Size(148, 21);
			this.txtGiangoaigio.TabIndex = 10;
			this.txtGiangoaigio.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label8.Location = new global::System.Drawing.Point(319, 241);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(100, 18);
			this.label8.TabIndex = 131;
			this.label8.Text = "Giá ngoài giờ:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPTTT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTTT.Location = new global::System.Drawing.Point(422, 267);
			this.txtPTTT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTTT.Name = "txtPTTT";
			this.txtPTTT.Size = new global::System.Drawing.Size(148, 21);
			this.txtPTTT.TabIndex = 12;
			this.txtPTTT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTDT.Location = new global::System.Drawing.Point(125, 267);
			this.txtPTDT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTDT.Name = "txtPTDT";
			this.txtPTDT.Size = new global::System.Drawing.Size(188, 21);
			this.txtPTDT.TabIndex = 11;
			this.txtPTDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongia.Location = new global::System.Drawing.Point(125, 240);
			this.txtDongia.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDongia.Name = "txtDongia";
			this.txtDongia.Size = new global::System.Drawing.Size(188, 21);
			this.txtDongia.TabIndex = 9;
			this.txtDongia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.Location = new global::System.Drawing.Point(422, 210);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(107, 25);
			this.chkTutuc.TabIndex = 8;
			this.chkTutuc.Text = "Dịch vụ tự túc?";
			this.toolTip1.SetToolTip(this.chkTutuc, "Chọn mục này nếu muốn luôn áp dụng tự túc cho đối tượng BHYT");
			this.chkTutuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 372);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(603, 22);
			this.lblMsg.TabIndex = 93;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(304, 270);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(115, 16);
			this.label17.TabIndex = 91;
			this.label17.Text = "PT trái tuyến:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(23, 270);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(98, 18);
			this.label16.TabIndex = 89;
			this.label16.Text = "PT đúng tuyến:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtName.Location = new global::System.Drawing.Point(125, 64);
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(446, 22);
			this.txtName.TabIndex = 2;
			this.txtCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCode.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCode.Location = new global::System.Drawing.Point(125, 35);
			this.txtCode.Name = "txtCode";
			this.txtCode.Size = new global::System.Drawing.Size(188, 22);
			this.txtCode.TabIndex = 0;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label7.Location = new global::System.Drawing.Point(12, 67);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(109, 18);
			this.label7.TabIndex = 79;
			this.label7.Text = "Tên dịch vụ Kcb:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label4.Location = new global::System.Drawing.Point(6, 38);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(115, 18);
			this.label4.TabIndex = 78;
			this.label4.Text = "Mã dịch vụ KCB:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboRoomDept.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboRoomDept.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboRoomDept.FormattingEnabled = true;
			this.cboRoomDept.Location = new global::System.Drawing.Point(125, 183);
			this.cboRoomDept.Name = "cboRoomDept";
			this.cboRoomDept.Size = new global::System.Drawing.Size(446, 24);
			this.cboRoomDept.TabIndex = 6;
			this.cboRoomDept.SelectedIndexChanged += new global::System.EventHandler(this.cboRoomDept_SelectedIndexChanged);
			this.txtInsObject_ID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtInsObject_ID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtInsObject_ID.Location = new global::System.Drawing.Point(275, 35);
			this.txtInsObject_ID.Name = "txtInsObject_ID";
			this.txtInsObject_ID.Size = new global::System.Drawing.Size(38, 22);
			this.txtInsObject_ID.TabIndex = 76;
			this.txtInsObject_ID.Visible = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label3.Location = new global::System.Drawing.Point(23, 156);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(98, 18);
			this.label3.TabIndex = 74;
			this.label3.Text = "Khoa ngoại trú:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDepartment1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDepartment1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDepartment1.FormattingEnabled = true;
			this.cboDepartment1.Location = new global::System.Drawing.Point(125, 153);
			this.cboDepartment1.Name = "cboDepartment1";
			this.cboDepartment1.Size = new global::System.Drawing.Size(446, 24);
			this.cboDepartment1.TabIndex = 5;
			this.cboDepartment1.SelectedIndexChanged += new global::System.EventHandler(this.cboDepartment1_SelectedIndexChanged);
			this.cboLoaiKham.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLoaiKham.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboLoaiKham.FormattingEnabled = true;
			this.cboLoaiKham.Location = new global::System.Drawing.Point(125, 93);
			this.cboLoaiKham.Name = "cboLoaiKham";
			this.cboLoaiKham.Size = new global::System.Drawing.Size(446, 24);
			this.cboLoaiKham.TabIndex = 3;
			this.cboLoaiKham.SelectedIndexChanged += new global::System.EventHandler(this.cboLoaiKham_SelectedIndexChanged);
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label1.Location = new global::System.Drawing.Point(23, 96);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(98, 18);
			this.label1.TabIndex = 72;
			this.label1.Text = "Kiểu khám:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDoituong.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDoituong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituong.FormattingEnabled = true;
			this.cboDoituong.Location = new global::System.Drawing.Point(125, 123);
			this.cboDoituong.Name = "cboDoituong";
			this.cboDoituong.Size = new global::System.Drawing.Size(446, 24);
			this.cboDoituong.TabIndex = 4;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label2.Location = new global::System.Drawing.Point(23, 126);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(98, 18);
			this.label2.TabIndex = 71;
			this.label2.Text = "Đối tượng:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label9.Location = new global::System.Drawing.Point(23, 242);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(98, 18);
			this.label9.TabIndex = 68;
			this.label9.Text = "Đơn giá:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label6.Location = new global::System.Drawing.Point(23, 186);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(98, 18);
			this.label6.TabIndex = 67;
			this.label6.Text = "Phòng khám:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboBacSy.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboBacSy.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboBacSy.FormattingEnabled = true;
			this.cboBacSy.Location = new global::System.Drawing.Point(125, 212);
			this.cboBacSy.Name = "cboBacSy";
			this.cboBacSy.Size = new global::System.Drawing.Size(188, 24);
			this.cboBacSy.TabIndex = 7;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(23, 215);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(98, 18);
			this.label5.TabIndex = 66;
			this.label5.Text = "Bác sĩ:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(169, 403);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(137, 40);
			this.cmdSave.TabIndex = 1;
			this.cmdSave.Text = "Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(312, 403);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(134, 40);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.label13.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(322, 295);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(97, 18);
			this.label13.TabIndex = 141;
			this.label13.Text = "Mã giá BHYT:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtmagiabhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmagiabhyt.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmagiabhyt.Location = new global::System.Drawing.Point(422, 291);
			this.txtmagiabhyt.Name = "txtmagiabhyt";
			this.txtmagiabhyt.Size = new global::System.Drawing.Size(148, 22);
			this.txtmagiabhyt.TabIndex = 14;
			this.chkhoatdong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkhoatdong.Location = new global::System.Drawing.Point(422, 315);
			this.chkhoatdong.Name = "chkhoatdong";
			this.chkhoatdong.Size = new global::System.Drawing.Size(107, 25);
			this.chkhoatdong.TabIndex = 16;
			this.chkhoatdong.Text = "Hoạt động";
			this.toolTip1.SetToolTip(this.chkhoatdong, "Chọn mục này nếu muốn luôn áp dụng tự túc cho đối tượng BHYT");
			this.chkhoatdong.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(609, 447);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_dichvu_kcb";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thêm quan hệ Loại khám-Đối tượng-Phòng ban-Bác sĩ-Đơn giá";
			base.Load += new global::System.EventHandler(this.frm_themmoi_dichvu_kcb_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_dichvu_kcb_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrSTT).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002DCB RID: 11723
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002DCC RID: 11724
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002DCD RID: 11725
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002DCE RID: 11726
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002DCF RID: 11727
		private global::System.Windows.Forms.ComboBox cboBacSy;

		// Token: 0x04002DD0 RID: 11728
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002DD1 RID: 11729
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002DD2 RID: 11730
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002DD3 RID: 11731
		private global::System.Windows.Forms.ComboBox cboLoaiKham;

		// Token: 0x04002DD4 RID: 11732
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002DD5 RID: 11733
		private global::System.Windows.Forms.ComboBox cboDoituong;

		// Token: 0x04002DD6 RID: 11734
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002DD7 RID: 11735
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002DD8 RID: 11736
		private global::System.Windows.Forms.ComboBox cboDepartment1;

		// Token: 0x04002DD9 RID: 11737
		private global::System.Windows.Forms.TextBox txtInsObject_ID;

		// Token: 0x04002DDA RID: 11738
		private global::System.Windows.Forms.ComboBox cboRoomDept;

		// Token: 0x04002DDB RID: 11739
		private global::System.Windows.Forms.TextBox txtName;

		// Token: 0x04002DDC RID: 11740
		private global::System.Windows.Forms.TextBox txtCode;

		// Token: 0x04002DDD RID: 11741
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002DDE RID: 11742
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002DDF RID: 11743
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002DE0 RID: 11744
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04002DE1 RID: 11745
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002DE2 RID: 11746
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x04002DE3 RID: 11747
		private global::MaskedTextBox.MaskedTextBox txtPTTT;

		// Token: 0x04002DE4 RID: 11748
		private global::MaskedTextBox.MaskedTextBox txtPTDT;

		// Token: 0x04002DE5 RID: 11749
		private global::MaskedTextBox.MaskedTextBox txtDongia;

		// Token: 0x04002DE6 RID: 11750
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002DE7 RID: 11751
		private global::MaskedTextBox.MaskedTextBox txtPhuthungoaigio;

		// Token: 0x04002DE8 RID: 11752
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04002DE9 RID: 11753
		private global::MaskedTextBox.MaskedTextBox txtGiangoaigio;

		// Token: 0x04002DEA RID: 11754
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002DEB RID: 11755
		private global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04002DEC RID: 11756
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04002DED RID: 11757
		private global::System.Windows.Forms.NumericUpDown nmrSTT;

		// Token: 0x04002DEE RID: 11758
		private global::System.Windows.Forms.Label lblIntOrder;

		// Token: 0x04002DEF RID: 11759
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04002DF0 RID: 11760
		private global::System.Windows.Forms.TextBox txtMaBhyt;

		// Token: 0x04002DF1 RID: 11761
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04002DF2 RID: 11762
		private global::System.Windows.Forms.TextBox txtmagiabhyt;

		// Token: 0x04002DF3 RID: 11763
		private global::Janus.Windows.EditControls.UICheckBox chkhoatdong;
	}
}
