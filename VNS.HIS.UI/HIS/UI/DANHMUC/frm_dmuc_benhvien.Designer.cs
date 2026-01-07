namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000079 RID: 121
	public partial class frm_dmuc_benhvien : global::System.Windows.Forms.Form
	{
		// Token: 0x06000810 RID: 2064 RVA: 0x001127E0 File Offset: 0x001109E0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00112818 File Offset: 0x00110A18
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_benhvien));
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cboTuyen = new global::System.Windows.Forms.ComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtThanhpho = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtObjectCode = new global::System.Windows.Forms.TextBox();
			this.txtPos = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtName = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel3 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel5 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel7 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel9 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel11 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.DataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn5 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn6 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn7 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cmdInsert = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.sysColor = new global::VNS.Libs.Utilities.UserControls.Banner();
			this.chkhoatdong = new global::Janus.Windows.EditControls.UICheckBox();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.GroupBox1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.statusStrip1.SuspendLayout();
			base.SuspendLayout();
			this.tabPage1.Controls.Add(this.grdList);
			this.tabPage1.Controls.Add(this.GroupBox1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(950, 471);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Danh mục bệnh viện";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin nhóm đối tượng bảo hiểm </FilterRowInfoText></LocalizableData>";
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 3);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdList.Size = new global::System.Drawing.Size(944, 347);
			this.grdList.TabIndex = 20;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.GroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.GroupBox1.Controls.Add(this.chkhoatdong);
			this.GroupBox1.Controls.Add(this.cboTuyen);
			this.GroupBox1.Controls.Add(this.label3);
			this.GroupBox1.Controls.Add(this.txtThanhpho);
			this.GroupBox1.Controls.Add(this.label4);
			this.GroupBox1.Controls.Add(this.txtObjectCode);
			this.GroupBox1.Controls.Add(this.txtPos);
			this.GroupBox1.Controls.Add(this.label7);
			this.GroupBox1.Controls.Add(this.txtName);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.txtID);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.GroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.GroupBox1.Location = new global::System.Drawing.Point(3, 350);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Size = new global::System.Drawing.Size(944, 118);
			this.GroupBox1.TabIndex = 18;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin chi tiết";
			this.cboTuyen.FormattingEnabled = true;
			this.cboTuyen.Items.AddRange(new object[]
			{
				"Hạng 1",
				"Hạng 2",
				"Hạng 3",
				"Hạng 4"
			});
			this.cboTuyen.Location = new global::System.Drawing.Point(622, 29);
			this.cboTuyen.Name = "cboTuyen";
			this.cboTuyen.Size = new global::System.Drawing.Size(154, 24);
			this.cboTuyen.TabIndex = 28;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(569, 32);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(42, 16);
			this.label3.TabIndex = 27;
			this.label3.Text = "Hạng:";
			this.txtThanhpho._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtThanhpho._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThanhpho._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtThanhpho.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtThanhpho.AutoCompleteList");
			this.txtThanhpho.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThanhpho.CaseSensitive = false;
			this.txtThanhpho.CompareNoID = true;
			this.txtThanhpho.DefaultCode = "-1";
			this.txtThanhpho.DefaultID = "-1";
			this.txtThanhpho.Drug_ID = null;
			this.txtThanhpho.ExtraWidth = 0;
			this.txtThanhpho.FillValueAfterSelect = false;
			this.txtThanhpho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThanhpho.Location = new global::System.Drawing.Point(163, 86);
			this.txtThanhpho.MaxHeight = 289;
			this.txtThanhpho.MinTypedCharacters = 2;
			this.txtThanhpho.MyCode = "-1";
			this.txtThanhpho.MyID = "-1";
			this.txtThanhpho.MyText = "";
			this.txtThanhpho.Name = "txtThanhpho";
			this.txtThanhpho.RaiseEvent = true;
			this.txtThanhpho.RaiseEventEnter = true;
			this.txtThanhpho.RaiseEventEnterWhenEmpty = true;
			this.txtThanhpho.SelectedIndex = -1;
			this.txtThanhpho.Size = new global::System.Drawing.Size(396, 21);
			this.txtThanhpho.splitChar = '@';
			this.txtThanhpho.splitCharIDAndCode = '#';
			this.txtThanhpho.TabIndex = 4;
			this.txtThanhpho.TakeCode = false;
			this.txtThanhpho.txtMyCode = null;
			this.txtThanhpho.txtMyCode_Edit = null;
			this.txtThanhpho.txtMyID = null;
			this.txtThanhpho.txtMyID_Edit = null;
			this.txtThanhpho.txtMyName = null;
			this.txtThanhpho.txtMyName_Edit = null;
			this.txtThanhpho.txtNext = null;
			this.label4.Location = new global::System.Drawing.Point(21, 87);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(136, 21);
			this.label4.TabIndex = 25;
			this.label4.Text = "Thành phố";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectCode.BackColor = global::System.Drawing.Color.White;
			this.txtObjectCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtObjectCode.Location = new global::System.Drawing.Point(232, 30);
			this.txtObjectCode.MaxLength = 10;
			this.txtObjectCode.Name = "txtObjectCode";
			this.txtObjectCode.Size = new global::System.Drawing.Size(128, 22);
			this.txtObjectCode.TabIndex = 1;
			this.txtPos.BackColor = global::System.Drawing.Color.White;
			this.txtPos.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPos.Location = new global::System.Drawing.Point(447, 30);
			this.txtPos.MaxLength = 5;
			this.txtPos.Name = "txtPos";
			this.txtPos.Size = new global::System.Drawing.Size(112, 22);
			this.txtPos.TabIndex = 2;
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(372, 34);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(69, 16);
			this.label7.TabIndex = 11;
			this.label7.Text = "Số thứ tự:";
			this.txtName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.Location = new global::System.Drawing.Point(163, 58);
			this.txtName.MaxLength = 100;
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(613, 22);
			this.txtName.TabIndex = 3;
			this.Label2.Location = new global::System.Drawing.Point(21, 59);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(136, 21);
			this.Label2.TabIndex = 2;
			this.Label2.Text = "Tên bệnh viện";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.BackColor = global::System.Drawing.Color.White;
			this.txtID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtID.Location = new global::System.Drawing.Point(163, 30);
			this.txtID.MaxLength = 3;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(63, 22);
			this.txtID.TabIndex = 0;
			this.txtID.TabStop = false;
			this.Label1.Location = new global::System.Drawing.Point(21, 34);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(136, 21);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Mã bệnh viện";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabControl1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.tabControl1.Location = new global::System.Drawing.Point(3, 56);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(958, 500);
			this.tabControl1.TabIndex = 35;
			this.errorProvider1.ContainerControl = this;
			this.statusStrip1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1,
				this.toolStripStatusLabel3,
				this.toolStripStatusLabel5,
				this.toolStripStatusLabel7,
				this.toolStripStatusLabel9,
				this.toolStripStatusLabel11
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 599);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(964, 22);
			this.statusStrip1.TabIndex = 36;
			this.statusStrip1.Text = "statusStrip1";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(144, 17);
			this.toolStripStatusLabel1.Text = "Ctrl+N: Thêm mới        ";
			this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
			this.toolStripStatusLabel3.Size = new global::System.Drawing.Size(156, 17);
			this.toolStripStatusLabel3.Text = "Ctrl+C: Cập nhập            ";
			this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
			this.toolStripStatusLabel5.Size = new global::System.Drawing.Size(100, 17);
			this.toolStripStatusLabel5.Text = "Del: Xóa           ";
			this.toolStripStatusLabel7.Name = "toolStripStatusLabel7";
			this.toolStripStatusLabel7.Size = new global::System.Drawing.Size(124, 17);
			this.toolStripStatusLabel7.Text = "Ctrl+S: Lưu            ";
			this.toolStripStatusLabel9.Name = "toolStripStatusLabel9";
			this.toolStripStatusLabel9.Size = new global::System.Drawing.Size(133, 17);
			this.toolStripStatusLabel9.Text = "Ctrl+P: In ấn             ";
			this.toolStripStatusLabel11.Name = "toolStripStatusLabel11";
			this.toolStripStatusLabel11.Size = new global::System.Drawing.Size(121, 17);
			this.toolStripStatusLabel11.Text = "Escape: Thoát, hủy";
			this.DataGridViewTextBoxColumn1.DataPropertyName = "PaymentMethod_ID";
			this.DataGridViewTextBoxColumn1.HeaderText = "Mã PTTT";
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn1.ReadOnly = true;
			this.DataGridViewTextBoxColumn1.Width = 80;
			this.DataGridViewTextBoxColumn2.DataPropertyName = "PaymentMethod_Name";
			this.DataGridViewTextBoxColumn2.HeaderText = "Tên PTTT";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn2.ReadOnly = true;
			this.DataGridViewTextBoxColumn2.Visible = false;
			this.DataGridViewTextBoxColumn2.Width = 200;
			this.DataGridViewTextBoxColumn3.DataPropertyName = "Desc";
			this.DataGridViewTextBoxColumn3.HeaderText = "Mô tả thêm";
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn3.ReadOnly = true;
			this.DataGridViewTextBoxColumn3.Width = 200;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "Desc";
			this.dataGridViewTextBoxColumn4.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.ReadOnly = true;
			this.dataGridViewTextBoxColumn4.Width = 200;
			this.dataGridViewTextBoxColumn5.DataPropertyName = "Mota_Them";
			this.dataGridViewTextBoxColumn5.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			this.dataGridViewTextBoxColumn5.ReadOnly = true;
			this.dataGridViewTextBoxColumn5.Width = 200;
			this.dataGridViewTextBoxColumn6.DataPropertyName = "Mota_Them";
			this.dataGridViewTextBoxColumn6.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			this.dataGridViewTextBoxColumn6.ReadOnly = true;
			this.dataGridViewTextBoxColumn6.Width = 200;
			this.dataGridViewTextBoxColumn7.DataPropertyName = "Insurance_Level";
			this.dataGridViewTextBoxColumn7.HeaderText = "Mức bảo hiểm";
			this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
			this.cmdInsert.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInsert.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInsert.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsert.Image");
			this.cmdInsert.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInsert.Location = new global::System.Drawing.Point(7, 562);
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(91, 28);
			this.cmdInsert.TabIndex = 6;
			this.cmdInsert.Text = "Thêm";
			this.cmdInsert.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(298, 562);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(91, 28);
			this.cmdSave.TabIndex = 5;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrint.Location = new global::System.Drawing.Point(769, 562);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(91, 28);
			this.cmdPrint.TabIndex = 9;
			this.cmdPrint.Text = "In";
			this.cmdPrint.ToolTipText = "Lưu lại thông tin ";
			this.cmdPrint.Visible = false;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(201, 562);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(91, 28);
			this.cmdDelete.TabIndex = 8;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.ToolTipText = "Xóa";
			this.cmdUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdUpdate.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdUpdate.Location = new global::System.Drawing.Point(104, 562);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(91, 28);
			this.cmdUpdate.TabIndex = 7;
			this.cmdUpdate.Text = "Sửa";
			this.cmdUpdate.ToolTipText = "Sửa";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.Location = new global::System.Drawing.Point(866, 562);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(91, 28);
			this.cmdClose.TabIndex = 10;
			this.cmdClose.Text = "Thoát";
			this.cmdClose.ToolTipText = "Lưu lại thông tin ";
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.sysColor.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("sysColor.PicImg");
			this.sysColor.PicImgSizemode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.sysColor.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.sysColor.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.ShortcutGuide = "";
			this.sysColor.Size = new global::System.Drawing.Size(964, 50);
			this.sysColor.TabIndex = 37;
			this.sysColor.Title = "DANH MỤC BỆNH VIỆN";
			this.sysColor.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkhoatdong.Location = new global::System.Drawing.Point(622, 84);
			this.chkhoatdong.Name = "chkhoatdong";
			this.chkhoatdong.Size = new global::System.Drawing.Size(154, 19);
			this.chkhoatdong.TabIndex = 29;
			this.chkhoatdong.Text = "Hoạt động";
			this.chkhoatdong.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(964, 621);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdUpdate);
			base.Controls.Add(this.cmdDelete);
			base.Controls.Add(this.cmdPrint);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdInsert);
			base.Controls.Add(this.sysColor);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.tabControl1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_dmuc_benhvien";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục Bệnh viện";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_benhvien_KeyDown);
			this.tabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000F3E RID: 3902
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000F3F RID: 3903
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;

		// Token: 0x04000F40 RID: 3904
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04000F41 RID: 3905
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;

		// Token: 0x04000F42 RID: 3906
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04000F43 RID: 3907
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04000F44 RID: 3908
		internal global::System.Windows.Forms.GroupBox GroupBox1;

		// Token: 0x04000F45 RID: 3909
		internal global::System.Windows.Forms.TextBox txtName;

		// Token: 0x04000F46 RID: 3910
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04000F47 RID: 3911
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04000F48 RID: 3912
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04000F49 RID: 3913
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;

		// Token: 0x04000F4A RID: 3914
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04000F4E RID: 3918
		internal global::System.Windows.Forms.TextBox txtPos;

		// Token: 0x04000F4F RID: 3919
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x04000F50 RID: 3920
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000F51 RID: 3921
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000F52 RID: 3922
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x04000F53 RID: 3923
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;

		// Token: 0x04000F54 RID: 3924
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;

		// Token: 0x04000F55 RID: 3925
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel7;

		// Token: 0x04000F56 RID: 3926
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel9;

		// Token: 0x04000F57 RID: 3927
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel11;

		// Token: 0x04000F58 RID: 3928
		private global::VNS.Libs.Utilities.UserControls.Banner sysColor;

		// Token: 0x04000F59 RID: 3929
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04000F5A RID: 3930
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04000F5B RID: 3931
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000F5C RID: 3932
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x04000F5D RID: 3933
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04000F5E RID: 3934
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04000F5F RID: 3935
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000F60 RID: 3936
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000F61 RID: 3937
		private global::Janus.Windows.EditControls.UIButton cmdInsert;

		// Token: 0x04000F62 RID: 3938
		internal global::System.Windows.Forms.TextBox txtObjectCode;

		// Token: 0x04000F63 RID: 3939
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04000F64 RID: 3940
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtThanhpho;

		// Token: 0x04000F65 RID: 3941
		private global::System.Windows.Forms.ComboBox cboTuyen;

		// Token: 0x04000F66 RID: 3942
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04000F67 RID: 3943
		private global::Janus.Windows.EditControls.UICheckBox chkhoatdong;
	}
}
