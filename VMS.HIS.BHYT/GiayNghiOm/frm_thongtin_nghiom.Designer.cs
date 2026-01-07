namespace VMS.HIS.BHYT.GiayNghiOm
{
	// Token: 0x0200000D RID: 13
	public partial class frm_thongtin_nghiom : global::System.Windows.Forms.Form
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0001B3EC File Offset: 0x000195EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0001B424 File Offset: 0x00019624
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.BHYT.GiayNghiOm.frm_thongtin_nghiom));
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtidnghiomlog = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtgioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtgiuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtbuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtmathebhyt = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txttuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtidbenhnhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtkhoaphong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtdiachi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txttenbenhnhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtpngaysinh = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdgetPatient = new global::Janus.Windows.EditControls.UIButton();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lblDiaChi = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtMaluotkham = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.pNghiom = new global::System.Windows.Forms.Panel();
			this.grdNghiomCapPhat = new global::Janus.Windows.GridEX.GridEX();
			this.cmdLoadnghiom = new global::System.Windows.Forms.Button();
			this.label45 = new global::System.Windows.Forms.Label();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtSerieCuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSerieDau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSerie = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label44 = new global::System.Windows.Forms.Label();
			this.txtMaQuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label43 = new global::System.Windows.Forms.Label();
			this.txtKiHieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label42 = new global::System.Windows.Forms.Label();
			this.txtMaunghiom = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label41 = new global::System.Windows.Forms.Label();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtlydohuy = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtlydonghiom = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtBacsi = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label48 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.txthotenme = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtdonvilamviec = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txthotencha = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtchandoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtsongaynghi = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.dtpngaynghi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtphetngay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.label20 = new global::System.Windows.Forms.Label();
			this.dtpNgaycapphat = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdHuy = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyen = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			this.pNghiom.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdNghiomCapPhat).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 618);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.Empty;
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(904, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 0;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(904, 618);
			this.panel1.TabIndex = 1;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(904, 618);
			this.splitContainer1.SplitterDistance = 125;
			this.splitContainer1.TabIndex = 0;
			this.splitContainer1.TabStop = false;
			this.uiGroupBox2.Controls.Add(this.txtidnghiomlog);
			this.uiGroupBox2.Controls.Add(this.txtgioitinh);
			this.uiGroupBox2.Controls.Add(this.txtgiuong);
			this.uiGroupBox2.Controls.Add(this.txtbuong);
			this.uiGroupBox2.Controls.Add(this.txtmathebhyt);
			this.uiGroupBox2.Controls.Add(this.txttuoi);
			this.uiGroupBox2.Controls.Add(this.txtidbenhnhan);
			this.uiGroupBox2.Controls.Add(this.txtkhoaphong);
			this.uiGroupBox2.Controls.Add(this.txtdiachi);
			this.uiGroupBox2.Controls.Add(this.txttenbenhnhan);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.dtpngaysinh);
			this.uiGroupBox2.Controls.Add(this.cmdgetPatient);
			this.uiGroupBox2.Controls.Add(this.label9);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.label7);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.lblDiaChi);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.txtMaluotkham);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(904, 125);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin người bệnh";
			this.txtidnghiomlog.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtidnghiomlog.Location = new global::System.Drawing.Point(780, 18);
			this.txtidnghiomlog.Name = "txtidnghiomlog";
			this.txtidnghiomlog.ReadOnly = true;
			this.txtidnghiomlog.Size = new global::System.Drawing.Size(105, 21);
			this.txtidnghiomlog.TabIndex = 66;
			this.txtidnghiomlog.TabStop = false;
			this.txtgioitinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtgioitinh.Location = new global::System.Drawing.Point(424, 47);
			this.txtgioitinh.Name = "txtgioitinh";
			this.txtgioitinh.ReadOnly = true;
			this.txtgioitinh.Size = new global::System.Drawing.Size(63, 21);
			this.txtgioitinh.TabIndex = 65;
			this.txtgioitinh.TabStop = false;
			this.txtgioitinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtgiuong.Location = new global::System.Drawing.Point(780, 97);
			this.txtgiuong.Name = "txtgiuong";
			this.txtgiuong.ReadOnly = true;
			this.txtgiuong.Size = new global::System.Drawing.Size(105, 21);
			this.txtgiuong.TabIndex = 58;
			this.txtgiuong.TabStop = false;
			this.txtbuong.Location = new global::System.Drawing.Point(578, 97);
			this.txtbuong.Name = "txtbuong";
			this.txtbuong.ReadOnly = true;
			this.txtbuong.Size = new global::System.Drawing.Size(120, 21);
			this.txtbuong.TabIndex = 59;
			this.txtbuong.TabStop = false;
			this.txtmathebhyt.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.txtmathebhyt.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold);
			this.txtmathebhyt.Location = new global::System.Drawing.Point(578, 71);
			this.txtmathebhyt.Name = "txtmathebhyt";
			this.txtmathebhyt.ReadOnly = true;
			this.txtmathebhyt.Size = new global::System.Drawing.Size(307, 23);
			this.txtmathebhyt.TabIndex = 60;
			this.txtmathebhyt.TabStop = false;
			this.txtmathebhyt.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txttuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txttuoi.Location = new global::System.Drawing.Point(578, 48);
			this.txttuoi.Name = "txttuoi";
			this.txttuoi.ReadOnly = true;
			this.txttuoi.Size = new global::System.Drawing.Size(120, 21);
			this.txttuoi.TabIndex = 61;
			this.txttuoi.TabStop = false;
			this.txttuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtidbenhnhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtidbenhnhan.Location = new global::System.Drawing.Point(578, 21);
			this.txtidbenhnhan.Name = "txtidbenhnhan";
			this.txtidbenhnhan.ReadOnly = true;
			this.txtidbenhnhan.Size = new global::System.Drawing.Size(120, 21);
			this.txtidbenhnhan.TabIndex = 62;
			this.txtidbenhnhan.TabStop = false;
			this.txtidbenhnhan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtkhoaphong.Location = new global::System.Drawing.Point(146, 97);
			this.txtkhoaphong.Name = "txtkhoaphong";
			this.txtkhoaphong.ReadOnly = true;
			this.txtkhoaphong.Size = new global::System.Drawing.Size(341, 21);
			this.txtkhoaphong.TabIndex = 63;
			this.txtkhoaphong.TabStop = false;
			this.txtdiachi.Location = new global::System.Drawing.Point(146, 73);
			this.txtdiachi.Name = "txtdiachi";
			this.txtdiachi.ReadOnly = true;
			this.txtdiachi.Size = new global::System.Drawing.Size(341, 21);
			this.txtdiachi.TabIndex = 64;
			this.txtdiachi.TabStop = false;
			this.txttenbenhnhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txttenbenhnhan.Location = new global::System.Drawing.Point(146, 48);
			this.txttenbenhnhan.Name = "txttenbenhnhan";
			this.txttenbenhnhan.ReadOnly = true;
			this.txttenbenhnhan.Size = new global::System.Drawing.Size(208, 21);
			this.txttenbenhnhan.TabIndex = 57;
			this.txttenbenhnhan.TabStop = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(672, 44);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(104, 23);
			this.label3.TabIndex = 53;
			this.label3.Text = "Ngày sinh:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpngaysinh.CustomFormat = "dd/MM/yyyy";
			this.dtpngaysinh.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngaysinh.DropDownCalendar.Name = "";
			this.dtpngaysinh.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtpngaysinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.dtpngaysinh.Location = new global::System.Drawing.Point(780, 45);
			this.dtpngaysinh.Name = "dtpngaysinh";
			this.dtpngaysinh.ReadOnly = true;
			this.dtpngaysinh.ShowUpDown = true;
			this.dtpngaysinh.Size = new global::System.Drawing.Size(105, 21);
			this.dtpngaysinh.TabIndex = 52;
			this.dtpngaysinh.TabStop = false;
			this.dtpngaysinh.Value = new global::System.DateTime(2018, 12, 19, 0, 0, 0, 0);
			this.dtpngaysinh.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.cmdgetPatient.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdgetPatient.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdgetPatient.Image");
			this.cmdgetPatient.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdgetPatient.Location = new global::System.Drawing.Point(360, 20);
			this.cmdgetPatient.Name = "cmdgetPatient";
			this.cmdgetPatient.Size = new global::System.Drawing.Size(38, 25);
			this.cmdgetPatient.TabIndex = 51;
			this.cmdgetPatient.TabStop = false;
			this.cmdgetPatient.Click += new global::System.EventHandler(this.cmdgetPatient_Click);
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(721, 97);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(53, 23);
			this.label9.TabIndex = 50;
			this.label9.Text = "Giường:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(526, 97);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(54, 23);
			this.label10.TabIndex = 49;
			this.label10.Text = "Buồng:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(493, 72);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(87, 23);
			this.label8.TabIndex = 48;
			this.label8.Text = "Mã thẻ BHYT:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(362, 46);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(59, 23);
			this.label7.TabIndex = 47;
			this.label7.Text = "Giới tính:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(526, 46);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(54, 23);
			this.label6.TabIndex = 46;
			this.label6.Text = "Tuổi:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(490, 21);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(89, 23);
			this.label5.TabIndex = 45;
			this.label5.Text = "Id người bệnh:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(-1, 98);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(141, 23);
			this.label4.TabIndex = 44;
			this.label4.Text = "Khoa /Phòng khám:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDiaChi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiaChi.Location = new global::System.Drawing.Point(5, 71);
			this.lblDiaChi.Name = "lblDiaChi";
			this.lblDiaChi.Size = new global::System.Drawing.Size(135, 23);
			this.lblDiaChi.TabIndex = 43;
			this.lblDiaChi.Text = "Địa chỉ:";
			this.lblDiaChi.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(5, 47);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(135, 23);
			this.label2.TabIndex = 41;
			this.label2.Text = "Tên người bệnh:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaluotkham.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtMaluotkham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaluotkham.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaluotkham.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaluotkham.Location = new global::System.Drawing.Point(146, 19);
			this.txtMaluotkham.Name = "txtMaluotkham";
			this.txtMaluotkham.Size = new global::System.Drawing.Size(208, 26);
			this.txtMaluotkham.TabIndex = 0;
			this.txtMaluotkham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaluotkham.TextChanged += new global::System.EventHandler(this.txtMaluotkham_TextChanged);
			this.txtMaluotkham.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaluotkham_KeyDown);
			this.txtMaluotkham.Leave += new global::System.EventHandler(this.txtMaLanKham_LostFocus);
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(5, 20);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(135, 23);
			this.label1.TabIndex = 31;
			this.label1.Text = "Mã lượt khám:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.splitContainer3);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox1);
			this.splitContainer2.Size = new global::System.Drawing.Size(904, 489);
			this.splitContainer2.SplitterDistance = 409;
			this.splitContainer2.TabIndex = 0;
			this.splitContainer2.TabStop = false;
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer3.Panel1.Controls.Add(this.uiGroupBox3);
			this.splitContainer3.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer3.Size = new global::System.Drawing.Size(904, 409);
			this.splitContainer3.SplitterDistance = 129;
			this.splitContainer3.TabIndex = 0;
			this.splitContainer3.TabStop = false;
			this.uiGroupBox3.Controls.Add(this.pNghiom);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(904, 129);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Thông tin cấp số nghỉ ốm";
			this.pNghiom.Controls.Add(this.grdNghiomCapPhat);
			this.pNghiom.Controls.Add(this.cmdLoadnghiom);
			this.pNghiom.Controls.Add(this.label45);
			this.pNghiom.Controls.Add(this.label22);
			this.pNghiom.Controls.Add(this.txtSerieCuoi);
			this.pNghiom.Controls.Add(this.txtSerieDau);
			this.pNghiom.Controls.Add(this.txtSerie);
			this.pNghiom.Controls.Add(this.label44);
			this.pNghiom.Controls.Add(this.txtMaQuyen);
			this.pNghiom.Controls.Add(this.label43);
			this.pNghiom.Controls.Add(this.txtKiHieu);
			this.pNghiom.Controls.Add(this.label42);
			this.pNghiom.Controls.Add(this.txtMaunghiom);
			this.pNghiom.Controls.Add(this.label41);
			this.pNghiom.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pNghiom.Font = new global::System.Drawing.Font("Arial", 12f);
			this.pNghiom.Location = new global::System.Drawing.Point(3, 17);
			this.pNghiom.Name = "pNghiom";
			this.pNghiom.Size = new global::System.Drawing.Size(898, 109);
			this.pNghiom.TabIndex = 514;
			this.grdNghiomCapPhat.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdNghiomCapPhat.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdNghiomCapPhat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdNghiomCapPhat_DesignTimeLayout.LayoutString");
			this.grdNghiomCapPhat.DesignTimeLayout = gridEXLayout;
			this.grdNghiomCapPhat.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdNghiomCapPhat.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdNghiomCapPhat.GroupByBoxVisible = false;
			this.grdNghiomCapPhat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdNghiomCapPhat.Location = new global::System.Drawing.Point(575, 0);
			this.grdNghiomCapPhat.Name = "grdNghiomCapPhat";
			this.grdNghiomCapPhat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdNghiomCapPhat.Size = new global::System.Drawing.Size(323, 109);
			this.grdNghiomCapPhat.TabIndex = 515;
			this.grdNghiomCapPhat.TabStop = false;
			this.grdNghiomCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdNghiomCapPhat.SelectionChanged += new global::System.EventHandler(this.grdNghiomCapPhat_SelectionChanged);
			this.cmdLoadnghiom.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdLoadnghiom.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdLoadnghiom.Location = new global::System.Drawing.Point(493, 29);
			this.cmdLoadnghiom.Name = "cmdLoadnghiom";
			this.cmdLoadnghiom.Size = new global::System.Drawing.Size(67, 53);
			this.cmdLoadnghiom.TabIndex = 514;
			this.cmdLoadnghiom.TabStop = false;
			this.cmdLoadnghiom.Text = "Lấy số nghỉ ốm";
			this.cmdLoadnghiom.UseVisualStyleBackColor = false;
			this.cmdLoadnghiom.Click += new global::System.EventHandler(this.cmdLoadnghiom_Click);
			this.label45.Font = new global::System.Drawing.Font("Arial", 10f);
			this.label45.Location = new global::System.Drawing.Point(266, 40);
			this.label45.Name = "label45";
			this.label45.Size = new global::System.Drawing.Size(96, 18);
			this.label45.TabIndex = 63;
			this.label45.Text = "Serie Cuối";
			this.label45.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label22.Font = new global::System.Drawing.Font("Arial", 10f);
			this.label22.Location = new global::System.Drawing.Point(266, 9);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(96, 18);
			this.label22.TabIndex = 62;
			this.label22.Text = "Serie Đầu";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSerieCuoi.Location = new global::System.Drawing.Point(366, 36);
			this.txtSerieCuoi.Name = "txtSerieCuoi";
			this.txtSerieCuoi.ReadOnly = true;
			this.txtSerieCuoi.Size = new global::System.Drawing.Size(116, 26);
			this.txtSerieCuoi.TabIndex = 61;
			this.txtSerieCuoi.TabStop = false;
			this.txtSerieCuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerieDau.Location = new global::System.Drawing.Point(366, 5);
			this.txtSerieDau.Name = "txtSerieDau";
			this.txtSerieDau.ReadOnly = true;
			this.txtSerieDau.Size = new global::System.Drawing.Size(116, 26);
			this.txtSerieDau.TabIndex = 60;
			this.txtSerieDau.TabStop = false;
			this.txtSerieDau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerie.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSerie.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14f, global::System.Drawing.FontStyle.Bold);
			this.txtSerie.Location = new global::System.Drawing.Point(366, 66);
			this.txtSerie.Name = "txtSerie";
			this.txtSerie.ReadOnly = true;
			this.txtSerie.Size = new global::System.Drawing.Size(116, 29);
			this.txtSerie.TabIndex = 59;
			this.txtSerie.TabStop = false;
			this.txtSerie.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerie.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label44.Font = new global::System.Drawing.Font("Arial", 10f);
			this.label44.Location = new global::System.Drawing.Point(266, 73);
			this.label44.Name = "label44";
			this.label44.Size = new global::System.Drawing.Size(96, 18);
			this.label44.TabIndex = 58;
			this.label44.Text = "Serie hiện tại";
			this.label44.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaQuyen.Location = new global::System.Drawing.Point(143, 36);
			this.txtMaQuyen.Name = "txtMaQuyen";
			this.txtMaQuyen.ReadOnly = true;
			this.txtMaQuyen.Size = new global::System.Drawing.Size(116, 26);
			this.txtMaQuyen.TabIndex = 57;
			this.txtMaQuyen.TabStop = false;
			this.txtMaQuyen.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label43.Font = new global::System.Drawing.Font("Arial", 10f);
			this.label43.Location = new global::System.Drawing.Point(45, 38);
			this.label43.Name = "label43";
			this.label43.Size = new global::System.Drawing.Size(94, 20);
			this.label43.TabIndex = 56;
			this.label43.Text = "Mã quyển";
			this.label43.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKiHieu.Location = new global::System.Drawing.Point(143, 66);
			this.txtKiHieu.Name = "txtKiHieu";
			this.txtKiHieu.ReadOnly = true;
			this.txtKiHieu.Size = new global::System.Drawing.Size(116, 26);
			this.txtKiHieu.TabIndex = 55;
			this.txtKiHieu.TabStop = false;
			this.txtKiHieu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label42.Font = new global::System.Drawing.Font("Arial", 10f);
			this.label42.Location = new global::System.Drawing.Point(45, 70);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(94, 20);
			this.label42.TabIndex = 54;
			this.label42.Text = "Ký hiệu";
			this.label42.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaunghiom.Location = new global::System.Drawing.Point(143, 6);
			this.txtMaunghiom.Name = "txtMaunghiom";
			this.txtMaunghiom.ReadOnly = true;
			this.txtMaunghiom.Size = new global::System.Drawing.Size(116, 26);
			this.txtMaunghiom.TabIndex = 53;
			this.txtMaunghiom.TabStop = false;
			this.txtMaunghiom.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label41.Font = new global::System.Drawing.Font("Arial", 10f);
			this.label41.Location = new global::System.Drawing.Point(45, 10);
			this.label41.Name = "label41";
			this.label41.Size = new global::System.Drawing.Size(94, 20);
			this.label41.TabIndex = 52;
			this.label41.Text = "Mẫu nghỉ ốm";
			this.label41.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiGroupBox4.Controls.Add(this.txtlydohuy);
			this.uiGroupBox4.Controls.Add(this.lblMessage);
			this.uiGroupBox4.Controls.Add(this.label17);
			this.uiGroupBox4.Controls.Add(this.txtlydonghiom);
			this.uiGroupBox4.Controls.Add(this.txtBacsi);
			this.uiGroupBox4.Controls.Add(this.label48);
			this.uiGroupBox4.Controls.Add(this.vbLine2);
			this.uiGroupBox4.Controls.Add(this.txthotenme);
			this.uiGroupBox4.Controls.Add(this.txtdonvilamviec);
			this.uiGroupBox4.Controls.Add(this.txthotencha);
			this.uiGroupBox4.Controls.Add(this.label11);
			this.uiGroupBox4.Controls.Add(this.vbLine1);
			this.uiGroupBox4.Controls.Add(this.label15);
			this.uiGroupBox4.Controls.Add(this.txtchandoan);
			this.uiGroupBox4.Controls.Add(this.txtsongaynghi);
			this.uiGroupBox4.Controls.Add(this.label13);
			this.uiGroupBox4.Controls.Add(this.label14);
			this.uiGroupBox4.Controls.Add(this.dtpngaynghi);
			this.uiGroupBox4.Controls.Add(this.dtphetngay);
			this.uiGroupBox4.Controls.Add(this.label18);
			this.uiGroupBox4.Controls.Add(this.label16);
			this.uiGroupBox4.Controls.Add(this.label12);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(904, 276);
			this.uiGroupBox4.TabIndex = 1;
			this.uiGroupBox4.Text = "Thông tin nghỉ ốm";
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.Red;
			this.label18.Location = new global::System.Drawing.Point(7, 247);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(141, 23);
			this.label18.TabIndex = 552;
			this.label18.Text = "Lý do hủy:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtlydohuy._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtlydohuy._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydohuy._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtlydohuy.AddValues = false;
			this.txtlydohuy.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtlydohuy.AutoCompleteList");
			this.txtlydohuy.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtlydohuy.CaseSensitive = false;
			this.txtlydohuy.CompareNoID = true;
			this.txtlydohuy.DefaultCode = "-1";
			this.txtlydohuy.DefaultID = "-1";
			this.txtlydohuy.Drug_ID = null;
			this.txtlydohuy.ExtraWidth = 0;
			this.txtlydohuy.FillValueAfterSelect = false;
			this.txtlydohuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydohuy.LOAI_DANHMUC = "NGHIOM_LYDOHUY";
			this.txtlydohuy.Location = new global::System.Drawing.Point(146, 249);
			this.txtlydohuy.MaxHeight = 150;
			this.txtlydohuy.MaxLength = 500;
			this.txtlydohuy.MinTypedCharacters = 2;
			this.txtlydohuy.MyCode = "-1";
			this.txtlydohuy.MyID = "-1";
			this.txtlydohuy.Name = "txtlydohuy";
			this.txtlydohuy.RaiseEvent = false;
			this.txtlydohuy.RaiseEventEnter = false;
			this.txtlydohuy.RaiseEventEnterWhenEmpty = false;
			this.txtlydohuy.SelectedIndex = -1;
			this.txtlydohuy.Size = new global::System.Drawing.Size(339, 21);
			this.txtlydohuy.splitChar = '@';
			this.txtlydohuy.splitCharIDAndCode = '#';
			this.txtlydohuy.TabIndex = 551;
			this.txtlydohuy.TakeCode = false;
			this.txtlydohuy.txtMyCode = null;
			this.txtlydohuy.txtMyCode_Edit = null;
			this.txtlydohuy.txtMyID = null;
			this.txtlydohuy.txtMyID_Edit = null;
			this.txtlydohuy.txtMyName = null;
			this.txtlydohuy.txtMyName_Edit = null;
			this.txtlydohuy.txtNext = null;
			this.lblMessage.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblMessage.BackColor = global::System.Drawing.SystemColors.Control;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.lblMessage.ForeColor = global::System.Drawing.Color.Red;
			this.lblMessage.Location = new global::System.Drawing.Point(496, 171);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(402, 104);
			this.lblMessage.TabIndex = 550;
			this.lblMessage.Text = "Người bệnh được cấp giấy nghỉ ốm với các thông tin sau: Mẫu nghỉ ốm ";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(3, 43);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(141, 23);
			this.label17.TabIndex = 415;
			this.label17.Text = "Lý do nghỉ ốm:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtlydonghiom._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtlydonghiom._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydonghiom._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtlydonghiom.AddValues = true;
			this.txtlydonghiom.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtlydonghiom.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtlydonghiom.AutoCompleteList");
			this.txtlydonghiom.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtlydonghiom.CaseSensitive = false;
			this.txtlydonghiom.CompareNoID = true;
			this.txtlydonghiom.DefaultCode = "-1";
			this.txtlydonghiom.DefaultID = "-1";
			this.txtlydonghiom.Drug_ID = null;
			this.txtlydonghiom.ExtraWidth = 0;
			this.txtlydonghiom.FillValueAfterSelect = false;
			this.txtlydonghiom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtlydonghiom.LOAI_DANHMUC = "NGHIOM_LYDO";
			this.txtlydonghiom.Location = new global::System.Drawing.Point(146, 45);
			this.txtlydonghiom.MaxHeight = 150;
			this.txtlydonghiom.MaxLength = 500;
			this.txtlydonghiom.MinTypedCharacters = 2;
			this.txtlydonghiom.MyCode = "-1";
			this.txtlydonghiom.MyID = "-1";
			this.txtlydonghiom.Name = "txtlydonghiom";
			this.txtlydonghiom.RaiseEvent = false;
			this.txtlydonghiom.RaiseEventEnter = false;
			this.txtlydonghiom.RaiseEventEnterWhenEmpty = false;
			this.txtlydonghiom.SelectedIndex = -1;
			this.txtlydonghiom.Size = new global::System.Drawing.Size(739, 21);
			this.txtlydonghiom.splitChar = '@';
			this.txtlydonghiom.splitCharIDAndCode = '#';
			this.txtlydonghiom.TabIndex = 8;
			this.txtlydonghiom.TakeCode = false;
			this.txtlydonghiom.txtMyCode = null;
			this.txtlydonghiom.txtMyCode_Edit = null;
			this.txtlydonghiom.txtMyID = null;
			this.txtlydonghiom.txtMyID_Edit = null;
			this.txtlydonghiom.txtMyName = null;
			this.txtlydonghiom.txtMyName_Edit = null;
			this.txtlydonghiom.txtNext = null;
			this.txtBacsi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBacsi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBacsi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBacsi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBacsi.AutoCompleteList");
			this.txtBacsi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBacsi.CaseSensitive = false;
			this.txtBacsi.CompareNoID = true;
			this.txtBacsi.DefaultCode = "-1";
			this.txtBacsi.DefaultID = "-1";
			this.txtBacsi.Drug_ID = null;
			this.txtBacsi.ExtraWidth = 0;
			this.txtBacsi.FillValueAfterSelect = false;
			this.txtBacsi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacsi.Location = new global::System.Drawing.Point(578, 15);
			this.txtBacsi.MaxHeight = 289;
			this.txtBacsi.MinTypedCharacters = 2;
			this.txtBacsi.MyCode = "-1";
			this.txtBacsi.MyID = "-1";
			this.txtBacsi.MyText = "";
			this.txtBacsi.Name = "txtBacsi";
			this.txtBacsi.RaiseEvent = true;
			this.txtBacsi.RaiseEventEnter = true;
			this.txtBacsi.RaiseEventEnterWhenEmpty = true;
			this.txtBacsi.SelectedIndex = -1;
			this.txtBacsi.Size = new global::System.Drawing.Size(307, 21);
			this.txtBacsi.splitChar = '@';
			this.txtBacsi.splitCharIDAndCode = '#';
			this.txtBacsi.TabIndex = 1;
			this.txtBacsi.TakeCode = false;
			this.txtBacsi.txtMyCode = null;
			this.txtBacsi.txtMyCode_Edit = null;
			this.txtBacsi.txtMyID = null;
			this.txtBacsi.txtMyID_Edit = null;
			this.txtBacsi.txtMyName = null;
			this.txtBacsi.txtMyName_Edit = null;
			this.txtBacsi.txtNext = null;
			this.label48.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label48.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label48.Location = new global::System.Drawing.Point(490, 15);
			this.label48.Name = "label48";
			this.label48.Size = new global::System.Drawing.Size(83, 21);
			this.label48.TabIndex = 413;
			this.label48.Text = "Bác sĩ:";
			this.label48.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(7, 224);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(141, 23);
			this.label16.TabIndex = 67;
			this.label16.Text = "Họ và tên mẹ:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(7, 197);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(141, 23);
			this.label12.TabIndex = 66;
			this.label12.Text = "Họ và tên cha:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine2._FontColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine2.Location = new global::System.Drawing.Point(34, 70);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(851, 20);
			this.vbLine2.TabIndex = 65;
			this.vbLine2.YourText = "Chẩn đoán và phương pháp điều trị";
			this.txthotenme.Location = new global::System.Drawing.Point(146, 224);
			this.txthotenme.Name = "txthotenme";
			this.txthotenme.Size = new global::System.Drawing.Size(339, 21);
			this.txthotenme.TabIndex = 7;
			this.txtdonvilamviec._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtdonvilamviec._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdonvilamviec._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtdonvilamviec.AddValues = true;
			this.txtdonvilamviec.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtdonvilamviec.AutoCompleteList");
			this.txtdonvilamviec.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtdonvilamviec.CaseSensitive = false;
			this.txtdonvilamviec.CompareNoID = true;
			this.txtdonvilamviec.DefaultCode = "-1";
			this.txtdonvilamviec.DefaultID = "-1";
			this.txtdonvilamviec.Drug_ID = null;
			this.txtdonvilamviec.ExtraWidth = 0;
			this.txtdonvilamviec.FillValueAfterSelect = false;
			this.txtdonvilamviec.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdonvilamviec.LOAI_DANHMUC = "NGHIOM_DONVILAMVIEC";
			this.txtdonvilamviec.Location = new global::System.Drawing.Point(146, 14);
			this.txtdonvilamviec.MaxHeight = 150;
			this.txtdonvilamviec.MaxLength = 500;
			this.txtdonvilamviec.MinTypedCharacters = 2;
			this.txtdonvilamviec.MyCode = "-1";
			this.txtdonvilamviec.MyID = "-1";
			this.txtdonvilamviec.Name = "txtdonvilamviec";
			this.txtdonvilamviec.RaiseEvent = false;
			this.txtdonvilamviec.RaiseEventEnter = false;
			this.txtdonvilamviec.RaiseEventEnterWhenEmpty = false;
			this.txtdonvilamviec.SelectedIndex = -1;
			this.txtdonvilamviec.Size = new global::System.Drawing.Size(339, 21);
			this.txtdonvilamviec.splitChar = '@';
			this.txtdonvilamviec.splitCharIDAndCode = '#';
			this.txtdonvilamviec.TabIndex = 0;
			this.txtdonvilamviec.TakeCode = false;
			this.txtdonvilamviec.txtMyCode = null;
			this.txtdonvilamviec.txtMyCode_Edit = null;
			this.txtdonvilamviec.txtMyID = null;
			this.txtdonvilamviec.txtMyID_Edit = null;
			this.txtdonvilamviec.txtMyName = null;
			this.txtdonvilamviec.txtMyName_Edit = null;
			this.txtdonvilamviec.txtNext = null;
			this.txthotencha.Location = new global::System.Drawing.Point(146, 197);
			this.txthotencha.Name = "txthotencha";
			this.txthotencha.Size = new global::System.Drawing.Size(339, 21);
			this.txthotencha.TabIndex = 6;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(4, 13);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(141, 23);
			this.label11.TabIndex = 54;
			this.label11.Text = "Đơn vị làm việc:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine1._FontColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine1.Location = new global::System.Drawing.Point(34, 175);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(851, 20);
			this.vbLine1.TabIndex = 62;
			this.vbLine1.YourText = "Thông tin cha, mẹ (chỉ áp dụng đối với người bệnh là trẻ em dưới 7 tuổi)";
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(572, 145);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(141, 23);
			this.label15.TabIndex = 61;
			this.label15.Text = "Số ngày nghỉ:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtchandoan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtchandoan.Location = new global::System.Drawing.Point(146, 92);
			this.txtchandoan.Multiline = true;
			this.txtchandoan.Name = "txtchandoan";
			this.txtchandoan.Size = new global::System.Drawing.Size(739, 48);
			this.txtchandoan.TabIndex = 2;
			this.txtsongaynghi.DecimalDigits = 0;
			this.txtsongaynghi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.txtsongaynghi.Location = new global::System.Drawing.Point(718, 146);
			this.txtsongaynghi.Name = "txtsongaynghi";
			this.txtsongaynghi.ReadOnly = true;
			this.txtsongaynghi.Size = new global::System.Drawing.Size(167, 21);
			this.txtsongaynghi.TabIndex = 5;
			this.txtsongaynghi.Text = "0";
			this.txtsongaynghi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox = this.txtsongaynghi;
			int[] bits = new int[4];
			numericEditBox.Value = new decimal(bits);
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(7, 147);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(141, 23);
			this.label13.TabIndex = 57;
			this.label13.Text = "Nghỉ từ ngày:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(311, 146);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(80, 23);
			this.label14.TabIndex = 59;
			this.label14.Text = "đến hết ngày:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpngaynghi.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpngaynghi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngaynghi.DropDownCalendar.Name = "";
			this.dtpngaynghi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpngaynghi.Location = new global::System.Drawing.Point(146, 147);
			this.dtpngaynghi.Name = "dtpngaynghi";
			this.dtpngaynghi.ShowUpDown = true;
			this.dtpngaynghi.Size = new global::System.Drawing.Size(159, 21);
			this.dtpngaynghi.TabIndex = 3;
			this.dtpngaynghi.Value = new global::System.DateTime(2013, 1, 16, 0, 0, 0, 0);
			this.dtpngaynghi.ValueChanged += new global::System.EventHandler(this.dtpngaynghi_ValueChanged);
			this.dtphetngay.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtphetngay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtphetngay.DropDownCalendar.Name = "";
			this.dtphetngay.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtphetngay.Location = new global::System.Drawing.Point(397, 147);
			this.dtphetngay.Name = "dtphetngay";
			this.dtphetngay.ShowUpDown = true;
			this.dtphetngay.Size = new global::System.Drawing.Size(152, 21);
			this.dtphetngay.TabIndex = 4;
			this.dtphetngay.Value = new global::System.DateTime(2013, 1, 16, 0, 0, 0, 0);
			this.dtphetngay.ValueChanged += new global::System.EventHandler(this.dtphetngay_ValueChanged);
			this.uiGroupBox1.Controls.Add(this.cmdPrint);
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Controls.Add(this.label20);
			this.uiGroupBox1.Controls.Add(this.dtpNgaycapphat);
			this.uiGroupBox1.Controls.Add(this.cmdHuy);
			this.uiGroupBox1.Controls.Add(this.cmdChuyen);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(904, 76);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Chức năng";
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(328, 27);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(120, 30);
			this.cmdPrint.TabIndex = 1;
			this.cmdPrint.Text = "In phiếu";
			this.cmdPrint.ToolTipText = "In phiếu nghỉ ốm ";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(701, 27);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(118, 30);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát chức năng";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(39, 31);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(102, 23);
			this.label20.TabIndex = 27;
			this.label20.Text = "Ngày cấp giấy:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaycapphat.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgaycapphat.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaycapphat.DropDownCalendar.Name = "";
			this.dtpNgaycapphat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaycapphat.Location = new global::System.Drawing.Point(146, 32);
			this.dtpNgaycapphat.Name = "dtpNgaycapphat";
			this.dtpNgaycapphat.ShowUpDown = true;
			this.dtpNgaycapphat.Size = new global::System.Drawing.Size(152, 21);
			this.dtpNgaycapphat.TabIndex = 32;
			this.dtpNgaycapphat.TabStop = false;
			this.dtpNgaycapphat.Value = new global::System.DateTime(2013, 1, 16, 0, 0, 0, 0);
			this.cmdHuy.Enabled = false;
			this.cmdHuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuy.Image");
			this.cmdHuy.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuy.Location = new global::System.Drawing.Point(454, 27);
			this.cmdHuy.Name = "cmdHuy";
			this.cmdHuy.Size = new global::System.Drawing.Size(120, 30);
			this.cmdHuy.TabIndex = 3;
			this.cmdHuy.Text = "Hủy cấp phát";
			this.cmdHuy.ToolTipText = "Hủy số nghỉ ốm";
			this.cmdHuy.Click += new global::System.EventHandler(this.cmdHuy_Click);
			this.cmdChuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyen.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyen.Image");
			this.cmdChuyen.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChuyen.Location = new global::System.Drawing.Point(578, 27);
			this.cmdChuyen.Name = "cmdChuyen";
			this.cmdChuyen.Size = new global::System.Drawing.Size(120, 30);
			this.cmdChuyen.TabIndex = 0;
			this.cmdChuyen.Text = "Cấp phát";
			this.cmdChuyen.ToolTipText = "Thêm mới và cập nhật thông tin mẫu nghỉ ốm";
			this.cmdChuyen.Click += new global::System.EventHandler(this.cmdChuyen_Click);
			this.errorProvider1.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(904, 641);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.ribbonStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f);
			base.KeyPreview = true;
			base.Name = "frm_thongtin_nghiom";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin nghỉ ốm";
			base.Load += new global::System.EventHandler(this.frm_thongtin_nghiom_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_thongtin_nghiom_KeyDown);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.pNghiom.ResumeLayout(false);
			this.pNghiom.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdNghiomCapPhat).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			this.uiGroupBox4.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000FC RID: 252
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000FD RID: 253
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x040000FE RID: 254
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040000FF RID: 255
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000100 RID: 256
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04000101 RID: 257
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000102 RID: 258
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000103 RID: 259
		public global::Janus.Windows.EditControls.UIButton cmdgetPatient;

		// Token: 0x04000104 RID: 260
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000105 RID: 261
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000106 RID: 262
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000107 RID: 263
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000108 RID: 264
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000109 RID: 265
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400010A RID: 266
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400010B RID: 267
		private global::System.Windows.Forms.Label lblDiaChi;

		// Token: 0x0400010C RID: 268
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400010D RID: 269
		public global::System.Windows.Forms.TextBox txtMaluotkham;

		// Token: 0x0400010E RID: 270
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400010F RID: 271
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x04000110 RID: 272
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000111 RID: 273
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04000112 RID: 274
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpngaysinh;

		// Token: 0x04000113 RID: 275
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000114 RID: 276
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000115 RID: 277
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000116 RID: 278
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04000117 RID: 279
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaycapphat;

		// Token: 0x04000118 RID: 280
		private global::Janus.Windows.EditControls.UIButton cmdHuy;

		// Token: 0x04000119 RID: 281
		private global::Janus.Windows.EditControls.UIButton cmdChuyen;

		// Token: 0x0400011A RID: 282
		public global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtdonvilamviec;

		// Token: 0x0400011B RID: 283
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400011C RID: 284
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmathebhyt;

		// Token: 0x0400011D RID: 285
		private global::Janus.Windows.GridEX.EditControls.EditBox txttuoi;

		// Token: 0x0400011E RID: 286
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidbenhnhan;

		// Token: 0x0400011F RID: 287
		private global::Janus.Windows.GridEX.EditControls.EditBox txtkhoaphong;

		// Token: 0x04000120 RID: 288
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdiachi;

		// Token: 0x04000121 RID: 289
		private global::Janus.Windows.GridEX.EditControls.EditBox txttenbenhnhan;

		// Token: 0x04000122 RID: 290
		private global::Janus.Windows.GridEX.EditControls.EditBox txtbuong;

		// Token: 0x04000123 RID: 291
		private global::Janus.Windows.GridEX.EditControls.EditBox txtgiuong;

		// Token: 0x04000124 RID: 292
		private global::Janus.Windows.GridEX.EditControls.EditBox txtgioitinh;

		// Token: 0x04000125 RID: 293
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000126 RID: 294
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtpngaynghi;

		// Token: 0x04000127 RID: 295
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtphetngay;

		// Token: 0x04000128 RID: 296
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04000129 RID: 297
		private global::System.Windows.Forms.Label label15;

		// Token: 0x0400012A RID: 298
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtsongaynghi;

		// Token: 0x0400012B RID: 299
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x0400012C RID: 300
		private global::Janus.Windows.GridEX.EditControls.EditBox txthotenme;

		// Token: 0x0400012D RID: 301
		private global::Janus.Windows.GridEX.EditControls.EditBox txthotencha;

		// Token: 0x0400012E RID: 302
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x0400012F RID: 303
		private global::Janus.Windows.GridEX.EditControls.EditBox txtchandoan;

		// Token: 0x04000130 RID: 304
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04000131 RID: 305
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000132 RID: 306
		private global::System.Windows.Forms.Panel pNghiom;

		// Token: 0x04000133 RID: 307
		private global::System.Windows.Forms.Button cmdLoadnghiom;

		// Token: 0x04000134 RID: 308
		private global::System.Windows.Forms.Label label45;

		// Token: 0x04000135 RID: 309
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04000136 RID: 310
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieCuoi;

		// Token: 0x04000137 RID: 311
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieDau;

		// Token: 0x04000138 RID: 312
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerie;

		// Token: 0x04000139 RID: 313
		private global::System.Windows.Forms.Label label44;

		// Token: 0x0400013A RID: 314
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuyen;

		// Token: 0x0400013B RID: 315
		private global::System.Windows.Forms.Label label43;

		// Token: 0x0400013C RID: 316
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKiHieu;

		// Token: 0x0400013D RID: 317
		private global::System.Windows.Forms.Label label42;

		// Token: 0x0400013E RID: 318
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaunghiom;

		// Token: 0x0400013F RID: 319
		private global::System.Windows.Forms.Label label41;

		// Token: 0x04000140 RID: 320
		private global::Janus.Windows.GridEX.GridEX grdNghiomCapPhat;

		// Token: 0x04000141 RID: 321
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000142 RID: 322
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidnghiomlog;

		// Token: 0x04000143 RID: 323
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacsi;

		// Token: 0x04000144 RID: 324
		private global::System.Windows.Forms.Label label48;

		// Token: 0x04000145 RID: 325
		public global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtlydonghiom;

		// Token: 0x04000146 RID: 326
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04000147 RID: 327
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04000148 RID: 328
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04000149 RID: 329
		public global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtlydohuy;
	}
}
