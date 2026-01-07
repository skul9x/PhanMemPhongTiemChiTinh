namespace RicherTextBox
{
	// Token: 0x02000002 RID: 2
	public partial class FindForm : global::System.Windows.Forms.Form
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000021EC File Offset: 0x000003EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002224 File Offset: 0x00000424
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtSearchText = new global::System.Windows.Forms.TextBox();
			this.btnFindNext = new global::System.Windows.Forms.Button();
			this.btnDone = new global::System.Windows.Forms.Button();
			this.chkMatchCase = new global::System.Windows.Forms.CheckBox();
			this.chkWholeWord = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 16);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(68, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "Search Text:";
			this.txtSearchText.Location = new global::System.Drawing.Point(87, 13);
			this.txtSearchText.Name = "txtSearchText";
			this.txtSearchText.Size = new global::System.Drawing.Size(166, 20);
			this.txtSearchText.TabIndex = 1;
			this.btnFindNext.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnFindNext.Location = new global::System.Drawing.Point(178, 39);
			this.btnFindNext.Name = "btnFindNext";
			this.btnFindNext.Size = new global::System.Drawing.Size(75, 23);
			this.btnFindNext.TabIndex = 4;
			this.btnFindNext.Text = "&Find Next";
			this.btnFindNext.UseVisualStyleBackColor = true;
			this.btnFindNext.Click += new global::System.EventHandler(this.btnFindNext_Click);
			this.btnDone.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnDone.Location = new global::System.Drawing.Point(178, 68);
			this.btnDone.Name = "btnDone";
			this.btnDone.Size = new global::System.Drawing.Size(75, 23);
			this.btnDone.TabIndex = 5;
			this.btnDone.Text = "Close";
			this.btnDone.UseVisualStyleBackColor = true;
			this.btnDone.Click += new global::System.EventHandler(this.btnDone_Click);
			this.chkMatchCase.AutoSize = true;
			this.chkMatchCase.Location = new global::System.Drawing.Point(15, 43);
			this.chkMatchCase.Name = "chkMatchCase";
			this.chkMatchCase.Size = new global::System.Drawing.Size(82, 17);
			this.chkMatchCase.TabIndex = 2;
			this.chkMatchCase.Text = "Match case";
			this.chkMatchCase.UseVisualStyleBackColor = true;
			this.chkWholeWord.AutoSize = true;
			this.chkWholeWord.Location = new global::System.Drawing.Point(15, 66);
			this.chkWholeWord.Name = "chkWholeWord";
			this.chkWholeWord.Size = new global::System.Drawing.Size(86, 17);
			this.chkWholeWord.TabIndex = 3;
			this.chkWholeWord.Text = "Whole Word";
			this.chkWholeWord.UseVisualStyleBackColor = true;
			base.AcceptButton = this.btnFindNext;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnDone;
			base.ClientSize = new global::System.Drawing.Size(274, 114);
			base.Controls.Add(this.chkWholeWord);
			base.Controls.Add(this.chkMatchCase);
			base.Controls.Add(this.btnDone);
			base.Controls.Add(this.btnFindNext);
			base.Controls.Add(this.txtSearchText);
			base.Controls.Add(this.label1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FindForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "Find";
			base.Load += new global::System.EventHandler(this.FindForm_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000003 RID: 3
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.TextBox txtSearchText;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.Button btnFindNext;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.Button btnDone;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.CheckBox chkMatchCase;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.CheckBox chkWholeWord;
	}
}
