using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS027;

namespace Aspose.Words.NS070
{
	// Token: 0x02000595 RID: 1429
	internal class c00060f
	{
		// Token: 0x06003731 RID: 14129 RVA: 0x00129D18 File Offset: 0x00127F18
		internal c00060f(c0002d4 span, Color underlineColor)
		{
			this.f001b40 = new c000610(span);
			this.m0010ee(span, underlineColor);
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x00129D40 File Offset: 0x00127F40
		internal void m0010ed(c0002d4 p0)
		{
			this.f001a90 = Math.Max(this.f001a90, p0.p0001ed.Y);
			this.f001b40.m0010f2(p0);
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x00129D78 File Offset: 0x00127F78
		internal void m0010ee(c0002d4 p0, Color p1)
		{
			this.f001b42 = p0.p000142;
			this.f001b43 = p1;
			this.f001b44 = p0.p0001ed.X;
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x00129DAC File Offset: 0x00127FAC
		internal void m0010ef(c0002d4 p0, bool p1)
		{
			float num = p0.p0001ed.X;
			if (p1)
			{
				num += p0.p000239;
			}
			c000611 value = new c000611(this, this.f001b42, this.f001b43, this.f001b44, num);
			this.f001b41.Add(value);
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x00129DFC File Offset: 0x00127FFC
		internal void m000931(c0002d4 p0, bool p1, c00060a p2)
		{
			this.m0010ef(p0, p1);
			for (int i = 0; i < this.f001b41.Count; i++)
			{
				c000611 c = (c000611)this.f001b41[i];
				c.m000931(p2);
			}
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x00129E40 File Offset: 0x00128040
		internal bool m0010f0(c0002d4 p0)
		{
			return p0.p000142.Hidden != this.f001b42.Hidden || (!p0.p000142.Hidden && !this.f001b42.Hidden && p0.p000142.Underline != this.f001b42.Underline) || p0.p000142.Superscript != this.f001b42.Superscript || p0.p000142.Subscript != this.f001b42.Subscript || p0.p0001ed.Y > this.f001a90;
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x00129EE4 File Offset: 0x001280E4
		internal bool m0010f1(c0002d4 p0, Color p1)
		{
			return p1.ToArgb() != this.f001b43.ToArgb() || p0.p000142.Emboss != this.f001b42.Emboss || p0.p000142.Engrave != this.f001b42.Engrave || p0.p000142.Shadow != this.f001b42.Shadow;
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06003738 RID: 14136 RVA: 0x00129F50 File Offset: 0x00128150
		internal float p00023e
		{
			get
			{
				return this.f001a90;
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x00129F58 File Offset: 0x00128158
		internal c000610 p0004c7
		{
			get
			{
				return this.f001b40;
			}
		}

		// Token: 0x040027E3 RID: 10211
		private float f001a90;

		// Token: 0x040027E4 RID: 10212
		private c000610 f001b40;

		// Token: 0x040027E5 RID: 10213
		private ArrayList f001b41 = new ArrayList();

		// Token: 0x040027E6 RID: 10214
		private Font f001b42;

		// Token: 0x040027E7 RID: 10215
		private Color f001b43;

		// Token: 0x040027E8 RID: 10216
		private float f001b44;
	}
}
