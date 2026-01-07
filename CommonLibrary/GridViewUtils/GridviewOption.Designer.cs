namespace GridViewUtils
{
	// Token: 0x02000008 RID: 8
	public partial class GridviewOption : global::System.Windows.Forms.Form
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00008694 File Offset: 0x00006894
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000086CC File Offset: 0x000068CC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::GridViewUtils.GridviewOption));
			this.chkColList = new global::System.Windows.Forms.CheckedListBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.fontDialog1 = new global::System.Windows.Forms.FontDialog();
			this.label1 = new global::System.Windows.Forms.Label();
			this.chkCheckAll = new global::System.Windows.Forms.CheckBox();
			this.chkReverse = new global::System.Windows.Forms.CheckBox();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			base.SuspendLayout();
			this.chkColList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkColList.CheckOnClick = true;
			this.chkColList.FormattingEnabled = true;
			this.chkColList.Location = new global::System.Drawing.Point(1, 58);
			this.chkColList.Name = "chkColList";
			this.chkColList.Size = new global::System.Drawing.Size(397, 274);
			this.chkColList.TabIndex = 0;
			this.groupBox1.Location = new global::System.Drawing.Point(1, 337);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(397, 10);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Enter += new global::System.EventHandler(this.groupBox1_Enter);
			this.cmdOK.Location = new global::System.Drawing.Point(98, 356);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(92, 28);
			this.cmdOK.TabIndex = 2;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.cmdOK.Click += new global::System.EventHandler(this.cmdOK_Click);
			this.cmdCancel.Location = new global::System.Drawing.Point(205, 356);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(92, 28);
			this.cmdCancel.TabIndex = 3;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("label1.Image");
			this.label1.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Location = new global::System.Drawing.Point(-1, 4);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(239, 23);
			this.label1.TabIndex = 4;
			this.label1.Text = "Check vào các cột muốn ẩn và nhấn OK";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Click += new global::System.EventHandler(this.label1_Click);
			this.chkCheckAll.AutoSize = true;
			this.chkCheckAll.Location = new global::System.Drawing.Point(3, 35);
			this.chkCheckAll.Name = "chkCheckAll";
			this.chkCheckAll.Size = new global::System.Drawing.Size(81, 17);
			this.chkCheckAll.TabIndex = 5;
			this.chkCheckAll.Text = "Chọn tất cả";
			this.chkCheckAll.UseVisualStyleBackColor = true;
			this.chkCheckAll.CheckedChanged += new global::System.EventHandler(this.chkCheckAll_CheckedChanged);
			this.chkReverse.AutoSize = true;
			this.chkReverse.Location = new global::System.Drawing.Point(90, 35);
			this.chkReverse.Name = "chkReverse";
			this.chkReverse.Size = new global::System.Drawing.Size(73, 17);
			this.chkReverse.TabIndex = 6;
			this.chkReverse.Text = "Đảo chọn";
			this.chkReverse.UseVisualStyleBackColor = true;
			this.chkReverse.CheckedChanged += new global::System.EventHandler(this.chkReverse_CheckedChanged);
			this.groupBox2.Location = new global::System.Drawing.Point(3, 22);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(397, 10);
			this.groupBox2.TabIndex = 7;
			this.groupBox2.TabStop = false;
			this.groupBox2.Enter += new global::System.EventHandler(this.groupBox2_Enter);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(399, 412);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.chkReverse);
			base.Controls.Add(this.chkCheckAll);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.cmdCancel);
			base.Controls.Add(this.cmdOK);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.chkColList);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "GridviewOption";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "DataGridViewColumns Options";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400006C RID: 108
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400006D RID: 109
		private global::System.Windows.Forms.CheckedListBox chkColList;

		// Token: 0x0400006E RID: 110
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400006F RID: 111
		private global::System.Windows.Forms.Button cmdOK;

		// Token: 0x04000070 RID: 112
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x04000071 RID: 113
		private global::System.Windows.Forms.FontDialog fontDialog1;

		// Token: 0x04000072 RID: 114
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000073 RID: 115
		private global::System.Windows.Forms.CheckBox chkCheckAll;

		// Token: 0x04000074 RID: 116
		private global::System.Windows.Forms.CheckBox chkReverse;

		// Token: 0x04000075 RID: 117
		private global::System.Windows.Forms.GroupBox groupBox2;
	}
}
