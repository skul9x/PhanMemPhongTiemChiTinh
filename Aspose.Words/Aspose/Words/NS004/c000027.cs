using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS004
{
	// Token: 0x020000C5 RID: 197
	internal class c000027
	{
		// Token: 0x06000897 RID: 2199 RVA: 0x0002135C File Offset: 0x0001F55C
		internal c000027(FootnoteType type)
		{
			this.f000041 = type;
			this.f000042 = new c000029();
			this.f000043 = new c000009();
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00021384 File Offset: 0x0001F584
		internal c000027(FootnoteType type, c0000b1 fib, BinaryReader tableStreamReader) : this(type)
		{
			bool flag = type == FootnoteType.Footnote;
			int p = flag ? fib.f0003ab : fib.f000403;
			int p2 = flag ? fib.f0003ac : fib.f000404;
			this.f000042.m00001a(tableStreamReader, p, p2);
			int p3 = flag ? fib.f0003ad : fib.f000405;
			int p4 = flag ? fib.f0003ae : fib.f000406;
			this.f000043.m00001a(tableStreamReader, p3, p4);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00021404 File Offset: 0x0001F604
		internal void m000006(c0000b1 p0, BinaryWriter p1)
		{
			int num = (int)p1.BaseStream.Position;
			int num2 = this.f000042.m000006(p1);
			int num3 = (int)p1.BaseStream.Position;
			int num4 = this.f000043.m000006(p1);
			switch (this.f000041)
			{
			case FootnoteType.Footnote:
				p0.f0003ab = num;
				p0.f0003ac = num2;
				p0.f0003ad = num3;
				p0.f0003ae = num4;
				return;
			case FootnoteType.Endnote:
				p0.f000403 = num;
				p0.f000404 = num2;
				p0.f000405 = num3;
				p0.f000406 = num4;
				return;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000214AC File Offset: 0x0001F6AC
		internal c000008 m00001c(int p0)
		{
			int num = this.f000042.m00018a(p0);
			if (num < 0)
			{
				return null;
			}
			return new c000008(this.f000043.m00018e(num), this.f000043.m00018e(num + 1), this.f000042.get_p000013(num).f001e0c);
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000214FC File Offset: 0x0001F6FC
		internal void m000049(int p0, bool p1)
		{
			c000028 c = new c000028();
			c.f001e0c = p1;
			this.f000042.m000063(p0, c);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00021524 File Offset: 0x0001F724
		internal void m00004a(int p0)
		{
			this.f000042.m000063(p0);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00021534 File Offset: 0x0001F734
		internal void m00004b(int p0)
		{
			this.f000043.m000063(p0, null);
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00021544 File Offset: 0x0001F744
		internal void m00004c(int p0)
		{
			this.f000043.m000063(p0);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00021554 File Offset: 0x0001F754
		internal static enum0000b5 m00004d(FootnoteType p0)
		{
			if (p0 != FootnoteType.Footnote)
			{
				return enum0000b5.f0004d6;
			}
			return enum0000b5.f0004d5;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002155C File Offset: 0x0001F75C
		internal FootnoteType p00000a
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00021564 File Offset: 0x0001F764
		internal c000029 p00000b
		{
			get
			{
				return this.f000042;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x0002156C File Offset: 0x0001F76C
		internal c000009 p00000c
		{
			get
			{
				return this.f000043;
			}
		}

		// Token: 0x040007AE RID: 1966
		private readonly FootnoteType f000041;

		// Token: 0x040007AF RID: 1967
		private readonly c000029 f000042;

		// Token: 0x040007B0 RID: 1968
		private readonly c000009 f000043;
	}
}
