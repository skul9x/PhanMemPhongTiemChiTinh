namespace VNS.QMS
{
	// Token: 0x02000008 RID: 8
	public partial class frm_SoKham : global::System.Windows.Forms.Form
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00005A68 File Offset: 0x00003C68
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005AA0 File Offset: 0x00003CA0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.QMS.frm_SoKham));
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdKhamUuTien = new global::System.Windows.Forms.Button();
			this.cmdGetSoKham = new global::System.Windows.Forms.Button();
			this.cmdKhamYC = new global::System.Windows.Forms.Button();
			this.cmdConfig = new global::System.Windows.Forms.Button();
			this.cmdgetBHYT = new global::System.Windows.Forms.Button();
			this.cmdSotiemchung = new global::System.Windows.Forms.Button();
			this.cmdSotiemchung_uutien = new global::System.Windows.Forms.Button();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.tabControl2 = new global::System.Windows.Forms.TabControl();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.pnlSoDVthuong = new global::System.Windows.Forms.Panel();
			this.txtSoKham = new global::System.Windows.Forms.TextBox();
			this.ctxOptions = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuReprint = new global::System.Windows.Forms.ToolStripMenuItem();
			this.chkLaythemsothuong = new global::System.Windows.Forms.CheckBox();
			this.nmrLaythemsothuong = new global::System.Windows.Forms.NumericUpDown();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lblHelpsothuong = new global::System.Windows.Forms.Label();
			this.pnlUutien = new global::System.Windows.Forms.Panel();
			this.txtSoKhamUuTien = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.nmrLaythemsoUutien = new global::System.Windows.Forms.NumericUpDown();
			this.lblHelpUutien = new global::System.Windows.Forms.Label();
			this.chkLaythemsouutien = new global::System.Windows.Forms.CheckBox();
			this.pnlSokhac = new global::System.Windows.Forms.Panel();
			this.txtsokhac = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.nmrLaythemsokhac = new global::System.Windows.Forms.NumericUpDown();
			this.lblHelpsokhac = new global::System.Windows.Forms.Label();
			this.chkLaythemsokhac = new global::System.Windows.Forms.CheckBox();
			this.pnlSokhacUutien = new global::System.Windows.Forms.Panel();
			this.chkLaythemsokhacUutien = new global::System.Windows.Forms.CheckBox();
			this.txtsokhacUutien = new global::System.Windows.Forms.TextBox();
			this.nmrLaythemsokhacUutien = new global::System.Windows.Forms.NumericUpDown();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lblHelpsokhac_uutien = new global::System.Windows.Forms.Label();
			this.pnlBHYT = new global::System.Windows.Forms.Panel();
			this.chkLaythemsoBhyt = new global::System.Windows.Forms.CheckBox();
			this.txtSoKhamBHYT = new global::System.Windows.Forms.TextBox();
			this.nmrLaythemsoBHYT = new global::System.Windows.Forms.NumericUpDown();
			this.label7 = new global::System.Windows.Forms.Label();
			this.lblHelpBhyt = new global::System.Windows.Forms.Label();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.txtSoKhamYeuCau = new global::System.Windows.Forms.TextBox();
			this.chkLaythemsoYC = new global::System.Windows.Forms.CheckBox();
			this.nmrLaythemsoYC = new global::System.Windows.Forms.NumericUpDown();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblHelpsoYC = new global::System.Windows.Forms.Label();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.tabControl2.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			this.pnlSoDVthuong.SuspendLayout();
			this.ctxOptions.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsothuong).BeginInit();
			this.pnlUutien.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsoUutien).BeginInit();
			this.pnlSokhac.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsokhac).BeginInit();
			this.pnlSokhacUutien.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsokhacUutien).BeginInit();
			this.pnlBHYT.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsoBHYT).BeginInit();
			this.tabPage3.SuspendLayout();
			this.panel4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsoYC).BeginInit();
			base.SuspendLayout();
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdKhamUuTien.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.cmdKhamUuTien.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKhamUuTien.Location = new global::System.Drawing.Point(0, 207);
			this.cmdKhamUuTien.Name = "cmdKhamUuTien";
			this.cmdKhamUuTien.Size = new global::System.Drawing.Size(462, 86);
			this.cmdKhamUuTien.TabIndex = 28;
			this.cmdKhamUuTien.Tag = "Lấy số KCB ưu tiên";
			this.cmdKhamUuTien.Text = "Lấy số KCB ưu tiên";
			this.toolTip1.SetToolTip(this.cmdKhamUuTien, "Có thể nhấn phím tắt  F2 để thực hiện");
			this.cmdKhamUuTien.UseVisualStyleBackColor = true;
			this.cmdGetSoKham.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.cmdGetSoKham.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGetSoKham.Location = new global::System.Drawing.Point(0, 207);
			this.cmdGetSoKham.Name = "cmdGetSoKham";
			this.cmdGetSoKham.Size = new global::System.Drawing.Size(462, 86);
			this.cmdGetSoKham.TabIndex = 27;
			this.cmdGetSoKham.Tag = "Lấy số thường";
			this.cmdGetSoKham.Text = "Lấy số thường";
			this.toolTip1.SetToolTip(this.cmdGetSoKham, "Có thể nhấn phím tắt  F1 để thực hiện");
			this.cmdGetSoKham.UseVisualStyleBackColor = true;
			this.cmdKhamYC.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdKhamYC.Location = new global::System.Drawing.Point(310, 405);
			this.cmdKhamYC.Name = "cmdKhamYC";
			this.cmdKhamYC.Size = new global::System.Drawing.Size(429, 117);
			this.cmdKhamYC.TabIndex = 26;
			this.cmdKhamYC.Tag = "Lấy số KCB YC";
			this.cmdKhamYC.Text = "Lấy số KCB YC";
			this.toolTip1.SetToolTip(this.cmdKhamYC, "Có thể nhấn phím tắt  F2 để thực hiện");
			this.cmdKhamYC.UseVisualStyleBackColor = true;
			this.cmdConfig.BackgroundImage = (global::System.Drawing.Image)resources.GetObject("cmdConfig.BackgroundImage");
			this.cmdConfig.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.cmdConfig.Location = new global::System.Drawing.Point(962, 4);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(33, 32);
			this.cmdConfig.TabIndex = 45;
			this.toolTip1.SetToolTip(this.cmdConfig, "Nhấn vào đây để cấu hình một số thông tin");
			this.cmdConfig.UseVisualStyleBackColor = true;
			this.cmdgetBHYT.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.cmdgetBHYT.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdgetBHYT.Location = new global::System.Drawing.Point(0, 207);
			this.cmdgetBHYT.Name = "cmdgetBHYT";
			this.cmdgetBHYT.Size = new global::System.Drawing.Size(462, 86);
			this.cmdgetBHYT.TabIndex = 46;
			this.cmdgetBHYT.Tag = "Lấy số BHYT";
			this.cmdgetBHYT.Text = "Lấy số BHYT";
			this.toolTip1.SetToolTip(this.cmdgetBHYT, "Có thể nhấn phím tắt  F1 để thực hiện");
			this.cmdgetBHYT.UseVisualStyleBackColor = true;
			this.cmdSotiemchung.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.cmdSotiemchung.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSotiemchung.Location = new global::System.Drawing.Point(0, 207);
			this.cmdSotiemchung.Name = "cmdSotiemchung";
			this.cmdSotiemchung.Size = new global::System.Drawing.Size(462, 86);
			this.cmdSotiemchung.TabIndex = 56;
			this.cmdSotiemchung.Tag = "Lấy số tiêm chủng";
			this.cmdSotiemchung.Text = "Lấy số tiêm chủng";
			this.toolTip1.SetToolTip(this.cmdSotiemchung, "Có thể nhấn phím tắt  F3 để thực hiện");
			this.cmdSotiemchung.UseVisualStyleBackColor = true;
			this.cmdSotiemchung_uutien.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.cmdSotiemchung_uutien.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSotiemchung_uutien.Location = new global::System.Drawing.Point(0, 209);
			this.cmdSotiemchung_uutien.Name = "cmdSotiemchung_uutien";
			this.cmdSotiemchung_uutien.Size = new global::System.Drawing.Size(462, 84);
			this.cmdSotiemchung_uutien.TabIndex = 46;
			this.cmdSotiemchung_uutien.Tag = "Lấy số Ưu tiên Tiêm chủng";
			this.cmdSotiemchung_uutien.Text = "Lấy số Ưu tiên Tiêm chủng";
			this.toolTip1.SetToolTip(this.cmdSotiemchung_uutien, "Có thể nhấn phím tắt  F4 để thực hiện");
			this.cmdSotiemchung_uutien.UseVisualStyleBackColor = true;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1008, 730);
			this.tabControl1.TabIndex = 278;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.tabControl2);
			this.tabPage1.Controls.Add(this.cmdConfig);
			this.tabPage1.Controls.Add(this.lblMessage);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1000, 701);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Lấy số tiếp đón";
			this.tabControl2.Controls.Add(this.tabPage2);
			this.tabControl2.Controls.Add(this.tabPage3);
			this.tabControl2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl2.Location = new global::System.Drawing.Point(3, 38);
			this.tabControl2.Name = "tabControl2";
			this.tabControl2.SelectedIndex = 0;
			this.tabControl2.Size = new global::System.Drawing.Size(994, 660);
			this.tabControl2.TabIndex = 47;
			this.tabPage2.Controls.Add(this.panel3);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(986, 631);
			this.tabPage2.TabIndex = 0;
			this.tabPage2.Text = "Số khám bệnh khoa KCB thường";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.panel3.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel3.Controls.Add(this.flowLayoutPanel1);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(3, 3);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(980, 625);
			this.panel3.TabIndex = 0;
			this.flowLayoutPanel1.Controls.Add(this.pnlSoDVthuong);
			this.flowLayoutPanel1.Controls.Add(this.pnlUutien);
			this.flowLayoutPanel1.Controls.Add(this.pnlSokhac);
			this.flowLayoutPanel1.Controls.Add(this.pnlSokhacUutien);
			this.flowLayoutPanel1.Controls.Add(this.pnlBHYT);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(980, 625);
			this.flowLayoutPanel1.TabIndex = 65;
			this.pnlSoDVthuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlSoDVthuong.Controls.Add(this.txtSoKham);
			this.pnlSoDVthuong.Controls.Add(this.cmdGetSoKham);
			this.pnlSoDVthuong.Controls.Add(this.chkLaythemsothuong);
			this.pnlSoDVthuong.Controls.Add(this.nmrLaythemsothuong);
			this.pnlSoDVthuong.Controls.Add(this.label1);
			this.pnlSoDVthuong.Controls.Add(this.lblHelpsothuong);
			this.pnlSoDVthuong.Location = new global::System.Drawing.Point(3, 3);
			this.pnlSoDVthuong.Name = "pnlSoDVthuong";
			this.pnlSoDVthuong.Size = new global::System.Drawing.Size(464, 295);
			this.pnlSoDVthuong.TabIndex = 62;
			this.txtSoKham.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSoKham.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.txtSoKham.ContextMenuStrip = this.ctxOptions;
			this.txtSoKham.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.txtSoKham.Font = new global::System.Drawing.Font("Arial", 70f, global::System.Drawing.FontStyle.Bold);
			this.txtSoKham.Location = new global::System.Drawing.Point(0, 0);
			this.txtSoKham.Name = "txtSoKham";
			this.txtSoKham.Size = new global::System.Drawing.Size(462, 108);
			this.txtSoKham.TabIndex = 52;
			this.txtSoKham.TabStop = false;
			this.txtSoKham.Text = "999";
			this.txtSoKham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.ctxOptions.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuReprint
			});
			this.ctxOptions.Name = "ctxOptions";
			this.ctxOptions.Size = new global::System.Drawing.Size(144, 26);
			this.mnuReprint.CheckOnClick = true;
			this.mnuReprint.Name = "mnuReprint";
			this.mnuReprint.Size = new global::System.Drawing.Size(143, 22);
			this.mnuReprint.Text = "In lại số QMS";
			this.chkLaythemsothuong.AutoSize = true;
			this.chkLaythemsothuong.BackColor = global::System.Drawing.Color.Transparent;
			this.chkLaythemsothuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaythemsothuong.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaythemsothuong.Location = new global::System.Drawing.Point(5, 124);
			this.chkLaythemsothuong.Name = "chkLaythemsothuong";
			this.chkLaythemsothuong.Size = new global::System.Drawing.Size(86, 20);
			this.chkLaythemsothuong.TabIndex = 32;
			this.chkLaythemsothuong.Text = "Lấy thêm";
			this.chkLaythemsothuong.UseVisualStyleBackColor = false;
			this.nmrLaythemsothuong.Enabled = false;
			this.nmrLaythemsothuong.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.nmrLaythemsothuong.Location = new global::System.Drawing.Point(94, 123);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.nmrLaythemsothuong;
			int[] array = new int[4];
			array[0] = 1;
			numericUpDown.Minimum = new decimal(array);
			this.nmrLaythemsothuong.Name = "nmrLaythemsothuong";
			this.nmrLaythemsothuong.Size = new global::System.Drawing.Size(94, 22);
			this.nmrLaythemsothuong.TabIndex = 33;
			this.nmrLaythemsothuong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nmrLaythemsothuong;
			array = new int[4];
			array[0] = 1;
			numericUpDown2.Value = new decimal(array);
			this.label1.AutoSize = true;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.label1.Location = new global::System.Drawing.Point(194, 126);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 16);
			this.label1.TabIndex = 38;
			this.label1.Text = "(số nữa)";
			this.lblHelpsothuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblHelpsothuong.BackColor = global::System.Drawing.Color.Transparent;
			this.lblHelpsothuong.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Italic | global::System.Drawing.FontStyle.Underline);
			this.lblHelpsothuong.ForeColor = global::System.Drawing.Color.Navy;
			this.lblHelpsothuong.Location = new global::System.Drawing.Point(2, 159);
			this.lblHelpsothuong.Name = "lblHelpsothuong";
			this.lblHelpsothuong.Size = new global::System.Drawing.Size(447, 49);
			this.lblHelpsothuong.TabIndex = 41;
			this.lblHelpsothuong.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số 0 đến số 100";
			this.lblHelpsothuong.Visible = false;
			this.pnlUutien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlUutien.Controls.Add(this.txtSoKhamUuTien);
			this.pnlUutien.Controls.Add(this.label3);
			this.pnlUutien.Controls.Add(this.nmrLaythemsoUutien);
			this.pnlUutien.Controls.Add(this.lblHelpUutien);
			this.pnlUutien.Controls.Add(this.cmdKhamUuTien);
			this.pnlUutien.Controls.Add(this.chkLaythemsouutien);
			this.pnlUutien.Location = new global::System.Drawing.Point(473, 3);
			this.pnlUutien.Name = "pnlUutien";
			this.pnlUutien.Size = new global::System.Drawing.Size(464, 295);
			this.pnlUutien.TabIndex = 63;
			this.txtSoKhamUuTien.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSoKhamUuTien.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.txtSoKhamUuTien.ContextMenuStrip = this.ctxOptions;
			this.txtSoKhamUuTien.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.txtSoKhamUuTien.Font = new global::System.Drawing.Font("Arial", 70f, global::System.Drawing.FontStyle.Bold);
			this.txtSoKhamUuTien.Location = new global::System.Drawing.Point(0, 0);
			this.txtSoKhamUuTien.Name = "txtSoKhamUuTien";
			this.txtSoKhamUuTien.Size = new global::System.Drawing.Size(462, 108);
			this.txtSoKhamUuTien.TabIndex = 54;
			this.txtSoKhamUuTien.TabStop = false;
			this.txtSoKhamUuTien.Text = "999";
			this.txtSoKhamUuTien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label3.AutoSize = true;
			this.label3.BackColor = global::System.Drawing.Color.Transparent;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.label3.Location = new global::System.Drawing.Point(200, 124);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(59, 16);
			this.label3.TabIndex = 40;
			this.label3.Text = "(số nữa)";
			this.nmrLaythemsoUutien.Enabled = false;
			this.nmrLaythemsoUutien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.nmrLaythemsoUutien.Location = new global::System.Drawing.Point(100, 120);
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.nmrLaythemsoUutien;
			array = new int[4];
			array[0] = 1;
			numericUpDown3.Minimum = new decimal(array);
			this.nmrLaythemsoUutien.Name = "nmrLaythemsoUutien";
			this.nmrLaythemsoUutien.Size = new global::System.Drawing.Size(94, 22);
			this.nmrLaythemsoUutien.TabIndex = 37;
			this.nmrLaythemsoUutien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.nmrLaythemsoUutien;
			array = new int[4];
			array[0] = 1;
			numericUpDown4.Value = new decimal(array);
			this.lblHelpUutien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblHelpUutien.BackColor = global::System.Drawing.Color.Transparent;
			this.lblHelpUutien.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Italic | global::System.Drawing.FontStyle.Underline);
			this.lblHelpUutien.ForeColor = global::System.Drawing.Color.Navy;
			this.lblHelpUutien.Location = new global::System.Drawing.Point(5, 156);
			this.lblHelpUutien.Name = "lblHelpUutien";
			this.lblHelpUutien.Size = new global::System.Drawing.Size(447, 45);
			this.lblHelpUutien.TabIndex = 43;
			this.lblHelpUutien.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số 0 đến số 100";
			this.lblHelpUutien.Visible = false;
			this.chkLaythemsouutien.AutoSize = true;
			this.chkLaythemsouutien.BackColor = global::System.Drawing.Color.Transparent;
			this.chkLaythemsouutien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaythemsouutien.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaythemsouutien.Location = new global::System.Drawing.Point(8, 122);
			this.chkLaythemsouutien.Name = "chkLaythemsouutien";
			this.chkLaythemsouutien.Size = new global::System.Drawing.Size(86, 20);
			this.chkLaythemsouutien.TabIndex = 36;
			this.chkLaythemsouutien.Text = "Lấy thêm";
			this.chkLaythemsouutien.UseVisualStyleBackColor = false;
			this.pnlSokhac.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlSokhac.Controls.Add(this.txtsokhac);
			this.pnlSokhac.Controls.Add(this.label6);
			this.pnlSokhac.Controls.Add(this.nmrLaythemsokhac);
			this.pnlSokhac.Controls.Add(this.lblHelpsokhac);
			this.pnlSokhac.Controls.Add(this.chkLaythemsokhac);
			this.pnlSokhac.Controls.Add(this.cmdSotiemchung);
			this.pnlSokhac.Location = new global::System.Drawing.Point(3, 304);
			this.pnlSokhac.Name = "pnlSokhac";
			this.pnlSokhac.Size = new global::System.Drawing.Size(464, 295);
			this.pnlSokhac.TabIndex = 64;
			this.txtsokhac.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtsokhac.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.txtsokhac.ContextMenuStrip = this.ctxOptions;
			this.txtsokhac.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.txtsokhac.Font = new global::System.Drawing.Font("Arial", 70f, global::System.Drawing.FontStyle.Bold);
			this.txtsokhac.Location = new global::System.Drawing.Point(0, 0);
			this.txtsokhac.Name = "txtsokhac";
			this.txtsokhac.Size = new global::System.Drawing.Size(462, 108);
			this.txtsokhac.TabIndex = 61;
			this.txtsokhac.TabStop = false;
			this.txtsokhac.Text = "999";
			this.txtsokhac.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label6.AutoSize = true;
			this.label6.BackColor = global::System.Drawing.Color.Transparent;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.label6.Location = new global::System.Drawing.Point(197, 125);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(59, 16);
			this.label6.TabIndex = 59;
			this.label6.Text = "(số nữa)";
			this.nmrLaythemsokhac.Enabled = false;
			this.nmrLaythemsokhac.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.nmrLaythemsokhac.Location = new global::System.Drawing.Point(97, 122);
			global::System.Windows.Forms.NumericUpDown numericUpDown5 = this.nmrLaythemsokhac;
			array = new int[4];
			array[0] = 1;
			numericUpDown5.Minimum = new decimal(array);
			this.nmrLaythemsokhac.Name = "nmrLaythemsokhac";
			this.nmrLaythemsokhac.Size = new global::System.Drawing.Size(94, 22);
			this.nmrLaythemsokhac.TabIndex = 58;
			this.nmrLaythemsokhac.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			global::System.Windows.Forms.NumericUpDown numericUpDown6 = this.nmrLaythemsokhac;
			array = new int[4];
			array[0] = 1;
			numericUpDown6.Value = new decimal(array);
			this.lblHelpsokhac.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblHelpsokhac.BackColor = global::System.Drawing.Color.Transparent;
			this.lblHelpsokhac.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Italic | global::System.Drawing.FontStyle.Underline);
			this.lblHelpsokhac.ForeColor = global::System.Drawing.Color.Navy;
			this.lblHelpsokhac.Location = new global::System.Drawing.Point(2, 156);
			this.lblHelpsokhac.Name = "lblHelpsokhac";
			this.lblHelpsokhac.Size = new global::System.Drawing.Size(447, 45);
			this.lblHelpsokhac.TabIndex = 60;
			this.lblHelpsokhac.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số 0 đến số 100";
			this.lblHelpsokhac.Visible = false;
			this.chkLaythemsokhac.AutoSize = true;
			this.chkLaythemsokhac.BackColor = global::System.Drawing.Color.Transparent;
			this.chkLaythemsokhac.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaythemsokhac.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaythemsokhac.Location = new global::System.Drawing.Point(5, 124);
			this.chkLaythemsokhac.Name = "chkLaythemsokhac";
			this.chkLaythemsokhac.Size = new global::System.Drawing.Size(86, 20);
			this.chkLaythemsokhac.TabIndex = 57;
			this.chkLaythemsokhac.Text = "Lấy thêm";
			this.chkLaythemsokhac.UseVisualStyleBackColor = false;
			this.pnlSokhacUutien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlSokhacUutien.Controls.Add(this.chkLaythemsokhacUutien);
			this.pnlSokhacUutien.Controls.Add(this.cmdSotiemchung_uutien);
			this.pnlSokhacUutien.Controls.Add(this.txtsokhacUutien);
			this.pnlSokhacUutien.Controls.Add(this.nmrLaythemsokhacUutien);
			this.pnlSokhacUutien.Controls.Add(this.label4);
			this.pnlSokhacUutien.Controls.Add(this.lblHelpsokhac_uutien);
			this.pnlSokhacUutien.Location = new global::System.Drawing.Point(473, 304);
			this.pnlSokhacUutien.Name = "pnlSokhacUutien";
			this.pnlSokhacUutien.Size = new global::System.Drawing.Size(464, 295);
			this.pnlSokhacUutien.TabIndex = 65;
			this.chkLaythemsokhacUutien.AutoSize = true;
			this.chkLaythemsokhacUutien.BackColor = global::System.Drawing.Color.Transparent;
			this.chkLaythemsokhacUutien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaythemsokhacUutien.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaythemsokhacUutien.Location = new global::System.Drawing.Point(8, 122);
			this.chkLaythemsokhacUutien.Name = "chkLaythemsokhacUutien";
			this.chkLaythemsokhacUutien.Size = new global::System.Drawing.Size(168, 20);
			this.chkLaythemsokhacUutien.TabIndex = 48;
			this.chkLaythemsokhacUutien.Text = "Số tiêm chủng ưu tiên";
			this.chkLaythemsokhacUutien.UseVisualStyleBackColor = false;
			this.txtsokhacUutien.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtsokhacUutien.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.txtsokhacUutien.ContextMenuStrip = this.ctxOptions;
			this.txtsokhacUutien.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.txtsokhacUutien.Font = new global::System.Drawing.Font("Arial", 70f, global::System.Drawing.FontStyle.Bold);
			this.txtsokhacUutien.Location = new global::System.Drawing.Point(0, 0);
			this.txtsokhacUutien.Name = "txtsokhacUutien";
			this.txtsokhacUutien.Size = new global::System.Drawing.Size(462, 108);
			this.txtsokhacUutien.TabIndex = 53;
			this.txtsokhacUutien.TabStop = false;
			this.txtsokhacUutien.Text = "999";
			this.txtsokhacUutien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.nmrLaythemsokhacUutien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.nmrLaythemsokhacUutien.Enabled = false;
			this.nmrLaythemsokhacUutien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.nmrLaythemsokhacUutien.Location = new global::System.Drawing.Point(182, 119);
			global::System.Windows.Forms.NumericUpDown numericUpDown7 = this.nmrLaythemsokhacUutien;
			array = new int[4];
			array[0] = 1;
			numericUpDown7.Minimum = new decimal(array);
			this.nmrLaythemsokhacUutien.Name = "nmrLaythemsokhacUutien";
			this.nmrLaythemsokhacUutien.Size = new global::System.Drawing.Size(94, 22);
			this.nmrLaythemsokhacUutien.TabIndex = 49;
			this.nmrLaythemsokhacUutien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			global::System.Windows.Forms.NumericUpDown numericUpDown8 = this.nmrLaythemsokhacUutien;
			array = new int[4];
			array[0] = 1;
			numericUpDown8.Value = new decimal(array);
			this.label4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label4.AutoSize = true;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.label4.Location = new global::System.Drawing.Point(282, 122);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(59, 16);
			this.label4.TabIndex = 50;
			this.label4.Text = "(số nữa)";
			this.lblHelpsokhac_uutien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblHelpsokhac_uutien.BackColor = global::System.Drawing.Color.Transparent;
			this.lblHelpsokhac_uutien.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Italic | global::System.Drawing.FontStyle.Underline);
			this.lblHelpsokhac_uutien.ForeColor = global::System.Drawing.Color.Navy;
			this.lblHelpsokhac_uutien.Location = new global::System.Drawing.Point(11, 157);
			this.lblHelpsokhac_uutien.Name = "lblHelpsokhac_uutien";
			this.lblHelpsokhac_uutien.Size = new global::System.Drawing.Size(447, 49);
			this.lblHelpsokhac_uutien.TabIndex = 51;
			this.lblHelpsokhac_uutien.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số 0 đến số 100";
			this.lblHelpsokhac_uutien.Visible = false;
			this.pnlBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlBHYT.Controls.Add(this.chkLaythemsoBhyt);
			this.pnlBHYT.Controls.Add(this.cmdgetBHYT);
			this.pnlBHYT.Controls.Add(this.txtSoKhamBHYT);
			this.pnlBHYT.Controls.Add(this.nmrLaythemsoBHYT);
			this.pnlBHYT.Controls.Add(this.label7);
			this.pnlBHYT.Controls.Add(this.lblHelpBhyt);
			this.pnlBHYT.Location = new global::System.Drawing.Point(3, 605);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new global::System.Drawing.Size(464, 295);
			this.pnlBHYT.TabIndex = 55;
			this.chkLaythemsoBhyt.AutoSize = true;
			this.chkLaythemsoBhyt.BackColor = global::System.Drawing.Color.Transparent;
			this.chkLaythemsoBhyt.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaythemsoBhyt.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaythemsoBhyt.Location = new global::System.Drawing.Point(8, 122);
			this.chkLaythemsoBhyt.Name = "chkLaythemsoBhyt";
			this.chkLaythemsoBhyt.Size = new global::System.Drawing.Size(86, 20);
			this.chkLaythemsoBhyt.TabIndex = 48;
			this.chkLaythemsoBhyt.Text = "Lấy thêm";
			this.chkLaythemsoBhyt.UseVisualStyleBackColor = false;
			this.txtSoKhamBHYT.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSoKhamBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.txtSoKhamBHYT.ContextMenuStrip = this.ctxOptions;
			this.txtSoKhamBHYT.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.txtSoKhamBHYT.Font = new global::System.Drawing.Font("Arial", 70f, global::System.Drawing.FontStyle.Bold);
			this.txtSoKhamBHYT.Location = new global::System.Drawing.Point(0, 0);
			this.txtSoKhamBHYT.Name = "txtSoKhamBHYT";
			this.txtSoKhamBHYT.Size = new global::System.Drawing.Size(462, 108);
			this.txtSoKhamBHYT.TabIndex = 53;
			this.txtSoKhamBHYT.TabStop = false;
			this.txtSoKhamBHYT.Text = "999";
			this.txtSoKhamBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.nmrLaythemsoBHYT.Enabled = false;
			this.nmrLaythemsoBHYT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.nmrLaythemsoBHYT.Location = new global::System.Drawing.Point(97, 121);
			global::System.Windows.Forms.NumericUpDown numericUpDown9 = this.nmrLaythemsoBHYT;
			array = new int[4];
			array[0] = 1;
			numericUpDown9.Minimum = new decimal(array);
			this.nmrLaythemsoBHYT.Name = "nmrLaythemsoBHYT";
			this.nmrLaythemsoBHYT.Size = new global::System.Drawing.Size(94, 22);
			this.nmrLaythemsoBHYT.TabIndex = 49;
			this.nmrLaythemsoBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			global::System.Windows.Forms.NumericUpDown numericUpDown10 = this.nmrLaythemsoBHYT;
			array = new int[4];
			array[0] = 1;
			numericUpDown10.Value = new decimal(array);
			this.label7.AutoSize = true;
			this.label7.BackColor = global::System.Drawing.Color.Transparent;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.label7.Location = new global::System.Drawing.Point(192, 266);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(59, 16);
			this.label7.TabIndex = 50;
			this.label7.Text = "(số nữa)";
			this.lblHelpBhyt.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblHelpBhyt.BackColor = global::System.Drawing.Color.Transparent;
			this.lblHelpBhyt.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Italic | global::System.Drawing.FontStyle.Underline);
			this.lblHelpBhyt.ForeColor = global::System.Drawing.Color.Navy;
			this.lblHelpBhyt.Location = new global::System.Drawing.Point(11, 157);
			this.lblHelpBhyt.Name = "lblHelpBhyt";
			this.lblHelpBhyt.Size = new global::System.Drawing.Size(447, 49);
			this.lblHelpBhyt.TabIndex = 51;
			this.lblHelpBhyt.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số 0 đến số 100";
			this.lblHelpBhyt.Visible = false;
			this.tabPage3.Controls.Add(this.panel4);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(986, 634);
			this.tabPage3.TabIndex = 1;
			this.tabPage3.Text = "Số khám khoa Yêu cầu";
			this.tabPage3.UseVisualStyleBackColor = true;
			this.panel4.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel4.Controls.Add(this.txtSoKhamYeuCau);
			this.panel4.Controls.Add(this.chkLaythemsoYC);
			this.panel4.Controls.Add(this.cmdKhamYC);
			this.panel4.Controls.Add(this.nmrLaythemsoYC);
			this.panel4.Controls.Add(this.label2);
			this.panel4.Controls.Add(this.lblHelpsoYC);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(3, 3);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(980, 628);
			this.panel4.TabIndex = 0;
			this.txtSoKhamYeuCau.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtSoKhamYeuCau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoKhamYeuCau.Font = new global::System.Drawing.Font("Arial", 100f, global::System.Drawing.FontStyle.Bold);
			this.txtSoKhamYeuCau.Location = new global::System.Drawing.Point(310, 95);
			this.txtSoKhamYeuCau.Name = "txtSoKhamYeuCau";
			this.txtSoKhamYeuCau.Size = new global::System.Drawing.Size(429, 161);
			this.txtSoKhamYeuCau.TabIndex = 55;
			this.txtSoKhamYeuCau.TabStop = false;
			this.txtSoKhamYeuCau.Text = "999";
			this.txtSoKhamYeuCau.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.chkLaythemsoYC.AutoSize = true;
			this.chkLaythemsoYC.BackColor = global::System.Drawing.Color.Transparent;
			this.chkLaythemsoYC.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaythemsoYC.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaythemsoYC.Location = new global::System.Drawing.Point(312, 292);
			this.chkLaythemsoYC.Name = "chkLaythemsoYC";
			this.chkLaythemsoYC.Size = new global::System.Drawing.Size(86, 20);
			this.chkLaythemsoYC.TabIndex = 34;
			this.chkLaythemsoYC.Text = "Lấy thêm";
			this.chkLaythemsoYC.UseVisualStyleBackColor = false;
			this.nmrLaythemsoYC.Enabled = false;
			this.nmrLaythemsoYC.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.nmrLaythemsoYC.Location = new global::System.Drawing.Point(404, 290);
			global::System.Windows.Forms.NumericUpDown numericUpDown11 = this.nmrLaythemsoYC;
			array = new int[4];
			array[0] = 1;
			numericUpDown11.Minimum = new decimal(array);
			this.nmrLaythemsoYC.Name = "nmrLaythemsoYC";
			this.nmrLaythemsoYC.Size = new global::System.Drawing.Size(94, 22);
			this.nmrLaythemsoYC.TabIndex = 35;
			this.nmrLaythemsoYC.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			global::System.Windows.Forms.NumericUpDown numericUpDown12 = this.nmrLaythemsoYC;
			array = new int[4];
			array[0] = 1;
			numericUpDown12.Value = new decimal(array);
			this.label2.AutoSize = true;
			this.label2.BackColor = global::System.Drawing.Color.Transparent;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.label2.Location = new global::System.Drawing.Point(504, 293);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(59, 16);
			this.label2.TabIndex = 39;
			this.label2.Text = "(số nữa)";
			this.lblHelpsoYC.BackColor = global::System.Drawing.Color.Transparent;
			this.lblHelpsoYC.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Italic | global::System.Drawing.FontStyle.Underline);
			this.lblHelpsoYC.ForeColor = global::System.Drawing.Color.Navy;
			this.lblHelpsoYC.Location = new global::System.Drawing.Point(309, 327);
			this.lblHelpsoYC.Name = "lblHelpsoYC";
			this.lblHelpsoYC.Size = new global::System.Drawing.Size(429, 56);
			this.lblHelpsoYC.TabIndex = 42;
			this.lblHelpsoYC.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số 0 đến số 100";
			this.lblHelpsoYC.Visible = false;
			this.lblMessage.BackColor = global::System.Drawing.Color.SteelBlue;
			this.lblMessage.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.ForeColor = global::System.Drawing.Color.White;
			this.lblMessage.Location = new global::System.Drawing.Point(3, 3);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(994, 35);
			this.lblMessage.TabIndex = 8;
			this.lblMessage.Text = "BỆNH VIỆN NỘI TIẾT TW CƠ SỞ II";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.tabControl1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "frm_SoKham";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "LẤY SỐ CHỜ TIẾP ĐÓN KCB";
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabControl2.ResumeLayout(false);
			this.tabPage2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.flowLayoutPanel1.ResumeLayout(false);
			this.pnlSoDVthuong.ResumeLayout(false);
			this.pnlSoDVthuong.PerformLayout();
			this.ctxOptions.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsothuong).EndInit();
			this.pnlUutien.ResumeLayout(false);
			this.pnlUutien.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsoUutien).EndInit();
			this.pnlSokhac.ResumeLayout(false);
			this.pnlSokhac.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsokhac).EndInit();
			this.pnlSokhacUutien.ResumeLayout(false);
			this.pnlSokhacUutien.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsokhacUutien).EndInit();
			this.pnlBHYT.ResumeLayout(false);
			this.pnlBHYT.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsoBHYT).EndInit();
			this.tabPage3.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrLaythemsoYC).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000011 RID: 17
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000012 RID: 18
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000013 RID: 19
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04000014 RID: 20
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04000015 RID: 21
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04000016 RID: 22
		private global::System.Windows.Forms.Label lblHelpUutien;

		// Token: 0x04000017 RID: 23
		private global::System.Windows.Forms.Label lblHelpsoYC;

		// Token: 0x04000018 RID: 24
		private global::System.Windows.Forms.Label lblHelpsothuong;

		// Token: 0x04000019 RID: 25
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400001A RID: 26
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400001B RID: 27
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400001C RID: 28
		private global::System.Windows.Forms.NumericUpDown nmrLaythemsoUutien;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.CheckBox chkLaythemsouutien;

		// Token: 0x0400001E RID: 30
		private global::System.Windows.Forms.NumericUpDown nmrLaythemsoYC;

		// Token: 0x0400001F RID: 31
		private global::System.Windows.Forms.CheckBox chkLaythemsoYC;

		// Token: 0x04000020 RID: 32
		private global::System.Windows.Forms.NumericUpDown nmrLaythemsothuong;

		// Token: 0x04000021 RID: 33
		private global::System.Windows.Forms.CheckBox chkLaythemsothuong;

		// Token: 0x04000022 RID: 34
		private global::System.Windows.Forms.Button cmdKhamUuTien;

		// Token: 0x04000023 RID: 35
		private global::System.Windows.Forms.Button cmdGetSoKham;

		// Token: 0x04000024 RID: 36
		private global::System.Windows.Forms.Button cmdKhamYC;

		// Token: 0x04000025 RID: 37
		private global::System.Windows.Forms.Button cmdConfig;

		// Token: 0x04000026 RID: 38
		private global::System.Windows.Forms.TabControl tabControl2;

		// Token: 0x04000027 RID: 39
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04000028 RID: 40
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04000029 RID: 41
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x0400002A RID: 42
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x0400002B RID: 43
		private global::System.Windows.Forms.Button cmdgetBHYT;

		// Token: 0x0400002C RID: 44
		private global::System.Windows.Forms.Label lblHelpBhyt;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.NumericUpDown nmrLaythemsoBHYT;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.CheckBox chkLaythemsoBhyt;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.TextBox txtSoKhamUuTien;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.TextBox txtSoKhamBHYT;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.TextBox txtSoKham;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.TextBox txtSoKhamYeuCau;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.ContextMenuStrip ctxOptions;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.ToolStripMenuItem mnuReprint;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.TextBox txtsokhac;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.CheckBox chkLaythemsokhac;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.Button cmdSotiemchung;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.Label lblHelpsokhac;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.NumericUpDown nmrLaythemsokhac;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.Panel pnlBHYT;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.Panel pnlSoDVthuong;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.Panel pnlSokhac;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.Panel pnlUutien;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.Panel pnlSokhacUutien;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.CheckBox chkLaythemsokhacUutien;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.Button cmdSotiemchung_uutien;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.TextBox txtsokhacUutien;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.NumericUpDown nmrLaythemsokhacUutien;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.Label lblHelpsokhac_uutien;
	}
}
