namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000EC RID: 236
	public partial class frm_qhe_doituong_thuoc_coban : global::System.Windows.Forms.Form
	{
		// Token: 0x060016DD RID: 5853 RVA: 0x002CEB38 File Offset: 0x002CCD38
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x002CEB70 File Offset: 0x002CCD70
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_qhe_doituong_thuoc_coban));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoi = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCapNhap = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXoathuoc = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdCauhinh = new global::System.Windows.Forms.ToolStripButton();
			this.cmdCauhinhgia = new global::System.Windows.Forms.ToolStripButton();
			this.cmdIndanhsachthuoc = new global::System.Windows.Forms.ToolStripButton();
			this.cmdInGiathuoc = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExportExcel = new global::System.Windows.Forms.ToolStripButton();
			this.cmdClose = new global::System.Windows.Forms.ToolStripButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.ctxThuoc = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuUpdate = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHethieuluc = new global::System.Windows.Forms.ToolStripMenuItem();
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
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.optTatcachia = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optCochia = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optKhongchia = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.optQhe_tatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optCoQhe = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optKhongQhe = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.optTatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optHieuluc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optHethieuluc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cboloaithuoc = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lblKhoaThien = new global::System.Windows.Forms.Label();
			this.cboKhoaTH = new global::Janus.Windows.EditControls.UIComboBox();
			this.chkExpand = new global::Janus.Windows.EditControls.UICheckBox();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.gridEXExporter = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdDieuChinh = new global::Janus.Windows.GridEX.GridEX();
			this.uiButton1 = new global::Janus.Windows.EditControls.UIButton();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.ctxThuoc.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabObjectType).BeginInit();
			this.tabObjectType.SuspendLayout();
			this.uiTabPage2.SuspendLayout();
			this.groupBox5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQhe).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectType).BeginInit();
			this.uiTabPage1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.panel4.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDieuChinh).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.Color.AliceBlue;
			this.sysColor.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.ImageScalingSize = new global::System.Drawing.Size(24, 24);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoi,
				this.cmdCapNhap,
				this.cmdXoathuoc,
				this.toolStripSeparator1,
				this.cmdCauhinh,
				this.cmdCauhinhgia,
				this.cmdIndanhsachthuoc,
				this.cmdInGiathuoc,
				this.cmdExportExcel,
				this.cmdClose
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1196, 31);
			this.sysColor.TabIndex = 3;
			this.sysColor.Text = "toolStrip1";
			this.cmdThemMoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoi.Image");
			this.cmdThemMoi.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoi.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoi.Name = "cmdThemMoi";
			this.cmdThemMoi.Size = new global::System.Drawing.Size(125, 28);
			this.cmdThemMoi.Text = "Thêm mới thuốc";
			this.cmdThemMoi.ToolTipText = "Nhấn vào đây để thêm nhanh thuốc mới(Ctrl+N)";
			this.cmdCapNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCapNhap.Image");
			this.cmdCapNhap.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdCapNhap.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCapNhap.Name = "cmdCapNhap";
			this.cmdCapNhap.Size = new global::System.Drawing.Size(118, 28);
			this.cmdCapNhap.Text = "Cập nhật thuốc";
			this.cmdCapNhap.ToolTipText = "Nhấn vào đây để cập nhật thông tin thuốc đang chọn(Ctrl+E)";
			this.cmdXoathuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoathuoc.Image");
			this.cmdXoathuoc.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoathuoc.Name = "cmdXoathuoc";
			this.cmdXoathuoc.Size = new global::System.Drawing.Size(89, 28);
			this.cmdXoathuoc.Text = "Xóa thuốc";
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 31);
			this.cmdCauhinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinh.Image");
			this.cmdCauhinh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinh.Name = "cmdCauhinh";
			this.cmdCauhinh.Size = new global::System.Drawing.Size(85, 28);
			this.cmdCauhinh.Text = "Cấu hình";
			this.cmdCauhinhgia.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauhinhgia.Image");
			this.cmdCauhinhgia.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdCauhinhgia.Name = "cmdCauhinhgia";
			this.cmdCauhinhgia.Size = new global::System.Drawing.Size(105, 28);
			this.cmdCauhinhgia.Text = "Cấu hình giá";
			this.cmdIndanhsachthuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdIndanhsachthuoc.Image");
			this.cmdIndanhsachthuoc.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdIndanhsachthuoc.Name = "cmdIndanhsachthuoc";
			this.cmdIndanhsachthuoc.Size = new global::System.Drawing.Size(106, 28);
			this.cmdIndanhsachthuoc.Text = "In danh sách";
			this.cmdIndanhsachthuoc.ToolTipText = "In danh sách thuốc(Ctrl+P)";
			this.cmdInGiathuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInGiathuoc.Image");
			this.cmdInGiathuoc.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInGiathuoc.Name = "cmdInGiathuoc";
			this.cmdInGiathuoc.Size = new global::System.Drawing.Size(98, 28);
			this.cmdInGiathuoc.Text = "In giá thuốc";
			this.cmdInGiathuoc.ToolTipText = "In danh sách giá thuốc (Alt+P)";
			this.cmdExportExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportExcel.Image");
			this.cmdExportExcel.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExportExcel.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExportExcel.Name = "cmdExportExcel";
			this.cmdExportExcel.Size = new global::System.Drawing.Size(101, 28);
			this.cmdExportExcel.Text = "Export Excel";
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(95, 28);
			this.cmdClose.Text = "Thoát(Esc)";
			this.cmdClose.ToolTipText = "Thoát";
			this.grdList.AlternatingColors = true;
			this.grdList.ContextMenuStrip = this.ctxThuoc;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 149);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(751, 581);
			this.grdList.TabIndex = 15;
			this.toolTip1.SetToolTip(this.grdList, "Nhấn phím F5 để nạp lại dữ liệu");
			this.grdList.UseGroupRowSelector = true;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdList.DoubleClick += new global::System.EventHandler(this.cmdCapNhap_Click);
			this.ctxThuoc.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuUpdate,
				this.mnuDelete,
				this.mnuHethieuluc
			});
			this.ctxThuoc.Name = "contextMenuStrip1";
			this.ctxThuoc.Size = new global::System.Drawing.Size(197, 70);
			this.mnuUpdate.Name = "mnuUpdate";
			this.mnuUpdate.Size = new global::System.Drawing.Size(196, 22);
			this.mnuUpdate.Text = "Cập nhập thuốc";
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(196, 22);
			this.mnuDelete.Text = "Xóa thuốc";
			this.mnuDelete.Visible = false;
			this.mnuHethieuluc.Name = "mnuHethieuluc";
			this.mnuHethieuluc.Size = new global::System.Drawing.Size(196, 22);
			this.mnuHethieuluc.Text = "Làm hết hiệu lực thuốc";
			this.tabObjectType.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.tabObjectType.Location = new global::System.Drawing.Point(751, 149);
			this.tabObjectType.Name = "tabObjectType";
			this.tabObjectType.Size = new global::System.Drawing.Size(445, 581);
			this.tabObjectType.TabIndex = 14;
			this.tabObjectType.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage2,
				this.uiTabPage1
			});
			this.tabObjectType.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage2.Controls.Add(this.groupBox5);
			this.uiTabPage2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiTabPage2.Image");
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(443, 557);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Chi tiết Giá thuốc theo đối tượng KCB";
			this.groupBox5.Controls.Add(this.grdQhe);
			this.groupBox5.Controls.Add(this.panel1);
			this.groupBox5.Controls.Add(this.grdObjectType);
			this.groupBox5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox5.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new global::System.Drawing.Size(443, 557);
			this.groupBox5.TabIndex = 1;
			this.groupBox5.TabStop = false;
			this.grdQhe.BackColor = global::System.Drawing.Color.White;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdQhe_DesignTimeLayout.LayoutString");
			this.grdQhe.DesignTimeLayout = gridEXLayout2;
			this.grdQhe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdQhe.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdQhe.GroupByBoxVisible = false;
			this.grdQhe.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdQhe.Location = new global::System.Drawing.Point(3, 16);
			this.grdQhe.Name = "grdQhe";
			this.grdQhe.Size = new global::System.Drawing.Size(437, 462);
			this.grdQhe.TabIndex = 30;
			this.grdQhe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel1.Controls.Add(this.cmdDetailDeleteAll);
			this.panel1.Controls.Add(this.cmdSaveObjectAll);
			this.panel1.Controls.Add(this.cmdDelete);
			this.panel1.Controls.Add(this.cmdAdd);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(3, 478);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(437, 76);
			this.panel1.TabIndex = 28;
			this.cmdDetailDeleteAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDetailDeleteAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDetailDeleteAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDetailDeleteAll.Image");
			this.cmdDetailDeleteAll.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDetailDeleteAll.Location = new global::System.Drawing.Point(210, 37);
			this.cmdDetailDeleteAll.Name = "cmdDetailDeleteAll";
			this.cmdDetailDeleteAll.Size = new global::System.Drawing.Size(128, 30);
			this.cmdDetailDeleteAll.TabIndex = 29;
			this.cmdDetailDeleteAll.Text = "Xóa mục chọn";
			this.toolTip1.SetToolTip(this.cmdDetailDeleteAll, "Nhấn vào đây để xóa tất cả các quan hệ đang được check chọn(Phím tắt Ctrl+Delete)");
			this.cmdDetailDeleteAll.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSaveObjectAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSaveObjectAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveObjectAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveObjectAll.Image");
			this.cmdSaveObjectAll.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSaveObjectAll.Location = new global::System.Drawing.Point(344, 37);
			this.cmdSaveObjectAll.Name = "cmdSaveObjectAll";
			this.cmdSaveObjectAll.Size = new global::System.Drawing.Size(90, 30);
			this.cmdSaveObjectAll.TabIndex = 28;
			this.cmdSaveObjectAll.Text = "Ghi";
			this.toolTip1.SetToolTip(this.cmdSaveObjectAll, "Nhấn vào đây để lưu giá sau khi sửa trên lưới( phím tắt Ctrl+S)");
			this.cmdSaveObjectAll.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(115, 37);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(89, 30);
			this.cmdDelete.TabIndex = 27;
			this.cmdDelete.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdDelete, "Nhấn vào đây để xóa quan hệ giá thuốc đang chọn( Phím tắt nút Delete)");
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdAdd.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAdd.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAdd.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAdd.Image");
			this.cmdAdd.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAdd.Location = new global::System.Drawing.Point(19, 37);
			this.cmdAdd.Name = "cmdAdd";
			this.cmdAdd.Size = new global::System.Drawing.Size(90, 30);
			this.cmdAdd.TabIndex = 26;
			this.cmdAdd.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdAdd, "Nhấn vào đây để chọn thêm đối tượng áp giá(Ctrl+N)");
			this.cmdAdd.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.grdObjectType.BackColor = global::System.Drawing.Color.Silver;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdObjectType_DesignTimeLayout.LayoutString");
			this.grdObjectType.DesignTimeLayout = gridEXLayout3;
			this.grdObjectType.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdObjectType.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdObjectType.GroupByBoxVisible = false;
			this.grdObjectType.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdObjectType.Location = new global::System.Drawing.Point(3, 16);
			this.grdObjectType.Name = "grdObjectType";
			this.grdObjectType.Size = new global::System.Drawing.Size(437, 0);
			this.grdObjectType.TabIndex = 26;
			this.grdObjectType.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiTabPage1.Controls.Add(this.grdDieuChinh);
			this.uiTabPage1.Controls.Add(this.uiGroupBox1);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(443, 557);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Tồn kho";
			this.groupBox1.Controls.Add(this.panel4);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.panel3);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.panel2);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.lblMsg);
			this.groupBox1.Controls.Add(this.cboloaithuoc);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.lblKhoaThien);
			this.groupBox1.Controls.Add(this.cboKhoaTH);
			this.groupBox1.Controls.Add(this.chkExpand);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(0, 31);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1196, 118);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin tìm kiếm";
			this.panel4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel4.Controls.Add(this.optTatcachia);
			this.panel4.Controls.Add(this.optCochia);
			this.panel4.Controls.Add(this.optKhongchia);
			this.panel4.Location = new global::System.Drawing.Point(108, 81);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(293, 25);
			this.panel4.TabIndex = 468;
			this.optTatcachia.Checked = true;
			this.optTatcachia.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optTatcachia.Location = new global::System.Drawing.Point(12, 2);
			this.optTatcachia.Name = "optTatcachia";
			this.optTatcachia.Size = new global::System.Drawing.Size(66, 19);
			this.optTatcachia.TabIndex = 15;
			this.optTatcachia.TabStop = true;
			this.optTatcachia.Text = "Tất cả";
			this.optCochia.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optCochia.Location = new global::System.Drawing.Point(84, 2);
			this.optCochia.Name = "optCochia";
			this.optCochia.Size = new global::System.Drawing.Size(98, 19);
			this.optCochia.TabIndex = 13;
			this.optCochia.Text = "Có chia";
			this.optKhongchia.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optKhongchia.Location = new global::System.Drawing.Point(188, 2);
			this.optKhongchia.Name = "optKhongchia";
			this.optKhongchia.Size = new global::System.Drawing.Size(91, 19);
			this.optKhongchia.TabIndex = 14;
			this.optKhongchia.Text = "Không chia";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(31, 86);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(69, 15);
			this.label4.TabIndex = 467;
			this.label4.Text = "Chia thuốc:";
			this.panel3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.optQhe_tatca);
			this.panel3.Controls.Add(this.optCoQhe);
			this.panel3.Controls.Add(this.optKhongQhe);
			this.panel3.Location = new global::System.Drawing.Point(503, 57);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(411, 25);
			this.panel3.TabIndex = 466;
			this.optQhe_tatca.Checked = true;
			this.optQhe_tatca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optQhe_tatca.Location = new global::System.Drawing.Point(12, 2);
			this.optQhe_tatca.Name = "optQhe_tatca";
			this.optQhe_tatca.Size = new global::System.Drawing.Size(66, 19);
			this.optQhe_tatca.TabIndex = 15;
			this.optQhe_tatca.TabStop = true;
			this.optQhe_tatca.Text = "Tất cả";
			this.optCoQhe.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optCoQhe.Location = new global::System.Drawing.Point(116, 2);
			this.optCoQhe.Name = "optCoQhe";
			this.optCoQhe.Size = new global::System.Drawing.Size(98, 19);
			this.optCoQhe.TabIndex = 13;
			this.optCoQhe.Text = "Có quan hệ";
			this.optKhongQhe.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optKhongQhe.Location = new global::System.Drawing.Point(254, 2);
			this.optKhongQhe.Name = "optKhongQhe";
			this.optKhongQhe.Size = new global::System.Drawing.Size(139, 19);
			this.optKhongQhe.TabIndex = 14;
			this.optKhongQhe.Text = "Không có quan hệ";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(420, 61);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(77, 15);
			this.label3.TabIndex = 465;
			this.label3.Text = "Quan hệ giá:";
			this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.optTatca);
			this.panel2.Controls.Add(this.optHieuluc);
			this.panel2.Controls.Add(this.optHethieuluc);
			this.panel2.Location = new global::System.Drawing.Point(503, 27);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(411, 25);
			this.panel2.TabIndex = 464;
			this.optTatca.Checked = true;
			this.optTatca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optTatca.Location = new global::System.Drawing.Point(12, 2);
			this.optTatca.Name = "optTatca";
			this.optTatca.Size = new global::System.Drawing.Size(66, 19);
			this.optTatca.TabIndex = 15;
			this.optTatca.TabStop = true;
			this.optTatca.Text = "Tất cả";
			this.optHieuluc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optHieuluc.Location = new global::System.Drawing.Point(116, 2);
			this.optHieuluc.Name = "optHieuluc";
			this.optHieuluc.Size = new global::System.Drawing.Size(98, 19);
			this.optHieuluc.TabIndex = 13;
			this.optHieuluc.Text = "Đang dùng";
			this.optHethieuluc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optHethieuluc.Location = new global::System.Drawing.Point(254, 2);
			this.optHethieuluc.Name = "optHethieuluc";
			this.optHethieuluc.Size = new global::System.Drawing.Size(105, 19);
			this.optHethieuluc.TabIndex = 14;
			this.optHethieuluc.Text = "Không dùng";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(420, 31);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(62, 15);
			this.label2.TabIndex = 463;
			this.label2.Text = "Trạng thái";
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(423, 90);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(574, 25);
			this.lblMsg.TabIndex = 26;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboloaithuoc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboloaithuoc.Location = new global::System.Drawing.Point(108, 27);
			this.cboloaithuoc.MaxDropDownItems = 30;
			this.cboloaithuoc.Name = "cboloaithuoc";
			this.cboloaithuoc.SelectedItemFormatStyle.BackColor = global::System.Drawing.Color.Teal;
			this.cboloaithuoc.SelectedItemFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboloaithuoc.SelectInDataSource = true;
			this.cboloaithuoc.Size = new global::System.Drawing.Size(296, 22);
			this.cboloaithuoc.TabIndex = 25;
			this.cboloaithuoc.Text = "dịch vụ";
			this.cboloaithuoc.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(6, 28);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(94, 24);
			this.label1.TabIndex = 24;
			this.label1.Text = "Loại thuốc";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblKhoaThien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblKhoaThien.Location = new global::System.Drawing.Point(6, 52);
			this.lblKhoaThien.Name = "lblKhoaThien";
			this.lblKhoaThien.Size = new global::System.Drawing.Size(94, 24);
			this.lblKhoaThien.TabIndex = 22;
			this.lblKhoaThien.Text = "Khoa áp giá:";
			this.lblKhoaThien.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoaTH.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoaTH.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "--- Chọn ---";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Hiệu lực";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Không hiệu lực";
			uicomboBoxItem3.Value = 0;
			this.cboKhoaTH.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboKhoaTH.Location = new global::System.Drawing.Point(108, 53);
			this.cboKhoaTH.Name = "cboKhoaTH";
			this.cboKhoaTH.Size = new global::System.Drawing.Size(296, 22);
			this.cboKhoaTH.TabIndex = 21;
			this.cboKhoaTH.Text = "Khoa Thực Hiện";
			this.cboKhoaTH.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkExpand.AutoSize = true;
			this.chkExpand.Location = new global::System.Drawing.Point(1122, 99);
			this.chkExpand.Name = "chkExpand";
			this.chkExpand.Size = new global::System.Drawing.Size(54, 18);
			this.chkExpand.TabIndex = 14;
			this.chkExpand.Text = "&Thu lại";
			this.chkExpand.Visible = false;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.uiGroupBox1.Controls.Add(this.uiButton1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 10f);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 481);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(443, 76);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "Chức năng";
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdDieuChinh_DesignTimeLayout.LayoutString");
			this.grdDieuChinh.DesignTimeLayout = gridEXLayout4;
			this.grdDieuChinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDieuChinh.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDieuChinh.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdDieuChinh.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdDieuChinh.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDieuChinh.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdDieuChinh.GroupByBoxVisible = false;
			this.grdDieuChinh.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDieuChinh.Location = new global::System.Drawing.Point(0, 0);
			this.grdDieuChinh.Name = "grdDieuChinh";
			this.grdDieuChinh.RecordNavigator = true;
			this.grdDieuChinh.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDieuChinh.Size = new global::System.Drawing.Size(443, 481);
			this.grdDieuChinh.TabIndex = 6;
			this.toolTip1.SetToolTip(this.grdDieuChinh, "Chọn kho cho phép kê đơn");
			this.grdDieuChinh.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDieuChinh.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDieuChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.uiButton1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiButton1.Image");
			this.uiButton1.ImageSize = new global::System.Drawing.Size(20, 20);
			this.uiButton1.Location = new global::System.Drawing.Point(21, 35);
			this.uiButton1.Name = "uiButton1";
			this.uiButton1.Size = new global::System.Drawing.Size(411, 30);
			this.uiButton1.TabIndex = 27;
			this.uiButton1.Text = "Thêm";
			this.toolTip1.SetToolTip(this.uiButton1, "Nhấn vào đây để chọn thêm đối tượng áp giá(Ctrl+N)");
			this.uiButton1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.uiButton1.Click += new global::System.EventHandler(this.uiButton1_Click);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1196, 730);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.tabObjectType);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.sysColor);
			base.Name = "frm_qhe_doituong_thuoc_coban";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quan hệ đối tượng - thuốc";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.ctxThuoc.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabObjectType).EndInit();
			this.tabObjectType.ResumeLayout(false);
			this.uiTabPage2.ResumeLayout(false);
			this.groupBox5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdQhe).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectType).EndInit();
			this.uiTabPage1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.panel4.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDieuChinh).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002663 RID: 9827
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002664 RID: 9828
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002665 RID: 9829
		private global::System.Windows.Forms.ToolStripButton cmdClose;

		// Token: 0x04002666 RID: 9830
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002667 RID: 9831
		private global::System.Windows.Forms.ToolStripButton cmdIndanhsachthuoc;

		// Token: 0x04002668 RID: 9832
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002669 RID: 9833
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x0400266A RID: 9834
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter;

		// Token: 0x0400266B RID: 9835
		private global::System.Windows.Forms.ToolStripButton cmdExportExcel;

		// Token: 0x0400266C RID: 9836
		private global::System.Windows.Forms.ContextMenuStrip ctxThuoc;

		// Token: 0x0400266D RID: 9837
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdate;

		// Token: 0x0400266E RID: 9838
		private global::Janus.Windows.EditControls.UICheckBox chkExpand;

		// Token: 0x0400266F RID: 9839
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04002670 RID: 9840
		private global::System.Windows.Forms.ToolStripButton cmdInGiathuoc;

		// Token: 0x04002671 RID: 9841
		private global::System.Windows.Forms.ToolStripButton cmdCapNhap;

		// Token: 0x04002672 RID: 9842
		private global::System.Windows.Forms.Label lblKhoaThien;

		// Token: 0x04002673 RID: 9843
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaTH;

		// Token: 0x04002674 RID: 9844
		private global::Janus.Windows.UI.Tab.UITab tabObjectType;

		// Token: 0x04002675 RID: 9845
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x04002676 RID: 9846
		private global::System.Windows.Forms.GroupBox groupBox5;

		// Token: 0x04002677 RID: 9847
		private global::Janus.Windows.EditControls.UIComboBox cboloaithuoc;

		// Token: 0x04002678 RID: 9848
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002679 RID: 9849
		private global::Janus.Windows.GridEX.GridEX grdQhe;

		// Token: 0x0400267A RID: 9850
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400267B RID: 9851
		private global::Janus.Windows.GridEX.GridEX grdObjectType;

		// Token: 0x0400267C RID: 9852
		private global::Janus.Windows.EditControls.UIButton cmdDetailDeleteAll;

		// Token: 0x0400267D RID: 9853
		private global::Janus.Windows.EditControls.UIButton cmdSaveObjectAll;

		// Token: 0x0400267E RID: 9854
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x0400267F RID: 9855
		private global::Janus.Windows.EditControls.UIButton cmdAdd;

		// Token: 0x04002680 RID: 9856
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002681 RID: 9857
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002682 RID: 9858
		private global::System.Windows.Forms.ToolStripMenuItem mnuHethieuluc;

		// Token: 0x04002683 RID: 9859
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002684 RID: 9860
		private global::Janus.Windows.EditControls.UIRadioButton optTatca;

		// Token: 0x04002685 RID: 9861
		private global::Janus.Windows.EditControls.UIRadioButton optHieuluc;

		// Token: 0x04002686 RID: 9862
		private global::Janus.Windows.EditControls.UIRadioButton optHethieuluc;

		// Token: 0x04002687 RID: 9863
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002688 RID: 9864
		private global::System.Windows.Forms.ToolStripButton cmdXoathuoc;

		// Token: 0x04002689 RID: 9865
		private global::System.Windows.Forms.ToolStripButton cmdCauhinh;

		// Token: 0x0400268A RID: 9866
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400268B RID: 9867
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400268C RID: 9868
		private global::System.Windows.Forms.ToolStripButton cmdCauhinhgia;

		// Token: 0x0400268D RID: 9869
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400268E RID: 9870
		private global::Janus.Windows.EditControls.UIRadioButton optQhe_tatca;

		// Token: 0x0400268F RID: 9871
		private global::Janus.Windows.EditControls.UIRadioButton optCoQhe;

		// Token: 0x04002690 RID: 9872
		private global::Janus.Windows.EditControls.UIRadioButton optKhongQhe;

		// Token: 0x04002691 RID: 9873
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002692 RID: 9874
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04002693 RID: 9875
		private global::Janus.Windows.EditControls.UIRadioButton optTatcachia;

		// Token: 0x04002694 RID: 9876
		private global::Janus.Windows.EditControls.UIRadioButton optCochia;

		// Token: 0x04002695 RID: 9877
		private global::Janus.Windows.EditControls.UIRadioButton optKhongchia;

		// Token: 0x04002696 RID: 9878
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002697 RID: 9879
		public global::System.Windows.Forms.ToolStripButton cmdThemMoi;

		// Token: 0x04002698 RID: 9880
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04002699 RID: 9881
		private global::Janus.Windows.GridEX.GridEX grdDieuChinh;

		// Token: 0x0400269A RID: 9882
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400269B RID: 9883
		private global::Janus.Windows.EditControls.UIButton uiButton1;
	}
}
