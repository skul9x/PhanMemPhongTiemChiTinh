namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000107 RID: 263
	public partial class frm_dmuc_doituongkcb : global::System.Windows.Forms.Form
	{
		// Token: 0x06001BB2 RID: 7090 RVA: 0x00367558 File Offset: 0x00365758
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x00367590 File Offset: 0x00365790
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_doituongkcb));
			this.Label5 = new global::System.Windows.Forms.Label();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.chkAutoPayment = new global::System.Windows.Forms.CheckBox();
			this.chkThanhtoantruockhikham = new global::System.Windows.Forms.CheckBox();
			this.chkLaygiathuocquanhe = new global::System.Windows.Forms.CheckBox();
			this.cboLoaidoituong = new global::System.Windows.Forms.ComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtObjectCode = new global::System.Windows.Forms.TextBox();
			this.txtDiscountDiscorrectLine = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.txtDiscountCorrectLine = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtPos = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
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
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.GroupBox1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.statusStrip1.SuspendLayout();
			base.SuspendLayout();
			this.Label5.Location = new global::System.Drawing.Point(21, 58);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(136, 21);
			this.Label5.TabIndex = 7;
			this.Label5.Text = "% BHYT đúng tuyến:";
			this.Label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabPage1.Controls.Add(this.grdList);
			this.tabPage1.Controls.Add(this.GroupBox1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(813, 471);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Danh mục loại đối tượng";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin nhóm đối tượng bảo hiểm </FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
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
			this.grdList.Size = new global::System.Drawing.Size(807, 250);
			this.grdList.TabIndex = 20;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.GroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.GroupBox1.Controls.Add(this.chkAutoPayment);
			this.GroupBox1.Controls.Add(this.chkThanhtoantruockhikham);
			this.GroupBox1.Controls.Add(this.chkLaygiathuocquanhe);
			this.GroupBox1.Controls.Add(this.cboLoaidoituong);
			this.GroupBox1.Controls.Add(this.label4);
			this.GroupBox1.Controls.Add(this.txtObjectCode);
			this.GroupBox1.Controls.Add(this.txtDiscountDiscorrectLine);
			this.GroupBox1.Controls.Add(this.txtDiscountCorrectLine);
			this.GroupBox1.Controls.Add(this.label9);
			this.GroupBox1.Controls.Add(this.label10);
			this.GroupBox1.Controls.Add(this.txtPos);
			this.GroupBox1.Controls.Add(this.label7);
			this.GroupBox1.Controls.Add(this.label6);
			this.GroupBox1.Controls.Add(this.Label5);
			this.GroupBox1.Controls.Add(this.txtDesc);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.txtName);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.txtID);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.GroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.GroupBox1.Location = new global::System.Drawing.Point(3, 253);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Size = new global::System.Drawing.Size(807, 215);
			this.GroupBox1.TabIndex = 18;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin chi tiết";
			this.GroupBox1.Enter += new global::System.EventHandler(this.GroupBox1_Enter);
			this.chkAutoPayment.AutoSize = true;
			this.chkAutoPayment.Location = new global::System.Drawing.Point(375, 111);
			this.chkAutoPayment.Name = "chkAutoPayment";
			this.chkAutoPayment.Size = new global::System.Drawing.Size(199, 20);
			this.chkAutoPayment.TabIndex = 28;
			this.chkAutoPayment.TabStop = false;
			this.chkAutoPayment.Text = "Tự động thanh toán phí KCB?";
			this.chkAutoPayment.UseVisualStyleBackColor = true;
			this.chkThanhtoantruockhikham.AutoSize = true;
			this.chkThanhtoantruockhikham.Location = new global::System.Drawing.Point(163, 192);
			this.chkThanhtoantruockhikham.Name = "chkThanhtoantruockhikham";
			this.chkThanhtoantruockhikham.Size = new global::System.Drawing.Size(375, 20);
			this.chkThanhtoantruockhikham.TabIndex = 27;
			this.chkThanhtoantruockhikham.TabStop = false;
			this.chkThanhtoantruockhikham.Text = "Cần thanh toán tiền khám trước khi được vào phòng khám?";
			this.chkThanhtoantruockhikham.UseVisualStyleBackColor = true;
			this.chkLaygiathuocquanhe.AutoSize = true;
			this.chkLaygiathuocquanhe.Location = new global::System.Drawing.Point(375, 139);
			this.chkLaygiathuocquanhe.Name = "chkLaygiathuocquanhe";
			this.chkLaygiathuocquanhe.Size = new global::System.Drawing.Size(227, 20);
			this.chkLaygiathuocquanhe.TabIndex = 26;
			this.chkLaygiathuocquanhe.TabStop = false;
			this.chkLaygiathuocquanhe.Text = "Lấy giá thuốc trong bảng quan hệ?";
			this.chkLaygiathuocquanhe.UseVisualStyleBackColor = true;
			this.cboLoaidoituong.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLoaidoituong.FormattingEnabled = true;
			this.cboLoaidoituong.Items.AddRange(new object[]
			{
				"Bảo hiểm y tế",
				"Dịch vụ",
				"Khám sức khỏe",
				"Khám yêu cầu"
			});
			this.cboLoaidoituong.Location = new global::System.Drawing.Point(162, 136);
			this.cboLoaidoituong.Name = "cboLoaidoituong";
			this.cboLoaidoituong.Size = new global::System.Drawing.Size(198, 24);
			this.cboLoaidoituong.TabIndex = 5;
			this.label4.ForeColor = global::System.Drawing.Color.Red;
			this.label4.Location = new global::System.Drawing.Point(21, 138);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(136, 21);
			this.label4.TabIndex = 25;
			this.label4.Text = "Loại đối tượng:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtObjectCode.BackColor = global::System.Drawing.Color.White;
			this.txtObjectCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtObjectCode.Location = new global::System.Drawing.Point(232, 30);
			this.txtObjectCode.MaxLength = 3;
			this.txtObjectCode.Name = "txtObjectCode";
			this.txtObjectCode.Size = new global::System.Drawing.Size(128, 22);
			this.txtObjectCode.TabIndex = 0;
			this.txtDiscountDiscorrectLine.Location = new global::System.Drawing.Point(163, 83);
			this.txtDiscountDiscorrectLine.Name = "txtDiscountDiscorrectLine";
			this.txtDiscountDiscorrectLine.Size = new global::System.Drawing.Size(197, 22);
			this.txtDiscountDiscorrectLine.TabIndex = 3;
			this.txtDiscountCorrectLine.Location = new global::System.Drawing.Point(163, 55);
			this.txtDiscountCorrectLine.Name = "txtDiscountCorrectLine";
			this.txtDiscountCorrectLine.Size = new global::System.Drawing.Size(197, 22);
			this.txtDiscountCorrectLine.TabIndex = 2;
			this.label9.AutoSize = true;
			this.label9.ForeColor = global::System.Drawing.Color.Red;
			this.label9.Location = new global::System.Drawing.Point(366, 83);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(208, 16);
			this.label9.TabIndex = 21;
			this.label9.Text = "(Áp dụng cho đối tượng trái tuyến)";
			this.label10.Location = new global::System.Drawing.Point(21, 85);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(136, 21);
			this.label10.TabIndex = 20;
			this.label10.Text = "% BHYT trái tuyến:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPos.BackColor = global::System.Drawing.Color.White;
			this.txtPos.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPos.Location = new global::System.Drawing.Point(447, 30);
			this.txtPos.MaxLength = 5;
			this.txtPos.Name = "txtPos";
			this.txtPos.Size = new global::System.Drawing.Size(112, 22);
			this.txtPos.TabIndex = 1;
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(372, 34);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(69, 16);
			this.label7.TabIndex = 11;
			this.label7.Text = "Số thứ tự:";
			this.label6.AutoSize = true;
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(366, 55);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(218, 16);
			this.label6.TabIndex = 9;
			this.label6.Text = "(Áp dụng cho đối tượng đúng tuyến)";
			this.txtDesc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDesc.Location = new global::System.Drawing.Point(162, 165);
			this.txtDesc.MaxLength = 100;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(556, 22);
			this.txtDesc.TabIndex = 6;
			this.Label3.Location = new global::System.Drawing.Point(21, 167);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(136, 21);
			this.Label3.TabIndex = 4;
			this.Label3.Text = "Mô tả thêm:";
			this.Label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.Location = new global::System.Drawing.Point(162, 109);
			this.txtName.MaxLength = 100;
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(198, 22);
			this.txtName.TabIndex = 4;
			this.Label2.ForeColor = global::System.Drawing.Color.Red;
			this.Label2.Location = new global::System.Drawing.Point(21, 110);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(136, 21);
			this.Label2.TabIndex = 2;
			this.Label2.Text = "Tên đối tượng:";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.BackColor = global::System.Drawing.Color.White;
			this.txtID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtID.Location = new global::System.Drawing.Point(163, 30);
			this.txtID.MaxLength = 3;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(63, 22);
			this.txtID.TabIndex = 0;
			this.txtID.TabStop = false;
			this.Label1.ForeColor = global::System.Drawing.Color.Red;
			this.Label1.Location = new global::System.Drawing.Point(21, 31);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(136, 21);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Mã đối tượng:";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tabControl1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.tabControl1.Location = new global::System.Drawing.Point(3, 56);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(821, 500);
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
			this.statusStrip1.Size = new global::System.Drawing.Size(827, 22);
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
			this.cmdInsert.TabIndex = 7;
			this.cmdInsert.Text = "Thêm";
			this.cmdInsert.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(298, 562);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(91, 28);
			this.cmdSave.TabIndex = 10;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrint.Location = new global::System.Drawing.Point(632, 562);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(91, 28);
			this.cmdPrint.TabIndex = 11;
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
			this.cmdDelete.TabIndex = 9;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.ToolTipText = "Xóa";
			this.cmdUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdUpdate.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdUpdate.Location = new global::System.Drawing.Point(104, 562);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(91, 28);
			this.cmdUpdate.TabIndex = 8;
			this.cmdUpdate.Text = "Sửa";
			this.cmdUpdate.ToolTipText = "Sửa";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.Location = new global::System.Drawing.Point(729, 562);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(91, 28);
			this.cmdClose.TabIndex = 12;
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
			this.sysColor.Size = new global::System.Drawing.Size(827, 50);
			this.sysColor.TabIndex = 37;
			this.sysColor.Title = "DANH MỤC ĐỐI TƯỢNG THAM GIA KHÁM CHỮA BỆNH";
			this.sysColor.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(827, 621);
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
			base.Name = "frm_dmuc_doituongkcb";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "DANH MỤC ĐỐI TƯỢNG THAM GIA KHÁM CHỮA BỆNH";
			base.Load += new global::System.EventHandler(this.frm_dmuc_doituongkcb_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_doituongkcb_KeyDown);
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

		// Token: 0x04002D39 RID: 11577
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002D3A RID: 11578
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;

		// Token: 0x04002D3B RID: 11579
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x04002D3C RID: 11580
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04002D3D RID: 11581
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;

		// Token: 0x04002D3E RID: 11582
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04002D3F RID: 11583
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04002D40 RID: 11584
		internal global::System.Windows.Forms.GroupBox GroupBox1;

		// Token: 0x04002D41 RID: 11585
		internal global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04002D42 RID: 11586
		internal global::System.Windows.Forms.Label Label3;

		// Token: 0x04002D43 RID: 11587
		internal global::System.Windows.Forms.TextBox txtName;

		// Token: 0x04002D44 RID: 11588
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04002D45 RID: 11589
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04002D46 RID: 11590
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04002D47 RID: 11591
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;

		// Token: 0x04002D48 RID: 11592
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04002D49 RID: 11593
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04002D4D RID: 11597
		internal global::System.Windows.Forms.TextBox txtPos;

		// Token: 0x04002D4E RID: 11598
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x04002D4F RID: 11599
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002D50 RID: 11600
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04002D51 RID: 11601
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x04002D52 RID: 11602
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;

		// Token: 0x04002D53 RID: 11603
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;

		// Token: 0x04002D54 RID: 11604
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel7;

		// Token: 0x04002D55 RID: 11605
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel9;

		// Token: 0x04002D56 RID: 11606
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel11;

		// Token: 0x04002D57 RID: 11607
		private global::VNS.Libs.Utilities.UserControls.Banner sysColor;

		// Token: 0x04002D58 RID: 11608
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04002D59 RID: 11609
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04002D5A RID: 11610
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x04002D5B RID: 11611
		internal global::System.Windows.Forms.Label label10;

		// Token: 0x04002D5C RID: 11612
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txtDiscountDiscorrectLine;

		// Token: 0x04002D5D RID: 11613
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txtDiscountCorrectLine;

		// Token: 0x04002D5E RID: 11614
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002D5F RID: 11615
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x04002D60 RID: 11616
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04002D61 RID: 11617
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04002D62 RID: 11618
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04002D63 RID: 11619
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002D64 RID: 11620
		private global::Janus.Windows.EditControls.UIButton cmdInsert;

		// Token: 0x04002D65 RID: 11621
		internal global::System.Windows.Forms.TextBox txtObjectCode;

		// Token: 0x04002D66 RID: 11622
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04002D67 RID: 11623
		private global::System.Windows.Forms.ComboBox cboLoaidoituong;

		// Token: 0x04002D68 RID: 11624
		private global::System.Windows.Forms.CheckBox chkLaygiathuocquanhe;

		// Token: 0x04002D69 RID: 11625
		private global::System.Windows.Forms.CheckBox chkThanhtoantruockhikham;

		// Token: 0x04002D6A RID: 11626
		private global::System.Windows.Forms.CheckBox chkAutoPayment;
	}
}
