namespace App.Properties
{
	// Token: 0x0200003C RID: 60
	public partial class frm_COMProperties : global::System.Windows.Forms.Form
	{
		// Token: 0x06000168 RID: 360 RVA: 0x0000B4C0 File Offset: 0x000096C0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000B4F8 File Offset: 0x000096F8
		private void InitializeComponent()
		{
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.cmdOpenCom = new global::System.Windows.Forms.Button();
			this.cmdCloseCom = new global::System.Windows.Forms.Button();
			this.lblErrMsg = new global::System.Windows.Forms.Label();
			this.grdProperties = new global::System.Windows.Forms.PropertyGrid();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.cmdCloseCom);
			this.panel1.Controls.Add(this.cmdOpenCom);
			this.panel1.Controls.Add(this.cmdCancel);
			this.panel1.Controls.Add(this.cmdOK);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 379);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(418, 44);
			this.panel1.TabIndex = 3;
			this.cmdCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.Location = new global::System.Drawing.Point(314, 9);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(92, 28);
			this.cmdCancel.TabIndex = 1;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			this.cmdOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdOK.Location = new global::System.Drawing.Point(216, 9);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(92, 28);
			this.cmdOK.TabIndex = 0;
			this.cmdOK.Text = "Save";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.cmdOK.Click += new global::System.EventHandler(this.cmdOK_Click);
			this.cmdOpenCom.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdOpenCom.Location = new global::System.Drawing.Point(12, 9);
			this.cmdOpenCom.Name = "cmdOpenCom";
			this.cmdOpenCom.Size = new global::System.Drawing.Size(92, 28);
			this.cmdOpenCom.TabIndex = 2;
			this.cmdOpenCom.Text = "Open";
			this.cmdOpenCom.UseVisualStyleBackColor = true;
			this.cmdOpenCom.Click += new global::System.EventHandler(this.cmdOpenCom_Click);
			this.cmdCloseCom.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCloseCom.Location = new global::System.Drawing.Point(110, 9);
			this.cmdCloseCom.Name = "cmdCloseCom";
			this.cmdCloseCom.Size = new global::System.Drawing.Size(92, 28);
			this.cmdCloseCom.TabIndex = 3;
			this.cmdCloseCom.Text = "Close";
			this.cmdCloseCom.UseVisualStyleBackColor = true;
			this.cmdCloseCom.Click += new global::System.EventHandler(this.cmdCloseCom_Click);
			this.lblErrMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblErrMsg.Location = new global::System.Drawing.Point(0, 343);
			this.lblErrMsg.Name = "lblErrMsg";
			this.lblErrMsg.Size = new global::System.Drawing.Size(418, 36);
			this.lblErrMsg.TabIndex = 4;
			this.lblErrMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.grdProperties.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdProperties.Location = new global::System.Drawing.Point(0, 0);
			this.grdProperties.Name = "grdProperties";
			this.grdProperties.Size = new global::System.Drawing.Size(418, 343);
			this.grdProperties.TabIndex = 5;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(418, 423);
			base.Controls.Add(this.grdProperties);
			base.Controls.Add(this.lblErrMsg);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_COMProperties";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000175 RID: 373
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000176 RID: 374
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000177 RID: 375
		public global::System.Windows.Forms.Button cmdOpenCom;

		// Token: 0x04000178 RID: 376
		public global::System.Windows.Forms.Button cmdCloseCom;

		// Token: 0x04000179 RID: 377
		public global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x0400017A RID: 378
		public global::System.Windows.Forms.Button cmdOK;

		// Token: 0x0400017B RID: 379
		private global::System.Windows.Forms.PropertyGrid grdProperties;

		// Token: 0x0400017C RID: 380
		public global::System.Windows.Forms.Label lblErrMsg;
	}
}
