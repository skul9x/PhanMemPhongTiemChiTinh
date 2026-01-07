namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000012 RID: 18
	public partial class frm_baocaodanhsachbenhnhantheodotuoi : global::System.Windows.Forms.Form
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00019974 File Offset: 0x00017B74
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000199AC File Offset: 0x00017BAC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaodanhsachbenhnhantheodotuoi));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.cboSoSanh = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboEqual = new global::System.Windows.Forms.ComboBox();
			this.txtTuTuoi = new global::System.Windows.Forms.TextBox();
			this.cboGT = new global::Janus.Windows.EditControls.UIComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtDenTuoi = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.chkDoTuoi = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			((global::System.ComponentModel.ISupportInitialize)this.cboSoSanh).BeginInit();
			this.cboSoSanh.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(364, 530);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 9;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(81, 530);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 11;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(3, 534);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(503, 530);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieuXN.TabIndex = 8;
			this.cmdInPhieuXN.Text = "In báo cáo";
			this.cmdInPhieuXN.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieuXN.Click += new global::System.EventHandler(this.cmdInPhieuXN_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(642, 530);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Thoát (Esc)";
			this.printDialog1.UseEXDialog = true;
			this.cboSoSanh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboSoSanh.Controls.Add(this.cboEqual);
			this.cboSoSanh.Controls.Add(this.txtTuTuoi);
			this.cboSoSanh.Controls.Add(this.cboGT);
			this.cboSoSanh.Controls.Add(this.label6);
			this.cboSoSanh.Controls.Add(this.txtDenTuoi);
			this.cboSoSanh.Controls.Add(this.label5);
			this.cboSoSanh.Controls.Add(this.chkDoTuoi);
			this.cboSoSanh.Controls.Add(this.label2);
			this.cboSoSanh.Controls.Add(this.panel1);
			this.cboSoSanh.Controls.Add(this.cboKhoa);
			this.cboSoSanh.Controls.Add(this.label4);
			this.cboSoSanh.Controls.Add(this.cboDoituongKCB);
			this.cboSoSanh.Controls.Add(this.label1);
			this.cboSoSanh.Controls.Add(this.dtToDate);
			this.cboSoSanh.Controls.Add(this.dtFromDate);
			this.cboSoSanh.Controls.Add(this.chkByDate);
			this.cboSoSanh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboSoSanh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cboSoSanh.Image");
			this.cboSoSanh.Location = new global::System.Drawing.Point(0, 59);
			this.cboSoSanh.Name = "cboSoSanh";
			this.cboSoSanh.Size = new global::System.Drawing.Size(784, 465);
			this.cboSoSanh.TabIndex = 116;
			this.cboSoSanh.Text = "Thông tin tìm kiếm";
			this.cboEqual.FormattingEnabled = true;
			this.cboEqual.Items.AddRange(new object[]
			{
				"---- Chọn so sách -----",
				"     Bằng(=)",
				"     Lớn hơn(>=)",
				"     Nhỏ hơn(<=)"
			});
			this.cboEqual.Location = new global::System.Drawing.Point(480, 53);
			this.cboEqual.Name = "cboEqual";
			this.cboEqual.Size = new global::System.Drawing.Size(95, 23);
			this.cboEqual.TabIndex = 124;
			this.cboEqual.Visible = false;
			this.txtTuTuoi.Location = new global::System.Drawing.Point(483, 56);
			this.txtTuTuoi.Name = "txtTuTuoi";
			this.txtTuTuoi.Size = new global::System.Drawing.Size(92, 21);
			this.txtTuTuoi.TabIndex = 127;
			this.cboGT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Giới tính";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nam";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nữ";
			uicomboBoxItem3.Value = 1;
			this.cboGT.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboGT.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboGT.Location = new global::System.Drawing.Point(642, 80);
			this.cboGT.Name = "cboGT";
			this.cboGT.SelectedIndex = 0;
			this.cboGT.SelectInDataSource = true;
			this.cboGT.Size = new global::System.Drawing.Size(92, 21);
			this.cboGT.TabIndex = 126;
			this.cboGT.Text = "Giới tính";
			this.label6.Location = new global::System.Drawing.Point(557, 81);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(75, 22);
			this.label6.TabIndex = 125;
			this.label6.Text = "Giới tính: ";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDenTuoi.Location = new global::System.Drawing.Point(642, 56);
			this.txtDenTuoi.Name = "txtDenTuoi";
			this.txtDenTuoi.Size = new global::System.Drawing.Size(92, 21);
			this.txtDenTuoi.TabIndex = 123;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(581, 60);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(51, 17);
			this.label5.TabIndex = 122;
			this.label5.Text = "------->";
			this.chkDoTuoi.Checked = true;
			this.chkDoTuoi.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkDoTuoi.Location = new global::System.Drawing.Point(388, 54);
			this.chkDoTuoi.Name = "chkDoTuoi";
			this.chkDoTuoi.Size = new global::System.Drawing.Size(95, 23);
			this.chkDoTuoi.TabIndex = 48;
			this.chkDoTuoi.Text = "Từ khoảng";
			this.chkDoTuoi.CheckedChanged += new global::System.EventHandler(this.chkDoTuoi_CheckedChanged);
			this.label2.Location = new global::System.Drawing.Point(329, 55);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(43, 22);
			this.label2.TabIndex = 47;
			this.label2.Text = "Tuổi";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Location = new global::System.Drawing.Point(6, 123);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(772, 336);
			this.panel1.TabIndex = 46;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(772, 336);
			this.grdChitiet.TabIndex = 21;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(123, 27);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(611, 21);
			this.cboKhoa.TabIndex = 0;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.label4.Location = new global::System.Drawing.Point(13, 29);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 44;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(123, 54);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(200, 21);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.Text = "Đối tượng";
			this.label1.Location = new global::System.Drawing.Point(13, 56);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(104, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(331, 81);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 21);
			this.dtToDate.TabIndex = 6;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(123, 81);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(200, 21);
			this.dtFromDate.TabIndex = 5;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(48, 82);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 4;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "baocao_thongkebn_theodotuoi_ct";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(784, 53);
			this.baocaO_TIEUDE1.TabIndex = 115;
			this.baocaO_TIEUDE1.TIEUDE = "THỐNG KÊ BỆNH NHÂN THEO ĐỘ TUỔI";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.cboSoSanh);
			base.Controls.Add(this.baocaO_TIEUDE1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.cmdExit);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocaodanhsachbenhnhantheodotuoi";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO TÌNH HÌNH TIẾP ĐÓN BỆNH NHÂN";
			base.Load += new global::System.EventHandler(this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load);
			((global::System.ComponentModel.ISupportInitialize)this.cboSoSanh).EndInit();
			this.cboSoSanh.ResumeLayout(false);
			this.cboSoSanh.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000F9 RID: 249
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000FA RID: 250
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040000FB RID: 251
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040000FC RID: 252
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000FD RID: 253
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x040000FE RID: 254
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040000FF RID: 255
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000100 RID: 256
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000101 RID: 257
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000102 RID: 258
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000103 RID: 259
		private global::Janus.Windows.EditControls.UIGroupBox cboSoSanh;

		// Token: 0x04000104 RID: 260
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000105 RID: 261
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x04000106 RID: 262
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000107 RID: 263
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000108 RID: 264
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000109 RID: 265
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400010A RID: 266
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400010B RID: 267
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400010C RID: 268
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x0400010D RID: 269
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400010E RID: 270
		private global::Janus.Windows.EditControls.UICheckBox chkDoTuoi;

		// Token: 0x0400010F RID: 271
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000110 RID: 272
		private global::System.Windows.Forms.ComboBox cboEqual;

		// Token: 0x04000111 RID: 273
		private global::System.Windows.Forms.TextBox txtDenTuoi;

		// Token: 0x04000112 RID: 274
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000113 RID: 275
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000114 RID: 276
		private global::Janus.Windows.EditControls.UIComboBox cboGT;

		// Token: 0x04000115 RID: 277
		private global::System.Windows.Forms.TextBox txtTuTuoi;
	}
}
