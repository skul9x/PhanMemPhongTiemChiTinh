namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DD RID: 221
	public partial class frm_Saochep_phieudieutri : global::System.Windows.Forms.Form
	{
		// Token: 0x060014A4 RID: 5284 RVA: 0x00290D94 File Offset: 0x0028EF94
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x00290DCC File Offset: 0x0028EFCC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Saochep_phieudieutri));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.grpNgayDieuTri = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboKhoaHientai = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdAddNgay = new global::Janus.Windows.EditControls.UIButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.grdNgaysaochep = new global::Janus.Windows.GridEX.GridEX();
			this.PhieuDieuTri = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdPhieuDieuTri = new global::System.Windows.Forms.ToolStripMenuItem();
			this.dtSaoChepNgay = new global::Janus.Windows.Schedule.Calendar();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cboKhoanoitru = new global::System.Windows.Forms.ComboBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.chkViewAll = new global::System.Windows.Forms.CheckBox();
			this.dtNgaylapphieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label8 = new global::System.Windows.Forms.Label();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.grdDichvuSaochep = new global::Janus.Windows.GridEX.GridEX();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.chkchedotheodoi = new global::System.Windows.Forms.CheckBox();
			this.chkYlenh = new global::System.Windows.Forms.CheckBox();
			this.chkVatTu = new global::System.Windows.Forms.CheckBox();
			this.chkThuoc = new global::System.Windows.Forms.CheckBox();
			this.chkCLS = new global::System.Windows.Forms.CheckBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSaoChepPhieu = new global::Janus.Windows.EditControls.UIButton();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.grdPhieudieutrigoc = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpNgayDieuTri).BeginInit();
			this.grpNgayDieuTri.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdNgaysaochep).BeginInit();
			this.PhieuDieuTri.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dtSaoChepNgay).BeginInit();
			this.panel1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDichvuSaochep).BeginInit();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieudieutrigoc).BeginInit();
			base.SuspendLayout();
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.grpNgayDieuTri);
			this.splitContainer1.Panel1.Controls.Add(this.panel1);
			this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 730);
			this.splitContainer1.SplitterDistance = 323;
			this.splitContainer1.TabIndex = 0;
			this.grpNgayDieuTri.Controls.Add(this.cboKhoaHientai);
			this.grpNgayDieuTri.Controls.Add(this.label2);
			this.grpNgayDieuTri.Controls.Add(this.cmdAddNgay);
			this.grpNgayDieuTri.Controls.Add(this.label1);
			this.grpNgayDieuTri.Controls.Add(this.grdNgaysaochep);
			this.grpNgayDieuTri.Controls.Add(this.dtSaoChepNgay);
			this.grpNgayDieuTri.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpNgayDieuTri.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.grpNgayDieuTri.Location = new global::System.Drawing.Point(0, 96);
			this.grpNgayDieuTri.Name = "grpNgayDieuTri";
			this.grpNgayDieuTri.Size = new global::System.Drawing.Size(323, 634);
			this.grpNgayDieuTri.TabIndex = 1;
			this.grpNgayDieuTri.Text = "Chọn ngày sao chép";
			this.cboKhoaHientai.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoaHientai.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKhoaHientai.FormattingEnabled = true;
			this.cboKhoaHientai.Location = new global::System.Drawing.Point(114, 249);
			this.cboKhoaHientai.Name = "cboKhoaHientai";
			this.cboKhoaHientai.Size = new global::System.Drawing.Size(204, 21);
			this.cboKhoaHientai.TabIndex = 268;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f);
			this.label2.Location = new global::System.Drawing.Point(3, 246);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(105, 24);
			this.label2.TabIndex = 269;
			this.label2.Text = "Sao chép cho khoa";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdAddNgay.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddNgay.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddNgay.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddNgay.Image");
			this.cmdAddNgay.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAddNgay.Location = new global::System.Drawing.Point(208, 289);
			this.cmdAddNgay.Name = "cmdAddNgay";
			this.cmdAddNgay.Size = new global::System.Drawing.Size(110, 32);
			this.cmdAddNgay.TabIndex = 1;
			this.cmdAddNgay.Text = "Chấp nhận";
			this.label1.AutoSize = true;
			this.label1.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new global::System.Drawing.Point(12, 246);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(7, 13);
			this.label1.TabIndex = 266;
			this.label1.Text = "&";
			this.grdNgaysaochep.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdNgaysaochep.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdNgaysaochep.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin phiếu điều trị</FilterRowInfoText></LocalizableData>";
			this.grdNgaysaochep.ContextMenuStrip = this.PhieuDieuTri;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdNgaysaochep_DesignTimeLayout.LayoutString");
			this.grdNgaysaochep.DesignTimeLayout = gridEXLayout;
			this.grdNgaysaochep.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdNgaysaochep.GroupByBoxVisible = false;
			this.grdNgaysaochep.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdNgaysaochep.Location = new global::System.Drawing.Point(0, 327);
			this.grdNgaysaochep.Name = "grdNgaysaochep";
			this.grdNgaysaochep.NewRowPosition = global::Janus.Windows.GridEX.NewRowPosition.BottomRow;
			this.grdNgaysaochep.RecordNavigator = true;
			this.grdNgaysaochep.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdNgaysaochep.Size = new global::System.Drawing.Size(323, 301);
			this.grdNgaysaochep.TabIndex = 2;
			this.grdNgaysaochep.TabStop = false;
			this.grdNgaysaochep.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.PhieuDieuTri.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdPhieuDieuTri
			});
			this.PhieuDieuTri.Name = "PhieuDieuTri";
			this.PhieuDieuTri.Size = new global::System.Drawing.Size(184, 26);
			this.cmdPhieuDieuTri.Name = "cmdPhieuDieuTri";
			this.cmdPhieuDieuTri.Size = new global::System.Drawing.Size(183, 22);
			this.cmdPhieuDieuTri.Text = "Xóa ngày đang chọn";
			this.dtSaoChepNgay.AutoSize = false;
			this.dtSaoChepNgay.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtSaoChepNgay.HideSelection = global::Janus.Windows.Schedule.HideSelection.Highlight;
			this.dtSaoChepNgay.Location = new global::System.Drawing.Point(10, 20);
			this.dtSaoChepNgay.Name = "dtSaoChepNgay";
			this.dtSaoChepNgay.SelectionStyle = global::Janus.Windows.Schedule.CalendarSelectionStyle.Schedule;
			this.dtSaoChepNgay.Size = new global::System.Drawing.Size(308, 222);
			this.dtSaoChepNgay.TabIndex = 0;
			this.toolTip1.SetToolTip(this.dtSaoChepNgay, "Bạn có thể nhấn phím Ctrl để chọn nhiều ngày cần sao chép");
			this.dtSaoChepNgay.VisualStyle = global::Janus.Windows.Schedule.VisualStyle.Office2003;
			this.panel1.Controls.Add(this.cboKhoanoitru);
			this.panel1.Controls.Add(this.label22);
			this.panel1.Controls.Add(this.cmdTimKiem);
			this.panel1.Controls.Add(this.chkViewAll);
			this.panel1.Controls.Add(this.dtNgaylapphieu);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(323, 96);
			this.panel1.TabIndex = 0;
			this.panel1.TabStop = true;
			this.cboKhoanoitru.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoanoitru.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKhoanoitru.FormattingEnabled = true;
			this.cboKhoanoitru.Location = new global::System.Drawing.Point(114, 12);
			this.cboKhoanoitru.Name = "cboKhoanoitru";
			this.cboKhoanoitru.Size = new global::System.Drawing.Size(204, 21);
			this.cboKhoanoitru.TabIndex = 266;
			this.label22.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f);
			this.label22.Location = new global::System.Drawing.Point(3, 9);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(105, 28);
			this.label22.TabIndex = 267;
			this.label22.Text = "Khoa lập phiếu";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label22.Click += new global::System.EventHandler(this.label22_Click);
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(261, 39);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(57, 41);
			this.cmdTimKiem.TabIndex = 1;
			this.chkViewAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkViewAll.AutoSize = true;
			this.chkViewAll.Location = new global::System.Drawing.Point(114, 66);
			this.chkViewAll.Name = "chkViewAll";
			this.chkViewAll.Size = new global::System.Drawing.Size(83, 17);
			this.chkViewAll.TabIndex = 2;
			this.chkViewAll.TabStop = false;
			this.chkViewAll.Text = "Xem tất cả?";
			this.chkViewAll.UseVisualStyleBackColor = true;
			this.dtNgaylapphieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgaylapphieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgaylapphieu.DropDownCalendar.Name = "";
			this.dtNgaylapphieu.Location = new global::System.Drawing.Point(114, 40);
			this.dtNgaylapphieu.Name = "dtNgaylapphieu";
			this.dtNgaylapphieu.ShowUpDown = true;
			this.dtNgaylapphieu.Size = new global::System.Drawing.Size(118, 20);
			this.dtNgaylapphieu.TabIndex = 0;
			this.label8.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.label8.Location = new global::System.Drawing.Point(41, 44);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(67, 16);
			this.label8.TabIndex = 265;
			this.label8.Text = "Ngày điều trị";
			this.groupBox2.Controls.Add(this.grdDichvuSaochep);
			this.groupBox2.Controls.Add(this.panel3);
			this.groupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new global::System.Drawing.Point(0, 175);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(681, 507);
			this.groupBox2.TabIndex = 3;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thông tin chi tiết";
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdDichvuSaochep_DesignTimeLayout.LayoutString");
			this.grdDichvuSaochep.DesignTimeLayout = gridEXLayout2;
			this.grdDichvuSaochep.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDichvuSaochep.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdDichvuSaochep.GroupByBoxVisible = false;
			this.grdDichvuSaochep.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdDichvuSaochep.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Red;
			this.grdDichvuSaochep.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.grdDichvuSaochep.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdDichvuSaochep.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDichvuSaochep.Location = new global::System.Drawing.Point(3, 52);
			this.grdDichvuSaochep.Name = "grdDichvuSaochep";
			this.grdDichvuSaochep.RecordNavigator = true;
			this.grdDichvuSaochep.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDichvuSaochep.Size = new global::System.Drawing.Size(675, 452);
			this.grdDichvuSaochep.TabIndex = 5;
			this.grdDichvuSaochep.TabStop = false;
			this.grdDichvuSaochep.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDichvuSaochep.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.grdDichvuSaochep.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdDichvuSaochep.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDichvuSaochep.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel3.Controls.Add(this.chkchedotheodoi);
			this.panel3.Controls.Add(this.chkYlenh);
			this.panel3.Controls.Add(this.chkVatTu);
			this.panel3.Controls.Add(this.chkThuoc);
			this.panel3.Controls.Add(this.chkCLS);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(3, 16);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(675, 36);
			this.panel3.TabIndex = 6;
			this.chkchedotheodoi.AutoSize = true;
			this.chkchedotheodoi.Checked = true;
			this.chkchedotheodoi.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkchedotheodoi.Location = new global::System.Drawing.Point(352, 10);
			this.chkchedotheodoi.Name = "chkchedotheodoi";
			this.chkchedotheodoi.Size = new global::System.Drawing.Size(102, 17);
			this.chkchedotheodoi.TabIndex = 4;
			this.chkchedotheodoi.Text = "Chế độ theo dõi";
			this.chkchedotheodoi.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.chkchedotheodoi.UseVisualStyleBackColor = true;
			this.chkYlenh.AutoSize = true;
			this.chkYlenh.Location = new global::System.Drawing.Point(278, 10);
			this.chkYlenh.Name = "chkYlenh";
			this.chkYlenh.Size = new global::System.Drawing.Size(56, 17);
			this.chkYlenh.TabIndex = 3;
			this.chkYlenh.Text = "Y lệnh";
			this.chkYlenh.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.chkYlenh.UseVisualStyleBackColor = true;
			this.chkVatTu.AutoSize = true;
			this.chkVatTu.Checked = true;
			this.chkVatTu.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkVatTu.Location = new global::System.Drawing.Point(209, 10);
			this.chkVatTu.Name = "chkVatTu";
			this.chkVatTu.Size = new global::System.Drawing.Size(54, 17);
			this.chkVatTu.TabIndex = 2;
			this.chkVatTu.Text = "Vật tư";
			this.chkVatTu.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.chkVatTu.UseVisualStyleBackColor = true;
			this.chkThuoc.AutoSize = true;
			this.chkThuoc.Checked = true;
			this.chkThuoc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThuoc.Location = new global::System.Drawing.Point(62, 10);
			this.chkThuoc.Name = "chkThuoc";
			this.chkThuoc.Size = new global::System.Drawing.Size(127, 17);
			this.chkThuoc.TabIndex = 1;
			this.chkThuoc.Text = "Thuốc và dịch truyền";
			this.chkThuoc.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.chkThuoc.UseVisualStyleBackColor = true;
			this.chkCLS.AutoSize = true;
			this.chkCLS.Checked = true;
			this.chkCLS.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkCLS.Location = new global::System.Drawing.Point(6, 10);
			this.chkCLS.Name = "chkCLS";
			this.chkCLS.Size = new global::System.Drawing.Size(46, 17);
			this.chkCLS.TabIndex = 0;
			this.chkCLS.Text = "CLS";
			this.chkCLS.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.chkCLS.UseVisualStyleBackColor = true;
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Controls.Add(this.cmdSaoChepPhieu);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 682);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(681, 48);
			this.uiGroupBox1.TabIndex = 2;
			this.uiGroupBox1.Text = "Chức năng";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(546, 10);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 32);
			this.cmdExit.TabIndex = 21;
			this.cmdExit.Text = "Thoát";
			this.toolTip1.SetToolTip(this.cmdExit, "Phím tắt : ESC");
			this.cmdSaoChepPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaoChepPhieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaoChepPhieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaoChepPhieu.Image");
			this.cmdSaoChepPhieu.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaoChepPhieu.Location = new global::System.Drawing.Point(430, 10);
			this.cmdSaoChepPhieu.Name = "cmdSaoChepPhieu";
			this.cmdSaoChepPhieu.Size = new global::System.Drawing.Size(110, 32);
			this.cmdSaoChepPhieu.TabIndex = 20;
			this.cmdSaoChepPhieu.Text = "Sao chép";
			this.toolTip1.SetToolTip(this.cmdSaoChepPhieu, "Phím tắt: Ctrl+S");
			this.groupBox1.Controls.Add(this.grdPhieudieutrigoc);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(681, 175);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin phiếu";
			this.grdPhieudieutrigoc.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin phiếu điều trị</FilterRowInfoText></LocalizableData>";
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdPhieudieutrigoc_DesignTimeLayout.LayoutString");
			this.grdPhieudieutrigoc.DesignTimeLayout = gridEXLayout3;
			this.grdPhieudieutrigoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieudieutrigoc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdPhieudieutrigoc.GroupByBoxVisible = false;
			this.grdPhieudieutrigoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieudieutrigoc.Location = new global::System.Drawing.Point(3, 16);
			this.grdPhieudieutrigoc.Name = "grdPhieudieutrigoc";
			this.grdPhieudieutrigoc.NewRowPosition = global::Janus.Windows.GridEX.NewRowPosition.BottomRow;
			this.grdPhieudieutrigoc.RecordNavigator = true;
			this.grdPhieudieutrigoc.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieudieutrigoc.Size = new global::System.Drawing.Size(675, 156);
			this.grdPhieudieutrigoc.TabIndex = 4;
			this.grdPhieudieutrigoc.TabStop = false;
			this.grdPhieudieutrigoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.splitContainer1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Saochep_phieudieutri";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Sao chép phiếu điều trị";
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpNgayDieuTri).EndInit();
			this.grpNgayDieuTri.ResumeLayout(false);
			this.grpNgayDieuTri.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdNgaysaochep).EndInit();
			this.PhieuDieuTri.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.dtSaoChepNgay).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDichvuSaochep).EndInit();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieudieutrigoc).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002323 RID: 8995
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002324 RID: 8996
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04002325 RID: 8997
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002326 RID: 8998
		private global::Janus.Windows.EditControls.UIGroupBox grpNgayDieuTri;

		// Token: 0x04002327 RID: 8999
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgaylapphieu;

		// Token: 0x04002328 RID: 9000
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002329 RID: 9001
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400232A RID: 9002
		private global::Janus.Windows.GridEX.GridEX grdPhieudieutrigoc;

		// Token: 0x0400232B RID: 9003
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x0400232C RID: 9004
		private global::Janus.Windows.GridEX.GridEX grdDichvuSaochep;

		// Token: 0x0400232D RID: 9005
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400232E RID: 9006
		private global::System.Windows.Forms.CheckBox chkVatTu;

		// Token: 0x0400232F RID: 9007
		private global::System.Windows.Forms.CheckBox chkThuoc;

		// Token: 0x04002330 RID: 9008
		private global::System.Windows.Forms.CheckBox chkCLS;

		// Token: 0x04002331 RID: 9009
		private global::System.Windows.Forms.CheckBox chkViewAll;

		// Token: 0x04002332 RID: 9010
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002333 RID: 9011
		private global::Janus.Windows.Schedule.Calendar dtSaoChepNgay;

		// Token: 0x04002334 RID: 9012
		private global::Janus.Windows.GridEX.GridEX grdNgaysaochep;

		// Token: 0x04002335 RID: 9013
		private global::System.Windows.Forms.ContextMenuStrip PhieuDieuTri;

		// Token: 0x04002336 RID: 9014
		private global::System.Windows.Forms.ToolStripMenuItem cmdPhieuDieuTri;

		// Token: 0x04002337 RID: 9015
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002338 RID: 9016
		private global::System.Windows.Forms.CheckBox chkchedotheodoi;

		// Token: 0x04002339 RID: 9017
		private global::System.Windows.Forms.CheckBox chkYlenh;

		// Token: 0x0400233A RID: 9018
		private global::Janus.Windows.EditControls.UIButton cmdAddNgay;

		// Token: 0x0400233B RID: 9019
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400233C RID: 9020
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400233D RID: 9021
		private global::Janus.Windows.EditControls.UIButton cmdSaoChepPhieu;

		// Token: 0x0400233E RID: 9022
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x0400233F RID: 9023
		private global::System.Windows.Forms.ComboBox cboKhoanoitru;

		// Token: 0x04002340 RID: 9024
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04002341 RID: 9025
		private global::System.Windows.Forms.ComboBox cboKhoaHientai;

		// Token: 0x04002342 RID: 9026
		private global::System.Windows.Forms.Label label2;
	}
}
