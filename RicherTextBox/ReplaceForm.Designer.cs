namespace RicherTextBox
{
	// Token: 0x02000004 RID: 4
	public partial class ReplaceForm : global::RicherTextBox.FindForm
	{
		// Token: 0x06000020 RID: 32 RVA: 0x0000299C File Offset: 0x00000B9C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000029D4 File Offset: 0x00000BD4
		private void InitializeComponent()
		{
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtReplace = new global::System.Windows.Forms.TextBox();
			this.btnReplace = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 116);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(72, 13);
			this.label2.TabIndex = 2;
			this.label2.Text = "Replace with:";
			this.txtReplace.Location = new global::System.Drawing.Point(87, 113);
			this.txtReplace.Name = "txtReplace";
			this.txtReplace.Size = new global::System.Drawing.Size(166, 20);
			this.txtReplace.TabIndex = 3;
			this.btnReplace.Location = new global::System.Drawing.Point(178, 139);
			this.btnReplace.Name = "btnReplace";
			this.btnReplace.Size = new global::System.Drawing.Size(75, 23);
			this.btnReplace.TabIndex = 4;
			this.btnReplace.Text = "Replace";
			this.btnReplace.UseVisualStyleBackColor = true;
			this.btnReplace.Click += new global::System.EventHandler(this.btnReplace_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.ClientSize = new global::System.Drawing.Size(274, 179);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.txtReplace);
			base.Controls.Add(this.btnReplace);
			base.Name = "ReplaceForm";
			base.Controls.SetChildIndex(this.btnReplace, 0);
			base.Controls.SetChildIndex(this.txtReplace, 0);
			base.Controls.SetChildIndex(this.label2, 0);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400000C RID: 12
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400000E RID: 14
		private global::System.Windows.Forms.TextBox txtReplace;

		// Token: 0x0400000F RID: 15
		private global::System.Windows.Forms.Button btnReplace;
	}
}
