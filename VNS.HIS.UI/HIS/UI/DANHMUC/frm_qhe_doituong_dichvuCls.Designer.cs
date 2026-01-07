namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x020000FF RID: 255
	public partial class frm_qhe_doituong_dichvuCls : global::System.Windows.Forms.Form
	{
		// Token: 0x06001AC8 RID: 6856 RVA: 0x003476F0 File Offset: 0x003458F0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x00347728 File Offset: 0x00345928
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_qhe_doituong_dichvuCls));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoi = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCapNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCauhinh = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCauhinhgia = new global::System.Windows.Forms.ToolStripButton();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.cmdPrintRelationObject = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExportExcel = new global::System.Windows.Forms.ToolStripButton();
			this.cmdClose = new global::System.Windows.Forms.ToolStripButton();
			this.tabControlRelation = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.tabObjectType = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.groupBox5 = new global::System.Windows.Forms.GroupBox();
			this.grdQhe = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdDetailDeleteAll = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSaveObjectAll = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdAdd = new global::Janus.Windows.EditControls.UIButton();
			this.grdObjectType = new global::Janus.Windows.GridEX.GridEX();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.optTatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optHieuluc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optHethieuluc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.optQhe_tatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optCoQhe = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optKhongQhe = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKieuIn = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cboService = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboKhoaTH = new global::Janus.Windows.EditControls.UIComboBox();
			this.chkExpand = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiTabPage3 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdAddServiceDetail = new global::System.Windows.Forms.Button();
			this.cmDeteleServiceDetail = new global::System.Windows.Forms.Button();
			this.groupBox9 = new global::System.Windows.Forms.GroupBox();
			this.chkUpPriceD = new global::System.Windows.Forms.CheckBox();
			this.lnkApply2 = new global::System.Windows.Forms.LinkLabel();
			this.nmDiscountrate2 = new global::System.Windows.Forms.NumericUpDown();
			this.cboDiscountType2 = new global::System.Windows.Forms.ComboBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.cmdSaveObject = new global::System.Windows.Forms.Button();
			this.grdObjectTypeList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdUpdate = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdDeleteServiceDetail = new global::System.Windows.Forms.ToolStripMenuItem();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.gridEXExporter = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabControlRelation).BeginInit();
			this.tabControlRelation.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabObjectType).BeginInit();
			this.tabObjectType.SuspendLayout();
			this.uiTabPage2.SuspendLayout();
			this.groupBox5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQhe).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectType).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.groupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.uiTabPage3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.groupBox9.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmDiscountrate2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectTypeList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.ImageScalingSize = new global::System.Drawing.Size(32, 32);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoi,
				this.cmdCapNhap,
				this.cmdCauhinh,
				this.cmdCauhinhgia,
				this.cmdPrint,
				this.cmdPrintRelationObject,
				this.cmdExportExcel,
				this.cmdClose
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1008, 39);
			this.sysColor.TabIndex = 3;
			this.sysColor.Text = "toolStrip1";
			this.cmdThemMoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoi.Image");
			this.cmdThemMoi.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoi.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoi.Name = "cmdThemMoi";
			this.cmdThemMoi.Size = new global::System.Drawing.Size(96, 36);
			this.cmdThemMoi.Text = "Thêm mới";
			this.cmdThemMoi.Visible = false;
			this.cmdCapNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCapNhap.Image");
			this.cmdCapNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdCapNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCapNhap.Name = "cmdCapNhap";
			this.cmdCapNhap.Size = new global::System.Drawing.Size(115, 36);
			this.cmdCapNhap.Text = "Sửa thông tin ";
			this.cmdCapNhap.Visible = false;
			this.cmdCauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinh.Image");
			this.cmdCauhinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinh.Name = "cmdCauhinh";
			this.cmdCauhinh.Size = new global::System.Drawing.Size(95, 36);
			this.cmdCauhinh.Text = "Cấu hình";
			this.cmdCauhinhgia.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinhgia.Image");
			this.cmdCauhinhgia.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinhgia.Name = "cmdCauhinhgia";
			this.cmdCauhinhgia.Size = new global::System.Drawing.Size(117, 36);
			this.cmdCauhinhgia.Text = "Cấu hình giá";
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(119, 36);
			this.cmdPrint.Text = "In danh sách";
			this.cmdPrintRelationObject.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintRelationObject.Image");
			this.cmdPrintRelationObject.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrintRelationObject.Name = "cmdPrintRelationObject";
			this.cmdPrintRelationObject.Size = new global::System.Drawing.Size(104, 36);
			this.cmdPrintRelationObject.Text = "In giá CLS";
			this.cmdExportExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportExcel.Image");
			this.cmdExportExcel.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExportExcel.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExportExcel.Name = "cmdExportExcel";
			this.cmdExportExcel.Size = new global::System.Drawing.Size(118, 36);
			this.cmdExportExcel.Text = "Export Excel";
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(110, 36);
			this.cmdClose.Text = "Thoát(Esc)";
			this.cmdClose.ToolTipText = "Thoát";
			this.tabControlRelation.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControlRelation.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControlRelation.Location = new global::System.Drawing.Point(0, 39);
			this.tabControlRelation.Name = "tabControlRelation";
			this.tabControlRelation.Size = new global::System.Drawing.Size(1008, 691);
			this.tabControlRelation.TabIndex = 6;
			this.tabControlRelation.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1,
				this.uiTabPage3
			});
			this.tabControlRelation.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage1.Controls.Add(this.tabObjectType);
			this.uiTabPage1.Controls.Add(this.grdList);
			this.uiTabPage1.Controls.Add(this.groupBox1);
			this.uiTabPage1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTabPage1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiTabPage1.Image");
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(1006, 667);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Dịch vụ - đối tượng";
			this.tabObjectType.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabObjectType.Location = new global::System.Drawing.Point(561, 118);
			this.tabObjectType.Name = "tabObjectType";
			this.tabObjectType.Size = new global::System.Drawing.Size(445, 549);
			this.tabObjectType.TabIndex = 14;
			this.tabObjectType.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage2
			});
			this.tabObjectType.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage2.Controls.Add(this.groupBox5);
			this.uiTabPage2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiTabPage2.Image");
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 25);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(443, 523);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Chi tiết giá CLS theo đối tượng";
			this.groupBox5.Controls.Add(this.grdQhe);
			this.groupBox5.Controls.Add(this.panel1);
			this.groupBox5.Controls.Add(this.grdObjectType);
			this.groupBox5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox5.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new global::System.Drawing.Size(443, 523);
			this.groupBox5.TabIndex = 1;
			this.groupBox5.TabStop = false;
			this.grdQhe.BackColor = global::System.Drawing.Color.White;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdQhe_DesignTimeLayout.LayoutString");
			this.grdQhe.DesignTimeLayout = gridEXLayout;
			this.grdQhe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdQhe.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdQhe.GroupByBoxVisible = false;
			this.grdQhe.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdQhe.Location = new global::System.Drawing.Point(3, 19);
			this.grdQhe.Name = "grdQhe";
			this.grdQhe.Size = new global::System.Drawing.Size(437, 431);
			this.grdQhe.TabIndex = 30;
			this.grdQhe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel1.Controls.Add(this.cmdDetailDeleteAll);
			this.panel1.Controls.Add(this.cmdSaveObjectAll);
			this.panel1.Controls.Add(this.cmdDelete);
			this.panel1.Controls.Add(this.cmdAdd);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(3, 450);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(437, 70);
			this.panel1.TabIndex = 28;
			this.cmdDetailDeleteAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDetailDeleteAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDetailDeleteAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDetailDeleteAll.Image");
			this.cmdDetailDeleteAll.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDetailDeleteAll.Location = new global::System.Drawing.Point(230, 33);
			this.cmdDetailDeleteAll.Name = "cmdDetailDeleteAll";
			this.cmdDetailDeleteAll.Size = new global::System.Drawing.Size(96, 30);
			this.cmdDetailDeleteAll.TabIndex = 29;
			this.cmdDetailDeleteAll.Text = "Xóa tất cả";
			this.cmdDetailDeleteAll.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSaveObjectAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaveObjectAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveObjectAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveObjectAll.Image");
			this.cmdSaveObjectAll.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveObjectAll.Location = new global::System.Drawing.Point(330, 33);
			this.cmdSaveObjectAll.Name = "cmdSaveObjectAll";
			this.cmdSaveObjectAll.Size = new global::System.Drawing.Size(96, 30);
			this.cmdSaveObjectAll.TabIndex = 28;
			this.cmdSaveObjectAll.Text = "Ghi";
			this.cmdSaveObjectAll.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(130, 33);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(96, 30);
			this.cmdDelete.TabIndex = 27;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdAdd.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAdd.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAdd.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAdd.Image");
			this.cmdAdd.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAdd.Location = new global::System.Drawing.Point(30, 33);
			this.cmdAdd.Name = "cmdAdd";
			this.cmdAdd.Size = new global::System.Drawing.Size(96, 30);
			this.cmdAdd.TabIndex = 26;
			this.cmdAdd.Text = "Thêm";
			this.cmdAdd.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.grdObjectType.BackColor = global::System.Drawing.Color.Silver;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdObjectType_DesignTimeLayout.LayoutString");
			this.grdObjectType.DesignTimeLayout = gridEXLayout2;
			this.grdObjectType.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdObjectType.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdObjectType.GroupByBoxVisible = false;
			this.grdObjectType.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdObjectType.Location = new global::System.Drawing.Point(3, 19);
			this.grdObjectType.Name = "grdObjectType";
			this.grdObjectType.Size = new global::System.Drawing.Size(437, 0);
			this.grdObjectType.TabIndex = 26;
			this.grdObjectType.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.AlternatingColors = true;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout3;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 118);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(561, 549);
			this.grdList.TabIndex = 13;
			this.grdList.UseGroupRowSelector = true;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.groupBox1.Controls.Add(this.panel2);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.panel3);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.cboKieuIn);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.lblMsg);
			this.groupBox1.Controls.Add(this.cboService);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.cboKhoaTH);
			this.groupBox1.Controls.Add(this.chkExpand);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1006, 118);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin tìm kiếm";
			this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.optTatca);
			this.panel2.Controls.Add(this.optHieuluc);
			this.panel2.Controls.Add(this.optHethieuluc);
			this.panel2.Location = new global::System.Drawing.Point(622, 20);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(373, 25);
			this.panel2.TabIndex = 470;
			this.optTatca.Checked = true;
			this.optTatca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optTatca.Location = new global::System.Drawing.Point(12, 2);
			this.optTatca.Name = "optTatca";
			this.optTatca.Size = new global::System.Drawing.Size(65, 19);
			this.optTatca.TabIndex = 15;
			this.optTatca.TabStop = true;
			this.optTatca.Text = "Tất cả";
			this.optTatca.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optHieuluc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optHieuluc.Location = new global::System.Drawing.Point(95, 2);
			this.optHieuluc.Name = "optHieuluc";
			this.optHieuluc.Size = new global::System.Drawing.Size(102, 19);
			this.optHieuluc.TabIndex = 13;
			this.optHieuluc.Text = "Đang dùng";
			this.optHieuluc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optHethieuluc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optHethieuluc.Location = new global::System.Drawing.Point(218, 1);
			this.optHethieuluc.Name = "optHethieuluc";
			this.optHethieuluc.Size = new global::System.Drawing.Size(105, 19);
			this.optHethieuluc.TabIndex = 14;
			this.optHethieuluc.Text = "Không dùng";
			this.optHethieuluc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(539, 24);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 16);
			this.label4.TabIndex = 469;
			this.label4.Text = "Trạng thái";
			this.panel3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.optQhe_tatca);
			this.panel3.Controls.Add(this.optCoQhe);
			this.panel3.Controls.Add(this.optKhongQhe);
			this.panel3.Location = new global::System.Drawing.Point(622, 48);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(373, 25);
			this.panel3.TabIndex = 468;
			this.optQhe_tatca.Checked = true;
			this.optQhe_tatca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optQhe_tatca.Location = new global::System.Drawing.Point(12, 2);
			this.optQhe_tatca.Name = "optQhe_tatca";
			this.optQhe_tatca.Size = new global::System.Drawing.Size(65, 19);
			this.optQhe_tatca.TabIndex = 15;
			this.optQhe_tatca.TabStop = true;
			this.optQhe_tatca.Text = "Tất cả";
			this.optQhe_tatca.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optCoQhe.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optCoQhe.Location = new global::System.Drawing.Point(95, 2);
			this.optCoQhe.Name = "optCoQhe";
			this.optCoQhe.Size = new global::System.Drawing.Size(102, 19);
			this.optCoQhe.TabIndex = 13;
			this.optCoQhe.Text = "Có quan hệ";
			this.optCoQhe.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.optKhongQhe.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optKhongQhe.Location = new global::System.Drawing.Point(218, 2);
			this.optKhongQhe.Name = "optKhongQhe";
			this.optKhongQhe.Size = new global::System.Drawing.Size(142, 19);
			this.optKhongQhe.TabIndex = 14;
			this.optKhongQhe.Text = "Không có quan hệ";
			this.optKhongQhe.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(535, 53);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 16);
			this.label3.TabIndex = 467;
			this.label3.Text = "Quan hệ giá:";
			this.cboKieuIn.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Có giá quan hệ";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Chưa có giá quan hệ";
			uicomboBoxItem3.Value = 2;
			this.cboKieuIn.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboKieuIn.Location = new global::System.Drawing.Point(128, 73);
			this.cboKieuIn.MaxDropDownItems = 30;
			this.cboKieuIn.Name = "cboKieuIn";
			this.cboKieuIn.SelectedIndex = 0;
			this.cboKieuIn.SelectedItemFormatStyle.BackColor = global::System.Drawing.Color.Teal;
			this.cboKieuIn.SelectedItemFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKieuIn.SelectInDataSource = true;
			this.cboKieuIn.Size = new global::System.Drawing.Size(392, 22);
			this.cboKieuIn.TabIndex = 29;
			this.cboKieuIn.Text = "Tất cả";
			this.cboKieuIn.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.cboKieuIn.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(45, 76);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(77, 16);
			this.label2.TabIndex = 28;
			this.label2.Text = "Nội dung in:";
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 97);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(1000, 18);
			this.lblMsg.TabIndex = 26;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboService.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboService.Location = new global::System.Drawing.Point(128, 21);
			this.cboService.MaxDropDownItems = 30;
			this.cboService.Name = "cboService";
			this.cboService.SelectedItemFormatStyle.BackColor = global::System.Drawing.Color.Teal;
			this.cboService.SelectedItemFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboService.SelectInDataSource = true;
			this.cboService.Size = new global::System.Drawing.Size(392, 22);
			this.cboService.TabIndex = 25;
			this.cboService.Text = "Dịch vụ";
			this.cboService.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(68, 24);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(54, 16);
			this.label1.TabIndex = 24;
			this.label1.Text = "Dịch vụ:";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(41, 52);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(81, 16);
			this.label6.TabIndex = 22;
			this.label6.Text = "Khoa áp giá:";
			this.cboKhoaTH.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoaTH.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "--- Chọn ---";
			uicomboBoxItem4.Value = -1;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Hiệu lực";
			uicomboBoxItem5.Value = 1;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Không hiệu lực";
			uicomboBoxItem6.Value = 0;
			this.cboKhoaTH.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboKhoaTH.Location = new global::System.Drawing.Point(128, 47);
			this.cboKhoaTH.Name = "cboKhoaTH";
			this.cboKhoaTH.Size = new global::System.Drawing.Size(392, 22);
			this.cboKhoaTH.TabIndex = 21;
			this.cboKhoaTH.Text = "Khoa Thực Hiện";
			this.cboKhoaTH.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkExpand.AutoSize = true;
			this.chkExpand.Location = new global::System.Drawing.Point(1122, 104);
			this.chkExpand.Name = "chkExpand";
			this.chkExpand.Size = new global::System.Drawing.Size(56, 17);
			this.chkExpand.TabIndex = 14;
			this.chkExpand.Text = "&Thu lại";
			this.chkExpand.Visible = false;
			this.uiTabPage3.Controls.Add(this.uiGroupBox1);
			this.uiTabPage3.Controls.Add(this.groupBox9);
			this.uiTabPage3.Controls.Add(this.grdObjectTypeList);
			this.uiTabPage3.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage3.Name = "uiTabPage3";
			this.uiTabPage3.Size = new global::System.Drawing.Size(1080, 650);
			this.uiTabPage3.TabStop = true;
			this.uiTabPage3.TabVisible = false;
			this.uiTabPage3.Text = "Quan hệ đối tượng-dịch vụ";
			this.uiGroupBox1.Controls.Add(this.cmdAddServiceDetail);
			this.uiGroupBox1.Controls.Add(this.cmDeteleServiceDetail);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(271, 528);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(809, 50);
			this.uiGroupBox1.TabIndex = 32;
			this.uiGroupBox1.Text = "&Chức năng";
			this.cmdAddServiceDetail.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddServiceDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddServiceDetail.Image");
			this.cmdAddServiceDetail.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdAddServiceDetail.Location = new global::System.Drawing.Point(605, 9);
			this.cmdAddServiceDetail.Name = "cmdAddServiceDetail";
			this.cmdAddServiceDetail.Size = new global::System.Drawing.Size(97, 32);
			this.cmdAddServiceDetail.TabIndex = 30;
			this.cmdAddServiceDetail.Text = "Thêm";
			this.cmdAddServiceDetail.UseVisualStyleBackColor = true;
			this.cmDeteleServiceDetail.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmDeteleServiceDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmDeteleServiceDetail.Image");
			this.cmDeteleServiceDetail.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmDeteleServiceDetail.Location = new global::System.Drawing.Point(708, 9);
			this.cmDeteleServiceDetail.Name = "cmDeteleServiceDetail";
			this.cmDeteleServiceDetail.Size = new global::System.Drawing.Size(95, 32);
			this.cmDeteleServiceDetail.TabIndex = 31;
			this.cmDeteleServiceDetail.Text = "Xóa";
			this.cmDeteleServiceDetail.UseVisualStyleBackColor = true;
			this.groupBox9.Controls.Add(this.chkUpPriceD);
			this.groupBox9.Controls.Add(this.lnkApply2);
			this.groupBox9.Controls.Add(this.nmDiscountrate2);
			this.groupBox9.Controls.Add(this.cboDiscountType2);
			this.groupBox9.Controls.Add(this.label16);
			this.groupBox9.Controls.Add(this.label17);
			this.groupBox9.Controls.Add(this.cmdSaveObject);
			this.groupBox9.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.groupBox9.Location = new global::System.Drawing.Point(271, 578);
			this.groupBox9.Name = "groupBox9";
			this.groupBox9.Size = new global::System.Drawing.Size(809, 72);
			this.groupBox9.TabIndex = 30;
			this.groupBox9.TabStop = false;
			this.chkUpPriceD.AutoSize = true;
			this.chkUpPriceD.Location = new global::System.Drawing.Point(99, 43);
			this.chkUpPriceD.Name = "chkUpPriceD";
			this.chkUpPriceD.Size = new global::System.Drawing.Size(196, 19);
			this.chkUpPriceD.TabIndex = 24;
			this.chkUpPriceD.Text = "Điều chỉnh tăng so với giá gốc?";
			this.chkUpPriceD.UseVisualStyleBackColor = true;
			this.chkUpPriceD.Visible = false;
			this.lnkApply2.AutoSize = true;
			this.lnkApply2.Font = new global::System.Drawing.Font("Tahoma", 9.75f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkApply2.Location = new global::System.Drawing.Point(393, 42);
			this.lnkApply2.Name = "lnkApply2";
			this.lnkApply2.Size = new global::System.Drawing.Size(118, 16);
			this.lnkApply2.TabIndex = 25;
			this.lnkApply2.TabStop = true;
			this.lnkApply2.Text = "Áp dụng giá mới?";
			this.nmDiscountrate2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.nmDiscountrate2;
			int[] array = new int[4];
			array[0] = 1000;
			numericUpDown.Increment = new decimal(array);
			this.nmDiscountrate2.Location = new global::System.Drawing.Point(396, 15);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nmDiscountrate2;
			array = new int[4];
			array[0] = 1000000000;
			numericUpDown2.Maximum = new decimal(array);
			this.nmDiscountrate2.Name = "nmDiscountrate2";
			this.nmDiscountrate2.Size = new global::System.Drawing.Size(149, 22);
			this.nmDiscountrate2.TabIndex = 23;
			this.nmDiscountrate2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.cboDiscountType2.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDiscountType2.FormattingEnabled = true;
			this.cboDiscountType2.Items.AddRange(new object[]
			{
				"Phần trăm %",
				"Tiền Vnđ"
			});
			this.cboDiscountType2.Location = new global::System.Drawing.Point(99, 16);
			this.cboDiscountType2.Name = "cboDiscountType2";
			this.cboDiscountType2.Size = new global::System.Drawing.Size(176, 23);
			this.cboDiscountType2.TabIndex = 20;
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(282, 19);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(102, 15);
			this.label16.TabIndex = 22;
			this.label16.Text = "Lượng điều chỉnh";
			this.label17.AutoSize = true;
			this.label17.Location = new global::System.Drawing.Point(9, 19);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(95, 15);
			this.label17.TabIndex = 21;
			this.label17.Text = "Kiểu điều chỉnh:";
			this.cmdSaveObject.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaveObject.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveObject.Image");
			this.cmdSaveObject.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSaveObject.Location = new global::System.Drawing.Point(687, 16);
			this.cmdSaveObject.Name = "cmdSaveObject";
			this.cmdSaveObject.Size = new global::System.Drawing.Size(116, 44);
			this.cmdSaveObject.TabIndex = 26;
			this.cmdSaveObject.Text = "Lưu thông tin";
			this.cmdSaveObject.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdSaveObject.UseVisualStyleBackColor = true;
			this.grdObjectTypeList.ColumnAutoResize = true;
			this.grdObjectTypeList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdObjectTypeList_DesignTimeLayout.LayoutString");
			this.grdObjectTypeList.DesignTimeLayout = gridEXLayout4;
			this.grdObjectTypeList.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.grdObjectTypeList.DynamicFiltering = true;
			this.grdObjectTypeList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdObjectTypeList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdObjectTypeList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdObjectTypeList.GroupByBoxVisible = false;
			this.grdObjectTypeList.Location = new global::System.Drawing.Point(0, 0);
			this.grdObjectTypeList.Name = "grdObjectTypeList";
			this.grdObjectTypeList.Size = new global::System.Drawing.Size(271, 650);
			this.grdObjectTypeList.TabIndex = 3;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdUpdate,
				this.cmdDeleteServiceDetail
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(181, 48);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(180, 22);
			this.cmdUpdate.Text = "Cập nhập thông tin ";
			this.cmdDeleteServiceDetail.Name = "cmdDeleteServiceDetail";
			this.cmdDeleteServiceDetail.Size = new global::System.Drawing.Size(180, 22);
			this.cmdDeleteServiceDetail.Text = "Xóa dịch vụ";
			this.cmdDeleteServiceDetail.Visible = false;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.tabControlRelation);
			base.Controls.Add(this.sysColor);
			base.Name = "frm_qhe_doituong_dichvuCls";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quan hệ giá dịch vụ CLS";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabControlRelation).EndInit();
			this.tabControlRelation.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabObjectType).EndInit();
			this.tabObjectType.ResumeLayout(false);
			this.uiTabPage2.ResumeLayout(false);
			this.groupBox5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdQhe).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectType).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.uiTabPage3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.groupBox9.ResumeLayout(false);
			this.groupBox9.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmDiscountrate2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectTypeList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002B6B RID: 11115
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B6C RID: 11116
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002B6D RID: 11117
		private global::System.Windows.Forms.ToolStripButton cmdClose;

		// Token: 0x04002B6E RID: 11118
		private global::Janus.Windows.UI.Tab.UITab tabControlRelation;

		// Token: 0x04002B6F RID: 11119
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04002B70 RID: 11120
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002B71 RID: 11121
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04002B72 RID: 11122
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002B73 RID: 11123
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04002B74 RID: 11124
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter;

		// Token: 0x04002B75 RID: 11125
		private global::System.Windows.Forms.ToolStripButton cmdExportExcel;

		// Token: 0x04002B76 RID: 11126
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage3;

		// Token: 0x04002B77 RID: 11127
		private global::Janus.Windows.GridEX.GridEX grdObjectTypeList;

		// Token: 0x04002B78 RID: 11128
		private global::System.Windows.Forms.GroupBox groupBox9;

		// Token: 0x04002B79 RID: 11129
		private global::System.Windows.Forms.CheckBox chkUpPriceD;

		// Token: 0x04002B7A RID: 11130
		private global::System.Windows.Forms.LinkLabel lnkApply2;

		// Token: 0x04002B7B RID: 11131
		private global::System.Windows.Forms.NumericUpDown nmDiscountrate2;

		// Token: 0x04002B7C RID: 11132
		private global::System.Windows.Forms.ComboBox cboDiscountType2;

		// Token: 0x04002B7D RID: 11133
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002B7E RID: 11134
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04002B7F RID: 11135
		private global::System.Windows.Forms.Button cmdSaveObject;

		// Token: 0x04002B80 RID: 11136
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002B81 RID: 11137
		private global::System.Windows.Forms.Button cmdAddServiceDetail;

		// Token: 0x04002B82 RID: 11138
		private global::System.Windows.Forms.Button cmDeteleServiceDetail;

		// Token: 0x04002B83 RID: 11139
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04002B84 RID: 11140
		private global::System.Windows.Forms.ToolStripMenuItem cmdUpdate;

		// Token: 0x04002B85 RID: 11141
		private global::Janus.Windows.EditControls.UICheckBox chkExpand;

		// Token: 0x04002B86 RID: 11142
		private global::System.Windows.Forms.ToolStripMenuItem cmdDeleteServiceDetail;

		// Token: 0x04002B87 RID: 11143
		private global::System.Windows.Forms.ToolStripButton cmdPrintRelationObject;

		// Token: 0x04002B88 RID: 11144
		private global::System.Windows.Forms.ToolStripButton cmdThemMoi;

		// Token: 0x04002B89 RID: 11145
		private global::System.Windows.Forms.ToolStripButton cmdCapNhap;

		// Token: 0x04002B8A RID: 11146
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002B8B RID: 11147
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaTH;

		// Token: 0x04002B8C RID: 11148
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002B8D RID: 11149
		private global::Janus.Windows.UI.Tab.UITab tabObjectType;

		// Token: 0x04002B8E RID: 11150
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x04002B8F RID: 11151
		private global::System.Windows.Forms.GroupBox groupBox5;

		// Token: 0x04002B90 RID: 11152
		private global::Janus.Windows.EditControls.UIComboBox cboService;

		// Token: 0x04002B91 RID: 11153
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002B92 RID: 11154
		private global::Janus.Windows.GridEX.GridEX grdQhe;

		// Token: 0x04002B93 RID: 11155
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002B94 RID: 11156
		private global::Janus.Windows.GridEX.GridEX grdObjectType;

		// Token: 0x04002B95 RID: 11157
		private global::Janus.Windows.EditControls.UIButton cmdDetailDeleteAll;

		// Token: 0x04002B96 RID: 11158
		private global::Janus.Windows.EditControls.UIButton cmdSaveObjectAll;

		// Token: 0x04002B97 RID: 11159
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04002B98 RID: 11160
		private global::Janus.Windows.EditControls.UIButton cmdAdd;

		// Token: 0x04002B99 RID: 11161
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002B9A RID: 11162
		private global::Janus.Windows.EditControls.UIComboBox cboKieuIn;

		// Token: 0x04002B9B RID: 11163
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002B9C RID: 11164
		private global::System.Windows.Forms.ToolStripButton cmdCauhinh;

		// Token: 0x04002B9D RID: 11165
		private global::System.Windows.Forms.ToolStripButton cmdCauhinhgia;

		// Token: 0x04002B9E RID: 11166
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04002B9F RID: 11167
		private global::Janus.Windows.EditControls.UIRadioButton optQhe_tatca;

		// Token: 0x04002BA0 RID: 11168
		private global::Janus.Windows.EditControls.UIRadioButton optCoQhe;

		// Token: 0x04002BA1 RID: 11169
		private global::Janus.Windows.EditControls.UIRadioButton optKhongQhe;

		// Token: 0x04002BA2 RID: 11170
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002BA3 RID: 11171
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002BA4 RID: 11172
		private global::Janus.Windows.EditControls.UIRadioButton optTatca;

		// Token: 0x04002BA5 RID: 11173
		private global::Janus.Windows.EditControls.UIRadioButton optHieuluc;

		// Token: 0x04002BA6 RID: 11174
		private global::Janus.Windows.EditControls.UIRadioButton optHethieuluc;

		// Token: 0x04002BA7 RID: 11175
		private global::System.Windows.Forms.Label label4;
	}
}
