namespace VNS.HIS.UI.Forms.Noitru
{
	// Token: 0x020000D2 RID: 210
	public partial class FrmTrichBienBanHoiChan : global::System.Windows.Forms.Form
	{
		// Token: 0x06001305 RID: 4869 RVA: 0x0025C114 File Offset: 0x0025A314
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0025C14C File Offset: 0x0025A34C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Noitru.FrmTrichBienBanHoiChan));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtid = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtGiuong_lapphieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label49 = new global::System.Windows.Forms.Label();
			this.txtBuong_lapphieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label47 = new global::System.Windows.Forms.Label();
			this.txtChanDoan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBHTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpNgayhethanBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtidbuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtidgiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txthuongdieutri = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtketluan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtTomtatquatrinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtThanhvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtchutoa = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtThuKy = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label30 = new global::System.Windows.Forms.Label();
			this.groupBox3 = new global::System.Windows.Forms.GroupBox();
			this.chkInSauKhiLuu = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdThoat = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInPhieu = new global::Janus.Windows.EditControls.UIButton();
			this.cmdLuuHoichan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuyBienban = new global::Janus.Windows.EditControls.UIButton();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(838, 501);
			this.panel1.TabIndex = 0;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(838, 501);
			this.splitContainer1.SplitterDistance = 124;
			this.splitContainer1.TabIndex = 0;
			this.groupBox1.Controls.Add(this.txtid);
			this.groupBox1.Controls.Add(this.lblMsg);
			this.groupBox1.Controls.Add(this.txtGiuong_lapphieu);
			this.groupBox1.Controls.Add(this.label49);
			this.groupBox1.Controls.Add(this.txtBuong_lapphieu);
			this.groupBox1.Controls.Add(this.label47);
			this.groupBox1.Controls.Add(this.txtChanDoan);
			this.groupBox1.Controls.Add(this.txtSoBHYT);
			this.groupBox1.Controls.Add(this.txtBHTT);
			this.groupBox1.Controls.Add(this.dtpNgayhethanBHYT);
			this.groupBox1.Controls.Add(this.label17);
			this.groupBox1.Controls.Add(this.txtDiaChi);
			this.groupBox1.Controls.Add(this.txtPatient_Name);
			this.groupBox1.Controls.Add(this.txtTuoi);
			this.groupBox1.Controls.Add(this.txtGioitinh);
			this.groupBox1.Controls.Add(this.txtPatient_ID);
			this.groupBox1.Controls.Add(this.label19);
			this.groupBox1.Controls.Add(this.txtPatient_Code);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.label15);
			this.groupBox1.Controls.Add(this.label20);
			this.groupBox1.Controls.Add(this.label18);
			this.groupBox1.Controls.Add(this.txtidbuong);
			this.groupBox1.Controls.Add(this.txtidgiuong);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(838, 124);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin bệnh nhân";
			this.txtid.BackColor = global::System.Drawing.Color.White;
			this.txtid.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtid.Location = new global::System.Drawing.Point(784, 20);
			this.txtid.Name = "txtid";
			this.txtid.ReadOnly = true;
			this.txtid.Size = new global::System.Drawing.Size(35, 21);
			this.txtid.TabIndex = 476;
			this.txtid.TabStop = false;
			this.txtid.WordWrap = false;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(458, 18);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(374, 23);
			this.lblMsg.TabIndex = 473;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtGiuong_lapphieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGiuong_lapphieu.Location = new global::System.Drawing.Point(458, 94);
			this.txtGiuong_lapphieu.Name = "txtGiuong_lapphieu";
			this.txtGiuong_lapphieu.ReadOnly = true;
			this.txtGiuong_lapphieu.Size = new global::System.Drawing.Size(361, 21);
			this.txtGiuong_lapphieu.TabIndex = 472;
			this.txtGiuong_lapphieu.TabStop = false;
			this.label49.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label49.Location = new global::System.Drawing.Point(390, 72);
			this.label49.Name = "label49";
			this.label49.Size = new global::System.Drawing.Size(65, 21);
			this.label49.TabIndex = 470;
			this.label49.Text = "Buồng";
			this.label49.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBuong_lapphieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtBuong_lapphieu.Location = new global::System.Drawing.Point(458, 70);
			this.txtBuong_lapphieu.Name = "txtBuong_lapphieu";
			this.txtBuong_lapphieu.ReadOnly = true;
			this.txtBuong_lapphieu.Size = new global::System.Drawing.Size(361, 21);
			this.txtBuong_lapphieu.TabIndex = 469;
			this.txtBuong_lapphieu.TabStop = false;
			this.label47.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label47.Location = new global::System.Drawing.Point(396, 97);
			this.label47.Name = "label47";
			this.label47.Size = new global::System.Drawing.Size(59, 21);
			this.label47.TabIndex = 471;
			this.label47.Text = "Giường";
			this.label47.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtChanDoan._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtChanDoan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtChanDoan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtChanDoan.AutoCompleteList");
			this.txtChanDoan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtChanDoan.CaseSensitive = false;
			this.txtChanDoan.CompareNoID = true;
			this.txtChanDoan.DefaultCode = "-1";
			this.txtChanDoan.DefaultID = "-1";
			this.txtChanDoan.Drug_ID = null;
			this.txtChanDoan.ExtraWidth = 0;
			this.txtChanDoan.FillValueAfterSelect = false;
			this.txtChanDoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan.LOAI_DANHMUC = "CHANDOAN";
			this.txtChanDoan.Location = new global::System.Drawing.Point(101, 94);
			this.txtChanDoan.MaxHeight = -1;
			this.txtChanDoan.MinTypedCharacters = 2;
			this.txtChanDoan.MyCode = "-1";
			this.txtChanDoan.MyID = "-1";
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.RaiseEvent = false;
			this.txtChanDoan.RaiseEventEnter = false;
			this.txtChanDoan.RaiseEventEnterWhenEmpty = false;
			this.txtChanDoan.SelectedIndex = -1;
			this.txtChanDoan.Size = new global::System.Drawing.Size(272, 21);
			this.txtChanDoan.splitChar = '@';
			this.txtChanDoan.splitCharIDAndCode = '#';
			this.txtChanDoan.TabIndex = 467;
			this.txtChanDoan.TakeCode = false;
			this.txtChanDoan.txtMyCode = null;
			this.txtChanDoan.txtMyCode_Edit = null;
			this.txtChanDoan.txtMyID = null;
			this.txtChanDoan.txtMyID_Edit = null;
			this.txtChanDoan.txtMyName = null;
			this.txtChanDoan.txtMyName_Edit = null;
			this.txtChanDoan.txtNext = null;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(458, 45);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(125, 21);
			this.txtSoBHYT.TabIndex = 464;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtBHTT.BackColor = global::System.Drawing.Color.White;
			this.txtBHTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBHTT.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.txtBHTT.Location = new global::System.Drawing.Point(585, 44);
			this.txtBHTT.Name = "txtBHTT";
			this.txtBHTT.ReadOnly = true;
			this.txtBHTT.Size = new global::System.Drawing.Size(49, 22);
			this.txtBHTT.TabIndex = 465;
			this.txtBHTT.TabStop = false;
			this.dtpNgayhethanBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtpNgayhethanBHYT.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayhethanBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhethanBHYT.DropDownCalendar.Name = "";
			this.dtpNgayhethanBHYT.Enabled = false;
			this.dtpNgayhethanBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhethanBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.dtpNgayhethanBHYT.Location = new global::System.Drawing.Point(707, 45);
			this.dtpNgayhethanBHYT.Name = "dtpNgayhethanBHYT";
			this.dtpNgayhethanBHYT.ReadOnly = true;
			this.dtpNgayhethanBHYT.ShowUpDown = true;
			this.dtpNgayhethanBHYT.Size = new global::System.Drawing.Size(112, 21);
			this.dtpNgayhethanBHYT.TabIndex = 463;
			this.dtpNgayhethanBHYT.TabStop = false;
			this.dtpNgayhethanBHYT.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label17.ForeColor = global::System.Drawing.Color.Navy;
			this.label17.Location = new global::System.Drawing.Point(640, 46);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(65, 21);
			this.label17.TabIndex = 462;
			this.label17.Text = "Hạn BHYT";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(101, 70);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(272, 21);
			this.txtDiaChi.TabIndex = 460;
			this.txtDiaChi.TabStop = false;
			this.txtPatient_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Name.ForeColor = global::System.Drawing.Color.Black;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(101, 45);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(178, 21);
			this.txtPatient_Name.TabIndex = 457;
			this.txtPatient_Name.TabStop = false;
			this.txtTuoi.BackColor = global::System.Drawing.Color.White;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTuoi.Location = new global::System.Drawing.Point(316, 45);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(57, 21);
			this.txtTuoi.TabIndex = 459;
			this.txtTuoi.TabStop = false;
			this.txtGioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGioitinh.Location = new global::System.Drawing.Point(280, 45);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(35, 21);
			this.txtGioitinh.TabIndex = 458;
			this.txtGioitinh.TabStop = false;
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(281, 21);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.Size = new global::System.Drawing.Size(92, 21);
			this.txtPatient_ID.TabIndex = 15;
			this.txtPatient_ID.TabStop = false;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label19.Location = new global::System.Drawing.Point(233, 21);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(43, 21);
			this.label19.TabIndex = 13;
			this.label19.Text = "Mã BN";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(101, 21);
			this.txtPatient_Code.MaxLength = 8;
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.Size = new global::System.Drawing.Size(125, 21);
			this.txtPatient_Code.TabIndex = 12;
			this.txtPatient_Code.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.Location = new global::System.Drawing.Point(356, 45);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(99, 21);
			this.label4.TabIndex = 466;
			this.label4.Text = "Mã thẻ BHYT";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(3, 93);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(99, 21);
			this.label1.TabIndex = 468;
			this.label1.Text = "Chẩn đoán:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.Location = new global::System.Drawing.Point(3, 70);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(99, 21);
			this.label15.TabIndex = 461;
			this.label15.Text = "Địa chỉ BN:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label20.Location = new global::System.Drawing.Point(3, 45);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(99, 21);
			this.label20.TabIndex = 456;
			this.label20.Text = "Tên Bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label18.Location = new global::System.Drawing.Point(14, 20);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(88, 21);
			this.label18.TabIndex = 14;
			this.label18.Text = "Mã lượt khám:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtidbuong.BackColor = global::System.Drawing.Color.White;
			this.txtidbuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtidbuong.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.txtidbuong.Location = new global::System.Drawing.Point(770, 69);
			this.txtidbuong.Name = "txtidbuong";
			this.txtidbuong.ReadOnly = true;
			this.txtidbuong.Size = new global::System.Drawing.Size(49, 22);
			this.txtidbuong.TabIndex = 474;
			this.txtidbuong.TabStop = false;
			this.txtidgiuong.BackColor = global::System.Drawing.Color.White;
			this.txtidgiuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtidgiuong.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.txtidgiuong.Location = new global::System.Drawing.Point(770, 93);
			this.txtidgiuong.Name = "txtidgiuong";
			this.txtidgiuong.ReadOnly = true;
			this.txtidgiuong.Size = new global::System.Drawing.Size(49, 22);
			this.txtidgiuong.TabIndex = 475;
			this.txtidgiuong.TabStop = false;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.groupBox2);
			this.splitContainer2.Panel2.Controls.Add(this.groupBox3);
			this.splitContainer2.Size = new global::System.Drawing.Size(838, 373);
			this.splitContainer2.SplitterDistance = 313;
			this.splitContainer2.TabIndex = 0;
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.txthuongdieutri);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.txtketluan);
			this.groupBox2.Controls.Add(this.label6);
			this.groupBox2.Controls.Add(this.txtTomtatquatrinh);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Controls.Add(this.txtThanhvien);
			this.groupBox2.Controls.Add(this.txtchutoa);
			this.groupBox2.Controls.Add(this.txtThuKy);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.label3);
			this.groupBox2.Controls.Add(this.dtInput_Date);
			this.groupBox2.Controls.Add(this.label30);
			this.groupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(838, 313);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thông tin biên bản";
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label8.Location = new global::System.Drawing.Point(-3, 219);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(99, 66);
			this.label8.TabIndex = 481;
			this.label8.Text = "Hướng điều trị tiếp:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txthuongdieutri._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txthuongdieutri._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txthuongdieutri._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txthuongdieutri.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txthuongdieutri.AutoCompleteList");
			this.txthuongdieutri.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txthuongdieutri.CaseSensitive = false;
			this.txthuongdieutri.CompareNoID = true;
			this.txthuongdieutri.DefaultCode = "-1";
			this.txthuongdieutri.DefaultID = "-1";
			this.txthuongdieutri.Drug_ID = null;
			this.txthuongdieutri.ExtraWidth = 0;
			this.txthuongdieutri.FillValueAfterSelect = false;
			this.txthuongdieutri.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txthuongdieutri.LOAI_DANHMUC = "HOICHAN_HUONGDTR";
			this.txthuongdieutri.Location = new global::System.Drawing.Point(101, 219);
			this.txthuongdieutri.MaxHeight = -1;
			this.txthuongdieutri.MinTypedCharacters = 2;
			this.txthuongdieutri.Multiline = true;
			this.txthuongdieutri.MyCode = "-1";
			this.txthuongdieutri.MyID = "-1";
			this.txthuongdieutri.Name = "txthuongdieutri";
			this.txthuongdieutri.RaiseEvent = false;
			this.txthuongdieutri.RaiseEventEnter = false;
			this.txthuongdieutri.RaiseEventEnterWhenEmpty = false;
			this.txthuongdieutri.SelectedIndex = -1;
			this.txthuongdieutri.Size = new global::System.Drawing.Size(718, 66);
			this.txthuongdieutri.splitChar = '@';
			this.txthuongdieutri.splitCharIDAndCode = '#';
			this.txthuongdieutri.TabIndex = 480;
			this.txthuongdieutri.TakeCode = false;
			this.txthuongdieutri.txtMyCode = null;
			this.txthuongdieutri.txtMyCode_Edit = null;
			this.txthuongdieutri.txtMyID = null;
			this.txthuongdieutri.txtMyID_Edit = null;
			this.txthuongdieutri.txtMyName = null;
			this.txthuongdieutri.txtMyName_Edit = null;
			this.txthuongdieutri.txtNext = null;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label7.Location = new global::System.Drawing.Point(-3, 147);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(99, 66);
			this.label7.TabIndex = 479;
			this.label7.Text = "Kết luận:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtketluan._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtketluan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtketluan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtketluan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtketluan.AutoCompleteList");
			this.txtketluan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtketluan.CaseSensitive = false;
			this.txtketluan.CompareNoID = true;
			this.txtketluan.DefaultCode = "-1";
			this.txtketluan.DefaultID = "-1";
			this.txtketluan.Drug_ID = null;
			this.txtketluan.ExtraWidth = 0;
			this.txtketluan.FillValueAfterSelect = false;
			this.txtketluan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtketluan.LOAI_DANHMUC = "HOICHAN_KETLUAN";
			this.txtketluan.Location = new global::System.Drawing.Point(101, 147);
			this.txtketluan.MaxHeight = -1;
			this.txtketluan.MinTypedCharacters = 2;
			this.txtketluan.Multiline = true;
			this.txtketluan.MyCode = "-1";
			this.txtketluan.MyID = "-1";
			this.txtketluan.Name = "txtketluan";
			this.txtketluan.RaiseEvent = false;
			this.txtketluan.RaiseEventEnter = false;
			this.txtketluan.RaiseEventEnterWhenEmpty = false;
			this.txtketluan.SelectedIndex = -1;
			this.txtketluan.Size = new global::System.Drawing.Size(718, 66);
			this.txtketluan.splitChar = '@';
			this.txtketluan.splitCharIDAndCode = '#';
			this.txtketluan.TabIndex = 478;
			this.txtketluan.TakeCode = false;
			this.txtketluan.txtMyCode = null;
			this.txtketluan.txtMyCode_Edit = null;
			this.txtketluan.txtMyID = null;
			this.txtketluan.txtMyID_Edit = null;
			this.txtketluan.txtMyName = null;
			this.txtketluan.txtMyName_Edit = null;
			this.txtketluan.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label6.Location = new global::System.Drawing.Point(-3, 75);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(99, 66);
			this.label6.TabIndex = 477;
			this.label6.Text = "Tóm tắt quá trình:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTomtatquatrinh._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtTomtatquatrinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTomtatquatrinh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTomtatquatrinh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTomtatquatrinh.AutoCompleteList");
			this.txtTomtatquatrinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTomtatquatrinh.CaseSensitive = false;
			this.txtTomtatquatrinh.CompareNoID = true;
			this.txtTomtatquatrinh.DefaultCode = "-1";
			this.txtTomtatquatrinh.DefaultID = "-1";
			this.txtTomtatquatrinh.Drug_ID = null;
			this.txtTomtatquatrinh.ExtraWidth = 0;
			this.txtTomtatquatrinh.FillValueAfterSelect = false;
			this.txtTomtatquatrinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTomtatquatrinh.LOAI_DANHMUC = "HOICHAN_TOMTAT";
			this.txtTomtatquatrinh.Location = new global::System.Drawing.Point(101, 75);
			this.txtTomtatquatrinh.MaxHeight = -1;
			this.txtTomtatquatrinh.MinTypedCharacters = 2;
			this.txtTomtatquatrinh.Multiline = true;
			this.txtTomtatquatrinh.MyCode = "-1";
			this.txtTomtatquatrinh.MyID = "-1";
			this.txtTomtatquatrinh.Name = "txtTomtatquatrinh";
			this.txtTomtatquatrinh.RaiseEvent = false;
			this.txtTomtatquatrinh.RaiseEventEnter = false;
			this.txtTomtatquatrinh.RaiseEventEnterWhenEmpty = false;
			this.txtTomtatquatrinh.SelectedIndex = -1;
			this.txtTomtatquatrinh.Size = new global::System.Drawing.Size(718, 66);
			this.txtTomtatquatrinh.splitChar = '@';
			this.txtTomtatquatrinh.splitCharIDAndCode = '#';
			this.txtTomtatquatrinh.TabIndex = 476;
			this.txtTomtatquatrinh.TakeCode = false;
			this.txtTomtatquatrinh.txtMyCode = null;
			this.txtTomtatquatrinh.txtMyCode_Edit = null;
			this.txtTomtatquatrinh.txtMyID = null;
			this.txtTomtatquatrinh.txtMyID_Edit = null;
			this.txtTomtatquatrinh.txtMyName = null;
			this.txtTomtatquatrinh.txtMyName_Edit = null;
			this.txtTomtatquatrinh.txtNext = null;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label5.Location = new global::System.Drawing.Point(-3, 47);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(99, 21);
			this.label5.TabIndex = 475;
			this.label5.Text = "Thành viên:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtThanhvien._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtThanhvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThanhvien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtThanhvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtThanhvien.AutoCompleteList");
			this.txtThanhvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThanhvien.CaseSensitive = false;
			this.txtThanhvien.CompareNoID = true;
			this.txtThanhvien.DefaultCode = "-1";
			this.txtThanhvien.DefaultID = "-1";
			this.txtThanhvien.Drug_ID = null;
			this.txtThanhvien.ExtraWidth = 0;
			this.txtThanhvien.FillValueAfterSelect = false;
			this.txtThanhvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThanhvien.LOAI_DANHMUC = "HOICHAN_THANHVIEN";
			this.txtThanhvien.Location = new global::System.Drawing.Point(101, 48);
			this.txtThanhvien.MaxHeight = -1;
			this.txtThanhvien.MinTypedCharacters = 2;
			this.txtThanhvien.MyCode = "-1";
			this.txtThanhvien.MyID = "-1";
			this.txtThanhvien.Name = "txtThanhvien";
			this.txtThanhvien.RaiseEvent = false;
			this.txtThanhvien.RaiseEventEnter = false;
			this.txtThanhvien.RaiseEventEnterWhenEmpty = false;
			this.txtThanhvien.SelectedIndex = -1;
			this.txtThanhvien.Size = new global::System.Drawing.Size(272, 21);
			this.txtThanhvien.splitChar = '@';
			this.txtThanhvien.splitCharIDAndCode = '#';
			this.txtThanhvien.TabIndex = 474;
			this.txtThanhvien.TakeCode = false;
			this.txtThanhvien.txtMyCode = null;
			this.txtThanhvien.txtMyCode_Edit = null;
			this.txtThanhvien.txtMyID = null;
			this.txtThanhvien.txtMyID_Edit = null;
			this.txtThanhvien.txtMyName = null;
			this.txtThanhvien.txtMyName_Edit = null;
			this.txtThanhvien.txtNext = null;
			this.txtchutoa._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtchutoa._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchutoa._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtchutoa.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtchutoa.AutoCompleteList");
			this.txtchutoa.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtchutoa.CaseSensitive = false;
			this.txtchutoa.CompareNoID = true;
			this.txtchutoa.DefaultCode = "-1";
			this.txtchutoa.DefaultID = "-1";
			this.txtchutoa.Drug_ID = null;
			this.txtchutoa.ExtraWidth = 0;
			this.txtchutoa.FillValueAfterSelect = false;
			this.txtchutoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchutoa.LOAI_DANHMUC = "HOICHAN_CHUTOA";
			this.txtchutoa.Location = new global::System.Drawing.Point(101, 21);
			this.txtchutoa.MaxHeight = -1;
			this.txtchutoa.MinTypedCharacters = 2;
			this.txtchutoa.MyCode = "-1";
			this.txtchutoa.MyID = "-1";
			this.txtchutoa.Name = "txtchutoa";
			this.txtchutoa.RaiseEvent = false;
			this.txtchutoa.RaiseEventEnter = false;
			this.txtchutoa.RaiseEventEnterWhenEmpty = false;
			this.txtchutoa.SelectedIndex = -1;
			this.txtchutoa.Size = new global::System.Drawing.Size(272, 21);
			this.txtchutoa.splitChar = '@';
			this.txtchutoa.splitCharIDAndCode = '#';
			this.txtchutoa.TabIndex = 473;
			this.txtchutoa.TakeCode = false;
			this.txtchutoa.txtMyCode = null;
			this.txtchutoa.txtMyCode_Edit = null;
			this.txtchutoa.txtMyID = null;
			this.txtchutoa.txtMyID_Edit = null;
			this.txtchutoa.txtMyName = null;
			this.txtchutoa.txtMyName_Edit = null;
			this.txtchutoa.txtNext = null;
			this.txtThuKy._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtThuKy._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThuKy._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtThuKy.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtThuKy.AutoCompleteList");
			this.txtThuKy.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThuKy.CaseSensitive = false;
			this.txtThuKy.CompareNoID = true;
			this.txtThuKy.DefaultCode = "-1";
			this.txtThuKy.DefaultID = "-1";
			this.txtThuKy.Drug_ID = null;
			this.txtThuKy.ExtraWidth = 0;
			this.txtThuKy.FillValueAfterSelect = false;
			this.txtThuKy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThuKy.LOAI_DANHMUC = "HOICHAN_THUKY";
			this.txtThuKy.Location = new global::System.Drawing.Point(458, 22);
			this.txtThuKy.MaxHeight = -1;
			this.txtThuKy.MinTypedCharacters = 2;
			this.txtThuKy.MyCode = "-1";
			this.txtThuKy.MyID = "-1";
			this.txtThuKy.Name = "txtThuKy";
			this.txtThuKy.RaiseEvent = false;
			this.txtThuKy.RaiseEventEnter = false;
			this.txtThuKy.RaiseEventEnterWhenEmpty = false;
			this.txtThuKy.SelectedIndex = -1;
			this.txtThuKy.Size = new global::System.Drawing.Size(361, 21);
			this.txtThuKy.splitChar = '@';
			this.txtThuKy.splitCharIDAndCode = '#';
			this.txtThuKy.TabIndex = 472;
			this.txtThuKy.TakeCode = false;
			this.txtThuKy.txtMyCode = null;
			this.txtThuKy.txtMyCode_Edit = null;
			this.txtThuKy.txtMyID = null;
			this.txtThuKy.txtMyID_Edit = null;
			this.txtThuKy.txtMyName = null;
			this.txtThuKy.txtMyName_Edit = null;
			this.txtThuKy.txtNext = null;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.Location = new global::System.Drawing.Point(-3, 21);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(99, 21);
			this.label2.TabIndex = 469;
			this.label2.Text = "Chủ tọa:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(354, 20);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(99, 21);
			this.label3.TabIndex = 471;
			this.label3.Text = "Thư ký:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInput_Date.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtInput_Date.Location = new global::System.Drawing.Point(458, 48);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(176, 21);
			this.dtInput_Date.TabIndex = 38;
			this.dtInput_Date.TabStop = false;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label30.Location = new global::System.Drawing.Point(386, 47);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(69, 21);
			this.label30.TabIndex = 39;
			this.label30.Text = "Ngày nhập";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.groupBox3.Controls.Add(this.cmdHuyBienban);
			this.groupBox3.Controls.Add(this.chkInSauKhiLuu);
			this.groupBox3.Controls.Add(this.cmdThoat);
			this.groupBox3.Controls.Add(this.cmdInPhieu);
			this.groupBox3.Controls.Add(this.cmdLuuHoichan);
			this.groupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new global::System.Drawing.Size(838, 56);
			this.groupBox3.TabIndex = 1;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Chức năng";
			this.groupBox3.Enter += new global::System.EventHandler(this.groupBox3_Enter);
			this.chkInSauKhiLuu.Location = new global::System.Drawing.Point(12, 21);
			this.chkInSauKhiLuu.Name = "chkInSauKhiLuu";
			this.chkInSauKhiLuu.Size = new global::System.Drawing.Size(104, 23);
			this.chkInSauKhiLuu.TabIndex = 3;
			this.chkInSauKhiLuu.Text = "In sau khi lưu";
			this.chkInSauKhiLuu.Visible = false;
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThoat.Location = new global::System.Drawing.Point(577, 19);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(125, 31);
			this.cmdThoat.TabIndex = 2;
			this.cmdThoat.Text = "Thoát";
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.cmdInPhieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieu.Image");
			this.cmdInPhieu.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieu.Location = new global::System.Drawing.Point(321, 19);
			this.cmdInPhieu.Name = "cmdInPhieu";
			this.cmdInPhieu.Size = new global::System.Drawing.Size(125, 31);
			this.cmdInPhieu.TabIndex = 1;
			this.cmdInPhieu.Text = "In phiếu";
			this.cmdInPhieu.Click += new global::System.EventHandler(this.cmdInPhieu_Click);
			this.cmdLuuHoichan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLuuHoichan.Image");
			this.cmdLuuHoichan.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdLuuHoichan.Location = new global::System.Drawing.Point(190, 19);
			this.cmdLuuHoichan.Name = "cmdLuuHoichan";
			this.cmdLuuHoichan.Size = new global::System.Drawing.Size(125, 31);
			this.cmdLuuHoichan.TabIndex = 0;
			this.cmdLuuHoichan.Text = "Lưu hội chẩn";
			this.cmdLuuHoichan.Click += new global::System.EventHandler(this.cmdLuuHoichan_Click);
			this.cmdHuyBienban.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyBienban.Image");
			this.cmdHuyBienban.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuyBienban.Location = new global::System.Drawing.Point(449, 19);
			this.cmdHuyBienban.Name = "cmdHuyBienban";
			this.cmdHuyBienban.Size = new global::System.Drawing.Size(125, 31);
			this.cmdHuyBienban.TabIndex = 4;
			this.cmdHuyBienban.Text = "Hủy biên bản";
			this.cmdHuyBienban.Click += new global::System.EventHandler(this.cmdHuyBienban_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(838, 501);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Times New Roman", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmTrichBienBanHoiChan";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "TRÍCH BIÊN BẢN HỘI CHẨN PHẪU THUẬT";
			base.Load += new global::System.EventHandler(this.FrmTrichBienBanHoiChan_Load);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400205B RID: 8283
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400205C RID: 8284
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400205D RID: 8285
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400205E RID: 8286
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x0400205F RID: 8287
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002060 RID: 8288
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04002061 RID: 8289
		private global::System.Windows.Forms.GroupBox groupBox3;

		// Token: 0x04002062 RID: 8290
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04002063 RID: 8291
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04002064 RID: 8292
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04002065 RID: 8293
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x04002066 RID: 8294
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04002067 RID: 8295
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x04002068 RID: 8296
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04002069 RID: 8297
		private global::System.Windows.Forms.Label label20;

		// Token: 0x0400206A RID: 8298
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x0400206B RID: 8299
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x0400206C RID: 8300
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhethanBHYT;

		// Token: 0x0400206D RID: 8301
		private global::System.Windows.Forms.Label label17;

		// Token: 0x0400206E RID: 8302
		private global::System.Windows.Forms.Label label15;

		// Token: 0x0400206F RID: 8303
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04002070 RID: 8304
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04002071 RID: 8305
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHTT;

		// Token: 0x04002072 RID: 8306
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002073 RID: 8307
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtChanDoan;

		// Token: 0x04002074 RID: 8308
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002075 RID: 8309
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGiuong_lapphieu;

		// Token: 0x04002076 RID: 8310
		private global::System.Windows.Forms.Label label49;

		// Token: 0x04002077 RID: 8311
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBuong_lapphieu;

		// Token: 0x04002078 RID: 8312
		private global::System.Windows.Forms.Label label47;

		// Token: 0x04002079 RID: 8313
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400207A RID: 8314
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400207B RID: 8315
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txthuongdieutri;

		// Token: 0x0400207C RID: 8316
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400207D RID: 8317
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtketluan;

		// Token: 0x0400207E RID: 8318
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400207F RID: 8319
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTomtatquatrinh;

		// Token: 0x04002080 RID: 8320
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002081 RID: 8321
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtThanhvien;

		// Token: 0x04002082 RID: 8322
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtchutoa;

		// Token: 0x04002083 RID: 8323
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtThuKy;

		// Token: 0x04002084 RID: 8324
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002085 RID: 8325
		private global::Janus.Windows.EditControls.UIButton cmdThoat;

		// Token: 0x04002086 RID: 8326
		private global::Janus.Windows.EditControls.UIButton cmdInPhieu;

		// Token: 0x04002087 RID: 8327
		private global::Janus.Windows.EditControls.UIButton cmdLuuHoichan;

		// Token: 0x04002088 RID: 8328
		private global::Janus.Windows.EditControls.UICheckBox chkInSauKhiLuu;

		// Token: 0x04002089 RID: 8329
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x0400208A RID: 8330
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidbuong;

		// Token: 0x0400208B RID: 8331
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidgiuong;

		// Token: 0x0400208C RID: 8332
		private global::Janus.Windows.GridEX.EditControls.EditBox txtid;

		// Token: 0x0400208D RID: 8333
		private global::Janus.Windows.EditControls.UIButton cmdHuyBienban;
	}
}
