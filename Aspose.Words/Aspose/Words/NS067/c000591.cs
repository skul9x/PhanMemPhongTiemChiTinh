using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Aspose.Words.NS067
{
	// Token: 0x02000516 RID: 1302
	internal class c000591
	{
		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x00113C54 File Offset: 0x00111E54
		internal Graphics p00040f
		{
			get
			{
				if (this.f000a10 == null)
				{
					this.f000a10 = Graphics.FromHwnd(IntPtr.Zero);
					c000591.m000f5f(this.f000a10);
				}
				return this.f000a10;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x00113C80 File Offset: 0x00111E80
		internal StringFormat p000143
		{
			get
			{
				if (this.f001a72 == null)
				{
					this.f001a72 = new StringFormat(StringFormat.GenericTypographic);
					this.f001a72.FormatFlags |= (StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
				}
				return this.f001a72;
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x00113CB8 File Offset: 0x00111EB8
		internal bool p000410
		{
			get
			{
				return c000591.m000f5e(this.p00040f);
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600310B RID: 12555 RVA: 0x00113CC8 File Offset: 0x00111EC8
		// (set) Token: 0x0600310C RID: 12556 RVA: 0x00113CD0 File Offset: 0x00111ED0
		internal static TextRenderingHint p000122
		{
			get
			{
				return c000591.f0008c3;
			}
			set
			{
				c000591.f0008c3 = value;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x00113CD8 File Offset: 0x00111ED8
		// (set) Token: 0x0600310E RID: 12558 RVA: 0x00113CE0 File Offset: 0x00111EE0
		internal static SmoothingMode p000411
		{
			get
			{
				return c000591.f001a73;
			}
			set
			{
				c000591.f001a73 = value;
			}
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x00113CE8 File Offset: 0x00111EE8
		internal static bool m000f5e(Graphics p0)
		{
			return p0.TextRenderingHint == TextRenderingHint.AntiAlias || p0.TextRenderingHint == TextRenderingHint.AntiAliasGridFit;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x00113D00 File Offset: 0x00111F00
		internal static void m000f5f(Graphics p0)
		{
			p0.PageUnit = GraphicsUnit.Point;
			p0.PageScale = 1f;
			p0.TextRenderingHint = c000591.p000122;
			p0.SmoothingMode = c000591.p000411;
		}

		// Token: 0x04002619 RID: 9753
		private Graphics f000a10;

		// Token: 0x0400261A RID: 9754
		private StringFormat f001a72;

		// Token: 0x0400261B RID: 9755
		private static TextRenderingHint f0008c3 = TextRenderingHint.AntiAlias;

		// Token: 0x0400261C RID: 9756
		private static SmoothingMode f001a73 = SmoothingMode.None;
	}
}
