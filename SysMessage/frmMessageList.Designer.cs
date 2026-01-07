namespace VietBa.HISLink.CommonLibrary
{
	// Token: 0x02000003 RID: 3
	public partial class frmMessageList : global::System.Windows.Forms.Form
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00003C7C File Offset: 0x00001E7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003CB4 File Offset: 0x00001EB4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBa.HISLink.CommonLibrary.frmMessageList));
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdInsert = new global::System.Windows.Forms.ToolStripButton();
			this.cmdUpdate = new global::System.Windows.Forms.ToolStripButton();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSearchOnGrid = new global::System.Windows.Forms.ToolStripButton();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXML = new global::System.Windows.Forms.ToolStripButton();
			this.cmdClose = new global::System.Windows.Forms.ToolStripButton();
			this.staGuide = new global::System.Windows.Forms.StatusStrip();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cboActType = new global::System.Windows.Forms.ComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtEnContent = new global::System.Windows.Forms.TextBox();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.cboSubsystem = new global::System.Windows.Forms.ComboBox();
			this.lAc = new global::System.Windows.Forms.Label();
			this.cboMsgType = new global::System.Windows.Forms.ComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtVncontent = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtMsgCode = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.grdList = new global::System.Windows.Forms.DataGridView();
			this.lblMessage = new global::System.Windows.Forms.Label();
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
			this.Column12 = new global::System.Windows.Forms.DataGridViewImageColumn();
			this.colMsg_Code = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colsMsg_Type = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colsSubSystem_Name = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colsAct_Type = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colVnMsg_Content = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colEnMgs_Content = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colVnMsg_Title = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colEnMsg_Title = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colsDesc = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMsg_Type = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colAction_Type = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colSubsystem_ID = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.toolStrip1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdInsert,
				this.cmdUpdate,
				this.cmdDelete,
				this.toolStripSeparator1,
				this.cmdSearchOnGrid,
				this.cmdPrint,
				this.cmdXML,
				this.cmdClose
			});
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(943, 25);
			this.toolStrip1.TabIndex = 3;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdInsert.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdInsert.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsert.Image");
			this.cmdInsert.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(23, 22);
			this.cmdInsert.Text = "toolStripButton1";
			this.cmdInsert.ToolTipText = "Thêm mới Message";
			this.cmdUpdate.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(23, 22);
			this.cmdUpdate.Text = "toolStripButton2";
			this.cmdUpdate.ToolTipText = "Cập nhật Message";
			this.cmdDelete.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(23, 22);
			this.cmdDelete.Text = "toolStripButton3";
			this.cmdDelete.ToolTipText = "Xóa Message đang chọn trên lưới";
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 25);
			this.cmdSearchOnGrid.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdSearchOnGrid.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearchOnGrid.Image");
			this.cmdSearchOnGrid.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSearchOnGrid.Name = "cmdSearchOnGrid";
			this.cmdSearchOnGrid.Size = new global::System.Drawing.Size(23, 22);
			this.cmdSearchOnGrid.Text = "toolStripButton1";
			this.cmdSearchOnGrid.ToolTipText = "Tìm kiếm Message trên lưới dữ liệu";
			this.cmdPrint.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(23, 22);
			this.cmdPrint.Text = "toolStripButton4";
			this.cmdPrint.ToolTipText = "In danh sách các Message trên lưới";
			this.cmdXML.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdXML.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXML.Image");
			this.cmdXML.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXML.Name = "cmdXML";
			this.cmdXML.Size = new global::System.Drawing.Size(23, 22);
			this.cmdXML.ToolTipText = "Xuất ra file XML";
			this.cmdXML.Click += new global::System.EventHandler(this.cmdXML_Click);
			this.cmdClose.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(23, 22);
			this.cmdClose.Text = "toolStripButton5";
			this.cmdClose.ToolTipText = "Thoát";
			this.staGuide.Location = new global::System.Drawing.Point(0, 492);
			this.staGuide.Name = "staGuide";
			this.staGuide.Size = new global::System.Drawing.Size(943, 22);
			this.staGuide.TabIndex = 4;
			this.staGuide.Text = "statusStrip1";
			this.groupBox1.Controls.Add(this.cboActType);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.txtEnContent);
			this.groupBox1.Controls.Add(this.Label5);
			this.groupBox1.Controls.Add(this.cmdSearch);
			this.groupBox1.Controls.Add(this.cboSubsystem);
			this.groupBox1.Controls.Add(this.lAc);
			this.groupBox1.Controls.Add(this.cboMsgType);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.txtVncontent);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.txtMsgCode);
			this.groupBox1.Controls.Add(this.Label1);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Location = new global::System.Drawing.Point(0, 25);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(943, 101);
			this.groupBox1.TabIndex = 5;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Search Information";
			this.cboActType.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboActType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboActType.FormattingEnabled = true;
			this.cboActType.Items.AddRange(new object[]
			{
				"",
				"Thêm mới-INSERT",
				"Cập nhật-UPDATE",
				"Xóa-DELETE",
				"Lấy dữ liệu-SELECT"
			});
			this.cboActType.Location = new global::System.Drawing.Point(590, 19);
			this.cboActType.Name = "cboActType";
			this.cboActType.Size = new global::System.Drawing.Size(189, 21);
			this.cboActType.TabIndex = 14;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(527, 45);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(61, 13);
			this.label6.TabIndex = 15;
			this.label6.Text = "Subsystem:";
			this.txtEnContent.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtEnContent.BackColor = global::System.Drawing.Color.White;
			this.txtEnContent.Location = new global::System.Drawing.Point(105, 65);
			this.txtEnContent.MaxLength = 100;
			this.txtEnContent.Name = "txtEnContent";
			this.txtEnContent.Size = new global::System.Drawing.Size(674, 20);
			this.txtEnContent.TabIndex = 9;
			this.Label5.AutoSize = true;
			this.Label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label5.Location = new global::System.Drawing.Point(9, 66);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(83, 13);
			this.Label5.TabIndex = 10;
			this.Label5.Text = "Msg.EnContent:";
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSearch.Location = new global::System.Drawing.Point(785, 19);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(139, 44);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm(Ctrl+F)";
			this.cmdSearch.UseVisualStyleBackColor = true;
			this.cboSubsystem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboSubsystem.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSubsystem.FormattingEnabled = true;
			this.cboSubsystem.Location = new global::System.Drawing.Point(590, 41);
			this.cboSubsystem.Name = "cboSubsystem";
			this.cboSubsystem.Size = new global::System.Drawing.Size(189, 21);
			this.cboSubsystem.TabIndex = 2;
			this.lAc.AutoSize = true;
			this.lAc.Location = new global::System.Drawing.Point(527, 22);
			this.lAc.Name = "lAc";
			this.lAc.Size = new global::System.Drawing.Size(63, 13);
			this.lAc.TabIndex = 8;
			this.lAc.Text = "Action type:";
			this.cboMsgType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMsgType.FormattingEnabled = true;
			this.cboMsgType.Items.AddRange(new object[]
			{
				"",
				"Information",
				"Warning",
				"YesNo",
				"OKCancel",
				"Error"
			});
			this.cboMsgType.Location = new global::System.Drawing.Point(354, 19);
			this.cboMsgType.Name = "cboMsgType";
			this.cboMsgType.Size = new global::System.Drawing.Size(167, 21);
			this.cboMsgType.TabIndex = 1;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(271, 22);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(77, 13);
			this.label3.TabIndex = 6;
			this.label3.Text = "Message Type";
			this.txtVncontent.BackColor = global::System.Drawing.Color.White;
			this.txtVncontent.Location = new global::System.Drawing.Point(105, 42);
			this.txtVncontent.MaxLength = 100;
			this.txtVncontent.Name = "txtVncontent";
			this.txtVncontent.Size = new global::System.Drawing.Size(416, 20);
			this.txtVncontent.TabIndex = 3;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(9, 44);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(83, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "Msg.VnContent:";
			this.txtMsgCode.BackColor = global::System.Drawing.Color.White;
			this.txtMsgCode.Location = new global::System.Drawing.Point(105, 19);
			this.txtMsgCode.MaxLength = 20;
			this.txtMsgCode.Name = "txtMsgCode";
			this.txtMsgCode.Size = new global::System.Drawing.Size(160, 20);
			this.txtMsgCode.TabIndex = 0;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(9, 22);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(90, 13);
			this.Label1.TabIndex = 2;
			this.Label1.Text = "Message Code";
			this.grdList.AllowUserToAddRows = false;
			this.grdList.BackgroundColor = global::System.Drawing.Color.White;
			this.grdList.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grdList.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.Column12,
				this.colMsg_Code,
				this.colsMsg_Type,
				this.colsSubSystem_Name,
				this.colsAct_Type,
				this.colVnMsg_Content,
				this.colEnMgs_Content,
				this.colVnMsg_Title,
				this.colEnMsg_Title,
				this.colsDesc,
				this.colMsg_Type,
				this.colAction_Type,
				this.colSubsystem_ID
			});
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.Location = new global::System.Drawing.Point(0, 126);
			this.grdList.Name = "grdList";
			this.grdList.RowHeadersWidth = 5;
			this.grdList.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.grdList.Size = new global::System.Drawing.Size(943, 366);
			this.grdList.TabIndex = 6;
			this.lblMessage.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblMessage.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.lblMessage.Location = new global::System.Drawing.Point(342, 2);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(600, 23);
			this.lblMessage.TabIndex = 13;
			this.lblMessage.Text = "Label5";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblMessage.Visible = false;
			this.dataGridViewTextBoxColumn1.DataPropertyName = "Msg_Code";
			this.dataGridViewTextBoxColumn1.HeaderText = "Mã Message";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			this.dataGridViewTextBoxColumn1.ReadOnly = true;
			this.dataGridViewTextBoxColumn2.DataPropertyName = "sMsg_Type";
			this.dataGridViewTextBoxColumn2.HeaderText = "Loại Message";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			this.dataGridViewTextBoxColumn2.ReadOnly = true;
			this.dataGridViewTextBoxColumn3.DataPropertyName = "sSubSystem_Name";
			this.dataGridViewTextBoxColumn3.HeaderText = "Thuộc phân hệ";
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			this.dataGridViewTextBoxColumn3.ReadOnly = true;
			this.dataGridViewTextBoxColumn3.Width = 200;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "sAct_Type";
			this.dataGridViewTextBoxColumn4.HeaderText = "Loại thao tác";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.ReadOnly = true;
			this.dataGridViewTextBoxColumn5.DataPropertyName = "VnMsg_Content";
			this.dataGridViewTextBoxColumn5.HeaderText = "Nội dung tiếng Việt";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			this.dataGridViewTextBoxColumn5.ReadOnly = true;
			this.dataGridViewTextBoxColumn5.Width = 250;
			this.dataGridViewTextBoxColumn6.DataPropertyName = "EnMgs_Content";
			this.dataGridViewTextBoxColumn6.HeaderText = "Nội dung tiếng Anh";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			this.dataGridViewTextBoxColumn6.ReadOnly = true;
			this.dataGridViewTextBoxColumn6.Width = 250;
			this.dataGridViewTextBoxColumn7.DataPropertyName = "VnMsg_Title";
			this.dataGridViewTextBoxColumn7.HeaderText = "Tiêu đề tiếng Việt";
			this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
			this.dataGridViewTextBoxColumn7.ReadOnly = true;
			this.dataGridViewTextBoxColumn7.Width = 150;
			this.dataGridViewTextBoxColumn8.DataPropertyName = "EnMsg_Title";
			this.dataGridViewTextBoxColumn8.HeaderText = "Tiêu đề tiếng Anh";
			this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
			this.dataGridViewTextBoxColumn8.ReadOnly = true;
			this.dataGridViewTextBoxColumn8.Width = 150;
			this.dataGridViewTextBoxColumn9.DataPropertyName = "sDesc";
			this.dataGridViewTextBoxColumn9.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
			this.dataGridViewTextBoxColumn9.ReadOnly = true;
			this.dataGridViewTextBoxColumn9.Width = 250;
			this.dataGridViewTextBoxColumn10.DataPropertyName = "Msg_Type";
			this.dataGridViewTextBoxColumn10.HeaderText = "Msg_Type";
			this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
			this.dataGridViewTextBoxColumn10.ReadOnly = true;
			this.dataGridViewTextBoxColumn10.ToolTipText = "H";
			this.dataGridViewTextBoxColumn10.Visible = false;
			this.dataGridViewTextBoxColumn11.DataPropertyName = "Action_Type";
			this.dataGridViewTextBoxColumn11.HeaderText = "ActionType";
			this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
			this.dataGridViewTextBoxColumn11.ReadOnly = true;
			this.dataGridViewTextBoxColumn11.ToolTipText = "H";
			this.dataGridViewTextBoxColumn11.Visible = false;
			this.dataGridViewTextBoxColumn12.DataPropertyName = "Subsystem_ID";
			this.dataGridViewTextBoxColumn12.HeaderText = "Subsystem_ID";
			this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
			this.dataGridViewTextBoxColumn12.ReadOnly = true;
			this.dataGridViewTextBoxColumn12.ToolTipText = "H";
			this.dataGridViewTextBoxColumn12.Visible = false;
			this.Column12.HeaderText = "";
			this.Column12.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("Column12.Image");
			this.Column12.Name = "Column12";
			this.Column12.Width = 20;
			this.colMsg_Code.DataPropertyName = "Msg_Code";
			this.colMsg_Code.HeaderText = "Mã Message";
			this.colMsg_Code.Name = "colMsg_Code";
			this.colMsg_Code.ReadOnly = true;
			this.colMsg_Code.Width = 200;
			this.colsMsg_Type.DataPropertyName = "sMsg_Type";
			this.colsMsg_Type.HeaderText = "Loại Message";
			this.colsMsg_Type.Name = "colsMsg_Type";
			this.colsMsg_Type.ReadOnly = true;
			this.colsSubSystem_Name.DataPropertyName = "sSubSystem_Name";
			this.colsSubSystem_Name.HeaderText = "Thuộc phân hệ";
			this.colsSubSystem_Name.Name = "colsSubSystem_Name";
			this.colsSubSystem_Name.ReadOnly = true;
			this.colsSubSystem_Name.Width = 200;
			this.colsAct_Type.DataPropertyName = "sAct_Type";
			this.colsAct_Type.HeaderText = "Loại thao tác";
			this.colsAct_Type.Name = "colsAct_Type";
			this.colsAct_Type.ReadOnly = true;
			this.colVnMsg_Content.DataPropertyName = "VnMsg_Content";
			this.colVnMsg_Content.HeaderText = "Nội dung tiếng Việt";
			this.colVnMsg_Content.Name = "colVnMsg_Content";
			this.colVnMsg_Content.ReadOnly = true;
			this.colVnMsg_Content.Width = 250;
			this.colEnMgs_Content.DataPropertyName = "EnMgs_Content";
			this.colEnMgs_Content.HeaderText = "Nội dung tiếng Anh";
			this.colEnMgs_Content.Name = "colEnMgs_Content";
			this.colEnMgs_Content.ReadOnly = true;
			this.colEnMgs_Content.Width = 250;
			this.colVnMsg_Title.DataPropertyName = "VnMsg_Title";
			this.colVnMsg_Title.HeaderText = "Tiêu đề tiếng Việt";
			this.colVnMsg_Title.Name = "colVnMsg_Title";
			this.colVnMsg_Title.ReadOnly = true;
			this.colVnMsg_Title.Width = 150;
			this.colEnMsg_Title.DataPropertyName = "EnMsg_Title";
			this.colEnMsg_Title.HeaderText = "Tiêu đề tiếng Anh";
			this.colEnMsg_Title.Name = "colEnMsg_Title";
			this.colEnMsg_Title.ReadOnly = true;
			this.colEnMsg_Title.Width = 150;
			this.colsDesc.DataPropertyName = "sDesc";
			this.colsDesc.HeaderText = "Mô tả thêm";
			this.colsDesc.Name = "colsDesc";
			this.colsDesc.ReadOnly = true;
			this.colsDesc.Width = 250;
			this.colMsg_Type.DataPropertyName = "Msg_Type";
			this.colMsg_Type.HeaderText = "Msg_Type";
			this.colMsg_Type.Name = "colMsg_Type";
			this.colMsg_Type.ReadOnly = true;
			this.colMsg_Type.ToolTipText = "H";
			this.colMsg_Type.Visible = false;
			this.colAction_Type.DataPropertyName = "Action_Type";
			this.colAction_Type.HeaderText = "ActionType";
			this.colAction_Type.Name = "colAction_Type";
			this.colAction_Type.ReadOnly = true;
			this.colAction_Type.ToolTipText = "H";
			this.colAction_Type.Visible = false;
			this.colSubsystem_ID.DataPropertyName = "Subsystem_ID";
			this.colSubsystem_ID.HeaderText = "Subsystem_ID";
			this.colSubsystem_ID.Name = "colSubsystem_ID";
			this.colSubsystem_ID.ReadOnly = true;
			this.colSubsystem_ID.ToolTipText = "H";
			this.colSubsystem_ID.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(943, 514);
			base.Controls.Add(this.lblMessage);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.staGuide);
			base.Controls.Add(this.toolStrip1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MinimizeBox = false;
			base.Name = "frmMessageList";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Messages Management";
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400002E RID: 46
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.ToolStripButton cmdInsert;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.ToolStripButton cmdUpdate;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.ToolStripButton cmdSearchOnGrid;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.ToolStripButton cmdClose;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.StatusStrip staGuide;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000039 RID: 57
		internal global::System.Windows.Forms.TextBox txtEnContent;

		// Token: 0x0400003A RID: 58
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.Button cmdSearch;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.ComboBox cboSubsystem;

		// Token: 0x0400003D RID: 61
		internal global::System.Windows.Forms.Label lAc;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.ComboBox cboMsgType;

		// Token: 0x0400003F RID: 63
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04000040 RID: 64
		internal global::System.Windows.Forms.TextBox txtVncontent;

		// Token: 0x04000041 RID: 65
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x04000042 RID: 66
		internal global::System.Windows.Forms.TextBox txtMsgCode;

		// Token: 0x04000043 RID: 67
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04000044 RID: 68
		internal global::System.Windows.Forms.DataGridView grdList;

		// Token: 0x04000045 RID: 69
		internal global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.ComboBox cboActType;

		// Token: 0x04000047 RID: 71
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.ToolStripButton cmdXML;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x0400004C RID: 76
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

		// Token: 0x04000051 RID: 81
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

		// Token: 0x04000052 RID: 82
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;

		// Token: 0x04000053 RID: 83
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;

		// Token: 0x04000054 RID: 84
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;

		// Token: 0x04000055 RID: 85
		private global::System.Windows.Forms.DataGridViewImageColumn Column12;

		// Token: 0x04000056 RID: 86
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colMsg_Code;

		// Token: 0x04000057 RID: 87
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colsMsg_Type;

		// Token: 0x04000058 RID: 88
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colsSubSystem_Name;

		// Token: 0x04000059 RID: 89
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colsAct_Type;

		// Token: 0x0400005A RID: 90
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colVnMsg_Content;

		// Token: 0x0400005B RID: 91
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colEnMgs_Content;

		// Token: 0x0400005C RID: 92
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colVnMsg_Title;

		// Token: 0x0400005D RID: 93
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colEnMsg_Title;

		// Token: 0x0400005E RID: 94
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colsDesc;

		// Token: 0x0400005F RID: 95
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colMsg_Type;

		// Token: 0x04000060 RID: 96
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colAction_Type;

		// Token: 0x04000061 RID: 97
		private global::System.Windows.Forms.DataGridViewTextBoxColumn colSubsystem_ID;
	}
}
