namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200004E RID: 78
	public partial class frm_baocaothanhtoanchitiet : global::System.Windows.Forms.Form
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x000AC83C File Offset: 0x000AAA3C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000AC874 File Offset: 0x000AAA74
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaothanhtoanchitiet));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtchitietdichvu = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.cbokhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.gridEXExporter1.GridEX = this.grdChitiet;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdChitiet.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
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
			this.grdChitiet.Size = new global::System.Drawing.Size(1093, 328);
			this.grdChitiet.TabIndex = 13;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.printDialog1.UseEXDialog = true;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(395, 532);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExportToExcel.TabIndex = 10;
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
			this.dtNgayInPhieu.TabIndex = 12;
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
			this.cmdPrint.TabIndex = 9;
			this.cmdPrint.Text = "In báo cáo";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(645, 532);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.txtchitietdichvu);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.cbokhoa);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 59);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1105, 466);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.txtchitietdichvu._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtchitietdichvu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchitietdichvu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtchitietdichvu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtchitietdichvu.AutoCompleteList");
			this.txtchitietdichvu.CaseSensitive = false;
			this.txtchitietdichvu.CompareNoID = true;
			this.txtchitietdichvu.DefaultCode = "-1";
			this.txtchitietdichvu.DefaultID = "-1";
			this.txtchitietdichvu.Drug_ID = null;
			this.txtchitietdichvu.ExtraWidth = 0;
			this.txtchitietdichvu.FillValueAfterSelect = false;
			this.txtchitietdichvu.Location = new global::System.Drawing.Point(288, 105);
			this.txtchitietdichvu.MaxHeight = -1;
			this.txtchitietdichvu.MinTypedCharacters = 2;
			this.txtchitietdichvu.MyCode = "-1";
			this.txtchitietdichvu.MyID = "-1";
			this.txtchitietdichvu.MyText = "";
			this.txtchitietdichvu.Name = "txtchitietdichvu";
			this.txtchitietdichvu.RaiseEvent = false;
			this.txtchitietdichvu.RaiseEventEnter = false;
			this.txtchitietdichvu.RaiseEventEnterWhenEmpty = false;
			this.txtchitietdichvu.SelectedIndex = -1;
			this.txtchitietdichvu.Size = new global::System.Drawing.Size(604, 21);
			this.txtchitietdichvu.splitChar = '@';
			this.txtchitietdichvu.splitCharIDAndCode = '#';
			this.txtchitietdichvu.TabIndex = 66;
			this.txtchitietdichvu.TakeCode = false;
			this.txtchitietdichvu.txtMyCode = null;
			this.txtchitietdichvu.txtMyCode_Edit = null;
			this.txtchitietdichvu.txtMyID = null;
			this.txtchitietdichvu.txtMyID_Edit = null;
			this.txtchitietdichvu.txtMyName = null;
			this.txtchitietdichvu.txtMyName_Edit = null;
			this.txtchitietdichvu.txtNext = null;
			this.label6.Location = new global::System.Drawing.Point(162, 107);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(121, 15);
			this.label6.TabIndex = 65;
			this.label6.Text = "Chi tiết dịch vụ:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(438, 83);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(28, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến";
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(6, 132);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1093, 328);
			this.panel1.TabIndex = 56;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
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
			this.grdList.Size = new global::System.Drawing.Size(1093, 328);
			this.grdList.TabIndex = 13;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(288, 53);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(604, 21);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.label10.Location = new global::System.Drawing.Point(161, 56);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(121, 15);
			this.label10.TabIndex = 54;
			this.label10.Text = "Đối tượng KCB:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbokhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbokhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbokhoa.Location = new global::System.Drawing.Point(288, 26);
			this.cbokhoa.Name = "cbokhoa";
			this.cbokhoa.SelectInDataSource = true;
			this.cbokhoa.Size = new global::System.Drawing.Size(604, 21);
			this.cbokhoa.TabIndex = 0;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.label11.Location = new global::System.Drawing.Point(161, 29);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(474, 78);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(129, 21);
			this.dtToDate.TabIndex = 6;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(288, 78);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(144, 21);
			this.dtFromDate.TabIndex = 5;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(217, 77);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(65, 23);
			this.chkByDate.TabIndex = 4;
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
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1105, 53);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO THU TIỀN BỆNH NHÂN THEO KHOA PHÒNG";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1105, 573);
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
			base.Name = "frm_baocaothanhtoanchitiet";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo thu tiền bệnh nhân theo khoa phòng";
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040008D8 RID: 2264
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040008D9 RID: 2265
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040008DA RID: 2266
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040008DB RID: 2267
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040008DC RID: 2268
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040008DD RID: 2269
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040008DE RID: 2270
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040008DF RID: 2271
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x040008E0 RID: 2272
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040008E1 RID: 2273
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040008E2 RID: 2274
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040008E3 RID: 2275
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x040008E4 RID: 2276
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040008E5 RID: 2277
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x040008E6 RID: 2278
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040008E7 RID: 2279
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x040008E8 RID: 2280
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040008E9 RID: 2281
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040008EA RID: 2282
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040008EB RID: 2283
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040008EC RID: 2284
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040008ED RID: 2285
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040008EE RID: 2286
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040008EF RID: 2287
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtchitietdichvu;

		// Token: 0x040008F0 RID: 2288
		private global::System.Windows.Forms.Label label6;
	}
}
