namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000103 RID: 259
	public partial class frm_dmuc_dichvucls : global::System.Windows.Forms.Form
	{
		// Token: 0x06001B47 RID: 6983 RVA: 0x0035C02C File Offset: 0x0035A22C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x0035C064 File Offset: 0x0035A264
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_dichvucls));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSaveAll = new global::System.Windows.Forms.ToolStripButton();
			this.cmdDeleteALL = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboPhongthuchien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboDepartment = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cbonhombaocao = new global::System.Windows.Forms.ComboBox();
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboServiceType = new global::System.Windows.Forms.ComboBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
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
			this.sysColor.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdSaveAll,
				this.cmdDeleteALL,
				this.toolStripSeparator3,
				this.cmdPrint,
				this.toolStripSeparator5,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1008, 39);
			this.sysColor.TabIndex = 1;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(96, 36);
			this.cmdNew.Text = "Thêm mới";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(89, 36);
			this.cmdEdit.Text = "Cập nhật";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(60, 36);
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdSaveAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveAll.Image");
			this.cmdSaveAll.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSaveAll.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSaveAll.Name = "cmdSaveAll";
			this.cmdSaveAll.Size = new global::System.Drawing.Size(107, 36);
			this.cmdSaveAll.Text = "Lưu toàn bộ";
			this.cmdSaveAll.Visible = false;
			this.cmdSaveAll.Click += new global::System.EventHandler(this.cmdSaveAll_Click);
			this.cmdDeleteALL.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDeleteALL.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDeleteALL.Image");
			this.cmdDeleteALL.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDeleteALL.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDeleteALL.Name = "cmdDeleteALL";
			this.cmdDeleteALL.Size = new global::System.Drawing.Size(92, 36);
			this.cmdDeleteALL.Text = "Xoá chọn";
			this.cmdDeleteALL.ToolTipText = "Xóa các bản ghi đang chọn";
			this.cmdDeleteALL.Click += new global::System.EventHandler(this.cmdDeleteALL_Click);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(6, 39);
			this.cmdPrint.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(113, 36);
			this.cmdPrint.Text = "In danh sách";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new global::System.Drawing.Size(6, 39);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(102, 36);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(0, 39);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1008, 99);
			this.tabControl1.TabIndex = 2;
			this.tabPage2.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage2.Controls.Add(this.label3);
			this.tabPage2.Controls.Add(this.cboPhongthuchien);
			this.tabPage2.Controls.Add(this.label4);
			this.tabPage2.Controls.Add(this.cboDepartment);
			this.tabPage2.Controls.Add(this.label2);
			this.tabPage2.Controls.Add(this.cbonhombaocao);
			this.tabPage2.Controls.Add(this.cmdSearch);
			this.tabPage2.Controls.Add(this.label1);
			this.tabPage2.Controls.Add(this.cboServiceType);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(1000, 70);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Thông tin ";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(419, 41);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(125, 23);
			this.label3.TabIndex = 114;
			this.label3.Text = "Phòng thực hiện";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboPhongthuchien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboPhongthuchien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboPhongthuchien.Location = new global::System.Drawing.Point(550, 40);
			this.cboPhongthuchien.Name = "cboPhongthuchien";
			this.cboPhongthuchien.Size = new global::System.Drawing.Size(243, 22);
			this.cboPhongthuchien.TabIndex = 113;
			this.cboPhongthuchien.Text = "Khoa thực hiện";
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(3, 39);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(125, 23);
			this.label4.TabIndex = 111;
			this.label4.Text = "Khoa thực hiện";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDepartment.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDepartment.Location = new global::System.Drawing.Point(132, 39);
			this.cboDepartment.Name = "cboDepartment";
			this.cboDepartment.Size = new global::System.Drawing.Size(284, 22);
			this.cboDepartment.TabIndex = 110;
			this.cboDepartment.Text = "Khoa thực hiện";
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(420, 11);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(125, 23);
			this.label2.TabIndex = 109;
			this.label2.Text = "Nhóm báo cáo";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhombaocao.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cbonhombaocao.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbonhombaocao.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhombaocao.FormattingEnabled = true;
			this.cbonhombaocao.Location = new global::System.Drawing.Point(550, 9);
			this.cbonhombaocao.Name = "cbonhombaocao";
			this.cbonhombaocao.Size = new global::System.Drawing.Size(243, 24);
			this.cbonhombaocao.TabIndex = 108;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSearch.Location = new global::System.Drawing.Point(799, 13);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(193, 53);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.UseVisualStyleBackColor = true;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.label1.Location = new global::System.Drawing.Point(3, 13);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(125, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "Kiểu dịch vụ";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboServiceType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboServiceType.FormattingEnabled = true;
			this.cboServiceType.Location = new global::System.Drawing.Point(132, 10);
			this.cboServiceType.Name = "cboServiceType";
			this.cboServiceType.Size = new global::System.Drawing.Size(284, 24);
			this.cboServiceType.TabIndex = 0;
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Controls.Add(this.uiStatusBar2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel1.Location = new global::System.Drawing.Point(0, 138);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 424);
			this.panel1.TabIndex = 3;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1008, 401);
			this.grdList.TabIndex = 13;
			this.grdList.UseGroupRowSelector = true;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 401);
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
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 23);
			this.uiStatusBar2.TabIndex = 12;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.gridEXPrintDocument1.GridEX = this.grdList;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.dataGridViewTextBoxColumn1.DataPropertyName = "Service_ID";
			this.dataGridViewTextBoxColumn1.HeaderText = "ID";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			this.dataGridViewTextBoxColumn1.ReadOnly = true;
			this.dataGridViewTextBoxColumn1.Width = 40;
			this.dataGridViewTextBoxColumn2.DataPropertyName = "ServiceType_ID";
			this.dataGridViewTextBoxColumn2.HeaderText = "Tên kiểu dịch vụ";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			this.dataGridViewTextBoxColumn2.ReadOnly = true;
			this.dataGridViewTextBoxColumn2.Width = 250;
			this.dataGridViewTextBoxColumn3.DataPropertyName = "ServiceCode";
			this.dataGridViewTextBoxColumn3.HeaderText = "Mã dịch vụ";
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			this.dataGridViewTextBoxColumn3.ReadOnly = true;
			this.dataGridViewTextBoxColumn3.Width = 200;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "Service_Name";
			this.dataGridViewTextBoxColumn4.HeaderText = "Tên dịch vụ";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.ReadOnly = true;
			this.dataGridViewTextBoxColumn4.Width = 300;
			this.dataGridViewTextBoxColumn5.DataPropertyName = "Price";
			dataGridViewCellStyle.Format = "0,0";
			this.dataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle;
			this.dataGridViewTextBoxColumn5.HeaderText = "Giá";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			this.dataGridViewTextBoxColumn5.ReadOnly = true;
			this.dataGridViewTextBoxColumn5.Width = 200;
			this.dataGridViewTextBoxColumn6.DataPropertyName = "intOrder";
			this.dataGridViewTextBoxColumn6.HeaderText = "Thứ tự";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			this.dataGridViewTextBoxColumn6.ReadOnly = true;
			this.dataGridViewTextBoxColumn7.DataPropertyName = "Mota_Them";
			this.dataGridViewTextBoxColumn7.HeaderText = "Miêu tả";
			this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
			this.dataGridViewTextBoxColumn7.ReadOnly = true;
			this.dataGridViewTextBoxColumn7.Width = 250;
			this.dataGridViewTextBoxColumn8.DataPropertyName = "Valid";
			this.dataGridViewTextBoxColumn8.HeaderText = "colValid";
			this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
			this.dataGridViewTextBoxColumn8.Visible = false;
			this.dataGridViewTextBoxColumn9.DataPropertyName = "ServiceType_ID";
			this.dataGridViewTextBoxColumn9.HeaderText = "colServiceType_ID";
			this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
			this.dataGridViewTextBoxColumn9.ToolTipText = "H";
			this.dataGridViewTextBoxColumn9.Visible = false;
			this.dataGridViewTextBoxColumn10.DataPropertyName = "Htech_Service";
			this.dataGridViewTextBoxColumn10.HeaderText = "colHtech_Service";
			this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
			this.dataGridViewTextBoxColumn10.ToolTipText = "H";
			this.dataGridViewTextBoxColumn10.Visible = false;
			this.dataGridViewTextBoxColumn11.DataPropertyName = "Service_Detail";
			this.dataGridViewTextBoxColumn11.HeaderText = "colService_Detail";
			this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
			this.dataGridViewTextBoxColumn11.ToolTipText = "H";
			this.dataGridViewTextBoxColumn11.Visible = false;
			base.AcceptButton = this.cmdSearch;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1008, 562);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.tabControl1);
			base.Controls.Add(this.sysColor);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "frm_dmuc_dichvucls";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "DANH SÁCH DỊCH VỤ";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_dichvucls_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_dichvucls_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage2.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002C8E RID: 11406
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002C8F RID: 11407
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002C90 RID: 11408
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002C91 RID: 11409
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002C92 RID: 11410
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002C93 RID: 11411
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002C94 RID: 11412
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002C95 RID: 11413
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002C96 RID: 11414
		private global::System.Windows.Forms.ToolStripButton cmdDeleteALL;

		// Token: 0x04002C97 RID: 11415
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x04002C98 RID: 11416
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002C99 RID: 11417
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04002C9A RID: 11418
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04002C9B RID: 11419
		private global::System.Windows.Forms.Button cmdSearch;

		// Token: 0x04002C9C RID: 11420
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002C9D RID: 11421
		private global::System.Windows.Forms.ComboBox cboServiceType;

		// Token: 0x04002C9E RID: 11422
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002C9F RID: 11423
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator5;

		// Token: 0x04002CA0 RID: 11424
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x04002CA1 RID: 11425
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x04002CA2 RID: 11426
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x04002CA3 RID: 11427
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04002CA4 RID: 11428
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04002CA5 RID: 11429
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04002CA6 RID: 11430
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04002CA7 RID: 11431
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

		// Token: 0x04002CA8 RID: 11432
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

		// Token: 0x04002CA9 RID: 11433
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;

		// Token: 0x04002CAA RID: 11434
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;

		// Token: 0x04002CAB RID: 11435
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04002CAC RID: 11436
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002CAD RID: 11437
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04002CAE RID: 11438
		private global::System.Windows.Forms.ToolStripButton cmdSaveAll;

		// Token: 0x04002CAF RID: 11439
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002CB0 RID: 11440
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04002CB1 RID: 11441
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002CB2 RID: 11442
		private global::Janus.Windows.EditControls.UIComboBox cboPhongthuchien;

		// Token: 0x04002CB3 RID: 11443
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002CB4 RID: 11444
		private global::Janus.Windows.EditControls.UIComboBox cboDepartment;

		// Token: 0x04002CB5 RID: 11445
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002CB6 RID: 11446
		private global::System.Windows.Forms.ComboBox cbonhombaocao;
	}
}
