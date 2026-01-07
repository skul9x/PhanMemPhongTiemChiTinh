using System;
using System.Collections;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000F8 RID: 248
	internal class JNSCV : IComparer
	{
		// Token: 0x06001A35 RID: 6709 RVA: 0x000A93C2 File Offset: 0x000A75C2
		internal JNSCV()
		{
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x000A93CC File Offset: 0x000A75CC
		public int Compare(object x, object y)
		{
			if (!(x is UIComboBoxItem) || !(y is UIComboBoxItem))
			{
				throw new InvalidOperationException();
			}
			int a = ((UIComboBoxItem)x).a;
			int a2 = ((UIComboBoxItem)y).a;
			return a.CompareTo(a2);
		}
	}
}
