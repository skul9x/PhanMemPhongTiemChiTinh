namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000CA RID: 202
	public partial class frm_KCB_MokhoaBenhnhan : global::System.Windows.Forms.Form
	{
		// Token: 0x060011CE RID: 4558 RVA: 0x0022CFE8 File Offset: 0x0022B1E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x0022D020 File Offset: 0x0022B220
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_KCB_MokhoaBenhnhan));
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lblTitle2 = new global::System.Windows.Forms.Label();
			this.lblTitle1 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdKhoa = new global::Janus.Windows.EditControls.UIButton();
			this.cmdMoKhoa = new global::Janus.Windows.EditControls.UIButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMaluotkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.pnlThongtinBNKCB = new global::System.Windows.Forms.Panel();
			this.editBox1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.editBox2 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtTrangthaiNoitru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtTrangthaiNgoaitru = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblGiuong = new global::System.Windows.Forms.Label();
			this.lblBuong = new global::System.Windows.Forms.Label();
			this.lblKhoaDieutri = new global::System.Windows.Forms.Label();
			this.txtGiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKhoaDieuTri = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtpNgayhethanBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label17 = new global::System.Windows.Forms.Label();
			this.dtInput_Date = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDiachiBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtNguoiTiepNhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.txtDepartment_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBHTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtPatient_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtObjectType_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.pnlThongtinBNKCB.SuspendLayout();
			base.SuspendLayout();
			this.errorProvider1.BlinkStyle = global::System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
			this.errorProvider1.ContainerControl = this;
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.lblTitle2);
			this.panel1.Controls.Add(this.lblTitle1);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(732, 78);
			this.panel1.TabIndex = 3;
			this.lblTitle2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTitle2.Location = new global::System.Drawing.Point(108, 33);
			this.lblTitle2.Name = "lblTitle2";
			this.lblTitle2.Size = new global::System.Drawing.Size(447, 21);
			this.lblTitle2.TabIndex = 542;
			this.lblTitle2.Text = "Nhập mã lượt khám để bắt đầu tìm kiếm Bệnh nhân...";
			this.lblTitle2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblTitle1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTitle1.Location = new global::System.Drawing.Point(77, 9);
			this.lblTitle1.Name = "lblTitle1";
			this.lblTitle1.Size = new global::System.Drawing.Size(464, 21);
			this.lblTitle1.TabIndex = 541;
			this.lblTitle1.Text = "Khóa-Mở khóa Bệnh nhân";
			this.lblTitle1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(71, 76);
			this.panel2.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.cmdKhoa);
			this.uiGroupBox1.Controls.Add(this.cmdMoKhoa);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtMaluotkham);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 78);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(732, 77);
			this.uiGroupBox1.TabIndex = 4;
			this.uiGroupBox1.Text = "Tìm kiếm Bệnh nhân";
			this.cmdKhoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdKhoa.Image");
			this.cmdKhoa.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdKhoa.Location = new global::System.Drawing.Point(399, 24);
			this.cmdKhoa.Name = "cmdKhoa";
			this.cmdKhoa.Size = new global::System.Drawing.Size(122, 28);
			this.cmdKhoa.TabIndex = 2;
			this.cmdKhoa.Text = "Khóa";
			this.cmdMoKhoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdMoKhoa.Image");
			this.cmdMoKhoa.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdMoKhoa.Location = new global::System.Drawing.Point(271, 24);
			this.cmdMoKhoa.Name = "cmdMoKhoa";
			this.cmdMoKhoa.Size = new global::System.Drawing.Size(122, 28);
			this.cmdMoKhoa.TabIndex = 1;
			this.cmdMoKhoa.Text = "Mở khóa";
			this.cmdMoKhoa.ToolTipText = "Mở lại lần khám cho bệnh nhân. Cẩn thận khi sử dụng chức năng này";
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(21, 32);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(79, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã lần khám";
			this.txtMaluotkham.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtMaluotkham.Location = new global::System.Drawing.Point(106, 29);
			this.txtMaluotkham.MaxLength = 8;
			this.txtMaluotkham.Name = "txtMaluotkham";
			this.txtMaluotkham.Size = new global::System.Drawing.Size(159, 21);
			this.txtMaluotkham.TabIndex = 0;
			this.pnlThongtinBNKCB.Controls.Add(this.editBox1);
			this.pnlThongtinBNKCB.Controls.Add(this.label22);
			this.pnlThongtinBNKCB.Controls.Add(this.editBox2);
			this.pnlThongtinBNKCB.Controls.Add(this.label21);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTrangthaiNoitru);
			this.pnlThongtinBNKCB.Controls.Add(this.label13);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTrangthaiNgoaitru);
			this.pnlThongtinBNKCB.Controls.Add(this.lblGiuong);
			this.pnlThongtinBNKCB.Controls.Add(this.lblBuong);
			this.pnlThongtinBNKCB.Controls.Add(this.lblKhoaDieutri);
			this.pnlThongtinBNKCB.Controls.Add(this.txtGiuong);
			this.pnlThongtinBNKCB.Controls.Add(this.txtBuong);
			this.pnlThongtinBNKCB.Controls.Add(this.txtKhoaDieuTri);
			this.pnlThongtinBNKCB.Controls.Add(this.label11);
			this.pnlThongtinBNKCB.Controls.Add(this.dtpNgayhethanBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.label17);
			this.pnlThongtinBNKCB.Controls.Add(this.dtInput_Date);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDiaChi);
			this.pnlThongtinBNKCB.Controls.Add(this.txtGioitinh);
			this.pnlThongtinBNKCB.Controls.Add(this.txtTuoi);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDiachiBHYT);
			this.pnlThongtinBNKCB.Controls.Add(this.txtNguoiTiepNhan);
			this.pnlThongtinBNKCB.Controls.Add(this.label18);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPatient_Name);
			this.pnlThongtinBNKCB.Controls.Add(this.label20);
			this.pnlThongtinBNKCB.Controls.Add(this.txtDepartment_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPatient_ID);
			this.pnlThongtinBNKCB.Controls.Add(this.txtBHTT);
			this.pnlThongtinBNKCB.Controls.Add(this.label19);
			this.pnlThongtinBNKCB.Controls.Add(this.txtPatient_Code);
			this.pnlThongtinBNKCB.Controls.Add(this.label15);
			this.pnlThongtinBNKCB.Controls.Add(this.txtObjectType_Name);
			this.pnlThongtinBNKCB.Controls.Add(this.label16);
			this.pnlThongtinBNKCB.Controls.Add(this.label4);
			this.pnlThongtinBNKCB.Controls.Add(this.label30);
			this.pnlThongtinBNKCB.Controls.Add(this.txtSoBHYT);
			this.pnlThongtinBNKCB.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlThongtinBNKCB.Location = new global::System.Drawing.Point(0, 155);
			this.pnlThongtinBNKCB.Name = "pnlThongtinBNKCB";
			this.pnlThongtinBNKCB.Size = new global::System.Drawing.Size(732, 260);
			this.pnlThongtinBNKCB.TabIndex = 5;
			this.editBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.editBox1.Location = new global::System.Drawing.Point(105, 157);
			this.editBox1.Name = "editBox1";
			this.editBox1.Size = new global::System.Drawing.Size(624, 21);
			this.editBox1.TabIndex = 17;
			this.editBox1.TabStop = false;
			this.label22.AutoSize = true;
			this.label22.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.Color.Black;
			this.label22.Location = new global::System.Drawing.Point(5, 186);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(94, 15);
			this.label22.TabIndex = 471;
			this.label22.Text = "Nơi chuyển đi";
			this.editBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.editBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.editBox2.Location = new global::System.Drawing.Point(105, 184);
			this.editBox2.Name = "editBox2";
			this.editBox2.Size = new global::System.Drawing.Size(624, 21);
			this.editBox2.TabIndex = 18;
			this.editBox2.TabStop = false;
			this.label21.AutoSize = true;
			this.label21.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Black;
			this.label21.Location = new global::System.Drawing.Point(2, 160);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(106, 15);
			this.label21.TabIndex = 469;
			this.label21.Text = "Nơi chuyển đến";
			this.txtTrangthaiNoitru.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTrangthaiNoitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrangthaiNoitru.Location = new global::System.Drawing.Point(367, 105);
			this.txtTrangthaiNoitru.Name = "txtTrangthaiNoitru";
			this.txtTrangthaiNoitru.ReadOnly = true;
			this.txtTrangthaiNoitru.Size = new global::System.Drawing.Size(362, 21);
			this.txtTrangthaiNoitru.TabIndex = 13;
			this.txtTrangthaiNoitru.TabStop = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(315, 106);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(49, 21);
			this.label13.TabIndex = 466;
			this.label13.Text = "Nội trú:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTrangthaiNgoaitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrangthaiNgoaitru.Location = new global::System.Drawing.Point(106, 105);
			this.txtTrangthaiNgoaitru.Name = "txtTrangthaiNgoaitru";
			this.txtTrangthaiNgoaitru.ReadOnly = true;
			this.txtTrangthaiNgoaitru.Size = new global::System.Drawing.Size(204, 21);
			this.txtTrangthaiNgoaitru.TabIndex = 12;
			this.txtTrangthaiNgoaitru.TabStop = false;
			this.lblGiuong.AutoSize = true;
			this.lblGiuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblGiuong.ForeColor = global::System.Drawing.Color.Black;
			this.lblGiuong.Location = new global::System.Drawing.Point(484, 133);
			this.lblGiuong.Name = "lblGiuong";
			this.lblGiuong.Size = new global::System.Drawing.Size(53, 15);
			this.lblGiuong.TabIndex = 464;
			this.lblGiuong.Text = "Giường";
			this.lblBuong.AutoSize = true;
			this.lblBuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBuong.ForeColor = global::System.Drawing.Color.Black;
			this.lblBuong.Location = new global::System.Drawing.Point(313, 132);
			this.lblBuong.Name = "lblBuong";
			this.lblBuong.Size = new global::System.Drawing.Size(48, 15);
			this.lblBuong.TabIndex = 463;
			this.lblBuong.Text = "Buồng";
			this.lblKhoaDieutri.AutoSize = true;
			this.lblKhoaDieutri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoaDieutri.ForeColor = global::System.Drawing.Color.Black;
			this.lblKhoaDieutri.Location = new global::System.Drawing.Point(15, 133);
			this.lblKhoaDieutri.Name = "lblKhoaDieutri";
			this.lblKhoaDieutri.Size = new global::System.Drawing.Size(85, 15);
			this.lblKhoaDieutri.TabIndex = 462;
			this.lblKhoaDieutri.Text = "Khoa nội trú";
			this.txtGiuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtGiuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiuong.Location = new global::System.Drawing.Point(543, 129);
			this.txtGiuong.Name = "txtGiuong";
			this.txtGiuong.Size = new global::System.Drawing.Size(186, 21);
			this.txtGiuong.TabIndex = 16;
			this.txtBuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBuong.Location = new global::System.Drawing.Point(367, 129);
			this.txtBuong.Name = "txtBuong";
			this.txtBuong.ReadOnly = true;
			this.txtBuong.Size = new global::System.Drawing.Size(111, 21);
			this.txtBuong.TabIndex = 15;
			this.txtBuong.TabStop = false;
			this.txtKhoaDieuTri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoaDieuTri.Location = new global::System.Drawing.Point(105, 130);
			this.txtKhoaDieuTri.Name = "txtKhoaDieuTri";
			this.txtKhoaDieuTri.ReadOnly = true;
			this.txtKhoaDieuTri.Size = new global::System.Drawing.Size(204, 21);
			this.txtKhoaDieuTri.TabIndex = 14;
			this.txtKhoaDieuTri.TabStop = false;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(12, 106);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(91, 21);
			this.label11.TabIndex = 458;
			this.label11.Text = "Ngoại trú:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhethanBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtpNgayhethanBHYT.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayhethanBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayhethanBHYT.DropDownCalendar.Name = "";
			this.dtpNgayhethanBHYT.Enabled = false;
			this.dtpNgayhethanBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayhethanBHYT.ForeColor = global::System.Drawing.Color.Navy;
			this.dtpNgayhethanBHYT.Location = new global::System.Drawing.Point(529, 57);
			this.dtpNgayhethanBHYT.Name = "dtpNgayhethanBHYT";
			this.dtpNgayhethanBHYT.ReadOnly = true;
			this.dtpNgayhethanBHYT.ShowUpDown = true;
			this.dtpNgayhethanBHYT.Size = new global::System.Drawing.Size(200, 21);
			this.dtpNgayhethanBHYT.TabIndex = 8;
			this.dtpNgayhethanBHYT.TabStop = false;
			this.dtpNgayhethanBHYT.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label17.ForeColor = global::System.Drawing.Color.Black;
			this.label17.Location = new global::System.Drawing.Point(391, 57);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(123, 21);
			this.label17.TabIndex = 456;
			this.label17.Text = "Ngày hết hạn BHYT:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtInput_Date.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtInput_Date.CustomFormat = "dd/MM/yyyy";
			this.dtInput_Date.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtInput_Date.DropDownCalendar.Name = "";
			this.dtInput_Date.Enabled = false;
			this.dtInput_Date.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtInput_Date.Location = new global::System.Drawing.Point(529, 9);
			this.dtInput_Date.Name = "dtInput_Date";
			this.dtInput_Date.ReadOnly = true;
			this.dtInput_Date.ShowUpDown = true;
			this.dtInput_Date.Size = new global::System.Drawing.Size(200, 21);
			this.dtInput_Date.TabIndex = 2;
			this.dtInput_Date.TabStop = false;
			this.dtInput_Date.Value = new global::System.DateTime(2013, 8, 10, 0, 0, 0, 0);
			this.txtDiaChi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiaChi.Location = new global::System.Drawing.Point(106, 57);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(283, 21);
			this.txtDiaChi.TabIndex = 7;
			this.txtDiaChi.TabStop = false;
			this.txtGioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGioitinh.Location = new global::System.Drawing.Point(285, 33);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(35, 21);
			this.txtGioitinh.TabIndex = 4;
			this.txtGioitinh.TabStop = false;
			this.txtTuoi.BackColor = global::System.Drawing.Color.White;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTuoi.Location = new global::System.Drawing.Point(321, 33);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(68, 21);
			this.txtTuoi.TabIndex = 5;
			this.txtTuoi.TabStop = false;
			this.txtDiachiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDiachiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachiBHYT.ForeColor = global::System.Drawing.Color.Black;
			this.txtDiachiBHYT.Location = new global::System.Drawing.Point(281, 81);
			this.txtDiachiBHYT.Name = "txtDiachiBHYT";
			this.txtDiachiBHYT.ReadOnly = true;
			this.txtDiachiBHYT.Size = new global::System.Drawing.Size(448, 21);
			this.txtDiachiBHYT.TabIndex = 11;
			this.txtDiachiBHYT.TabStop = false;
			this.txtNguoiTiepNhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoiTiepNhan.BackColor = global::System.Drawing.Color.White;
			this.txtNguoiTiepNhan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtNguoiTiepNhan.Location = new global::System.Drawing.Point(771, 158);
			this.txtNguoiTiepNhan.Name = "txtNguoiTiepNhan";
			this.txtNguoiTiepNhan.ReadOnly = true;
			this.txtNguoiTiepNhan.Size = new global::System.Drawing.Size(274, 21);
			this.txtNguoiTiepNhan.TabIndex = 433;
			this.txtNguoiTiepNhan.TabStop = false;
			this.txtNguoiTiepNhan.Visible = false;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label18.Location = new global::System.Drawing.Point(18, 7);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(86, 21);
			this.label18.TabIndex = 9;
			this.label18.Text = "Mã lần khám:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Name.ForeColor = global::System.Drawing.Color.Black;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(106, 33);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(178, 21);
			this.txtPatient_Name.TabIndex = 3;
			this.txtPatient_Name.TabStop = false;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label20.Location = new global::System.Drawing.Point(1, 33);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(99, 21);
			this.label20.TabIndex = 5;
			this.label20.Text = "Tên Bệnh nhân:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDepartment_ID.BackColor = global::System.Drawing.Color.White;
			this.txtDepartment_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDepartment_ID.Location = new global::System.Drawing.Point(768, 180);
			this.txtDepartment_ID.Name = "txtDepartment_ID";
			this.txtDepartment_ID.ReadOnly = true;
			this.txtDepartment_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtDepartment_ID.TabIndex = 20;
			this.txtDepartment_ID.TabStop = false;
			this.txtDepartment_ID.Visible = false;
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(281, 8);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.ReadOnly = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(108, 21);
			this.txtPatient_ID.TabIndex = 1;
			this.txtPatient_ID.TabStop = false;
			this.txtBHTT.BackColor = global::System.Drawing.Color.White;
			this.txtBHTT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBHTT.ForeColor = global::System.Drawing.Color.Black;
			this.txtBHTT.Location = new global::System.Drawing.Point(232, 80);
			this.txtBHTT.Name = "txtBHTT";
			this.txtBHTT.ReadOnly = true;
			this.txtBHTT.Size = new global::System.Drawing.Size(49, 22);
			this.txtBHTT.TabIndex = 10;
			this.txtBHTT.TabStop = false;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label19.Location = new global::System.Drawing.Point(233, 8);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(43, 21);
			this.label19.TabIndex = 7;
			this.label19.Text = "Mã BN";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_Code.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_Code.Location = new global::System.Drawing.Point(106, 8);
			this.txtPatient_Code.MaxLength = 8;
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.ReadOnly = true;
			this.txtPatient_Code.Size = new global::System.Drawing.Size(125, 21);
			this.txtPatient_Code.TabIndex = 0;
			this.txtPatient_Code.TabStop = false;
			this.txtPatient_Code.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatient_Code.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.Location = new global::System.Drawing.Point(0, 57);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(102, 21);
			this.label15.TabIndex = 45;
			this.label15.Text = "Địa chỉ BN:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectType_Name.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtObjectType_Name.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtObjectType_Name.Location = new global::System.Drawing.Point(529, 33);
			this.txtObjectType_Name.Name = "txtObjectType_Name";
			this.txtObjectType_Name.ReadOnly = true;
			this.txtObjectType_Name.Size = new global::System.Drawing.Size(200, 21);
			this.txtObjectType_Name.TabIndex = 6;
			this.txtObjectType_Name.TabStop = false;
			this.txtObjectType_Name.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label16.Location = new global::System.Drawing.Point(391, 33);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(123, 21);
			this.label16.TabIndex = 13;
			this.label16.Text = "Đối tượng :";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(11, 81);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(91, 21);
			this.label4.TabIndex = 17;
			this.label4.Text = "Mã thẻ BHYT:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label30.Location = new global::System.Drawing.Point(391, 8);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(123, 21);
			this.label30.TabIndex = 37;
			this.label30.Text = "Ngày nhập";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBHYT.ForeColor = global::System.Drawing.Color.Black;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(106, 81);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(125, 21);
			this.txtSoBHYT.TabIndex = 9;
			this.txtSoBHYT.TabStop = false;
			this.txtSoBHYT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(732, 402);
			base.Controls.Add(this.pnlThongtinBNKCB);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.Name = "frm_KCB_MokhoaBenhnhan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "KHÓA/MỞ KHÓA BỆNH NHÂN";
			base.Load += new global::System.EventHandler(this.frm_KCB_MokhoaBenhnhan_Load);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.pnlThongtinBNKCB.ResumeLayout(false);
			this.pnlThongtinBNKCB.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04001DD2 RID: 7634
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001DD3 RID: 7635
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001DD4 RID: 7636
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001DD5 RID: 7637
		private global::Janus.Windows.EditControls.UIButton cmdKhoa;

		// Token: 0x04001DD6 RID: 7638
		private global::Janus.Windows.EditControls.UIButton cmdMoKhoa;

		// Token: 0x04001DD7 RID: 7639
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001DD8 RID: 7640
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaluotkham;

		// Token: 0x04001DD9 RID: 7641
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001DDA RID: 7642
		private global::System.Windows.Forms.Label lblTitle2;

		// Token: 0x04001DDB RID: 7643
		private global::System.Windows.Forms.Label lblTitle1;

		// Token: 0x04001DDC RID: 7644
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001DDD RID: 7645
		private global::System.Windows.Forms.Panel pnlThongtinBNKCB;

		// Token: 0x04001DDE RID: 7646
		private global::Janus.Windows.GridEX.EditControls.EditBox editBox1;

		// Token: 0x04001DDF RID: 7647
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04001DE0 RID: 7648
		private global::Janus.Windows.GridEX.EditControls.EditBox editBox2;

		// Token: 0x04001DE1 RID: 7649
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04001DE2 RID: 7650
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTrangthaiNoitru;

		// Token: 0x04001DE3 RID: 7651
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04001DE4 RID: 7652
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTrangthaiNgoaitru;

		// Token: 0x04001DE5 RID: 7653
		private global::System.Windows.Forms.Label lblGiuong;

		// Token: 0x04001DE6 RID: 7654
		private global::System.Windows.Forms.Label lblBuong;

		// Token: 0x04001DE7 RID: 7655
		private global::System.Windows.Forms.Label lblKhoaDieutri;

		// Token: 0x04001DE8 RID: 7656
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGiuong;

		// Token: 0x04001DE9 RID: 7657
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBuong;

		// Token: 0x04001DEA RID: 7658
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhoaDieuTri;

		// Token: 0x04001DEB RID: 7659
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04001DEC RID: 7660
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayhethanBHYT;

		// Token: 0x04001DED RID: 7661
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04001DEE RID: 7662
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;

		// Token: 0x04001DEF RID: 7663
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04001DF0 RID: 7664
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x04001DF1 RID: 7665
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04001DF2 RID: 7666
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiachiBHYT;

		// Token: 0x04001DF3 RID: 7667
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNguoiTiepNhan;

		// Token: 0x04001DF4 RID: 7668
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04001DF5 RID: 7669
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04001DF6 RID: 7670
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04001DF7 RID: 7671
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDepartment_ID;

		// Token: 0x04001DF8 RID: 7672
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_ID;

		// Token: 0x04001DF9 RID: 7673
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHTT;

		// Token: 0x04001DFA RID: 7674
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04001DFB RID: 7675
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;

		// Token: 0x04001DFC RID: 7676
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04001DFD RID: 7677
		private global::Janus.Windows.GridEX.EditControls.EditBox txtObjectType_Name;

		// Token: 0x04001DFE RID: 7678
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04001DFF RID: 7679
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001E00 RID: 7680
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04001E01 RID: 7681
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;
	}
}
