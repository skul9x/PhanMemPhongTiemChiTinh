using System;
using System.Diagnostics;
using System.Drawing;
using Aspose.Words.NS068;

namespace Aspose.Words.NS067
{
	// Token: 0x02000507 RID: 1287
	internal abstract class c00057e
	{
		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002F8B RID: 12171
		internal abstract enum000580 p0003e7 { get; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x00110628 File Offset: 0x0010E828
		// (set) Token: 0x06002F8D RID: 12173 RVA: 0x00110630 File Offset: 0x0010E830
		internal c00057e p0003e8
		{
			get
			{
				return this.f001a30;
			}
			set
			{
				this.f001a30 = value;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002F8E RID: 12174 RVA: 0x0011063C File Offset: 0x0010E83C
		// (set) Token: 0x06002F8F RID: 12175 RVA: 0x00110644 File Offset: 0x0010E844
		internal c00057e p00020b
		{
			get
			{
				return this.f000f47;
			}
			set
			{
				this.f000f47 = value;
			}
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x00110650 File Offset: 0x0010E850
		internal virtual void m000071()
		{
			if (this.f001a2f != null)
			{
				this.f001a2f.m000f3e(this);
			}
			if (this.f000a35 != null)
			{
				this.f000a35.m000f3e(this);
			}
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x0011067C File Offset: 0x0010E87C
		internal virtual bool m000909()
		{
			throw new InvalidOperationException("Merge is available for Span and Container only.");
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x00110688 File Offset: 0x0010E888
		internal virtual c00057e m000f29()
		{
			c00057e c00057e = this;
			do
			{
				c00057e = c00057e.m000f2b();
			}
			while (c00057e != null && (c00057e.f001a2f == null || c00057e.f001a2f != this.f001a2f));
			return c00057e;
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x001106B8 File Offset: 0x0010E8B8
		internal virtual c00057e m000f2a()
		{
			c00057e c00057e = this;
			do
			{
				c00057e = c00057e.m000f2c();
			}
			while (c00057e != null && (c00057e.f001a2f == null || c00057e.f001a2f != this.f001a2f));
			return c00057e;
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x001106E8 File Offset: 0x0010E8E8
		internal virtual c00057e m000f2b()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x001106F0 File Offset: 0x0010E8F0
		internal virtual c00057e m000f2c()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x001106F8 File Offset: 0x0010E8F8
		internal virtual c00057e m0000f3()
		{
			c00057e c00057e = (c00057e)base.MemberwiseClone();
			c00057e.f001a2f = null;
			c00057e.f000a35 = null;
			c00057e.f001a30 = null;
			c00057e.f000f47 = null;
			return c00057e;
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x00110730 File Offset: 0x0010E930
		internal bool p0003e9
		{
			get
			{
				return this == this.f001a2f.f001a3f;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x00110740 File Offset: 0x0010E940
		internal bool p0003ea
		{
			get
			{
				return this == this.f001a2f.f001a40;
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x00110750 File Offset: 0x0010E950
		internal bool p0003eb
		{
			get
			{
				return this.p00020b == null || this.p00020b.f000a35 != this.f000a35;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002F9A RID: 12186 RVA: 0x00110774 File Offset: 0x0010E974
		internal bool p0003ec
		{
			get
			{
				return this.p0003e8 == null || this.p0003e8.f000a35 != this.f000a35;
			}
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x00110798 File Offset: 0x0010E998
		internal virtual void m000f2d(c000584 p0)
		{
			this.f001a2f.m000f53(this, p0);
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x001107A8 File Offset: 0x0010E9A8
		internal virtual void m000f2e(c000584 p0)
		{
			p0.m000f36();
			this.m000f35(c00057e.enum00057f.f001a36);
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x001107B8 File Offset: 0x0010E9B8
		internal virtual void m000f2f(c000584 p0)
		{
			p0.m000f36();
			c00057e c00057e = this.m000f29();
			if (c00057e != null)
			{
				c00057e.m000f35(c00057e.enum00057f.f001a36);
			}
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x001107DC File Offset: 0x0010E9DC
		internal c0005a6 m000f30()
		{
			if (enum000580.f000f30 == this.p0003e7)
			{
				return this as c0005a6;
			}
			if (!this.p0003f8.p000406)
			{
				return this.p0003f8.p000231;
			}
			return this.m000f32(0, enum000580.f000f30) as c0005a6;
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x00110814 File Offset: 0x0010EA14
		internal c0005d4 m000f31()
		{
			return this.m000f32(0, enum000580.f000f31) as c0005d4;
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x00110824 File Offset: 0x0010EA24
		internal c000584 m000f32(int p0, enum000580 p1)
		{
			c000584 c = this.f001a2f;
			for (;;)
			{
				if (c == null || p1 == c.p0003e7)
				{
					if (c == null)
					{
						break;
					}
					p0--;
					if (0 > p0)
					{
						break;
					}
					c = c.f001a2f;
				}
				else
				{
					c = c.f001a2f;
				}
			}
			return c;
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x00110864 File Offset: 0x0010EA64
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x0011086C File Offset: 0x0010EA6C
		internal virtual int p0003ed
		{
			get
			{
				return this.f00001b;
			}
			set
			{
				this.f00001b = value;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x00110878 File Offset: 0x0010EA78
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x00110880 File Offset: 0x0010EA80
		internal virtual int p0003ee
		{
			get
			{
				return this.f00001c;
			}
			set
			{
				this.f00001c = value;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x0011088C File Offset: 0x0010EA8C
		// (set) Token: 0x06002FA6 RID: 12198 RVA: 0x00110894 File Offset: 0x0010EA94
		internal virtual int p0000e9
		{
			get
			{
				return this.f00072f;
			}
			set
			{
				this.f00072f = value;
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x001108A0 File Offset: 0x0010EAA0
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x001108A8 File Offset: 0x0010EAA8
		internal virtual int p0000b3
		{
			get
			{
				return this.f0006b6;
			}
			set
			{
				this.f0006b6 = value;
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x001108B4 File Offset: 0x0010EAB4
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x001108C0 File Offset: 0x0010EAC0
		internal virtual int p0003ef
		{
			get
			{
				throw new InvalidOperationException("WrapHeight is available for rows, cells and lines only.");
			}
			set
			{
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x001108C4 File Offset: 0x0010EAC4
		internal virtual int p0003f0
		{
			get
			{
				throw new InvalidOperationException("NextHeight is available for rows and lines only.");
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x001108D0 File Offset: 0x0010EAD0
		// (set) Token: 0x06002FAD RID: 12205 RVA: 0x001108D8 File Offset: 0x0010EAD8
		internal virtual int p000308
		{
			get
			{
				return this.p0000b3;
			}
			set
			{
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x001108DC File Offset: 0x0010EADC
		// (set) Token: 0x06002FAF RID: 12207 RVA: 0x001108F0 File Offset: 0x0010EAF0
		internal Point p0003f1
		{
			get
			{
				return new Point(this.p0003ed, this.p0003ee);
			}
			set
			{
				this.p0003ed = value.X;
				this.p0003ee = value.Y;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x0011090C File Offset: 0x0010EB0C
		// (set) Token: 0x06002FB1 RID: 12209 RVA: 0x00110920 File Offset: 0x0010EB20
		internal Size p00013c
		{
			get
			{
				return new Size(this.p0000e9, this.p0000b3);
			}
			set
			{
				this.p0000e9 = value.Width;
				this.p0000b3 = value.Height;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002FB2 RID: 12210 RVA: 0x0011093C File Offset: 0x0010EB3C
		internal Rectangle p0003f2
		{
			get
			{
				return new Rectangle(this.p0003ed, this.p0003ee, this.p0000e9, this.p0000b3);
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x0011095C File Offset: 0x0010EB5C
		internal int p000173
		{
			get
			{
				return this.p0003ed + this.p0000e9;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x0011096C File Offset: 0x0010EB6C
		internal int p000174
		{
			get
			{
				return this.p0003ee + this.p0000b3;
			}
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x0011097C File Offset: 0x0010EB7C
		internal virtual Point m000f33()
		{
			return c00057e.m000600(this, Point.Empty, enum000580.f000f30);
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x0011098C File Offset: 0x0010EB8C
		internal static Point m000600(c00057e p0, Point p1, enum000580 p2)
		{
			c00057e c00057e = p0;
			while (c00057e != null && p2 != c00057e.p0003e7)
			{
				p1.Offset(c00057e.p0003ed, c00057e.p0003ee);
				c00057e = c00057e.f001a2f;
			}
			if (enum000580.f000f30 != p2)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Cannot translate from '",
					p0.p0003e7,
					"' in '",
					p0.p0003f8.p000403,
					"' to '",
					p2,
					"'."
				}));
			}
			return p1;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x00110A28 File Offset: 0x0010EC28
		internal static int m000f34(c00057e p0)
		{
			return p0.m000f30().p000307 - p0.m000f33().Y;
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x00110A50 File Offset: 0x0010EC50
		internal virtual void m000f35(c00057e.enum00057f p0)
		{
			switch (p0)
			{
			case c00057e.enum00057f.f001a34:
				this.p0000b3 = int.MinValue;
				break;
			case c00057e.enum00057f.f001a35:
				break;
			case c00057e.enum00057f.f001a36:
				goto IL_36;
			default:
				return;
			}
			this.p0003ed = int.MinValue;
			this.p0000e9 = int.MinValue;
			IL_36:
			this.p0003ee = int.MinValue;
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x00110AA0 File Offset: 0x0010ECA0
		internal bool p0003f3
		{
			get
			{
				return int.MinValue == this.f00001b || int.MinValue == this.f00001c;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002FBA RID: 12218 RVA: 0x00110AC0 File Offset: 0x0010ECC0
		internal virtual bool p0003f4
		{
			get
			{
				return this == this.f001a2f.f001a40 && this.f001a2f.p0003f4;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x00110AE0 File Offset: 0x0010ECE0
		internal virtual bool p0003f5
		{
			get
			{
				return this == this.f001a2f.f001a3f && this.f001a2f.p0003f5;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002FBC RID: 12220
		internal abstract int p000193 { get; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x00110B00 File Offset: 0x0010ED00
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x00110B08 File Offset: 0x0010ED08
		internal virtual c0005eb p0003f6
		{
			get
			{
				return this.f001a31;
			}
			set
			{
				this.f001a31 = value;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x00110B14 File Offset: 0x0010ED14
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x00110B1C File Offset: 0x0010ED1C
		internal virtual bool p0003f7
		{
			get
			{
				throw new InvalidOperationException();
			}
			set
			{
			}
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x00110B20 File Offset: 0x0010ED20
		internal virtual void m000f36()
		{
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x00110B24 File Offset: 0x0010ED24
		internal virtual void m000f37()
		{
			c00057e p0003e = this.p0003e8;
			c00057e p00020b = this.p00020b;
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x00110B34 File Offset: 0x0010ED34
		internal static void m000f38()
		{
			c00057e.f001a32 = !c00057e.f001a32;
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00110B44 File Offset: 0x0010ED44
		[Conditional("DEBUG")]
		internal virtual void m000f39()
		{
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x00110B48 File Offset: 0x0010ED48
		// (set) Token: 0x06002FC6 RID: 12230 RVA: 0x00110B7C File Offset: 0x0010ED7C
		internal virtual c000588 p0003f8
		{
			get
			{
				if (this.f001a33 == null && enum000580.f001a37 != this.p0003e7 && this.f000a35 != null)
				{
					this.f001a33 = this.f000a35.m000f3f();
				}
				return this.f001a33;
			}
			set
			{
				this.f001a33 = value;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002FC7 RID: 12231 RVA: 0x00110B88 File Offset: 0x0010ED88
		internal virtual c0005a4 p0003f9
		{
			get
			{
				return this.p0003f8.p0003f9;
			}
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x00110B98 File Offset: 0x0010ED98
		public static void m000f3a(c0005d4 p0, c0005d4 p1)
		{
			c00057e.m000f3b(ref p0.f00001b, ref p1.f00001b);
			c00057e.m000f3b(ref p0.f00001c, ref p1.f00001c);
			c00057e.m000f3b(ref p0.f00072f, ref p1.f00072f);
			c00057e.m000f3b(ref p0.f0006b6, ref p1.f0006b6);
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x00110BEC File Offset: 0x0010EDEC
		private static void m000f3b(ref int p0, ref int p1)
		{
			int num = p0;
			p0 = p1;
			p1 = num;
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x00110C04 File Offset: 0x0010EE04
		internal static void m000f3c(c00057e p0)
		{
			p0.p0003f6 = null;
			c000584 c = p0 as c000584;
			if (c != null)
			{
				for (c00057e c00057e = c.f001a3f; c00057e != null; c00057e = c00057e.m000f29())
				{
					c00057e.m000f3c(c00057e);
				}
			}
		}

		// Token: 0x04002573 RID: 9587
		internal const int f00009e = -2147483648;

		// Token: 0x04002574 RID: 9588
		internal const int f001a2e = 2147483647;

		// Token: 0x04002575 RID: 9589
		internal c000581 f000a35;

		// Token: 0x04002576 RID: 9590
		internal c000584 f001a2f;

		// Token: 0x04002577 RID: 9591
		private c00057e f001a30;

		// Token: 0x04002578 RID: 9592
		private c00057e f000f47;

		// Token: 0x04002579 RID: 9593
		private c0005eb f001a31;

		// Token: 0x0400257A RID: 9594
		private int f00001b = int.MinValue;

		// Token: 0x0400257B RID: 9595
		private int f00001c = int.MinValue;

		// Token: 0x0400257C RID: 9596
		private int f00072f = int.MinValue;

		// Token: 0x0400257D RID: 9597
		private int f0006b6 = int.MinValue;

		// Token: 0x0400257E RID: 9598
		internal static bool f001a32 = true;

		// Token: 0x0400257F RID: 9599
		private c000588 f001a33;

		// Token: 0x02000508 RID: 1288
		internal enum enum00057f
		{
			// Token: 0x04002581 RID: 9601
			f001a34,
			// Token: 0x04002582 RID: 9602
			f001a35,
			// Token: 0x04002583 RID: 9603
			f001a36
		}
	}
}
