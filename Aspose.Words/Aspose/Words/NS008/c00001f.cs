using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS008
{
	// Token: 0x020000E7 RID: 231
	internal class c00001f
	{
		// Token: 0x060009B4 RID: 2484 RVA: 0x00026380 File Offset: 0x00024580
		internal c00001f(enum0000b5 subDocType)
		{
			if (subDocType != enum0000b5.f000044 && subDocType != enum0000b5.f000045)
			{
				throw new ArgumentException("subDocType");
			}
			this.f00003a = subDocType;
			this.f00003b = new c000021();
			this.f00003c = new c000022();
			this.f00003d = new c00001a();
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x000263D0 File Offset: 0x000245D0
		internal c00001f(enum0000b5 subDocType, c0000b1 fib, BinaryReader tableStreamReader) : this(subDocType)
		{
			bool flag = this.f00003a == enum0000b5.f000044;
			int p = flag ? fib.f0003f7 : fib.f0003f9;
			int p2 = flag ? fib.f0003f8 : fib.f0003fa;
			this.f00003b.m00001a(tableStreamReader, p, p2);
			int p3 = flag ? fib.f000417 : fib.f00041b;
			int p4 = flag ? fib.f000418 : fib.f00041c;
			this.f00003c.m00001a(tableStreamReader, p3, p4);
			int p5 = flag ? fib.f00043d : fib.f00043f;
			int p6 = flag ? fib.f00043e : fib.f000440;
			this.f00003d.m00001a(tableStreamReader, p5, p6);
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0002648C File Offset: 0x0002468C
		internal c000021 p000007
		{
			get
			{
				return this.f00003b;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x00026494 File Offset: 0x00024694
		internal c000022 p000008
		{
			get
			{
				return this.f00003c;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0002649C File Offset: 0x0002469C
		internal c00001a p000009
		{
			get
			{
				return this.f00003d;
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x000264A4 File Offset: 0x000246A4
		internal void m000006(c0000b1 p0, BinaryWriter p1)
		{
			int num = (int)p1.BaseStream.Position;
			int num2 = this.f00003b.m000006(p1);
			int num3 = (int)p1.BaseStream.Position;
			int num4 = this.f00003c.m000006(p1);
			int num5 = (int)p1.BaseStream.Position;
			int num6 = this.f00003d.m000006(p1);
			bool flag = this.f00003a == enum0000b5.f000044;
			if (flag)
			{
				p0.f0003f7 = num;
				p0.f0003f8 = num2;
				p0.f000417 = num3;
				p0.f000418 = num4;
				p0.f00043d = num5;
				p0.f00043e = num6;
				return;
			}
			p0.f0003f9 = num;
			p0.f0003fa = num2;
			p0.f00041b = num3;
			p0.f00041c = num4;
			p0.f00043f = num5;
			p0.f000440 = num6;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0002656C File Offset: 0x0002476C
		internal c000023 m000042(int p0)
		{
			int num = this.f00003b.m00018a(p0);
			if (num < 0)
			{
				return null;
			}
			return this.f00003b.get_p000013(num);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00026598 File Offset: 0x00024798
		internal c000023 m000043(int p0)
		{
			for (int i = 0; i < this.f00003b.p00005a; i++)
			{
				c000023 c = this.f00003b.get_p000013(i);
				if (c.f001dfe == p0)
				{
					return c;
				}
			}
			throw new InvalidOperationException(string.Intern("Cannot find an FSPA for the given shape id."));
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x000265E4 File Offset: 0x000247E4
		internal c00001b m000044(int p0)
		{
			for (int i = 0; i < this.f00003c.p00005a; i++)
			{
				c00001e c00001e = this.f00003c.get_p000013(i);
				if (c00001e.f000370 == p0)
				{
					return new c00001b(this.f00003c.m00018e(i), this.f00003c.m00018e(i + 1), c00001e);
				}
			}
			return null;
		}

		// Token: 0x04000840 RID: 2112
		private enum0000b5 f00003a;

		// Token: 0x04000841 RID: 2113
		private c000021 f00003b;

		// Token: 0x04000842 RID: 2114
		private c000022 f00003c;

		// Token: 0x04000843 RID: 2115
		private c00001a f00003d;
	}
}
