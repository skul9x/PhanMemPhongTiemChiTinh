using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D3 RID: 1491
	internal class c000653 : c000623
	{
		// Token: 0x060039AB RID: 14763 RVA: 0x00134E18 File Offset: 0x00133018
		public c000653(c000624 context, float width, float height) : base(context)
		{
			this.f00072f = width;
			this.f0006b6 = height;
			this.f001c75 = new c00062f(this.f000129, false);
			this.f001c76 = new c000654(this.f001c75);
			this.f001c77 = new c000655(this.f000129, this.f001c75);
			this.f001c16 = new c000640(this.f000129, this.f000129.p0004df, this.f001c75);
			this.f000129.p0004e9.m00114b();
			this.f000129.p0004e9.m00114e(new Matrix(1f, 0f, 0f, -1f, 0f, this.f0006b6), this.f001c75);
		}

		// Token: 0x060039AC RID: 14764 RVA: 0x00134EE0 File Offset: 0x001330E0
		public void m001133()
		{
			this.f001c77.m0011b3();
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x00134EF0 File Offset: 0x001330F0
		public void m0011a0(c0005f9 p0)
		{
			this.f001c77.m0011b3();
			this.m0011ab(p0, false);
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x00134F08 File Offset: 0x00133108
		public void m0011a1(c0005f9 p0)
		{
			this.m0011ac(p0, false);
			if (p0.p000495 != null)
			{
				this.m0011ad(p0.p000495);
			}
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x00134F28 File Offset: 0x00133128
		public void m0010d4(c0005ef p0)
		{
			this.m0011ab(p0, false);
			this.f001c77.m0011b1(p0);
			if (p0.p000495 != null)
			{
				this.m0011ad(p0.p000495);
			}
			this.m0011ac(p0, false);
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x00134F5C File Offset: 0x0013315C
		public void m0011a2(c0005f1 p0)
		{
			this.f001c77.m0011b3();
			bool p = p0.p000111 != null;
			this.m0011ab(p0, p);
			if (p0.p000112 != null)
			{
				this.f001c16.m001187(p0.p000112, false);
			}
			if (p0.p000111 != null)
			{
				this.f001c16.m001186(p0.p000111);
			}
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x00134FBC File Offset: 0x001331BC
		public void m0011a3(c0005f1 p0)
		{
			this.f001c75.m001137(c000653.m0011a4(p0));
			bool p = p0.p000111 != null;
			this.m0011ac(p0, p);
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x00134FF0 File Offset: 0x001331F0
		private static string m0011a4(c0005f1 p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (p0.p000112 != null && p0.p000111 != null)
			{
				stringBuilder.Append(p0.p00048b ? "b" : "B");
				if (p0.p00011b == FillMode.Alternate)
				{
					stringBuilder.Append("*");
				}
			}
			else if (p0.p000112 != null)
			{
				stringBuilder.Append("f");
				if (p0.p00011b == FillMode.Alternate)
				{
					stringBuilder.Append("*");
				}
			}
			else if (p0.p000111 != null)
			{
				stringBuilder.Append(p0.p00048b ? "s" : "S");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x00135098 File Offset: 0x00133298
		public void m0011a5(c0005f2 p0)
		{
			this.f001c76.VisitPathFigureStart(p0);
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x001350A8 File Offset: 0x001332A8
		public void m0011a6(c0005f2 p0)
		{
			this.f001c76.VisitPathFigureEnd(p0);
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x001350B8 File Offset: 0x001332B8
		public void m0011a7(c0005f3 p0)
		{
			this.f001c76.VisitPolyLineSegment(p0);
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x001350C8 File Offset: 0x001332C8
		public void m0011a8(c0005f6 p0)
		{
			this.f001c76.VisitBezierSegment(p0);
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x001350D8 File Offset: 0x001332D8
		public void m0011a9(c0005fa p0)
		{
			this.f001c77.m0011b3();
			this.f001c16.m0007c5(new c000658(p0.p00003d), p0.p0001ed, p0.p00013c);
			if (p0.p000495 != null)
			{
				this.m0011ad(p0.p000495);
			}
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x00135128 File Offset: 0x00133328
		internal void m0011aa(c000652 p0)
		{
			if (this.f001c78 == null)
			{
				this.f001c78 = new c000643();
			}
			this.f001c78.Add(p0.p0004e4);
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x00135150 File Offset: 0x00133350
		public override void WriteToPdf(c000621 writer)
		{
			this.m001169(writer);
			this.f001c75.WriteToPdf(writer);
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x00135168 File Offset: 0x00133368
		private void m001169(c000621 p0)
		{
			p0.m0013e4(this);
			p0.m001138();
			p0.m00113a("/Type", "/Page");
			p0.m00113a("/Parent", this.f000129.p0004e2.p0004e4);
			p0.m00113a("/Contents", this.f001c75.p0004e4);
			p0.m00113a("/MediaBox", new RectangleF(0f, 0f, this.f00072f, this.f0006b6));
			if (this.f000129.p0004e9.p0004ec && !this.f000129.p0004ea)
			{
				p0.m00113a("/Group", "<</Type/Group/S/Transparency/CS/DeviceRGB>>");
			}
			if (this.f001c78 != null)
			{
				p0.m000006("/Annots");
				this.f001c78.m00118e(p0);
			}
			p0.m001139();
			p0.m0013e5();
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x00135244 File Offset: 0x00133444
		private void m0011ab(i0005f0 p0, bool p1)
		{
			if (p1 || c000601.m001081(p0))
			{
				this.f000129.p0004e9.m00114c(this.f001c75);
				if (c000601.m001082(p0))
				{
					this.f000129.p0004e9.m00114e(p0.p000489, this.f001c75);
				}
				if (c000601.m001083(p0))
				{
					c000654 visitor = new c000654(this.f001c75);
					p0.p00048a.Accept(visitor);
					this.f001c75.m001137("W n");
				}
			}
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x001352C8 File Offset: 0x001334C8
		private void m0011ac(i0005f0 p0, bool p1)
		{
			if (p1 || c000601.m001081(p0))
			{
				this.f001c77.m0011b3();
				this.f000129.p0004e9.m00114d(this.f001c75);
			}
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x001352F8 File Offset: 0x001334F8
		private void m0011ad(c0005f8 p0)
		{
			if (this.f001c78 == null)
			{
				this.f001c78 = new c000643();
			}
			c000656 c = new c000656(this.f000129, this.f000129.p0004e9.m000027(p0.p000493), p0.p000138, p0.p000494);
			this.f001c78.Add(c.p0004e4);
			this.f000129.p0004e0.m0011b9(c);
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x0013536C File Offset: 0x0013356C
		public void m0011ae(c0005fb p0)
		{
			c00064d c00064d = this.m0011af(p0.p0001ed);
			this.f000129.p0004e0.m0011ba(p0.p0000a1, c00064d);
			int p0004d = this.f000129.p0004e8.p0004d4;
			if (p0004d > 0)
			{
				this.f000129.p0004e1.m001197(p0.p0000a1, p0004d, c00064d);
			}
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x001353CC File Offset: 0x001335CC
		public void m001197(c0005fc p0)
		{
			c00064d p = this.m0011af(p0.p0001ed);
			int p0004d = this.f000129.p0004e8.p0004d2;
			if (p0.p00022f < p0004d)
			{
				this.f000129.p0004e1.m001197(p0.p000230, p0.p00022f, p);
			}
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x00135420 File Offset: 0x00133620
		private c00064d m0011af(PointF p0)
		{
			return new c00064d(base.p0004e4, this.f000129.p0004e9.m000027(p0));
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x060039C1 RID: 14785 RVA: 0x00135440 File Offset: 0x00133640
		public float p0000e9
		{
			get
			{
				return this.f00072f;
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x060039C2 RID: 14786 RVA: 0x00135448 File Offset: 0x00133648
		public float p0000b3
		{
			get
			{
				return this.f0006b6;
			}
		}

		// Token: 0x0400294D RID: 10573
		private readonly float f00072f;

		// Token: 0x0400294E RID: 10574
		private readonly float f0006b6;

		// Token: 0x0400294F RID: 10575
		private readonly c00062f f001c75;

		// Token: 0x04002950 RID: 10576
		private readonly c000654 f001c76;

		// Token: 0x04002951 RID: 10577
		private readonly c000655 f001c77;

		// Token: 0x04002952 RID: 10578
		private readonly c000640 f001c16;

		// Token: 0x04002953 RID: 10579
		private c000643 f001c78;
	}
}
