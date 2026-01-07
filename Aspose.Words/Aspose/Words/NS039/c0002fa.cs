using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS068;

namespace Aspose.Words.NS039
{
	// Token: 0x02000376 RID: 886
	internal class c0002fa : c00017c
	{
		// Token: 0x06002072 RID: 8306 RVA: 0x000AC474 File Offset: 0x000AA674
		private c0002fa(c000179 metafileInfo, c00017f player, PointF dstOriginPoints, SizeF dstSizePoints)
		{
			this.f000129 = player;
			this.f000fb0 = new c0005f9();
			this.f000fb1 = this.f000fb0;
			RectangleF p0000f = metafileInfo.p0000f6;
			float m = dstSizePoints.Width / p0000f.Width;
			float m2 = dstSizePoints.Height / p0000f.Height;
			this.f000fb1.p000489 = new Matrix(m, 0f, 0f, m2, dstOriginPoints.X, dstOriginPoints.Y);
			this.f000fb1.p000489.Translate(-p0000f.X, -p0000f.Y);
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000AC524 File Offset: 0x000AA724
		public static c0005f9 m000993(byte[] p0, PointF p1, SizeF p2)
		{
			return c0002fa.m000993(new c000179(p0), p1, p2);
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000AC534 File Offset: 0x000AA734
		public static c0005f9 m000993(c000179 p0, PointF p1, SizeF p2)
		{
			c00017f c00017f = c00017f.m0004d0(p0.p0000ed);
			c0002fa c0002fa = new c0002fa(p0, c00017f, p1, p2);
			c00017f.m0004d1(p0, c0002fa);
			return c0002fa.p00025b;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000AC568 File Offset: 0x000AA768
		internal override void m0001af()
		{
			SizeF p0000f = this.f000129.p0000fb.p0000f7;
			this.f000129.m0004d6(p0000f);
			this.f000129.p0000fc.m00055c(p0000f);
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000AC5A4 File Offset: 0x000AA7A4
		internal override void m0004c5(PointF p0, string p1)
		{
			this.m0003d1(p0, p1);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000AC5B0 File Offset: 0x000AA7B0
		internal override void m0004b7(PointF p0, string p1)
		{
			this.m0003d1(p0, p1);
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000AC5BC File Offset: 0x000AA7BC
		private void m0003d1(PointF p0, string p1)
		{
			bool flag = (this.f000129.p0000fc.p000119 & enum000278.f000bfa) != enum000278.f000bf9;
			if (flag && p0 == this.f000fac)
			{
				p0 = this.f000129.p0000fe;
			}
			this.f000fac = p0;
			c00019d p0000fc = this.f000129.p0000fc;
			SizeF sizeF = p0000fc.m000559(p1);
			c0005ef c0005ef = new c0005ef(p0000fc.p000114, p0000fc.p000118, Color.Empty, p0, p1, sizeF, (float)p0000fc.p00011e);
			PointF p0001ed = p0;
			c0005ef.p000489 = p0000fc.m000560(ref p0001ed, sizeF, c0005ef.p000237);
			c0005ef.p0001ed = p0001ed;
			this.m0009a4(c0005ef);
			this.f000fb1.m000063(c0005ef);
			if (flag)
			{
				this.f000129.p0000fe = new PointF(p0.X + sizeF.Width, p0.Y);
			}
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000AC69C File Offset: 0x000AA89C
		internal override void m0004c3(PointF p0, Color p1)
		{
			c0005f1 c0005f = c0005f1.m001077(p0, p0);
			c0005f.p000111 = new Pen(p1);
			this.m0009a3(c0005f, false, false);
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000AC6C8 File Offset: 0x000AA8C8
		internal override void m0004ba(PointF p0)
		{
			if (this.f000fae)
			{
				this.m0009a5();
				PointF[] p = new PointF[]
				{
					this.f000129.p0000fe,
					p0
				};
				this.f000faf.m001079(p);
				return;
			}
			c0005f1 p2 = c0005f1.m001077(this.f000129.p0000fe, p0);
			this.m0009a3(p2, true, false);
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000AC738 File Offset: 0x000AA938
		internal override void m0004c1(RectangleF p0)
		{
			c0005f1 p = c0005f1.m001076(p0);
			this.m0009a3(p, true, true);
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000AC758 File Offset: 0x000AA958
		internal void m000994(RectangleF p0)
		{
			c0005f1 p = c0005f1.m001076(p0);
			this.m0009a3(p, true, false);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000AC778 File Offset: 0x000AA978
		internal override void m0004b8(RectangleF p0)
		{
			c0005f1 p = c0005f1.m001076(p0);
			this.m0009a3(p, false, true);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000AC798 File Offset: 0x000AA998
		internal override void m0004b9(c00017d p0, Pen p1, Brush p2)
		{
			c0005f1 c0005f = new c0005f1();
			foreach (object obj in p0.p00057f)
			{
				RectangleF p3 = (RectangleF)obj;
				c0005f.m000063(c0005f2.m001076(p3));
			}
			this.m0009a3(c0005f, p1, p2);
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000AC808 File Offset: 0x000AAA08
		internal override void m0004be(PointF[] p0)
		{
			if (this.f000fae)
			{
				this.m0009a5();
				this.f000faf.m001079(p0);
				return;
			}
			c0005f1 p = c0002fb.m0009aa(p0, false);
			this.m0009a3(p, true, false);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000AC844 File Offset: 0x000AAA44
		internal override void m0004bc(PointF[] p0)
		{
			if (this.f000fae)
			{
				this.m0009a5();
				this.f000faf.m00107c(p0);
				return;
			}
			c0005f1 p = c0002fb.m0009ac(p0);
			this.m0009a3(p, true, false);
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000AC87C File Offset: 0x000AAA7C
		internal override void m0004c0(PointF[][] p0)
		{
			if (this.f000fae)
			{
				for (int i = 0; i < p0.GetLength(0); i++)
				{
					this.m0009a5();
					this.f000faf.m001079(p0[i]);
					this.m0009a7(false);
				}
				return;
			}
			c0005f1 p = c0002fb.m0009ab(p0, false);
			this.m0009a3(p, true, false);
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000AC8D0 File Offset: 0x000AAAD0
		internal override void m0004bd(PointF[] p0)
		{
			if (this.f000fae)
			{
				this.m0009a5();
				this.f000faf.m001079(p0);
				this.m0009a7(true);
				return;
			}
			c0005f1 p = c0002fb.m0009aa(p0, true);
			this.m0009a3(p, true, true);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000AC910 File Offset: 0x000AAB10
		internal void m000995(PointF[] p0)
		{
			c0005f1 p = c0002fb.m0009aa(p0, true);
			this.m0009a3(p, false, true);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000AC930 File Offset: 0x000AAB30
		internal void m000996(PointF[] p0)
		{
			c0005f1 p = c0002fb.m0009aa(p0, true);
			this.m0009a3(p, true, false);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000AC950 File Offset: 0x000AAB50
		internal override void m0004bf(PointF[][] p0)
		{
			if (this.f000fae)
			{
				for (int i = 0; i < p0.GetLength(0); i++)
				{
					this.m0009a5();
					this.f000faf.m001079(p0[i]);
					this.m0009a7(true);
				}
				return;
			}
			c0005f1 p = c0002fb.m0009ab(p0, true);
			this.m0009a3(p, true, true);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000AC9A4 File Offset: 0x000AABA4
		internal override void m0004b4(RectangleF p0, PointF p1, PointF p2)
		{
			c0005f1 p3 = c0002fb.m0009ad(p0, p1, p2);
			this.m0009a3(p3, true, false);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000AC9C4 File Offset: 0x000AABC4
		internal void m000997(RectangleF p0, float p1, float p2)
		{
			c0005f1 p3 = c0002fb.m0009ad(p0, p1, p2);
			this.m0009a3(p3, true, false);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000AC9E4 File Offset: 0x000AABE4
		internal override void m0004b6(RectangleF p0)
		{
			c0005f1 p = c0002fb.m0009ae(p0);
			this.m0009a3(p, true, true);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000ACA04 File Offset: 0x000AAC04
		internal void m000998(RectangleF p0)
		{
			c0005f1 p = c0002fb.m0009ae(p0);
			this.m0009a3(p, true, false);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000ACA24 File Offset: 0x000AAC24
		internal void m000999(RectangleF p0)
		{
			c0005f1 p = c0002fb.m0009ae(p0);
			this.m0009a3(p, false, true);
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000ACA44 File Offset: 0x000AAC44
		internal override void m0004bb(RectangleF p0, PointF p1, PointF p2)
		{
			c0005f1 p3 = c0002fb.m0009af(p0, p1, p2);
			this.m0009a3(p3, true, true);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000ACA64 File Offset: 0x000AAC64
		internal void m00099a(RectangleF p0, float p1, float p2)
		{
			c0005f1 p3 = c0002fb.m0009af(p0, p1, p2);
			this.m0009a3(p3, true, false);
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000ACA84 File Offset: 0x000AAC84
		internal void m00099b(RectangleF p0, float p1, float p2)
		{
			c0005f1 p3 = c0002fb.m0009af(p0, p1, p2);
			this.m0009a3(p3, false, true);
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000ACAA4 File Offset: 0x000AACA4
		internal void m00099c(PointF[] p0, float p1)
		{
			PointF[] p2 = c0002fb.m0009b3(p0, false, p1);
			this.m00099e(p2);
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000ACAC4 File Offset: 0x000AACC4
		internal void m00099d(PointF[] p0, float p1)
		{
			PointF[] p2 = c0002fb.m0009b3(p0, true, p1);
			this.m00099e(p2);
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000ACAE4 File Offset: 0x000AACE4
		internal void m00099e(PointF[] p0)
		{
			c0005f1 p = c0002fb.m0009ac(p0);
			this.m0009a3(p, true, false);
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000ACB04 File Offset: 0x000AAD04
		internal void m00099f(PointF[] p0, float p1)
		{
			PointF[] p2 = c0002fb.m0009b3(p0, true, p1);
			this.m0009a0(p2);
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000ACB24 File Offset: 0x000AAD24
		internal void m0009a0(PointF[] p0)
		{
			c0005f1 p = c0002fb.m0009ac(p0);
			this.m0009a3(p, false, true);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000ACB44 File Offset: 0x000AAD44
		internal void m0009a1(PointF[] p0, enum0002fc[] p1, bool p2)
		{
			c0005f1 p3 = c0002fb.m0009b4(p0, p1, p2);
			this.m0009a3(p3, true, false);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000ACB64 File Offset: 0x000AAD64
		internal void m0009a2(PointF[] p0, enum0002fc[] p1, bool p2)
		{
			c0005f1 p3 = c0002fb.m0009b4(p0, p1, p2);
			this.m0009a3(p3, false, true);
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000ACB84 File Offset: 0x000AAD84
		internal override void m0004b5(RectangleF p0, PointF p1, PointF p2)
		{
			c0005f1 p3 = c0002fb.m0009b0(p0, p1, p2);
			this.m0009a3(p3, true, true);
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000ACBA4 File Offset: 0x000AADA4
		internal override void m0004c2(RectangleF p0, SizeF p1)
		{
			c0005f1 p2 = c0002fb.m0009b1(p0, p1);
			this.m0009a3(p2, true, true);
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000ACBC4 File Offset: 0x000AADC4
		internal override void m0004c4(RectangleF p0, RectangleF p1, byte[] p2)
		{
			c0005f9 c0005f = new c0005f9();
			PointF origin = new PointF(p1.Left, p1.Top);
			SizeF imageSize = new SizeF(p1.Width, p1.Height);
			c0005fa p3 = new c0005fa(origin, imageSize, p2);
			c0005f.m000063(p3);
			c0005f.p000489 = this.f000129.p0000fc.p000127.Clone();
			this.f000fb1.m000063(c0005f);
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000ACC3C File Offset: 0x000AAE3C
		internal override void m0004c6(RectangleF p0, RectangleF p1, Matrix p2, Color p3, enum000196 p4, byte[] p5)
		{
			c0005f9 c0005f = new c0005f9();
			PointF origin = new PointF(p1.Left, p1.Top);
			SizeF imageSize = new SizeF(p1.Width, p1.Height);
			c0005fa p6 = new c0005fa(origin, imageSize, p5);
			c0005f.m000063(p6);
			c0005f.p000489 = this.f000129.p0000fc.p000127.Clone();
			c0005f.p000489.Multiply(p2);
			this.f000fb1.m000063(c0005f);
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x000ACCC0 File Offset: 0x000AAEC0
		private void m0009a3(c0005f1 p0, bool p1, bool p2)
		{
			c00019d p0000fc = this.f000129.p0000fc;
			Pen p3 = p1 ? p0000fc.p000111 : null;
			Brush p4 = p2 ? p0000fc.p000112 : null;
			this.m0009a3(p0, p3, p4);
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x000ACCFC File Offset: 0x000AAEFC
		private void m0009a3(c0005f1 p0, Pen p1, Brush p2)
		{
			if (p1 == null && p2 == null)
			{
				return;
			}
			p0.p000111 = p1;
			p0.p000112 = p2;
			c00019d p0000fc = this.f000129.p0000fc;
			p0.p00011b = c00017f.m0004dc(p0000fc.p00011b);
			p0.p000489 = p0000fc.p000127.Clone();
			this.f000fb1.m000063(p0);
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000ACD5C File Offset: 0x000AAF5C
		internal override void m0004cf(enum00019c p0)
		{
			if (this.f000fae)
			{
				this.f000fad.p00011b = c00017f.m0004dc(this.f000129.p0000fc.p00011b);
			}
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x000ACD88 File Offset: 0x000AAF88
		private void m0009a4(c0005ef p0)
		{
			RectangleF p = new RectangleF(p0.p0001ed, p0.p00013c);
			c0005f1 c0005f = c0005f1.m001076(p);
			c0005f.p000112 = new SolidBrush(this.f000129.p0000fc.p000116);
			c0005f.p000489 = p0.p000489.Clone();
			c0005f.p000489.Translate(0f, -p0.p000237.p000140);
			this.f000fb1.m000063(c0005f);
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x000ACE04 File Offset: 0x000AB004
		internal c0005f9 p00025b
		{
			get
			{
				return this.f000fb0;
			}
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x000ACE0C File Offset: 0x000AB00C
		private void m0009a5()
		{
			if (this.f000faf == null)
			{
				this.f000faf = new c0005f2();
			}
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000ACE24 File Offset: 0x000AB024
		internal override void m0004ca()
		{
			this.m0009a7(true);
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000ACE30 File Offset: 0x000AB030
		internal override void m0004c8()
		{
			this.f000fae = true;
			this.f000fad = new c0005f1();
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000ACE44 File Offset: 0x000AB044
		internal override void m0004c9()
		{
			this.m0009a7(false);
			this.m0009a6();
			this.f000fae = false;
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x000ACE5C File Offset: 0x000AB05C
		internal override void m0004c7()
		{
			this.m0009a6();
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x000ACE64 File Offset: 0x000AB064
		private void m0009a6()
		{
			if (this.f000fae && this.f000fad.p000489 == null)
			{
				this.f000fad.p000489 = this.f000129.p0000fc.p000127.Clone();
			}
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x000ACE9C File Offset: 0x000AB09C
		private void m0009a7(bool p0)
		{
			if (this.f000faf == null)
			{
				return;
			}
			this.f000faf.p00048c = p0;
			this.f000fad.m000063(this.f000faf);
			this.f000faf = null;
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x000ACECC File Offset: 0x000AB0CC
		internal override void m0004cb()
		{
			Brush p = this.f000129.p0000fc.p000112;
			if (this.f000fad == null || p == null)
			{
				return;
			}
			this.m0009a7(true);
			this.f000fad.p000112 = p;
			this.m0009a8();
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x000ACF10 File Offset: 0x000AB110
		internal override void m0004cc()
		{
			Pen p = this.f000129.p0000fc.p000111;
			if (this.f000fad == null || p == null)
			{
				return;
			}
			this.m0009a7(false);
			this.f000fad.p000111 = p;
			this.m0009a8();
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000ACF54 File Offset: 0x000AB154
		internal override void m0004cd()
		{
			Brush p = this.f000129.p0000fc.p000112;
			Pen p2 = this.f000129.p0000fc.p000111;
			if (this.f000fad == null || (p == null && p2 == null))
			{
				return;
			}
			this.m0009a7(false);
			this.f000fad.p000112 = p;
			this.f000fad.p000111 = p2;
			this.m0009a8();
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000ACFB8 File Offset: 0x000AB1B8
		private void m0009a8()
		{
			this.f000fb1.m000063(this.f000fad);
			this.f000fad = null;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000ACFD4 File Offset: 0x000AB1D4
		internal override void m0004ce(enum000199 p0)
		{
			if (this.f000fad == null)
			{
				return;
			}
			this.m0009a7(true);
			this.m0009a9(this.f000fad);
			this.f000fad = null;
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x000ACFFC File Offset: 0x000AB1FC
		internal override void m0004b2()
		{
			c0005f9 p = new c0005f9();
			this.f000fb1.m000063(p);
			this.f000fb1 = p;
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x000AD024 File Offset: 0x000AB224
		internal override void m0004b3()
		{
			c00019d p0000fc = this.f000129.p0000fc;
			if (p0000fc.p000129 && this.f000fb1.p00048a == null)
			{
				c0005f1 c0005f = new c0005f1();
				RectangleF[] regionScans = p0000fc.p000128.GetRegionScans(c0002fa.f000fb2);
				foreach (RectangleF p in regionScans)
				{
					c0005f.m000063(c0005f2.m001076(p));
				}
				c0005f.p000489 = p0000fc.f0008b5;
				this.m0009a9(c0005f);
			}
			this.f000fb1 = (c0005f9)this.f000fb1.p000212;
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000AD0C4 File Offset: 0x000AB2C4
		private void m0009a9(c0005f1 p0)
		{
			if (p0.p000489 != null)
			{
				p0.m000027(p0.p000489);
				p0.p000489 = null;
			}
			this.f000fb1.p00048a = p0;
		}

		// Token: 0x04001A6A RID: 6762
		private PointF f000fac;

		// Token: 0x04001A6B RID: 6763
		private readonly c00017f f000129;

		// Token: 0x04001A6C RID: 6764
		private c0005f1 f000fad;

		// Token: 0x04001A6D RID: 6765
		private bool f000fae;

		// Token: 0x04001A6E RID: 6766
		private c0005f2 f000faf;

		// Token: 0x04001A6F RID: 6767
		private readonly c0005f9 f000fb0;

		// Token: 0x04001A70 RID: 6768
		private c0005f9 f000fb1;

		// Token: 0x04001A71 RID: 6769
		private static readonly Matrix f000fb2 = new Matrix();
	}
}
