using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS012;
using Aspose.Words.NS027;
using Aspose.Words.NS067;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x02000590 RID: 1424
	internal class c00060a
	{
		// Token: 0x060036ED RID: 14061 RVA: 0x001284B8 File Offset: 0x001266B8
		internal c00060a(c0005ec container, c0000ba layoutOptions)
		{
			this.f000136 = container;
			this.f001a99 = layoutOptions;
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x001284DC File Offset: 0x001266DC
		internal c0005ec m000abb(c0005ec p0)
		{
			this.f000136.m000063(p0);
			this.f000136 = p0;
			return this.f000136;
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x001284F8 File Offset: 0x001266F8
		internal c0005f9 m0010bd(PointF p0)
		{
			c0005f9 c0005f = new c0005f9();
			c0005f.p000489 = c00060a.m0010bf(p0);
			this.m000abb(c0005f);
			return c0005f;
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x00128520 File Offset: 0x00126720
		internal c0005f5 m0010be(c0005a9 p0)
		{
			c0005f5 c0005f = new c0005f5();
			if (!p0.p000442)
			{
				c0005f.p00048d = p0;
			}
			this.m000abb(c0005f);
			return c0005f;
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x00128554 File Offset: 0x00126754
		private static Matrix m0010bf(PointF p0)
		{
			return new Matrix(1f, 0f, 0f, 1f, p0.X, p0.Y);
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x00128580 File Offset: 0x00126780
		internal void m000abd()
		{
			this.f000136 = this.f000136.p000212;
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x00128594 File Offset: 0x00126794
		internal void m0010c0(c0005eb p0)
		{
			this.f000136.m000063(p0);
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x001285A4 File Offset: 0x001267A4
		internal void m0010c1(RectangleF p0, Color p1)
		{
			c0005f1 c0005f = c0005f1.m001076(p0);
			c0005f.p000111 = new Pen(p1);
			this.m0010c0(c0005f);
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x001285CC File Offset: 0x001267CC
		internal void m000726(Shading p0)
		{
			this.f0019f8.m000726(p0);
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x001285DC File Offset: 0x001267DC
		internal void m000727(Shading p0)
		{
			this.f0019f8.m000727(p0);
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x001285EC File Offset: 0x001267EC
		internal Color m000729(Color p0)
		{
			return this.f0019f8.m000729(p0);
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x001285FC File Offset: 0x001267FC
		internal void m0010c2(PointF p0)
		{
			this.f000fa7 = p0;
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x00128608 File Offset: 0x00126808
		internal PointF m000600(PointF p0)
		{
			return new PointF(this.f000fa7.X + p0.X, this.f000fa7.Y + p0.Y);
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x00128638 File Offset: 0x00126838
		internal RectangleF m000600(RectangleF p0)
		{
			return new RectangleF(this.m000600(p0.Location), p0.Size);
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060036FB RID: 14075 RVA: 0x00128654 File Offset: 0x00126854
		internal c0005ec p000288
		{
			get
			{
				return this.f000136;
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x0012865C File Offset: 0x0012685C
		internal c0000ba p00043a
		{
			get
			{
				return this.f001a99;
			}
		}

		// Token: 0x040027D3 RID: 10195
		private readonly c0000ba f001a99;

		// Token: 0x040027D4 RID: 10196
		private readonly c000223 f0019f8 = new c000223();

		// Token: 0x040027D5 RID: 10197
		private c0005ec f000136;

		// Token: 0x040027D6 RID: 10198
		private PointF f000fa7;
	}
}
