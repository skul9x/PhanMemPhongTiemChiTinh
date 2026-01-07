using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace Aspose.Words.NS032
{
	// Token: 0x0200033D RID: 829
	[DefaultMember("Item")]
	internal class c0000dd : IEnumerable
	{
		// Token: 0x06001CDB RID: 7387 RVA: 0x000979E8 File Offset: 0x00095BE8
		public c0000dd()
		{
			this.f0001e8 = CollectionsUtil.CreateCaseInsensitiveHashtable(8);
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x000979FC File Offset: 0x00095BFC
		public int p000006
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x00097A0C File Offset: 0x00095C0C
		public void m000063(c0000de p0)
		{
			this.f0001e8.Add(p0.p0000a1, p0);
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x00097A20 File Offset: 0x00095C20
		public c0000de p000013
		{
			get
			{
				return (c0000de)this.f0001e8[p0];
			}
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x00097A34 File Offset: 0x00095C34
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.Values.GetEnumerator();
		}

		// Token: 0x0400191F RID: 6431
		private readonly Hashtable f0001e8;
	}
}
