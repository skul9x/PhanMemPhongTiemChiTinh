using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS027;
using Aspose.Words.NS067;
using Aspose.Words.NS068;
using Aspose.Words.NS069;

namespace Aspose.Words.NS070
{
	// Token: 0x02000598 RID: 1432
	internal class c000612 : c0002d0
	{
		// Token: 0x0600374D RID: 14157 RVA: 0x0012AADC File Offset: 0x00128CDC
		internal c0005ee m000931(c0002d1 p0, c0000ba p1)
		{
			c0005ee c0005ee = new c0005ee(p0.p00013c);
			this.f000129 = new c00060a(c0005ee, p1);
			this.f001af1 = new c00060d(this.f000129);
			this.f001b62 = new c000604(enum000605.f000a31);
			this.f001b63 = new c000604(enum000605.f000f30);
			c00057e.m000f3c(p0.f000f20);
			p0.m0005dd(this);
			return c0005ee;
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x0012AB40 File Offset: 0x00128D40
		internal override void m000917(c0002d1 p0)
		{
			this.f001a4d = p0;
			c0002d2 p = p0.p000232;
			if (p != null && !p.p000234)
			{
				this.m0010fa(p);
			}
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x0012AB70 File Offset: 0x00128D70
		internal override void m000918(c0002d1 p0)
		{
			c0002d2 p = p0.p000232;
			if (p != null && p.p000234)
			{
				this.m0010fa(p);
			}
			if (this.f000129.p00043a.p000083)
			{
				this.f000129.m0010c1(new RectangleF(p0.p000171, p0.p000172, p0.p0000e9, p0.p0000b3), c000612.f001b65);
			}
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x0012ABD8 File Offset: 0x00128DD8
		private void m0010fa(c0002d2 p0)
		{
			if (p0 != null)
			{
				this.f001b63.m0010a8();
				this.f001b63.m0009e2(p0.p000221, p0.p00021d, p0.p00021e, p0.p00021f, p0.p000220);
				this.f001b63.m0010a9(this.f000129);
			}
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x0012AC30 File Offset: 0x00128E30
		internal override void m000919(c0002e2 p0)
		{
			c0005f9 c0005f = this.f000129.m0010bd(p0.p0001ed);
			c0005f.p00048a = c0005f1.m001076(new RectangleF(-p0.p000171, 0f, this.f001a4d.p0000e9, p0.p0000b3));
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x0012AC7C File Offset: 0x00128E7C
		internal override void m00091a(c0002e2 p0)
		{
			this.f000129.m000abd();
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x0012AC8C File Offset: 0x00128E8C
		internal override void m00091b(c0002e3 p0)
		{
			this.f000129.m0010bd(p0.p0001ed);
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x0012ACA0 File Offset: 0x00128EA0
		internal override void m00091c(c0002e3 p0)
		{
			this.f001b62.m0010a9(this.f000129);
			this.f000129.m000abd();
			if (p0.p00024c > 0f)
			{
				c0005f1 c0005f = c0005f1.m001077(new PointF(p0.p00024c, p0.p000172), new PointF(p0.p00024c, p0.p000172 + p0.p00024b));
				c0005f.p000111 = Pens.Black;
				this.f000129.m0010c0(c0005f);
			}
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x0012AD1C File Offset: 0x00128F1C
		internal override void m00091d(c0002de p0)
		{
			c0005f9 c0005f = this.f000129.m0010bd(p0.p0001ed);
			c0005f.p00048a = c0005f1.m001076(new RectangleF(-p0.p000171, 0f, this.f001a4d.p0000e9, p0.p0000b3));
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x0012AD68 File Offset: 0x00128F68
		internal override void m00091e(c0002de p0)
		{
			this.f001b62.m0010a9(this.f000129);
			this.f000129.m000abd();
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x0012AD88 File Offset: 0x00128F88
		internal override void m000921(c0002df p0)
		{
			this.f000129.m0010bd(p0.p0001ed);
			this.f001b64.Push(new c000604(enum000605.f000f2c));
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x0012ADB0 File Offset: 0x00128FB0
		internal override void m000922(c0002df p0)
		{
			this.p0004cb.m0010a9(this.f000129);
			this.f001b64.Pop();
			this.f000129.m000abd();
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x0012ADDC File Offset: 0x00128FDC
		internal override void m000923(c0002e0 p0)
		{
			this.f000129.m0010bd(p0.p0001ed);
			this.p0004cb.m0010a8();
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x0012ADFC File Offset: 0x00128FFC
		internal override void m000924(c0002e0 p0)
		{
			this.f000129.m000abd();
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x0012AE0C File Offset: 0x0012900C
		internal override void m000925(c0002e1 p0)
		{
			this.f000129.m000726(p0.p000218);
			RectangleF p = p0.p000226;
			c00060c.m0010c9(p, p0.p000218, this.f000129);
			c0005f9 c0005f = this.f000129.m0010bd(p0.p0001ed);
			c0005f.p00048a = c0005f1.m001076(p0.p000248);
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x0012AE68 File Offset: 0x00129068
		internal override void m000926(c0002e1 p0)
		{
			this.f000129.m000abd();
			if (!p0.p00024a)
			{
				RectangleF p = p0.p000249;
				c0005c1 p2 = ((c0005cd)p0.f000f20).p000212;
				int p00034e = p2.p00022b.p00034e;
				if (1 < p00034e)
				{
					int[] p3 = p2.p000212.p000212.p000464;
					int num = p2.m000fcd();
					for (int i = 0; i < p00034e; i++)
					{
						Border p4 = (i == 0) ? p0.p00021d : Border.f0014c8;
						Border p5 = (i >= p00034e - 1) ? p0.p00021e : Border.f0014c8;
						p.Width = c000603.m00109b(p3[i + num]);
						this.p0004cb.m0009e2(p, p4, p5, p0.p00021f, p0.p000220);
						p.X = p.Right;
					}
				}
				else
				{
					this.p0004cb.m0009e2(p, p0.p00021d, p0.p00021e, p0.p00021f, p0.p000220);
				}
				this.f000129.m000727(p0.p000218);
			}
			this.m0010fb(p0);
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x0012AF84 File Offset: 0x00129184
		private void m0010fb(c0002e1 p0)
		{
			c0005cd c0005cd = (c0005cd)p0.f000f20;
			if (c0005cd.p000470)
			{
				c0005cd shared = c0005d0.m001001(c0005cd, false);
				c0002e1 c0002e = new c0002e1(shared, c0005cd);
				c0002e.m0005dd(this);
			}
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x0012AFBC File Offset: 0x001291BC
		internal override void m00091f(c0002ce p0)
		{
			this.f000129.m000726(p0.p000218);
			c00060c.m0010c9(p0.p000226, p0.p000218, this.f000129);
			this.f000129.m0010bd(p0.p0001ed);
			if (p0.p000219 != null)
			{
				c0005fc p = new c0005fc(this.f000129.m000600(new PointF(0f, 0f)), p0.p000219.p00022f, p0.p000219.p000230);
				this.f000129.m0010c0(p);
			}
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x0012B050 File Offset: 0x00129250
		internal override void m000920(c0002ce p0)
		{
			this.f000129.m000abd();
			float[] barTabPositions = p0.p00021c.GetBarTabPositions();
			this.m0010fc(barTabPositions, p0.p000224, p0.p000222);
			this.m0010fe(p0);
			this.f000129.m000727(p0.p000218);
			if (this.f000129.p00043a.p000082)
			{
				this.f000129.m0010c1(p0.p000221, c000612.f001b68);
			}
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x0012B0C8 File Offset: 0x001292C8
		private void m0010fc(float[] p0, float p1, float p2)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				this.f000129.m0010c0(c000612.m0010fd(p0[i], p1, p2));
			}
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x0012B0F8 File Offset: 0x001292F8
		internal static c0005f1 m0010fd(float p0, float p1, float p2)
		{
			c0005f1 c0005f = c0005f1.m001077(new PointF(p0, p1), new PointF(p0, p1 + p2));
			c0005f.p000111 = Pens.Black;
			return c0005f;
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x0012B128 File Offset: 0x00129328
		private void m0010fe(c0002ce p0)
		{
			if (p0.p00021a)
			{
				this.f001b62.m0010a8();
				this.f001b62.m0009e2(p0.p000221, p0.p00021d, p0.p00021e, p0.p00021f, p0.p000220);
				if (!p0.p00021b)
				{
					this.f001b62.m0010a9(this.f000129);
					return;
				}
			}
			else
			{
				this.f001b62.m0010a9(this.f000129);
			}
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x0012B19C File Offset: 0x0012939C
		internal override void m000927(c0002d5 p0)
		{
			this.f001af1.m0010cc(p0);
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x0012B1AC File Offset: 0x001293AC
		internal override void m000928(c0002d5 p0)
		{
			this.f001af1.m0010cd();
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x0012B1BC File Offset: 0x001293BC
		internal override void m000929(c0002d6 p0)
		{
			this.f001af1.m0010ce(p0);
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x0012B1CC File Offset: 0x001293CC
		internal override void m00092a(c0002dc p0)
		{
			this.f001af1.m0010cf(p0);
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x0012B1DC File Offset: 0x001293DC
		internal override void m00092b(c0002d7 p0)
		{
			this.f001af1.m0010d0(p0);
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x0012B1EC File Offset: 0x001293EC
		internal override void m00092c(c0002da p0)
		{
			this.f001af1.m0010d1(p0);
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x0012B1FC File Offset: 0x001293FC
		internal override void m00092d(c0002d8 p0)
		{
			this.f001af1.m0010d2(p0);
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x0012B20C File Offset: 0x0012940C
		internal override void m00092e(c0002d9 p0)
		{
			if (p0.p000245)
			{
				this.f001af1.m0010d3(p0);
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x0600376B RID: 14187 RVA: 0x0012B224 File Offset: 0x00129424
		private c000604 p0004cb
		{
			get
			{
				return (c000604)this.f001b64.Peek();
			}
		}

		// Token: 0x0400280D RID: 10253
		private c00060a f000129;

		// Token: 0x0400280E RID: 10254
		private c00060d f001af1;

		// Token: 0x0400280F RID: 10255
		private c000604 f001b62;

		// Token: 0x04002810 RID: 10256
		private c000604 f001b63;

		// Token: 0x04002811 RID: 10257
		private c0002d1 f001a4d;

		// Token: 0x04002812 RID: 10258
		private readonly Stack f001b64 = new Stack();

		// Token: 0x04002813 RID: 10259
		private static readonly Color f001b65 = Color.Blue;

		// Token: 0x04002814 RID: 10260
		private static readonly Color f001b66 = Color.Yellow;

		// Token: 0x04002815 RID: 10261
		private static readonly Color f001b67 = Color.Brown;

		// Token: 0x04002816 RID: 10262
		private static readonly Color f001b68 = Color.Red;

		// Token: 0x04002817 RID: 10263
		private static readonly Color f001b69 = Color.Green;
	}
}
