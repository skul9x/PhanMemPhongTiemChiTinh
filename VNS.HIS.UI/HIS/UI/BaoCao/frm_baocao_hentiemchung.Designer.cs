namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000018 RID: 24
	public partial class frm_baocao_hentiemchung : global::System.Windows.Forms.Form
	{
		// Token: 0x06000158 RID: 344 RVA: 0x00025A14 File Offset: 0x00023C14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00025A4C File Offset: 0x00023C4C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocao_hentiemchung));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtmaluotkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtloaidichvutiemchung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkChitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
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
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.txtmaluotkham);
			this.uiGroupBox2.Controls.Add(this.label19);
			this.uiGroupBox2.Controls.Add(this.txtloaidichvutiemchung);
			this.uiGroupBox2.Controls.Add(this.chkChitiet);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboKhoa);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 59);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1025, 465);
			this.uiGroupBox2.TabIndex = 116;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(343, 27);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(151, 21);
			this.label1.TabIndex = 605;
			this.label1.Text = "Mã lần khám";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtmaluotkham.Location = new global::System.Drawing.Point(503, 27);
			this.txtmaluotkham.Name = "txtmaluotkham";
			this.txtmaluotkham.Size = new global::System.Drawing.Size(156, 21);
			this.txtmaluotkham.TabIndex = 604;
			this.txtmaluotkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.Color.Black;
			this.label19.Location = new global::System.Drawing.Point(346, 54);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(151, 21);
			this.label19.TabIndex = 603;
			this.label19.Text = "Dịch vụ tiêm chủng";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtloaidichvutiemchung._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtloaidichvutiemchung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtloaidichvutiemchung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtloaidichvutiemchung.AddValues = true;
			this.txtloaidichvutiemchung.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtloaidichvutiemchung.AutoCompleteList");
			this.txtloaidichvutiemchung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtloaidichvutiemchung.CaseSensitive = false;
			this.txtloaidichvutiemchung.CompareNoID = true;
			this.txtloaidichvutiemchung.DefaultCode = "";
			this.txtloaidichvutiemchung.DefaultID = "";
			this.txtloaidichvutiemchung.Drug_ID = null;
			this.txtloaidichvutiemchung.ExtraWidth = 0;
			this.txtloaidichvutiemchung.FillValueAfterSelect = false;
			this.txtloaidichvutiemchung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtloaidichvutiemchung.LOAI_DANHMUC = "DICHVUTIEMCHUNG";
			this.txtloaidichvutiemchung.Location = new global::System.Drawing.Point(503, 54);
			this.txtloaidichvutiemchung.MaxHeight = -1;
			this.txtloaidichvutiemchung.MinTypedCharacters = 2;
			this.txtloaidichvutiemchung.MyCode = "";
			this.txtloaidichvutiemchung.MyID = "-1";
			this.txtloaidichvutiemchung.Name = "txtloaidichvutiemchung";
			this.txtloaidichvutiemchung.RaiseEvent = false;
			this.txtloaidichvutiemchung.RaiseEventEnter = false;
			this.txtloaidichvutiemchung.RaiseEventEnterWhenEmpty = false;
			this.txtloaidichvutiemchung.SelectedIndex = -1;
			this.txtloaidichvutiemchung.Size = new global::System.Drawing.Size(403, 21);
			this.txtloaidichvutiemchung.splitChar = '@';
			this.txtloaidichvutiemchung.splitCharIDAndCode = '#';
			this.txtloaidichvutiemchung.TabIndex = 1;
			this.txtloaidichvutiemchung.TakeCode = false;
			this.txtloaidichvutiemchung.txtMyCode = null;
			this.txtloaidichvutiemchung.txtMyCode_Edit = null;
			this.txtloaidichvutiemchung.txtMyID = null;
			this.txtloaidichvutiemchung.txtMyID_Edit = null;
			this.txtloaidichvutiemchung.txtMyName = null;
			this.txtloaidichvutiemchung.txtMyName_Edit = null;
			this.txtloaidichvutiemchung.txtNext = null;
			this.chkChitiet.Checked = true;
			this.chkChitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChitiet.Location = new global::System.Drawing.Point(689, 25);
			this.chkChitiet.Name = "chkChitiet";
			this.chkChitiet.Size = new global::System.Drawing.Size(217, 23);
			this.chkChitiet.TabIndex = 7;
			this.chkChitiet.Text = "Chi tiết theo từng Bệnh nhân?";
			this.toolTip1.SetToolTip(this.chkChitiet, "Bỏ chọn mục này để báo cáo theo số lượng tổng hợp");
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(6, 96);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1013, 363);
			this.panel1.TabIndex = 46;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdChitiet.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(1013, 363);
			this.grdChitiet.TabIndex = 21;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1013, 363);
			this.grdList.TabIndex = 20;
			this.grdList.TabStop = false;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(118, 27);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(226, 21);
			this.cboKhoa.TabIndex = 0;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.label4.Location = new global::System.Drawing.Point(13, 30);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 44;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(231, 54);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 6;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(118, 54);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(107, 21);
			this.dtFromDate.TabIndex = 5;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(48, 53);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 4;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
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
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1025, 53);
			this.baocaO_TIEUDE1.TabIndex = 115;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO TÌNH HÌNH TIẾP ĐÓN BỆNH NHÂN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1025, 562);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.baocaO_TIEUDE1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.cmdExit);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_hentiemchung";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO TÌNH HÌNH TIẾP ĐÓN BỆNH NHÂN";
			base.Load += new global::System.EventHandler(this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001D6 RID: 470
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001D7 RID: 471
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040001D8 RID: 472
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040001D9 RID: 473
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040001DA RID: 474
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x040001DB RID: 475
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040001DC RID: 476
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040001DD RID: 477
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040001DE RID: 478
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040001DF RID: 479
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040001E0 RID: 480
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040001E1 RID: 481
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040001E2 RID: 482
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040001E3 RID: 483
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x040001E4 RID: 484
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040001E5 RID: 485
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040001E6 RID: 486
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040001E7 RID: 487
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040001E8 RID: 488
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x040001E9 RID: 489
		private global::Janus.Windows.EditControls.UICheckBox chkChitiet;

		// Token: 0x040001EA RID: 490
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040001EB RID: 491
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040001EC RID: 492
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtloaidichvutiemchung;

		// Token: 0x040001ED RID: 493
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmaluotkham;

		// Token: 0x040001EE RID: 494
		private global::System.Windows.Forms.Label label1;
	}
}
