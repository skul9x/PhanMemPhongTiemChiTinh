using System;
using System.Collections;
using System.Collections.Specialized;

namespace Aspose.Words.Fonts
{
	// Token: 0x02000053 RID: 83
	public class FontInfoCollection : IEnumerable
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x0000D29C File Offset: 0x0000B49C
		internal FontInfoCollection()
		{
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000D2BC File Offset: 0x0000B4BC
		internal int m000c0e(string p0)
		{
			object obj = this.f0015d0[p0];
			if (obj != null)
			{
				return (int)obj;
			}
			return this.m000063(new FontInfo(p0));
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0000D2EC File Offset: 0x0000B4EC
		internal string m000acb(int p0)
		{
			if (this.f0001e8.Count == 0)
			{
				this.m000063(new FontInfo("Times New Roman"));
			}
			if (p0 < 0)
			{
				p0 = 0;
			}
			else if (p0 >= this.f0001e8.Count)
			{
				p0 = this.f0001e8.Count - 1;
			}
			return this[p0].Name;
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0000D34C File Offset: 0x0000B54C
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x1700021A RID: 538
		public FontInfo this[string name]
		{
			get
			{
				object obj = this.f0015d0[name];
				if (obj == null)
				{
					return null;
				}
				return this[(int)obj];
			}
		}

		// Token: 0x1700021B RID: 539
		public FontInfo this[int index]
		{
			get
			{
				return (FontInfo)this.f0001e8[index];
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000D39C File Offset: 0x0000B59C
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.GetEnumerator();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0000D3AC File Offset: 0x0000B5AC
		internal int m000063(FontInfo p0)
		{
			int num = this.f0001e8.Add(p0);
			this.f0015d0[p0.Name] = num;
			return num;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		public bool Contains(string name)
		{
			return this.f0015d0.Contains(name);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		internal void m000064()
		{
			this.f0001e8.Clear();
			this.f0015d0.Clear();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0000D408 File Offset: 0x0000B608
		internal FontInfoCollection m0000f3()
		{
			FontInfoCollection fontInfoCollection = new FontInfoCollection();
			foreach (object obj in this)
			{
				FontInfo fontInfo = (FontInfo)obj;
				fontInfoCollection.m000063(fontInfo.m0000f3());
			}
			return fontInfoCollection;
		}

		// Token: 0x0400032D RID: 813
		private readonly ArrayList f0001e8 = new ArrayList();

		// Token: 0x0400032E RID: 814
		private readonly Hashtable f0015d0 = CollectionsUtil.CreateCaseInsensitiveHashtable();
	}
}
