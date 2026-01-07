namespace CrystalDecisions.VSDesigner.Windows.Forms
{
	// Token: 0x0200002C RID: 44
	internal partial class NewReportNameDialog : global::CrystalDecisions.VSDesigner.DesignTimeForm
	{
		// Token: 0x060001BD RID: 445 RVA: 0x0000D9F8 File Offset: 0x0000C9F8
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000DA34 File Offset: 0x0000CA34
		private void InitializeComponent()
		{
			this.lblDescription = new global::System.Windows.Forms.Label();
			this.txtReportName = new global::System.Windows.Forms.TextBox();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.lblDescription.Location = new global::System.Drawing.Point(16, 16);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new global::System.Drawing.Size(344, 16);
			this.lblDescription.TabIndex = 0;
			this.lblDescription.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_NEW_REPORT_NAME_DIALOG_DESCR");
			this.lblDescription.AutoSize = true;
			this.txtReportName.AcceptsTab = true;
			this.txtReportName.Location = new global::System.Drawing.Point(16, 32);
			this.txtReportName.Name = "txtReportName";
			this.txtReportName.Size = new global::System.Drawing.Size(352, 20);
			this.txtReportName.TabIndex = 1;
			this.txtReportName.Text = "CrystalReport1.rpt";
			this.txtReportName.TextChanged += new global::System.EventHandler(this.txtReportName_TextChanged);
			this.btnOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnOK.Location = new global::System.Drawing.Point(208, 72);
			this.btnOK.Name = "btnOK";
			this.btnOK.TabIndex = 2;
			this.btnOK.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_OKAY");
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.btnOK.AutoSize = true;
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(288, 72);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.TabIndex = 3;
			this.btnCancel.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CANCEL");
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnCancel.AutoSize = true;
			base.AcceptButton = this.btnOK;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(386, 110);
			base.Controls.AddRange(new global::System.Windows.Forms.Control[]
			{
				this.btnCancel,
				this.btnOK,
				this.txtReportName,
				this.lblDescription
			});
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "NewReportNameDialog";
			base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_NEW_REPORT_NAME_DIALOG_TITLE");
			base.ResumeLayout(false);
			base.Closing += new global::System.ComponentModel.CancelEventHandler(this.Form1_Cancel);
			this.m_bCancelHideReportNameDialog = false;
		}

		// Token: 0x04000182 RID: 386
		private global::System.Windows.Forms.Label lblDescription;

		// Token: 0x04000183 RID: 387
		private global::System.Windows.Forms.TextBox txtReportName;

		// Token: 0x04000184 RID: 388
		private global::System.Windows.Forms.Button btnOK;

		// Token: 0x04000185 RID: 389
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x04000187 RID: 391
		private bool m_bCancelHideReportNameDialog = false;

		// Token: 0x04000188 RID: 392
		private global::System.ComponentModel.Container components = null;
	}
}
