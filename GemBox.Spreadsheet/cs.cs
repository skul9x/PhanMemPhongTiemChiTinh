using System;
using System.Collections;
using System.Drawing;
using GemBox.Spreadsheet;

// Token: 0x020000EC RID: 236
internal class cs
{
	// Token: 0x0600080E RID: 2062 RVA: 0x0003A7E8 File Offset: 0x000397E8
	public ICollection a()
	{
		return this.b.Values;
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x0003A7F5 File Offset: 0x000397F5
	internal cs(ExcelWorksheet A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x0003A810 File Offset: 0x00039810
	internal cs(ExcelWorksheet A_0, cs A_1)
	{
		this.a = A_0;
		foreach (object obj in A_1.a())
		{
			d5 a_ = (d5)obj;
			this.c(new d5(this.a, a_));
		}
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x0003A88C File Offset: 0x0003988C
	private static void a(CellStyle A_0, d5 A_1, IndividualBorder A_2, int A_3, int A_4, int A_5, int A_6)
	{
		CellBorder cellBorder = A_0.Borders[A_2];
		bool flag = true;
		while (A_3 < A_1.Height && A_4 < A_1.Width)
		{
			CellBorder cellBorder2 = A_1[A_3, A_4].Style.Borders[A_2];
			if (flag)
			{
				cellBorder.LineStyle = cellBorder2.LineStyle;
				cellBorder.LineColor = cellBorder2.LineColor;
				flag = false;
			}
			else if (cellBorder2.LineStyle != cellBorder.LineStyle || cellBorder2.LineColor != cellBorder.LineColor)
			{
				cellBorder.LineStyle = LineStyle.None;
				cellBorder.LineColor = Color.Empty;
				return;
			}
			A_3 += A_5;
			A_4 += A_6;
		}
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x0003A93A File Offset: 0x0003993A
	internal void b(d5 A_0)
	{
		this.b.Add(A_0, A_0);
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x0003A94C File Offset: 0x0003994C
	internal void c(d5 A_0)
	{
		if (A_0.IsAnyCellMerged)
		{
			throw new ArgumentException("New merged range can't overlap with existing merged range.");
		}
		this.b(A_0);
		CellStyle cellStyle = new CellStyle(this.a.ParentExcelFile);
		cs.a(cellStyle, A_0, IndividualBorder.Top, 0, 0, 0, 1);
		cs.a(cellStyle, A_0, IndividualBorder.Left, 0, 0, 1, 0);
		cs.a(cellStyle, A_0, IndividualBorder.Bottom, A_0.Height - 1, 0, 0, 1);
		cs.a(cellStyle, A_0, IndividualBorder.Right, 0, A_0.Width - 1, 1, 0);
		bool flag = false;
		CellStyle cellStyle2 = null;
		foreach (ExcelCell excelCell in A_0)
		{
			if (!flag)
			{
				if (!excelCell.IsStyleDefault)
				{
					cellStyle2 = excelCell.Style;
				}
				flag = true;
			}
			excelCell.b(A_0);
		}
		if (A_0.Value == null && cellStyle2 != null)
		{
			A_0.Style = cellStyle2;
		}
		d0 d = cellStyle.Element;
		d0 d2 = (d0)this.a.ParentExcelFile.CellStyleCache.b();
		if (!d0.a(d.o, d.p, d.q, d2.o, d2.p, d2.q))
		{
			A_0.Style.Borders = cellStyle.Borders;
		}
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x0003AA94 File Offset: 0x00039A94
	internal void a(d5 A_0)
	{
		this.b.Remove(A_0);
		foreach (ExcelCell excelCell in A_0)
		{
			excelCell.d();
		}
	}

	// Token: 0x04000568 RID: 1384
	private ExcelWorksheet a;

	// Token: 0x04000569 RID: 1385
	private Hashtable b = new Hashtable();
}
