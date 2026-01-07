using System;
using System.Collections;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000F7 RID: 247
	internal class JNSCU : IComparer
	{
		// Token: 0x06001A33 RID: 6707 RVA: 0x000A9377 File Offset: 0x000A7577
		internal JNSCU()
		{
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000A9380 File Offset: 0x000A7580
		public int Compare(object x, object y)
		{
			if (!(x is UIComboBoxItem) || !(y is UIComboBoxItem))
			{
				throw new InvalidOperationException();
			}
			string text = ((UIComboBoxItem)x).Text;
			string text2 = ((UIComboBoxItem)y).Text;
			return text.CompareTo(text2);
		}
	}
}
