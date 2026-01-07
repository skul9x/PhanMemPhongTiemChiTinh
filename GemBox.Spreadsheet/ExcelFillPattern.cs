using System;
using System.Drawing;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200013D RID: 317
	public sealed class ExcelFillPattern
	{
		// Token: 0x06000A66 RID: 2662 RVA: 0x00041736 File Offset: 0x00040736
		internal ExcelFillPattern(CellStyle A_0)
		{
			this.a = A_0;
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00041745 File Offset: 0x00040745
		public void SetSolid(Color fillColor)
		{
			this.PatternStyle = FillPatternStyle.Solid;
			this.PatternForegroundColor = fillColor;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00041755 File Offset: 0x00040755
		public void SetPattern(FillPatternStyle patternStyle, Color foregroundColor, Color backgroundColor)
		{
			this.PatternStyle = patternStyle;
			this.PatternForegroundColor = foregroundColor;
			this.PatternBackgroundColor = backgroundColor;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0004176C File Offset: 0x0004076C
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0004177E File Offset: 0x0004077E
		public FillPatternStyle PatternStyle
		{
			get
			{
				return this.a.Element.d;
			}
			set
			{
				this.a.d();
				this.a.Element.d = value;
				this.a.b |= d0.a.d;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x000417AF File Offset: 0x000407AF
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x000417C1 File Offset: 0x000407C1
		public Color PatternForegroundColor
		{
			get
			{
				return this.a.Element.f;
			}
			set
			{
				this.a.d();
				this.a.Element.f = value;
				this.a.b |= d0.a.f;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000417F3 File Offset: 0x000407F3
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x00041805 File Offset: 0x00040805
		public Color PatternBackgroundColor
		{
			get
			{
				return this.a.Element.e;
			}
			set
			{
				this.a.d();
				this.a.Element.e = value;
				this.a.b |= d0.a.e;
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00041838 File Offset: 0x00040838
		internal void a(CellStyle A_0)
		{
			A_0.Element.d = this.a.Element.d;
			A_0.Element.f = this.a.Element.f;
			A_0.Element.e = this.a.Element.e;
			A_0.b &= ~(d0.a.d | d0.a.e | d0.a.f);
			A_0.b |= (this.a.b & d0.a.v);
		}

		// Token: 0x04000708 RID: 1800
		private CellStyle a;
	}
}
