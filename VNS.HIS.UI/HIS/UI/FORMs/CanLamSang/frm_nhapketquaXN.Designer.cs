namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x02000069 RID: 105
	public partial class frm_nhapketquaXN : global::System.Windows.Forms.Form
	{
		// Token: 0x0600070C RID: 1804 RVA: 0x000F9870 File Offset: 0x000F7A70
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000F98A8 File Offset: 0x000F7AA8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.CanLamSang.frm_nhapketquaXN));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpThongTinBN = new global::Janus.Windows.EditControls.UIGroupBox();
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
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtGioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdLamSach = new global::Janus.Windows.EditControls.UIButton();
			this.txtMabenhpham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.txtSoBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtMaluotkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label24 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.chkSaveAndConfirm = new global::System.Windows.Forms.CheckBox();
			this.cmdConfirm = new global::Janus.Windows.EditControls.UIButton();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdChidinh = new global::Janus.Windows.GridEX.GridEX();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.grdKetqua = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.ctxDelCLS = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuCancelResult = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).BeginInit();
			this.grpThongTinBN.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChidinh).BeginInit();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKetqua).BeginInit();
			this.ctxDelCLS.SuspendLayout();
			base.SuspendLayout();
			this.grpThongTinBN.Controls.Add(this.txtTrangthaiNoitru);
			this.grpThongTinBN.Controls.Add(this.label13);
			this.grpThongTinBN.Controls.Add(this.txtTrangthaiNgoaitru);
			this.grpThongTinBN.Controls.Add(this.lblGiuong);
			this.grpThongTinBN.Controls.Add(this.lblBuong);
			this.grpThongTinBN.Controls.Add(this.lblKhoaDieutri);
			this.grpThongTinBN.Controls.Add(this.txtGiuong);
			this.grpThongTinBN.Controls.Add(this.txtBuong);
			this.grpThongTinBN.Controls.Add(this.txtKhoaDieuTri);
			this.grpThongTinBN.Controls.Add(this.label11);
			this.grpThongTinBN.Controls.Add(this.txtDiaChi);
			this.grpThongTinBN.Controls.Add(this.label1);
			this.grpThongTinBN.Controls.Add(this.label18);
			this.grpThongTinBN.Controls.Add(this.txtGioitinh);
			this.grpThongTinBN.Controls.Add(this.label17);
			this.grpThongTinBN.Controls.Add(this.txtTuoi);
			this.grpThongTinBN.Controls.Add(this.label16);
			this.grpThongTinBN.Controls.Add(this.txtNamSinh);
			this.grpThongTinBN.Controls.Add(this.cmdLamSach);
			this.grpThongTinBN.Controls.Add(this.txtMabenhpham);
			this.grpThongTinBN.Controls.Add(this.label15);
			this.grpThongTinBN.Controls.Add(this.cmdSearch);
			this.grpThongTinBN.Controls.Add(this.txtSoBHYT);
			this.grpThongTinBN.Controls.Add(this.label3);
			this.grpThongTinBN.Controls.Add(this.txtPatient_Name);
			this.grpThongTinBN.Controls.Add(this.label23);
			this.grpThongTinBN.Controls.Add(this.txtMaluotkham);
			this.grpThongTinBN.Controls.Add(this.label24);
			this.grpThongTinBN.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpThongTinBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinBN.Location = new global::System.Drawing.Point(0, 0);
			this.grpThongTinBN.Name = "grpThongTinBN";
			this.grpThongTinBN.Size = new global::System.Drawing.Size(1008, 157);
			this.grpThongTinBN.TabIndex = 1;
			this.grpThongTinBN.Text = "Thông tin tìm kiếm";
			this.grpThongTinBN.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.VS2005;
			this.txtTrangthaiNoitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrangthaiNoitru.Location = new global::System.Drawing.Point(367, 105);
			this.txtTrangthaiNoitru.Name = "txtTrangthaiNoitru";
			this.txtTrangthaiNoitru.ReadOnly = true;
			this.txtTrangthaiNoitru.Size = new global::System.Drawing.Size(508, 21);
			this.txtTrangthaiNoitru.TabIndex = 477;
			this.txtTrangthaiNoitru.TabStop = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(315, 106);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(49, 21);
			this.label13.TabIndex = 476;
			this.label13.Text = "Nội trú:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTrangthaiNgoaitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrangthaiNgoaitru.Location = new global::System.Drawing.Point(106, 105);
			this.txtTrangthaiNgoaitru.Name = "txtTrangthaiNgoaitru";
			this.txtTrangthaiNgoaitru.ReadOnly = true;
			this.txtTrangthaiNgoaitru.Size = new global::System.Drawing.Size(204, 21);
			this.txtTrangthaiNgoaitru.TabIndex = 475;
			this.txtTrangthaiNgoaitru.TabStop = false;
			this.lblGiuong.AutoSize = true;
			this.lblGiuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblGiuong.ForeColor = global::System.Drawing.Color.Black;
			this.lblGiuong.Location = new global::System.Drawing.Point(549, 133);
			this.lblGiuong.Name = "lblGiuong";
			this.lblGiuong.Size = new global::System.Drawing.Size(53, 15);
			this.lblGiuong.TabIndex = 474;
			this.lblGiuong.Text = "Giường";
			this.lblBuong.AutoSize = true;
			this.lblBuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBuong.ForeColor = global::System.Drawing.Color.Black;
			this.lblBuong.Location = new global::System.Drawing.Point(313, 132);
			this.lblBuong.Name = "lblBuong";
			this.lblBuong.Size = new global::System.Drawing.Size(48, 15);
			this.lblBuong.TabIndex = 473;
			this.lblBuong.Text = "Buồng";
			this.lblKhoaDieutri.AutoSize = true;
			this.lblKhoaDieutri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoaDieutri.ForeColor = global::System.Drawing.Color.Black;
			this.lblKhoaDieutri.Location = new global::System.Drawing.Point(15, 133);
			this.lblKhoaDieutri.Name = "lblKhoaDieutri";
			this.lblKhoaDieutri.Size = new global::System.Drawing.Size(85, 15);
			this.lblKhoaDieutri.TabIndex = 472;
			this.lblKhoaDieutri.Text = "Khoa nội trú";
			this.txtGiuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiuong.Location = new global::System.Drawing.Point(608, 130);
			this.txtGiuong.Name = "txtGiuong";
			this.txtGiuong.ReadOnly = true;
			this.txtGiuong.Size = new global::System.Drawing.Size(267, 21);
			this.txtGiuong.TabIndex = 471;
			this.txtGiuong.TabStop = false;
			this.txtBuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBuong.Location = new global::System.Drawing.Point(367, 129);
			this.txtBuong.Name = "txtBuong";
			this.txtBuong.ReadOnly = true;
			this.txtBuong.Size = new global::System.Drawing.Size(148, 21);
			this.txtBuong.TabIndex = 470;
			this.txtBuong.TabStop = false;
			this.txtKhoaDieuTri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoaDieuTri.Location = new global::System.Drawing.Point(105, 130);
			this.txtKhoaDieuTri.Name = "txtKhoaDieuTri";
			this.txtKhoaDieuTri.ReadOnly = true;
			this.txtKhoaDieuTri.Size = new global::System.Drawing.Size(204, 21);
			this.txtKhoaDieuTri.TabIndex = 469;
			this.txtKhoaDieuTri.TabStop = false;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(12, 106);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(91, 21);
			this.label11.TabIndex = 468;
			this.label11.Text = "Ngoại trú:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDiaChi.Enabled = false;
			this.txtDiaChi.Location = new global::System.Drawing.Point(106, 78);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(409, 21);
			this.txtDiaChi.TabIndex = 30;
			this.txtDiaChi.TabStop = false;
			this.label1.Location = new global::System.Drawing.Point(6, 81);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(91, 18);
			this.label1.TabIndex = 29;
			this.label1.Text = "Địa chỉ";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.AutoSize = true;
			this.label18.Location = new global::System.Drawing.Point(760, 58);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(53, 15);
			this.label18.TabIndex = 28;
			this.label18.Text = "Giới tính";
			this.txtGioitinh.Enabled = false;
			this.txtGioitinh.Location = new global::System.Drawing.Point(819, 54);
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.ReadOnly = true;
			this.txtGioitinh.Size = new global::System.Drawing.Size(56, 21);
			this.txtGioitinh.TabIndex = 27;
			this.txtGioitinh.TabStop = false;
			this.label17.AutoSize = true;
			this.label17.Location = new global::System.Drawing.Point(665, 56);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(31, 15);
			this.label17.TabIndex = 26;
			this.label17.Text = "Tuổi";
			this.txtTuoi.Enabled = false;
			this.txtTuoi.Location = new global::System.Drawing.Point(702, 54);
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(52, 21);
			this.txtTuoi.TabIndex = 25;
			this.txtTuoi.TabStop = false;
			this.label16.Location = new global::System.Drawing.Point(525, 56);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(77, 18);
			this.label16.TabIndex = 24;
			this.label16.Text = "Năm sinh";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNamSinh.Enabled = false;
			this.txtNamSinh.Location = new global::System.Drawing.Point(608, 54);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(51, 21);
			this.txtNamSinh.TabIndex = 23;
			this.txtNamSinh.TabStop = false;
			this.cmdLamSach.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdLamSach.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLamSach.Image");
			this.cmdLamSach.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLamSach.Location = new global::System.Drawing.Point(881, 102);
			this.cmdLamSach.Name = "cmdLamSach";
			this.cmdLamSach.Size = new global::System.Drawing.Size(115, 45);
			this.cmdLamSach.TabIndex = 3;
			this.cmdLamSach.Text = "Làm sạch";
			this.txtMabenhpham.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.txtMabenhpham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMabenhpham.Location = new global::System.Drawing.Point(367, 27);
			this.txtMabenhpham.Name = "txtMabenhpham";
			this.txtMabenhpham.Size = new global::System.Drawing.Size(148, 21);
			this.txtMabenhpham.TabIndex = 1;
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(272, 31);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(89, 15);
			this.label15.TabIndex = 15;
			this.label15.Text = "Mã bệnh phẩm";
			this.toolTip1.SetToolTip(this.label15, "Nhấn F4 để nhập mã lượt khám. Sau khi nhập gõ Enter để tìm kiếm");
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSearch.Location = new global::System.Drawing.Point(881, 54);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(115, 45);
			this.cmdSearch.TabIndex = 2;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Tìm kiếm cận lâm sàng Xé nghiệm để nhập kết quả(Ctrl+F hoặc F3)");
			this.txtSoBHYT.Enabled = false;
			this.txtSoBHYT.Location = new global::System.Drawing.Point(608, 81);
			this.txtSoBHYT.Name = "txtSoBHYT";
			this.txtSoBHYT.ReadOnly = true;
			this.txtSoBHYT.Size = new global::System.Drawing.Size(267, 21);
			this.txtSoBHYT.TabIndex = 5;
			this.txtSoBHYT.TabStop = false;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(540, 84);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(62, 15);
			this.label3.TabIndex = 4;
			this.label3.Text = "Thẻ BHYT";
			this.txtPatient_Name.Enabled = false;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(106, 54);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(409, 21);
			this.txtPatient_Name.TabIndex = 3;
			this.txtPatient_Name.TabStop = false;
			this.label23.Location = new global::System.Drawing.Point(6, 57);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(91, 18);
			this.label23.TabIndex = 2;
			this.label23.Text = "Họ và tên";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaluotkham.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.txtMaluotkham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaluotkham.Location = new global::System.Drawing.Point(106, 27);
			this.txtMaluotkham.Name = "txtMaluotkham";
			this.txtMaluotkham.Size = new global::System.Drawing.Size(148, 21);
			this.txtMaluotkham.TabIndex = 0;
			this.label24.Location = new global::System.Drawing.Point(6, 30);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(91, 18);
			this.label24.TabIndex = 0;
			this.label24.Text = "Mã lượt khám";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label24, "Nhấn F2 để nhập mã lượt khám. Sau khi nhập gõ Enter để tìm kiếm");
			this.panel1.Controls.Add(this.chkSaveAndConfirm);
			this.panel1.Controls.Add(this.cmdConfirm);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 679);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 51);
			this.panel1.TabIndex = 2;
			this.chkSaveAndConfirm.AutoSize = true;
			this.chkSaveAndConfirm.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSaveAndConfirm.Location = new global::System.Drawing.Point(12, 19);
			this.chkSaveAndConfirm.Name = "chkSaveAndConfirm";
			this.chkSaveAndConfirm.Size = new global::System.Drawing.Size(296, 20);
			this.chkSaveAndConfirm.TabIndex = 20;
			this.chkSaveAndConfirm.Text = "Tự động xác nhận ngay sau khi nhập kết quả?";
			this.toolTip1.SetToolTip(this.chkSaveAndConfirm, "Tự động xác nhận ngay sau khi nhập kết quả");
			this.chkSaveAndConfirm.UseVisualStyleBackColor = true;
			this.cmdConfirm.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfirm.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfirm.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfirm.Image");
			this.cmdConfirm.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdConfirm.Location = new global::System.Drawing.Point(868, 9);
			this.cmdConfirm.Name = "cmdConfirm";
			this.cmdConfirm.Size = new global::System.Drawing.Size(128, 30);
			this.cmdConfirm.TabIndex = 5;
			this.cmdConfirm.Text = "Xác nhận";
			this.toolTip1.SetToolTip(this.cmdConfirm, "Xác nhận kết quả sau khi lưu thông tin(Ctrl+A)");
			this.panel2.Controls.Add(this.grdChidinh);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 157);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(379, 522);
			this.panel2.TabIndex = 3;
			this.grdChidinh.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChidinh_DesignTimeLayout.LayoutString");
			this.grdChidinh.DesignTimeLayout = gridEXLayout;
			this.grdChidinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChidinh.DynamicFiltering = true;
			this.grdChidinh.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdChidinh.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChidinh.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdChidinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChidinh.GroupByBoxVisible = false;
			this.grdChidinh.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdChidinh.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdChidinh.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdChidinh.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChidinh.Location = new global::System.Drawing.Point(0, 0);
			this.grdChidinh.Name = "grdChidinh";
			this.grdChidinh.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChidinh.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdChidinh.Size = new global::System.Drawing.Size(379, 522);
			this.grdChidinh.TabIndex = 254;
			this.grdChidinh.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChidinh.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdChidinh.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChidinh.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdChidinh.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChidinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel3.Controls.Add(this.grdKetqua);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(379, 157);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(629, 522);
			this.panel3.TabIndex = 4;
			this.grdKetqua.AlternatingColors = true;
			this.grdKetqua.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdKetqua_DesignTimeLayout.LayoutString");
			this.grdKetqua.DesignTimeLayout = gridEXLayout2;
			this.grdKetqua.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKetqua.DynamicFiltering = true;
			this.grdKetqua.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKetqua.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKetqua.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdKetqua.GroupByBoxVisible = false;
			this.grdKetqua.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdKetqua.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdKetqua.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdKetqua.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKetqua.Location = new global::System.Drawing.Point(0, 0);
			this.grdKetqua.Name = "grdKetqua";
			this.grdKetqua.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetqua.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdKetqua.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdKetqua.Size = new global::System.Drawing.Size(629, 522);
			this.grdKetqua.TabIndex = 255;
			this.grdKetqua.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetqua.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdKetqua.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKetqua.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdKetqua.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKetqua.UseGroupRowSelector = true;
			this.grdKetqua.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp:";
			this.ctxDelCLS.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuCancelResult,
				this.toolStripMenuItem1
			});
			this.ctxDelCLS.Name = "ctxDelCLS";
			this.ctxDelCLS.Size = new global::System.Drawing.Size(222, 32);
			this.mnuCancelResult.CheckOnClick = true;
			this.mnuCancelResult.Name = "mnuCancelResult";
			this.mnuCancelResult.Size = new global::System.Drawing.Size(221, 22);
			this.mnuCancelResult.Tag = "0";
			this.mnuCancelResult.Text = "Hủy kết quả CLS đang chọn";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(218, 6);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.AutoScroll = true;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.grpThongTinBN);
			base.KeyPreview = true;
			base.Name = "frm_nhapketquaXN";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nhập kết quả xét nghiệm";
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).EndInit();
			this.grpThongTinBN.ResumeLayout(false);
			this.grpThongTinBN.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChidinh).EndInit();
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKetqua).EndInit();
			this.ctxDelCLS.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000D86 RID: 3462
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000D87 RID: 3463
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinBN;

		// Token: 0x04000D88 RID: 3464
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04000D89 RID: 3465
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGioitinh;

		// Token: 0x04000D8A RID: 3466
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04000D8B RID: 3467
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuoi;

		// Token: 0x04000D8C RID: 3468
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04000D8D RID: 3469
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNamSinh;

		// Token: 0x04000D8E RID: 3470
		internal global::Janus.Windows.EditControls.UIButton cmdLamSach;

		// Token: 0x04000D8F RID: 3471
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMabenhpham;

		// Token: 0x04000D90 RID: 3472
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04000D91 RID: 3473
		internal global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04000D92 RID: 3474
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBHYT;

		// Token: 0x04000D93 RID: 3475
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000D94 RID: 3476
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04000D95 RID: 3477
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04000D96 RID: 3478
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMaluotkham;

		// Token: 0x04000D97 RID: 3479
		private global::System.Windows.Forms.Label label24;

		// Token: 0x04000D98 RID: 3480
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000D99 RID: 3481
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000D9A RID: 3482
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04000D9B RID: 3483
		private global::Janus.Windows.GridEX.GridEX grdChidinh;

		// Token: 0x04000D9C RID: 3484
		private global::Janus.Windows.GridEX.GridEX grdKetqua;

		// Token: 0x04000D9D RID: 3485
		private global::System.Windows.Forms.CheckBox chkSaveAndConfirm;

		// Token: 0x04000D9E RID: 3486
		private global::Janus.Windows.EditControls.UIButton cmdConfirm;

		// Token: 0x04000D9F RID: 3487
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04000DA0 RID: 3488
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000DA1 RID: 3489
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTrangthaiNoitru;

		// Token: 0x04000DA2 RID: 3490
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000DA3 RID: 3491
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTrangthaiNgoaitru;

		// Token: 0x04000DA4 RID: 3492
		private global::System.Windows.Forms.Label lblGiuong;

		// Token: 0x04000DA5 RID: 3493
		private global::System.Windows.Forms.Label lblBuong;

		// Token: 0x04000DA6 RID: 3494
		private global::System.Windows.Forms.Label lblKhoaDieutri;

		// Token: 0x04000DA7 RID: 3495
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGiuong;

		// Token: 0x04000DA8 RID: 3496
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBuong;

		// Token: 0x04000DA9 RID: 3497
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKhoaDieuTri;

		// Token: 0x04000DAA RID: 3498
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000DAB RID: 3499
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000DAC RID: 3500
		private global::System.Windows.Forms.ContextMenuStrip ctxDelCLS;

		// Token: 0x04000DAD RID: 3501
		private global::System.Windows.Forms.ToolStripMenuItem mnuCancelResult;

		// Token: 0x04000DAE RID: 3502
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
	}
}
