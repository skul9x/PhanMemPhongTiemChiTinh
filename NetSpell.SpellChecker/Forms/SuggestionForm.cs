using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

namespace NetSpell.SpellChecker.Forms
{
	// Token: 0x02000011 RID: 17
	public partial class SuggestionForm : Form
	{
		// Token: 0x060000DD RID: 221 RVA: 0x000057C0 File Offset: 0x000047C0
		public SuggestionForm(Spelling spell)
		{
			this.SpellChecker = spell;
			this.AttachEvents();
			this.InitializeComponent();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000057F0 File Offset: 0x000047F0
		private void AddButton_Click(object sender, EventArgs e)
		{
			this.SpellChecker.Dictionary.Add(this.SpellChecker.CurrentWord);
			this.SpellChecker.SpellCheck();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005824 File Offset: 0x00004824
		private void CancelBtn_Click(object sender, EventArgs e)
		{
			base.Hide();
			if (base.Owner != null)
			{
				base.Owner.Activate();
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000584C File Offset: 0x0000484C
		private void IgnoreAllButton_Click(object sender, EventArgs e)
		{
			this.SpellChecker.IgnoreAllWord();
			this.SpellChecker.SpellCheck();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005870 File Offset: 0x00004870
		private void IgnoreButton_Click(object sender, EventArgs e)
		{
			this.SpellChecker.IgnoreWord();
			this.SpellChecker.SpellCheck();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005894 File Offset: 0x00004894
		private void OptionsButton_Click(object sender, EventArgs e)
		{
			OptionForm optionForm = new OptionForm(ref this.SpellChecker);
			optionForm.ShowDialog(this);
			if (optionForm.DialogResult == DialogResult.OK)
			{
				this.SpellChecker.SpellCheck();
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000058CC File Offset: 0x000048CC
		private void ReplaceAllButton_Click(object sender, EventArgs e)
		{
			this.SpellChecker.ReplaceAllWord(this.ReplacementWord.Text);
			this.TextBeingChecked.Text = this.SpellChecker.Text;
			this.SpellChecker.SpellCheck();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005914 File Offset: 0x00004914
		private void ReplaceButton_Click(object sender, EventArgs e)
		{
			this.SpellChecker.ReplaceWord(this.ReplacementWord.Text);
			this.TextBeingChecked.Text = this.SpellChecker.Text;
			this.SpellChecker.SpellCheck();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000595C File Offset: 0x0000495C
		private void SpellingForm_Closing(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
			base.Hide();
			if (base.Owner != null)
			{
				base.Owner.Activate();
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000598C File Offset: 0x0000498C
		private void SpellingForm_Load(object sender, EventArgs e)
		{
			this.TextBeingChecked.Text = this.SpellChecker.Text;
			this.statusPaneWord.Text = "";
			this.statusPaneCount.Text = "Word: 0 of 0";
			this.statusPaneIndex.Text = "Index: 0";
			this.SuggestionList.Items.Clear();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000059F0 File Offset: 0x000049F0
		private void SuggestionList_DoubleClick(object sender, EventArgs e)
		{
			this.ReplaceButton_Click(sender, e);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005A08 File Offset: 0x00004A08
		private void SuggestionList_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SuggestionList.SelectedIndex >= 0)
			{
				this.ReplacementWord.Text = this.SuggestionList.SelectedItem.ToString();
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006388 File Offset: 0x00005388
		private void SpellChecker_DoubledWord(object sender, SpellingEventArgs e)
		{
			this.UpdateDisplay(this.SpellChecker.Text, e.Word, e.WordIndex, e.TextIndex);
			this.IgnoreAllButton.Enabled = false;
			this.ReplaceAllButton.Enabled = false;
			this.AddButton.Enabled = false;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000063DC File Offset: 0x000053DC
		private void SpellChecker_EndOfText(object sender, EventArgs e)
		{
			this.UpdateDisplay(this.SpellChecker.Text, "", 0, 0);
			if (this.SpellChecker.AlertComplete)
			{
				MessageBox.Show(this, "Spell Check Complete.", "Spell Check", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			base.Hide();
			if (base.Owner != null)
			{
				base.Owner.Activate();
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000643C File Offset: 0x0000543C
		private void SpellChecker_MisspelledWord(object sender, SpellingEventArgs e)
		{
			this.UpdateDisplay(this.SpellChecker.Text, e.Word, e.WordIndex, e.TextIndex);
			this.IgnoreAllButton.Enabled = true;
			this.ReplaceAllButton.Enabled = true;
			this.SpellChecker.Suggest();
			this.SuggestionList.Items.AddRange((string[])this.SpellChecker.Suggestions.ToArray(typeof(string)));
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000064C0 File Offset: 0x000054C0
		private void UpdateDisplay(string text, string word, int wordIndex, int textIndex)
		{
			if (!base.Visible)
			{
				base.Show();
			}
			base.Activate();
			this.TextBeingChecked.ResetText();
			this.TextBeingChecked.SelectionColor = Color.Black;
			if (word.Length > 0)
			{
				this.TextBeingChecked.AppendText(text.Substring(0, textIndex));
				this.TextBeingChecked.SelectionColor = Color.Red;
				this.TextBeingChecked.AppendText(word);
				this.TextBeingChecked.SelectionColor = Color.Black;
				this.TextBeingChecked.AppendText(text.Substring(textIndex + word.Length));
				this.TextBeingChecked.Select(textIndex, 0);
				this.TextBeingChecked.Focus();
				this.TextBeingChecked.ScrollToCaret();
			}
			else
			{
				this.TextBeingChecked.AppendText(text);
			}
			this.statusPaneWord.Text = word;
			wordIndex++;
			this.statusPaneCount.Text = string.Format("Word: {0} of {1}", wordIndex.ToString(), this.SpellChecker.WordCount.ToString(CultureInfo.CurrentUICulture));
			this.statusPaneIndex.Text = string.Format("Index: {0}", textIndex.ToString());
			this.SuggestionList.BeginUpdate();
			this.SuggestionList.SelectedIndex = -1;
			this.SuggestionList.Items.Clear();
			this.SuggestionList.EndUpdate();
			this.ReplacementWord.Text = string.Empty;
			this.ReplacementWord.Focus();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006644 File Offset: 0x00005644
		internal void AttachEvents()
		{
			this.SpellChecker.MisspelledWord += this.SpellChecker_MisspelledWord;
			this.SpellChecker.DoubledWord += this.SpellChecker_DoubledWord;
			this.SpellChecker.EndOfText += this.SpellChecker_EndOfText;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006698 File Offset: 0x00005698
		internal void DetachEvents()
		{
			this.SpellChecker.MisspelledWord -= this.SpellChecker_MisspelledWord;
			this.SpellChecker.DoubledWord -= this.SpellChecker_DoubledWord;
			this.SpellChecker.EndOfText -= this.SpellChecker_EndOfText;
		}

		// Token: 0x04000043 RID: 67
		private Spelling SpellChecker;
	}
}
