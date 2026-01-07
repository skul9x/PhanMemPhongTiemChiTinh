using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS012
{
	// Token: 0x0200014B RID: 331
	[DefaultMember("Item")]
	internal class c0000ab : IEnumerable
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x000334B4 File Offset: 0x000316B4
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x000334CC File Offset: 0x000316CC
		internal c0000af p000013
		{
			get
			{
				return (c0000af)this.f0001e8[p0];
			}
			set
			{
				this.f0001e8[p0] = value;
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000334E0 File Offset: 0x000316E0
		internal c0000ab m0000f3(DocumentBase p0)
		{
			c0000ab c0000ab = (c0000ab)base.MemberwiseClone();
			c0000ab.f0001e8 = new Hashtable();
			foreach (object obj in this.f0001e8)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				c0000af c0000af = (c0000af)dictionaryEntry.Value;
				c0000af c0000af2 = (c0000af)c0000af.Clone(true);
				c0000af2.m000c36(p0);
				c0000ab.f0001e8.Add(dictionaryEntry.Key, c0000af2);
			}
			return c0000ab;
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00033584 File Offset: 0x00031784
		internal int p000006
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00033594 File Offset: 0x00031794
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.Values.GetEnumerator();
		}

		// Token: 0x04000A4E RID: 2638
		private Hashtable f0001e8 = new Hashtable();
	}
}
