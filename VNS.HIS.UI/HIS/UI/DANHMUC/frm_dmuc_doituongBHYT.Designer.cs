namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000108 RID: 264
	public partial class frm_dmuc_doituongBHYT : global::System.Windows.Forms.Form
	{
		// Token: 0x06001BCB RID: 7115 RVA: 0x0036A404 File Offset: 0x00368604
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x0036A43C File Offset: 0x0036863C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_doituongBHYT));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSaveAll = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.uiCheckBox1 = new global::Janus.Windows.EditControls.UICheckBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboGroupInsurance = new global::System.Windows.Forms.ComboBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDieaseName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtInsObject_Code = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboObjectType_ID = new global::System.Windows.Forms.ComboBox();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grd_Insurance_Objects = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdQhe = new global::Janus.Windows.GridEX.GridEX();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdXoaquyenloi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInsert = new global::Janus.Windows.EditControls.UIButton();
			this.ucError1 = new global::VNS.HIS.UCs.UCError();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_Insurance_Objects).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQhe).BeginInit();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Font = new global::System.Drawing.Font("Segoe UI", 8f);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdSaveAll,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(902, 31);
			this.sysColor.TabIndex = 4;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(144, 28);
			this.cmdNew.Text = "Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 31);
			this.cmdEdit.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(106, 28);
			this.cmdEdit.Text = "Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 31);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(102, 28);
			this.cmdDelete.Text = "Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 31);
			this.cmdSaveAll.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdSaveAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveAll.Image");
			this.cmdSaveAll.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSaveAll.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSaveAll.Name = "cmdSaveAll";
			this.cmdSaveAll.Size = new global::System.Drawing.Size(106, 28);
			this.cmdSaveAll.Text = "Lưu toàn bộ";
			this.cmdSaveAll.Click += new global::System.EventHandler(this.cmdSaveAll_Click);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(99, 28);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.uiGroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.uiGroupBox1.Controls.Add(this.uiCheckBox1);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboGroupInsurance);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtDieaseName);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtInsObject_Code);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboObjectType_ID);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 31);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(902, 85);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "Thông tin tìm kiếm";
			this.uiCheckBox1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.uiCheckBox1.Location = new global::System.Drawing.Point(581, 48);
			this.uiCheckBox1.Name = "uiCheckBox1";
			this.uiCheckBox1.Size = new global::System.Drawing.Size(178, 23);
			this.uiCheckBox1.TabIndex = 13;
			this.uiCheckBox1.Text = "Nhóm theo đối tượng";
			this.uiCheckBox1.Visible = false;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.label4.Location = new global::System.Drawing.Point(332, 21);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(42, 16);
			this.label4.TabIndex = 12;
			this.label4.Text = "Nhóm";
			this.cboGroupInsurance.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboGroupInsurance.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cboGroupInsurance.FormattingEnabled = true;
			this.cboGroupInsurance.Location = new global::System.Drawing.Point(406, 13);
			this.cboGroupInsurance.Name = "cboGroupInsurance";
			this.cboGroupInsurance.Size = new global::System.Drawing.Size(216, 24);
			this.cboGroupInsurance.TabIndex = 11;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdSearch.Location = new global::System.Drawing.Point(765, 13);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(128, 54);
			this.cmdSearch.TabIndex = 10;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.label2.Location = new global::System.Drawing.Point(322, 54);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(67, 16);
			this.label2.TabIndex = 9;
			this.label2.Text = "Tên ĐTBH";
			this.txtDieaseName.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.txtDieaseName.Location = new global::System.Drawing.Point(406, 49);
			this.txtDieaseName.Name = "txtDieaseName";
			this.txtDieaseName.Size = new global::System.Drawing.Size(169, 22);
			this.txtDieaseName.TabIndex = 8;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.label1.Location = new global::System.Drawing.Point(7, 55);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(64, 16);
			this.label1.TabIndex = 7;
			this.label1.Text = "Mã ĐTBH";
			this.txtInsObject_Code.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.txtInsObject_Code.Location = new global::System.Drawing.Point(100, 49);
			this.txtInsObject_Code.Name = "txtInsObject_Code";
			this.txtInsObject_Code.Size = new global::System.Drawing.Size(216, 22);
			this.txtInsObject_Code.TabIndex = 6;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.label3.Location = new global::System.Drawing.Point(7, 22);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(89, 16);
			this.label3.TabIndex = 5;
			this.label3.Text = "Đối tượng BH";
			this.cboObjectType_ID.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboObjectType_ID.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cboObjectType_ID.FormattingEnabled = true;
			this.cboObjectType_ID.Location = new global::System.Drawing.Point(100, 16);
			this.cboObjectType_ID.Name = "cboObjectType_ID";
			this.cboObjectType_ID.Size = new global::System.Drawing.Size(216, 24);
			this.cboObjectType_ID.TabIndex = 4;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 579);
			this.uiStatusBar1.Name = "uiStatusBar1";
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
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(902, 23);
			this.uiStatusBar1.TabIndex = 6;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.uiGroupBox2.Controls.Add(this.grd_Insurance_Objects);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.ucError1);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 116);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(902, 463);
			this.uiGroupBox2.TabIndex = 7;
			this.uiGroupBox2.Text = "&Thông tin bảo hiểm";
			this.grd_Insurance_Objects.BuiltInTextsData = componentResourceManager.GetString("grd_Insurance_Objects.BuiltInTextsData");
			gridEXLayout.LayoutString = componentResourceManager.GetString("grd_Insurance_Objects_DesignTimeLayout.LayoutString");
			this.grd_Insurance_Objects.DesignTimeLayout = gridEXLayout;
			this.grd_Insurance_Objects.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grd_Insurance_Objects.DynamicFiltering = true;
			this.grd_Insurance_Objects.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grd_Insurance_Objects.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grd_Insurance_Objects.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grd_Insurance_Objects.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grd_Insurance_Objects.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grd_Insurance_Objects.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grd_Insurance_Objects.GroupByBoxVisible = false;
			this.grd_Insurance_Objects.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grd_Insurance_Objects.Location = new global::System.Drawing.Point(3, 17);
			this.grd_Insurance_Objects.Name = "grd_Insurance_Objects";
			this.grd_Insurance_Objects.RecordNavigator = true;
			this.grd_Insurance_Objects.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_Insurance_Objects.Size = new global::System.Drawing.Size(560, 443);
			this.grd_Insurance_Objects.TabIndex = 11;
			this.grd_Insurance_Objects.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grd_Insurance_Objects.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.grdQhe);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new global::System.Drawing.Point(563, 17);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(336, 443);
			this.panel1.TabIndex = 10;
			this.grdQhe.BuiltInTextsData = componentResourceManager.GetString("grdQhe.BuiltInTextsData");
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdQhe_DesignTimeLayout.LayoutString");
			this.grdQhe.DesignTimeLayout = gridEXLayout2;
			this.grdQhe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdQhe.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdQhe.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdQhe.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdQhe.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdQhe.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdQhe.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdQhe.GroupByBoxVisible = false;
			this.grdQhe.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdQhe.Location = new global::System.Drawing.Point(0, 0);
			this.grdQhe.Name = "grdQhe";
			this.grdQhe.RecordNavigator = true;
			this.grdQhe.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdQhe.Size = new global::System.Drawing.Size(336, 399);
			this.grdQhe.TabIndex = 12;
			this.grdQhe.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdQhe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel2.Controls.Add(this.cmdXoaquyenloi);
			this.panel2.Controls.Add(this.cmdSave);
			this.panel2.Controls.Add(this.cmdInsert);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(0, 399);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(336, 44);
			this.panel2.TabIndex = 11;
			this.cmdXoaquyenloi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdXoaquyenloi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoaquyenloi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaquyenloi.Image");
			this.cmdXoaquyenloi.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdXoaquyenloi.Location = new global::System.Drawing.Point(121, 13);
			this.cmdXoaquyenloi.Name = "cmdXoaquyenloi";
			this.cmdXoaquyenloi.Size = new global::System.Drawing.Size(99, 28);
			this.cmdXoaquyenloi.TabIndex = 447;
			this.cmdXoaquyenloi.Text = "Xóa";
			this.toolTip1.SetToolTip(this.cmdXoaquyenloi, "Xóa quan hệ quyền lợi đang chọn");
			this.cmdXoaquyenloi.ToolTipText = "Xóa";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(226, 13);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(99, 28);
			this.cmdSave.TabIndex = 448;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdInsert.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInsert.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInsert.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsert.Image");
			this.cmdInsert.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInsert.Location = new global::System.Drawing.Point(11, 13);
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(99, 28);
			this.cmdInsert.TabIndex = 445;
			this.cmdInsert.Text = "Thêm";
			this.toolTip1.SetToolTip(this.cmdInsert, "Thêm quan hệ đầu thẻ-mã quyền lợi cho đầu thẻ đang chọn");
			this.cmdInsert.ToolTipText = "Lưu lại thông tin ";
			this.ucError1.Color1 = global::System.Drawing.Color.Yellow;
			this.ucError1.Color2 = global::System.Drawing.Color.Red;
			this.ucError1.EllapsedTime = 1000;
			this.ucError1.ErrText = "Error";
			this.ucError1.Location = new global::System.Drawing.Point(11, 26);
			this.ucError1.Name = "ucError1";
			this.ucError1.NumberofBrlink = 5;
			this.ucError1.Size = new global::System.Drawing.Size(82, 67);
			this.ucError1.TabIndex = 9;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(902, 602);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_dmuc_doituongBHYT";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Các đối tượng tham gia bảo hiểm";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_doituongBHYT_Load);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grd_Insurance_Objects).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdQhe).EndInit();
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002D72 RID: 11634
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002D73 RID: 11635
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002D74 RID: 11636
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002D75 RID: 11637
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002D76 RID: 11638
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002D77 RID: 11639
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002D78 RID: 11640
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002D79 RID: 11641
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002D7A RID: 11642
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002D7B RID: 11643
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002D7C RID: 11644
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04002D7D RID: 11645
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002D7E RID: 11646
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDieaseName;

		// Token: 0x04002D7F RID: 11647
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002D80 RID: 11648
		private global::Janus.Windows.GridEX.EditControls.EditBox txtInsObject_Code;

		// Token: 0x04002D81 RID: 11649
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002D82 RID: 11650
		private global::System.Windows.Forms.ComboBox cboObjectType_ID;

		// Token: 0x04002D83 RID: 11651
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002D84 RID: 11652
		private global::System.Windows.Forms.ComboBox cboGroupInsurance;

		// Token: 0x04002D85 RID: 11653
		private global::System.Windows.Forms.ToolStripButton cmdSaveAll;

		// Token: 0x04002D86 RID: 11654
		private global::Janus.Windows.EditControls.UICheckBox uiCheckBox1;

		// Token: 0x04002D87 RID: 11655
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04002D88 RID: 11656
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002D89 RID: 11657
		private global::Janus.Windows.GridEX.GridEX grd_Insurance_Objects;

		// Token: 0x04002D8A RID: 11658
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002D8B RID: 11659
		private global::Janus.Windows.GridEX.GridEX grdQhe;

		// Token: 0x04002D8C RID: 11660
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002D8D RID: 11661
		private global::VNS.HIS.UCs.UCError ucError1;

		// Token: 0x04002D8E RID: 11662
		private global::Janus.Windows.EditControls.UIButton cmdXoaquyenloi;

		// Token: 0x04002D8F RID: 11663
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002D90 RID: 11664
		private global::Janus.Windows.EditControls.UIButton cmdInsert;

		// Token: 0x04002D91 RID: 11665
		private global::System.Windows.Forms.ToolTip toolTip1;
	}
}
