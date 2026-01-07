namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002F RID: 47
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class SelectGroup : global::System.Windows.Forms.Form
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x000779B0 File Offset: 0x00075DB0
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000779E8 File Offset: 0x00075DE8
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.lstGroup = new global::System.Windows.Forms.CheckedListBox();
			this.SuspendLayout();
			global::System.Windows.Forms.Control cmdCancel = this.cmdCancel;
			global::System.Drawing.Point location = new global::System.Drawing.Point(145, 323);
			cmdCancel.Location = location;
			this.cmdCancel.Name = "cmdCancel";
			global::System.Windows.Forms.Control cmdCancel2 = this.cmdCancel;
			global::System.Drawing.Size size = new global::System.Drawing.Size(80, 27);
			cmdCancel2.Size = size;
			this.cmdCancel.TabIndex = 5;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			global::System.Windows.Forms.Control cmdOK = this.cmdOK;
			location = new global::System.Drawing.Point(59, 323);
			cmdOK.Location = location;
			this.cmdOK.Name = "cmdOK";
			global::System.Windows.Forms.Control cmdOK2 = this.cmdOK;
			size = new global::System.Drawing.Size(80, 27);
			cmdOK2.Size = size;
			this.cmdOK.TabIndex = 4;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.lstGroup.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lstGroup.CheckOnClick = true;
			this.lstGroup.FormattingEnabled = true;
			global::System.Windows.Forms.Control lstGroup = this.lstGroup;
			location = new global::System.Drawing.Point(2, 7);
			lstGroup.Location = location;
			this.lstGroup.Name = "lstGroup";
			global::System.Windows.Forms.Control lstGroup2 = this.lstGroup;
			size = new global::System.Drawing.Size(287, 304);
			lstGroup2.Size = size;
			this.lstGroup.Sorted = true;
			this.lstGroup.TabIndex = 3;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			size = new global::System.Drawing.Size(290, 358);
			this.ClientSize = size;
			this.Controls.Add(this.cmdCancel);
			this.Controls.Add(this.cmdOK);
			this.Controls.Add(this.lstGroup);
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "SelectGroup";
			this.ShowIcon = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Select Group";
			this.ResumeLayout(false);
		}

		// Token: 0x04000492 RID: 1170
		private global::System.ComponentModel.IContainer components;
	}
}
