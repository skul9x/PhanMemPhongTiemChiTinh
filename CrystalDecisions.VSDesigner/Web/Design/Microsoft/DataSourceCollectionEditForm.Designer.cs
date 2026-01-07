namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000034 RID: 52
	internal partial class DataSourceCollectionEditForm : global::CrystalDecisions.VSDesigner.DesignTimeForm
	{
		// Token: 0x0600022C RID: 556 RVA: 0x000116F4 File Offset: 0x000106F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0001172C File Offset: 0x0001072C
		private void InitializeComponent()
		{
			this.ReportDataSourceLabel = new global::System.Windows.Forms.Label();
			this.btnRemoveDataSource = new global::System.Windows.Forms.Button();
			this.btnAddDataSource = new global::System.Windows.Forms.Button();
			this.cmbTableName = new global::System.Windows.Forms.ComboBox();
			this.cmbSubreportName = new global::System.Windows.Forms.ComboBox();
			this.cmbDataSourceID = new global::System.Windows.Forms.ComboBox();
			this.DataSourceIDLabel = new global::System.Windows.Forms.Label();
			this.DataSourceListView = new global::System.Windows.Forms.ListView();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.radioButtonMainRpt = new global::System.Windows.Forms.RadioButton();
			this.radioButtonSubreport = new global::System.Windows.Forms.RadioButton();
			this.checkBoxTableName = new global::System.Windows.Forms.CheckBox();
			this.grpbxReport = new global::System.Windows.Forms.GroupBox();
			this.grpbxReport.SuspendLayout();
			base.SuspendLayout();
			this.ReportDataSourceLabel.AutoSize = true;
			this.ReportDataSourceLabel.Location = new global::System.Drawing.Point(13, 13);
			this.ReportDataSourceLabel.Name = "ReportDataSourceLabel";
			this.ReportDataSourceLabel.Size = new global::System.Drawing.Size(103, 14);
			this.ReportDataSourceLabel.TabIndex = 1;
			this.ReportDataSourceLabel.Text = "&Report data source:";
			this.btnRemoveDataSource.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnRemoveDataSource.Location = new global::System.Drawing.Point(230, 350);
			this.btnRemoveDataSource.Name = "btnRemoveDataSource";
			this.btnRemoveDataSource.Size = new global::System.Drawing.Size(99, 23);
			this.btnRemoveDataSource.TabIndex = 4;
			this.btnRemoveDataSource.Text = "Remo&ve";
			this.btnRemoveDataSource.Click += new global::System.EventHandler(this.btnRemoveDataSource_Click);
			this.btnAddDataSource.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnAddDataSource.Location = new global::System.Drawing.Point(124, 350);
			this.btnAddDataSource.Name = "btnAddDataSource";
			this.btnAddDataSource.Size = new global::System.Drawing.Size(99, 23);
			this.btnAddDataSource.TabIndex = 3;
			this.btnAddDataSource.Text = "&Add";
			this.btnAddDataSource.Click += new global::System.EventHandler(this.btnAddDataSource_Click);
			this.cmbTableName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbTableName.Enabled = false;
			this.cmbTableName.FormattingEnabled = true;
			this.cmbTableName.Location = new global::System.Drawing.Point(372, 228);
			this.cmbTableName.Name = "cmbTableName";
			this.cmbTableName.Size = new global::System.Drawing.Size(189, 21);
			this.cmbTableName.TabIndex = 12;
			this.cmbTableName.TextChanged += new global::System.EventHandler(this.cmbTableName_TextChanged);
			this.cmbSubreportName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbSubreportName.Enabled = false;
			this.cmbSubreportName.FormattingEnabled = true;
			this.cmbSubreportName.Location = new global::System.Drawing.Point(20, 60);
			this.cmbSubreportName.Margin = new global::System.Windows.Forms.Padding(3, 1, 3, 3);
			this.cmbSubreportName.Name = "cmbSubreportName";
			this.cmbSubreportName.Size = new global::System.Drawing.Size(189, 21);
			this.cmbSubreportName.TabIndex = 10;
			this.cmbSubreportName.TextChanged += new global::System.EventHandler(this.cmbSubreportName_TextChanged);
			this.cmbDataSourceID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbDataSourceID.Enabled = false;
			this.cmbDataSourceID.FormattingEnabled = true;
			this.cmbDataSourceID.Location = new global::System.Drawing.Point(352, 55);
			this.cmbDataSourceID.Name = "cmbDataSourceID";
			this.cmbDataSourceID.Size = new global::System.Drawing.Size(209, 21);
			this.cmbDataSourceID.TabIndex = 6;
			this.cmbDataSourceID.TextChanged += new global::System.EventHandler(this.cmbDataSourceID_TextChanged);
			this.DataSourceIDLabel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.DataSourceIDLabel.AutoSize = true;
			this.DataSourceIDLabel.Location = new global::System.Drawing.Point(352, 35);
			this.DataSourceIDLabel.Name = "DataSourceIDLabel";
			this.DataSourceIDLabel.Size = new global::System.Drawing.Size(112, 14);
			this.DataSourceIDLabel.TabIndex = 5;
			this.DataSourceIDLabel.Text = "C&hoose Data Source:";
			this.DataSourceListView.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.DataSourceListView.Location = new global::System.Drawing.Point(13, 34);
			this.DataSourceListView.Name = "DataSourceListView";
			this.DataSourceListView.Size = new global::System.Drawing.Size(316, 311);
			this.DataSourceListView.TabIndex = 2;
			this.DataSourceListView.SelectedIndexChanged += new global::System.EventHandler(this.DataSourceListView_SelectedIndexChanged);
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(488, 393);
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(3, 2, 3, 3);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.TabIndex = 1;
			this.btnCancel.Text = "&Cancel";
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnOK.Location = new global::System.Drawing.Point(406, 393);
			this.btnOK.Margin = new global::System.Windows.Forms.Padding(3, 3, 3, 1);
			this.btnOK.Name = "btnOK";
			this.btnOK.TabIndex = 0;
			this.btnOK.Text = "&OK";
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.radioButtonMainRpt.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left);
			this.radioButtonMainRpt.AutoSize = true;
			this.radioButtonMainRpt.Checked = true;
			this.radioButtonMainRpt.Location = new global::System.Drawing.Point(6, 19);
			this.radioButtonMainRpt.Name = "radioButtonMainRpt";
			this.radioButtonMainRpt.Size = new global::System.Drawing.Size(74, 17);
			this.radioButtonMainRpt.TabIndex = 8;
			this.radioButtonMainRpt.TabStop = true;
			this.radioButtonMainRpt.Text = "&Main report";
			this.radioButtonMainRpt.CheckedChanged += new global::System.EventHandler(this.radioButtonMainRpt_CheckedChanged);
			this.radioButtonSubreport.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left);
			this.radioButtonSubreport.AutoSize = true;
			this.radioButtonSubreport.Location = new global::System.Drawing.Point(6, 41);
			this.radioButtonSubreport.Margin = new global::System.Windows.Forms.Padding(3, 3, 3, 1);
			this.radioButtonSubreport.Name = "radioButtonSubreport";
			this.radioButtonSubreport.Size = new global::System.Drawing.Size(67, 17);
			this.radioButtonSubreport.TabIndex = 9;
			this.radioButtonSubreport.Text = "&Subreport";
			this.radioButtonSubreport.CheckedChanged += new global::System.EventHandler(this.radioButtonSubreport_CheckedChanged);
			this.checkBoxTableName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.checkBoxTableName.Location = new global::System.Drawing.Point(352, 206);
			this.checkBoxTableName.Name = "checkBoxTableName";
			this.checkBoxTableName.Size = new global::System.Drawing.Size(209, 17);
			this.checkBoxTableName.TabIndex = 11;
			this.checkBoxTableName.Text = "Specify &Table Name";
			this.checkBoxTableName.CheckStateChanged += new global::System.EventHandler(this.checkBoxTableName_CheckStateChanged);
			this.grpbxReport.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.grpbxReport.Controls.Add(this.cmbSubreportName);
			this.grpbxReport.Controls.Add(this.radioButtonMainRpt);
			this.grpbxReport.Controls.Add(this.radioButtonSubreport);
			this.grpbxReport.Location = new global::System.Drawing.Point(350, 98);
			this.grpbxReport.Name = "grpbxReport";
			this.grpbxReport.Size = new global::System.Drawing.Size(213, 88);
			this.grpbxReport.TabIndex = 7;
			this.grpbxReport.TabStop = false;
			this.grpbxReport.Text = "Report";
			base.CancelButton = this.btnCancel;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.ClientSize = new global::System.Drawing.Size(578, 426);
			base.Controls.Add(this.grpbxReport);
			base.Controls.Add(this.checkBoxTableName);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			base.Controls.Add(this.ReportDataSourceLabel);
			base.Controls.Add(this.btnRemoveDataSource);
			base.Controls.Add(this.btnAddDataSource);
			base.Controls.Add(this.cmbTableName);
			base.Controls.Add(this.cmbDataSourceID);
			base.Controls.Add(this.DataSourceIDLabel);
			base.Controls.Add(this.DataSourceListView);
			base.Name = "DataSourceCollectionEditForm";
			this.Text = "Data Source Collection Editor";
			base.Load += new global::System.EventHandler(this.DataSourceCollectionEditForm_Load);
			this.grpbxReport.ResumeLayout(false);
			this.grpbxReport.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001E7 RID: 487
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001E8 RID: 488
		private global::System.Windows.Forms.Label ReportDataSourceLabel;

		// Token: 0x040001E9 RID: 489
		private global::System.Windows.Forms.Button btnRemoveDataSource;

		// Token: 0x040001EA RID: 490
		private global::System.Windows.Forms.Button btnAddDataSource;

		// Token: 0x040001EB RID: 491
		private global::System.Windows.Forms.ComboBox cmbTableName;

		// Token: 0x040001EC RID: 492
		private global::System.Windows.Forms.ComboBox cmbSubreportName;

		// Token: 0x040001ED RID: 493
		private global::System.Windows.Forms.ComboBox cmbDataSourceID;

		// Token: 0x040001EE RID: 494
		private global::System.Windows.Forms.Label DataSourceIDLabel;

		// Token: 0x040001EF RID: 495
		private global::System.Windows.Forms.ListView DataSourceListView;

		// Token: 0x040001F0 RID: 496
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x040001F1 RID: 497
		private global::System.Windows.Forms.Button btnOK;

		// Token: 0x040001F2 RID: 498
		private global::System.Windows.Forms.RadioButton radioButtonMainRpt;

		// Token: 0x040001F3 RID: 499
		private global::System.Windows.Forms.RadioButton radioButtonSubreport;

		// Token: 0x040001F4 RID: 500
		private global::System.Windows.Forms.CheckBox checkBoxTableName;

		// Token: 0x040001F5 RID: 501
		private global::System.Windows.Forms.GroupBox grpbxReport;
	}
}
