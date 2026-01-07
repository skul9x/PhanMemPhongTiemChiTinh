using System;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200002A RID: 42
	public partial class CommonForm : Form
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x00010E3C File Offset: 0x0000FE3C
		public CommonForm()
		{
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00010E58 File Offset: 0x0000FE58
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.m_fontMessage == null)
			{
				this.m_fontMessage = SharedUtils.GetSystemStatusFont(SharedUtils.NonClientMetricsFontType.MessageFont);
				this.Font = this.m_fontMessage;
			}
		}
	}
}
