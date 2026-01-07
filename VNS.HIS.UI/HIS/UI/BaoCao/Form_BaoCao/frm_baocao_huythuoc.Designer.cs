namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x0200002E RID: 46
	public partial class frm_baocao_huythuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000304 RID: 772 RVA: 0x0005EA48 File Offset: 0x0005CC48
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0005EA80 File Offset: 0x0005CC80
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_huythuoc));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkKieungaytimkiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtLydohuy = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.optChuaXacnhan = new global::System.Windows.Forms.RadioButton();
			this.optDaXacnhan = new global::System.Windows.Forms.RadioButton();
			this.optTatCa = new global::System.Windows.Forms.RadioButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(739, 66);
			this.panel1.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.chkKieungaytimkiem);
			this.uiGroupBox1.Controls.Add(this.txtLydohuy);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.optChuaXacnhan);
			this.uiGroupBox1.Controls.Add(this.optDaXacnhan);
			this.uiGroupBox1.Controls.Add(this.optTatCa);
			this.uiGroupBox1.Controls.Add(this.grdList);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 66);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(739, 453);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Thông tin báo cáo";
			this.chkKieungaytimkiem.Location = new global::System.Drawing.Point(531, 105);
			this.chkKieungaytimkiem.Name = "chkKieungaytimkiem";
			this.chkKieungaytimkiem.Size = new global::System.Drawing.Size(169, 23);
			this.chkKieungaytimkiem.TabIndex = 6;
			this.chkKieungaytimkiem.Text = "Tìm theo ngày xác nhận?";
			this.toolTip1.SetToolTip(this.chkKieungaytimkiem, "Nếu bỏ chọn thì là tìm theo ngày lập");
			this.txtLydohuy._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLydohuy._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydohuy.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydohuy.AutoCompleteList");
			this.txtLydohuy.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydohuy.CaseSensitive = false;
			this.txtLydohuy.CompareNoID = true;
			this.txtLydohuy.DefaultCode = "-1";
			this.txtLydohuy.DefaultID = "-1";
			this.txtLydohuy.Drug_ID = null;
			this.txtLydohuy.ExtraWidth = 0;
			this.txtLydohuy.FillValueAfterSelect = false;
			this.txtLydohuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydohuy.LOAI_DANHMUC = "LYDOHUY";
			this.txtLydohuy.Location = new global::System.Drawing.Point(133, 53);
			this.txtLydohuy.MaxHeight = 300;
			this.txtLydohuy.MinTypedCharacters = 2;
			this.txtLydohuy.MyCode = "-1";
			this.txtLydohuy.MyID = "-1";
			this.txtLydohuy.Name = "txtLydohuy";
			this.txtLydohuy.RaiseEvent = false;
			this.txtLydohuy.RaiseEventEnter = false;
			this.txtLydohuy.RaiseEventEnterWhenEmpty = false;
			this.txtLydohuy.SelectedIndex = -1;
			this.txtLydohuy.Size = new global::System.Drawing.Size(546, 21);
			this.txtLydohuy.splitChar = '@';
			this.txtLydohuy.splitCharIDAndCode = '#';
			this.txtLydohuy.TabIndex = 2;
			this.txtLydohuy.TakeCode = false;
			this.txtLydohuy.txtMyCode = null;
			this.txtLydohuy.txtMyCode_Edit = null;
			this.txtLydohuy.txtMyID = null;
			this.txtLydohuy.txtMyID_Edit = null;
			this.txtLydohuy.txtMyName = null;
			this.txtLydohuy.txtMyName_Edit = null;
			this.txtLydohuy.txtNext = null;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(39, 54);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(88, 15);
			this.label5.TabIndex = 66;
			this.label5.Text = "Lý do hủy";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(39, 137);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(88, 15);
			this.label4.TabIndex = 40;
			this.label4.Text = "Trạng thái:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtthuoc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(133, 76);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(546, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 3;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label6.Location = new global::System.Drawing.Point(39, 79);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(88, 15);
			this.label6.TabIndex = 39;
			this.label6.Text = "Tên thuốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(279, 107);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(57, 15);
			this.label2.TabIndex = 13;
			this.label2.Text = "đến ngày";
			this.optChuaXacnhan.AutoSize = true;
			this.optChuaXacnhan.Location = new global::System.Drawing.Point(417, 136);
			this.optChuaXacnhan.Name = "optChuaXacnhan";
			this.optChuaXacnhan.Size = new global::System.Drawing.Size(130, 19);
			this.optChuaXacnhan.TabIndex = 9;
			this.optChuaXacnhan.TabStop = true;
			this.optChuaXacnhan.Text = "Chưa xác nhận hủy";
			this.optChuaXacnhan.UseVisualStyleBackColor = true;
			this.optDaXacnhan.AutoSize = true;
			this.optDaXacnhan.Location = new global::System.Drawing.Point(225, 136);
			this.optDaXacnhan.Name = "optDaXacnhan";
			this.optDaXacnhan.Size = new global::System.Drawing.Size(115, 19);
			this.optDaXacnhan.TabIndex = 8;
			this.optDaXacnhan.TabStop = true;
			this.optDaXacnhan.Text = "Đã xác nhận hủy";
			this.optDaXacnhan.UseVisualStyleBackColor = true;
			this.optTatCa.AutoSize = true;
			this.optTatCa.Checked = true;
			this.optTatCa.Location = new global::System.Drawing.Point(133, 135);
			this.optTatCa.Name = "optTatCa";
			this.optTatCa.Size = new global::System.Drawing.Size(58, 19);
			this.optTatCa.TabIndex = 7;
			this.optTatCa.TabStop = true;
			this.optTatCa.Text = "Tất cả";
			this.optTatCa.UseVisualStyleBackColor = true;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(8, 170);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(725, 277);
			this.grdList.TabIndex = 13;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label3.Location = new global::System.Drawing.Point(39, 31);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(88, 15);
			this.label3.TabIndex = 8;
			this.label3.Text = "Chọn kho";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKho.Location = new global::System.Drawing.Point(133, 30);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(546, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.Text = "Kho";
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(345, 105);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(180, 21);
			this.dtToDate.TabIndex = 5;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 15, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(133, 105);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(140, 21);
			this.dtFromDate.TabIndex = 4;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 15, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(42, 105);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(85, 23);
			this.chkByDate.TabIndex = 4;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Từ ngày:";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(603, 525);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(130, 32);
			this.cmdExit.TabIndex = 12;
			this.cmdExit.Text = "Thoát chức năng";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(467, 525);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(130, 32);
			this.cmdBaoCao.TabIndex = 10;
			this.cmdBaoCao.Text = "In báo cáo";
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click);
			this.dtNgayIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayIn.Location = new global::System.Drawing.Point(59, 536);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 14;
			this.dtNgayIn.Value = new global::System.DateTime(2014, 9, 15, 0, 0, 0, 0);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(5, 538);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(48, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "Ngày in";
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(331, 527);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(130, 30);
			this.cmdExportToExcel.TabIndex = 11;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.gridEXExporter1.GridEX = this.grdList;
			this.printDialog1.UseEXDialog = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BC_NHAPKHOCHITIET";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt: Ctrl+P=In, Ctrl+S(Hoặc F3)=Tìm kiếm, ESC=Thoát...";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(739, 54);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO HỦY THUỐC";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(739, 569);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.dtNgayIn);
			base.Controls.Add(this.cmdBaoCao);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_huythuoc";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo nhập kho chi tiết";
			base.Load += new global::System.EventHandler(this.frm_baocao_huythuoc_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_huythuoc_KeyDown);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000533 RID: 1331
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000534 RID: 1332
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000535 RID: 1333
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000536 RID: 1334
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000537 RID: 1335
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x04000538 RID: 1336
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x04000539 RID: 1337
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400053A RID: 1338
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400053B RID: 1339
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400053C RID: 1340
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400053D RID: 1341
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400053E RID: 1342
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x0400053F RID: 1343
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000540 RID: 1344
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000541 RID: 1345
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000542 RID: 1346
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000543 RID: 1347
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000544 RID: 1348
		private global::System.Windows.Forms.RadioButton optChuaXacnhan;

		// Token: 0x04000545 RID: 1349
		private global::System.Windows.Forms.RadioButton optDaXacnhan;

		// Token: 0x04000546 RID: 1350
		private global::System.Windows.Forms.RadioButton optTatCa;

		// Token: 0x04000547 RID: 1351
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000548 RID: 1352
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000549 RID: 1353
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400054A RID: 1354
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x0400054B RID: 1355
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400054C RID: 1356
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydohuy;

		// Token: 0x0400054D RID: 1357
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400054E RID: 1358
		private global::Janus.Windows.EditControls.UICheckBox chkKieungaytimkiem;

		// Token: 0x0400054F RID: 1359
		private global::System.Windows.Forms.ToolTip toolTip1;
	}
}
