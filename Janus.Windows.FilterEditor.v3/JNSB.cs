using System;
using System.Collections;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x0200000F RID: 15
	internal class JNSB : IComparer
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00005D80 File Offset: 0x00003F80
		internal JNSB()
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005D88 File Offset: 0x00003F88
		public int Compare(object x, object y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			UICommand uicommand = (UICommand)x;
			UICommand uicommand2 = (UICommand)y;
			return string.Compare(uicommand.Text, uicommand2.Text);
		}
	}
}
