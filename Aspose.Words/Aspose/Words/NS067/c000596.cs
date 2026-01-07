using System;
using System.Drawing;
using Aspose.Words.NS012;

namespace Aspose.Words.NS067
{
	// Token: 0x0200051B RID: 1307
	internal class c000596
	{
		// Token: 0x06003131 RID: 12593 RVA: 0x001145B0 File Offset: 0x001127B0
		private c000596(string fontName, int fontSize, FontStyle fontStyle, Color fontColor, c000591 measureContext, c000589 cacheContext)
		{
			if (c00019b.f00009e.ToArgb() != fontColor.ToArgb())
			{
				this.f0008ce = new SolidBrush(fontColor);
			}
			this.f0008dd = fontColor;
			this.f0007c4 = c000595.m000f62(fontName, fontSize, fontStyle, measureContext, cacheContext);
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x00114600 File Offset: 0x00112800
		internal static c000596 m000f62(string p0, int p1, FontStyle p2, Color p3, c000589 p4, c000591 p5)
		{
			if (p4 == null)
			{
				return new c000596(p0, p1, p2, p3, p5, p4);
			}
			c000593 key = new c000593(new object[]
			{
				p0,
				p1,
				p2,
				p3
			});
			c000596 c = p4.f001a50[key] as c000596;
			if (c == null)
			{
				p4.f001a50.Add(key, c = new c000596(p0, p1, p2, p3, p5, p4));
			}
			return c;
		}

		// Token: 0x04002630 RID: 9776
		internal readonly c000595 f0007c4;

		// Token: 0x04002631 RID: 9777
		private readonly Brush f0008ce;

		// Token: 0x04002632 RID: 9778
		internal readonly Color f0008dd;
	}
}
