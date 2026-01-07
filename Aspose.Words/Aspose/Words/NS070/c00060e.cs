using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS027;

namespace Aspose.Words.NS070
{
	// Token: 0x02000594 RID: 1428
	internal class c00060e
	{
		// Token: 0x06003729 RID: 14121 RVA: 0x00129B18 File Offset: 0x00127D18
		internal c00060e(c00060a context)
		{
			this.f000129 = context;
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x00129B28 File Offset: 0x00127D28
		private Color m0010e6(Font p0)
		{
			Color underlineColor = p0.UnderlineColor;
			if (underlineColor.ToArgb() != c00019b.f00009e.ToArgb())
			{
				return underlineColor;
			}
			return this.f000129.m000729(p0.Color);
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x00129B68 File Offset: 0x00127D68
		internal void m0010e7(c0002d4 p0)
		{
			this.f001a8a = p0;
			if (this.f001b3f == null)
			{
				if (p0.p00023c || p0.p000142.Hidden)
				{
					this.f001b3f = new c00060f(p0, this.m0010e6(p0.p000142));
				}
			}
			else
			{
				Color color = this.m0010e6(p0.p000142);
				if (this.f001b3f.m0010f0(p0))
				{
					this.f001b3f.m000931(p0, false, this.f000129);
					this.f001b3f = (p0.p00023c ? new c00060f(p0, color) : null);
				}
				else if (this.f001b3f.m0010f1(p0, color))
				{
					this.f001b3f.m0010ef(p0, false);
					this.f001b3f.m0010ee(p0, color);
				}
			}
			if (this.f001b3f != null)
			{
				this.f001b3f.m0010ed(p0);
			}
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x00129C40 File Offset: 0x00127E40
		internal void m0010e8()
		{
			if (this.f001b3f != null)
			{
				this.f001b3f.m000931(this.f001a8a, this.f001a8a.p00023c || this.f001a8a.p000142.Hidden, this.f000129);
				this.f001b3f = null;
			}
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x00129C94 File Offset: 0x00127E94
		internal static bool m0010e9(Underline p0)
		{
			return p0 == Underline.Single || p0 == Underline.Words;
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x00129CA0 File Offset: 0x00127EA0
		internal static bool m0010ea(Underline p0)
		{
			return p0 == Underline.Double || p0 == Underline.WavyDouble;
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x00129CB0 File Offset: 0x00127EB0
		internal static bool m0010eb(Underline p0)
		{
			if (p0 != Underline.Thick)
			{
				switch (p0)
				{
				case Underline.DottedHeavy:
				case Underline.DashHeavy:
				case Underline.DotDashHeavy:
				case Underline.DotDotDashHeavy:
				case Underline.WavyHeavy:
					return true;
				case (Underline)21:
				case (Underline)22:
				case (Underline)24:
					break;
				default:
					if (p0 == Underline.DashLongHeavy)
					{
						return true;
					}
					break;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x00129CF4 File Offset: 0x00127EF4
		internal static bool m0010ec(Underline p0)
		{
			return p0 == Underline.Wavy || p0 == Underline.WavyHeavy || p0 == Underline.WavyDouble;
		}

		// Token: 0x040027E0 RID: 10208
		private readonly c00060a f000129;

		// Token: 0x040027E1 RID: 10209
		private c00060f f001b3f;

		// Token: 0x040027E2 RID: 10210
		private c0002d4 f001a8a;
	}
}
