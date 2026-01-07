using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;
using Aspose.Words.NS058;

namespace Aspose.Words.NS056
{
	// Token: 0x0200046D RID: 1133
	internal class c0004e4
	{
		// Token: 0x06002885 RID: 10373 RVA: 0x000DF240 File Offset: 0x000DD440
		private c0004e4(c0004f0 context)
		{
			this.f001777 = c000526.Create();
			this.f000129 = context;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x000DF25C File Offset: 0x000DD45C
		internal c0004e4(c0004f0 context, ShapeBase shape) : this(context)
		{
			this.f00012c = shape;
			Shape shape2 = this.f00012c as Shape;
			if (shape2 != null && shape2.CanHaveImage && shape2.ImageData.p0002e3)
			{
				ImageData imageData = shape2.ImageData;
				this.f000f61 = imageData.Borders;
				this.f000174 = imageData.ImageBytes;
				this.f0006cd = c0001c1.m00060e(this.f000174);
				this.f001773 = c0001c3.m00065f((double)this.f0006cd.p000179 * imageData.CropLeft);
				this.f001774 = c0001c3.m00065f((double)this.f0006cd.p000179 * imageData.CropRight);
				this.f001775 = c0001c3.m00065f((double)this.f0006cd.p00017a * imageData.CropTop);
				this.f001776 = c0001c3.m00065f((double)this.f0006cd.p00017a * imageData.CropBottom);
			}
			SizeF sizeInPoints = this.f00012c.SizeInPoints;
			this.f001771 = c00026e.m00040b((double)sizeInPoints.Width);
			this.f001772 = c00026e.m00040b((double)sizeInPoints.Height);
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x000DF380 File Offset: 0x000DD580
		internal c0004e4(c0004f0 context, byte[] imageBytes) : this(context)
		{
			this.f000174 = imageBytes;
			this.f0006cd = c0001c1.m00060e(this.f000174);
			this.f001771 = this.f0006cd.p000179;
			this.f001772 = this.f0006cd.p00017a;
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x000DF3D0 File Offset: 0x000DD5D0
		internal static c0004e4 m000cae(c0004f0 p0, ShapeBase p1)
		{
			c0004e4 c0004e = new c0004e4(p0, p1);
			c0004e.f001770 = true;
			c0004e.f001775 = -c0004e.f001772;
			c0004e.f001776 = c0004e.f001772;
			return c0004e;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x000DF408 File Offset: 0x000DD608
		internal void m000006(bool p0)
		{
			this.m000006(p0, enum00029f.f0008fd);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x000DF418 File Offset: 0x000DD618
		internal void m000006(bool p0, enum00029f p1)
		{
			c0004e6 p2 = this.f000129.p000277;
			p2.m000cc7("\\pict");
			if (p0 && this.f00012c != null)
			{
				p2.m000cc7("\\*\\picprop");
				c0004e8 c0004e = new c0004e8(this.f000129);
				if (this.f001770)
				{
					c0004e.m000cdb(this.f00012c);
				}
				else
				{
					c0004e.m000006(this.f00012c);
				}
				p2.m000cc8();
			}
			enum0002b8 enum0002b = c0001c1.m000607(this.f000174);
			if (enum0002b == enum0002b8.f000b9e)
			{
				if (this.f000174 != null)
				{
					this.f000174 = c0001c1.m000631(this.f000174);
				}
				enum0002b = enum0002b8.f000741;
			}
			if (this.f000f61 != null)
			{
				this.m000a3e();
			}
			p2.m000cc4("\\defshp", this.f00012c != null && this.f00012c.IsWordArt);
			if (this.f000174 != null)
			{
				this.m000cb3(enum0002b);
				int num = c0001c3.m00065f(100.0 * (double)this.f001771 / (double)(this.f0006cd.p000179 - this.f001773 - this.f001774));
				int num2 = c0001c3.m00065f(100.0 * (double)this.f001772 / (double)(this.f0006cd.p00017a - this.f001775 - this.f001776));
				if (enum0002b == enum0002b8.f000b99 || num > 6553 || num2 > 6553)
				{
					this.m000caf(this.f001771, this.f001772, 100, 100);
				}
				else
				{
					this.m000caf(this.f0006cd.p000179, this.f0006cd.p00017a, num, num2);
				}
				p2.m000cc3("\\piccropl", this.f001773);
				p2.m000cc3("\\piccropr", this.f001774);
				p2.m000cc3("\\piccropt", this.f001775);
				p2.m000cc3("\\piccropb", this.f001776);
				byte[] p3 = this.f001777.ComputeHash(this.f000174);
				int p4 = (int)((p1 != enum00029f.f0008fd) ? p1 : ((enum00029f)c0004e4.m000cb1(p3)));
				p2.m000cc3("\\bliptag", p4);
				if (enum0002b == enum0002b8.f000741)
				{
					p2.m000cc3("\\blipupi", (int)this.f0006cd.p0000f4);
				}
				p2.m000cc7("\\*\\blipuid");
				p2.m000cce(p3);
				p2.m000cc8();
				byte[] p5 = c0001c1.m00062f(this.f000174);
				p2.m000cce(p5);
			}
			else if (this.f001771 > 0 && this.f001772 > 0)
			{
				this.m000cb3(enum0002b8.f000741);
				p2.m000cc3("\\picwgoal", this.f001771);
				p2.m000cc3("\\pichgoal", this.f001772);
				p2.m000cce(c0001c1.m000632(this.f001771, this.f001772));
			}
			else
			{
				this.m000cb3(enum0002b8.f000b9c);
			}
			p2.m000cc8();
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000DF6C8 File Offset: 0x000DD8C8
		private void m000caf(int p0, int p1, int p2, int p3)
		{
			c0004e6 p4 = this.f000129.p000277;
			p4.m000cc3("\\picw", c0004e4.m000cb0(p0));
			p4.m000cc3("\\pich", c0004e4.m000cb0(p1));
			p4.m000cc3("\\picwgoal", p0);
			p4.m000cc3("\\pichgoal", p1);
			p4.m000cc3("\\picscalex", p2);
			p4.m000cc3("\\picscaley", p3);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000DF734 File Offset: 0x000DD934
		private static int m000cb0(int p0)
		{
			return c0001c3.m00065f(c00026e.m000807(p0) * 100.0);
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x000DF74C File Offset: 0x000DD94C
		private static int m000cb1(byte[] p0)
		{
			return (int)p0[0] << 24 | (int)p0[1] << 16 | (int)p0[2] << 8 | (int)p0[3];
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x000DF768 File Offset: 0x000DD968
		private void m000a3e()
		{
			this.m000cb2(BorderType.Left, "\\brdrl");
			this.m000cb2(BorderType.Right, "\\brdrr");
			this.m000cb2(BorderType.Top, "\\brdrt");
			this.m000cb2(BorderType.Bottom, "\\brdrb");
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x000DF79C File Offset: 0x000DD99C
		private void m000cb2(BorderType p0, string p1)
		{
			Border border = this.f000f61[p0];
			if (border.IsVisible)
			{
				this.f000129.p000277.m000cc3(p1);
				c0004e9.m000cef(this.f000129, border);
			}
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x000DF7DC File Offset: 0x000DD9DC
		private void m000cb3(enum0002b8 p0)
		{
			switch (p0)
			{
			case enum0002b8.f00078f:
			case enum0002b8.f000b9e:
				break;
			case enum0002b8.f000b99:
				this.f000129.p000277.m000cc3("\\emfblip");
				return;
			case enum0002b8.f000741:
				this.f000129.p000277.m000cc3("\\wmetafile8");
				return;
			case enum0002b8.f000b9a:
				this.f000129.p000277.m000cc3("\\macpict");
				break;
			case enum0002b8.f000b9c:
				this.f000129.p000277.m000cc3("\\jpegblip");
				return;
			case enum0002b8.f000b9b:
				this.f000129.p000277.m000cc3("\\pngblip");
				return;
			default:
				return;
			}
		}

		// Token: 0x04002116 RID: 8470
		private readonly c0004f0 f000129;

		// Token: 0x04002117 RID: 8471
		private readonly ShapeBase f00012c;

		// Token: 0x04002118 RID: 8472
		private bool f001770;

		// Token: 0x04002119 RID: 8473
		private readonly c000202 f0006cd;

		// Token: 0x0400211A RID: 8474
		private readonly int f001771;

		// Token: 0x0400211B RID: 8475
		private readonly int f001772;

		// Token: 0x0400211C RID: 8476
		private readonly int f001773;

		// Token: 0x0400211D RID: 8477
		private readonly int f001774;

		// Token: 0x0400211E RID: 8478
		private int f001775;

		// Token: 0x0400211F RID: 8479
		private int f001776;

		// Token: 0x04002120 RID: 8480
		private readonly BorderCollection f000f61;

		// Token: 0x04002121 RID: 8481
		private byte[] f000174;

		// Token: 0x04002122 RID: 8482
		private readonly c000526 f001777;
	}
}
