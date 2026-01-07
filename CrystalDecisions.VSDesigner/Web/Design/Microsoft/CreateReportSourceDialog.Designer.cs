namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x0200002E RID: 46
	internal partial class CreateReportSourceDialog : global::CrystalDecisions.VSDesigner.DesignTimeForm
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x0000EAC4 File Offset: 0x0000DAC4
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

		// Token: 0x060001D8 RID: 472 RVA: 0x0000EB00 File Offset: 0x0000DB00
		private void InitializeComponent()
		{
			this.buttonFinish = new global::System.Windows.Forms.Button();
			this.textBoxReportDataSourceName = new global::System.Windows.Forms.TextBox();
			this.comboBoxReportFileName = new global::System.Windows.Forms.ComboBox();
			this.labelReportFileName = new global::System.Windows.Forms.Label();
			this.labelReportDataSourceName = new global::System.Windows.Forms.Label();
			this.buttonCancel = new global::System.Windows.Forms.Button();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.labelDialogDescription = new global::System.Windows.Forms.Label();
			this.labelHeader = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.buttonFinish.AutoSize = true;
			this.buttonFinish.Location = new global::System.Drawing.Point(255, 252);
			this.buttonFinish.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.buttonFinish.Name = "buttonFinish";
			this.buttonFinish.Size = new global::System.Drawing.Size(103, 23);
			this.buttonFinish.TabIndex = 6;
			this.buttonFinish.Text = global::CrystalDecisions.Web.Design.Microsoft.CreateReportSourceDialog.FINISH_BUTTON;
			this.buttonFinish.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.buttonFinish.Click += new global::System.EventHandler(this.buttonFinish_Click);
			this.textBoxReportDataSourceName.Location = new global::System.Drawing.Point(29, 126);
			this.textBoxReportDataSourceName.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.textBoxReportDataSourceName.Name = "textBoxReportDataSourceName";
			this.textBoxReportDataSourceName.Size = new global::System.Drawing.Size(434, 20);
			this.textBoxReportDataSourceName.TabIndex = 3;
			this.textBoxReportDataSourceName.Text = this.CreateNewReportDataSourceID();
			this.comboBoxReportFileName.FormattingEnabled = true;
			this.comboBoxReportFileName.Location = new global::System.Drawing.Point(29, 194);
			this.comboBoxReportFileName.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.comboBoxReportFileName.Name = "comboBoxReportFileName";
			this.comboBoxReportFileName.Size = new global::System.Drawing.Size(434, 21);
			this.comboBoxReportFileName.TabIndex = 4;
			this.comboBoxReportFileName.SelectedIndexChanged += new global::System.EventHandler(this.comboBoxReportFileName_SelectedIndexChanged);
			this.labelReportFileName.Location = new global::System.Drawing.Point(29, 177);
			this.labelReportFileName.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelReportFileName.Name = "labelReportFileName";
			this.labelReportFileName.Size = new global::System.Drawing.Size(156, 13);
			this.labelReportFileName.TabIndex = 13;
			this.labelReportFileName.Text = global::CrystalDecisions.Web.Design.Microsoft.CreateReportSourceDialog.LABEL_REPORT_FILE_NAME;
			this.labelReportFileName.AutoSize = true;
			this.labelReportDataSourceName.Location = new global::System.Drawing.Point(26, 109);
			this.labelReportDataSourceName.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelReportDataSourceName.Name = "labelReportDataSourceName";
			this.labelReportDataSourceName.Size = new global::System.Drawing.Size(202, 13);
			this.labelReportDataSourceName.TabIndex = 9;
			this.labelReportDataSourceName.Text = global::CrystalDecisions.Web.Design.Microsoft.CreateReportSourceDialog.LABEL_REPORT_DATASOURCENAME;
			this.labelReportDataSourceName.AutoSize = true;
			this.buttonCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.buttonCancel.Location = new global::System.Drawing.Point(366, 252);
			this.buttonCancel.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.Size = new global::System.Drawing.Size(97, 23);
			this.buttonCancel.TabIndex = 7;
			this.buttonCancel.Text = global::CrystalDecisions.Web.Design.Microsoft.CreateReportSourceDialog.CANCEL_BUTTON;
			this.buttonCancel.AutoSize = true;
			this.panel1.BackColor = global::System.Drawing.SystemColors.Window;
			this.panel1.Controls.Add(this.labelDialogDescription);
			this.panel1.Controls.Add(this.labelHeader);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(500, 76);
			this.panel1.TabIndex = 12;
			this.labelDialogDescription.Location = new global::System.Drawing.Point(29, 45);
			this.labelDialogDescription.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelDialogDescription.Name = "labelDialogDescription";
			this.labelDialogDescription.Size = new global::System.Drawing.Size(165, 13);
			this.labelDialogDescription.TabIndex = 1;
			this.labelDialogDescription.Text = global::CrystalDecisions.Web.Design.Microsoft.CreateReportSourceDialog.LABEL_DIALOG_DESCRIPTION;
			this.labelDialogDescription.AutoSize = true;
			this.labelHeader.Font = new global::System.Drawing.Font(global::System.Drawing.FontFamily.GenericSansSerif, 10f, global::System.Drawing.FontStyle.Bold);
			this.labelHeader.Location = new global::System.Drawing.Point(14, 17);
			this.labelHeader.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelHeader.Name = "labelHeader";
			this.labelHeader.Size = new global::System.Drawing.Size(117, 16);
			this.labelHeader.TabIndex = 0;
			this.labelHeader.Text = global::CrystalDecisions.Web.Design.Microsoft.CreateReportSourceDialog.LABEL_HEADER;
			this.labelHeader.AutoSize = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(500, 300);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.buttonCancel);
			base.Controls.Add(this.buttonFinish);
			base.Controls.Add(this.comboBoxReportFileName);
			base.Controls.Add(this.labelReportFileName);
			base.Controls.Add(this.labelReportDataSourceName);
			base.Controls.Add(this.textBoxReportDataSourceName);
			this.DoubleBuffered = true;
			base.Margin = new global::System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "CreateReportSource";
			base.ShowInTaskbar = false;
			base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.CancelButton = this.buttonCancel;
			base.AcceptButton = this.buttonFinish;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.AutoSize = true;
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.Closing += new global::System.ComponentModel.CancelEventHandler(this.ClosingDialog);
		}

		// Token: 0x04000194 RID: 404
		private global::System.Windows.Forms.TextBox textBoxReportDataSourceName;

		// Token: 0x04000195 RID: 405
		private global::System.Windows.Forms.Button buttonFinish;

		// Token: 0x04000196 RID: 406
		private global::System.Windows.Forms.Button buttonCancel;

		// Token: 0x04000197 RID: 407
		private global::System.Windows.Forms.Label labelReportDataSourceName;

		// Token: 0x04000198 RID: 408
		private global::System.Windows.Forms.ComboBox comboBoxReportFileName;

		// Token: 0x04000199 RID: 409
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400019A RID: 410
		private global::System.Windows.Forms.Label labelHeader;

		// Token: 0x0400019B RID: 411
		private global::System.Windows.Forms.Label labelDialogDescription;

		// Token: 0x0400019C RID: 412
		private global::System.Windows.Forms.Label labelReportFileName;

		// Token: 0x040001A1 RID: 417
		private static string LABEL_DIALOG_DESCRIPTION = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CREATE_REPORT_SOURCE_LABEL_DIALOG_DESCRIPTION");

		// Token: 0x040001A2 RID: 418
		private static string LABEL_HEADER = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CREATE_REPORT_SOURCE_LABEL_HEADER");

		// Token: 0x040001A3 RID: 419
		private static string LABEL_REPORT_DATASOURCENAME = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CREATE_REPORT_SOURCE_LABEL_REPORT_DATASOURCENAME");

		// Token: 0x040001A4 RID: 420
		private static string LABEL_REPORT_FILE_NAME = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("IDS_CREATE_REPORT_SOURCE_LABEL_REPORT_FILE_NAME");

		// Token: 0x040001A5 RID: 421
		private static string FINISH_BUTTON = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("ID_BUTTON_OK");

		// Token: 0x040001A6 RID: 422
		private static string CANCEL_BUTTON = global::CrystalDecisions.VSDesigner.VSShellSys.GetString("ID_BUTTON_CANCEL");

		// Token: 0x040001A9 RID: 425
		private global::System.ComponentModel.Container components = null;
	}
}
