using System;
using System.Collections;

namespace Castle.Core.Internal
{
	// Token: 0x02000018 RID: 24
	internal class TimestampSet
	{
		// Token: 0x06000046 RID: 70 RVA: 0x000023CC File Offset: 0x000013CC
		public void Register(IVertex item, int time)
		{
			this.items[item] = time;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000023E0 File Offset: 0x000013E0
		public int TimeOf(IVertex item)
		{
			return (int)this.items[item];
		}

		// Token: 0x04000016 RID: 22
		private Hashtable items = new Hashtable();
	}
}
