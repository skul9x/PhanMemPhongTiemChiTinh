using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x0200001B RID: 27
	internal partial class DesignTimeForm : Form
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00006A30 File Offset: 0x00005A30
		public DesignTimeForm()
		{
			base.HelpButton = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.ShowInTaskbar = false;
			base.AutoScaleMode = AutoScaleMode.Font;
			base.StartPosition = FormStartPosition.CenterParent;
			base.ShowIcon = false;
			base.HelpButtonClicked += this.OnHelpButtonClicked;
			base.HelpRequested += this.OnHelpRequested;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00006AB0 File Offset: 0x00005AB0
		protected virtual string HelpKeyword
		{
			get
			{
				return this.m_HelpKeyword;
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006AC8 File Offset: 0x00005AC8
		private void ShowHelp()
		{
			if (this.HelpKeyword != null && !(this.HelpKeyword == ""))
			{
				IHelpService helpService = (IHelpService)this.GetService(typeof(IHelpService));
				if (helpService != null)
				{
					helpService.ShowHelpFromKeyword(this.HelpKeyword);
				}
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00006B27 File Offset: 0x00005B27
		private void OnHelpButtonClicked(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
			this.ShowHelp();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006B39 File Offset: 0x00005B39
		private void OnHelpRequested(object sender, HelpEventArgs hlpevent)
		{
			this.ShowHelp();
		}

		// Token: 0x04000138 RID: 312
		private string m_HelpKeyword = string.Empty;
	}
}
