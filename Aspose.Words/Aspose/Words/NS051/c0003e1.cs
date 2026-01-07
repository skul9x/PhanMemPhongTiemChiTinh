using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS051
{
	// Token: 0x02000437 RID: 1079
	[DefaultMember("Item")]
	internal class c0003e1 : IEnumerable
	{
		// Token: 0x0600270A RID: 9994 RVA: 0x000D9D98 File Offset: 0x000D7F98
		internal c0003e1(c0003d3 ownernode)
		{
			this.f001524 = ownernode;
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000D9DC0 File Offset: 0x000D7FC0
		internal c0003da m0001d8(c0003da p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newAttribute");
			}
			this.f00152b[p0.p0000a1] = p0;
			p0.f001524 = this.f001524;
			this.f0001e6.Add(p0);
			this.f001524.f0014e8 = true;
			this.f001524.f0014e9 = true;
			return p0;
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000D9E20 File Offset: 0x000D8020
		internal c0003da m0001d8(string p0)
		{
			c0003da p = this.f001524.f0014d8.m000b9d(p0);
			return this.m0001d8(p);
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000D9E48 File Offset: 0x000D8048
		internal c0003da m0001d8(string p0, string p1)
		{
			c0003da p2 = this.f001524.f0014d8.m000b9d(p0, p1);
			return this.m0001d8(p2);
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x000D9E70 File Offset: 0x000D8070
		internal c0003da m000bb6(c0003da p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("newAttribute");
			}
			this.f00152b[p0.p0000a1] = p0;
			p0.f001524 = this.f001524;
			this.f0001e6.Insert(0, p0);
			this.f001524.f0014e8 = true;
			this.f001524.f0014e9 = true;
			return p0;
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x000D9ED0 File Offset: 0x000D80D0
		internal void m000070(int p0)
		{
			c0003da c0003da = (c0003da)this.f0001e6[p0];
			this.f00152b.Remove(c0003da.p0000a1);
			this.f0001e6.RemoveAt(p0);
			this.f001524.f0014e8 = true;
			this.f001524.f0014e9 = true;
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000D9F24 File Offset: 0x000D8124
		internal void m000071(c0003da p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("attribute");
			}
			int num = this.m000bb8(p0);
			if (num == -1)
			{
				throw new IndexOutOfRangeException();
			}
			this.m000070(num);
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000D9F58 File Offset: 0x000D8158
		internal void m000071(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			string b = p0.ToLower();
			for (int i = 0; i < this.f0001e6.Count; i++)
			{
				c0003da c0003da = (c0003da)this.f0001e6[i];
				if (c0003da.p0000a1 == b)
				{
					this.m000070(i);
				}
			}
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000D9FB8 File Offset: 0x000D81B8
		internal void m000b85()
		{
			this.f00152b.Clear();
			this.f0001e6.Clear();
			this.f001524.f0014e8 = true;
			this.f001524.f0014e9 = true;
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x000D9FE8 File Offset: 0x000D81E8
		internal int p000006
		{
			get
			{
				return this.f0001e6.Count;
			}
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x000D9FF8 File Offset: 0x000D81F8
		internal int m000bb8(c0003da p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("attribute");
			}
			for (int i = 0; i < this.f0001e6.Count; i++)
			{
				if ((c0003da)this.f0001e6[i] == p0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000DA040 File Offset: 0x000D8240
		internal int m000bb8(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			string b = p0.ToLower();
			for (int i = 0; i < this.f0001e6.Count; i++)
			{
				if (((c0003da)this.f0001e6[i]).p0000a1 == b)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06002716 RID: 10006 RVA: 0x000DA09C File Offset: 0x000D829C
		internal c0003da p000013
		{
			get
			{
				if (p0 == null)
				{
					throw new ArgumentNullException("name");
				}
				return this.f00152b[p0.ToLower()] as c0003da;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06002717 RID: 10007 RVA: 0x000DA0C4 File Offset: 0x000D82C4
		internal c0003da p000013
		{
			get
			{
				return this.f0001e6[p0] as c0003da;
			}
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x000DA0D8 File Offset: 0x000D82D8
		internal void m000064()
		{
			this.f00152b.Clear();
			this.f0001e6.Clear();
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x000DA0F0 File Offset: 0x000D82F0
		public IEnumerator GetEnumerator()
		{
			return new c0003e1.c0003e2(this.f0001e6);
		}

		// Token: 0x04002030 RID: 8240
		internal Hashtable f00152b = new Hashtable();

		// Token: 0x04002031 RID: 8241
		private ArrayList f0001e6 = new ArrayList();

		// Token: 0x04002032 RID: 8242
		private c0003d3 f001524;

		// Token: 0x02000438 RID: 1080
		internal class c0003e2 : IEnumerator
		{
			// Token: 0x0600271A RID: 10010 RVA: 0x000DA100 File Offset: 0x000D8300
			internal c0003e2(ArrayList items)
			{
				this.f0001e6 = items;
				this.f0014f8 = -1;
			}

			// Token: 0x0600271B RID: 10011 RVA: 0x000DA118 File Offset: 0x000D8318
			public void Reset()
			{
				this.f0014f8 = -1;
			}

			// Token: 0x0600271C RID: 10012 RVA: 0x000DA124 File Offset: 0x000D8324
			public bool MoveNext()
			{
				this.f0014f8++;
				return this.f0014f8 < this.f0001e6.Count;
			}

			// Token: 0x1700086D RID: 2157
			// (get) Token: 0x0600271D RID: 10013 RVA: 0x000DA148 File Offset: 0x000D8348
			internal c0003da Current
			{
				get
				{
					return (c0003da)this.f0001e6[this.f0014f8];
				}
			}

			// Token: 0x1700086E RID: 2158
			// (get) Token: 0x0600271E RID: 10014 RVA: 0x000DA160 File Offset: 0x000D8360
			object IEnumerator.p000203
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04002033 RID: 8243
			private int f0014f8;

			// Token: 0x04002034 RID: 8244
			private ArrayList f0001e6;
		}
	}
}
