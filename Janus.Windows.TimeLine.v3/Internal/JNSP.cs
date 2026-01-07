using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.TimeLine.Internal
{
	// Token: 0x02000003 RID: 3
	[DefaultMember("Item")]
	internal class JNSP : CollectionBase
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00005F4C File Offset: 0x0000414C
		public void a(JNSAG A_1)
		{
			base.List.Add(A_1);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005F5B File Offset: 0x0000415B
		public JNSAG a(int A_1)
		{
			return (JNSAG)base.List[A_1];
		}
	}
}
