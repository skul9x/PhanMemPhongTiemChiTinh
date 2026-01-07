using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.TimeLine.Internal
{
	// Token: 0x02000012 RID: 18
	[DefaultMember("Item")]
	internal class JNSB : CollectionBase
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x0001F740 File Offset: 0x0001D940
		public JNSI a()
		{
			JNSI jnsi = new JNSI();
			jnsi.a(base.List.Count);
			base.List.Add(jnsi);
			return jnsi;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001F772 File Offset: 0x0001D972
		public JNSI a(int A_1)
		{
			return (JNSI)base.List[A_1];
		}
	}
}
