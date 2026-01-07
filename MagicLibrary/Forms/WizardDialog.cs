using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Forms
{
	// Token: 0x0200007F RID: 127
	public partial class WizardDialog : Form
	{
		// Token: 0x060006F4 RID: 1780 RVA: 0x000236A8 File Offset: 0x000226A8
		public WizardDialog()
		{
			this.InitializeComponent();
			this.ResetTitleMode();
			this.wizardControl.WizardPages.Cleared += this.OnPagesCleared;
			this.wizardControl.WizardPages.Inserted += this.OnPagesChanged;
			this.wizardControl.WizardPages.Removed += this.OnPagesChanged;
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00023940 File Offset: 0x00022940
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00023957 File Offset: 0x00022957
		public new string Text
		{
			get
			{
				return this._cachedTitle;
			}
			set
			{
				this._cachedTitle = value;
				this.ApplyTitleMode();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00023968 File Offset: 0x00022968
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x0002397F File Offset: 0x0002297F
		[Category("Wizard")]
		[DefaultValue(typeof(WizardDialog.TitleModes), "WizardPageCaptionTitle")]
		[Description("Determine how the title is automatically defined")]
		public WizardDialog.TitleModes TitleMode
		{
			get
			{
				return this._titleMode;
			}
			set
			{
				if (this._titleMode != value)
				{
					this._titleMode = value;
					this.ApplyTitleMode();
				}
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00023997 File Offset: 0x00022997
		public void ResetTitleMode()
		{
			this.TitleMode = WizardDialog.TitleModes.WizardPageCaptionTitle;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000239A0 File Offset: 0x000229A0
		protected virtual void ApplyTitleMode()
		{
			string text = this._cachedTitle;
			switch (this._titleMode)
			{
			case WizardDialog.TitleModes.WizardPageTitle:
				if (this.wizardControl.SelectedIndex != -1)
				{
					WizardPage wizardPage = this.wizardControl.WizardPages[this.wizardControl.SelectedIndex];
					if (text.Length > 0)
					{
						text += " - ";
					}
					text += wizardPage.Title;
				}
				break;
			case WizardDialog.TitleModes.WizardPageSubTitle:
				if (this.wizardControl.SelectedIndex != -1)
				{
					WizardPage wizardPage2 = this.wizardControl.WizardPages[this.wizardControl.SelectedIndex];
					if (text.Length > 0)
					{
						text += " - ";
					}
					text += wizardPage2.SubTitle;
				}
				break;
			case WizardDialog.TitleModes.WizardPageCaptionTitle:
				if (this.wizardControl.SelectedIndex != -1)
				{
					WizardPage wizardPage3 = this.wizardControl.WizardPages[this.wizardControl.SelectedIndex];
					if (text.Length > 0)
					{
						text += " - ";
					}
					text += wizardPage3.CaptionTitle;
				}
				break;
			case WizardDialog.TitleModes.Steps:
			{
				int selectedIndex = this.wizardControl.SelectedIndex;
				int count = this.wizardControl.WizardPages.Count;
				if (text.Length > 0)
				{
					text += " - ";
				}
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"Step ",
					(selectedIndex + 1).ToString(),
					" of ",
					count.ToString()
				});
				break;
			}
			}
			base.Text = text;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00023B56 File Offset: 0x00022B56
		protected virtual void OnPagesCleared()
		{
			this.ApplyTitleMode();
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00023B5E File Offset: 0x00022B5E
		protected virtual void OnPagesChanged(int index, object value)
		{
			this.ApplyTitleMode();
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00023B66 File Offset: 0x00022B66
		protected virtual void OnCloseClick(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00023B75 File Offset: 0x00022B75
		protected virtual void OnFinishClick(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00023B84 File Offset: 0x00022B84
		protected virtual void OnCancelClick(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00023B93 File Offset: 0x00022B93
		protected virtual void OnNextClick(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00023B96 File Offset: 0x00022B96
		protected virtual void OnBackClick(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00023B99 File Offset: 0x00022B99
		protected virtual void OnUpdateClick(object sender, EventArgs e)
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00023B9C File Offset: 0x00022B9C
		protected virtual void OnHelpClick(object sender, EventArgs e)
		{
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00023B9F File Offset: 0x00022B9F
		protected virtual void OnSelectionChanged(object sender, EventArgs e)
		{
			this.ApplyTitleMode();
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00023BA7 File Offset: 0x00022BA7
		protected virtual void OnWizardPageEnter(WizardPage wp, WizardControl wc)
		{
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00023BAA File Offset: 0x00022BAA
		protected virtual void OnWizardPageLeave(WizardPage wp, WizardControl wc)
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00023BAD File Offset: 0x00022BAD
		protected virtual void OnWizardCaptionTitleChanged(object sender, EventArgs e)
		{
			this.ApplyTitleMode();
		}

		// Token: 0x040002B8 RID: 696
		protected string _cachedTitle;

		// Token: 0x040002B9 RID: 697
		protected WizardDialog.TitleModes _titleMode;

		// Token: 0x02000080 RID: 128
		public enum TitleModes
		{
			// Token: 0x040002BD RID: 701
			None,
			// Token: 0x040002BE RID: 702
			WizardPageTitle,
			// Token: 0x040002BF RID: 703
			WizardPageSubTitle,
			// Token: 0x040002C0 RID: 704
			WizardPageCaptionTitle,
			// Token: 0x040002C1 RID: 705
			Steps
		}
	}
}
