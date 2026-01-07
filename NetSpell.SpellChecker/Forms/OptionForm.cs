using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace NetSpell.SpellChecker.Forms
{
	// Token: 0x0200001A RID: 26
	internal partial class OptionForm : Form
	{
		// Token: 0x0600013F RID: 319 RVA: 0x00007488 File Offset: 0x00006488
		public OptionForm(ref Spelling spell)
		{
			this.SpellChecker = spell;
			this.InitializeComponent();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000074B0 File Offset: 0x000064B0
		private void OkButton_Click(object sender, EventArgs e)
		{
			this.SpellChecker.IgnoreWordsWithDigits = this.IgnoreDigitsCheck.Checked;
			this.SpellChecker.IgnoreAllCapsWords = this.IgnoreUpperCheck.Checked;
			this.SpellChecker.IgnoreHtml = this.IgnoreHtmlCheck.Checked;
			this.SpellChecker.MaxSuggestions = int.Parse(this.MaxSuggestions.Text, CultureInfo.CurrentUICulture);
			base.Close();
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007528 File Offset: 0x00006528
		private void OptionForm_Load(object sender, EventArgs e)
		{
			this.IgnoreDigitsCheck.Checked = this.SpellChecker.IgnoreWordsWithDigits;
			this.IgnoreUpperCheck.Checked = this.SpellChecker.IgnoreAllCapsWords;
			this.IgnoreHtmlCheck.Checked = this.SpellChecker.IgnoreHtml;
			this.MaxSuggestions.Text = this.SpellChecker.MaxSuggestions.ToString(CultureInfo.CurrentUICulture);
			this.txtCopyright.Text = this.SpellChecker.Dictionary.Copyright;
			this.pbIcon.Image = base.Owner.Icon.ToBitmap();
			AssemblyInfo assemblyInfo = new AssemblyInfo(typeof(OptionForm));
			this.lblTitle.Text = assemblyInfo.Title;
			this.lblVersion.Text = string.Format("Version {0}", assemblyInfo.Version);
			this.lblCopyright.Text = assemblyInfo.Copyright;
			this.lblDescription.Text = assemblyInfo.Description;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in Process.GetCurrentProcess().Modules)
			{
				ProcessModule processModule = (ProcessModule)obj;
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.Text = processModule.ModuleName;
				FileVersionInfo fileVersionInfo = processModule.FileVersionInfo;
				string text = string.Format("{0}.{1}.{2}.{3}", new object[]
				{
					fileVersionInfo.FileMajorPart,
					fileVersionInfo.FileMinorPart,
					fileVersionInfo.FileBuildPart,
					fileVersionInfo.FilePrivatePart
				});
				listViewItem.SubItems.Add(text);
				string text2 = File.GetLastWriteTime(processModule.FileName).ToString("MMM dd, yyyy", CultureInfo.CurrentUICulture);
				listViewItem.SubItems.Add(text2);
				this.assembliesListView.Items.Add(listViewItem);
				if (processModule.ModuleName.ToLower().StartsWith("netspell"))
				{
					arrayList.Add(listViewItem);
				}
			}
			for (int i = arrayList.Count; i > 0; i--)
			{
				ListViewItem item = (ListViewItem)arrayList[i - 1];
				this.assembliesListView.Items.Remove(item);
				this.assembliesListView.Items.Insert(0, item);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00008490 File Offset: 0x00007490
		private void linkWebSite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("http://www.loresoft.com");
		}

		// Token: 0x04000074 RID: 116
		private Spelling SpellChecker;
	}
}
