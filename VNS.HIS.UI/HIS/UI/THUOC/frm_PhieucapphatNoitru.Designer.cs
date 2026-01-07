namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B4 RID: 180
	public partial class frm_PhieucapphatNoitru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000EDF RID: 3807 RVA: 0x001CFD70 File Offset: 0x001CDF70
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x001CFDA8 File Offset: 0x001CDFA8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieucapphatNoitru));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdInsert = new global::System.Windows.Forms.ToolStripButton();
			this.cmdUpdate = new global::System.Windows.Forms.ToolStripButton();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCheck = new global::System.Windows.Forms.ToolStripButton();
			this.cmdConfirm = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCancelConfirm = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.cmdInsotamtra = new global::System.Windows.Forms.ToolStripButton();
			this.cmdBenhnhanLinhthuoc = new global::System.Windows.Forms.ToolStripButton();
			this.cmdConfig = new global::System.Windows.Forms.ToolStripButton();
			this.cmdClose = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtID_CAPPHAT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.optLinhBoSung = new global::System.Windows.Forms.RadioButton();
			this.optLinhThuong = new global::System.Windows.Forms.RadioButton();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboStatus = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.dtpToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboStaff = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboDepartment = new global::Janus.Windows.EditControls.UIComboBox();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdDrugList = new global::Janus.Windows.GridEX.GridEX();
			this.pnlPhatthuoc = new global::System.Windows.Forms.Panel();
			this.cmdPhatThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.label9 = new global::System.Windows.Forms.Label();
			this.dtNgayPhatThuoc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblKhoxuat = new global::System.Windows.Forms.Label();
			this.cboKhoxuat = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdHuyDonThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel4.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDrugList).BeginInit();
			this.pnlPhatthuoc.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Font = new global::System.Drawing.Font("MS Reference Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.ImageScalingSize = new global::System.Drawing.Size(32, 32);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdInsert,
				this.cmdUpdate,
				this.cmdDelete,
				this.cmdCheck,
				this.cmdConfirm,
				this.cmdCancelConfirm,
				this.toolStripSeparator1,
				this.cmdPrint,
				this.cmdInsotamtra,
				this.cmdBenhnhanLinhthuoc,
				this.cmdConfig,
				this.cmdClose
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1008, 39);
			this.sysColor.TabIndex = 2;
			this.sysColor.Text = "toolStrip1";
			this.cmdInsert.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsert.Image");
			this.cmdInsert.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(110, 36);
			this.cmdInsert.Text = "Thêm phiếu";
			this.cmdInsert.ToolTipText = "Thêm mới biên bản thanh lý thuốc";
			this.cmdInsert.Click += new global::System.EventHandler(this.cmdInsert_Click);
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(100, 36);
			this.cmdUpdate.Text = "Sửa phiếu";
			this.cmdUpdate.ToolTipText = "Cập nhật phiếu nhập";
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(100, 36);
			this.cmdDelete.Text = "Xóa phiếu";
			this.cmdDelete.ToolTipText = "Xóa phiếu nhập";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.cmdCheck.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCheck.Image");
			this.cmdCheck.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCheck.Name = "cmdCheck";
			this.cmdCheck.Size = new global::System.Drawing.Size(127, 36);
			this.cmdCheck.Text = "Kiểm tra thuốc";
			this.cmdCheck.Click += new global::System.EventHandler(this.cmdCheck_Click);
			this.cmdConfirm.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfirm.Image");
			this.cmdConfirm.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdConfirm.Name = "cmdConfirm";
			this.cmdConfirm.Size = new global::System.Drawing.Size(96, 36);
			this.cmdConfirm.Text = "Xác nhận";
			this.cmdConfirm.Click += new global::System.EventHandler(this.cmdConfirm_Click);
			this.cmdCancelConfirm.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCancelConfirm.Image");
			this.cmdCancelConfirm.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCancelConfirm.Name = "cmdCancelConfirm";
			this.cmdCancelConfirm.Size = new global::System.Drawing.Size(121, 36);
			this.cmdCancelConfirm.Text = "Hủy xác nhận";
			this.cmdCancelConfirm.ToolTipText = "Hủy cấp phát thuốc theo phiếu";
			this.cmdCancelConfirm.Click += new global::System.EventHandler(this.cmdCancelConfirm_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(90, 36);
			this.cmdPrint.Text = "In phiếu";
			this.cmdPrint.ToolTipText = "In phiếu nhập";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.cmdInsotamtra.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsotamtra.Image");
			this.cmdInsotamtra.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInsotamtra.Name = "cmdInsotamtra";
			this.cmdInsotamtra.Size = new global::System.Drawing.Size(118, 36);
			this.cmdInsotamtra.Text = "In sổ tam tra";
			this.cmdBenhnhanLinhthuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBenhnhanLinhthuoc.Image");
			this.cmdBenhnhanLinhthuoc.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdBenhnhanLinhthuoc.Name = "cmdBenhnhanLinhthuoc";
			this.cmdBenhnhanLinhthuoc.Size = new global::System.Drawing.Size(192, 36);
			this.cmdBenhnhanLinhthuoc.Text = "Phát thuốc cho Bệnh nhân";
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(94, 36);
			this.cmdConfig.Text = "Cấu hình";
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(108, 36);
			this.cmdClose.Text = "Thoát (Esc)";
			this.cmdClose.ToolTipText = "Thoát chức năng";
			this.cmdClose.Click += new global::System.EventHandler(this.cmdClose_Click);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.txtID_CAPPHAT);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.panel4);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboStatus);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Controls.Add(this.dtpToDate);
			this.uiGroupBox1.Controls.Add(this.dtpFromDate);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboStaff);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.cboDepartment);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 80);
			this.uiGroupBox1.TabIndex = 3;
			this.uiGroupBox1.Text = "Thông tin tìm kiếm";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(43, 23);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(51, 15);
			this.label7.TabIndex = 33;
			this.label7.Text = "Id phiếu";
			this.txtID_CAPPHAT.BackColor = global::System.Drawing.Color.White;
			this.txtID_CAPPHAT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtID_CAPPHAT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID_CAPPHAT.Location = new global::System.Drawing.Point(120, 20);
			this.txtID_CAPPHAT.Name = "txtID_CAPPHAT";
			this.txtID_CAPPHAT.Numeric = true;
			this.txtID_CAPPHAT.Size = new global::System.Drawing.Size(128, 23);
			this.txtID_CAPPHAT.TabIndex = 32;
			this.txtID_CAPPHAT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(502, 54);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(65, 15);
			this.label6.TabIndex = 31;
			this.label6.Text = "Loại phiếu";
			this.panel4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel4.Controls.Add(this.optLinhBoSung);
			this.panel4.Controls.Add(this.optLinhThuong);
			this.panel4.Location = new global::System.Drawing.Point(579, 44);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(242, 30);
			this.panel4.TabIndex = 30;
			this.optLinhBoSung.AutoSize = true;
			this.optLinhBoSung.Location = new global::System.Drawing.Point(116, 5);
			this.optLinhBoSung.Name = "optLinhBoSung";
			this.optLinhBoSung.Size = new global::System.Drawing.Size(97, 19);
			this.optLinhBoSung.TabIndex = 30;
			this.optLinhBoSung.Text = "Lĩnh bổ sung";
			this.optLinhBoSung.UseVisualStyleBackColor = true;
			this.optLinhThuong.AutoSize = true;
			this.optLinhThuong.Checked = true;
			this.optLinhThuong.Location = new global::System.Drawing.Point(6, 5);
			this.optLinhThuong.Name = "optLinhThuong";
			this.optLinhThuong.Size = new global::System.Drawing.Size(92, 19);
			this.optLinhThuong.TabIndex = 29;
			this.optLinhThuong.TabStop = true;
			this.optLinhThuong.Text = "Lĩnh thường";
			this.optLinhThuong.UseVisualStyleBackColor = true;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(19, 45);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(77, 23);
			this.chkByDate.TabIndex = 12;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(759, 23);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(62, 15);
			this.label5.TabIndex = 11;
			this.label5.Text = "Trạng thái";
			this.cboStatus.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboStatus.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Chưa cấp phát";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Đã cấp phát";
			uicomboBoxItem3.Value = 1;
			this.cboStatus.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboStatus.Location = new global::System.Drawing.Point(833, 21);
			this.cboStatus.Name = "cboStatus";
			this.cboStatus.Size = new global::System.Drawing.Size(166, 21);
			this.cboStatus.TabIndex = 3;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(507, 23);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(62, 15);
			this.label4.TabIndex = 9;
			this.label4.Text = "Người tạo";
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(833, 45);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(166, 30);
			this.cmdTimKiem.TabIndex = 6;
			this.cmdTimKiem.Text = "Tìm kiếm (F3)";
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.Location = new global::System.Drawing.Point(315, 48);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new global::System.Drawing.Size(166, 21);
			this.dtpToDate.TabIndex = 5;
			this.dtpToDate.ValueChanged += new global::System.EventHandler(this.dtpToDate_ValueChanged);
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.Location = new global::System.Drawing.Point(120, 49);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new global::System.Drawing.Size(128, 21);
			this.dtpFromDate.TabIndex = 4;
			this.dtpFromDate.ValueChanged += new global::System.EventHandler(this.dtpFromDate_ValueChanged);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(254, 53);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(59, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Đến ngày";
			this.cboStaff.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboStaff.Location = new global::System.Drawing.Point(579, 21);
			this.cboStaff.Name = "cboStaff";
			this.cboStaff.Size = new global::System.Drawing.Size(166, 21);
			this.cboStaff.TabIndex = 2;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(254, 23);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(36, 15);
			this.label1.TabIndex = 2;
			this.label1.Text = "Khoa";
			this.cboDepartment.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDepartment.Location = new global::System.Drawing.Point(315, 19);
			this.cboDepartment.Name = "cboDepartment";
			this.cboDepartment.Size = new global::System.Drawing.Size(166, 21);
			this.cboDepartment.TabIndex = 1;
			this.cboDepartment.SelectedIndexChanged += new global::System.EventHandler(this.cboDepartment_SelectedIndexChanged);
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 708);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(1008, 22);
			this.statusStrip1.TabIndex = 10;
			this.statusStrip1.Text = "statusStrip1";
			this.panel1.Controls.Add(this.uiGroupBox3);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(573, 119);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(435, 589);
			this.panel1.TabIndex = 11;
			this.uiGroupBox3.Controls.Add(this.grdDrugList);
			this.uiGroupBox3.Controls.Add(this.pnlPhatthuoc);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(435, 589);
			this.uiGroupBox3.TabIndex = 8;
			this.uiGroupBox3.Text = "Chi tiết thuốc theo phiếu";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdDrugList_DesignTimeLayout.LayoutString");
			this.grdDrugList.DesignTimeLayout = gridEXLayout;
			this.grdDrugList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDrugList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDrugList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdDrugList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDrugList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.grdDrugList.GroupByBoxVisible = false;
			this.grdDrugList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdDrugList.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdDrugList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDrugList.Location = new global::System.Drawing.Point(3, 83);
			this.grdDrugList.Name = "grdDrugList";
			this.grdDrugList.RecordNavigator = true;
			this.grdDrugList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDrugList.Size = new global::System.Drawing.Size(429, 503);
			this.grdDrugList.TabIndex = 10;
			this.grdDrugList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdDrugList.SelectionChanged += new global::System.EventHandler(this.grdDrugList_SelectionChanged);
			this.pnlPhatthuoc.Controls.Add(this.cmdPhatThuoc);
			this.pnlPhatthuoc.Controls.Add(this.label9);
			this.pnlPhatthuoc.Controls.Add(this.dtNgayPhatThuoc);
			this.pnlPhatthuoc.Controls.Add(this.lblKhoxuat);
			this.pnlPhatthuoc.Controls.Add(this.cboKhoxuat);
			this.pnlPhatthuoc.Controls.Add(this.cmdHuyDonThuoc);
			this.pnlPhatthuoc.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlPhatthuoc.Location = new global::System.Drawing.Point(3, 17);
			this.pnlPhatthuoc.Name = "pnlPhatthuoc";
			this.pnlPhatthuoc.Size = new global::System.Drawing.Size(429, 66);
			this.pnlPhatthuoc.TabIndex = 11;
			this.cmdPhatThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPhatThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPhatThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPhatThuoc.Image");
			this.cmdPhatThuoc.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPhatThuoc.Location = new global::System.Drawing.Point(295, 30);
			this.cmdPhatThuoc.Name = "cmdPhatThuoc";
			this.cmdPhatThuoc.Size = new global::System.Drawing.Size(125, 30);
			this.cmdPhatThuoc.TabIndex = 457;
			this.cmdPhatThuoc.Text = "Phát thuốc";
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(7, 36);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(107, 16);
			this.label9.TabIndex = 456;
			this.label9.Text = "Ngày phát thuốc:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtNgayPhatThuoc.CustomFormat = "dd/MM/yyyy";
			this.dtNgayPhatThuoc.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayPhatThuoc.DropDownCalendar.Name = "";
			this.dtNgayPhatThuoc.Enabled = false;
			this.dtNgayPhatThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayPhatThuoc.Location = new global::System.Drawing.Point(120, 33);
			this.dtNgayPhatThuoc.Name = "dtNgayPhatThuoc";
			this.dtNgayPhatThuoc.ShowUpDown = true;
			this.dtNgayPhatThuoc.Size = new global::System.Drawing.Size(140, 22);
			this.dtNgayPhatThuoc.TabIndex = 455;
			this.lblKhoxuat.Enabled = false;
			this.lblKhoxuat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.lblKhoxuat.Location = new global::System.Drawing.Point(7, 7);
			this.lblKhoxuat.Name = "lblKhoxuat";
			this.lblKhoxuat.Size = new global::System.Drawing.Size(107, 16);
			this.lblKhoxuat.TabIndex = 49;
			this.lblKhoxuat.Text = "Kho xuất";
			this.lblKhoxuat.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoxuat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoxuat.Enabled = false;
			this.cboKhoxuat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold);
			this.cboKhoxuat.Location = new global::System.Drawing.Point(120, 5);
			this.cboKhoxuat.MaxDropDownItems = 15;
			this.cboKhoxuat.Name = "cboKhoxuat";
			this.cboKhoxuat.Size = new global::System.Drawing.Size(300, 21);
			this.cboKhoxuat.TabIndex = 48;
			this.cboKhoxuat.Text = "Kho xuất";
			this.cboKhoxuat.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoxuat_SelectedIndexChanged);
			this.cmdHuyDonThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdHuyDonThuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyDonThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyDonThuoc.Image");
			this.cmdHuyDonThuoc.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuyDonThuoc.Location = new global::System.Drawing.Point(295, 30);
			this.cmdHuyDonThuoc.Name = "cmdHuyDonThuoc";
			this.cmdHuyDonThuoc.Size = new global::System.Drawing.Size(125, 30);
			this.cmdHuyDonThuoc.TabIndex = 458;
			this.cmdHuyDonThuoc.Text = "Hủy phát thuốc";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin </FilterRowInfoText></LocalizableData>";
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(567, 569);
			this.grdList.TabIndex = 8;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.SelectionChanged += new global::System.EventHandler(this.grdList_SelectionChanged);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 119);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(573, 589);
			this.uiGroupBox2.TabIndex = 9;
			this.uiGroupBox2.Text = "Danh sách phiếu tổng hợp thuốc nội trú";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_PhieucapphatNoitru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Quản lý phiếu tổng hợp cấp phát thuốc nội trú";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_PhieucapphatNoitruQ_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_PhieucapphatNoitruQ_KeyDown);
			base.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.frm_PhieucapphatNoitruQ_KeyUp);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDrugList).EndInit();
			this.pnlPhatthuoc.ResumeLayout(false);
			this.pnlPhatthuoc.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040018FF RID: 6399
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001900 RID: 6400
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04001901 RID: 6401
		private global::System.Windows.Forms.ToolStripButton cmdInsert;

		// Token: 0x04001902 RID: 6402
		private global::System.Windows.Forms.ToolStripButton cmdUpdate;

		// Token: 0x04001903 RID: 6403
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04001904 RID: 6404
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04001905 RID: 6405
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04001906 RID: 6406
		private global::System.Windows.Forms.ToolStripButton cmdClose;

		// Token: 0x04001907 RID: 6407
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001908 RID: 6408
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001909 RID: 6409
		private global::Janus.Windows.EditControls.UIComboBox cboStaff;

		// Token: 0x0400190A RID: 6410
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400190B RID: 6411
		private global::Janus.Windows.EditControls.UIComboBox cboDepartment;

		// Token: 0x0400190C RID: 6412
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x0400190D RID: 6413
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpToDate;

		// Token: 0x0400190E RID: 6414
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpFromDate;

		// Token: 0x0400190F RID: 6415
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001910 RID: 6416
		private global::System.Windows.Forms.ToolStripButton cmdConfirm;

		// Token: 0x04001911 RID: 6417
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001912 RID: 6418
		private global::Janus.Windows.EditControls.UIComboBox cboStatus;

		// Token: 0x04001913 RID: 6419
		private global::System.Windows.Forms.ToolStripButton cmdCancelConfirm;

		// Token: 0x04001914 RID: 6420
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001915 RID: 6421
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04001916 RID: 6422
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001917 RID: 6423
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04001918 RID: 6424
		private global::Janus.Windows.GridEX.GridEX grdDrugList;

		// Token: 0x04001919 RID: 6425
		private global::System.Windows.Forms.Panel pnlPhatthuoc;

		// Token: 0x0400191A RID: 6426
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400191B RID: 6427
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400191C RID: 6428
		private global::Janus.Windows.EditControls.UIComboBox cboKhoxuat;

		// Token: 0x0400191D RID: 6429
		private global::System.Windows.Forms.ToolStripButton cmdCheck;

		// Token: 0x0400191E RID: 6430
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400191F RID: 6431
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtID_CAPPHAT;

		// Token: 0x04001920 RID: 6432
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001921 RID: 6433
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04001922 RID: 6434
		private global::System.Windows.Forms.RadioButton optLinhBoSung;

		// Token: 0x04001923 RID: 6435
		private global::System.Windows.Forms.RadioButton optLinhThuong;

		// Token: 0x04001924 RID: 6436
		private global::System.Windows.Forms.Label lblKhoxuat;

		// Token: 0x04001925 RID: 6437
		private global::System.Windows.Forms.ToolStripButton cmdConfig;

		// Token: 0x04001926 RID: 6438
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04001927 RID: 6439
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayPhatThuoc;

		// Token: 0x04001928 RID: 6440
		private global::Janus.Windows.EditControls.UIButton cmdPhatThuoc;

		// Token: 0x04001929 RID: 6441
		private global::Janus.Windows.EditControls.UIButton cmdHuyDonThuoc;

		// Token: 0x0400192A RID: 6442
		private global::System.Windows.Forms.ToolStripButton cmdInsotamtra;

		// Token: 0x0400192B RID: 6443
		private global::System.Windows.Forms.ToolStripButton cmdBenhnhanLinhthuoc;
	}
}
