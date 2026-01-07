namespace SView.Users
{
	// Token: 0x02000002 RID: 2
	public partial class UserPropertiesDlg : global::System.Windows.Forms.Form
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000214C File Offset: 0x0000034C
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

		// Token: 0x06000008 RID: 8 RVA: 0x00002188 File Offset: 0x00000388
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtCusName = new global::System.Windows.Forms.TextBox();
			this.txtHardID = new global::System.Windows.Forms.TextBox();
			this.buttonOK = new global::System.Windows.Forms.Button();
			this.buttonCancel = new global::System.Windows.Forms.Button();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtKey = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.dtpExpiredDate = new global::System.Windows.Forms.DateTimePicker();
			this.cboAppType = new global::System.Windows.Forms.ComboBox();
			base.SuspendLayout();
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 8);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(93, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "CusName";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(0, 40);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(93, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "HardID";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCusName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCusName.Location = new global::System.Drawing.Point(102, 9);
			this.txtCusName.Name = "txtCusName";
			this.txtCusName.Size = new global::System.Drawing.Size(391, 22);
			this.txtCusName.TabIndex = 0;
			this.txtHardID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHardID.Location = new global::System.Drawing.Point(102, 41);
			this.txtHardID.Name = "txtHardID";
			this.txtHardID.Size = new global::System.Drawing.Size(391, 22);
			this.txtHardID.TabIndex = 1;
			this.buttonOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.buttonOK.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.buttonOK.Location = new global::System.Drawing.Point(314, 185);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.Size = new global::System.Drawing.Size(85, 30);
			this.buttonOK.TabIndex = 5;
			this.buttonOK.Text = "OK";
			this.buttonOK.Click += new global::System.EventHandler(this.buttonOK_Click);
			this.buttonCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.buttonCancel.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.buttonCancel.Location = new global::System.Drawing.Point(414, 185);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.Size = new global::System.Drawing.Size(85, 30);
			this.buttonCancel.TabIndex = 6;
			this.buttonCancel.Text = "Cancel";
			this.buttonCancel.Click += new global::System.EventHandler(this.buttonCancel_Click);
			this.label7.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(0, 135);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(93, 16);
			this.label7.TabIndex = 14;
			this.label7.Text = "AppName";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKey.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKey.Location = new global::System.Drawing.Point(102, 69);
			this.txtKey.Name = "txtKey";
			this.txtKey.Size = new global::System.Drawing.Size(391, 22);
			this.txtKey.TabIndex = 39;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(0, 68);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(93, 23);
			this.label3.TabIndex = 38;
			this.label3.Text = "Activate Key";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(0, 103);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(93, 23);
			this.label4.TabIndex = 40;
			this.label4.Text = "Exp";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpExpiredDate.CustomFormat = "dd/MM/yyyy";
			this.dtpExpiredDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpExpiredDate.Location = new global::System.Drawing.Point(102, 99);
			this.dtpExpiredDate.Name = "dtpExpiredDate";
			this.dtpExpiredDate.ShowUpDown = true;
			this.dtpExpiredDate.Size = new global::System.Drawing.Size(120, 22);
			this.dtpExpiredDate.TabIndex = 42;
			this.cboAppType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboAppType.FormattingEnabled = true;
			this.cboAppType.Items.AddRange(new object[]
			{
				"XFILM WORKSTATION",
				"XVIEW WORKSTATION",
				"DICOMVIEWER WORKSTATION",
				"RISLINK WORKSTATION"
			});
			this.cboAppType.Location = new global::System.Drawing.Point(102, 132);
			this.cboAppType.Name = "cboAppType";
			this.cboAppType.Size = new global::System.Drawing.Size(391, 24);
			this.cboAppType.TabIndex = 41;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(6, 15);
			base.ClientSize = new global::System.Drawing.Size(505, 227);
			base.Controls.Add(this.dtpExpiredDate);
			base.Controls.Add(this.cboAppType);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txtKey);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.buttonCancel);
			base.Controls.Add(this.buttonOK);
			base.Controls.Add(this.txtHardID);
			base.Controls.Add(this.txtCusName);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "UserPropertiesDlg";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "UserProperties";
			base.Closed += new global::System.EventHandler(this.UserPropertiesDlg_Closed);
			base.Load += new global::System.EventHandler(this.UserPropertiesDlg_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000001 RID: 1
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000002 RID: 2
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000003 RID: 3
		private global::System.Windows.Forms.TextBox txtCusName;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.TextBox txtHardID;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.Button buttonOK;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.Button buttonCancel;

		// Token: 0x04000007 RID: 7
		private global::System.ComponentModel.Container components = null;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.TextBox txtKey;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400000E RID: 14
		private global::System.Windows.Forms.DateTimePicker dtpExpiredDate;

		// Token: 0x0400000F RID: 15
		private global::System.Windows.Forms.ComboBox cboAppType;
	}
}
