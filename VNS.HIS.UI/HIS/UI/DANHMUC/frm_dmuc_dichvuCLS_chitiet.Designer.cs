namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000101 RID: 257
	public partial class frm_dmuc_dichvuCLS_chitiet : global::System.Windows.Forms.Form
	{
		// Token: 0x06001B14 RID: 6932 RVA: 0x00354498 File Offset: 0x00352698
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x003544D0 File Offset: 0x003526D0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_dichvuCLS_chitiet));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.cmdSaveAll = new global::System.Windows.Forms.ToolStripButton();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.cmdDeleteALL = new global::System.Windows.Forms.ToolStripButton();
			this.cmdImportExcel = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton3 = new global::System.Windows.Forms.ToolStripButton();
			this.cmdConfig = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdServiceDetail = new global::Janus.Windows.GridEX.GridEX();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtLoaiDichvu = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.dataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn5 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn6 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn7 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn8 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn9 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn10 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn11 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn12 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn13 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn14 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.optTatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optHieuluc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optHethieuluc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.sysColor.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			this.groupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.cmdEdit,
				this.cmdSaveAll,
				this.cmdDelete,
				this.cmdDeleteALL,
				this.cmdImportExcel,
				this.toolStripButton3,
				this.cmdConfig,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1041, 39);
			this.sysColor.TabIndex = 1;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(95, 36);
			this.cmdNew.Text = "Thêm mới";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.cmdEdit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(88, 36);
			this.cmdEdit.Text = "Cập nhật";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.cmdSaveAll.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveAll.Image");
			this.cmdSaveAll.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSaveAll.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSaveAll.Name = "cmdSaveAll";
			this.cmdSaveAll.Size = new global::System.Drawing.Size(114, 36);
			this.cmdSaveAll.Text = "Lưu toàn bộ";
			this.cmdSaveAll.Visible = false;
			this.cmdSaveAll.Click += new global::System.EventHandler(this.cmdSaveAll_Click);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(57, 36);
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.cmdDeleteALL.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDeleteALL.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDeleteALL.Image");
			this.cmdDeleteALL.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDeleteALL.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDeleteALL.Name = "cmdDeleteALL";
			this.cmdDeleteALL.Size = new global::System.Drawing.Size(89, 36);
			this.cmdDeleteALL.Text = "Xóa chọn";
			this.cmdDeleteALL.Click += new global::System.EventHandler(this.cmdDeleteALL_Click);
			this.cmdImportExcel.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdImportExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdImportExcel.Image");
			this.cmdImportExcel.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdImportExcel.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdImportExcel.Name = "cmdImportExcel";
			this.cmdImportExcel.Size = new global::System.Drawing.Size(117, 36);
			this.cmdImportExcel.Text = "Import Excel";
			this.cmdImportExcel.Click += new global::System.EventHandler(this.toolStripButton2_Click);
			this.toolStripButton3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton3.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton3.Image");
			this.toolStripButton3.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton3.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton3.Name = "toolStripButton3";
			this.toolStripButton3.Size = new global::System.Drawing.Size(118, 36);
			this.toolStripButton3.Text = "In danh sách";
			this.toolStripButton3.Click += new global::System.EventHandler(this.toolStripButton3_Click);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(79, 36);
			this.cmdConfig.Text = "Cấu hình";
			this.toolStripButton1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(99, 36);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new global::System.Drawing.Point(0, 39);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1041, 697);
			this.tabControl1.TabIndex = 2;
			this.tabPage1.Controls.Add(this.panel1);
			this.tabPage1.Controls.Add(this.groupBox1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1033, 671);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "THÔNG TIN  CHI TIẾT DỊCH VỤ";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.panel1.Controls.Add(this.grdServiceDetail);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.uiStatusBar2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel1.Location = new global::System.Drawing.Point(3, 55);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1027, 613);
			this.panel1.TabIndex = 1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdServiceDetail_DesignTimeLayout.LayoutString");
			this.grdServiceDetail.DesignTimeLayout = gridEXLayout;
			this.grdServiceDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdServiceDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdServiceDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdServiceDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdServiceDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdServiceDetail.GroupByBoxVisible = false;
			this.grdServiceDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdServiceDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdServiceDetail.Name = "grdServiceDetail";
			this.grdServiceDetail.RecordNavigator = true;
			this.grdServiceDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdServiceDetail.Size = new global::System.Drawing.Size(1027, 590);
			this.grdServiceDetail.TabIndex = 14;
			this.grdServiceDetail.UseGroupRowSelector = true;
			this.grdServiceDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout2;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grdChitiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChitiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdChitiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 590);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(1027, 0);
			this.grdChitiet.TabIndex = 13;
			this.grdChitiet.UseGroupRowSelector = true;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 590);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: thêm mới";
			uistatusBarPanel.Width = 117;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+E: sửa thông tin ";
			uistatusBarPanel2.Width = 142;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D: xóa thông tin ";
			uistatusBarPanel3.Width = 140;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel4.Width = 155;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1027, 23);
			this.uiStatusBar2.TabIndex = 11;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.groupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.groupBox1.Controls.Add(this.panel2);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.txtLoaiDichvu);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(3, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1027, 52);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin tìm kiếm";
			this.txtLoaiDichvu._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaiDichvu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiDichvu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaiDichvu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtLoaiDichvu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaiDichvu.AutoCompleteList");
			this.txtLoaiDichvu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaiDichvu.CaseSensitive = false;
			this.txtLoaiDichvu.CompareNoID = true;
			this.txtLoaiDichvu.DefaultCode = "-1";
			this.txtLoaiDichvu.DefaultID = "-1";
			this.txtLoaiDichvu.Drug_ID = null;
			this.txtLoaiDichvu.ExtraWidth = 0;
			this.txtLoaiDichvu.FillValueAfterSelect = false;
			this.txtLoaiDichvu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiDichvu.Location = new global::System.Drawing.Point(75, 20);
			this.txtLoaiDichvu.MaxHeight = 289;
			this.txtLoaiDichvu.MinTypedCharacters = 2;
			this.txtLoaiDichvu.MyCode = "-1";
			this.txtLoaiDichvu.MyID = "-1";
			this.txtLoaiDichvu.MyText = "";
			this.txtLoaiDichvu.Name = "txtLoaiDichvu";
			this.txtLoaiDichvu.RaiseEvent = false;
			this.txtLoaiDichvu.RaiseEventEnter = true;
			this.txtLoaiDichvu.RaiseEventEnterWhenEmpty = true;
			this.txtLoaiDichvu.SelectedIndex = -1;
			this.txtLoaiDichvu.Size = new global::System.Drawing.Size(458, 21);
			this.txtLoaiDichvu.splitChar = '@';
			this.txtLoaiDichvu.splitCharIDAndCode = '#';
			this.txtLoaiDichvu.TabIndex = 0;
			this.txtLoaiDichvu.TakeCode = false;
			this.txtLoaiDichvu.txtMyCode = null;
			this.txtLoaiDichvu.txtMyCode_Edit = null;
			this.txtLoaiDichvu.txtMyID = null;
			this.txtLoaiDichvu.txtMyID_Edit = null;
			this.txtLoaiDichvu.txtMyName = null;
			this.txtLoaiDichvu.txtMyName_Edit = null;
			this.txtLoaiDichvu.txtNext = null;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(19, 21);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(50, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Dịch vụ";
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.dataGridViewTextBoxColumn1.DataPropertyName = "ServiceDetail_ID";
			this.dataGridViewTextBoxColumn1.HeaderText = "ID";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			this.dataGridViewTextBoxColumn1.Visible = false;
			this.dataGridViewTextBoxColumn1.Width = 30;
			this.dataGridViewTextBoxColumn2.DataPropertyName = "Service_Name";
			this.dataGridViewTextBoxColumn2.FillWeight = 28.30856f;
			this.dataGridViewTextBoxColumn2.HeaderText = "Dịch vụ";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			this.dataGridViewTextBoxColumn2.ReadOnly = true;
			this.dataGridViewTextBoxColumn2.Width = 200;
			this.dataGridViewTextBoxColumn3.AutoSizeMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.dataGridViewTextBoxColumn3.DataPropertyName = "ServiceDetail_Name";
			this.dataGridViewTextBoxColumn3.FillWeight = 407.6433f;
			this.dataGridViewTextBoxColumn3.HeaderText = "Tên chi tiết dịch vụ";
			this.dataGridViewTextBoxColumn3.MinimumWidth = 150;
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			this.dataGridViewTextBoxColumn3.Width = 200;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "ServiceDetail_Code";
			this.dataGridViewTextBoxColumn4.HeaderText = "Mã chi tiết dịch vụ";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.ReadOnly = true;
			this.dataGridViewTextBoxColumn4.Resizable = global::System.Windows.Forms.DataGridViewTriState.False;
			this.dataGridViewTextBoxColumn4.ToolTipText = "H";
			this.dataGridViewTextBoxColumn4.Visible = false;
			this.dataGridViewTextBoxColumn4.Width = 130;
			this.dataGridViewTextBoxColumn5.DataPropertyName = "Service_ID";
			dataGridViewCellStyle.Format = "0,0";
			this.dataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle;
			this.dataGridViewTextBoxColumn5.FillWeight = 28.30856f;
			this.dataGridViewTextBoxColumn5.HeaderText = "colService";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			this.dataGridViewTextBoxColumn5.ReadOnly = true;
			this.dataGridViewTextBoxColumn5.Resizable = global::System.Windows.Forms.DataGridViewTriState.False;
			this.dataGridViewTextBoxColumn5.ToolTipText = "H";
			this.dataGridViewTextBoxColumn5.Visible = false;
			this.dataGridViewTextBoxColumn5.Width = 150;
			this.dataGridViewTextBoxColumn6.AutoSizeMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.dataGridViewTextBoxColumn6.DataPropertyName = "Price";
			dataGridViewCellStyle2.Format = "0,0";
			this.dataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle2;
			this.dataGridViewTextBoxColumn6.FillWeight = 318.4713f;
			this.dataGridViewTextBoxColumn6.HeaderText = "Giá";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			this.dataGridViewTextBoxColumn6.Width = 50;
			this.dataGridViewTextBoxColumn7.DataPropertyName = "IntOrder";
			this.dataGridViewTextBoxColumn7.FillWeight = 28.30856f;
			this.dataGridViewTextBoxColumn7.HeaderText = "STT";
			this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
			this.dataGridViewTextBoxColumn7.ReadOnly = true;
			this.dataGridViewTextBoxColumn7.Width = 40;
			this.dataGridViewTextBoxColumn8.DataPropertyName = "Test_Result";
			this.dataGridViewTextBoxColumn8.FillWeight = 28.30856f;
			this.dataGridViewTextBoxColumn8.HeaderText = "Kết quả";
			this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
			this.dataGridViewTextBoxColumn8.ReadOnly = true;
			this.dataGridViewTextBoxColumn8.Width = 136;
			this.dataGridViewTextBoxColumn9.DataPropertyName = "Valid";
			this.dataGridViewTextBoxColumn9.FillWeight = 28.30856f;
			this.dataGridViewTextBoxColumn9.HeaderText = "Hiệu lực";
			this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
			this.dataGridViewTextBoxColumn9.ReadOnly = true;
			this.dataGridViewTextBoxColumn9.Resizable = global::System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridViewTextBoxColumn9.Visible = false;
			this.dataGridViewTextBoxColumn9.Width = 136;
			this.dataGridViewTextBoxColumn10.AutoSizeMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.dataGridViewTextBoxColumn10.DataPropertyName = "Measure_Unit";
			this.dataGridViewTextBoxColumn10.FillWeight = 28.30856f;
			this.dataGridViewTextBoxColumn10.HeaderText = "Đơn vị";
			this.dataGridViewTextBoxColumn10.MinimumWidth = 120;
			this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
			this.dataGridViewTextBoxColumn10.ReadOnly = true;
			this.dataGridViewTextBoxColumn10.Width = 120;
			this.dataGridViewTextBoxColumn11.DataPropertyName = "Normal_Level_0";
			this.dataGridViewTextBoxColumn11.HeaderText = "Mức BT nữ";
			this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
			this.dataGridViewTextBoxColumn11.ToolTipText = "H";
			this.dataGridViewTextBoxColumn11.Visible = false;
			this.dataGridViewTextBoxColumn12.DataPropertyName = "Normal_Level_1";
			this.dataGridViewTextBoxColumn12.HeaderText = "Mức BT nam";
			this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
			this.dataGridViewTextBoxColumn13.DataPropertyName = "Mota_Them";
			this.dataGridViewTextBoxColumn13.HeaderText = "Mô tả/ Ghi chú";
			this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
			this.dataGridViewTextBoxColumn13.Width = 200;
			this.dataGridViewTextBoxColumn14.HeaderText = "colMeasure_Type";
			this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
			this.dataGridViewTextBoxColumn14.ToolTipText = "H";
			this.dataGridViewTextBoxColumn14.Visible = false;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.optTatca);
			this.panel2.Controls.Add(this.optHieuluc);
			this.panel2.Controls.Add(this.optHethieuluc);
			this.panel2.Location = new global::System.Drawing.Point(610, 18);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(373, 25);
			this.panel2.TabIndex = 472;
			this.optTatca.Checked = true;
			this.optTatca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optTatca.Location = new global::System.Drawing.Point(12, 2);
			this.optTatca.Name = "optTatca";
			this.optTatca.Size = new global::System.Drawing.Size(65, 19);
			this.optTatca.TabIndex = 15;
			this.optTatca.TabStop = true;
			this.optTatca.Text = "Tất cả";
			this.optTatca.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optTatca.CheckedChanged += new global::System.EventHandler(this.optTatca_CheckedChanged);
			this.optHieuluc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optHieuluc.Location = new global::System.Drawing.Point(95, 2);
			this.optHieuluc.Name = "optHieuluc";
			this.optHieuluc.Size = new global::System.Drawing.Size(102, 19);
			this.optHieuluc.TabIndex = 13;
			this.optHieuluc.Text = "Đang dùng";
			this.optHieuluc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optHieuluc.CheckedChanged += new global::System.EventHandler(this.optHieuluc_CheckedChanged);
			this.optHethieuluc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optHethieuluc.Location = new global::System.Drawing.Point(218, 1);
			this.optHethieuluc.Name = "optHethieuluc";
			this.optHethieuluc.Size = new global::System.Drawing.Size(105, 19);
			this.optHethieuluc.TabIndex = 14;
			this.optHethieuluc.Text = "Không dùng";
			this.optHethieuluc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optHethieuluc.CheckedChanged += new global::System.EventHandler(this.optHethieuluc_CheckedChanged);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(539, 22);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 16);
			this.label4.TabIndex = 471;
			this.label4.Text = "Trạng thái";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1041, 736);
			base.Controls.Add(this.tabControl1);
			base.Controls.Add(this.sysColor);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.Name = "frm_dmuc_dichvuCLS_chitiet";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "DANH MỤC CHI TIẾT DỊCH VỤ";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_dichvuCLS_chitiet_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_dichvuCLS_chitiet_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002C22 RID: 11298
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002C23 RID: 11299
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002C24 RID: 11300
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002C25 RID: 11301
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002C26 RID: 11302
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002C27 RID: 11303
		private global::System.Windows.Forms.ToolStripButton cmdDeleteALL;

		// Token: 0x04002C28 RID: 11304
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002C29 RID: 11305
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04002C2A RID: 11306
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04002C2B RID: 11307
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002C2C RID: 11308
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002C2D RID: 11309
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002C2E RID: 11310
		private global::System.Windows.Forms.ToolStripButton cmdImportExcel;

		// Token: 0x04002C2F RID: 11311
		private global::System.Windows.Forms.ToolStripButton cmdSaveAll;

		// Token: 0x04002C30 RID: 11312
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x04002C31 RID: 11313
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x04002C32 RID: 11314
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x04002C33 RID: 11315
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04002C34 RID: 11316
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04002C35 RID: 11317
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04002C36 RID: 11318
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04002C37 RID: 11319
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

		// Token: 0x04002C38 RID: 11320
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

		// Token: 0x04002C39 RID: 11321
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;

		// Token: 0x04002C3A RID: 11322
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;

		// Token: 0x04002C3B RID: 11323
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;

		// Token: 0x04002C3C RID: 11324
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;

		// Token: 0x04002C3D RID: 11325
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;

		// Token: 0x04002C3E RID: 11326
		private global::System.Windows.Forms.ToolStripButton toolStripButton3;

		// Token: 0x04002C3F RID: 11327
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002C40 RID: 11328
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04002C41 RID: 11329
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04002C42 RID: 11330
		private global::Janus.Windows.GridEX.GridEX grdServiceDetail;

		// Token: 0x04002C43 RID: 11331
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04002C44 RID: 11332
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002C45 RID: 11333
		private global::System.Windows.Forms.ToolStripButton cmdConfig;

		// Token: 0x04002C46 RID: 11334
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaiDichvu;

		// Token: 0x04002C47 RID: 11335
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002C48 RID: 11336
		private global::Janus.Windows.EditControls.UIRadioButton optTatca;

		// Token: 0x04002C49 RID: 11337
		private global::Janus.Windows.EditControls.UIRadioButton optHieuluc;

		// Token: 0x04002C4A RID: 11338
		private global::Janus.Windows.EditControls.UIRadioButton optHethieuluc;

		// Token: 0x04002C4B RID: 11339
		private global::System.Windows.Forms.Label label4;
	}
}
