using System;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS015
{
	// Token: 0x0200022B RID: 555
	internal class c000141
	{
		// Token: 0x0600131B RID: 4891 RVA: 0x0004E97C File Offset: 0x0004CB7C
		private c000141()
		{
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0004E984 File Offset: 0x0004CB84
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			Shape shape = new Shape(p0.p00001f);
			shape.p00027b.m000071(508);
			shape.p00027b.m000071(459);
			p0.p00008f = null;
			c000141.m0003d9(p0, shape);
			c000166 c = (c000166)p0.p00008c.get_p000013(p0.p00008f, "graphic", p0.p000091, true);
			if (c != null && c.p00027b != null)
			{
				c.p00027b.m0006ef(shape.p00027b);
			}
			if (shape.RelativeVerticalPosition == RelativeVerticalPosition.Line)
			{
				shape.Top = -shape.Top;
			}
			c000141.m0003da(p0, p1, shape);
			if (shape.Stroked)
			{
				shape.Left += shape.StrokeWeight;
				shape.Top += shape.StrokeWeight;
				shape.Width = ((shape.Width < shape.StrokeWeight * 2.0) ? 0.0 : (shape.Width - shape.StrokeWeight * 2.0));
				shape.Height = ((shape.Height < shape.StrokeWeight * 2.0) ? 0.0 : (shape.Height - shape.StrokeWeight * 2.0));
			}
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0004EADC File Offset: 0x0004CCDC
		private static void m0003d9(c0000d6 p0, Shape p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025a(p0, p1.p00027b) && !c0000d6.m000259(p00008b, p1.p00027b) && !c0000d6.m000257(p00008b, p1.p00027b) && (p0001e = p00008b.p0001e3) != null && !(p0001e == "min-height") && !(p0001e == "min-width") && !(p0001e == "max-height"))
				{
					p0001e == "max-width";
				}
			}
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0004EB64 File Offset: 0x0004CD64
		internal static void m0003da(c0000d6 p0, CompositeNode p1, Shape p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("frame"))
			{
				string p0001e;
				if ((p0001e = p0.p00008b.p0001e3) != null)
				{
					if (p0001e == "text-box")
					{
						p2.m001378(ShapeType.TextBox);
						c00013f.m00001a(p0, p1, p2);
						continue;
					}
					if (p0001e == "image")
					{
						p2.m001378(ShapeType.Image);
						c00013b.m00001a(p0, p1, p2);
						continue;
					}
				}
				p00008b.m00087d();
			}
		}
	}
}
