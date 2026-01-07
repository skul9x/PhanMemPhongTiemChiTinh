using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS074
{
	// Token: 0x02000611 RID: 1553
	internal class c000688
	{
		// Token: 0x06003B66 RID: 15206 RVA: 0x0013D204 File Offset: 0x0013B404
		internal static void m001208(c00021c p0, c000683 p1, c0005f1 p2)
		{
			p0.m000708("Path");
			if (p2.p000111 != null)
			{
				p0.m000710("StrokeThickness", c000686.m001144(p2.p000111.Width));
				p0.m000710("StrokeLineJoin", c000686.m00121c(p2.p000111.LineJoin));
				if (p2.p000111.LineJoin == LineJoin.Miter || p2.p000111.LineJoin == LineJoin.MiterClipped)
				{
					p0.m000710("StrokeMiterLimit", c000686.m001144(p2.p000111.MiterLimit));
				}
				p0.m000710("StrokeStartLineCap", c000686.m00121d(p2.p000111.StartCap));
				p0.m000710("StrokeEndLineCap", c000686.m00121d(p2.p000111.EndCap));
				if (p2.p000111.DashStyle != DashStyle.Solid)
				{
					p0.m000710("StrokeDashOffset", c000686.m001144(p2.p000111.DashOffset));
					p0.m000710("StrokeDashCap", c000686.m00121e(p2.p000111.DashCap));
					p0.m000710("StrokeDashArray", c000686.m00121f(p2.p000111.DashPattern));
				}
			}
			if (p2.p000489 != null)
			{
				p0.m000710("RenderTransform", c000686.m00121b(p2.p000489));
			}
			c000687 c = new c000687();
			p0.m000710("Data", c.m001221(p2));
			if (p2.p00048a != null)
			{
				p0.m000710("Clip", c.m001221(p2.p00048a));
			}
			if (p2.p000112 != null)
			{
				c000688.m000163(p0, p1, p2.p000112);
			}
			if (p2.p000111 != null)
			{
				c000688.m001222(p0, p1, p2.p000111);
			}
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x0013D3A8 File Offset: 0x0013B5A8
		internal static void m0011a3(c00021c p0)
		{
			p0.m000709();
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x0013D3B0 File Offset: 0x0013B5B0
		internal static void m001222(c00021c p0, c000683 p1, Pen p2)
		{
			p0.m000708("Path.Stroke");
			c000689.m001187(p0, p1, p2.Brush);
			p0.m000709();
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x0013D3D0 File Offset: 0x0013B5D0
		internal static void m000163(c00021c p0, c000683 p1, Brush p2)
		{
			p0.m000708("Path.Fill");
			c000689.m001187(p0, p1, p2);
			p0.m000709();
		}
	}
}
