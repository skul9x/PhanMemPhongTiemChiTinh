namespace NetSpell.SpellChecker.Forms
{
	// Token: 0x0200001A RID: 26
	internal partial class OptionForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000142 RID: 322 RVA: 0x000077C0 File Offset: 0x000067C0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000077EC File Offset: 0x000067EC
		private void InitializeComponent()
		{
			this.optionsTabControl = new global::System.Windows.Forms.TabControl();
			this.generalTab = new global::System.Windows.Forms.TabPage();
			this.IgnoreHtmlCheck = new global::System.Windows.Forms.CheckBox();
			this.lbllabel1 = new global::System.Windows.Forms.Label();
			this.MaxSuggestions = new global::System.Windows.Forms.TextBox();
			this.IgnoreUpperCheck = new global::System.Windows.Forms.CheckBox();
			this.IgnoreDigitsCheck = new global::System.Windows.Forms.CheckBox();
			this.dictionaryTab = new global::System.Windows.Forms.TabPage();
			this.txtCopyright = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.versionsTab = new global::System.Windows.Forms.TabPage();
			this.assembliesListView = new global::System.Windows.Forms.ListView();
			this.assemblyColumnHeader = new global::System.Windows.Forms.ColumnHeader();
			this.versionColumnHeader = new global::System.Windows.Forms.ColumnHeader();
			this.dateColumnHeader = new global::System.Windows.Forms.ColumnHeader();
			this.aboutTab = new global::System.Windows.Forms.TabPage();
			this.linkWebSite = new global::System.Windows.Forms.LinkLabel();
			this.lblCopyright = new global::System.Windows.Forms.Label();
			this.lblDescription = new global::System.Windows.Forms.Label();
			this.lblVersion = new global::System.Windows.Forms.Label();
			this.lblTitle = new global::System.Windows.Forms.Label();
			this.pbIcon = new global::System.Windows.Forms.PictureBox();
			this.OkButton = new global::System.Windows.Forms.Button();
			this.CancelBtn = new global::System.Windows.Forms.Button();
			this.optionsTabControl.SuspendLayout();
			this.generalTab.SuspendLayout();
			this.dictionaryTab.SuspendLayout();
			this.versionsTab.SuspendLayout();
			this.aboutTab.SuspendLayout();
			base.SuspendLayout();
			this.optionsTabControl.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.optionsTabControl.Controls.Add(this.generalTab);
			this.optionsTabControl.Controls.Add(this.dictionaryTab);
			this.optionsTabControl.Controls.Add(this.versionsTab);
			this.optionsTabControl.Controls.Add(this.aboutTab);
			this.optionsTabControl.Location = new global::System.Drawing.Point(8, 8);
			this.optionsTabControl.Name = "optionsTabControl";
			this.optionsTabControl.SelectedIndex = 0;
			this.optionsTabControl.Size = new global::System.Drawing.Size(386, 184);
			this.optionsTabControl.TabIndex = 0;
			this.generalTab.Controls.Add(this.IgnoreHtmlCheck);
			this.generalTab.Controls.Add(this.lbllabel1);
			this.generalTab.Controls.Add(this.MaxSuggestions);
			this.generalTab.Controls.Add(this.IgnoreUpperCheck);
			this.generalTab.Controls.Add(this.IgnoreDigitsCheck);
			this.generalTab.Location = new global::System.Drawing.Point(4, 22);
			this.generalTab.Name = "generalTab";
			this.generalTab.Size = new global::System.Drawing.Size(378, 158);
			this.generalTab.TabIndex = 0;
			this.generalTab.Text = "General";
			this.IgnoreHtmlCheck.Checked = true;
			this.IgnoreHtmlCheck.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.IgnoreHtmlCheck.Location = new global::System.Drawing.Point(32, 72);
			this.IgnoreHtmlCheck.Name = "IgnoreHtmlCheck";
			this.IgnoreHtmlCheck.Size = new global::System.Drawing.Size(296, 24);
			this.IgnoreHtmlCheck.TabIndex = 9;
			this.IgnoreHtmlCheck.Text = "Ignore HTML Tags";
			this.lbllabel1.Location = new global::System.Drawing.Point(48, 112);
			this.lbllabel1.Name = "lbllabel1";
			this.lbllabel1.Size = new global::System.Drawing.Size(264, 16);
			this.lbllabel1.TabIndex = 8;
			this.lbllabel1.Text = "Maximum &Suggestion Count";
			this.MaxSuggestions.Location = new global::System.Drawing.Point(24, 112);
			this.MaxSuggestions.MaxLength = 2;
			this.MaxSuggestions.Name = "MaxSuggestions";
			this.MaxSuggestions.Size = new global::System.Drawing.Size(24, 20);
			this.MaxSuggestions.TabIndex = 3;
			this.MaxSuggestions.Text = "25";
			this.IgnoreUpperCheck.Checked = true;
			this.IgnoreUpperCheck.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.IgnoreUpperCheck.Location = new global::System.Drawing.Point(32, 48);
			this.IgnoreUpperCheck.Name = "IgnoreUpperCheck";
			this.IgnoreUpperCheck.Size = new global::System.Drawing.Size(296, 24);
			this.IgnoreUpperCheck.TabIndex = 2;
			this.IgnoreUpperCheck.Text = "Ignore Words in all &Upper Case";
			this.IgnoreDigitsCheck.Location = new global::System.Drawing.Point(32, 24);
			this.IgnoreDigitsCheck.Name = "IgnoreDigitsCheck";
			this.IgnoreDigitsCheck.Size = new global::System.Drawing.Size(296, 24);
			this.IgnoreDigitsCheck.TabIndex = 1;
			this.IgnoreDigitsCheck.Text = "Ignore Words with &Digits";
			this.dictionaryTab.Controls.Add(this.txtCopyright);
			this.dictionaryTab.Controls.Add(this.label1);
			this.dictionaryTab.Location = new global::System.Drawing.Point(4, 22);
			this.dictionaryTab.Name = "dictionaryTab";
			this.dictionaryTab.Size = new global::System.Drawing.Size(378, 158);
			this.dictionaryTab.TabIndex = 2;
			this.dictionaryTab.Text = "Dictionary";
			this.txtCopyright.Location = new global::System.Drawing.Point(8, 32);
			this.txtCopyright.Multiline = true;
			this.txtCopyright.Name = "txtCopyright";
			this.txtCopyright.ReadOnly = true;
			this.txtCopyright.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txtCopyright.Size = new global::System.Drawing.Size(360, 112);
			this.txtCopyright.TabIndex = 0;
			this.txtCopyright.Text = "";
			this.label1.Location = new global::System.Drawing.Point(8, 16);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(208, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Dictionary Copyright:";
			this.versionsTab.Controls.Add(this.assembliesListView);
			this.versionsTab.Location = new global::System.Drawing.Point(4, 22);
			this.versionsTab.Name = "versionsTab";
			this.versionsTab.Size = new global::System.Drawing.Size(378, 158);
			this.versionsTab.TabIndex = 3;
			this.versionsTab.Text = "Versions";
			this.assembliesListView.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.assemblyColumnHeader,
				this.versionColumnHeader,
				this.dateColumnHeader
			});
			this.assembliesListView.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.assembliesListView.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.assembliesListView.Location = new global::System.Drawing.Point(0, 0);
			this.assembliesListView.Name = "assembliesListView";
			this.assembliesListView.Size = new global::System.Drawing.Size(378, 158);
			this.assembliesListView.TabIndex = 5;
			this.assembliesListView.View = global::System.Windows.Forms.View.Details;
			this.assemblyColumnHeader.Text = "Module";
			this.assemblyColumnHeader.Width = 176;
			this.versionColumnHeader.Text = "Version";
			this.versionColumnHeader.Width = 92;
			this.dateColumnHeader.Text = "Date";
			this.dateColumnHeader.Width = 87;
			this.aboutTab.Controls.Add(this.linkWebSite);
			this.aboutTab.Controls.Add(this.lblCopyright);
			this.aboutTab.Controls.Add(this.lblDescription);
			this.aboutTab.Controls.Add(this.lblVersion);
			this.aboutTab.Controls.Add(this.lblTitle);
			this.aboutTab.Controls.Add(this.pbIcon);
			this.aboutTab.Location = new global::System.Drawing.Point(4, 22);
			this.aboutTab.Name = "aboutTab";
			this.aboutTab.Size = new global::System.Drawing.Size(378, 158);
			this.aboutTab.TabIndex = 4;
			this.aboutTab.Text = "About";
			this.linkWebSite.Location = new global::System.Drawing.Point(64, 128);
			this.linkWebSite.Name = "linkWebSite";
			this.linkWebSite.Size = new global::System.Drawing.Size(296, 23);
			this.linkWebSite.TabIndex = 16;
			this.linkWebSite.TabStop = true;
			this.linkWebSite.Text = "http://www.loresoft.com";
			this.linkWebSite.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkWebSite_LinkClicked);
			this.lblCopyright.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.lblCopyright.Location = new global::System.Drawing.Point(64, 64);
			this.lblCopyright.Name = "lblCopyright";
			this.lblCopyright.Size = new global::System.Drawing.Size(296, 23);
			this.lblCopyright.TabIndex = 12;
			this.lblCopyright.Text = "Application Copyright";
			this.lblDescription.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.lblDescription.Location = new global::System.Drawing.Point(64, 88);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new global::System.Drawing.Size(296, 40);
			this.lblDescription.TabIndex = 11;
			this.lblDescription.Text = "Application Description";
			this.lblVersion.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.lblVersion.Location = new global::System.Drawing.Point(64, 40);
			this.lblVersion.Name = "lblVersion";
			this.lblVersion.Size = new global::System.Drawing.Size(296, 23);
			this.lblVersion.TabIndex = 10;
			this.lblVersion.Text = "Application Version";
			this.lblTitle.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.lblTitle.Location = new global::System.Drawing.Point(64, 16);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new global::System.Drawing.Size(296, 24);
			this.lblTitle.TabIndex = 9;
			this.lblTitle.Text = "Application Title";
			this.pbIcon.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.pbIcon.Location = new global::System.Drawing.Point(16, 16);
			this.pbIcon.Name = "pbIcon";
			this.pbIcon.Size = new global::System.Drawing.Size(32, 32);
			this.pbIcon.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbIcon.TabIndex = 15;
			this.pbIcon.TabStop = false;
			this.OkButton.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.OkButton.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.OkButton.Location = new global::System.Drawing.Point(226, 200);
			this.OkButton.Name = "OkButton";
			this.OkButton.TabIndex = 6;
			this.OkButton.Text = "&OK";
			this.OkButton.Click += new global::System.EventHandler(this.OkButton_Click);
			this.CancelBtn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.CancelBtn.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.CancelBtn.Location = new global::System.Drawing.Point(314, 200);
			this.CancelBtn.Name = "CancelBtn";
			this.CancelBtn.TabIndex = 7;
			this.CancelBtn.Text = "&Cancel";
			base.AcceptButton = this.OkButton;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.CancelButton = this.CancelBtn;
			base.ClientSize = new global::System.Drawing.Size(402, 232);
			base.Controls.Add(this.CancelBtn);
			base.Controls.Add(this.OkButton);
			base.Controls.Add(this.optionsTabControl);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "OptionForm";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Options";
			base.Load += new global::System.EventHandler(this.OptionForm_Load);
			this.optionsTabControl.ResumeLayout(false);
			this.generalTab.ResumeLayout(false);
			this.dictionaryTab.ResumeLayout(false);
			this.versionsTab.ResumeLayout(false);
			this.aboutTab.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000061 RID: 97
		private global::System.Windows.Forms.TabPage aboutTab;

		// Token: 0x04000062 RID: 98
		private global::System.Windows.Forms.ListView assembliesListView;

		// Token: 0x04000063 RID: 99
		private global::System.Windows.Forms.ColumnHeader assemblyColumnHeader;

		// Token: 0x04000064 RID: 100
		private global::System.Windows.Forms.Button CancelBtn;

		// Token: 0x04000065 RID: 101
		private global::System.ComponentModel.Container components = null;

		// Token: 0x04000066 RID: 102
		private global::System.Windows.Forms.ColumnHeader dateColumnHeader;

		// Token: 0x04000067 RID: 103
		private global::System.Windows.Forms.TabPage dictionaryTab;

		// Token: 0x04000068 RID: 104
		private global::System.Windows.Forms.TabPage generalTab;

		// Token: 0x04000069 RID: 105
		private global::System.Windows.Forms.CheckBox IgnoreDigitsCheck;

		// Token: 0x0400006A RID: 106
		private global::System.Windows.Forms.CheckBox IgnoreUpperCheck;

		// Token: 0x0400006B RID: 107
		private global::System.Windows.Forms.Label lblCopyright;

		// Token: 0x0400006C RID: 108
		private global::System.Windows.Forms.Label lblDescription;

		// Token: 0x0400006D RID: 109
		private global::System.Windows.Forms.Label lbllabel1;

		// Token: 0x0400006E RID: 110
		private global::System.Windows.Forms.Label lblTitle;

		// Token: 0x0400006F RID: 111
		private global::System.Windows.Forms.Label lblVersion;

		// Token: 0x04000070 RID: 112
		private global::System.Windows.Forms.TextBox MaxSuggestions;

		// Token: 0x04000071 RID: 113
		private global::System.Windows.Forms.Button OkButton;

		// Token: 0x04000072 RID: 114
		private global::System.Windows.Forms.TabControl optionsTabControl;

		// Token: 0x04000073 RID: 115
		private global::System.Windows.Forms.PictureBox pbIcon;

		// Token: 0x04000075 RID: 117
		private global::System.Windows.Forms.ColumnHeader versionColumnHeader;

		// Token: 0x04000076 RID: 118
		private global::System.Windows.Forms.TabPage versionsTab;

		// Token: 0x04000077 RID: 119
		private global::System.Windows.Forms.TextBox txtCopyright;

		// Token: 0x04000078 RID: 120
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000079 RID: 121
		private global::System.Windows.Forms.LinkLabel linkWebSite;

		// Token: 0x0400007A RID: 122
		private global::System.Windows.Forms.CheckBox IgnoreHtmlCheck;
	}
}
