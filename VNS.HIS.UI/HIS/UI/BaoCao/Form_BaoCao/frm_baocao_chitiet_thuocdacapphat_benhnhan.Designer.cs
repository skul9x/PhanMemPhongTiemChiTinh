namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000034 RID: 52
	public partial class frm_baocao_chitiet_thuocdacapphat_benhnhan : global::System.Windows.Forms.Form
	{
		// Token: 0x0600035F RID: 863 RVA: 0x0006B778 File Offset: 0x00069978
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0006B7B0 File Offset: 0x000699B0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_chitiet_thuocdacapphat_benhnhan));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkThongketheongaychot = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboStock = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboDoiTuong = new global::Janus.Windows.EditControls.UIComboBox();
			this.lblMoneyCharacter = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 62);
			this.panel1.TabIndex = 84;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt: Ctrl+P=In, Ctrl+S(Hoặc F3)=Tìm kiếm, ESC=Thoát...";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(784, 54);
			this.baocaO_TIEUDE1.TabIndex = 0;
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BC_CHITIETCAPPHATTHUOC_BENHNHAN";
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO CHI TIẾT CẤP PHÁT THUỐC BỆNH NHÂN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Controls.Add(this.chkThongketheongaychot);
			this.uiGroupBox2.Controls.Add(this.cboStock);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.cboDoiTuong);
			this.uiGroupBox2.Controls.Add(this.lblMoneyCharacter);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 62);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(784, 434);
			this.uiGroupBox2.TabIndex = 85;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.chkThongketheongaychot.Checked = true;
			this.chkThongketheongaychot.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThongketheongaychot.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkThongketheongaychot.Location = new global::System.Drawing.Point(471, 58);
			this.chkThongketheongaychot.Name = "chkThongketheongaychot";
			this.chkThongketheongaychot.Size = new global::System.Drawing.Size(272, 23);
			this.chkThongketheongaychot.TabIndex = 35;
			this.chkThongketheongaychot.Text = "Thống kê theo ngày chốt thuốc?";
			this.chkThongketheongaychot.CheckedChanged += new global::System.EventHandler(this.chkNgayChot_CheckedChanged);
			this.cboStock.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboStock.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboStock.Location = new global::System.Drawing.Point(471, 31);
			this.cboStock.Name = "cboStock";
			this.cboStock.SelectInDataSource = true;
			this.cboStock.Size = new global::System.Drawing.Size(272, 21);
			this.cboStock.TabIndex = 33;
			this.cboStock.Text = "Kho thuốc";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(403, 34);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(62, 15);
			this.label8.TabIndex = 32;
			this.label8.Text = "Kho thuốc";
			this.cboDoiTuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoiTuong.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoiTuong.Location = new global::System.Drawing.Point(125, 31);
			this.cboDoiTuong.Name = "cboDoiTuong";
			this.cboDoiTuong.SelectInDataSource = true;
			this.cboDoiTuong.Size = new global::System.Drawing.Size(272, 21);
			this.cboDoiTuong.TabIndex = 27;
			this.cboDoiTuong.Text = "Đối tượng";
			this.lblMoneyCharacter.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblMoneyCharacter.AutoSize = true;
			this.lblMoneyCharacter.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMoneyCharacter.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.lblMoneyCharacter.Location = new global::System.Drawing.Point(82, 410);
			this.lblMoneyCharacter.Name = "lblMoneyCharacter";
			this.lblMoneyCharacter.Size = new global::System.Drawing.Size(15, 15);
			this.lblMoneyCharacter.TabIndex = 24;
			this.lblMoneyCharacter.Text = "0";
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(6, 410);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(66, 15);
			this.label5.TabIndex = 23;
			this.label5.Text = "&Bằng chữ :";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 87);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(772, 315);
			this.grdList.TabIndex = 20;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(8, 32);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(90, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng KCB";
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(267, 58);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(130, 21);
			this.dtToDate.TabIndex = 15;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(125, 58);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(127, 21);
			this.dtFromDate.TabIndex = 14;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(8, 58);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(71, 23);
			this.chkByDate.TabIndex = 13;
			this.chkByDate.Text = "Từ ngày";
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(349, 526);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(138, 30);
			this.cmdExportToExcel.TabIndex = 118;
			this.cmdExportToExcel.Text = "Xuất ra file Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(101, 531);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 116;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(13, 536);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 15);
			this.label3.TabIndex = 115;
			this.label3.Text = "Ngày in phiếu";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(493, 526);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(138, 30);
			this.cmdInPhieuXN.TabIndex = 114;
			this.cmdInPhieuXN.Text = "&In báo cáo (F4)";
			this.cmdInPhieuXN.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieuXN.Click += new global::System.EventHandler(this.cmdInPhieuXN_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(637, 526);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(138, 30);
			this.cmdExit.TabIndex = 113;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.gridEXExporter1.GridEX = this.grdList;
			this.printDialog1.UseEXDialog = true;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(4, 503);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(771, 22);
			this.vbLine1.TabIndex = 119;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Mời bạn thực hiện";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_chitiet_thuocdacapphat_benhnhan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THỐNG KÊ THUỐC ĐÃ PHÁT CHO BỆNH NHÂN";
			base.Load += new global::System.EventHandler(this.frm_baocao_chitiet_thuocdacapphat_benhnhan_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_chitiet_thuocdacapphat_benhnhan_KeyDown);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040005FB RID: 1531
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040005FC RID: 1532
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040005FD RID: 1533
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040005FE RID: 1534
		private global::Janus.Windows.EditControls.UIComboBox cboStock;

		// Token: 0x040005FF RID: 1535
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000600 RID: 1536
		private global::Janus.Windows.EditControls.UIComboBox cboDoiTuong;

		// Token: 0x04000601 RID: 1537
		private global::System.Windows.Forms.Label lblMoneyCharacter;

		// Token: 0x04000602 RID: 1538
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000603 RID: 1539
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000604 RID: 1540
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000605 RID: 1541
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000606 RID: 1542
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000607 RID: 1543
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000608 RID: 1544
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000609 RID: 1545
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x0400060A RID: 1546
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400060B RID: 1547
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x0400060C RID: 1548
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400060D RID: 1549
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x0400060E RID: 1550
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x0400060F RID: 1551
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000610 RID: 1552
		private global::Janus.Windows.EditControls.UICheckBox chkThongketheongaychot;

		// Token: 0x04000611 RID: 1553
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000612 RID: 1554
		private global::VNS.UCs.VBLine vbLine1;
	}
}
