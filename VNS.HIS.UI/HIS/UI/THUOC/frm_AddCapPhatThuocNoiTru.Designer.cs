namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B2 RID: 178
	public partial class frm_AddCapPhatThuocNoiTru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000EB1 RID: 3761 RVA: 0x001CC04C File Offset: 0x001CA24C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x001CC084 File Offset: 0x001CA284
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_AddCapPhatThuocNoiTru));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.optPhieulinhVT = new global::System.Windows.Forms.RadioButton();
			this.optPhieulinhthuoc = new global::System.Windows.Forms.RadioButton();
			this.cboKhoxuat = new global::System.Windows.Forms.ComboBox();
			this.lblKhoxuat = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.pnlLoaiphieu = new global::System.Windows.Forms.Panel();
			this.optLinhBoSung = new global::System.Windows.Forms.RadioButton();
			this.optLinhThuong = new global::System.Windows.Forms.RadioButton();
			this.cboStaff = new global::System.Windows.Forms.ComboBox();
			this.cboDepartment = new global::System.Windows.Forms.ComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.dtDenNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtTuNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkCheck = new global::System.Windows.Forms.CheckBox();
			this.cmdOK = new global::Janus.Windows.EditControls.UIButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintDetail = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.tabViewData = new global::Janus.Windows.UI.Tab.UITab();
			this.tabPresList = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox5 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPres = new global::Janus.Windows.GridEX.GridEX();
			this.grbFilter = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkDaochon = new global::System.Windows.Forms.CheckBox();
			this.chkCheckAll = new global::System.Windows.Forms.CheckBox();
			this.cboStatus = new global::System.Windows.Forms.ComboBox();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdTongHop = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel1.SuspendLayout();
			this.pnlLoaiphieu.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabViewData).BeginInit();
			this.tabViewData.SuspendLayout();
			this.tabPresList.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).BeginInit();
			this.uiGroupBox5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grbFilter).BeginInit();
			this.grbFilter.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdTongHop).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.panel1);
			this.uiGroupBox1.Controls.Add(this.cboKhoxuat);
			this.uiGroupBox1.Controls.Add(this.lblKhoxuat);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.pnlLoaiphieu);
			this.uiGroupBox1.Controls.Add(this.cboStaff);
			this.uiGroupBox1.Controls.Add(this.cboDepartment);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.dtDenNgay);
			this.uiGroupBox1.Controls.Add(this.dtTuNgay);
			this.uiGroupBox1.Controls.Add(this.chkCheck);
			this.uiGroupBox1.Controls.Add(this.cmdOK);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.dtpInputDate);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 107);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Tìm kiếm đơn thuốc tạo phiếu tổng hợp lĩnh thuốc nội trú";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(497, 18);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(70, 16);
			this.label8.TabIndex = 54;
			this.label8.Text = "Loại phiếu";
			this.label8.Visible = false;
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.optPhieulinhVT);
			this.panel1.Controls.Add(this.optPhieulinhthuoc);
			this.panel1.Location = new global::System.Drawing.Point(574, 11);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(10, 25);
			this.panel1.TabIndex = 53;
			this.panel1.Visible = false;
			this.optPhieulinhVT.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.optPhieulinhVT.Location = new global::System.Drawing.Point(-109, 0);
			this.optPhieulinhVT.Name = "optPhieulinhVT";
			this.optPhieulinhVT.Size = new global::System.Drawing.Size(117, 23);
			this.optPhieulinhVT.TabIndex = 31;
			this.optPhieulinhVT.Text = "Phiếu vật tư";
			this.toolTip1.SetToolTip(this.optPhieulinhVT, "Chọn mục này nếu muốn lĩnh vật tư tiêu hao");
			this.optPhieulinhVT.UseVisualStyleBackColor = true;
			this.optPhieulinhthuoc.AutoSize = true;
			this.optPhieulinhthuoc.Checked = true;
			this.optPhieulinhthuoc.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.optPhieulinhthuoc.Location = new global::System.Drawing.Point(0, 0);
			this.optPhieulinhthuoc.Name = "optPhieulinhthuoc";
			this.optPhieulinhthuoc.Size = new global::System.Drawing.Size(120, 23);
			this.optPhieulinhthuoc.TabIndex = 30;
			this.optPhieulinhthuoc.TabStop = true;
			this.optPhieulinhthuoc.Text = "Phiếu lĩnh thuốc";
			this.toolTip1.SetToolTip(this.optPhieulinhthuoc, "Chọn mục này nếu muốn lĩnh thuốc");
			this.optPhieulinhthuoc.UseVisualStyleBackColor = true;
			this.cboKhoxuat.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKhoxuat.FormattingEnabled = true;
			this.cboKhoxuat.Location = new global::System.Drawing.Point(598, 77);
			this.cboKhoxuat.Name = "cboKhoxuat";
			this.cboKhoxuat.Size = new global::System.Drawing.Size(240, 24);
			this.cboKhoxuat.TabIndex = 52;
			this.lblKhoxuat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblKhoxuat.AutoSize = true;
			this.lblKhoxuat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoxuat.Location = new global::System.Drawing.Point(501, 80);
			this.lblKhoxuat.Name = "lblKhoxuat";
			this.lblKhoxuat.Size = new global::System.Drawing.Size(75, 16);
			this.lblKhoxuat.TabIndex = 51;
			this.lblKhoxuat.Text = "Kho thuốc";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(497, 52);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(70, 16);
			this.label7.TabIndex = 33;
			this.label7.Text = "Loại phiếu";
			this.pnlLoaiphieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlLoaiphieu.Controls.Add(this.optLinhBoSung);
			this.pnlLoaiphieu.Controls.Add(this.optLinhThuong);
			this.pnlLoaiphieu.Location = new global::System.Drawing.Point(598, 46);
			this.pnlLoaiphieu.Name = "pnlLoaiphieu";
			this.pnlLoaiphieu.Size = new global::System.Drawing.Size(240, 25);
			this.pnlLoaiphieu.TabIndex = 32;
			this.optLinhBoSung.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.optLinhBoSung.Location = new global::System.Drawing.Point(121, 0);
			this.optLinhBoSung.Name = "optLinhBoSung";
			this.optLinhBoSung.Size = new global::System.Drawing.Size(117, 23);
			this.optLinhBoSung.TabIndex = 30;
			this.optLinhBoSung.Text = "Lĩnh bổ sung";
			this.toolTip1.SetToolTip(this.optLinhBoSung, "Chọn mục này nếu muốn tìm kiếm các đơn thuốc bổ sung");
			this.optLinhBoSung.UseVisualStyleBackColor = true;
			this.optLinhThuong.AutoSize = true;
			this.optLinhThuong.Checked = true;
			this.optLinhThuong.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.optLinhThuong.Location = new global::System.Drawing.Point(0, 0);
			this.optLinhThuong.Name = "optLinhThuong";
			this.optLinhThuong.Size = new global::System.Drawing.Size(95, 23);
			this.optLinhThuong.TabIndex = 29;
			this.optLinhThuong.TabStop = true;
			this.optLinhThuong.Text = "Lĩnh thường";
			this.toolTip1.SetToolTip(this.optLinhThuong, "Chọn mục này nếu là lĩnh các đơn thuốc thường");
			this.optLinhThuong.UseVisualStyleBackColor = true;
			this.cboStaff.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStaff.Enabled = false;
			this.cboStaff.FormattingEnabled = true;
			this.cboStaff.Location = new global::System.Drawing.Point(343, 47);
			this.cboStaff.Name = "cboStaff";
			this.cboStaff.Size = new global::System.Drawing.Size(146, 24);
			this.cboStaff.TabIndex = 14;
			this.cboDepartment.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDepartment.Enabled = false;
			this.cboDepartment.FormattingEnabled = true;
			this.cboDepartment.Location = new global::System.Drawing.Point(119, 77);
			this.cboDepartment.Name = "cboDepartment";
			this.cboDepartment.Size = new global::System.Drawing.Size(370, 24);
			this.cboDepartment.TabIndex = 13;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(271, 25);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(65, 16);
			this.label6.TabIndex = 12;
			this.label6.Text = "Đến ngày";
			this.dtDenNgay.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 2, 1, 0, 0, 0, 0);
			this.dtDenNgay.DropDownCalendar.Name = "";
			this.dtDenNgay.Location = new global::System.Drawing.Point(343, 21);
			this.dtDenNgay.Name = "dtDenNgay";
			this.dtDenNgay.Size = new global::System.Drawing.Size(146, 22);
			this.dtDenNgay.TabIndex = 5;
			this.toolTip1.SetToolTip(this.dtDenNgay, "Ngày kê đơn đến");
			this.dtDenNgay.Value = new global::System.DateTime(2012, 4, 19, 0, 0, 0, 0);
			this.dtTuNgay.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 2, 1, 0, 0, 0, 0);
			this.dtTuNgay.DropDownCalendar.Name = "";
			this.dtTuNgay.Location = new global::System.Drawing.Point(119, 21);
			this.dtTuNgay.Name = "dtTuNgay";
			this.dtTuNgay.Size = new global::System.Drawing.Size(146, 22);
			this.dtTuNgay.TabIndex = 4;
			this.toolTip1.SetToolTip(this.dtTuNgay, "Ngày kê đơn từ");
			this.dtTuNgay.Value = new global::System.DateTime(2012, 4, 19, 0, 0, 0, 0);
			this.chkCheck.AutoSize = true;
			this.chkCheck.Checked = true;
			this.chkCheck.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkCheck.Location = new global::System.Drawing.Point(20, 25);
			this.chkCheck.Name = "chkCheck";
			this.chkCheck.Size = new global::System.Drawing.Size(76, 20);
			this.chkCheck.TabIndex = 9;
			this.chkCheck.Text = "Từ ngày";
			this.chkCheck.UseVisualStyleBackColor = true;
			this.cmdOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdOK.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdOK.Image");
			this.cmdOK.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdOK.Location = new global::System.Drawing.Point(848, 17);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(148, 84);
			this.cmdOK.TabIndex = 6;
			this.cmdOK.Text = "Chấp nhận";
			this.cmdOK.ToolTipText = "0";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(37, 80);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(77, 16);
			this.label3.TabIndex = 4;
			this.label3.Text = "Khoa nội trú";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(271, 52);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(66, 16);
			this.label2.TabIndex = 3;
			this.label2.Text = "Người tạo";
			this.dtpInputDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 2, 1, 0, 0, 0, 0);
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.Location = new global::System.Drawing.Point(119, 49);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.Size = new global::System.Drawing.Size(146, 22);
			this.dtpInputDate.TabIndex = 1;
			this.toolTip1.SetToolTip(this.dtpInputDate, "Ngày lập phiếu");
			this.dtpInputDate.Value = new global::System.DateTime(2012, 4, 19, 0, 0, 0, 0);
			this.label1.AutoSize = true;
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(14, 52);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(99, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Ngày tạo phiếu";
			this.label4.AutoSize = true;
			this.label4.ForeColor = global::System.Drawing.Color.Red;
			this.label4.Location = new global::System.Drawing.Point(6, 26);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(92, 16);
			this.label4.TabIndex = 6;
			this.label4.Text = "Tìm đơn thuốc";
			this.uiGroupBox2.Controls.Add(this.label9);
			this.uiGroupBox2.Controls.Add(this.cmdPrint);
			this.uiGroupBox2.Controls.Add(this.cmdPrintDetail);
			this.uiGroupBox2.Controls.Add(this.cmdSave);
			this.uiGroupBox2.Controls.Add(this.cmdExit);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 677);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 53);
			this.uiGroupBox2.TabIndex = 9;
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label9.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label9.Location = new global::System.Drawing.Point(3, 8);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(486, 42);
			this.label9.TabIndex = 9;
			this.label9.Text = "Msg";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(517, 10);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(173, 37);
			this.cmdPrint.TabIndex = 7;
			this.cmdPrint.Text = "Lưu và in(Ctrl+P)";
			this.cmdPrintDetail.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintDetail.Enabled = false;
			this.cmdPrintDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintDetail.Image");
			this.cmdPrintDetail.Location = new global::System.Drawing.Point(516, 10);
			this.cmdPrintDetail.Name = "cmdPrintDetail";
			this.cmdPrintDetail.Size = new global::System.Drawing.Size(174, 37);
			this.cmdPrintDetail.TabIndex = 6;
			this.cmdPrintDetail.Text = "In Phiếu chi tiết (F3)";
			this.cmdPrintDetail.Visible = false;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(700, 11);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(171, 37);
			this.cmdSave.TabIndex = 8;
			this.cmdSave.Text = "Lưu (Ctrl + S)";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(880, 11);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(122, 37);
			this.cmdExit.TabIndex = 4;
			this.cmdExit.Text = "Thoát (Esc)";
			this.tabViewData.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabViewData.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabViewData.Location = new global::System.Drawing.Point(0, 107);
			this.tabViewData.Name = "tabViewData";
			this.tabViewData.Size = new global::System.Drawing.Size(1008, 570);
			this.tabViewData.TabIndex = 10;
			this.tabViewData.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabPresList
			});
			this.tabViewData.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.tabPresList.Controls.Add(this.uiGroupBox5);
			this.tabPresList.Controls.Add(this.uiGroupBox4);
			this.tabPresList.Controls.Add(this.grbFilter);
			this.tabPresList.Controls.Add(this.uiGroupBox3);
			this.tabPresList.Location = new global::System.Drawing.Point(1, 24);
			this.tabPresList.Name = "tabPresList";
			this.tabPresList.Size = new global::System.Drawing.Size(1006, 545);
			this.tabPresList.TabStop = true;
			this.tabPresList.Text = "Danh sách và thông tin đơn thuốc (F1)";
			this.uiGroupBox5.Controls.Add(this.grdPresDetail);
			this.uiGroupBox5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox5.Location = new global::System.Drawing.Point(0, 338);
			this.uiGroupBox5.Name = "uiGroupBox5";
			this.uiGroupBox5.Size = new global::System.Drawing.Size(532, 207);
			this.uiGroupBox5.TabIndex = 12;
			this.uiGroupBox5.Text = "Thông tin chi tiết đơn thuốc";
			this.uiGroupBox5.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdPresDetail.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPresDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(3, 18);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RecordNavigator = true;
			this.grdPresDetail.Size = new global::System.Drawing.Size(526, 186);
			this.grdPresDetail.TabIndex = 459;
			this.grdPresDetail.TabStop = false;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UpdateMode = global::Janus.Windows.GridEX.UpdateMode.CellUpdate;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox4.Controls.Add(this.grdPres);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 57);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(532, 281);
			this.uiGroupBox4.TabIndex = 11;
			this.uiGroupBox4.Text = "Thông tin đơn thuốc";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdPres.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPres_DesignTimeLayout.LayoutString");
			this.grdPres.DesignTimeLayout = gridEXLayout2;
			this.grdPres.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPres.DynamicFiltering = true;
			this.grdPres.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPres.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPres.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPres.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdPres.FrozenColumns = 1;
			this.grdPres.GroupByBoxVisible = false;
			this.grdPres.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPres.Location = new global::System.Drawing.Point(3, 18);
			this.grdPres.Name = "grdPres";
			this.grdPres.RecordNavigator = true;
			this.grdPres.Size = new global::System.Drawing.Size(526, 260);
			this.grdPres.TabIndex = 1;
			this.grdPres.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grbFilter.Controls.Add(this.chkDaochon);
			this.grbFilter.Controls.Add(this.chkCheckAll);
			this.grbFilter.Controls.Add(this.cboStatus);
			this.grbFilter.Controls.Add(this.label4);
			this.grbFilter.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grbFilter.Location = new global::System.Drawing.Point(0, 0);
			this.grbFilter.Name = "grbFilter";
			this.grbFilter.Size = new global::System.Drawing.Size(532, 57);
			this.grbFilter.TabIndex = 10;
			this.grbFilter.Text = "Lọc thông tin";
			this.grbFilter.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkDaochon.AutoSize = true;
			this.chkDaochon.Location = new global::System.Drawing.Point(424, 23);
			this.chkDaochon.Name = "chkDaochon";
			this.chkDaochon.Size = new global::System.Drawing.Size(84, 20);
			this.chkDaochon.TabIndex = 17;
			this.chkDaochon.Text = "Đảo chọn";
			this.chkDaochon.UseVisualStyleBackColor = true;
			this.chkCheckAll.AutoSize = true;
			this.chkCheckAll.Location = new global::System.Drawing.Point(325, 22);
			this.chkCheckAll.Name = "chkCheckAll";
			this.chkCheckAll.Size = new global::System.Drawing.Size(93, 20);
			this.chkCheckAll.TabIndex = 16;
			this.chkCheckAll.Text = "Chọn tất cả";
			this.chkCheckAll.UseVisualStyleBackColor = true;
			this.cboStatus.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStatus.FormattingEnabled = true;
			this.cboStatus.Items.AddRange(new object[]
			{
				"Chưa tổng hợp",
				"Đã tổng hợp",
				"Tất cả"
			});
			this.cboStatus.Location = new global::System.Drawing.Point(118, 21);
			this.cboStatus.Name = "cboStatus";
			this.cboStatus.Size = new global::System.Drawing.Size(184, 24);
			this.cboStatus.TabIndex = 15;
			this.uiGroupBox3.Controls.Add(this.grdTongHop);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(532, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(474, 545);
			this.uiGroupBox3.TabIndex = 7;
			this.uiGroupBox3.Text = "Thông tin tổng hợp thuốc";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdTongHop_DesignTimeLayout.LayoutString");
			this.grdTongHop.DesignTimeLayout = gridEXLayout3;
			this.grdTongHop.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdTongHop.DynamicFiltering = true;
			this.grdTongHop.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdTongHop.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdTongHop.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdTongHop.FrozenColumns = 3;
			this.grdTongHop.GroupByBoxVisible = false;
			this.grdTongHop.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdTongHop.Location = new global::System.Drawing.Point(3, 18);
			this.grdTongHop.Name = "grdTongHop";
			this.grdTongHop.RecordNavigator = true;
			this.grdTongHop.Size = new global::System.Drawing.Size(468, 524);
			this.grdTongHop.TabIndex = 1;
			this.grdTongHop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.tabViewData);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_AddCapPhatThuocNoiTru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "TẠO PHIẾU ĐỂ NGHỊ CẤP PHÁT THUỐC NỘI TRÚ";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.pnlLoaiphieu.ResumeLayout(false);
			this.pnlLoaiphieu.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabViewData).EndInit();
			this.tabViewData.ResumeLayout(false);
			this.tabPresList.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).EndInit();
			this.uiGroupBox5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grbFilter).EndInit();
			this.grbFilter.ResumeLayout(false);
			this.grbFilter.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdTongHop).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040018CA RID: 6346
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040018CB RID: 6347
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040018CC RID: 6348
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040018CD RID: 6349
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040018CE RID: 6350
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040018CF RID: 6351
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x040018D0 RID: 6352
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040018D1 RID: 6353
		private global::Janus.Windows.EditControls.UIButton cmdOK;

		// Token: 0x040018D2 RID: 6354
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040018D3 RID: 6355
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x040018D4 RID: 6356
		private global::Janus.Windows.EditControls.UIButton cmdPrintDetail;

		// Token: 0x040018D5 RID: 6357
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040018D6 RID: 6358
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040018D7 RID: 6359
		private global::Janus.Windows.UI.Tab.UITab tabViewData;

		// Token: 0x040018D8 RID: 6360
		private global::Janus.Windows.UI.Tab.UITabPage tabPresList;

		// Token: 0x040018D9 RID: 6361
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x040018DA RID: 6362
		private global::Janus.Windows.GridEX.GridEX grdTongHop;

		// Token: 0x040018DB RID: 6363
		private global::Janus.Windows.EditControls.UIGroupBox grbFilter;

		// Token: 0x040018DC RID: 6364
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox5;

		// Token: 0x040018DD RID: 6365
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040018DE RID: 6366
		private global::Janus.Windows.GridEX.GridEX grdPres;

		// Token: 0x040018DF RID: 6367
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040018E0 RID: 6368
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtDenNgay;

		// Token: 0x040018E1 RID: 6369
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtTuNgay;

		// Token: 0x040018E2 RID: 6370
		private global::System.Windows.Forms.CheckBox chkCheck;

		// Token: 0x040018E3 RID: 6371
		private global::System.Windows.Forms.ComboBox cboDepartment;

		// Token: 0x040018E4 RID: 6372
		private global::System.Windows.Forms.ComboBox cboStaff;

		// Token: 0x040018E5 RID: 6373
		private global::System.Windows.Forms.ComboBox cboStatus;

		// Token: 0x040018E6 RID: 6374
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040018E7 RID: 6375
		private global::System.Windows.Forms.Panel pnlLoaiphieu;

		// Token: 0x040018E8 RID: 6376
		private global::System.Windows.Forms.RadioButton optLinhBoSung;

		// Token: 0x040018E9 RID: 6377
		private global::System.Windows.Forms.RadioButton optLinhThuong;

		// Token: 0x040018EA RID: 6378
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040018EB RID: 6379
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040018EC RID: 6380
		private global::System.Windows.Forms.RadioButton optPhieulinhthuoc;

		// Token: 0x040018ED RID: 6381
		private global::System.Windows.Forms.ComboBox cboKhoxuat;

		// Token: 0x040018EE RID: 6382
		private global::System.Windows.Forms.Label lblKhoxuat;

		// Token: 0x040018EF RID: 6383
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040018F0 RID: 6384
		private global::System.Windows.Forms.RadioButton optPhieulinhVT;

		// Token: 0x040018F1 RID: 6385
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040018F2 RID: 6386
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x040018F3 RID: 6387
		private global::System.Windows.Forms.CheckBox chkDaochon;

		// Token: 0x040018F4 RID: 6388
		private global::System.Windows.Forms.CheckBox chkCheckAll;
	}
}
