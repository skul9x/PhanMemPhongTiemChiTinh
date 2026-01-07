namespace CodeSample
{
	// Token: 0x02000005 RID: 5
	public partial class frm_Country : global::System.Windows.Forms.Form
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00003E68 File Offset: 0x00002068
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003EA0 File Offset: 0x000020A0
		private void InitializeComponent()
		{
			this.grdList = new global::System.Windows.Forms.DataGridView();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.lblID = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.lblName = new global::System.Windows.Forms.Label();
			this.lblDesc = new global::System.Windows.Forms.Label();
			this.txtName = new global::System.Windows.Forms.TextBox();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.cmdSave = new global::System.Windows.Forms.Button();
			this.cmdDelete = new global::System.Windows.Forms.Button();
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			this.cmdInsert = new global::System.Windows.Forms.Button();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.txtPos = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.Country_ID = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Country_Name = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Pos = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Desc = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.grdList.AllowUserToAddRows = false;
			this.grdList.AllowUserToDeleteRows = false;
			this.grdList.BackgroundColor = global::System.Drawing.Color.White;
			this.grdList.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grdList.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.Country_ID,
				this.Country_Name,
				this.Pos,
				this.Desc
			});
			this.grdList.Location = new global::System.Drawing.Point(5, 3);
			this.grdList.Name = "grdList";
			this.grdList.RowHeadersWidth = 5;
			this.grdList.Size = new global::System.Drawing.Size(525, 224);
			this.grdList.TabIndex = 0;
			this.cmdClose.Location = new global::System.Drawing.Point(448, 341);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(75, 23);
			this.cmdClose.TabIndex = 1;
			this.cmdClose.Text = "Close";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.cmdClose.Click += new global::System.EventHandler(this.cmdClose_Click);
			this.lblID.AutoSize = true;
			this.lblID.Location = new global::System.Drawing.Point(24, 256);
			this.lblID.Name = "lblID";
			this.lblID.Size = new global::System.Drawing.Size(21, 13);
			this.lblID.TabIndex = 2;
			this.lblID.Text = "ID:";
			this.txtID.Location = new global::System.Drawing.Point(66, 253);
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(100, 20);
			this.txtID.TabIndex = 3;
			this.groupBox1.Location = new global::System.Drawing.Point(5, 234);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(525, 10);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.lblName.AutoSize = true;
			this.lblName.Location = new global::System.Drawing.Point(24, 278);
			this.lblName.Name = "lblName";
			this.lblName.Size = new global::System.Drawing.Size(38, 13);
			this.lblName.TabIndex = 5;
			this.lblName.Text = "Name:";
			this.lblDesc.AutoSize = true;
			this.lblDesc.Location = new global::System.Drawing.Point(25, 300);
			this.lblDesc.Name = "lblDesc";
			this.lblDesc.Size = new global::System.Drawing.Size(35, 13);
			this.lblDesc.TabIndex = 6;
			this.lblDesc.Text = "Desc:";
			this.txtName.Location = new global::System.Drawing.Point(66, 275);
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(457, 20);
			this.txtName.TabIndex = 7;
			this.txtDesc.Location = new global::System.Drawing.Point(66, 297);
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.Size = new global::System.Drawing.Size(457, 20);
			this.txtDesc.TabIndex = 8;
			this.cmdSave.Location = new global::System.Drawing.Point(367, 341);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(75, 23);
			this.cmdSave.TabIndex = 9;
			this.cmdSave.Text = "Save";
			this.cmdSave.UseVisualStyleBackColor = true;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdDelete.Location = new global::System.Drawing.Point(286, 341);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(75, 23);
			this.cmdDelete.TabIndex = 10;
			this.cmdDelete.Text = "Delete";
			this.cmdDelete.UseVisualStyleBackColor = true;
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.cmdUpdate.Location = new global::System.Drawing.Point(205, 341);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(75, 23);
			this.cmdUpdate.TabIndex = 11;
			this.cmdUpdate.Text = "Update";
			this.cmdUpdate.UseVisualStyleBackColor = true;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdInsert.Location = new global::System.Drawing.Point(124, 341);
			this.cmdInsert.Name = "cmdInsert";
			this.cmdInsert.Size = new global::System.Drawing.Size(75, 23);
			this.cmdInsert.TabIndex = 12;
			this.cmdInsert.Text = "Insert";
			this.cmdInsert.UseVisualStyleBackColor = true;
			this.cmdInsert.Click += new global::System.EventHandler(this.cmdInsert_Click);
			this.groupBox2.Location = new global::System.Drawing.Point(5, 323);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(525, 10);
			this.groupBox2.TabIndex = 13;
			this.groupBox2.TabStop = false;
			this.txtPos.Location = new global::System.Drawing.Point(220, 253);
			this.txtPos.Name = "txtPos";
			this.txtPos.Size = new global::System.Drawing.Size(100, 20);
			this.txtPos.TabIndex = 15;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(178, 256);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(28, 13);
			this.label1.TabIndex = 14;
			this.label1.Text = "Pos:";
			this.Country_ID.DataPropertyName = "Country_ID";
			this.Country_ID.HeaderText = "ID";
			this.Country_ID.Name = "Country_ID";
			this.Country_Name.DataPropertyName = "Country_Name";
			this.Country_Name.HeaderText = "Name";
			this.Country_Name.Name = "Country_Name";
			this.Country_Name.Width = 150;
			this.Pos.DataPropertyName = "Pos";
			this.Pos.HeaderText = "Pos";
			this.Pos.Name = "Pos";
			this.Pos.Width = 50;
			this.Desc.DataPropertyName = "Desc";
			this.Desc.HeaderText = "Description";
			this.Desc.Name = "Desc";
			this.Desc.Width = 200;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(535, 376);
			base.Controls.Add(this.txtPos);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.cmdInsert);
			base.Controls.Add(this.cmdUpdate);
			base.Controls.Add(this.cmdDelete);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.txtDesc);
			base.Controls.Add(this.txtName);
			base.Controls.Add(this.lblDesc);
			base.Controls.Add(this.lblName);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.txtID);
			base.Controls.Add(this.lblID);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.grdList);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Country";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "HIS_Country";
			base.Load += new global::System.EventHandler(this.frm_Country_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000029 RID: 41
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400002A RID: 42
		private global::System.Windows.Forms.DataGridView grdList;

		// Token: 0x0400002B RID: 43
		private global::System.Windows.Forms.Button cmdClose;

		// Token: 0x0400002C RID: 44
		private global::System.Windows.Forms.Label lblID;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.TextBox txtID;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.Label lblName;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.Label lblDesc;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.TextBox txtName;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.Button cmdSave;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.Button cmdDelete;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.Button cmdUpdate;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.Button cmdInsert;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.TextBox txtPos;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Country_ID;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Country_Name;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Pos;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Desc;
	}
}
