namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000102 RID: 258
	public partial class frm_themmoi_dichvucls : global::System.Windows.Forms.Form
	{
		// Token: 0x06001B32 RID: 6962 RVA: 0x00358668 File Offset: 0x00356868
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x003586A0 File Offset: 0x003568A0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_dichvucls));
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtNhominphoiBHYT = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label15 = new global::System.Windows.Forms.Label();
			this.lblServiceName = new global::System.Windows.Forms.Label();
			this.txtServiceName = new global::System.Windows.Forms.TextBox();
			this.txtServiceCode = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.chkKiemnghiem = new global::System.Windows.Forms.CheckBox();
			this.txtMaBHYT = new global::System.Windows.Forms.TextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtTenBHYT = new global::System.Windows.Forms.TextBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtSongaytraKQ = new global::MaskedTextBox.MaskedTextBox();
			this.txtQuychuan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkCososanh = new global::System.Windows.Forms.CheckBox();
			this.chkTinhthetichtheochitieu = new global::System.Windows.Forms.CheckBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.txtDonvitinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtThetichtoithieu = new global::MaskedTextBox.MaskedTextBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.nmrDongia = new global::System.Windows.Forms.NumericUpDown();
			this.label5 = new global::System.Windows.Forms.Label();
			this.chkTrangthai = new global::System.Windows.Forms.CheckBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboPhongthuchien = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtchidan = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboDepartment = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cbonhombaocao = new global::System.Windows.Forms.ComboBox();
			this.cboNhomin = new global::System.Windows.Forms.ComboBox();
			this.chkHaveDetail = new global::System.Windows.Forms.CheckBox();
			this.chkHighTech = new global::System.Windows.Forms.CheckBox();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.lblDescription = new global::System.Windows.Forms.Label();
			this.cboServiceType = new global::System.Windows.Forms.ComboBox();
			this.txtServiceOrder = new global::System.Windows.Forms.NumericUpDown();
			this.lblIntOrder = new global::System.Windows.Forms.Label();
			this.lblServiceType = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.cmdGhi = new global::System.Windows.Forms.Button();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrDongia).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtServiceOrder).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.txtNhominphoiBHYT);
			this.grpControl.Controls.Add(this.label15);
			this.grpControl.Controls.Add(this.lblServiceName);
			this.grpControl.Controls.Add(this.txtServiceName);
			this.grpControl.Controls.Add(this.txtServiceCode);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.chkKiemnghiem);
			this.grpControl.Controls.Add(this.txtMaBHYT);
			this.grpControl.Controls.Add(this.label14);
			this.grpControl.Controls.Add(this.label13);
			this.grpControl.Controls.Add(this.txtTenBHYT);
			this.grpControl.Controls.Add(this.label12);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.txtSongaytraKQ);
			this.grpControl.Controls.Add(this.txtQuychuan);
			this.grpControl.Controls.Add(this.chkCososanh);
			this.grpControl.Controls.Add(this.chkTinhthetichtheochitieu);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.label9);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.vbLine1);
			this.grpControl.Controls.Add(this.txtDonvitinh);
			this.grpControl.Controls.Add(this.txtThetichtoithieu);
			this.grpControl.Controls.Add(this.lblMsg);
			this.grpControl.Controls.Add(this.nmrDongia);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.chkTrangthai);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.cboPhongthuchien);
			this.grpControl.Controls.Add(this.txtchidan);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.cboDepartment);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.cbonhombaocao);
			this.grpControl.Controls.Add(this.cboNhomin);
			this.grpControl.Controls.Add(this.chkHaveDetail);
			this.grpControl.Controls.Add(this.chkHighTech);
			this.grpControl.Controls.Add(this.txtDesc);
			this.grpControl.Controls.Add(this.lblDescription);
			this.grpControl.Controls.Add(this.cboServiceType);
			this.grpControl.Controls.Add(this.txtServiceOrder);
			this.grpControl.Controls.Add(this.lblIntOrder);
			this.grpControl.Controls.Add(this.lblServiceType);
			this.grpControl.Controls.Add(this.txtID);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpControl.Image");
			this.grpControl.ImageSize = new global::System.Drawing.Size(24, 24);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(784, 509);
			this.grpControl.TabIndex = 0;
			this.grpControl.Text = "Thông tin dịch vụ";
			this.txtNhominphoiBHYT._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNhominphoiBHYT._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhominphoiBHYT._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhominphoiBHYT.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhominphoiBHYT.AutoCompleteList");
			this.txtNhominphoiBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhominphoiBHYT.CaseSensitive = false;
			this.txtNhominphoiBHYT.CompareNoID = true;
			this.txtNhominphoiBHYT.DefaultCode = "-1";
			this.txtNhominphoiBHYT.DefaultID = "-1";
			this.txtNhominphoiBHYT.Drug_ID = null;
			this.txtNhominphoiBHYT.ExtraWidth = 0;
			this.txtNhominphoiBHYT.FillValueAfterSelect = false;
			this.txtNhominphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtNhominphoiBHYT.LOAI_DANHMUC = "NHOMINPHOIBHYT";
			this.txtNhominphoiBHYT.Location = new global::System.Drawing.Point(136, 158);
			this.txtNhominphoiBHYT.MaxHeight = -1;
			this.txtNhominphoiBHYT.MinTypedCharacters = 2;
			this.txtNhominphoiBHYT.MyCode = "-1";
			this.txtNhominphoiBHYT.MyID = "-1";
			this.txtNhominphoiBHYT.Name = "txtNhominphoiBHYT";
			this.txtNhominphoiBHYT.RaiseEvent = false;
			this.txtNhominphoiBHYT.RaiseEventEnter = false;
			this.txtNhominphoiBHYT.RaiseEventEnterWhenEmpty = false;
			this.txtNhominphoiBHYT.SelectedIndex = -1;
			this.txtNhominphoiBHYT.Size = new global::System.Drawing.Size(642, 21);
			this.txtNhominphoiBHYT.splitChar = '@';
			this.txtNhominphoiBHYT.splitCharIDAndCode = '#';
			this.txtNhominphoiBHYT.TabIndex = 6;
			this.txtNhominphoiBHYT.TakeCode = false;
			this.txtNhominphoiBHYT.txtMyCode = null;
			this.txtNhominphoiBHYT.txtMyCode_Edit = null;
			this.txtNhominphoiBHYT.txtMyID = null;
			this.txtNhominphoiBHYT.txtMyID_Edit = null;
			this.txtNhominphoiBHYT.txtMyName = null;
			this.txtNhominphoiBHYT.txtMyName_Edit = null;
			this.txtNhominphoiBHYT.txtNext = null;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.ForeColor = global::System.Drawing.Color.Red;
			this.label15.Location = new global::System.Drawing.Point(5, 158);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(128, 23);
			this.label15.TabIndex = 132;
			this.label15.Text = "Nhóm in phơi BHYT";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblServiceName.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblServiceName.ForeColor = global::System.Drawing.Color.Red;
			this.lblServiceName.Location = new global::System.Drawing.Point(5, 52);
			this.lblServiceName.Name = "lblServiceName";
			this.lblServiceName.Size = new global::System.Drawing.Size(125, 23);
			this.lblServiceName.TabIndex = 131;
			this.lblServiceName.Text = "Tên Dịch Vụ";
			this.lblServiceName.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtServiceName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtServiceName.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtServiceName.Location = new global::System.Drawing.Point(136, 50);
			this.txtServiceName.Name = "txtServiceName";
			this.txtServiceName.Size = new global::System.Drawing.Size(640, 21);
			this.txtServiceName.TabIndex = 2;
			this.txtServiceCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtServiceCode.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtServiceCode.Location = new global::System.Drawing.Point(136, 24);
			this.txtServiceCode.Name = "txtServiceCode";
			this.txtServiceCode.Size = new global::System.Drawing.Size(80, 21);
			this.txtServiceCode.TabIndex = 0;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(6, 24);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(125, 23);
			this.label1.TabIndex = 129;
			this.label1.Text = "Mã dịch vụ";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkKiemnghiem.AutoSize = true;
			this.chkKiemnghiem.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKiemnghiem.Location = new global::System.Drawing.Point(8, 260);
			this.chkKiemnghiem.Name = "chkKiemnghiem";
			this.chkKiemnghiem.Size = new global::System.Drawing.Size(312, 19);
			this.chkKiemnghiem.TabIndex = 10;
			this.chkKiemnghiem.Text = "Thông tin kiểm nghiệm(Nếu là dịch vụ kiểm nghiệm)";
			this.chkKiemnghiem.UseVisualStyleBackColor = true;
			this.txtMaBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBHYT.Location = new global::System.Drawing.Point(290, 23);
			this.txtMaBHYT.Name = "txtMaBHYT";
			this.txtMaBHYT.Size = new global::System.Drawing.Size(122, 21);
			this.txtMaBHYT.TabIndex = 0;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label14.ForeColor = global::System.Drawing.Color.Red;
			this.label14.Location = new global::System.Drawing.Point(219, 23);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(65, 23);
			this.label14.TabIndex = 127;
			this.label14.Text = "Mã QĐ 29";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label13.ForeColor = global::System.Drawing.Color.Red;
			this.label13.Location = new global::System.Drawing.Point(5, 79);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(125, 23);
			this.label13.TabIndex = 125;
			this.label13.Text = "Tên QĐ 29";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBHYT.Location = new global::System.Drawing.Point(136, 77);
			this.txtTenBHYT.Name = "txtTenBHYT";
			this.txtTenBHYT.Size = new global::System.Drawing.Size(640, 21);
			this.txtTenBHYT.TabIndex = 2;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label12.Location = new global::System.Drawing.Point(419, 367);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(188, 23);
			this.label12.TabIndex = 123;
			this.label12.Text = "(Không nhập gì ứng với 7 ngày)";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label11.Location = new global::System.Drawing.Point(18, 367);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(115, 23);
			this.label11.TabIndex = 122;
			this.label11.Text = "Số ngày phải trả KQ";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSongaytraKQ.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSongaytraKQ.Enabled = false;
			this.txtSongaytraKQ.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtSongaytraKQ.Location = new global::System.Drawing.Point(137, 367);
			this.txtSongaytraKQ.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSongaytraKQ.Name = "txtSongaytraKQ";
			this.txtSongaytraKQ.Size = new global::System.Drawing.Size(276, 21);
			this.txtSongaytraKQ.TabIndex = 13;
			this.txtSongaytraKQ.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtQuychuan._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtQuychuan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuychuan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtQuychuan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtQuychuan.AutoCompleteList");
			this.txtQuychuan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtQuychuan.CaseSensitive = false;
			this.txtQuychuan.CompareNoID = true;
			this.txtQuychuan.DefaultCode = "-1";
			this.txtQuychuan.DefaultID = "-1";
			this.txtQuychuan.Drug_ID = null;
			this.txtQuychuan.Enabled = false;
			this.txtQuychuan.ExtraWidth = 0;
			this.txtQuychuan.FillValueAfterSelect = false;
			this.txtQuychuan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtQuychuan.LOAI_DANHMUC = "QUYCHUAN";
			this.txtQuychuan.Location = new global::System.Drawing.Point(137, 340);
			this.txtQuychuan.MaxHeight = -1;
			this.txtQuychuan.MinTypedCharacters = 2;
			this.txtQuychuan.MyCode = "-1";
			this.txtQuychuan.MyID = "-1";
			this.txtQuychuan.Name = "txtQuychuan";
			this.txtQuychuan.RaiseEvent = false;
			this.txtQuychuan.RaiseEventEnter = false;
			this.txtQuychuan.RaiseEventEnterWhenEmpty = false;
			this.txtQuychuan.SelectedIndex = -1;
			this.txtQuychuan.Size = new global::System.Drawing.Size(276, 21);
			this.txtQuychuan.splitChar = '@';
			this.txtQuychuan.splitCharIDAndCode = '#';
			this.txtQuychuan.TabIndex = 12;
			this.txtQuychuan.TakeCode = false;
			this.txtQuychuan.txtMyCode = null;
			this.txtQuychuan.txtMyCode_Edit = null;
			this.txtQuychuan.txtMyID = null;
			this.txtQuychuan.txtMyID_Edit = null;
			this.txtQuychuan.txtMyName = null;
			this.txtQuychuan.txtMyName_Edit = null;
			this.txtQuychuan.txtNext = null;
			this.chkCososanh.AutoSize = true;
			this.chkCososanh.Enabled = false;
			this.chkCososanh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkCososanh.Location = new global::System.Drawing.Point(419, 314);
			this.chkCososanh.Name = "chkCososanh";
			this.chkCososanh.Size = new global::System.Drawing.Size(216, 19);
			this.chkCososanh.TabIndex = 119;
			this.chkCososanh.TabStop = false;
			this.chkCososanh.Text = "Mặc định mẫu có so sánh chỉ tiêu?";
			this.chkCososanh.UseVisualStyleBackColor = true;
			this.chkTinhthetichtheochitieu.AutoSize = true;
			this.chkTinhthetichtheochitieu.Enabled = false;
			this.chkTinhthetichtheochitieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkTinhthetichtheochitieu.Location = new global::System.Drawing.Point(419, 287);
			this.chkTinhthetichtheochitieu.Name = "chkTinhthetichtheochitieu";
			this.chkTinhthetichtheochitieu.Size = new global::System.Drawing.Size(168, 19);
			this.chkTinhthetichtheochitieu.TabIndex = 118;
			this.chkTinhthetichtheochitieu.TabStop = false;
			this.chkTinhthetichtheochitieu.Text = "Tính thể tích theo chỉ tiêu?";
			this.chkTinhthetichtheochitieu.UseVisualStyleBackColor = true;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label10.Location = new global::System.Drawing.Point(1, 339);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(131, 23);
			this.label10.TabIndex = 117;
			this.label10.Text = "Quy chuẩn so sánh";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label9.Location = new global::System.Drawing.Point(17, 311);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(115, 23);
			this.label9.TabIndex = 116;
			this.label9.Text = "Đơn vị chỉ tiêu";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label8.Location = new global::System.Drawing.Point(17, 286);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(115, 23);
			this.label8.TabIndex = 115;
			this.label8.Text = "Thể tích tối thiểu:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(309, 258);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(565, 22);
			this.vbLine1.TabIndex = 114;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "";
			this.txtDonvitinh._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDonvitinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDonvitinh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDonvitinh.AutoCompleteList");
			this.txtDonvitinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDonvitinh.CaseSensitive = false;
			this.txtDonvitinh.CompareNoID = true;
			this.txtDonvitinh.DefaultCode = "-1";
			this.txtDonvitinh.DefaultID = "-1";
			this.txtDonvitinh.Drug_ID = null;
			this.txtDonvitinh.Enabled = false;
			this.txtDonvitinh.ExtraWidth = 0;
			this.txtDonvitinh.FillValueAfterSelect = false;
			this.txtDonvitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDonvitinh.LOAI_DANHMUC = "DONVITINH";
			this.txtDonvitinh.Location = new global::System.Drawing.Point(137, 313);
			this.txtDonvitinh.MaxHeight = -1;
			this.txtDonvitinh.MinTypedCharacters = 2;
			this.txtDonvitinh.MyCode = "-1";
			this.txtDonvitinh.MyID = "-1";
			this.txtDonvitinh.Name = "txtDonvitinh";
			this.txtDonvitinh.RaiseEvent = false;
			this.txtDonvitinh.RaiseEventEnter = false;
			this.txtDonvitinh.RaiseEventEnterWhenEmpty = false;
			this.txtDonvitinh.SelectedIndex = -1;
			this.txtDonvitinh.Size = new global::System.Drawing.Size(276, 21);
			this.txtDonvitinh.splitChar = '@';
			this.txtDonvitinh.splitCharIDAndCode = '#';
			this.txtDonvitinh.TabIndex = 11;
			this.txtDonvitinh.TakeCode = false;
			this.txtDonvitinh.txtMyCode = null;
			this.txtDonvitinh.txtMyCode_Edit = null;
			this.txtDonvitinh.txtMyID = null;
			this.txtDonvitinh.txtMyID_Edit = null;
			this.txtDonvitinh.txtMyName = null;
			this.txtDonvitinh.txtMyName_Edit = null;
			this.txtDonvitinh.txtNext = null;
			this.txtThetichtoithieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThetichtoithieu.Enabled = false;
			this.txtThetichtoithieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtThetichtoithieu.Location = new global::System.Drawing.Point(137, 286);
			this.txtThetichtoithieu.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtThetichtoithieu.Name = "txtThetichtoithieu";
			this.txtThetichtoithieu.Size = new global::System.Drawing.Size(276, 21);
			this.txtThetichtoithieu.TabIndex = 10;
			this.txtThetichtoithieu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 483);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(778, 23);
			this.lblMsg.TabIndex = 110;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.nmrDongia.Font = new global::System.Drawing.Font("Arial", 9f);
			this.nmrDongia.Location = new global::System.Drawing.Point(531, 104);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.nmrDongia;
			int[] array = new int[4];
			array[0] = 10000000;
			numericUpDown.Maximum = new decimal(array);
			this.nmrDongia.Name = "nmrDongia";
			this.nmrDongia.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.nmrDongia.Size = new global::System.Drawing.Size(246, 21);
			this.nmrDongia.TabIndex = 4;
			this.nmrDongia.ThousandsSeparator = true;
			this.nmrDongia.UpDownAlign = global::System.Windows.Forms.LeftRightAlignment.Left;
			this.nmrDongia.Visible = false;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label5.Location = new global::System.Drawing.Point(429, 103);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(96, 23);
			this.label5.TabIndex = 109;
			this.label5.Text = "Đơn giá:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Visible = false;
			this.chkTrangthai.AutoSize = true;
			this.chkTrangthai.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkTrangthai.Location = new global::System.Drawing.Point(137, 434);
			this.chkTrangthai.Name = "chkTrangthai";
			this.chkTrangthai.Size = new global::System.Drawing.Size(88, 19);
			this.chkTrangthai.TabIndex = 15;
			this.chkTrangthai.TabStop = false;
			this.chkTrangthai.Text = "Trạng thái?";
			this.chkTrangthai.UseVisualStyleBackColor = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(416, 187);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(109, 23);
			this.label3.TabIndex = 106;
			this.label3.Text = "Phòng thực hiện";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboPhongthuchien.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboPhongthuchien.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPhongthuchien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboPhongthuchien.Location = new global::System.Drawing.Point(531, 187);
			this.cboPhongthuchien.Name = "cboPhongthuchien";
			this.cboPhongthuchien.Size = new global::System.Drawing.Size(247, 21);
			this.cboPhongthuchien.TabIndex = 8;
			this.cboPhongthuchien.Text = "Khoa thực hiện";
			this.txtchidan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtchidan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtchidan.Location = new global::System.Drawing.Point(137, 216);
			this.txtchidan.Multiline = true;
			this.txtchidan.Name = "txtchidan";
			this.txtchidan.Size = new global::System.Drawing.Size(641, 34);
			this.txtchidan.TabIndex = 9;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label7.Location = new global::System.Drawing.Point(13, 214);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(115, 23);
			this.label7.TabIndex = 103;
			this.label7.Text = "Chỉ dẫn chung:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label7, "Nếu các chi tiết của Dịch vụ này không có chỉ dẫn thì sẽ dùng thông tin chỉ dẫn chung này để in lên phiếu chỉ định hướng dẫn cho Bệnh nhân");
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(3, 133);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(125, 23);
			this.label6.TabIndex = 102;
			this.label6.Text = "Nhóm in";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(2, 189);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(125, 23);
			this.label4.TabIndex = 100;
			this.label4.Text = "Khoa thực hiện";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDepartment.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboDepartment.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDepartment.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboDepartment.Location = new global::System.Drawing.Point(137, 188);
			this.cboDepartment.Name = "cboDepartment";
			this.cboDepartment.Size = new global::System.Drawing.Size(275, 21);
			this.cboDepartment.TabIndex = 7;
			this.cboDepartment.Text = "Khoa thực hiện";
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(420, 132);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(106, 23);
			this.label2.TabIndex = 98;
			this.label2.Text = "Nhóm báo cáo";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhombaocao.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbonhombaocao.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cbonhombaocao.FormattingEnabled = true;
			this.cbonhombaocao.Location = new global::System.Drawing.Point(532, 132);
			this.cbonhombaocao.Name = "cbonhombaocao";
			this.cbonhombaocao.Size = new global::System.Drawing.Size(246, 23);
			this.cbonhombaocao.TabIndex = 6;
			this.cboNhomin.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboNhomin.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboNhomin.FormattingEnabled = true;
			this.cboNhomin.Items.AddRange(new object[]
			{
				"Phiếu xét nghiệm",
				"Phiếu X Quang",
				"Phiếu siêu âm",
				"Phiếu điện tim",
				"Phiếu nội soi",
				"Phiếu điện não đồ"
			});
			this.cboNhomin.Location = new global::System.Drawing.Point(137, 132);
			this.cboNhomin.Name = "cboNhomin";
			this.cboNhomin.Size = new global::System.Drawing.Size(276, 23);
			this.cboNhomin.TabIndex = 5;
			this.chkHaveDetail.AutoSize = true;
			this.chkHaveDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkHaveDetail.Location = new global::System.Drawing.Point(249, 433);
			this.chkHaveDetail.Name = "chkHaveDetail";
			this.chkHaveDetail.Size = new global::System.Drawing.Size(113, 19);
			this.chkHaveDetail.TabIndex = 16;
			this.chkHaveDetail.TabStop = false;
			this.chkHaveDetail.Text = "Hiển thị chi tiết?";
			this.chkHaveDetail.UseVisualStyleBackColor = true;
			this.chkHaveDetail.Visible = false;
			this.chkHighTech.AutoSize = true;
			this.chkHighTech.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkHighTech.ForeColor = global::System.Drawing.Color.Navy;
			this.chkHighTech.Location = new global::System.Drawing.Point(376, 434);
			this.chkHighTech.Name = "chkHighTech";
			this.chkHighTech.Size = new global::System.Drawing.Size(155, 19);
			this.chkHighTech.TabIndex = 17;
			this.chkHighTech.TabStop = false;
			this.chkHighTech.Text = "Là dịch vụ kỹ thuật cao?";
			this.chkHighTech.UseVisualStyleBackColor = true;
			this.txtDesc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDesc.Location = new global::System.Drawing.Point(137, 394);
			this.txtDesc.Multiline = true;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(641, 34);
			this.txtDesc.TabIndex = 14;
			this.lblDescription.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblDescription.Location = new global::System.Drawing.Point(-2, 394);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new global::System.Drawing.Size(125, 23);
			this.lblDescription.TabIndex = 91;
			this.lblDescription.Text = "Ghi chú";
			this.lblDescription.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboServiceType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboServiceType.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboServiceType.FormattingEnabled = true;
			this.cboServiceType.Location = new global::System.Drawing.Point(531, 22);
			this.cboServiceType.Name = "cboServiceType";
			this.cboServiceType.Size = new global::System.Drawing.Size(246, 23);
			this.cboServiceType.TabIndex = 1;
			this.txtServiceOrder.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtServiceOrder.Location = new global::System.Drawing.Point(137, 104);
			this.txtServiceOrder.Name = "txtServiceOrder";
			this.txtServiceOrder.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.txtServiceOrder.Size = new global::System.Drawing.Size(275, 21);
			this.txtServiceOrder.TabIndex = 3;
			this.txtServiceOrder.UpDownAlign = global::System.Windows.Forms.LeftRightAlignment.Left;
			this.lblIntOrder.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblIntOrder.Location = new global::System.Drawing.Point(7, 107);
			this.lblIntOrder.Name = "lblIntOrder";
			this.lblIntOrder.Size = new global::System.Drawing.Size(125, 23);
			this.lblIntOrder.TabIndex = 89;
			this.lblIntOrder.Text = "STT hiển thị:";
			this.lblIntOrder.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblServiceType.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblServiceType.ForeColor = global::System.Drawing.Color.Red;
			this.lblServiceType.Location = new global::System.Drawing.Point(423, 22);
			this.lblServiceType.Name = "lblServiceType";
			this.lblServiceType.Size = new global::System.Drawing.Size(97, 23);
			this.lblServiceType.TabIndex = 88;
			this.lblServiceType.Text = "Loại Dịch Vụ";
			this.lblServiceType.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Enabled = false;
			this.txtID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtID.Location = new global::System.Drawing.Point(137, 24);
			this.txtID.MaxLength = 1;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(79, 21);
			this.txtID.TabIndex = 94;
			this.txtID.TabStop = false;
			this.txtID.Visible = false;
			this.cmdThoat.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdThoat.Location = new global::System.Drawing.Point(419, 515);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(120, 35);
			this.cmdThoat.TabIndex = 19;
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdGhi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdGhi.Location = new global::System.Drawing.Point(281, 515);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new global::System.Drawing.Size(117, 35);
			this.cmdGhi.TabIndex = 18;
			this.cmdGhi.Text = "Lưu(Ctrl+S)";
			this.cmdGhi.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdGhi.UseVisualStyleBackColor = true;
			this.cmdGhi.Click += new global::System.EventHandler(this.cmdGhi_Click_1);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grpControl);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdGhi);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_dichvucls";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THÔNG TIN DỊCH VỤ";
			base.Load += new global::System.EventHandler(this.frm_themmoi_dichvucls_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_dichvucls_KeyDown);
			base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.frm_themmoi_dichvucls_KeyPress);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrDongia).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtServiceOrder).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002C55 RID: 11349
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002C56 RID: 11350
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04002C57 RID: 11351
		private global::System.Windows.Forms.ComboBox cboNhomin;

		// Token: 0x04002C58 RID: 11352
		private global::System.Windows.Forms.CheckBox chkHaveDetail;

		// Token: 0x04002C59 RID: 11353
		private global::System.Windows.Forms.CheckBox chkHighTech;

		// Token: 0x04002C5A RID: 11354
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04002C5B RID: 11355
		private global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04002C5C RID: 11356
		private global::System.Windows.Forms.Label lblDescription;

		// Token: 0x04002C5D RID: 11357
		private global::System.Windows.Forms.ComboBox cboServiceType;

		// Token: 0x04002C5E RID: 11358
		private global::System.Windows.Forms.NumericUpDown txtServiceOrder;

		// Token: 0x04002C5F RID: 11359
		private global::System.Windows.Forms.Label lblIntOrder;

		// Token: 0x04002C60 RID: 11360
		private global::System.Windows.Forms.Label lblServiceType;

		// Token: 0x04002C61 RID: 11361
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x04002C62 RID: 11362
		private global::System.Windows.Forms.Button cmdGhi;

		// Token: 0x04002C63 RID: 11363
		private global::System.Windows.Forms.ComboBox cbonhombaocao;

		// Token: 0x04002C64 RID: 11364
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002C65 RID: 11365
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002C66 RID: 11366
		private global::Janus.Windows.EditControls.UIComboBox cboDepartment;

		// Token: 0x04002C67 RID: 11367
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002C68 RID: 11368
		private global::System.Windows.Forms.TextBox txtchidan;

		// Token: 0x04002C69 RID: 11369
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002C6A RID: 11370
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002C6B RID: 11371
		private global::Janus.Windows.EditControls.UIComboBox cboPhongthuchien;

		// Token: 0x04002C6C RID: 11372
		private global::System.Windows.Forms.CheckBox chkTrangthai;

		// Token: 0x04002C6D RID: 11373
		private global::System.Windows.Forms.NumericUpDown nmrDongia;

		// Token: 0x04002C6E RID: 11374
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002C6F RID: 11375
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002C70 RID: 11376
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002C71 RID: 11377
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDonvitinh;

		// Token: 0x04002C72 RID: 11378
		private global::MaskedTextBox.MaskedTextBox txtThetichtoithieu;

		// Token: 0x04002C73 RID: 11379
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04002C74 RID: 11380
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04002C75 RID: 11381
		private global::MaskedTextBox.MaskedTextBox txtSongaytraKQ;

		// Token: 0x04002C76 RID: 11382
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtQuychuan;

		// Token: 0x04002C77 RID: 11383
		private global::System.Windows.Forms.CheckBox chkCososanh;

		// Token: 0x04002C78 RID: 11384
		private global::System.Windows.Forms.CheckBox chkTinhthetichtheochitieu;

		// Token: 0x04002C79 RID: 11385
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04002C7A RID: 11386
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002C7B RID: 11387
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002C7C RID: 11388
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04002C7D RID: 11389
		private global::System.Windows.Forms.CheckBox chkKiemnghiem;

		// Token: 0x04002C7E RID: 11390
		private global::System.Windows.Forms.TextBox txtMaBHYT;

		// Token: 0x04002C7F RID: 11391
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04002C80 RID: 11392
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04002C81 RID: 11393
		private global::System.Windows.Forms.TextBox txtTenBHYT;

		// Token: 0x04002C82 RID: 11394
		private global::System.Windows.Forms.Label lblServiceName;

		// Token: 0x04002C83 RID: 11395
		private global::System.Windows.Forms.TextBox txtServiceName;

		// Token: 0x04002C84 RID: 11396
		private global::System.Windows.Forms.TextBox txtServiceCode;

		// Token: 0x04002C85 RID: 11397
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002C86 RID: 11398
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhominphoiBHYT;

		// Token: 0x04002C87 RID: 11399
		private global::System.Windows.Forms.Label label15;
	}
}
