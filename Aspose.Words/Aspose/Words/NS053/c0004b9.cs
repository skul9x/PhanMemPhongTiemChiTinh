using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS053
{
	// Token: 0x02000442 RID: 1090
	[DefaultMember("Item")]
	internal class c0004b9 : ArrayList
	{
		// Token: 0x0600273F RID: 10047 RVA: 0x000DAD50 File Offset: 0x000D8F50
		internal int m000c7d(int p0)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this.get_p000013(i).f000012 == p0)
				{
					return this.get_p000013(i).f0000e0;
				}
			}
			return -1;
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x000DAD8C File Offset: 0x000D8F8C
		// (set) Token: 0x06002741 RID: 10049 RVA: 0x000DAD9C File Offset: 0x000D8F9C
		internal c0004b7 p000013
		{
			get
			{
				return base[p0] as c0004b7;
			}
			set
			{
				base[p0] = value;
			}
		}
	}
}
