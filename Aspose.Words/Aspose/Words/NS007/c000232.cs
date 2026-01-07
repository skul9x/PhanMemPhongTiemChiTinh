using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS003;

namespace Aspose.Words.NS007
{
	// Token: 0x020000E1 RID: 225
	[DefaultMember("Item")]
	internal class c000232 : ArrayList
	{
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x000261B0 File Offset: 0x000243B0
		internal c00022b p000013
		{
			get
			{
				return base[p0] as c00022b;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000261C0 File Offset: 0x000243C0
		internal c00022b p000199
		{
			get
			{
				return this.get_p000013(this.Count - 1);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x000261D0 File Offset: 0x000243D0
		internal int m00075f()
		{
			int num = 0;
			for (int i = 0; i < this.Count; i++)
			{
				num += this.get_p000013(i).p00018b.Length;
			}
			return num;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00026204 File Offset: 0x00024404
		internal c000094 m000760()
		{
			return this.p000199.p00018c.p000192.p00056f;
		}
	}
}
