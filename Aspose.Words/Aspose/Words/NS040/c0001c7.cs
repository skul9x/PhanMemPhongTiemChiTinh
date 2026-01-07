using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace Aspose.Words.NS040
{
	// Token: 0x02000398 RID: 920
	[DefaultMember("Item")]
	internal class c0001c7 : IEnumerable
	{
		// Token: 0x060020C6 RID: 8390 RVA: 0x000ADACC File Offset: 0x000ABCCC
		public c0001c7()
		{
			this.f0001e8 = CollectionsUtil.CreateCaseInsensitiveHashtable(8);
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x000ADAE0 File Offset: 0x000ABCE0
		public int p000006
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x000ADAF0 File Offset: 0x000ABCF0
		public void m000063(c0001f2 p0)
		{
			this.f0001e8.Add(p0.p0000a1, p0);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x000ADB04 File Offset: 0x000ABD04
		public bool m000066(string p0)
		{
			return this.f0001e8.ContainsKey(p0);
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x000ADB14 File Offset: 0x000ABD14
		public c0001f2 p000013
		{
			get
			{
				return (c0001f2)this.f0001e8[p0];
			}
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x000ADB28 File Offset: 0x000ABD28
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.f0001e8.Values.GetEnumerator();
		}

		// Token: 0x04001CAB RID: 7339
		private readonly Hashtable f0001e8;
	}
}
