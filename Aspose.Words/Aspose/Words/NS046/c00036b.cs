using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;
using Aspose.Words.NS039;

namespace Aspose.Words.NS046
{
	// Token: 0x020003C4 RID: 964
	internal class c00036b : c00036c
	{
		// Token: 0x06002253 RID: 8787 RVA: 0x000B5A38 File Offset: 0x000B3C38
		internal c00036b(c000395 context, Shape shape, int attr) : base(context)
		{
			this.f00012c = shape;
			this.f001eaf = attr;
			this.f001eb0 = false;
			this.f0013a8 = new c000399(context);
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x000B5A64 File Offset: 0x000B3C64
		internal c00036b(c000395 context, Shape shape) : this(context, shape, false)
		{
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x000B5A70 File Offset: 0x000B3C70
		internal c00036b(c000395 context, Shape shape, bool shouldEndShape) : base(context)
		{
			this.f00012c = shape;
			this.f001eb1 = shouldEndShape;
			this.f001eb0 = true;
			this.f0013a8 = new c000399(context);
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x000B5A9C File Offset: 0x000B3C9C
		internal override void m000a4a()
		{
			if (base.p000276.p00000a != enum00039f.f0008eb)
			{
				return;
			}
			if (!this.f001eb0)
			{
				return;
			}
			if (!this.f00012c.p000620)
			{
				this.m00131e();
				this.m00131f();
			}
			if (this.f001eb1)
			{
				base.p000277.m000ab1(this.f00012c);
			}
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x000B5AF4 File Offset: 0x000B3CF4
		private void m00131e()
		{
			int num = 0;
			int num2 = 0;
			if (this.f001eb8 > 0 && this.f001eb9 > 0)
			{
				num = this.f001eb8;
				num2 = this.f001eb9;
				if (this.f001eba <= 0)
				{
					this.f001eba = 100;
				}
				if (this.f001ebb <= 0)
				{
					this.f001ebb = 100;
				}
			}
			else if (this.f001eb6 > 0 && this.f001eb7 > 0)
			{
				num = c00026e.m00014a((double)this.f001eb6 / 100.0);
				num2 = c00026e.m00014a((double)this.f001eb7 / 100.0);
				if (this.f001eba <= 0)
				{
					this.f001eba = 100;
				}
				if (this.f001ebb <= 0)
				{
					this.f001ebb = 100;
				}
			}
			else if (this.f00012c.p0002e3)
			{
				ImageSize imageSize = this.f00012c.ImageData.ImageSize;
				if (imageSize.p0002e5)
				{
					num = imageSize.p000179;
					num2 = imageSize.p00017a;
				}
			}
			num = num - this.f001773 - this.f001774;
			num2 = num2 - this.f001775 - this.f001776;
			double num3 = c00026e.m000806(num) * (double)this.f001eba / 100.0;
			double num4 = c00026e.m000806(num2) * (double)this.f001ebb / 100.0;
			if (this.f00012c.p0002e3)
			{
				if (num3 == 0.0)
				{
					num3 = 216.0;
				}
				if (num4 == 0.0)
				{
					num4 = 216.0;
				}
			}
			this.f00012c.m001379(num3);
			this.f00012c.m00137b(num4);
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000B5C90 File Offset: 0x000B3E90
		private void m00131f()
		{
			if (!this.f00012c.p0002e3)
			{
				return;
			}
			ImageSize imageSize = this.f00012c.ImageData.ImageSize;
			if (!imageSize.p0002e5)
			{
				return;
			}
			if (this.f001773 != 0)
			{
				this.p00027b.SetAttr(258, c00026e.m000812((double)this.f001773 / (double)imageSize.p000179));
			}
			if (this.f001774 != 0)
			{
				this.p00027b.SetAttr(259, c00026e.m000812((double)this.f001774 / (double)imageSize.p000179));
			}
			if (this.f001775 != 0)
			{
				this.p00027b.SetAttr(256, c00026e.m000812((double)this.f001775 / (double)imageSize.p00017a));
			}
			if (this.f001776 != 0)
			{
				this.p00027b.SetAttr(257, c00026e.m000812((double)this.f001776 / (double)imageSize.p00017a));
			}
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000B5D8C File Offset: 0x000B3F8C
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\bin":
				this.m000bf9(p0.p000280);
				return;
			case "\\picw":
				this.f001eb6 = p0.m000a81();
				return;
			case "\\pich":
				this.f001eb7 = p0.m000a81();
				return;
			case "\\picwgoal":
			case "\\picwGoal":
				this.f001eb8 = p0.m000a81();
				return;
			case "\\pichgoal":
			case "\\pichGoal":
				this.f001eb9 = p0.m000a81();
				return;
			case "\\picscalex":
				this.f001eba = p0.m000a81();
				return;
			case "\\picscaley":
				this.f001ebb = p0.m000a81();
				return;
			case "\\piccropl":
				this.f001773 = p0.m000a81();
				return;
			case "\\piccropr":
				this.f001774 = p0.m000a81();
				return;
			case "\\piccropt":
				this.f001775 = p0.m000a81();
				return;
			case "\\piccropb":
				this.f001776 = p0.m000a81();
				return;
			case "\\bliptag":
				this.m001320(p0.m000a81());
				return;
			case "\\brdrl":
				base.p000275.p0005b3 = this.f00012c.ImageData.Borders[BorderType.Left];
				return;
			case "\\brdrr":
				base.p000275.p0005b3 = this.f00012c.ImageData.Borders[BorderType.Right];
				return;
			case "\\brdrt":
				base.p000275.p0005b3 = this.f00012c.ImageData.Borders[BorderType.Top];
				return;
			case "\\brdrb":
				base.p000275.p0005b3 = this.f00012c.ImageData.Borders[BorderType.Bottom];
				return;
			case "\\wbitmap":
				if (p0.m000a81() != 0)
				{
					throw new Exception(string.Intern("Don't know how to handle bitmap type other than 0 here."));
				}
				this.f001eb2 = true;
				return;
			case "\\wbmbitspixel":
				this.f001eb3 = p0.m000a81();
				return;
			case "\\wbmplanes":
				this.f001eb4 = p0.m000a81();
				return;
			case "\\wbmwidthbytes":
				this.f001eb5 = p0.m000a81();
				return;
			}
			this.f0013a8.m00001a(p0);
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000B60C8 File Offset: 0x000B42C8
		private void m001320(int p0)
		{
			if (p0 > 0 && p0 < 255)
			{
				this.p00027b.SetAttr(4122, (enum00029f)p0);
				return;
			}
			this.p00027b.SetAttr(4122, enum00029f.f0008fd);
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000B6108 File Offset: 0x000B4308
		internal override void m000a4e(c000389 p0)
		{
			if (base.p000276.p00000a == enum00039f.f0008eb)
			{
				this.m000bf9(p0.m000a77());
			}
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x000B6128 File Offset: 0x000B4328
		private void m000bf9(byte[] p0)
		{
			if (p0.Length == 0)
			{
				return;
			}
			if (this.f001eb2)
			{
				int p = (int)(56692.913385826774 / (double)this.f001eb8 * (double)this.f001eb6);
				int p2 = (int)(56692.913385826774 / (double)this.f001eb9 * (double)this.f001eb7);
				p0 = c0001c1.m00061e(this.f001eb6, this.f001eb7, p, p2, this.f001eb4, this.f001eb3, this.f001eb5, p0);
			}
			else if (c0001c1.m000618(p0) || c0001c1.m000619(p0))
			{
				c000179 c = new c000179(p0);
				byte[] array = c.m0004b0();
				if (array != null)
				{
					p0 = array;
				}
			}
			if (c0001c1.m000616(p0))
			{
				c000202 p3 = c000202.m0006d4(c00026e.m0007fe((double)this.f001eb6 / 100.0), c00026e.m0007fe((double)this.f001eb7 / 100.0), (double)c0001c1.f000939, (double)c0001c1.f000939);
				p0 = c0001c1.m00062e(p0, p3);
			}
			if (this.f001eb0)
			{
				if (this.f00012c.CanHaveImage)
				{
					this.f00012c.ImageData.m000bfb(p0);
					return;
				}
			}
			else
			{
				this.p00027b.SetAttr(this.f001eaf, p0);
			}
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000B6254 File Offset: 0x000B4454
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a != enum00039f.f00142f)
			{
				return null;
			}
			if (this.f00012c.p0001bb)
			{
				return null;
			}
			return new c00036d(base.p000275, this.f00012c, !this.f001eb1);
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x000B6298 File Offset: 0x000B4498
		internal override bool p000278
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x000B629C File Offset: 0x000B449C
		internal Shape p0005c9
		{
			get
			{
				return this.f00012c;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x000B62A4 File Offset: 0x000B44A4
		private c0001be p00027b
		{
			get
			{
				return this.f00012c.p00027b;
			}
		}

		// Token: 0x04001D7B RID: 7547
		private const double f001eae = 216.0;

		// Token: 0x04001D7C RID: 7548
		private readonly Shape f00012c;

		// Token: 0x04001D7D RID: 7549
		private readonly int f001eaf;

		// Token: 0x04001D7E RID: 7550
		private readonly bool f001eb0;

		// Token: 0x04001D7F RID: 7551
		private readonly bool f001eb1;

		// Token: 0x04001D80 RID: 7552
		private bool f001eb2;

		// Token: 0x04001D81 RID: 7553
		private int f001eb3;

		// Token: 0x04001D82 RID: 7554
		private int f001eb4;

		// Token: 0x04001D83 RID: 7555
		private int f001eb5;

		// Token: 0x04001D84 RID: 7556
		private int f001eb6;

		// Token: 0x04001D85 RID: 7557
		private int f001eb7;

		// Token: 0x04001D86 RID: 7558
		private int f001eb8;

		// Token: 0x04001D87 RID: 7559
		private int f001eb9;

		// Token: 0x04001D88 RID: 7560
		private int f001eba;

		// Token: 0x04001D89 RID: 7561
		private int f001ebb;

		// Token: 0x04001D8A RID: 7562
		private int f001773;

		// Token: 0x04001D8B RID: 7563
		private int f001774;

		// Token: 0x04001D8C RID: 7564
		private int f001775;

		// Token: 0x04001D8D RID: 7565
		private int f001776;

		// Token: 0x04001D8E RID: 7566
		private readonly c000399 f0013a8;
	}
}
