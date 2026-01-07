namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000026 RID: 38
	internal partial class ConfigureReportSourceDialog : global::CrystalDecisions.VSDesigner.DesignTimeForm
	{
		// Token: 0x06000178 RID: 376 RVA: 0x0000B764 File Offset: 0x0000A764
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

		// Token: 0x06000179 RID: 377 RVA: 0x0000B7A0 File Offset: 0x0000A7A0
		private void InitializeComponent()
		{
			this.m_OKButton = new global::System.Windows.Forms.Button();
			this.m_CancelButton = new global::System.Windows.Forms.Button();
			this.m_ReportFileList = new global::System.Windows.Forms.ComboBox();
			this.m_description = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.m_OKButton.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.m_OKButton.Location = new global::System.Drawing.Point(224, 108);
			this.m_OKButton.Name = "m_OKButton";
			this.m_OKButton.TabIndex = 1;
			this.m_OKButton.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_OKAY");
			this.m_OKButton.Click += new global::System.EventHandler(this.m_OKButton_Click);
			this.m_CancelButton.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.m_CancelButton.Location = new global::System.Drawing.Point(304, 108);
			this.m_CancelButton.Name = "m_CancelButton";
			this.m_CancelButton.TabIndex = 2;
			this.m_CancelButton.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CANCEL");
			this.m_CancelButton.Click += new global::System.EventHandler(this.m_CancelButton_Click);
			this.m_ReportFileList.Location = new global::System.Drawing.Point(16, 72);
			this.m_ReportFileList.Name = "m_ReportFileList";
			this.m_ReportFileList.Size = new global::System.Drawing.Size(368, 21);
			this.m_ReportFileList.TabIndex = 0;
			this.m_ReportFileList.SelectedValueChanged += new global::System.EventHandler(this.m_ReportFileList_SelectedValueChanged);
			this.m_ReportFileList.TextChanged += new global::System.EventHandler(this.m_ReportFileList_TextChanged);
			this.m_description.Location = new global::System.Drawing.Point(16, 24);
			this.m_description.Name = "m_description";
			this.m_description.Size = new global::System.Drawing.Size(368, 36);
			this.m_description.TabIndex = 3;
			this.m_description.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CONFIGURE_REPORTSOURCE_DESCR");
			base.AcceptButton = this.m_OKButton;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.CancelButton = this.m_CancelButton;
			base.ClientSize = new global::System.Drawing.Size(402, 144);
			base.Controls.AddRange(new global::System.Windows.Forms.Control[]
			{
				this.m_description,
				this.m_ReportFileList,
				this.m_CancelButton,
				this.m_OKButton
			});
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Name = "ConfigureReportSourceDialog";
			base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			base.TopMost = false;
			string @string = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CONFIGURE_REPORTSOURCE_DIALOG_TITLE");
			this.Text = string.Format(@string, this.m_designer.ReportSource.ID);
			base.ResumeLayout(false);
			base.Closing += new global::System.ComponentModel.CancelEventHandler(this.ClosingDialog);
		}

		// Token: 0x0400016C RID: 364
		private global::System.Windows.Forms.Label m_description;

		// Token: 0x0400016D RID: 365
		private global::System.Windows.Forms.Button m_OKButton;

		// Token: 0x0400016E RID: 366
		private global::System.Windows.Forms.Button m_CancelButton;

		// Token: 0x0400016F RID: 367
		private global::System.Windows.Forms.ComboBox m_ReportFileList;

		// Token: 0x04000174 RID: 372
		private global::CrystalDecisions.Web.Design.Microsoft.ReportSourceDesigner m_designer = null;

		// Token: 0x04000177 RID: 375
		private global::System.ComponentModel.Container components = null;
	}
}
