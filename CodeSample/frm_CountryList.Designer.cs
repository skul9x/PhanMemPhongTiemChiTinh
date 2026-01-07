namespace CodeSample
{
	// Token: 0x02000004 RID: 4
	public partial class frm_CountryList : global::System.Windows.Forms.Form
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000020E0 File Offset: 0x000002E0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002118 File Offset: 0x00000318
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CodeSample.frm_CountryList));
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtPos = new global::System.Windows.Forms.TextBox();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.txtName = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.cmdSave = new global::System.Windows.Forms.Button();
			this.cmdDelete = new global::System.Windows.Forms.Button();
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			this.cmdInsert = new global::System.Windows.Forms.Button();
			this.grdList = new global::System.Windows.Forms.DataGridView();
			this.Country_ID = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Pos = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Country_Name = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Desc = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Panel1 = new global::System.Windows.Forms.Panel();
			this.DataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.GroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.Panel1.SuspendLayout();
			base.SuspendLayout();
			this.GroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.GroupBox1.Controls.Add(this.txtPos);
			this.GroupBox1.Controls.Add(this.Label5);
			this.GroupBox1.Controls.Add(this.Label4);
			this.GroupBox1.Controls.Add(this.txtDesc);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.txtName);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.txtID);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Location = new global::System.Drawing.Point(4, 390);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Size = new global::System.Drawing.Size(681, 100);
			this.GroupBox1.TabIndex = 9;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin chi tiết";
			this.GroupBox1.Enter += new global::System.EventHandler(this.GroupBox1_Enter);
			this.txtPos.BackColor = global::System.Drawing.Color.White;
			this.txtPos.Location = new global::System.Drawing.Point(284, 22);
			this.txtPos.Name = "txtPos";
			this.txtPos.Size = new global::System.Drawing.Size(390, 20);
			this.txtPos.TabIndex = 0;
			this.Label5.AutoSize = true;
			this.Label5.Location = new global::System.Drawing.Point(216, 25);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(53, 13);
			this.Label5.TabIndex = 7;
			this.Label5.Text = "Số thứ tự:";
			this.Label4.AutoSize = true;
			this.Label4.ForeColor = global::System.Drawing.Color.Red;
			this.Label4.Location = new global::System.Drawing.Point(675, 45);
			this.Label4.Name = "Label4";
			this.Label4.Size = new global::System.Drawing.Size(17, 13);
			this.Label4.TabIndex = 6;
			this.Label4.Text = "(*)";
			this.txtDesc.Location = new global::System.Drawing.Point(90, 67);
			this.txtDesc.MaxLength = 100;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(584, 20);
			this.txtDesc.TabIndex = 2;
			this.Label3.AutoSize = true;
			this.Label3.Location = new global::System.Drawing.Point(22, 70);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(63, 13);
			this.Label3.TabIndex = 4;
			this.Label3.Text = "Mô tả thêm:";
			this.txtName.Location = new global::System.Drawing.Point(90, 44);
			this.txtName.MaxLength = 100;
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(584, 20);
			this.txtName.TabIndex = 1;
			this.Label2.AutoSize = true;
			this.Label2.Location = new global::System.Drawing.Point(22, 47);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(56, 13);
			this.Label2.TabIndex = 2;
			this.Label2.Text = "Tên nước:";
			this.txtID.BackColor = global::System.Drawing.Color.White;
			this.txtID.Location = new global::System.Drawing.Point(90, 22);
			this.txtID.MaxLength = 3;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(100, 20);
			this.txtID.TabIndex = 1;
			this.Label1.AutoSize = true;
			this.Label1.Location = new global::System.Drawing.Point(22, 25);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(49, 13);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Mã nước";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdPrint.Location = new global::System.Drawing.Point(499, 498);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(84, 26);
			this.cmdPrint.TabIndex = 15;
			this.cmdPrint.Text = "In ấn";
			this.cmdPrint.UseVisualStyleBackColor = true;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdClose.Location = new global::System.Drawing.Point(590, 498);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(87, 26);
			this.cmdClose.TabIndex = 16;
			this.cmdClose.Text = "Thoát";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.cmdClose.Click += new global::System.EventHandler(this.cmdClose_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSave.Location = new global::System.Drawing.Point(341, 498);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(79, 26);
			this.cmdSave.TabIndex = 14;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.UseVisualStyleBackColor = true;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdDelete.Location = new global::System.Drawing.Point(256, 498);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(79, 26);
			this.cmdDelete.TabIndex = 13;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.UseVisualStyleBackColor = true;
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.cmdUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdUpdate.Location = new global::System.Drawing.Point(166, 498);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(84, 26);
			this.cmdUpdate.TabIndex = 12;
			this.cmdUpdate.Text = "Cập nhật";
			this.cmdUpdate.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdUpdate.UseVisualStyleBackColor = true;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdInsert.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInsert.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInsert.Image");
			this.cmdInsert.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdInsert.Location = new global::System.Drawing.Point(76, 498);
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(84, 26);
			this.cmdInsert.TabIndex = 11;
			this.cmdInsert.Text = "Thêm mới";
			this.cmdInsert.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdInsert.UseVisualStyleBackColor = true;
			this.cmdInsert.Click += new global::System.EventHandler(this.cmdInsert_Click);
			this.grdList.AllowUserToAddRows = false;
			this.grdList.AllowUserToDeleteRows = false;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.BackgroundColor = global::System.Drawing.Color.White;
			dataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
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
				this.Country_ID,
				this.Pos,
				this.Country_Name,
				this.Desc
			});
			dataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.grdList.DefaultCellStyle = dataGridViewCellStyle2;
			this.grdList.Location = new global::System.Drawing.Point(4, 115);
			this.grdList.Name = "grdList";
			dataGridViewCellStyle3.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = global::System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.grdList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.grdList.RowHeadersWidth = 5;
			this.grdList.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.grdList.Size = new global::System.Drawing.Size(680, 257);
			this.grdList.TabIndex = 10;
			this.Country_ID.DataPropertyName = "Country_ID";
			this.Country_ID.HeaderText = "Mã nước";
			this.Country_ID.Name = "Country_ID";
			this.Country_ID.ReadOnly = true;
			this.Country_ID.Width = 80;
			this.Pos.DataPropertyName = "Pos";
			this.Pos.HeaderText = "Số thứ tự";
			this.Pos.Name = "Pos";
			this.Pos.Width = 80;
			this.Country_Name.DataPropertyName = "Country_Name";
			this.Country_Name.HeaderText = "Tên nước";
			this.Country_Name.Name = "Country_Name";
			this.Country_Name.ReadOnly = true;
			this.Country_Name.Width = 200;
			this.Desc.DataPropertyName = "Desc";
			this.Desc.HeaderText = "Mô tả thêm";
			this.Desc.Name = "Desc";
			this.Desc.ReadOnly = true;
			this.Desc.Width = 200;
			this.PictureBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.PictureBox1.Location = new global::System.Drawing.Point(0, 0);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(687, 76);
			this.PictureBox1.TabIndex = 2;
			this.PictureBox1.TabStop = false;
			this.Panel1.Controls.Add(this.PictureBox1);
			this.Panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Panel1.Location = new global::System.Drawing.Point(0, 0);
			this.Panel1.Name = "Panel1";
			this.Panel1.Size = new global::System.Drawing.Size(687, 76);
			this.Panel1.TabIndex = 8;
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
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(687, 529);
			base.Controls.Add(this.GroupBox1);
			base.Controls.Add(this.cmdPrint);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdDelete);
			base.Controls.Add(this.cmdUpdate);
			base.Controls.Add(this.cmdInsert);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.Panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_CountryList";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Country List";
			base.Load += new global::System.EventHandler(this.frm_Country_Load);
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.Panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000003 RID: 3
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000004 RID: 4
		internal global::System.Windows.Forms.GroupBox GroupBox1;

		// Token: 0x04000005 RID: 5
		internal global::System.Windows.Forms.TextBox txtPos;

		// Token: 0x04000006 RID: 6
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x04000007 RID: 7
		internal global::System.Windows.Forms.Label Label4;

		// Token: 0x04000008 RID: 8
		internal global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04000009 RID: 9
		internal global::System.Windows.Forms.Label Label3;

		// Token: 0x0400000A RID: 10
		internal global::System.Windows.Forms.TextBox txtName;

		// Token: 0x0400000B RID: 11
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x0400000C RID: 12
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x0400000D RID: 13
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x0400000E RID: 14
		internal global::System.Windows.Forms.Button cmdPrint;

		// Token: 0x0400000F RID: 15
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;

		// Token: 0x04000010 RID: 16
		internal global::System.Windows.Forms.Button cmdClose;

		// Token: 0x04000011 RID: 17
		internal global::System.Windows.Forms.Button cmdSave;

		// Token: 0x04000012 RID: 18
		internal global::System.Windows.Forms.Button cmdDelete;

		// Token: 0x04000013 RID: 19
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;

		// Token: 0x04000014 RID: 20
		internal global::System.Windows.Forms.Button cmdUpdate;

		// Token: 0x04000015 RID: 21
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;

		// Token: 0x04000016 RID: 22
		internal global::System.Windows.Forms.Button cmdInsert;

		// Token: 0x04000017 RID: 23
		internal global::System.Windows.Forms.DataGridView grdList;

		// Token: 0x04000018 RID: 24
		internal global::System.Windows.Forms.PictureBox PictureBox1;

		// Token: 0x04000019 RID: 25
		internal global::System.Windows.Forms.Panel Panel1;

		// Token: 0x0400001A RID: 26
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Country_ID;

		// Token: 0x0400001B RID: 27
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Pos;

		// Token: 0x0400001C RID: 28
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Country_Name;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Desc;

		// Token: 0x0400001E RID: 30
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
	}
}
