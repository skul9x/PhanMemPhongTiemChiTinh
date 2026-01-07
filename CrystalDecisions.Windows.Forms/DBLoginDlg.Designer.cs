namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000036 RID: 54
	public partial class DBLoginDlg : global::CrystalDecisions.Windows.Forms.CommonForm
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x00011E51 File Offset: 0x00010E51
		protected override void Dispose(bool disposeManaged)
		{
			this.components.Dispose();
			base.Dispose(disposeManaged);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00011E68 File Offset: 0x00010E68
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.edtLoginID = new global::System.Windows.Forms.TextBox();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.edtPwd = new global::System.Windows.Forms.TextBox();
			this.lblLoginID = new global::System.Windows.Forms.Label();
			this.btnBack = new global::System.Windows.Forms.Button();
			this.btnNextorFinish = new global::System.Windows.Forms.Button();
			this.lblDatabaseName = new global::System.Windows.Forms.Label();
			this.lblTableName = new global::System.Windows.Forms.Label();
			this.txtServerName = new global::System.Windows.Forms.TextBox();
			this.lblPwd = new global::System.Windows.Forms.Label();
			this.lblServerName = new global::System.Windows.Forms.Label();
			this.txtDatabaseName = new global::System.Windows.Forms.TextBox();
			this.lblTableNamelabel = new global::System.Windows.Forms.Label();
			this.lblReportNameLabel = new global::System.Windows.Forms.Label();
			this.lblReportName = new global::System.Windows.Forms.Label();
			this.chkbUseIntegratedSecurity = new global::System.Windows.Forms.CheckBox();
			this.edtLoginID.Text = string.Empty;
			this.edtLoginID.TabIndex = 6;
			this.edtLoginID.Size = new global::System.Drawing.Size(232, 20);
			this.edtLoginID.Location = new global::System.Drawing.Point(176, 80);
			this.btnCancel.Location = new global::System.Drawing.Point(313, 184);
			this.btnCancel.Size = new global::System.Drawing.Size(90, 23);
			this.btnCancel.TabIndex = 11;
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnCancel.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_CANCEL");
			this.edtPwd.Text = "edtPwd";
			this.edtPwd.TabIndex = 8;
			this.edtPwd.Size = new global::System.Drawing.Size(232, 20);
			this.edtPwd.Location = new global::System.Drawing.Point(176, 112);
			this.edtPwd.PasswordChar = '*';
			this.lblLoginID.Size = new global::System.Drawing.Size(128, 23);
			this.lblLoginID.TabIndex = 5;
			this.lblLoginID.Location = new global::System.Drawing.Point(16, 80);
			this.lblLoginID.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_LOGINID");
			this.btnBack.Location = new global::System.Drawing.Point(98, 184);
			this.btnBack.Size = new global::System.Drawing.Size(90, 23);
			this.btnBack.TabIndex = 9;
			this.btnBack.Click += new global::System.EventHandler(this.btnBack_Click);
			this.btnBack.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_BACK");
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.MaximizeBox = false;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MinimizeBox = false;
			base.ClientSize = new global::System.Drawing.Size(418, 223);
			this.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_LOGINDLG_TITLE");
			base.CancelButton = this.btnCancel;
			base.AcceptButton = this.btnNextorFinish;
			base.Load += new global::System.EventHandler(this.OnFormLoad);
			this.btnNextorFinish.Location = new global::System.Drawing.Point(201, 184);
			this.btnNextorFinish.Size = new global::System.Drawing.Size(90, 23);
			this.btnNextorFinish.TabIndex = 10;
			this.btnNextorFinish.Click += new global::System.EventHandler(this.btnNextorFinish_Click);
			this.btnNextorFinish.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_NEXT");
			this.lblDatabaseName.Size = new global::System.Drawing.Size(128, 23);
			this.lblDatabaseName.TabIndex = 3;
			this.lblDatabaseName.Location = new global::System.Drawing.Point(16, 48);
			this.lblDatabaseName.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_DATABASENAME");
			this.lblTableName.Visible = false;
			this.txtServerName.Size = new global::System.Drawing.Size(232, 21);
			this.txtServerName.TabIndex = 2;
			this.txtServerName.Location = new global::System.Drawing.Point(176, 16);
			this.txtServerName.Text = string.Empty;
			this.txtServerName.Enabled = false;
			this.lblPwd.Size = new global::System.Drawing.Size(128, 23);
			this.lblPwd.TabIndex = 7;
			this.lblPwd.Location = new global::System.Drawing.Point(16, 112);
			this.lblPwd.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_PWD");
			this.lblServerName.Size = new global::System.Drawing.Size(128, 23);
			this.lblServerName.TabIndex = 1;
			this.lblServerName.Location = new global::System.Drawing.Point(16, 16);
			this.lblServerName.Click += new global::System.EventHandler(this.lblServerName_Click);
			this.lblServerName.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_SERVERNAME");
			this.txtDatabaseName.Size = new global::System.Drawing.Size(232, 21);
			this.txtDatabaseName.TabIndex = 4;
			this.txtDatabaseName.Location = new global::System.Drawing.Point(176, 48);
			this.txtDatabaseName.Text = string.Empty;
			this.txtDatabaseName.Enabled = false;
			this.lblTableNamelabel.Visible = false;
			this.lblReportNameLabel.Visible = false;
			this.lblReportName.Visible = false;
			this.chkbUseIntegratedSecurity.Location = new global::System.Drawing.Point(16, 144);
			this.chkbUseIntegratedSecurity.TabIndex = 12;
			this.chkbUseIntegratedSecurity.Text = global::CrystalDecisions.Windows.Forms.CRViewerSys.GetString("IDS_USEINTEGRATEDSECURITYCHECKBOX");
			this.chkbUseIntegratedSecurity.Visible = true;
			this.chkbUseIntegratedSecurity.Size = new global::System.Drawing.Size(228, 23);
			base.Controls.Add(this.chkbUseIntegratedSecurity);
			base.Controls.Add(this.btnNextorFinish);
			base.Controls.Add(this.btnBack);
			base.Controls.Add(this.txtDatabaseName);
			base.Controls.Add(this.txtServerName);
			base.Controls.Add(this.lblServerName);
			base.Controls.Add(this.lblReportName);
			base.Controls.Add(this.lblReportNameLabel);
			base.Controls.Add(this.lblDatabaseName);
			base.Controls.Add(this.edtPwd);
			base.Controls.Add(this.edtLoginID);
			base.Controls.Add(this.lblPwd);
			base.Controls.Add(this.lblLoginID);
			base.Controls.Add(this.lblTableName);
			base.Controls.Add(this.lblTableNamelabel);
			base.Controls.Add(this.btnCancel);
		}

		// Token: 0x040001DC RID: 476
		private global::System.ComponentModel.Container components;

		// Token: 0x040001DD RID: 477
		private global::System.Windows.Forms.Button btnNextorFinish;

		// Token: 0x040001DE RID: 478
		private global::System.Windows.Forms.Button btnBack;

		// Token: 0x040001DF RID: 479
		private global::System.Windows.Forms.TextBox txtDatabaseName;

		// Token: 0x040001E0 RID: 480
		private global::System.Windows.Forms.TextBox txtServerName;

		// Token: 0x040001E1 RID: 481
		private global::System.Windows.Forms.Label lblServerName;

		// Token: 0x040001E2 RID: 482
		private global::System.Windows.Forms.Label lblReportName;

		// Token: 0x040001E3 RID: 483
		private global::System.Windows.Forms.Label lblReportNameLabel;

		// Token: 0x040001E4 RID: 484
		private global::System.Windows.Forms.Label lblDatabaseName;

		// Token: 0x040001E5 RID: 485
		private global::System.Windows.Forms.Label lblPwd;

		// Token: 0x040001E6 RID: 486
		private global::System.Windows.Forms.Label lblLoginID;

		// Token: 0x040001E7 RID: 487
		private global::System.Windows.Forms.Label lblTableName;

		// Token: 0x040001E8 RID: 488
		private global::System.Windows.Forms.Label lblTableNamelabel;

		// Token: 0x040001E9 RID: 489
		private global::System.Windows.Forms.CheckBox chkbUseIntegratedSecurity;

		// Token: 0x040001EA RID: 490
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x040001EB RID: 491
		private global::System.Windows.Forms.TextBox edtPwd;

		// Token: 0x040001EC RID: 492
		private global::System.Windows.Forms.TextBox edtLoginID;
	}
}
