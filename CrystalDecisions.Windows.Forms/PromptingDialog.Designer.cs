namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000037 RID: 55
	public partial class PromptingDialog : global::CrystalDecisions.Windows.Forms.CommonForm
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x00012A36 File Offset: 0x00011A36
		protected override void Dispose(bool disposeManaged)
		{
			this.components.Dispose();
			base.Dispose(disposeManaged);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00012B94 File Offset: 0x00011B94
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnRemove = new global::System.Windows.Forms.Button();
			this.lblSubtitle = new global::System.Windows.Forms.Label();
			this.chkRngStartNoLowerLimit = new global::System.Windows.Forms.CheckBox();
			this.colHdrRngEnd = new global::System.Windows.Forms.ColumnHeader();
			this.lblPromptVarName = new global::System.Windows.Forms.Label();
			this.chkRngEndNoUpperLimit = new global::System.Windows.Forms.CheckBox();
			this.chkSetNullValue = new global::System.Windows.Forms.CheckBox();
			this.chkRngEndInclude = new global::System.Windows.Forms.CheckBox();
			this.lblRanges = new global::System.Windows.Forms.Label();
			this.chkRngStartInclude = new global::System.Windows.Forms.CheckBox();
			this.cboRngEnd = new global::System.Windows.Forms.ComboBox();
			this.colHdrRngStart = new global::System.Windows.Forms.ColumnHeader();
			this.btnBack = new global::System.Windows.Forms.Button();
			this.lblPromptTextExtra = new global::System.Windows.Forms.Label();
			this.lblAnd = new global::System.Windows.Forms.Label();
			this.lblDefaultValues = new global::System.Windows.Forms.Label();
			this.btnNextorFinish = new global::System.Windows.Forms.Button();
			this.cboDefaultValues = new global::System.Windows.Forms.ComboBox();
			this.txtPassword = new global::System.Windows.Forms.TextBox();
			this.lblPromptText = new global::System.Windows.Forms.Label();
			this.cboRngStart = new global::System.Windows.Forms.ComboBox();
			this.grpDivider1 = new global::System.Windows.Forms.GroupBox();
			this.btnRngSelect = new global::System.Windows.Forms.Button();
			this.lblValues = new global::System.Windows.Forms.Label();
			this.btnDefaultValues = new global::System.Windows.Forms.Button();
			this.lstValues = new global::System.Windows.Forms.ListView();
			this.grpDivider2 = new global::System.Windows.Forms.GroupBox();
			this.dtpDiscreteDate = new global::System.Windows.Forms.DateTimePicker();
			this.dtpDiscreteTime = new global::System.Windows.Forms.DateTimePicker();
			this.dtpRngStartDate = new global::System.Windows.Forms.DateTimePicker();
			this.dtpRngStartTime = new global::System.Windows.Forms.DateTimePicker();
			this.dtpRngEndDate = new global::System.Windows.Forms.DateTimePicker();
			this.dtpRngEndTime = new global::System.Windows.Forms.DateTimePicker();
			this.chkPickFromDefaults = new global::System.Windows.Forms.CheckBox();
			this.btnCancel.Location = new global::System.Drawing.Point(421, 488);
			this.btnCancel.Size = new global::System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 23;
			this.btnCancel.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_CANCEL");
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnRemove.Location = new global::System.Drawing.Point(421, 352);
			this.btnRemove.Size = new global::System.Drawing.Size(75, 23);
			this.btnRemove.TabIndex = 21;
			this.btnRemove.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_DELETE_VALUE");
			this.btnRemove.Click += new global::System.EventHandler(this.btnRemove_Click);
			this.lblSubtitle.Text = "subtitle";
			this.lblSubtitle.Size = new global::System.Drawing.Size(480, 72);
			this.lblSubtitle.TabIndex = 0;
			this.lblSubtitle.Location = new global::System.Drawing.Point(16, 16);
			this.chkRngStartNoLowerLimit.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_NO_LOWER_BOUND");
			this.chkRngStartNoLowerLimit.Size = new global::System.Drawing.Size(200, 24);
			this.chkRngStartNoLowerLimit.AccessibleRole = global::System.Windows.Forms.AccessibleRole.CheckButton;
			this.chkRngStartNoLowerLimit.TabIndex = 15;
			this.chkRngStartNoLowerLimit.Location = new global::System.Drawing.Point(16, 288);
			this.chkRngStartNoLowerLimit.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkRngStartNoLowerLimit.CheckedChanged += new global::System.EventHandler(this.chkRngStartNoLowerLimit_CheckedChanged);
			this.colHdrRngStart.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_START_OF_RANGE_LABEL");
			this.colHdrRngStart.Width = 190;
			this.colHdrRngEnd.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_END_OF_RANGE_LABEL");
			this.colHdrRngEnd.Width = 190;
			this.lblPromptVarName.Text = "promptvar name";
			this.lblPromptVarName.Size = new global::System.Drawing.Size(480, 23);
			this.lblPromptVarName.TabIndex = 1;
			this.lblPromptVarName.Location = new global::System.Drawing.Point(16, 88);
			this.chkRngEndNoUpperLimit.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_NO_UPPER_BOUND");
			this.chkRngEndNoUpperLimit.Size = new global::System.Drawing.Size(200, 24);
			this.chkRngEndNoUpperLimit.AccessibleRole = global::System.Windows.Forms.AccessibleRole.CheckButton;
			this.chkRngEndNoUpperLimit.TabIndex = 16;
			this.chkRngEndNoUpperLimit.Location = new global::System.Drawing.Point(258, 288);
			this.chkRngEndNoUpperLimit.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkRngEndNoUpperLimit.CheckedChanged += new global::System.EventHandler(this.chkRngEndNoUpperLimit_CheckedChanged);
			this.chkSetNullValue.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_CHECK_NULLVALUE");
			this.chkSetNullValue.Size = new global::System.Drawing.Size(200, 24);
			this.chkSetNullValue.AccessibleRole = global::System.Windows.Forms.AccessibleRole.CheckButton;
			this.chkSetNullValue.TabIndex = 20;
			this.chkSetNullValue.Location = new global::System.Drawing.Point(16, 456);
			this.chkSetNullValue.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkSetNullValue.Click += new global::System.EventHandler(this.chkSetNullValue_Click);
			this.chkRngEndInclude.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_INCLUDE_UPPER_BOUND");
			this.chkRngEndInclude.Size = new global::System.Drawing.Size(200, 24);
			this.chkRngEndInclude.AccessibleRole = global::System.Windows.Forms.AccessibleRole.CheckButton;
			this.chkRngEndInclude.TabIndex = 14;
			this.chkRngEndInclude.Location = new global::System.Drawing.Point(258, 264);
			this.chkRngEndInclude.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkRngEndInclude.CheckedChanged += new global::System.EventHandler(this.chkRngEndInclude_CheckedChanged);
			this.lblRanges.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_RANGE_LABEL");
			this.lblRanges.Size = new global::System.Drawing.Size(480, 23);
			this.lblRanges.TabIndex = 8;
			this.lblRanges.Location = new global::System.Drawing.Point(16, 216);
			this.chkRngStartInclude.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_INCLUDE_LOWER_BOUND");
			this.chkRngStartInclude.Size = new global::System.Drawing.Size(200, 24);
			this.chkRngStartInclude.AccessibleRole = global::System.Windows.Forms.AccessibleRole.CheckButton;
			this.chkRngStartInclude.TabIndex = 13;
			this.chkRngStartInclude.Location = new global::System.Drawing.Point(16, 264);
			this.chkRngStartInclude.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkRngStartInclude.CheckedChanged += new global::System.EventHandler(this.chkRngStartInclude_CheckedChanged);
			this.cboRngEnd.Text = "range end";
			this.cboRngEnd.Size = new global::System.Drawing.Size(160, 21);
			this.cboRngEnd.TabIndex = 10;
			this.cboRngEnd.Location = new global::System.Drawing.Point(256, 240);
			global::System.EventHandler value = new global::System.EventHandler(this.cboRngEnd_TextChanged);
			this.cboRngEnd.TextChanged += value;
			this.cboRngEnd.SelectedIndexChanged += value;
			this.btnBack.Location = new global::System.Drawing.Point(220, 488);
			this.btnBack.Size = new global::System.Drawing.Size(85, 23);
			this.btnBack.TabIndex = 25;
			this.btnBack.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_BACK");
			this.btnBack.Click += new global::System.EventHandler(this.btnBack_Click);
			this.lblPromptTextExtra.Text = "PromptTextExtra";
			this.lblPromptTextExtra.Size = new global::System.Drawing.Size(480, 23);
			this.lblPromptTextExtra.TabIndex = 3;
			this.lblPromptTextExtra.Location = new global::System.Drawing.Point(16, 136);
			this.lblPromptTextExtra.Visible = false;
			this.lblAnd.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_AND_LABEL");
			this.lblAnd.Size = new global::System.Drawing.Size(60, 24);
			this.lblAnd.TabIndex = 11;
			this.lblAnd.Location = new global::System.Drawing.Point(175, 240);
			this.lblAnd.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblDefaultValues.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_VALUE_OR_BOOLEAN_LABEL");
			this.lblDefaultValues.Size = new global::System.Drawing.Size(100, 23);
			this.lblDefaultValues.TabIndex = 4;
			this.lblDefaultValues.Location = new global::System.Drawing.Point(16, 176);
			this.btnNextorFinish.Location = new global::System.Drawing.Point(320, 488);
			this.btnNextorFinish.Size = new global::System.Drawing.Size(85, 23);
			this.btnNextorFinish.TabIndex = 24;
			this.btnNextorFinish.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_NEXT");
			this.btnNextorFinish.Click += new global::System.EventHandler(this.btnNextorFinish_Click);
			this.cboDefaultValues.Text = "defaultValues";
			this.cboDefaultValues.Size = new global::System.Drawing.Size(160, 21);
			this.cboDefaultValues.TabIndex = 5;
			this.cboDefaultValues.Location = new global::System.Drawing.Point(128, 176);
			global::System.EventHandler value2 = new global::System.EventHandler(this.cboDefaultValues_TextChanged);
			this.cboDefaultValues.TextChanged += value2;
			this.cboDefaultValues.SelectedIndexChanged += value2;
			this.txtPassword.PasswordChar = '*';
			this.txtPassword.Size = new global::System.Drawing.Size(160, 21);
			this.txtPassword.TabIndex = 5;
			this.txtPassword.Location = new global::System.Drawing.Point(128, 176);
			global::System.EventHandler value3 = new global::System.EventHandler(this.txtPassword_TextChanged);
			this.txtPassword.TextChanged += value3;
			this.lblPromptText.Text = "Prompting text";
			this.lblPromptText.Size = new global::System.Drawing.Size(480, 40);
			this.lblPromptText.TabIndex = 2;
			this.lblPromptText.Location = new global::System.Drawing.Point(16, 112);
			this.cboRngStart.Text = "range start";
			this.cboRngStart.Size = new global::System.Drawing.Size(160, 21);
			this.cboRngStart.TabIndex = 9;
			this.cboRngStart.Location = new global::System.Drawing.Point(16, 240);
			global::System.EventHandler value4 = new global::System.EventHandler(this.cboRngStart_TextChanged);
			this.cboRngStart.TextChanged += value4;
			this.cboRngStart.SelectedIndexChanged += value4;
			this.grpDivider1.Size = new global::System.Drawing.Size(480, 8);
			this.grpDivider1.TabIndex = 7;
			this.grpDivider1.TabStop = false;
			this.grpDivider1.Location = new global::System.Drawing.Point(16, 200);
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			this.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_PROMPTPARAM_DLGTITLE");
			base.ClientSize = new global::System.Drawing.Size(512, 525);
			base.MaximizeBox = false;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MinimizeBox = false;
			base.CancelButton = this.btnCancel;
			base.AcceptButton = this.btnNextorFinish;
			this.btnRngSelect.Location = new global::System.Drawing.Point(421, 240);
			this.btnRngSelect.Size = new global::System.Drawing.Size(75, 23);
			this.btnRngSelect.TabIndex = 12;
			this.btnRngSelect.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_ADD_RANGE_VALUES");
			this.btnRngSelect.Click += new global::System.EventHandler(this.btnRngSelect_Click);
			this.lblValues.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_LABEL_VALUES");
			this.lblValues.Size = new global::System.Drawing.Size(200, 23);
			this.lblValues.TabIndex = 19;
			this.lblValues.Location = new global::System.Drawing.Point(16, 328);
			this.btnDefaultValues.Location = new global::System.Drawing.Point(421, 176);
			this.btnDefaultValues.Size = new global::System.Drawing.Size(75, 23);
			this.btnDefaultValues.TabIndex = 6;
			this.btnDefaultValues.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_ADD_VALUE_OR_BOOLEAN");
			this.btnDefaultValues.Click += new global::System.EventHandler(this.btnDefaultValues_Click);
			this.lstValues.Text = "listView1";
			this.lstValues.MultiSelect = false;
			this.lstValues.Size = new global::System.Drawing.Size(392, 96);
			this.lstValues.ForeColor = global::System.Drawing.Color.FromKnownColor(global::System.Drawing.KnownColor.WindowText);
			this.lstValues.FullRowSelect = true;
			this.lstValues.View = global::System.Windows.Forms.View.Details;
			this.lstValues.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.None;
			this.lstValues.TabIndex = 18;
			this.lstValues.Location = new global::System.Drawing.Point(16, 352);
			this.lstValues.Columns.Add(this.colHdrRngStart);
			this.lstValues.Columns.Add(this.colHdrRngEnd);
			this.lstValues.SelectedIndexChanged += new global::System.EventHandler(this.lstValues_SelChanged);
			this.lstValues.Visible = false;
			this.grpDivider2.Location = new global::System.Drawing.Point(16, 312);
			this.grpDivider2.Size = new global::System.Drawing.Size(480, 8);
			this.grpDivider2.TabIndex = 17;
			this.grpDivider2.TabStop = false;
			this.InitDateTimePicker(this.dtpDiscreteDate, this.cboDefaultValues, global::System.Windows.Forms.DateTimePickerFormat.Short, new global::System.EventHandler(this.dtpDiscreteDate_ValueChanged));
			this.InitDateTimePicker(this.dtpDiscreteTime, this.cboDefaultValues, global::System.Windows.Forms.DateTimePickerFormat.Time, new global::System.EventHandler(this.dtpDiscreteTime_ValueChanged));
			this.InitDateTimePicker(this.dtpRngStartDate, this.cboRngStart, global::System.Windows.Forms.DateTimePickerFormat.Short, new global::System.EventHandler(this.dtpRngStartDate_ValueChanged));
			this.InitDateTimePicker(this.dtpRngStartTime, this.cboRngStart, global::System.Windows.Forms.DateTimePickerFormat.Time, new global::System.EventHandler(this.dtpRngStartTime_ValueChanged));
			this.InitDateTimePicker(this.dtpRngEndDate, this.cboRngEnd, global::System.Windows.Forms.DateTimePickerFormat.Short, new global::System.EventHandler(this.dtpRngEndDate_ValueChanged));
			this.InitDateTimePicker(this.dtpRngEndTime, this.cboRngEnd, global::System.Windows.Forms.DateTimePickerFormat.Time, new global::System.EventHandler(this.dtpRngEndTime_ValueChanged));
			this.chkPickFromDefaults.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDC_PICKDEFAULTS");
			this.chkPickFromDefaults.Size = new global::System.Drawing.Size(320, 23);
			this.chkPickFromDefaults.AccessibleRole = global::System.Windows.Forms.AccessibleRole.CheckButton;
			this.chkPickFromDefaults.TabIndex = 3;
			this.chkPickFromDefaults.Location = new global::System.Drawing.Point(128, 155);
			this.chkPickFromDefaults.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkPickFromDefaults.Click += new global::System.EventHandler(this.chkPickFromDefaults_Click);
			base.Controls.Add(this.chkSetNullValue);
			base.Controls.Add(this.lblValues);
			base.Controls.Add(this.lstValues);
			base.Controls.Add(this.chkRngStartInclude);
			base.Controls.Add(this.btnRngSelect);
			base.Controls.Add(this.lblAnd);
			base.Controls.Add(this.cboRngEnd);
			base.Controls.Add(this.cboRngStart);
			base.Controls.Add(this.lblRanges);
			base.Controls.Add(this.grpDivider1);
			base.Controls.Add(this.btnDefaultValues);
			base.Controls.Add(this.cboDefaultValues);
			base.Controls.Add(this.txtPassword);
			base.Controls.Add(this.lblDefaultValues);
			base.Controls.Add(this.lblPromptTextExtra);
			base.Controls.Add(this.lblPromptText);
			base.Controls.Add(this.lblPromptVarName);
			base.Controls.Add(this.lblSubtitle);
			base.Controls.Add(this.chkRngEndInclude);
			base.Controls.Add(this.chkRngStartNoLowerLimit);
			base.Controls.Add(this.chkRngEndNoUpperLimit);
			base.Controls.Add(this.grpDivider2);
			base.Controls.Add(this.btnRemove);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnNextorFinish);
			base.Controls.Add(this.btnBack);
			base.Controls.Add(this.dtpDiscreteDate);
			base.Controls.Add(this.dtpDiscreteTime);
			base.Controls.Add(this.dtpRngStartDate);
			base.Controls.Add(this.dtpRngStartTime);
			base.Controls.Add(this.dtpRngEndDate);
			base.Controls.Add(this.dtpRngEndTime);
			base.Controls.Add(this.chkPickFromDefaults);
			if (global::System.Windows.Forms.SystemInformation.HighContrast && (double)global::System.Drawing.SystemFonts.IconTitleFont.Size >= 15.0)
			{
				base.Height = this.DefaultSize.Height + 50;
				this.AutoScroll = true;
			}
		}

		// Token: 0x040001F3 RID: 499
		private global::System.ComponentModel.Container components;

		// Token: 0x040001F4 RID: 500
		private global::System.Windows.Forms.Button btnBack;

		// Token: 0x040001F5 RID: 501
		private global::System.Windows.Forms.Button btnNextorFinish;

		// Token: 0x040001F6 RID: 502
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x040001F7 RID: 503
		private global::System.Windows.Forms.Button btnRemove;

		// Token: 0x040001F8 RID: 504
		private global::System.Windows.Forms.CheckBox chkSetNullValue;

		// Token: 0x040001F9 RID: 505
		private global::System.Windows.Forms.ColumnHeader colHdrRngEnd;

		// Token: 0x040001FA RID: 506
		private global::System.Windows.Forms.ColumnHeader colHdrRngStart;

		// Token: 0x040001FB RID: 507
		private global::System.Windows.Forms.Label lblValues;

		// Token: 0x040001FC RID: 508
		private global::System.Windows.Forms.ListView lstValues;

		// Token: 0x040001FD RID: 509
		private global::System.Windows.Forms.GroupBox grpDivider2;

		// Token: 0x040001FE RID: 510
		private global::System.Windows.Forms.CheckBox chkRngEndNoUpperLimit;

		// Token: 0x040001FF RID: 511
		private global::System.Windows.Forms.CheckBox chkRngStartNoLowerLimit;

		// Token: 0x04000200 RID: 512
		private global::System.Windows.Forms.CheckBox chkRngEndInclude;

		// Token: 0x04000201 RID: 513
		private global::System.Windows.Forms.CheckBox chkRngStartInclude;

		// Token: 0x04000202 RID: 514
		private global::System.Windows.Forms.Button btnRngSelect;

		// Token: 0x04000203 RID: 515
		private global::System.Windows.Forms.Label lblAnd;

		// Token: 0x04000204 RID: 516
		private global::System.Windows.Forms.ComboBox cboRngEnd;

		// Token: 0x04000205 RID: 517
		private global::System.Windows.Forms.ComboBox cboRngStart;

		// Token: 0x04000206 RID: 518
		private global::System.Windows.Forms.Label lblRanges;

		// Token: 0x04000207 RID: 519
		private global::System.Windows.Forms.GroupBox grpDivider1;

		// Token: 0x04000208 RID: 520
		private global::System.Windows.Forms.Button btnDefaultValues;

		// Token: 0x04000209 RID: 521
		private global::System.Windows.Forms.ComboBox cboDefaultValues;

		// Token: 0x0400020A RID: 522
		private global::System.Windows.Forms.TextBox txtPassword;

		// Token: 0x0400020B RID: 523
		private global::System.Windows.Forms.Label lblDefaultValues;

		// Token: 0x0400020C RID: 524
		private global::System.Windows.Forms.Label lblPromptTextExtra;

		// Token: 0x0400020D RID: 525
		private global::System.Windows.Forms.Label lblPromptText;

		// Token: 0x0400020E RID: 526
		private global::System.Windows.Forms.Label lblPromptVarName;

		// Token: 0x0400020F RID: 527
		private global::System.Windows.Forms.Label lblSubtitle;

		// Token: 0x04000210 RID: 528
		private global::System.Windows.Forms.DateTimePicker dtpDiscreteDate;

		// Token: 0x04000211 RID: 529
		private global::System.Windows.Forms.DateTimePicker dtpDiscreteTime;

		// Token: 0x04000212 RID: 530
		private global::System.Windows.Forms.DateTimePicker dtpRngStartDate;

		// Token: 0x04000213 RID: 531
		private global::System.Windows.Forms.DateTimePicker dtpRngStartTime;

		// Token: 0x04000214 RID: 532
		private global::System.Windows.Forms.DateTimePicker dtpRngEndDate;

		// Token: 0x04000215 RID: 533
		private global::System.Windows.Forms.DateTimePicker dtpRngEndTime;

		// Token: 0x04000216 RID: 534
		private global::System.Windows.Forms.CheckBox chkPickFromDefaults;
	}
}
