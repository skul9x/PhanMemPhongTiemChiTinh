namespace GetComInfor
{
	// Token: 0x02000006 RID: 6
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00004640 File Offset: 0x00002840
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004678 File Offset: 0x00002878
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::GetComInfor.Form1));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdGenKey = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.cboAppType = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtValue = new global::System.Windows.Forms.TextBox();
			this.txtKey = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtCusName = new global::System.Windows.Forms.TextBox();
			this.txtUSBSerial = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cmdMakeLicense = new global::System.Windows.Forms.Button();
			this.pnlPrivate = new global::System.Windows.Forms.Panel();
			this.cmdGo = new global::System.Windows.Forms.Button();
			this.txtpwd2open = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.pnlMain = new global::System.Windows.Forms.Panel();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.cmdReload = new global::System.Windows.Forms.Button();
			this.cmdAddUser = new global::System.Windows.Forms.Button();
			this.cmdEditUser = new global::System.Windows.Forms.Button();
			this.cmdDelUser = new global::System.Windows.Forms.Button();
			this.dataGridUsers = new global::Janus.Windows.GridEX.GridEX();
			this.cmdSaveExpFile = new global::System.Windows.Forms.Button();
			this.label9 = new global::System.Windows.Forms.Label();
			this.dtpExpiredDate = new global::System.Windows.Forms.DateTimePicker();
			this.cmdMahoa = new global::System.Windows.Forms.Button();
			this.cmdGiaiMa = new global::System.Windows.Forms.Button();
			this.txtpass = new global::System.Windows.Forms.TextBox();
			this.txtpwd = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtEncryptValue = new global::System.Windows.Forms.TextBox();
			this.txtClearValue = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cmSave = new global::System.Windows.Forms.Button();
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			this.pnlPrivate.SuspendLayout();
			this.pnlMain.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridUsers).BeginInit();
			base.SuspendLayout();
			this.cmdGenKey.Location = new global::System.Drawing.Point(521, 375);
			this.cmdGenKey.Name = "cmdGenKey";
			this.cmdGenKey.Size = new global::System.Drawing.Size(75, 23);
			this.cmdGenKey.TabIndex = 0;
			this.cmdGenKey.Text = "GenKey";
			this.cmdGenKey.UseVisualStyleBackColor = true;
			this.cmdGenKey.Click += new global::System.EventHandler(this.cmdGenKey_Click);
			this.cmdClose.Location = new global::System.Drawing.Point(521, 677);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(75, 23);
			this.cmdClose.TabIndex = 1;
			this.cmdClose.Text = "Close";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.cboAppType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboAppType.FormattingEnabled = true;
			this.cboAppType.Items.AddRange(new object[]
			{
				"XFILM WORKSTATION",
				"XVIEW WORKSTATION",
				"DICOMVIEWER WORKSTATION",
				"RISLINK WORKSTATION",
				"DICOM WORKLIST"
			});
			this.cboAppType.Location = new global::System.Drawing.Point(142, 349);
			this.cboAppType.Name = "cboAppType";
			this.cboAppType.Size = new global::System.Drawing.Size(373, 21);
			this.cboAppType.TabIndex = 2;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(10, 352);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(53, 13);
			this.label1.TabIndex = 3;
			this.label1.Text = "AppType:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(13, 385);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(43, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "Cus.Val";
			this.txtValue.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtValue.Location = new global::System.Drawing.Point(142, 377);
			this.txtValue.Name = "txtValue";
			this.txtValue.Size = new global::System.Drawing.Size(373, 20);
			this.txtValue.TabIndex = 5;
			this.txtValue.Tag = "DQMNNQDVC080920080111198315011981";
			this.txtKey.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKey.Location = new global::System.Drawing.Point(142, 403);
			this.txtKey.Name = "txtKey";
			this.txtKey.Size = new global::System.Drawing.Size(373, 20);
			this.txtKey.TabIndex = 7;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(13, 411);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(46, 13);
			this.label3.TabIndex = 6;
			this.label3.Text = "Cus.Key";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(13, 323);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(56, 13);
			this.label4.TabIndex = 8;
			this.label4.Text = "Cus.Name";
			this.txtCusName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCusName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCusName.Location = new global::System.Drawing.Point(142, 323);
			this.txtCusName.Name = "txtCusName";
			this.txtCusName.Size = new global::System.Drawing.Size(373, 22);
			this.txtCusName.TabIndex = 9;
			this.txtUSBSerial.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtUSBSerial.Location = new global::System.Drawing.Point(142, 448);
			this.txtUSBSerial.Multiline = true;
			this.txtUSBSerial.Name = "txtUSBSerial";
			this.txtUSBSerial.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txtUSBSerial.Size = new global::System.Drawing.Size(373, 96);
			this.txtUSBSerial.TabIndex = 11;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(13, 456);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(73, 13);
			this.label5.TabIndex = 10;
			this.label5.Text = "Allowed Serial";
			this.cmdMakeLicense.Location = new global::System.Drawing.Point(142, 550);
			this.cmdMakeLicense.Name = "cmdMakeLicense";
			this.cmdMakeLicense.Size = new global::System.Drawing.Size(108, 23);
			this.cmdMakeLicense.TabIndex = 12;
			this.cmdMakeLicense.Text = "Save License";
			this.cmdMakeLicense.UseVisualStyleBackColor = true;
			this.cmdMakeLicense.Click += new global::System.EventHandler(this.cmdMakeLicense_Click);
			this.pnlPrivate.Controls.Add(this.cmdGo);
			this.pnlPrivate.Controls.Add(this.txtpwd2open);
			this.pnlPrivate.Controls.Add(this.label6);
			this.pnlPrivate.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlPrivate.Location = new global::System.Drawing.Point(0, 0);
			this.pnlPrivate.Name = "pnlPrivate";
			this.pnlPrivate.Size = new global::System.Drawing.Size(805, 725);
			this.pnlPrivate.TabIndex = 217;
			this.cmdGo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdGo.Location = new global::System.Drawing.Point(713, 21);
			this.cmdGo.Name = "cmdGo";
			this.cmdGo.Size = new global::System.Drawing.Size(75, 23);
			this.cmdGo.TabIndex = 2;
			this.cmdGo.Text = "Go";
			this.cmdGo.UseVisualStyleBackColor = true;
			this.cmdGo.Click += new global::System.EventHandler(this.cmdGo_Click);
			this.txtpwd2open.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtpwd2open.Location = new global::System.Drawing.Point(76, 24);
			this.txtpwd2open.Name = "txtpwd2open";
			this.txtpwd2open.PasswordChar = '*';
			this.txtpwd2open.Size = new global::System.Drawing.Size(631, 20);
			this.txtpwd2open.TabIndex = 0;
			this.txtpwd2open.Tag = "DQMNNQDVC080920080111198315011981";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(13, 25);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(56, 13);
			this.label6.TabIndex = 0;
			this.label6.Text = "Password:";
			this.pnlMain.Controls.Add(this.cmdUpdate);
			this.pnlMain.Controls.Add(this.cmSave);
			this.pnlMain.Controls.Add(this.comboBox1);
			this.pnlMain.Controls.Add(this.cmdReload);
			this.pnlMain.Controls.Add(this.cmdAddUser);
			this.pnlMain.Controls.Add(this.cmdEditUser);
			this.pnlMain.Controls.Add(this.cmdDelUser);
			this.pnlMain.Controls.Add(this.dataGridUsers);
			this.pnlMain.Controls.Add(this.cmdSaveExpFile);
			this.pnlMain.Controls.Add(this.label9);
			this.pnlMain.Controls.Add(this.dtpExpiredDate);
			this.pnlMain.Controls.Add(this.cmdMahoa);
			this.pnlMain.Controls.Add(this.cmdGiaiMa);
			this.pnlMain.Controls.Add(this.txtpass);
			this.pnlMain.Controls.Add(this.txtpwd);
			this.pnlMain.Controls.Add(this.label7);
			this.pnlMain.Controls.Add(this.txtEncryptValue);
			this.pnlMain.Controls.Add(this.txtClearValue);
			this.pnlMain.Controls.Add(this.label8);
			this.pnlMain.Controls.Add(this.label4);
			this.pnlMain.Controls.Add(this.cmdGenKey);
			this.pnlMain.Controls.Add(this.cmdMakeLicense);
			this.pnlMain.Controls.Add(this.cmdClose);
			this.pnlMain.Controls.Add(this.txtUSBSerial);
			this.pnlMain.Controls.Add(this.cboAppType);
			this.pnlMain.Controls.Add(this.label5);
			this.pnlMain.Controls.Add(this.label1);
			this.pnlMain.Controls.Add(this.txtCusName);
			this.pnlMain.Controls.Add(this.label2);
			this.pnlMain.Controls.Add(this.txtValue);
			this.pnlMain.Controls.Add(this.txtKey);
			this.pnlMain.Controls.Add(this.label3);
			this.pnlMain.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlMain.Location = new global::System.Drawing.Point(0, 0);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new global::System.Drawing.Size(805, 725);
			this.pnlMain.TabIndex = 218;
			this.comboBox1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[]
			{
				"DEMOlimitedNUMBER",
				"USB2REFRESH",
				"DEMOrequestNUMBER",
				"ALLOWEDIPADDRESSLIST"
			});
			this.comboBox1.Location = new global::System.Drawing.Point(142, 601);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(373, 21);
			this.comboBox1.TabIndex = 29;
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.cmdReload.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdReload.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdReload.Location = new global::System.Drawing.Point(9, 276);
			this.cmdReload.Name = "cmdReload";
			this.cmdReload.Size = new global::System.Drawing.Size(75, 28);
			this.cmdReload.TabIndex = 28;
			this.cmdReload.Text = "Reload";
			this.cmdReload.UseVisualStyleBackColor = true;
			this.cmdAddUser.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddUser.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddUser.Location = new global::System.Drawing.Point(556, 276);
			this.cmdAddUser.Name = "cmdAddUser";
			this.cmdAddUser.Size = new global::System.Drawing.Size(75, 28);
			this.cmdAddUser.TabIndex = 27;
			this.cmdAddUser.Text = "Add";
			this.cmdAddUser.UseVisualStyleBackColor = true;
			this.cmdAddUser.Click += new global::System.EventHandler(this.cmdAddUser_Click_1);
			this.cmdEditUser.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdEditUser.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEditUser.Location = new global::System.Drawing.Point(637, 276);
			this.cmdEditUser.Name = "cmdEditUser";
			this.cmdEditUser.Size = new global::System.Drawing.Size(75, 28);
			this.cmdEditUser.TabIndex = 25;
			this.cmdEditUser.Text = "Edit";
			this.cmdEditUser.UseVisualStyleBackColor = true;
			this.cmdDelUser.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelUser.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelUser.Location = new global::System.Drawing.Point(718, 276);
			this.cmdDelUser.Name = "cmdDelUser";
			this.cmdDelUser.Size = new global::System.Drawing.Size(75, 28);
			this.cmdDelUser.TabIndex = 26;
			this.cmdDelUser.Text = "Delete";
			this.cmdDelUser.UseVisualStyleBackColor = true;
			this.dataGridUsers.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.dataGridUsers.BuiltInTextsData = componentResourceManager.GetString("dataGridUsers.BuiltInTextsData");
			gridEXLayout.LayoutString = componentResourceManager.GetString("dataGridUsers_DesignTimeLayout.LayoutString");
			this.dataGridUsers.DesignTimeLayout = gridEXLayout;
			this.dataGridUsers.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.dataGridUsers.DynamicFiltering = true;
			this.dataGridUsers.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.dataGridUsers.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.dataGridUsers.GroupByBoxVisible = false;
			this.dataGridUsers.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.dataGridUsers.Location = new global::System.Drawing.Point(0, 0);
			this.dataGridUsers.Name = "dataGridUsers";
			this.dataGridUsers.RecordNavigator = true;
			this.dataGridUsers.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.dataGridUsers.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.dataGridUsers.Size = new global::System.Drawing.Size(805, 270);
			this.dataGridUsers.TabIndex = 24;
			this.dataGridUsers.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cmdSaveExpFile.Location = new global::System.Drawing.Point(268, 426);
			this.cmdSaveExpFile.Name = "cmdSaveExpFile";
			this.cmdSaveExpFile.Size = new global::System.Drawing.Size(75, 19);
			this.cmdSaveExpFile.TabIndex = 23;
			this.cmdSaveExpFile.Text = "Save";
			this.cmdSaveExpFile.UseVisualStyleBackColor = true;
			this.cmdSaveExpFile.Click += new global::System.EventHandler(this.cmdSaveExpFile_Click);
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(15, 434);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(49, 13);
			this.label9.TabIndex = 22;
			this.label9.Text = "Exp date";
			this.dtpExpiredDate.CustomFormat = "dd/MM/yyyy";
			this.dtpExpiredDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpExpiredDate.Location = new global::System.Drawing.Point(142, 426);
			this.dtpExpiredDate.Name = "dtpExpiredDate";
			this.dtpExpiredDate.ShowUpDown = true;
			this.dtpExpiredDate.Size = new global::System.Drawing.Size(120, 20);
			this.dtpExpiredDate.TabIndex = 21;
			this.cmdMahoa.Location = new global::System.Drawing.Point(521, 651);
			this.cmdMahoa.Name = "cmdMahoa";
			this.cmdMahoa.Size = new global::System.Drawing.Size(75, 23);
			this.cmdMahoa.TabIndex = 20;
			this.cmdMahoa.Text = "Mã hóa";
			this.cmdMahoa.UseVisualStyleBackColor = true;
			this.cmdMahoa.Click += new global::System.EventHandler(this.cmdMahoa_Click);
			this.cmdGiaiMa.Location = new global::System.Drawing.Point(521, 628);
			this.cmdGiaiMa.Name = "cmdGiaiMa";
			this.cmdGiaiMa.Size = new global::System.Drawing.Size(75, 23);
			this.cmdGiaiMa.TabIndex = 19;
			this.cmdGiaiMa.Text = "Giải mã";
			this.cmdGiaiMa.UseVisualStyleBackColor = true;
			this.cmdGiaiMa.Click += new global::System.EventHandler(this.cmdGiaiMa_Click);
			this.txtpass.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtpass.Location = new global::System.Drawing.Point(142, 628);
			this.txtpass.Name = "txtpass";
			this.txtpass.Size = new global::System.Drawing.Size(373, 20);
			this.txtpass.TabIndex = 18;
			this.txtpwd.AutoSize = true;
			this.txtpwd.Location = new global::System.Drawing.Point(13, 636);
			this.txtpwd.Name = "txtpwd";
			this.txtpwd.Size = new global::System.Drawing.Size(33, 13);
			this.txtpwd.TabIndex = 17;
			this.txtpwd.Text = "PWD";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(13, 662);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(71, 13);
			this.label7.TabIndex = 13;
			this.label7.Text = "chuỗi mã hóa";
			this.txtEncryptValue.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtEncryptValue.Location = new global::System.Drawing.Point(142, 654);
			this.txtEncryptValue.Name = "txtEncryptValue";
			this.txtEncryptValue.Size = new global::System.Drawing.Size(373, 20);
			this.txtEncryptValue.TabIndex = 14;
			this.txtEncryptValue.Tag = "DQMNNQDVC080920080111198315011981";
			this.txtClearValue.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtClearValue.Location = new global::System.Drawing.Point(142, 680);
			this.txtClearValue.Name = "txtClearValue";
			this.txtClearValue.Size = new global::System.Drawing.Size(373, 20);
			this.txtClearValue.TabIndex = 16;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(13, 688);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(65, 13);
			this.label8.TabIndex = 15;
			this.label8.Text = "Mã ban đầu";
			this.cmSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmSave.Location = new global::System.Drawing.Point(521, 403);
			this.cmSave.Name = "cmSave";
			this.cmSave.Size = new global::System.Drawing.Size(84, 23);
			this.cmSave.TabIndex = 30;
			this.cmSave.Text = "Save new";
			this.cmSave.UseVisualStyleBackColor = true;
			this.cmSave.Click += new global::System.EventHandler(this.cmSave_Click);
			this.cmdUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdUpdate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdate.Location = new global::System.Drawing.Point(611, 403);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(75, 23);
			this.cmdUpdate.TabIndex = 31;
			this.cmdUpdate.Text = "Update";
			this.cmdUpdate.UseVisualStyleBackColor = true;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(805, 725);
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.pnlPrivate);
			base.KeyPreview = true;
			base.Name = "Form1";
			this.Text = "Form1";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.pnlPrivate.ResumeLayout(false);
			this.pnlPrivate.PerformLayout();
			this.pnlMain.ResumeLayout(false);
			this.pnlMain.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataGridUsers).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400001B RID: 27
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400001C RID: 28
		private global::System.Windows.Forms.Button cmdGenKey;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.Button cmdClose;

		// Token: 0x0400001E RID: 30
		private global::System.Windows.Forms.ComboBox cboAppType;

		// Token: 0x0400001F RID: 31
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000020 RID: 32
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000021 RID: 33
		private global::System.Windows.Forms.TextBox txtValue;

		// Token: 0x04000022 RID: 34
		private global::System.Windows.Forms.TextBox txtKey;

		// Token: 0x04000023 RID: 35
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000024 RID: 36
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000025 RID: 37
		private global::System.Windows.Forms.TextBox txtCusName;

		// Token: 0x04000026 RID: 38
		private global::System.Windows.Forms.TextBox txtUSBSerial;

		// Token: 0x04000027 RID: 39
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000028 RID: 40
		private global::System.Windows.Forms.Button cmdMakeLicense;

		// Token: 0x04000029 RID: 41
		internal global::System.Windows.Forms.Panel pnlPrivate;

		// Token: 0x0400002A RID: 42
		internal global::System.Windows.Forms.Button cmdGo;

		// Token: 0x0400002B RID: 43
		internal global::System.Windows.Forms.TextBox txtpwd2open;

		// Token: 0x0400002C RID: 44
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.Panel pnlMain;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.Button cmdGiaiMa;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.TextBox txtpass;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.Label txtpwd;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.TextBox txtEncryptValue;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.TextBox txtClearValue;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.Button cmdMahoa;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.Button cmdSaveExpFile;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.DateTimePicker dtpExpiredDate;

		// Token: 0x0400003A RID: 58
		private global::Janus.Windows.GridEX.GridEX dataGridUsers;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.Button cmdReload;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.Button cmdAddUser;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.Button cmdEditUser;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.Button cmdDelUser;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.Button cmSave;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.Button cmdUpdate;
	}
}
