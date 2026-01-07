namespace NetSpell.SpellChecker.Forms
{
	// Token: 0x02000011 RID: 17
	public partial class SuggestionForm : global::System.Windows.Forms.Form
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00005A40 File Offset: 0x00004A40
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005A6C File Offset: 0x00004A6C
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resourceManager = new global::System.Resources.ResourceManager(typeof(global::NetSpell.SpellChecker.Forms.SuggestionForm));
			this.SuggestionList = new global::System.Windows.Forms.ListBox();
			this.ReplacementWord = new global::System.Windows.Forms.TextBox();
			this.ReplaceLabel = new global::System.Windows.Forms.Label();
			this.SuggestionsLabel = new global::System.Windows.Forms.Label();
			this.IgnoreButton = new global::System.Windows.Forms.Button();
			this.ReplaceButton = new global::System.Windows.Forms.Button();
			this.ReplaceAllButton = new global::System.Windows.Forms.Button();
			this.IgnoreAllButton = new global::System.Windows.Forms.Button();
			this.CancelBtn = new global::System.Windows.Forms.Button();
			this.TextBeingChecked = new global::System.Windows.Forms.RichTextBox();
			this.TextLabel = new global::System.Windows.Forms.Label();
			this.spellStatus = new global::System.Windows.Forms.StatusBar();
			this.statusPaneWord = new global::System.Windows.Forms.StatusBarPanel();
			this.statusPaneCount = new global::System.Windows.Forms.StatusBarPanel();
			this.statusPaneIndex = new global::System.Windows.Forms.StatusBarPanel();
			this.OptionsButton = new global::System.Windows.Forms.Button();
			this.AddButton = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.statusPaneWord).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.statusPaneCount).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.statusPaneIndex).BeginInit();
			base.SuspendLayout();
			this.SuggestionList.Location = new global::System.Drawing.Point(8, 176);
			this.SuggestionList.Name = "SuggestionList";
			this.SuggestionList.Size = new global::System.Drawing.Size(336, 95);
			this.SuggestionList.TabIndex = 4;
			this.SuggestionList.DoubleClick += new global::System.EventHandler(this.SuggestionList_DoubleClick);
			this.SuggestionList.SelectedIndexChanged += new global::System.EventHandler(this.SuggestionList_SelectedIndexChanged);
			this.ReplacementWord.Location = new global::System.Drawing.Point(8, 128);
			this.ReplacementWord.Name = "ReplacementWord";
			this.ReplacementWord.Size = new global::System.Drawing.Size(336, 20);
			this.ReplacementWord.TabIndex = 2;
			this.ReplacementWord.Text = "";
			this.ReplaceLabel.AutoSize = true;
			this.ReplaceLabel.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.ReplaceLabel.Location = new global::System.Drawing.Point(8, 112);
			this.ReplaceLabel.Name = "ReplaceLabel";
			this.ReplaceLabel.Size = new global::System.Drawing.Size(72, 16);
			this.ReplaceLabel.TabIndex = 1;
			this.ReplaceLabel.Text = "Replace &with:";
			this.SuggestionsLabel.AutoSize = true;
			this.SuggestionsLabel.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.SuggestionsLabel.Location = new global::System.Drawing.Point(8, 160);
			this.SuggestionsLabel.Name = "SuggestionsLabel";
			this.SuggestionsLabel.Size = new global::System.Drawing.Size(70, 16);
			this.SuggestionsLabel.TabIndex = 3;
			this.SuggestionsLabel.Text = "S&uggestions:";
			this.IgnoreButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.IgnoreButton.Location = new global::System.Drawing.Point(360, 24);
			this.IgnoreButton.Name = "IgnoreButton";
			this.IgnoreButton.TabIndex = 5;
			this.IgnoreButton.Text = "&Ignore";
			this.IgnoreButton.Click += new global::System.EventHandler(this.IgnoreButton_Click);
			this.ReplaceButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.ReplaceButton.Location = new global::System.Drawing.Point(360, 136);
			this.ReplaceButton.Name = "ReplaceButton";
			this.ReplaceButton.TabIndex = 8;
			this.ReplaceButton.Text = "&Replace";
			this.ReplaceButton.Click += new global::System.EventHandler(this.ReplaceButton_Click);
			this.ReplaceAllButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.ReplaceAllButton.Location = new global::System.Drawing.Point(360, 168);
			this.ReplaceAllButton.Name = "ReplaceAllButton";
			this.ReplaceAllButton.TabIndex = 9;
			this.ReplaceAllButton.Text = "Replace A&ll";
			this.ReplaceAllButton.Click += new global::System.EventHandler(this.ReplaceAllButton_Click);
			this.IgnoreAllButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.IgnoreAllButton.Location = new global::System.Drawing.Point(360, 56);
			this.IgnoreAllButton.Name = "IgnoreAllButton";
			this.IgnoreAllButton.TabIndex = 6;
			this.IgnoreAllButton.Text = "I&gnore All";
			this.IgnoreAllButton.Click += new global::System.EventHandler(this.IgnoreAllButton_Click);
			this.CancelBtn.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.CancelBtn.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.CancelBtn.Location = new global::System.Drawing.Point(360, 248);
			this.CancelBtn.Name = "CancelBtn";
			this.CancelBtn.TabIndex = 11;
			this.CancelBtn.Text = "&Cancel";
			this.CancelBtn.Click += new global::System.EventHandler(this.CancelBtn_Click);
			this.TextBeingChecked.BackColor = global::System.Drawing.SystemColors.Window;
			this.TextBeingChecked.DetectUrls = false;
			this.TextBeingChecked.Location = new global::System.Drawing.Point(8, 24);
			this.TextBeingChecked.Name = "TextBeingChecked";
			this.TextBeingChecked.ReadOnly = true;
			this.TextBeingChecked.Size = new global::System.Drawing.Size(336, 72);
			this.TextBeingChecked.TabIndex = 1;
			this.TextBeingChecked.TabStop = false;
			this.TextBeingChecked.Text = "";
			this.TextLabel.AutoSize = true;
			this.TextLabel.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.TextLabel.Location = new global::System.Drawing.Point(8, 8);
			this.TextLabel.Name = "TextLabel";
			this.TextLabel.Size = new global::System.Drawing.Size(109, 16);
			this.TextLabel.TabIndex = 0;
			this.TextLabel.Text = "Text Being Checked:";
			this.spellStatus.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.spellStatus.Location = new global::System.Drawing.Point(0, 288);
			this.spellStatus.Name = "spellStatus";
			this.spellStatus.Panels.AddRange(new global::System.Windows.Forms.StatusBarPanel[]
			{
				this.statusPaneWord,
				this.statusPaneCount,
				this.statusPaneIndex
			});
			this.spellStatus.ShowPanels = true;
			this.spellStatus.Size = new global::System.Drawing.Size(450, 16);
			this.spellStatus.TabIndex = 14;
			this.statusPaneWord.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.statusPaneWord.Width = 254;
			this.statusPaneCount.Text = "Word: 0 of 0";
			this.statusPaneIndex.Text = "Index: 0";
			this.statusPaneIndex.Width = 80;
			this.OptionsButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.OptionsButton.Location = new global::System.Drawing.Point(360, 208);
			this.OptionsButton.Name = "OptionsButton";
			this.OptionsButton.TabIndex = 10;
			this.OptionsButton.Text = "&Options";
			this.OptionsButton.Click += new global::System.EventHandler(this.OptionsButton_Click);
			this.AddButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.AddButton.Location = new global::System.Drawing.Point(360, 96);
			this.AddButton.Name = "AddButton";
			this.AddButton.TabIndex = 7;
			this.AddButton.Text = "&Add";
			this.AddButton.Click += new global::System.EventHandler(this.AddButton_Click);
			base.AcceptButton = this.IgnoreButton;
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.CancelButton = this.CancelBtn;
			base.ClientSize = new global::System.Drawing.Size(450, 304);
			base.Controls.Add(this.AddButton);
			base.Controls.Add(this.OptionsButton);
			base.Controls.Add(this.spellStatus);
			base.Controls.Add(this.TextLabel);
			base.Controls.Add(this.SuggestionsLabel);
			base.Controls.Add(this.ReplaceLabel);
			base.Controls.Add(this.ReplacementWord);
			base.Controls.Add(this.TextBeingChecked);
			base.Controls.Add(this.CancelBtn);
			base.Controls.Add(this.ReplaceAllButton);
			base.Controls.Add(this.IgnoreAllButton);
			base.Controls.Add(this.ReplaceButton);
			base.Controls.Add(this.IgnoreButton);
			base.Controls.Add(this.SuggestionList);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Icon = (global::System.Drawing.Icon)resourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "SpellingForm";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Spell Check";
			base.Closing += new global::System.ComponentModel.CancelEventHandler(this.SpellingForm_Closing);
			base.Load += new global::System.EventHandler(this.SpellingForm_Load);
			((global::System.ComponentModel.ISupportInitialize)this.statusPaneWord).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.statusPaneCount).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.statusPaneIndex).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.Button AddButton;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.Button CancelBtn;

		// Token: 0x0400003B RID: 59
		private global::System.ComponentModel.Container components = null;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.Button IgnoreAllButton;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.Button IgnoreButton;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.Button OptionsButton;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.Button ReplaceAllButton;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.Button ReplaceButton;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.Label ReplaceLabel;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.TextBox ReplacementWord;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.StatusBar spellStatus;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.StatusBarPanel statusPaneCount;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.StatusBarPanel statusPaneIndex;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.StatusBarPanel statusPaneWord;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.ListBox SuggestionList;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.Label SuggestionsLabel;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.RichTextBox TextBeingChecked;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.Label TextLabel;
	}
}
