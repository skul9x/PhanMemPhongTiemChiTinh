namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001C RID: 28
	public partial class frm_baocaothutientheokhoaphong : global::System.Windows.Forms.Form
	{
		// Token: 0x06000196 RID: 406 RVA: 0x0002F3D4 File Offset: 0x0002D5D4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0002F40C File Offset: 0x0002D60C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaothutientheokhoaphong));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboNhomdichvuCLS = new global::Janus.Windows.GridEX.EditControls.CheckedComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.chkChitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.cbokhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cbonhanvien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboPhong = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.printDialog1.UseEXDialog = true;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(395, 532);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExportToExcel.TabIndex = 91;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(82, 539);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 89;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(4, 543);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(520, 532);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(119, 30);
			this.cmdPrint.TabIndex = 87;
			this.cmdPrint.Text = "In báo cáo";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(645, 532);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExit.TabIndex = 86;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.cboNhomdichvuCLS);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.chkChitiet);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.cbokhoa);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.cbonhanvien);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.cboPhong);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 59);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(776, 466);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboNhomdichvuCLS_DesignTimeLayout.LayoutString");
			this.cboNhomdichvuCLS.DesignTimeLayout = gridEXLayout;
			this.cboNhomdichvuCLS.DropDownDisplayMember = "TEN_KHO";
			this.cboNhomdichvuCLS.DropDownValueMember = "ID_KHO";
			this.cboNhomdichvuCLS.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboNhomdichvuCLS.Location = new global::System.Drawing.Point(138, 128);
			this.cboNhomdichvuCLS.Name = "cboNhomdichvuCLS";
			this.cboNhomdichvuCLS.SaveSettings = false;
			this.cboNhomdichvuCLS.Size = new global::System.Drawing.Size(568, 21);
			this.cboNhomdichvuCLS.TabIndex = 60;
			this.cboNhomdichvuCLS.ValueItemDataMember = "(None)";
			this.cboNhomdichvuCLS.ValuesDataMember = null;
			this.label4.Location = new global::System.Drawing.Point(11, 133);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(121, 15);
			this.label4.TabIndex = 59;
			this.label4.Text = "Dịch vụ";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(288, 162);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(28, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến";
			this.chkChitiet.Checked = true;
			this.chkChitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChitiet.Location = new global::System.Drawing.Point(497, 155);
			this.chkChitiet.Name = "chkChitiet";
			this.chkChitiet.Size = new global::System.Drawing.Size(209, 23);
			this.chkChitiet.TabIndex = 57;
			this.chkChitiet.Text = "Chi tiết theo từng dịch vụ?";
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Location = new global::System.Drawing.Point(6, 198);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(758, 262);
			this.panel1.TabIndex = 56;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdChitiet.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout2;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdChitiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(758, 262);
			this.grdChitiet.TabIndex = 20;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout3;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(758, 262);
			this.grdList.TabIndex = 39;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(138, 75);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(568, 21);
			this.cboDoituongKCB.TabIndex = 55;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.label10.Location = new global::System.Drawing.Point(11, 78);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(121, 15);
			this.label10.TabIndex = 54;
			this.label10.Text = "Đối tượng KCB:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbokhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbokhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbokhoa.Location = new global::System.Drawing.Point(138, 22);
			this.cbokhoa.Name = "cbokhoa";
			this.cbokhoa.SelectInDataSource = true;
			this.cbokhoa.Size = new global::System.Drawing.Size(568, 21);
			this.cbokhoa.TabIndex = 53;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.label11.Location = new global::System.Drawing.Point(11, 25);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhanvien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhanvien.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbonhanvien.Location = new global::System.Drawing.Point(138, 102);
			this.cbonhanvien.Name = "cbonhanvien";
			this.cbonhanvien.SelectInDataSource = true;
			this.cbonhanvien.Size = new global::System.Drawing.Size(568, 21);
			this.cbonhanvien.TabIndex = 37;
			this.cbonhanvien.Text = "Chọn thu ngân viên";
			this.label8.Location = new global::System.Drawing.Point(11, 105);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(121, 15);
			this.label8.TabIndex = 36;
			this.label8.Text = "Thu ngân viên:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboPhong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboPhong.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboPhong.Location = new global::System.Drawing.Point(138, 48);
			this.cboPhong.Name = "cboPhong";
			this.cboPhong.SelectInDataSource = true;
			this.cboPhong.Size = new global::System.Drawing.Size(568, 21);
			this.cboPhong.TabIndex = 27;
			this.cboPhong.Text = "Chọn phòng thực hiện";
			this.label1.Location = new global::System.Drawing.Point(11, 51);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(121, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Phòng thực hiện";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(324, 157);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(129, 21);
			this.dtToDate.TabIndex = 15;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 157);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(144, 21);
			this.dtFromDate.TabIndex = 14;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(67, 157);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(65, 23);
			this.chkByDate.TabIndex = 13;
			this.chkByDate.Text = "Từ ngày";
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BCDSACH_BNHANLINHTHUOC";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(776, 53);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO THU TIỀN BỆNH NHÂN THEO KHOA PHÒNG";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(776, 573);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.baocaO_TIEUDE1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdPrint);
			base.Controls.Add(this.cmdExit);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocaothutientheokhoaphong";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo thu tiền bệnh nhân theo khoa phòng";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400027D RID: 637
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400027E RID: 638
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x0400027F RID: 639
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000280 RID: 640
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000281 RID: 641
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000282 RID: 642
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000283 RID: 643
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000284 RID: 644
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000285 RID: 645
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000286 RID: 646
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000287 RID: 647
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000288 RID: 648
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000289 RID: 649
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400028A RID: 650
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x0400028B RID: 651
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400028C RID: 652
		private global::Janus.Windows.EditControls.UIComboBox cbonhanvien;

		// Token: 0x0400028D RID: 653
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400028E RID: 654
		private global::Janus.Windows.EditControls.UIComboBox cboPhong;

		// Token: 0x0400028F RID: 655
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04000290 RID: 656
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000291 RID: 657
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000292 RID: 658
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000293 RID: 659
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000294 RID: 660
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000295 RID: 661
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000296 RID: 662
		private global::Janus.Windows.EditControls.UICheckBox chkChitiet;

		// Token: 0x04000297 RID: 663
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000298 RID: 664
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000299 RID: 665
		private global::Janus.Windows.GridEX.EditControls.CheckedComboBox cboNhomdichvuCLS;
	}
}
