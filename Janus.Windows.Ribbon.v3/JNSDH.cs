using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200009E RID: 158
	internal class JNSDH : IComparer
	{
		// Token: 0x06000DA2 RID: 3490 RVA: 0x00059E86 File Offset: 0x00058086
		internal JNSDH()
		{
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00059E90 File Offset: 0x00058090
		public int Compare(object x, object y)
		{
			if (!(x is JNSD) || !(y is JNSD))
			{
				throw new InvalidOperationException();
			}
			JNSD jnsd = (JNSD)x;
			JNSD jnsd2 = (JNSD)y;
			if (jnsd.CommandType == CommandType.Gallery && jnsd2.CommandType != CommandType.Gallery)
			{
				return 1;
			}
			if (jnsd2.CommandType == CommandType.Gallery && jnsd.CommandType != CommandType.Gallery)
			{
				return -1;
			}
			return jnsd.a().CompareTo(jnsd2.a());
		}
	}
}
