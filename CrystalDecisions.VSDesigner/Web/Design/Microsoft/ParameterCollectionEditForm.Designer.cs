namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000036 RID: 54
	internal partial class ParameterCollectionEditForm : global::CrystalDecisions.VSDesigner.DesignTimeForm
	{
		// Token: 0x0600024D RID: 589 RVA: 0x000136B0 File Offset: 0x000126B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000136E8 File Offset: 0x000126E8
		private void InitializeComponent()
		{
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.ReportParameterLabel = new global::System.Windows.Forms.Label();
			this.btnRemoveParameter = new global::System.Windows.Forms.Button();
			this.btnAddParameter = new global::System.Windows.Forms.Button();
			this.ParameterListView = new global::System.Windows.Forms.ListView();
			this.cmbParameterSourceID = new global::System.Windows.Forms.ComboBox();
			this.radioButtonSubreport = new global::System.Windows.Forms.RadioButton();
			this.radioButtonMainRpt = new global::System.Windows.Forms.RadioButton();
			this.cmbSubreportName = new global::System.Windows.Forms.ComboBox();
			this.grpbxReport = new global::System.Windows.Forms.GroupBox();
			this.labelDefaultValue = new global::System.Windows.Forms.Label();
			this.txtDefaultValue = new global::System.Windows.Forms.TextBox();
			this.chkBxControlID = new global::System.Windows.Forms.CheckBox();
			this.labelParameterName = new global::System.Windows.Forms.Label();
			this.cmbParameterName = new global::System.Windows.Forms.ComboBox();
			this.grpbxReport.SuspendLayout();
			base.SuspendLayout();
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(512, 426);
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(3, 2, 3, 3);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(80, 23);
			this.btnCancel.TabIndex = 15;
			this.btnCancel.Text = "&Cancel";
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnOK.Location = new global::System.Drawing.Point(424, 426);
			this.btnOK.Margin = new global::System.Windows.Forms.Padding(3, 3, 3, 1);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(80, 23);
			this.btnOK.TabIndex = 14;
			this.btnOK.Text = "&OK";
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.ReportParameterLabel.AutoSize = true;
			this.ReportParameterLabel.Location = new global::System.Drawing.Point(12, 12);
			this.ReportParameterLabel.Name = "ReportParameterLabel";
			this.ReportParameterLabel.Size = new global::System.Drawing.Size(103, 16);
			this.ReportParameterLabel.TabIndex = 1;
			this.ReportParameterLabel.Text = "Report &Parameters:";
			this.btnRemoveParameter.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnRemoveParameter.Location = new global::System.Drawing.Point(252, 386);
			this.btnRemoveParameter.Name = "btnRemoveParameter";
			this.btnRemoveParameter.Size = new global::System.Drawing.Size(99, 23);
			this.btnRemoveParameter.TabIndex = 4;
			this.btnRemoveParameter.Text = "Re&move";
			this.btnRemoveParameter.Click += new global::System.EventHandler(this.btnRemoveParameter_Click);
			this.btnAddParameter.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnAddParameter.Location = new global::System.Drawing.Point(148, 386);
			this.btnAddParameter.Name = "btnAddParameter";
			this.btnAddParameter.Size = new global::System.Drawing.Size(99, 23);
			this.btnAddParameter.TabIndex = 3;
			this.btnAddParameter.Text = "&Add";
			this.btnAddParameter.Click += new global::System.EventHandler(this.btnAddParameter_Click);
			this.ParameterListView.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.ParameterListView.Location = new global::System.Drawing.Point(12, 33);
			this.ParameterListView.Name = "ParameterListView";
			this.ParameterListView.Size = new global::System.Drawing.Size(339, 348);
			this.ParameterListView.TabIndex = 2;
			this.ParameterListView.SelectedIndexChanged += new global::System.EventHandler(this.ParameterListView_SelectedIndexChanged);
			this.cmbParameterSourceID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbParameterSourceID.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbParameterSourceID.Enabled = false;
			this.cmbParameterSourceID.FormattingEnabled = true;
			this.cmbParameterSourceID.Location = new global::System.Drawing.Point(398, 111);
			this.cmbParameterSourceID.Name = "cmbParameterSourceID";
			this.cmbParameterSourceID.Size = new global::System.Drawing.Size(189, 21);
			this.cmbParameterSourceID.TabIndex = 7;
			this.cmbParameterSourceID.SelectedIndexChanged += new global::System.EventHandler(this.cmbParameterSourceID_SelectedIndexChanged);
			this.radioButtonSubreport.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left);
			this.radioButtonSubreport.AutoSize = true;
			this.radioButtonSubreport.Location = new global::System.Drawing.Point(6, 41);
			this.radioButtonSubreport.Margin = new global::System.Windows.Forms.Padding(3, 3, 3, 1);
			this.radioButtonSubreport.Name = "radioButtonSubreport";
			this.radioButtonSubreport.Size = new global::System.Drawing.Size(170, 17);
			this.radioButtonSubreport.TabIndex = 9;
			this.radioButtonSubreport.Text = "&Subreport";
			this.radioButtonSubreport.CheckedChanged += new global::System.EventHandler(this.radioButtonSubreport_CheckedChanged);
			this.radioButtonMainRpt.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left);
			this.radioButtonMainRpt.AutoSize = true;
			this.radioButtonMainRpt.Checked = true;
			this.radioButtonMainRpt.Location = new global::System.Drawing.Point(6, 19);
			this.radioButtonMainRpt.Name = "radioButtonMainRpt";
			this.radioButtonMainRpt.Size = new global::System.Drawing.Size(170, 17);
			this.radioButtonMainRpt.TabIndex = 8;
			this.radioButtonMainRpt.TabStop = true;
			this.radioButtonMainRpt.Text = "&Main report";
			this.radioButtonMainRpt.CheckedChanged += new global::System.EventHandler(this.radioButtonMainRpt_CheckedChanged);
			this.cmbSubreportName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbSubreportName.Enabled = false;
			this.cmbSubreportName.FormattingEnabled = true;
			this.cmbSubreportName.Location = new global::System.Drawing.Point(20, 60);
			this.cmbSubreportName.Margin = new global::System.Windows.Forms.Padding(3, 1, 3, 3);
			this.cmbSubreportName.Name = "cmbSubreportName";
			this.cmbSubreportName.Size = new global::System.Drawing.Size(189, 21);
			this.cmbSubreportName.TabIndex = 10;
			this.cmbSubreportName.TextChanged += new global::System.EventHandler(this.cmbSubreportName_TextChanged);
			this.grpbxReport.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.grpbxReport.Controls.Add(this.cmbSubreportName);
			this.grpbxReport.Controls.Add(this.radioButtonMainRpt);
			this.grpbxReport.Controls.Add(this.radioButtonSubreport);
			this.grpbxReport.Location = new global::System.Drawing.Point(378, 154);
			this.grpbxReport.Name = "grpbxReport";
			this.grpbxReport.Size = new global::System.Drawing.Size(213, 104);
			this.grpbxReport.TabIndex = 11;
			this.grpbxReport.TabStop = false;
			this.grpbxReport.Text = "Report";
			this.labelDefaultValue.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelDefaultValue.AutoSize = true;
			this.labelDefaultValue.Location = new global::System.Drawing.Point(378, 264);
			this.labelDefaultValue.Name = "labelDefaultValue";
			this.labelDefaultValue.Size = new global::System.Drawing.Size(72, 16);
			this.labelDefaultValue.TabIndex = 12;
			this.labelDefaultValue.Text = "&Default Value";
			this.txtDefaultValue.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDefaultValue.Location = new global::System.Drawing.Point(378, 283);
			this.txtDefaultValue.Name = "txtDefaultValue";
			this.txtDefaultValue.Size = new global::System.Drawing.Size(209, 20);
			this.txtDefaultValue.TextChanged += new global::System.EventHandler(this.txtDefaultValue_TextChanged);
			this.txtDefaultValue.TabIndex = 13;
			this.chkBxControlID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkBxControlID.Location = new global::System.Drawing.Point(378, 89);
			this.chkBxControlID.Name = "chkBxControlID";
			this.chkBxControlID.Size = new global::System.Drawing.Size(209, 17);
			this.chkBxControlID.TabIndex = 6;
			this.chkBxControlID.Text = "Specify Control&ID";
			this.chkBxControlID.CheckedChanged += new global::System.EventHandler(this.chkBxControlID_CheckedChanged);
			this.labelParameterName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelParameterName.AutoSize = true;
			this.labelParameterName.Location = new global::System.Drawing.Point(378, 33);
			this.labelParameterName.Name = "labelParameterName";
			this.labelParameterName.Size = new global::System.Drawing.Size(90, 14);
			this.labelParameterName.TabIndex = 35;
			this.labelParameterName.Text = "Parameter &Name";
			this.cmbParameterName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbParameterName.FormattingEnabled = true;
			this.cmbParameterName.Location = new global::System.Drawing.Point(378, 52);
			this.cmbParameterName.Name = "cmbParameterName";
			this.cmbParameterName.Size = new global::System.Drawing.Size(209, 21);
			this.cmbParameterName.TabIndex = 5;
			this.cmbParameterName.TextChanged += new global::System.EventHandler(this.cmbParameterName_TextChanged);
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.ClientSize = new global::System.Drawing.Size(607, 461);
			base.Controls.Add(this.cmbParameterName);
			base.Controls.Add(this.labelParameterName);
			base.Controls.Add(this.chkBxControlID);
			base.Controls.Add(this.txtDefaultValue);
			base.Controls.Add(this.labelDefaultValue);
			base.Controls.Add(this.grpbxReport);
			base.Controls.Add(this.cmbParameterSourceID);
			base.Controls.Add(this.ReportParameterLabel);
			base.Controls.Add(this.btnRemoveParameter);
			base.Controls.Add(this.btnAddParameter);
			base.Controls.Add(this.ParameterListView);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			base.CancelButton = this.btnCancel;
			base.Name = "ParameterCollectionEditForm";
			this.Text = "Parameter Collection Editor";
			base.Load += new global::System.EventHandler(this.ParameterCollectionEditForm_Load);
			this.grpbxReport.ResumeLayout(false);
			this.grpbxReport.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001FF RID: 511
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000200 RID: 512
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x04000201 RID: 513
		private global::System.Windows.Forms.Button btnOK;

		// Token: 0x04000202 RID: 514
		private global::System.Windows.Forms.Label ReportParameterLabel;

		// Token: 0x04000203 RID: 515
		private global::System.Windows.Forms.Button btnRemoveParameter;

		// Token: 0x04000204 RID: 516
		private global::System.Windows.Forms.Button btnAddParameter;

		// Token: 0x04000205 RID: 517
		private global::System.Windows.Forms.ListView ParameterListView;

		// Token: 0x04000206 RID: 518
		private global::System.Windows.Forms.ComboBox cmbParameterSourceID;

		// Token: 0x04000207 RID: 519
		private global::System.Windows.Forms.RadioButton radioButtonSubreport;

		// Token: 0x04000208 RID: 520
		private global::System.Windows.Forms.RadioButton radioButtonMainRpt;

		// Token: 0x04000209 RID: 521
		private global::System.Windows.Forms.ComboBox cmbSubreportName;

		// Token: 0x0400020A RID: 522
		private global::System.Windows.Forms.GroupBox grpbxReport;

		// Token: 0x0400020B RID: 523
		private global::System.Windows.Forms.Label labelDefaultValue;

		// Token: 0x0400020C RID: 524
		private global::System.Windows.Forms.TextBox txtDefaultValue;

		// Token: 0x0400020D RID: 525
		private global::System.Windows.Forms.CheckBox chkBxControlID;

		// Token: 0x0400020E RID: 526
		private global::System.Windows.Forms.Label labelParameterName;

		// Token: 0x0400020F RID: 527
		private global::System.Windows.Forms.ComboBox cmbParameterName;
	}
}
