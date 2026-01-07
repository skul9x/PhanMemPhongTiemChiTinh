using System;
using Aspose.Words.Tables;

namespace Aspose.Words.NS020
{
	// Token: 0x0200028F RID: 655
	internal class c000075
	{
		// Token: 0x0600166C RID: 5740 RVA: 0x0006180C File Offset: 0x0005FA0C
		private c000075()
		{
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00061814 File Offset: 0x0005FA14
		internal static int m00011b(Cell p0)
		{
			int num = 1;
			Cell cell = p0.NextSibling as Cell;
			while (cell != null && cell.CellFormat.HorizontalMerge == CellMerge.Previous)
			{
				num++;
				cell = (cell.NextSibling as Cell);
			}
			return num;
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00061854 File Offset: 0x0005FA54
		internal static double m00011c(Cell p0)
		{
			CellFormat cellFormat = p0.CellFormat;
			return cellFormat.LeftPadding + cellFormat.RightPadding + cellFormat.Borders[BorderType.Left].LineWidth + cellFormat.Borders[BorderType.Right].LineWidth;
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x0006189C File Offset: 0x0005FA9C
		internal static double m00011d(Table p0)
		{
			double num = 0.0;
			for (int i = 0; i < p0.Rows.Count; i++)
			{
				double val = p0.FirstRow.RowFormat.Borders[BorderType.Left].LineWidth + p0.FirstRow.RowFormat.Borders[BorderType.Right].LineWidth;
				num = Math.Max(val, num);
			}
			return num + p0.FirstRow.RowFormat.CellSpacing * (double)(p0.m00139f() + 1);
		}
	}
}
