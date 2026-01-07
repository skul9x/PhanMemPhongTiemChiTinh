using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000071 RID: 113
	internal class JNSJ : IComparer
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x0005213E File Offset: 0x0005033E
		internal JNSJ()
		{
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00052148 File Offset: 0x00050348
		public int Compare(object x, object y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			JNSBC jnsbc = (JNSBC)x;
			JNSBC jnsbc2 = (JNSBC)y;
			int num = jnsbc.c();
			int value = jnsbc2.c();
			return num.CompareTo(value);
		}
	}
}
