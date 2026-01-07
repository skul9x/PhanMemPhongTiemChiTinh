using System;
using System.Collections;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000155 RID: 341
	internal class JNSBF : IComparer
	{
		// Token: 0x06001D38 RID: 7480 RVA: 0x000B8362 File Offset: 0x000B6562
		internal JNSBF()
		{
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x000B836C File Offset: 0x000B656C
		public int Compare(object x, object y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			JNSBE jnsbe = (JNSBE)x;
			JNSBE jnsbe2 = (JNSBE)y;
			int a = jnsbe.a;
			int a2 = jnsbe2.a;
			return a.CompareTo(a2);
		}
	}
}
