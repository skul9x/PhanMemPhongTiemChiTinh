using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS051
{
	// Token: 0x02000435 RID: 1077
	[DefaultMember("Item")]
	internal class c0003df : IEnumerable
	{
		// Token: 0x060026F8 RID: 9976 RVA: 0x000D98A4 File Offset: 0x000D7AA4
		internal c0003df(c0003d3 parentnode)
		{
			this.f0001e6 = new ArrayList();
			this.f0014d7 = parentnode;
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060026F9 RID: 9977 RVA: 0x000D98C0 File Offset: 0x000D7AC0
		internal int p000006
		{
			get
			{
				return this.f0001e6.Count;
			}
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000D98D0 File Offset: 0x000D7AD0
		internal void m000064()
		{
			foreach (object obj in this.f0001e6)
			{
				c0003d3 c0003d = (c0003d3)obj;
				c0003d.f0014d7 = null;
				c0003d.f0014d5 = null;
				c0003d.f0014d6 = null;
			}
			this.f0001e6.Clear();
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000D9944 File Offset: 0x000D7B44
		internal void m000071(int p0)
		{
			c0003d3 c0003d = null;
			c0003d3 c0003d2 = null;
			c0003d3 c0003d3 = (c0003d3)this.f0001e6[p0];
			if (p0 > 0)
			{
				c0003d2 = (c0003d3)this.f0001e6[p0 - 1];
			}
			if (p0 < this.f0001e6.Count - 1)
			{
				c0003d = (c0003d3)this.f0001e6[p0 + 1];
			}
			this.f0001e6.RemoveAt(p0);
			if (c0003d2 != null)
			{
				if (c0003d == c0003d2)
				{
					throw new InvalidProgramException(string.Intern("Unexpected error."));
				}
				c0003d2.f0014d5 = c0003d;
			}
			if (c0003d != null)
			{
				c0003d.f0014d6 = c0003d2;
			}
			c0003d3.f0014d6 = null;
			c0003d3.f0014d5 = null;
			c0003d3.f0014d7 = null;
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000D99F0 File Offset: 0x000D7BF0
		internal void m000060(int p0, c0003d3 p1)
		{
			c0003d3 c0003d = null;
			c0003d3 c0003d2 = null;
			c0003d3 c0003d3 = (c0003d3)this.f0001e6[p0];
			if (p0 > 0)
			{
				c0003d2 = (c0003d3)this.f0001e6[p0 - 1];
			}
			if (p0 < this.f0001e6.Count - 1)
			{
				c0003d = (c0003d3)this.f0001e6[p0 + 1];
			}
			this.f0001e6[p0] = p1;
			if (c0003d2 != null)
			{
				if (p1 == c0003d2)
				{
					throw new InvalidProgramException(string.Intern("Unexpected error."));
				}
				c0003d2.f0014d5 = p1;
			}
			if (c0003d != null)
			{
				c0003d.f0014d6 = p1;
			}
			p1.f0014d6 = c0003d2;
			if (c0003d == p1)
			{
				throw new InvalidProgramException(string.Intern("Unexpected error."));
			}
			p1.f0014d5 = c0003d;
			p1.f0014d7 = this.f0014d7;
			c0003d3.f0014d6 = null;
			c0003d3.f0014d5 = null;
			c0003d3.f0014d7 = null;
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000D9ACC File Offset: 0x000D7CCC
		internal void m00006f(int p0, c0003d3 p1)
		{
			c0003d3 c0003d = null;
			c0003d3 c0003d2 = null;
			if (p0 > 0)
			{
				c0003d2 = (c0003d3)this.f0001e6[p0 - 1];
			}
			if (p0 < this.f0001e6.Count)
			{
				c0003d = (c0003d3)this.f0001e6[p0];
			}
			this.f0001e6.Insert(p0, p1);
			if (c0003d2 != null)
			{
				if (p1 == c0003d2)
				{
					throw new InvalidProgramException(string.Intern("Unexpected error."));
				}
				c0003d2.f0014d5 = p1;
			}
			if (c0003d != null)
			{
				c0003d.f0014d6 = p1;
			}
			p1.f0014d6 = c0003d2;
			if (c0003d == p1)
			{
				throw new InvalidProgramException(string.Intern("Unexpected error."));
			}
			p1.f0014d5 = c0003d;
			p1.f0014d7 = this.f0014d7;
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000D9B7C File Offset: 0x000D7D7C
		internal void m0001d8(c0003d3 p0)
		{
			c0003d3 c0003d = null;
			if (this.f0001e6.Count > 0)
			{
				c0003d = (c0003d3)this.f0001e6[this.f0001e6.Count - 1];
			}
			this.f0001e6.Add(p0);
			p0.f0014d6 = c0003d;
			p0.f0014d5 = null;
			p0.f0014d7 = this.f0014d7;
			if (c0003d != null)
			{
				if (c0003d == p0)
				{
					throw new InvalidProgramException(string.Intern("Unexpected error."));
				}
				c0003d.f0014d5 = p0;
			}
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x000D9C00 File Offset: 0x000D7E00
		internal void m000bb6(c0003d3 p0)
		{
			c0003d3 c0003d = null;
			if (this.f0001e6.Count > 0)
			{
				c0003d = (c0003d3)this.f0001e6[0];
			}
			this.f0001e6.Insert(0, p0);
			if (p0 == c0003d)
			{
				throw new InvalidProgramException(string.Intern("Unexpected error."));
			}
			p0.f0014d5 = c0003d;
			p0.f0014d6 = null;
			p0.f0014d7 = this.f0014d7;
			if (c0003d != null)
			{
				c0003d.f0014d6 = p0;
			}
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000D9C78 File Offset: 0x000D7E78
		internal void m000063(c0003d3 p0)
		{
			this.f0001e6.Add(p0);
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x000D9C88 File Offset: 0x000D7E88
		internal c0003d3 p000013
		{
			get
			{
				return this.f0001e6[p0] as c0003d3;
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x000D9C9C File Offset: 0x000D7E9C
		internal int m000bb7(c0003d3 p0)
		{
			for (int i = 0; i < this.f0001e6.Count; i++)
			{
				if (p0 == (c0003d3)this.f0001e6[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x000D9CD8 File Offset: 0x000D7ED8
		internal int p000013
		{
			get
			{
				int num = this.m000bb7(p0);
				if (num == -1)
				{
					throw new ArgumentOutOfRangeException("node", "Node \"" + p0.m000b84(false).p0002a6 + string.Intern("\" was not found in the collection"));
				}
				return num;
			}
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000D9D20 File Offset: 0x000D7F20
		public IEnumerator GetEnumerator()
		{
			return new c0003df.c0003e0(this.f0001e6);
		}

		// Token: 0x0400202C RID: 8236
		private readonly ArrayList f0001e6;

		// Token: 0x0400202D RID: 8237
		private readonly c0003d3 f0014d7;

		// Token: 0x02000436 RID: 1078
		internal class c0003e0 : IEnumerator
		{
			// Token: 0x06002705 RID: 9989 RVA: 0x000D9D30 File Offset: 0x000D7F30
			internal c0003e0(ArrayList items)
			{
				this.f0001e6 = items;
				this.f0014f8 = -1;
			}

			// Token: 0x06002706 RID: 9990 RVA: 0x000D9D48 File Offset: 0x000D7F48
			public void Reset()
			{
				this.f0014f8 = -1;
			}

			// Token: 0x06002707 RID: 9991 RVA: 0x000D9D54 File Offset: 0x000D7F54
			public bool MoveNext()
			{
				this.f0014f8++;
				return this.f0014f8 < this.f0001e6.Count;
			}

			// Token: 0x17000868 RID: 2152
			// (get) Token: 0x06002708 RID: 9992 RVA: 0x000D9D78 File Offset: 0x000D7F78
			internal c0003d3 Current
			{
				get
				{
					return (c0003d3)this.f0001e6[this.f0014f8];
				}
			}

			// Token: 0x17000869 RID: 2153
			// (get) Token: 0x06002709 RID: 9993 RVA: 0x000D9D90 File Offset: 0x000D7F90
			object IEnumerator.p000203
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0400202E RID: 8238
			private int f0014f8;

			// Token: 0x0400202F RID: 8239
			private ArrayList f0001e6;
		}
	}
}
