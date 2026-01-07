using System;
using System.Collections.Specialized;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS001
{
	// Token: 0x0200007F RID: 127
	internal class c00000a
	{
		// Token: 0x060006BB RID: 1723 RVA: 0x00010044 File Offset: 0x0000E244
		internal c00000a()
		{
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00010070 File Offset: 0x0000E270
		internal c00000a(c0000b1 fib, BinaryReader tableStreamReader)
		{
			tableStreamReader.BaseStream.Position = (long)fib.f0003ef;
			int num = fib.f0003ef + fib.f0003f0;
			while (tableStreamReader.BaseStream.Position < (long)num)
			{
				this.f000011.Add(c00002c.m00004f(tableStreamReader, true, false));
			}
			this.f00000f.m00001a(tableStreamReader, fib.f0003af, fib.f0003b0);
			this.f00000f.m00124a(tableStreamReader, fib.f000487, fib.f000488);
			this.f000010.m00001a(tableStreamReader, fib.f0003b1, fib.f0003b2);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00010134 File Offset: 0x0000E334
		internal void m000006(c0000b1 p0, BinaryWriter p1)
		{
			p0.f0003ef = (int)p1.BaseStream.Position;
			foreach (string p2 in this.f000011)
			{
				c00002c.m000050(p2, p1, true, false);
			}
			p0.f0003f0 = (int)p1.BaseStream.Position - p0.f0003ef;
			p0.f0003af = (int)p1.BaseStream.Position;
			p0.f0003b0 = this.f00000f.m000006(p1);
			p0.f000487 = (int)p1.BaseStream.Position;
			p0.f000488 = this.f00000f.m00124b(p1);
			p0.f0003b1 = (int)p1.BaseStream.Position;
			p0.f0003b2 = this.f000010.m000006(p1);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00010224 File Offset: 0x0000E424
		internal c000002 m00001c(int p0)
		{
			int num = this.f00000f.m00018a(p0);
			if (num < 0)
			{
				return null;
			}
			c00000b c00000b = this.f00000f.get_p000013(num);
			return new c000002(this.f000010.m00018e(num), this.f000010.m00018e(num + 1), c00000b.f000a2c, this.m00001d(c00000b.f001df2), c00000b.f000a26);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00010288 File Offset: 0x0000E488
		private string m00001d(int p0)
		{
			if (p0 < 0 || p0 >= this.f000011.Count)
			{
				return "";
			}
			return this.f000011[p0];
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000102B0 File Offset: 0x0000E4B0
		internal void m00001e(int p0, string p1, string p2, DateTime p3)
		{
			c00000b c00000b = new c00000b();
			c00000b.f000a2c = p1;
			c00000b.f000a26 = p3;
			c00000b.f001df2 = this.f000011.IndexOf(p2);
			if (c00000b.f001df2 < 0)
			{
				c00000b.f001df2 = this.f000011.Add(p2);
			}
			c00000b.f001df3 = -1;
			this.f00000f.m000063(p0, c00000b);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00010314 File Offset: 0x0000E514
		internal void m00001f(int p0)
		{
			this.f00000f.m000063(p0);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00010324 File Offset: 0x0000E524
		internal void m000020(int p0)
		{
			this.f000010.m000063(p0, null);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00010334 File Offset: 0x0000E534
		internal void m000021(int p0)
		{
			this.f000010.m000063(p0);
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00010344 File Offset: 0x0000E544
		internal c00000c p000003
		{
			get
			{
				return this.f00000f;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0001034C File Offset: 0x0000E54C
		internal c000003 p000004
		{
			get
			{
				return this.f000010;
			}
		}

		// Token: 0x04000408 RID: 1032
		private readonly c00000c f00000f = new c00000c();

		// Token: 0x04000409 RID: 1033
		private readonly c000003 f000010 = new c000003();

		// Token: 0x0400040A RID: 1034
		private readonly StringCollection f000011 = new StringCollection();
	}
}
