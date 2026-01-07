namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009E RID: 158
	public partial class frm_danhmuc_loaithuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000C50 RID: 3152 RVA: 0x00186E9C File Offset: 0x0018509C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00186ED4 File Offset: 0x001850D4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_danhmuc_loaithuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.DataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.txtName = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.txtPos = new global::System.Windows.Forms.TextBox();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtKieuthuocVT = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtNhom = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.chkInrieng = new global::System.Windows.Forms.CheckBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtDrug_Code = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel3 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel5 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel7 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel9 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel11 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.sysColor = new global::System.Windows.Forms.Panel();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lbltendanhmuc = new global::System.Windows.Forms.Label();
			this.cmdInsert = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.GroupBox1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.statusStrip1.SuspendLayout();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.DataGridViewTextBoxColumn1.DataPropertyName = "PaymentMethod_ID";
			this.DataGridViewTextBoxColumn1.HeaderText = "Mã PTTT";
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn1.ReadOnly = true;
			this.DataGridViewTextBoxColumn1.Width = 80;
			this.DataGridViewTextBoxColumn2.DataPropertyName = "PaymentMethod_Name";
			this.DataGridViewTextBoxColumn2.HeaderText = "Tên PTTT";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn2.ReadOnly = true;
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
			this.Label1.Location = new global::System.Drawing.Point(25, 22);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(77, 13);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Mã chủng loại:";
			this.txtID.BackColor = global::System.Drawing.Color.White;
			this.txtID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID.Location = new global::System.Drawing.Point(118, 19);
			this.txtID.MaxLength = 3;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(128, 21);
			this.txtID.TabIndex = 0;
			this.Label2.ForeColor = global::System.Drawing.Color.Red;
			this.Label2.Location = new global::System.Drawing.Point(6, 74);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(96, 17);
			this.Label2.TabIndex = 2;
			this.Label2.Text = "Tên chủng loại:";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtName.Location = new global::System.Drawing.Point(118, 71);
			this.txtName.MaxLength = 255;
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(885, 21);
			this.txtName.TabIndex = 3;
			this.Label3.Location = new global::System.Drawing.Point(6, 97);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(96, 17);
			this.Label3.TabIndex = 4;
			this.Label3.Text = "Mô tả thêm:";
			this.Label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDesc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDesc.Location = new global::System.Drawing.Point(118, 94);
			this.txtDesc.MaxLength = 255;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(885, 21);
			this.txtDesc.TabIndex = 4;
			this.Label5.AutoSize = true;
			this.Label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label5.Location = new global::System.Drawing.Point(252, 22);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(60, 15);
			this.Label5.TabIndex = 7;
			this.Label5.Text = "Số thứ tự:";
			this.txtPos.BackColor = global::System.Drawing.Color.White;
			this.txtPos.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPos.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPos.Location = new global::System.Drawing.Point(311, 19);
			this.txtPos.MaxLength = 5;
			this.txtPos.Name = "txtPos";
			this.txtPos.Size = new global::System.Drawing.Size(79, 21);
			this.txtPos.TabIndex = 1;
			this.GroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.GroupBox1.Controls.Add(this.txtKieuthuocVT);
			this.GroupBox1.Controls.Add(this.label7);
			this.GroupBox1.Controls.Add(this.txtNhom);
			this.GroupBox1.Controls.Add(this.lblMsg);
			this.GroupBox1.Controls.Add(this.chkInrieng);
			this.GroupBox1.Controls.Add(this.label8);
			this.GroupBox1.Controls.Add(this.txtDrug_Code);
			this.GroupBox1.Controls.Add(this.label6);
			this.GroupBox1.Controls.Add(this.txtPos);
			this.GroupBox1.Controls.Add(this.Label5);
			this.GroupBox1.Controls.Add(this.txtDesc);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.txtName);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.txtID);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.GroupBox1.Location = new global::System.Drawing.Point(3, 236);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Size = new global::System.Drawing.Size(1009, 145);
			this.GroupBox1.TabIndex = 9;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin chi tiết";
			this.txtKieuthuocVT._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKieuthuocVT._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuthuocVT._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKieuthuocVT.AddValues = true;
			this.txtKieuthuocVT.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKieuthuocVT.AutoCompleteList");
			this.txtKieuthuocVT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKieuthuocVT.CaseSensitive = false;
			this.txtKieuthuocVT.CompareNoID = true;
			this.txtKieuthuocVT.DefaultCode = "-1";
			this.txtKieuthuocVT.DefaultID = "-1";
			this.txtKieuthuocVT.Drug_ID = null;
			this.txtKieuthuocVT.ExtraWidth = 0;
			this.txtKieuthuocVT.FillValueAfterSelect = false;
			this.txtKieuthuocVT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuthuocVT.LOAI_DANHMUC = "KIEUTHUOCVT";
			this.txtKieuthuocVT.Location = new global::System.Drawing.Point(528, 46);
			this.txtKieuthuocVT.MaxHeight = -1;
			this.txtKieuthuocVT.MinTypedCharacters = 2;
			this.txtKieuthuocVT.MyCode = "-1";
			this.txtKieuthuocVT.MyID = "-1";
			this.txtKieuthuocVT.Name = "txtKieuthuocVT";
			this.txtKieuthuocVT.RaiseEvent = false;
			this.txtKieuthuocVT.RaiseEventEnter = false;
			this.txtKieuthuocVT.RaiseEventEnterWhenEmpty = false;
			this.txtKieuthuocVT.SelectedIndex = -1;
			this.txtKieuthuocVT.Size = new global::System.Drawing.Size(475, 21);
			this.txtKieuthuocVT.splitChar = '@';
			this.txtKieuthuocVT.splitCharIDAndCode = '#';
			this.txtKieuthuocVT.TabIndex = 2;
			this.txtKieuthuocVT.TakeCode = false;
			this.txtKieuthuocVT.txtMyCode = null;
			this.txtKieuthuocVT.txtMyCode_Edit = null;
			this.txtKieuthuocVT.txtMyID = null;
			this.txtKieuthuocVT.txtMyID_Edit = null;
			this.txtKieuthuocVT.txtMyName = null;
			this.txtKieuthuocVT.txtMyName_Edit = null;
			this.txtKieuthuocVT.txtNext = null;
			this.label7.BackColor = global::System.Drawing.Color.Transparent;
			this.label7.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(411, 47);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(111, 17);
			this.label7.TabIndex = 505;
			this.label7.Text = "Kiểu Nhóm:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNhom._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNhom._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhom._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhom.AddValues = true;
			this.txtNhom.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhom.AutoCompleteList");
			this.txtNhom.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhom.CaseSensitive = false;
			this.txtNhom.CompareNoID = true;
			this.txtNhom.DefaultCode = "-1";
			this.txtNhom.DefaultID = "-1";
			this.txtNhom.Drug_ID = null;
			this.txtNhom.ExtraWidth = 0;
			this.txtNhom.FillValueAfterSelect = false;
			this.txtNhom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhom.LOAI_DANHMUC = "NHOMTHUOC";
			this.txtNhom.Location = new global::System.Drawing.Point(118, 46);
			this.txtNhom.MaxHeight = -1;
			this.txtNhom.MinTypedCharacters = 2;
			this.txtNhom.MyCode = "-1";
			this.txtNhom.MyID = "-1";
			this.txtNhom.Name = "txtNhom";
			this.txtNhom.RaiseEvent = false;
			this.txtNhom.RaiseEventEnter = false;
			this.txtNhom.RaiseEventEnterWhenEmpty = false;
			this.txtNhom.SelectedIndex = -1;
			this.txtNhom.Size = new global::System.Drawing.Size(272, 21);
			this.txtNhom.splitChar = '@';
			this.txtNhom.splitCharIDAndCode = '#';
			this.txtNhom.TabIndex = 2;
			this.txtNhom.TakeCode = false;
			this.txtNhom.txtMyCode = null;
			this.txtNhom.txtMyCode_Edit = null;
			this.txtNhom.txtMyID = null;
			this.txtNhom.txtMyID_Edit = null;
			this.txtNhom.txtMyName = null;
			this.txtNhom.txtMyName_Edit = null;
			this.txtNhom.txtNext = null;
			this.lblMsg.Location = new global::System.Drawing.Point(204, 119);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(563, 25);
			this.lblMsg.TabIndex = 503;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkInrieng.AutoSize = true;
			this.chkInrieng.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkInrieng.Location = new global::System.Drawing.Point(118, 121);
			this.chkInrieng.Name = "chkInrieng";
			this.chkInrieng.Size = new global::System.Drawing.Size(74, 19);
			this.chkInrieng.TabIndex = 5;
			this.chkInrieng.Text = "In riêng?";
			this.chkInrieng.UseVisualStyleBackColor = true;
			this.label8.BackColor = global::System.Drawing.Color.Transparent;
			this.label8.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Red;
			this.label8.Location = new global::System.Drawing.Point(6, 47);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(96, 17);
			this.label8.TabIndex = 501;
			this.label8.Text = "Nhóm:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDrug_Code.BackColor = global::System.Drawing.Color.White;
			this.txtDrug_Code.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDrug_Code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrug_Code.Location = new global::System.Drawing.Point(118, 19);
			this.txtDrug_Code.MaxLength = 10;
			this.txtDrug_Code.Name = "txtDrug_Code";
			this.txtDrug_Code.Size = new global::System.Drawing.Size(128, 21);
			this.txtDrug_Code.TabIndex = 0;
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(6, 22);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(96, 17);
			this.label6.TabIndex = 8;
			this.label6.Text = "Mã chủng loại:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabControl1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(3, 64);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1023, 412);
			this.tabControl1.TabIndex = 18;
			this.tabPage1.Controls.Add(this.grdList);
			this.tabPage1.Controls.Add(this.GroupBox1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1015, 384);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Thông tin chủng loại thuốc";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.grdList.AlternatingColors = true;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin dùng chung</FilterRowInfoText></LocalizableData>";
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdList.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 3);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1012, 224);
			this.grdList.TabIndex = 11;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.errorProvider1.ContainerControl = this;
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1,
				this.toolStripStatusLabel3,
				this.toolStripStatusLabel5,
				this.toolStripStatusLabel7,
				this.toolStripStatusLabel9,
				this.toolStripStatusLabel11
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 550);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(1032, 22);
			this.statusStrip1.TabIndex = 28;
			this.statusStrip1.Text = "statusStrip1";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(143, 17);
			this.toolStripStatusLabel1.Text = "Ctrl+N: Thêm mới             ";
			this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
			this.toolStripStatusLabel3.Size = new global::System.Drawing.Size(138, 17);
			this.toolStripStatusLabel3.Text = "Ctrl+C: Cập nhập             ";
			this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
			this.toolStripStatusLabel5.Size = new global::System.Drawing.Size(89, 17);
			this.toolStripStatusLabel5.Text = "Del: Xóa             ";
			this.toolStripStatusLabel7.Name = "toolStripStatusLabel7";
			this.toolStripStatusLabel7.Size = new global::System.Drawing.Size(99, 17);
			this.toolStripStatusLabel7.Text = "Ctrl+S: Lưu           ";
			this.toolStripStatusLabel9.Name = "toolStripStatusLabel9";
			this.toolStripStatusLabel9.Size = new global::System.Drawing.Size(103, 17);
			this.toolStripStatusLabel9.Text = "Ctrl+P: In ấn          ";
			this.toolStripStatusLabel11.Name = "toolStripStatusLabel11";
			this.toolStripStatusLabel11.Size = new global::System.Drawing.Size(106, 17);
			this.toolStripStatusLabel11.Text = "Escape: Thoát, hủy";
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Controls.Add(this.pictureBox1);
			this.sysColor.Controls.Add(this.label4);
			this.sysColor.Controls.Add(this.lbltendanhmuc);
			this.sysColor.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1032, 58);
			this.sysColor.TabIndex = 32;
			this.pictureBox1.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("pictureBox1.BackgroundImage");
			this.pictureBox1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.pictureBox1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pictureBox1.Location = new global::System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(61, 58);
			this.pictureBox1.TabIndex = 5;
			this.pictureBox1.TabStop = false;
			this.label4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(73, 34);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(948, 20);
			this.label4.TabIndex = 4;
			this.label4.Text = "( BẠN CÓ THỂ DÙNG PHÍM TẮT THAO TÁC)";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lbltendanhmuc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lbltendanhmuc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 18f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbltendanhmuc.Location = new global::System.Drawing.Point(67, 3);
			this.lbltendanhmuc.Name = "lbltendanhmuc";
			this.lbltendanhmuc.Size = new global::System.Drawing.Size(961, 31);
			this.lbltendanhmuc.TabIndex = 3;
			this.lbltendanhmuc.Text = "DANH MỤC CHỦNG LOẠI THUỐC";
			this.lbltendanhmuc.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdInsert.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInsert.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInsert.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsert.Image");
			this.cmdInsert.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInsert.Location = new global::System.Drawing.Point(118, 496);
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(90, 30);
			this.cmdInsert.TabIndex = 34;
			this.cmdInsert.Text = "Thêm";
			this.cmdUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdUpdate.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdUpdate.Location = new global::System.Drawing.Point(214, 496);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(90, 30);
			this.cmdUpdate.TabIndex = 35;
			this.cmdUpdate.Text = "Sửa";
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(310, 496);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(90, 30);
			this.cmdDelete.TabIndex = 36;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.TextHorizontalAlignment = global::Janus.Windows.EditControls.TextAlignment.Near;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(406, 496);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(90, 30);
			this.cmdSave.TabIndex = 37;
			this.cmdSave.Text = "Ghi";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrint.Location = new global::System.Drawing.Point(836, 496);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(90, 30);
			this.cmdPrint.TabIndex = 38;
			this.cmdPrint.Text = "In";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose.Location = new global::System.Drawing.Point(932, 496);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(90, 30);
			this.cmdClose.TabIndex = 39;
			this.cmdClose.Text = "Thoát";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1032, 572);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdPrint);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdDelete);
			base.Controls.Add(this.cmdUpdate);
			base.Controls.Add(this.cmdInsert);
			base.Controls.Add(this.sysColor);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.tabControl1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_danhmuc_loaithuoc";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục chủng loại thuốc";
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.sysColor.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400152C RID: 5420
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400152D RID: 5421
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;

		// Token: 0x0400152E RID: 5422
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;

		// Token: 0x0400152F RID: 5423
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;

		// Token: 0x04001530 RID: 5424
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04001531 RID: 5425
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04001532 RID: 5426
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04001533 RID: 5427
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04001534 RID: 5428
		internal global::System.Windows.Forms.TextBox txtName;

		// Token: 0x04001535 RID: 5429
		internal global::System.Windows.Forms.Label Label3;

		// Token: 0x04001536 RID: 5430
		internal global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04001537 RID: 5431
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x04001538 RID: 5432
		internal global::System.Windows.Forms.TextBox txtPos;

		// Token: 0x04001539 RID: 5433
		internal global::System.Windows.Forms.GroupBox GroupBox1;

		// Token: 0x0400153A RID: 5434
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x0400153B RID: 5435
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x0400153C RID: 5436
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x0400153D RID: 5437
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x0400153E RID: 5438
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x0400153F RID: 5439
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;

		// Token: 0x04001540 RID: 5440
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;

		// Token: 0x04001541 RID: 5441
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel7;

		// Token: 0x04001542 RID: 5442
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel9;

		// Token: 0x04001543 RID: 5443
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel11;

		// Token: 0x04001544 RID: 5444
		private global::System.Windows.Forms.Panel sysColor;

		// Token: 0x04001545 RID: 5445
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x04001546 RID: 5446
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001547 RID: 5447
		private global::System.Windows.Forms.Label lbltendanhmuc;

		// Token: 0x04001548 RID: 5448
		internal global::System.Windows.Forms.TextBox txtDrug_Code;

		// Token: 0x04001549 RID: 5449
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x0400154A RID: 5450
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x0400154B RID: 5451
		private global::System.Windows.Forms.CheckBox chkInrieng;

		// Token: 0x0400154C RID: 5452
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400154D RID: 5453
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x0400154E RID: 5454
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x0400154F RID: 5455
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001550 RID: 5456
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04001551 RID: 5457
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04001552 RID: 5458
		private global::Janus.Windows.EditControls.UIButton cmdInsert;

		// Token: 0x04001553 RID: 5459
		internal global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001554 RID: 5460
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhom;

		// Token: 0x04001555 RID: 5461
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKieuthuocVT;

		// Token: 0x04001556 RID: 5462
		internal global::System.Windows.Forms.Label label7;
	}
}
