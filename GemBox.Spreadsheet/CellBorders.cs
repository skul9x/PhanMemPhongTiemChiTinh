using System;
using System.Drawing;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000139 RID: 313
	public sealed class CellBorders
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x0004167A File Offset: 0x0004067A
		internal CellBorders(CellStyle A_0)
		{
			this.a = A_0;
		}

		// Token: 0x170000AF RID: 175
		public CellBorder this[IndividualBorder individualBorder]
		{
			get
			{
				return new CellBorder(this.a, individualBorder);
			}
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00041698 File Offset: 0x00040698
		public void SetBorders(MultipleBorders multipleBorders, Color lineColor, LineStyle lineStyle)
		{
			for (int i = 0; i < 6; i++)
			{
				IndividualBorder individualBorder = (IndividualBorder)i;
				if ((multipleBorders & CellBorder.b(individualBorder)) != MultipleBorders.None)
				{
					this[individualBorder].SetBorder(lineColor, lineStyle);
				}
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x000416CC File Offset: 0x000406CC
		internal void a(CellStyle A_0)
		{
			d0 d = A_0.Element;
			d0 d2 = this.a.Element;
			for (int i = 0; i < 5; i++)
			{
				d.o[i] = d2.o[i];
				d.p[i] = d2.p[i];
			}
			d.q = d2.q;
		}

		// Token: 0x040006E2 RID: 1762
		private CellStyle a;
	}
}
