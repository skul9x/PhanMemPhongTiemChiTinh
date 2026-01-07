namespace CrystalDecisions.VSDesigner.Windows.Forms
{
	// Token: 0x0200002D RID: 45
	internal partial class BrowseReportSourceDialog : global::CrystalDecisions.VSDesigner.DesignTimeForm
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x0000DFD4 File Offset: 0x0000CFD4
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

		// Token: 0x060001C8 RID: 456 RVA: 0x0000E010 File Offset: 0x0000D010
		private void InitializeComponent()
		{
			this.cmbReportList = new global::System.Windows.Forms.ComboBox();
			this.lblDescription = new global::System.Windows.Forms.Label();
			this.chkBoxReportDocument = new global::System.Windows.Forms.CheckBox();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.chkBoxAddToProject = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this.cmbReportList.Location = new global::System.Drawing.Point(24, 48);
			this.cmbReportList.Name = "cmbReportList";
			this.cmbReportList.Size = new global::System.Drawing.Size(344, 21);
			this.cmbReportList.TabIndex = 1;
			this.cmbReportList.TextChanged += new global::System.EventHandler(this.cmbReportList_TextChanged);
			this.cmbReportList.SelectedIndexChanged += new global::System.EventHandler(this.cmbReportList_SelectedIndexChanged);
			this.cmbReportList.AutoSize = true;
			this.cmbReportList.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.lblDescription.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.lblDescription.Location = new global::System.Drawing.Point(24, 24);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new global::System.Drawing.Size(320, 23);
			this.lblDescription.TabIndex = 0;
			this.lblDescription.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_SPECIFY_CRYSTAL_REPORT");
			this.lblDescription.AutoSize = true;
			this.chkBoxReportDocument.Enabled = false;
			this.chkBoxReportDocument.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.chkBoxReportDocument.Location = new global::System.Drawing.Point(24, 94);
			this.chkBoxReportDocument.Name = "chkBoxReportDocument";
			this.chkBoxReportDocument.Size = new global::System.Drawing.Size(160, 24);
			this.chkBoxReportDocument.TabIndex = 4;
			this.chkBoxReportDocument.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_USE_REPORTDOCUMENT");
			this.chkBoxReportDocument.AutoSize = true;
			this.btnOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnOK.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btnOK.Location = new global::System.Drawing.Point(208, 128);
			this.btnOK.Name = "btnOK";
			this.btnOK.TabIndex = 5;
			this.btnOK.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_OKAY");
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.btnOK.AutoSize = true;
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btnCancel.Location = new global::System.Drawing.Point(288, 128);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.TabIndex = 6;
			this.btnCancel.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CANCEL");
			this.btnCancel.AutoSize = true;
			this.chkBoxAddToProject.Enabled = false;
			this.chkBoxAddToProject.Location = new global::System.Drawing.Point(24, 72);
			this.chkBoxAddToProject.Name = "chkBoxAddToProject";
			this.chkBoxAddToProject.Size = new global::System.Drawing.Size(160, 24);
			this.chkBoxAddToProject.TabIndex = 7;
			this.chkBoxAddToProject.Text = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_ADD_TO_PROJECT");
			this.chkBoxAddToProject.AutoSize = true;
			this.chkBoxAddToProject.CheckedChanged += new global::System.EventHandler(this.chkBoxAddToProject_CheckedChanged);
			base.AcceptButton = this.btnOK;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(386, 166);
			base.Controls.AddRange(new global::System.Windows.Forms.Control[]
			{
				this.chkBoxAddToProject,
				this.btnCancel,
				this.btnOK,
				this.chkBoxReportDocument,
				this.lblDescription,
				this.cmbReportList
			});
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Name = "BrowseReportSourceDialog";
			base.ResumeLayout(false);
			string @string = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CHOOSEREPORT_DIALOG_TITLE");
			if (this.m_designer != null)
			{
				string text = this.m_designer.Viewer.ToString();
				this.Text = string.Format(@string, new object[]
				{
					text.Substring(0, text.IndexOf(" ["))
				});
			}
			else
			{
				this.Text = @string;
			}
		}

		// Token: 0x04000189 RID: 393
		private global::System.Windows.Forms.ComboBox cmbReportList;

		// Token: 0x0400018A RID: 394
		private global::System.Windows.Forms.Label lblDescription;

		// Token: 0x0400018B RID: 395
		private global::System.Windows.Forms.CheckBox chkBoxReportDocument;

		// Token: 0x0400018C RID: 396
		private global::System.Windows.Forms.Button btnOK;

		// Token: 0x0400018D RID: 397
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x0400018E RID: 398
		private global::System.Windows.Forms.CheckBox chkBoxAddToProject;

		// Token: 0x04000191 RID: 401
		private global::CrystalDecisions.VSDesigner.Windows.Forms.ReportViewerDesigner m_designer = null;

		// Token: 0x04000193 RID: 403
		private global::System.ComponentModel.Container components = null;
	}
}
