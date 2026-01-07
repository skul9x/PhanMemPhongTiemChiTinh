using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS013;

namespace Aspose.Words.NS034
{
	// Token: 0x02000344 RID: 836
	[DefaultMember("Item")]
	internal class c0000da
	{
		// Token: 0x06001CF2 RID: 7410 RVA: 0x00097CB4 File Offset: 0x00095EB4
		internal c0000da()
		{
			this.f00055b = new ArrayList();
			this.f00055c = new ArrayList();
			this.f00055d = new ArrayList();
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00097CE0 File Offset: 0x00095EE0
		internal void m000064()
		{
			this.f00055b.Clear();
			this.f00055c.Clear();
			this.f00055d.Clear();
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00097D04 File Offset: 0x00095F04
		internal int m000063(c0000db p0, bool p1, bool p2)
		{
			if (!p2)
			{
				return this.f00055d.Add(p0);
			}
			if (p1)
			{
				return this.f00055c.Add(p0);
			}
			return this.f00055b.Add(p0);
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00097D34 File Offset: 0x00095F34
		internal c0000db p000013
		{
			get
			{
				if (p3)
				{
					if (p2)
					{
						c0000db c0000db = c0000da.m000264(this.f00055c, p0, p1);
						if (c0000db != null)
						{
							return c0000db;
						}
					}
					return c0000da.m000264(this.f00055b, p0, p1);
				}
				return c0000da.m000264(this.f00055d, p0, p1);
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x00097D78 File Offset: 0x00095F78
		internal c0000db p000013
		{
			get
			{
				c0000db c0000db = this.get_p000013(p0, p1, p2, true);
				if (c0000db == null)
				{
					return c0000da.m000264(this.f00055d, p0, p1);
				}
				return c0000db;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x00097DA4 File Offset: 0x00095FA4
		internal c0000db p000013
		{
			get
			{
				if (p0 == null)
				{
					return c0000da.m000264(this.f00055d, p1);
				}
				c0000db c0000db = c0000da.m000264(this.f00055d, p0, p1);
				if (c0000db == null)
				{
					c0000db = c0000da.m000264(this.f00055b, p0, p1);
				}
				if (c0000db == null)
				{
					c0000db = c0000da.m000264(this.f00055c, p0, p1);
				}
				return c0000db;
			}
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00097DF4 File Offset: 0x00095FF4
		private static c0000db m000264(ArrayList p0, string p1)
		{
			foreach (object obj in p0)
			{
				c0000db c0000db = (c0000db)obj;
				if (c0000db is c00015a && (c0000db as c00015a).p0000d4 == p1 && !c0001c3.m00064e((c0000db as c00015a).p0000a1))
				{
					return c0000db;
				}
			}
			return null;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x00097E78 File Offset: 0x00096078
		private static c0000db m000264(ArrayList p0, string p1, string p2)
		{
			p1 = c000158.m00042b(p1);
			if (p2 == null)
			{
				using (IEnumerator enumerator = p0.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						c0000db c0000db = (c0000db)obj;
						if (p1 != null && c0000db.p0000a1 == p1)
						{
							return c0000db;
						}
					}
					goto IL_C2;
				}
			}
			foreach (object obj2 in p0)
			{
				c0000db c0000db2 = (c0000db)obj2;
				if (c0000db2 is c00015a && p1 != null && c0000db2.p0000a1 == p1 && (c0000db2 as c00015a).p0000d4 == p2)
				{
					return c0000db2;
				}
			}
			IL_C2:
			return null;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00097F68 File Offset: 0x00096168
		internal c0000db m000265(int p0)
		{
			return (c0000db)this.f00055d[p0];
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x00097F7C File Offset: 0x0009617C
		internal c0000db m000266(int p0)
		{
			return (c0000db)this.f00055b[p0];
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x00097F90 File Offset: 0x00096190
		internal c0000db m000267(int p0)
		{
			return (c0000db)this.f00055c[p0];
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x00097FA4 File Offset: 0x000961A4
		internal int p00009e
		{
			get
			{
				return this.f00055d.Count;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001CFE RID: 7422 RVA: 0x00097FB4 File Offset: 0x000961B4
		internal int p00009f
		{
			get
			{
				return this.f00055c.Count;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x00097FC4 File Offset: 0x000961C4
		internal int p0000a0
		{
			get
			{
				return this.f00055b.Count;
			}
		}

		// Token: 0x0400194A RID: 6474
		private readonly ArrayList f00055b;

		// Token: 0x0400194B RID: 6475
		private readonly ArrayList f00055c;

		// Token: 0x0400194C RID: 6476
		private readonly ArrayList f00055d;
	}
}
