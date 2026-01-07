using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000070 RID: 112
	internal class JNSJ : IComparer
	{
		// Token: 0x0600083C RID: 2108 RVA: 0x00017030 File Offset: 0x00016030
		internal JNSJ()
		{
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00017038 File Offset: 0x00016038
		int IComparer.Compare(object x, object y)
		{
			JNSI jnsi = x as JNSI;
			JNSI jnsi2 = y as JNSI;
			if (jnsi != null && jnsi2 != null)
			{
				return jnsi.a().CompareTo(jnsi2.a());
			}
			return 0;
		}
	}
}
