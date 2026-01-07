using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.Tables;

namespace Aspose.Words.NS015
{
	// Token: 0x0200022F RID: 559
	[DefaultMember("Item")]
	internal class c000146 : ArrayList
	{
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x0004F220 File Offset: 0x0004D420
		// (set) Token: 0x06001336 RID: 4918 RVA: 0x0004F230 File Offset: 0x0004D430
		internal c000147 p000013
		{
			get
			{
				return base[p0] as c000147;
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0004F23C File Offset: 0x0004D43C
		private void m0003e0(int p0, int p1, c000145 p2)
		{
			c000147 c = this.get_p000013(p0);
			c.Add(null);
			int num = c.Count - 1;
			for (int i = num - 1; i >= p1; i = num - 1)
			{
				while (c.get_p000013(i).p0000b8 != CellMerge.None)
				{
					i--;
				}
				c.set_p000013(num, c.get_p000013(i));
				num = i;
			}
			c.set_p000013(p1, p2);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0004F29C File Offset: 0x0004D49C
		private void m0003e1(int p0, int p1)
		{
			for (int i = 0; i < p1; i++)
			{
				this.get_p000013(p0).Add(new c000145());
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0004F2C8 File Offset: 0x0004D4C8
		internal void m0003e2()
		{
			for (int i = 0; i < this.Count; i++)
			{
				c000147 c = this.get_p000013(i);
				for (int j = 0; j < c.Count; j++)
				{
					c000145 c2 = c.get_p000013(j);
					int num = Math.Min(c2.p0000b6, this.Count - i);
					if (num > 1)
					{
						c2.p0000b8 = CellMerge.First;
						for (int k = 1; k < num; k++)
						{
							int p = i + k;
							if (j + 1 > this.get_p000013(p).Count)
							{
								this.m0003e1(p, j - this.get_p000013(p).Count + 1);
							}
							else
							{
								this.m0003e0(p, j, new c000145());
							}
							this.f0006c1 = Math.Max(this.f0006c1, this.get_p000013(p).Count);
							c000145 c3 = this.get_p000013(p).get_p000013(j);
							c3.p0000b8 = CellMerge.Previous;
							c3.p0000b7 = c2.p0000b7;
						}
					}
				}
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x0004F3D4 File Offset: 0x0004D5D4
		// (set) Token: 0x0600133B RID: 4923 RVA: 0x0004F3DC File Offset: 0x0004D5DC
		internal int p0000b9
		{
			get
			{
				return this.f0006c1;
			}
			set
			{
				this.f0006c1 = value;
			}
		}

		// Token: 0x04001479 RID: 5241
		private int f0006c1;
	}
}
