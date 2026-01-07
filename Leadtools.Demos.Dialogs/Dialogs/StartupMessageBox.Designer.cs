namespace Leadtools.Demos.Dialogs
{
	// Token: 0x02000006 RID: 6
	public partial class StartupMessageBox : global::System.Windows.Forms.Form
	{
		// Token: 0x06000013 RID: 19 RVA: 0x0000253D File Offset: 0x0000153D
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000255C File Offset: 0x0000155C
		private void InitializeComponent()
		{
			this.messageTextBox = new global::System.Windows.Forms.TextBox();
			this._dontShowAgain = new global::System.Windows.Forms.CheckBox();
			this._buttonClose = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.messageTextBox.BackColor = global::System.Drawing.SystemColors.Control;
			this.messageTextBox.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.messageTextBox.Location = new global::System.Drawing.Point(12, 12);
			this.messageTextBox.Multiline = true;
			this.messageTextBox.Name = "messageTextBox";
			this.messageTextBox.ReadOnly = true;
			this.messageTextBox.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.messageTextBox.Size = new global::System.Drawing.Size(437, 248);
			this.messageTextBox.TabIndex = 2;
			this._dontShowAgain.AutoSize = true;
			this._dontShowAgain.Location = new global::System.Drawing.Point(12, 266);
			this._dontShowAgain.Name = "_dontShowAgain";
			this._dontShowAgain.Size = new global::System.Drawing.Size(176, 17);
			this._dontShowAgain.TabIndex = 1;
			this._dontShowAgain.Text = "Don't Show this Message Again";
			this._dontShowAgain.UseVisualStyleBackColor = true;
			this._dontShowAgain.CheckedChanged += new global::System.EventHandler(this._dontShowAgain_CheckedChanged);
			this._buttonClose.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this._buttonClose.Location = new global::System.Drawing.Point(374, 266);
			this._buttonClose.Name = "_buttonClose";
			this._buttonClose.Size = new global::System.Drawing.Size(75, 23);
			this._buttonClose.TabIndex = 0;
			this._buttonClose.Text = "Close";
			this._buttonClose.UseVisualStyleBackColor = true;
			this._buttonClose.Click += new global::System.EventHandler(this._buttonClose_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(461, 301);
			base.Controls.Add(this._buttonClose);
			base.Controls.Add(this._dontShowAgain);
			base.Controls.Add(this.messageTextBox);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "StartupMessageBox";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000013 RID: 19
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000014 RID: 20
		private global::System.Windows.Forms.TextBox messageTextBox;

		// Token: 0x04000015 RID: 21
		private global::System.Windows.Forms.CheckBox _dontShowAgain;

		// Token: 0x04000016 RID: 22
		private global::System.Windows.Forms.Button _buttonClose;
	}
}
