using System;
using System.Drawing;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000138 RID: 312
	public sealed class CellBorder
	{
		// Token: 0x06000A59 RID: 2649 RVA: 0x00041527 File Offset: 0x00040527
		internal CellBorder(CellStyle A_0, IndividualBorder A_1)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = CellBorder.a(A_1);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00041549 File Offset: 0x00040549
		public void SetBorder(Color lineColor, LineStyle lineStyle)
		{
			this.LineColor = lineColor;
			this.LineStyle = lineStyle;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00041559 File Offset: 0x00040559
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0004157B File Offset: 0x0004057B
		public Color LineColor
		{
			get
			{
				return this.a.Element.o[this.c];
			}
			set
			{
				this.a.d();
				this.a.Element.o[this.c] = value;
				this.a();
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x000415AF File Offset: 0x000405AF
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x000415C8 File Offset: 0x000405C8
		public LineStyle LineStyle
		{
			get
			{
				return this.a.Element.p[this.c];
			}
			set
			{
				this.a.d();
				this.a.Element.p[this.c] = value;
				this.a();
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x000415F4 File Offset: 0x000405F4
		private void a()
		{
			d0 d = this.a.Element;
			if (d.p[this.c] != LineStyle.None || d.o[this.c].ToArgb() != Color.Black.ToArgb())
			{
				d.q |= CellBorder.b(this.b);
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00041659 File Offset: 0x00040659
		internal static MultipleBorders b(IndividualBorder A_0)
		{
			return (MultipleBorders)(1 << (int)A_0);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00041664 File Offset: 0x00040664
		internal static int a(IndividualBorder A_0)
		{
			int num = (int)A_0;
			if (num == 5)
			{
				num = 4;
			}
			return num;
		}

		// Token: 0x040006DF RID: 1759
		private readonly CellStyle a;

		// Token: 0x040006E0 RID: 1760
		private readonly IndividualBorder b;

		// Token: 0x040006E1 RID: 1761
		private readonly int c;
	}
}
