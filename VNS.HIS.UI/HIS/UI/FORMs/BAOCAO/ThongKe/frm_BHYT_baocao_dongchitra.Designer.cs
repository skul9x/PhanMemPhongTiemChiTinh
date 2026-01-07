namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x02000043 RID: 67
	public partial class frm_BHYT_baocao_dongchitra : global::System.Windows.Forms.Form
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x0007E594 File Offset: 0x0007C794
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0007E5CC File Offset: 0x0007C7CC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Baocao.ThongKe.frm_BHYT_baocao_dongchitra));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieu = new global::Janus.Windows.EditControls.UIButton();
			this.grdResult = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
			this.label8 = new global::System.Windows.Forms.Label();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(363, 17);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 40);
			this.cmdExportToExcel.TabIndex = 123;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(77, 33);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(141, 21);
			this.dtNgayInPhieu.TabIndex = 125;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtNgayInPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(22, 36);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(51, 15);
			this.label3.TabIndex = 126;
			this.label3.Text = "Ngày in:";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(641, 17);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 40);
			this.cmdExit.TabIndex = 124;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiGroupBox2.Controls.Add(this.cmdExportToExcel);
			this.uiGroupBox2.Controls.Add(this.dtNgayInPhieu);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.cmdInPhieu);
			this.uiGroupBox2.Controls.Add(this.cmdExit);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 317);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1111, 71);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Chức năng";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieu.Image");
			this.cmdInPhieu.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieu.Location = new global::System.Drawing.Point(502, 17);
			this.cmdInPhieu.Name = "cmdInPhieu";
			this.cmdInPhieu.Size = new global::System.Drawing.Size(133, 40);
			this.cmdInPhieu.TabIndex = 122;
			this.cmdInPhieu.Text = "In báo cáo";
			this.cmdInPhieu.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdInPhieu.Click += new global::System.EventHandler(this.cmdInPhieu_Click);
			this.grdResult.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdResult_DesignTimeLayout.LayoutString");
			this.grdResult.DesignTimeLayout = gridEXLayout;
			this.grdResult.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdResult.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdResult.GroupByBoxVisible = false;
			this.grdResult.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdResult.Location = new global::System.Drawing.Point(3, 19);
			this.grdResult.Name = "grdResult";
			this.grdResult.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.Size = new global::System.Drawing.Size(1105, 295);
			this.grdResult.TabIndex = 22;
			this.grdResult.TabStop = false;
			this.grdResult.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdResult.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox3.Controls.Add(this.grdResult);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(1111, 317);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Kết quả tìm kiếm";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT_baocao_dongchitra";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1111, 47);
			this.baocaO_TIEUDE1.TabIndex = 123;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO THU TIỀN ĐỒNG CHI TRẢ";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 20f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(571, 53);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtToDate.TabIndex = 51;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(363, 53);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtFromDate.TabIndex = 50;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(288, 53);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 49;
			this.chkByDate.Text = "Từ ngày";
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(363, 19);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(408, 23);
			this.cboKhoa.TabIndex = 45;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.cboKhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label4.Location = new global::System.Drawing.Point(253, 22);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 48;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.cboKhoa);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 47);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1111, 131);
			this.uiGroupBox1.TabIndex = 124;
			this.uiGroupBox1.Text = "Điều kiện tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtNhanvien._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.LOAI_NHANVIEN = null;
			this.txtNhanvien.Location = new global::System.Drawing.Point(363, 86);
			this.txtNhanvien.MaxHeight = -1;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = false;
			this.txtNhanvien.RaiseEventEnter = false;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(408, 23);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 52;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(236, 90);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(121, 15);
			this.label8.TabIndex = 53;
			this.label8.Text = "Thu ngân viên:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(1111, 570);
			this.splitContainer1.SplitterDistance = 178;
			this.splitContainer1.TabIndex = 0;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1111, 570);
			this.panel1.TabIndex = 3;
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 570);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(1111, 22);
			this.statusStrip1.TabIndex = 2;
			this.statusStrip1.Text = "statusStrip1";
			this.printDialog1.UseEXDialog = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1111, 592);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.statusStrip1);
			base.Name = "frm_BHYT_baocao_dongchitra";
			this.Text = "DANH SÁCH BỆNH NHÂN THỰC HIỆN SIÊU ÂM";
			base.Load += new global::System.EventHandler(this.frm_BHYT_baocao_dongchitra_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040006FD RID: 1789
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006FE RID: 1790
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040006FF RID: 1791
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000700 RID: 1792
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000701 RID: 1793
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000702 RID: 1794
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000703 RID: 1795
		private global::Janus.Windows.EditControls.UIButton cmdInPhieu;

		// Token: 0x04000704 RID: 1796
		private global::Janus.Windows.GridEX.GridEX grdResult;

		// Token: 0x04000705 RID: 1797
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000706 RID: 1798
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000707 RID: 1799
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000708 RID: 1800
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000709 RID: 1801
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400070A RID: 1802
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x0400070B RID: 1803
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400070C RID: 1804
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400070D RID: 1805
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400070E RID: 1806
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400070F RID: 1807
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000710 RID: 1808
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000711 RID: 1809
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000712 RID: 1810
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000713 RID: 1811
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien txtNhanvien;

		// Token: 0x04000714 RID: 1812
		private global::System.Windows.Forms.Label label8;
	}
}
