namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000054 RID: 84
	public partial class GridOptions : global::VMS.LIS.CommonLibrary.BaseForm
	{
		// Token: 0x06000325 RID: 805 RVA: 0x0001B348 File Offset: 0x00019548
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0001B380 File Offset: 0x00019580
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.cmdHelp = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.chkReverse = new global::System.Windows.Forms.CheckBox();
			this.cmdApply = new global::System.Windows.Forms.Button();
			this.grdList = new global::System.Windows.Forms.DataGridView();
			this.CHON = new global::System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.Header = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Align = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColName = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.intAlign = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cboAlign = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.chkAll = new global::System.Windows.Forms.CheckBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.optLast = new global::System.Windows.Forms.RadioButton();
			this.optEqual = new global::System.Windows.Forms.RadioButton();
			this.optNo = new global::System.Windows.Forms.RadioButton();
			this.dataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Location = new global::System.Drawing.Point(5, 3);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(599, 448);
			this.tabControl1.TabIndex = 0;
			this.tabPage1.Controls.Add(this.cmdHelp);
			this.tabPage1.Controls.Add(this.cmdOK);
			this.tabPage1.Controls.Add(this.cmdCancel);
			this.tabPage1.Controls.Add(this.panel1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(591, 422);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Thông tin chung";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.cmdHelp.Location = new global::System.Drawing.Point(16, 381);
			this.cmdHelp.Name = "cmdHelp";
			this.cmdHelp.Size = new global::System.Drawing.Size(83, 26);
			this.cmdHelp.TabIndex = 8;
			this.cmdHelp.Text = "Trợ giúp";
			this.cmdHelp.UseVisualStyleBackColor = true;
			this.cmdOK.Location = new global::System.Drawing.Point(404, 381);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(83, 26);
			this.cmdOK.TabIndex = 7;
			this.cmdOK.Text = "Đồng ý";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.cmdOK.Click += new global::System.EventHandler(this.cmdOK_Click);
			this.cmdCancel.Location = new global::System.Drawing.Point(502, 381);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(83, 26);
			this.cmdCancel.TabIndex = 6;
			this.cmdCancel.Text = "Hủy bỏ";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.chkReverse);
			this.panel1.Controls.Add(this.cmdApply);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Controls.Add(this.cboAlign);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.chkAll);
			this.panel1.Controls.Add(this.groupBox1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(3, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(585, 359);
			this.panel1.TabIndex = 5;
			this.chkReverse.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkReverse.AutoSize = true;
			this.chkReverse.Location = new global::System.Drawing.Point(125, 234);
			this.chkReverse.Name = "chkReverse";
			this.chkReverse.Size = new global::System.Drawing.Size(73, 17);
			this.chkReverse.TabIndex = 6;
			this.chkReverse.Text = "Đảo chọn";
			this.chkReverse.UseVisualStyleBackColor = true;
			this.chkReverse.CheckedChanged += new global::System.EventHandler(this.chkReverse_CheckedChanged);
			this.cmdApply.Location = new global::System.Drawing.Point(259, 320);
			this.cmdApply.Name = "cmdApply";
			this.cmdApply.Size = new global::System.Drawing.Size(93, 26);
			this.cmdApply.TabIndex = 5;
			this.cmdApply.Text = "Áp dụng";
			this.cmdApply.UseVisualStyleBackColor = true;
			this.cmdApply.Click += new global::System.EventHandler(this.cmdApply_Click);
			this.grdList.AllowUserToAddRows = false;
			this.grdList.AllowUserToDeleteRows = false;
			this.grdList.AllowUserToOrderColumns = true;
			this.grdList.AllowUserToResizeColumns = false;
			this.grdList.AllowUserToResizeRows = false;
			this.grdList.BackgroundColor = global::System.Drawing.Color.White;
			dataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = global::System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = global::System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.grdList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.grdList.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grdList.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.CHON,
				this.Header,
				this.Align,
				this.ColName,
				this.intAlign
			});
			dataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.grdList.DefaultCellStyle = dataGridViewCellStyle2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.MultiSelect = false;
			this.grdList.Name = "grdList";
			dataGridViewCellStyle3.BackColor = global::System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.grdList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.grdList.RowHeadersWidth = 5;
			dataGridViewCellStyle4.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.grdList.RowsDefaultCellStyle = dataGridViewCellStyle4;
			this.grdList.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.grdList.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.grdList.Size = new global::System.Drawing.Size(583, 223);
			this.grdList.TabIndex = 0;
			this.CHON.DataPropertyName = "CHON";
			dataGridViewCellStyle5.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
			dataGridViewCellStyle5.NullValue = false;
			this.CHON.DefaultCellStyle = dataGridViewCellStyle5;
			this.CHON.FalseValue = "0";
			this.CHON.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
			this.CHON.HeaderText = "Hiện/ẩn";
			this.CHON.Name = "CHON";
			this.CHON.TrueValue = "1";
			this.CHON.Width = 150;
			this.Header.DataPropertyName = "Header";
			this.Header.HeaderText = "Tiêu đề cột(Header Text)";
			this.Header.Name = "Header";
			this.Header.ReadOnly = true;
			this.Header.Width = 275;
			this.Align.DataPropertyName = "Align";
			this.Align.HeaderText = "Căn chỉnh lề";
			this.Align.Name = "Align";
			this.Align.ReadOnly = true;
			this.Align.Width = 150;
			this.ColName.DataPropertyName = "ColName";
			this.ColName.HeaderText = "Column4";
			this.ColName.Name = "ColName";
			this.ColName.Visible = false;
			this.intAlign.DataPropertyName = "intAlign";
			this.intAlign.HeaderText = "Column1";
			this.intAlign.Name = "intAlign";
			this.intAlign.Visible = false;
			this.cboAlign.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cboAlign.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboAlign.FormattingEnabled = true;
			this.cboAlign.Items.AddRange(new object[]
			{
				"Mặc định",
				"Trái",
				"Giữa",
				"Phải"
			});
			this.cboAlign.Location = new global::System.Drawing.Point(112, 324);
			this.cboAlign.Name = "cboAlign";
			this.cboAlign.Size = new global::System.Drawing.Size(141, 21);
			this.cboAlign.TabIndex = 4;
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(9, 327);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(97, 13);
			this.label1.TabIndex = 3;
			this.label1.Text = "Căn chỉnh các cột:";
			this.chkAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkAll.AutoSize = true;
			this.chkAll.Location = new global::System.Drawing.Point(12, 234);
			this.chkAll.Name = "chkAll";
			this.chkAll.Size = new global::System.Drawing.Size(98, 17);
			this.chkAll.TabIndex = 1;
			this.chkAll.Text = "Chọn tất/bỏ tất";
			this.chkAll.UseVisualStyleBackColor = true;
			this.chkAll.CheckedChanged += new global::System.EventHandler(this.chkAll_CheckedChanged);
			this.groupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.groupBox1.Controls.Add(this.optLast);
			this.groupBox1.Controls.Add(this.optEqual);
			this.groupBox1.Controls.Add(this.optNo);
			this.groupBox1.Location = new global::System.Drawing.Point(6, 257);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(354, 56);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Chế độ co dãn";
			this.optLast.AutoSize = true;
			this.optLast.Location = new global::System.Drawing.Point(241, 25);
			this.optLast.Name = "optLast";
			this.optLast.Size = new global::System.Drawing.Size(105, 17);
			this.optLast.TabIndex = 2;
			this.optLast.TabStop = true;
			this.optLast.Text = "Mở rộng cột cuối";
			this.optLast.UseVisualStyleBackColor = true;
			this.optLast.CheckedChanged += new global::System.EventHandler(this.optLast_CheckedChanged);
			this.optEqual.AutoSize = true;
			this.optEqual.Location = new global::System.Drawing.Point(119, 25);
			this.optEqual.Name = "optEqual";
			this.optEqual.Size = new global::System.Drawing.Size(106, 17);
			this.optEqual.TabIndex = 1;
			this.optEqual.TabStop = true;
			this.optEqual.Text = "Dãn đều các cột";
			this.optEqual.UseVisualStyleBackColor = true;
			this.optEqual.CheckedChanged += new global::System.EventHandler(this.optEqual_CheckedChanged);
			this.optNo.AutoSize = true;
			this.optNo.Location = new global::System.Drawing.Point(6, 25);
			this.optNo.Name = "optNo";
			this.optNo.Size = new global::System.Drawing.Size(92, 17);
			this.optNo.TabIndex = 0;
			this.optNo.TabStop = true;
			this.optNo.Text = "Không co dãn";
			this.optNo.UseVisualStyleBackColor = true;
			this.optNo.CheckedChanged += new global::System.EventHandler(this.optNo_CheckedChanged);
			this.dataGridViewTextBoxColumn1.DataPropertyName = "Header";
			this.dataGridViewTextBoxColumn1.HeaderText = "Tiêu đề cột(Header Text)";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			this.dataGridViewTextBoxColumn1.ReadOnly = true;
			this.dataGridViewTextBoxColumn1.Width = 275;
			this.dataGridViewTextBoxColumn2.DataPropertyName = "Align";
			this.dataGridViewTextBoxColumn2.HeaderText = "Căn chỉnh lề";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			this.dataGridViewTextBoxColumn2.ReadOnly = true;
			this.dataGridViewTextBoxColumn2.Width = 150;
			this.dataGridViewTextBoxColumn3.DataPropertyName = "ColName";
			this.dataGridViewTextBoxColumn3.HeaderText = "Column4";
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			this.dataGridViewTextBoxColumn3.Visible = false;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "intAlign";
			this.dataGridViewTextBoxColumn4.HeaderText = "Column1";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(607, 455);
			base.Controls.Add(this.tabControl1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "GridOptions";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cấu hình thông tin trên DataGridView";
			base.Load += new global::System.EventHandler(this.GridOptions_Load);
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040001DF RID: 479
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001E0 RID: 480
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x040001E1 RID: 481
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x040001E2 RID: 482
		private global::System.Windows.Forms.DataGridView grdList;

		// Token: 0x040001E3 RID: 483
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040001E4 RID: 484
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040001E5 RID: 485
		private global::System.Windows.Forms.RadioButton optLast;

		// Token: 0x040001E6 RID: 486
		private global::System.Windows.Forms.RadioButton optEqual;

		// Token: 0x040001E7 RID: 487
		private global::System.Windows.Forms.RadioButton optNo;

		// Token: 0x040001E8 RID: 488
		private global::System.Windows.Forms.CheckBox chkAll;

		// Token: 0x040001E9 RID: 489
		private global::System.Windows.Forms.Button cmdHelp;

		// Token: 0x040001EA RID: 490
		private global::System.Windows.Forms.Button cmdOK;

		// Token: 0x040001EB RID: 491
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x040001EC RID: 492
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040001ED RID: 493
		private global::System.Windows.Forms.Button cmdApply;

		// Token: 0x040001EE RID: 494
		private global::System.Windows.Forms.ComboBox cboAlign;

		// Token: 0x040001EF RID: 495
		private global::System.Windows.Forms.CheckBox chkReverse;

		// Token: 0x040001F0 RID: 496
		private global::System.Windows.Forms.DataGridViewCheckBoxColumn CHON;

		// Token: 0x040001F1 RID: 497
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Header;

		// Token: 0x040001F2 RID: 498
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Align;

		// Token: 0x040001F3 RID: 499
		private global::System.Windows.Forms.DataGridViewTextBoxColumn ColName;

		// Token: 0x040001F4 RID: 500
		private global::System.Windows.Forms.DataGridViewTextBoxColumn intAlign;

		// Token: 0x040001F5 RID: 501
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x040001F6 RID: 502
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x040001F7 RID: 503
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x040001F8 RID: 504
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
	}
}
