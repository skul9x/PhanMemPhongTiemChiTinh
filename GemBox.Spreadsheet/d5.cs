using System;
using System.Drawing;
using GemBox.Spreadsheet;

// Token: 0x020000EA RID: 234
internal class d5 : CellRange
{
	// Token: 0x060007B9 RID: 1977 RVA: 0x00039580 File Offset: 0x00038580
	public virtual string c()
	{
		a1 a = this.a() as a1;
		if (a != null)
		{
			return a.e();
		}
		return null;
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x000395A4 File Offset: 0x000385A4
	public virtual void a(string A_0)
	{
		if (A_0 == null || A_0 == "")
		{
			this.a(null);
			return;
		}
		this.a(new a1(A_0, base.Parent));
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x000395D0 File Offset: 0x000385D0
	internal object a()
	{
		return this.a;
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x000395D8 File Offset: 0x000385D8
	internal void a(object A_0)
	{
		this.a = A_0;
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x000395E4 File Offset: 0x000385E4
	internal a1 b()
	{
		object obj = this.a();
		if (obj is a1)
		{
			return (a1)obj;
		}
		return null;
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x00039608 File Offset: 0x00038608
	internal void a(a1 A_0)
	{
		if (A_0 != null)
		{
			this.a(A_0);
			return;
		}
		this.a(this.Value);
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x00039621 File Offset: 0x00038621
	internal SpreadsheetHyperlink d()
	{
		return this.d;
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x00039629 File Offset: 0x00038629
	internal void a(SpreadsheetHyperlink A_0)
	{
		this.d = A_0;
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00039632 File Offset: 0x00038632
	internal d5(CellRange A_0) : base(A_0.Parent, A_0.FirstRowIndex, A_0.FirstColumnIndex, A_0.LastRowIndex, A_0.LastColumnIndex)
	{
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x00039658 File Offset: 0x00038658
	internal d5(ExcelWorksheet A_0, d5 A_1) : base(A_0, A_1.FirstRowIndex, A_1.FirstColumnIndex, A_1.LastRowIndex, A_1.LastColumnIndex)
	{
		this.a = A_1.a();
		this.Style = A_1.Style;
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x00039691 File Offset: 0x00038691
	public virtual void a(MultipleBorders A_0, Color A_1, LineStyle A_2)
	{
		this.Style.Borders.SetBorders(A_0, A_1, A_2);
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x000396A8 File Offset: 0x000386A8
	public virtual object h()
	{
		object obj = this.a();
		if (obj is a1)
		{
			obj = ((a1)obj).f();
		}
		return obj;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x000396D4 File Offset: 0x000386D4
	public virtual void b(object A_0)
	{
		if (A_0 != null)
		{
			ExcelFile.a(A_0.GetType());
		}
		object obj = this.a();
		if (obj is a1)
		{
			((a1)obj).b(A_0);
			return;
		}
		this.a(A_0);
		base.c(A_0);
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00039719 File Offset: 0x00038719
	public virtual CellStyle f()
	{
		if (this.b == null)
		{
			this.b = new CellStyle(base.Parent.ParentExcelFile.CellStyleCache);
		}
		return this.b;
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00039744 File Offset: 0x00038744
	public virtual void a(CellStyle A_0)
	{
		this.b = new CellStyle(A_0, base.Parent.ParentExcelFile.CellStyleCache);
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00039762 File Offset: 0x00038762
	public virtual bool i()
	{
		return this.b == null || this.b.IsDefault;
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00039779 File Offset: 0x00038779
	public virtual bool e()
	{
		return true;
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0003977C File Offset: 0x0003877C
	public virtual void a(bool A_0)
	{
		throw new InvalidOperationException("MergedCellRange is always merged.");
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00039788 File Offset: 0x00038788
	public virtual ExcelComment g()
	{
		if (this.c == null)
		{
			this.c = new ExcelComment(null);
			dk a_ = base.Parent.Shapes.a(this.c);
			this.c.Shape = a_;
		}
		return this.c;
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x000397D2 File Offset: 0x000387D2
	public virtual void a(ExcelComment A_0)
	{
		if (A_0 == null && this.c != null)
		{
			base.Parent.Shapes.a(this.c.Shape);
		}
		this.c = A_0;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00039804 File Offset: 0x00038804
	internal CellStyle c(int A_0, int A_1)
	{
		if (this.IsStyleDefault)
		{
			return null;
		}
		IndividualBorder[] array = new IndividualBorder[4];
		int num = 0;
		CellBorder cellBorder = this.b.Borders[IndividualBorder.Bottom];
		if (cellBorder.LineStyle != LineStyle.None && A_0 < base.LastRowIndex)
		{
			array[num++] = IndividualBorder.Bottom;
		}
		cellBorder = this.b.Borders[IndividualBorder.Top];
		if (cellBorder.LineStyle != LineStyle.None && A_0 > base.FirstRowIndex)
		{
			array[num++] = IndividualBorder.Top;
		}
		cellBorder = this.b.Borders[IndividualBorder.Right];
		if (cellBorder.LineStyle != LineStyle.None && A_1 < base.LastColumnIndex)
		{
			array[num++] = IndividualBorder.Right;
		}
		cellBorder = this.b.Borders[IndividualBorder.Left];
		if (cellBorder.LineStyle != LineStyle.None && A_1 > base.FirstColumnIndex)
		{
			array[num++] = IndividualBorder.Left;
		}
		if (num == 0)
		{
			return this.b;
		}
		CellStyle cellStyle = new CellStyle(this.b, this.b.Element.b());
		for (int i = 0; i < num; i++)
		{
			cellStyle.Borders[array[i]].SetBorder(Color.Empty, LineStyle.None);
		}
		base.Parent.ParentExcelFile.CellStyleCache.a();
		return cellStyle;
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00039938 File Offset: 0x00038938
	internal void b(int A_0, int A_1)
	{
		if (base.FirstRowIndex >= A_0)
		{
			base.g(A_0, A_1);
			base.i(A_0, A_1);
			return;
		}
		if (base.LastRowIndex >= A_0)
		{
			base.i(A_0, A_1);
			if (A_1 > 0)
			{
				for (int i = 0; i < A_1; i++)
				{
					for (int j = base.FirstColumnIndex; j <= base.LastColumnIndex; j++)
					{
						base.Parent.Rows[A_0 + i].AllocatedCells[j].a(this);
					}
				}
			}
		}
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x000399BC File Offset: 0x000389BC
	internal void a(int A_0, int A_1)
	{
		if (base.FirstColumnIndex >= A_0)
		{
			base.e(A_0, A_1);
			base.h(A_0, A_1);
			return;
		}
		if (base.LastColumnIndex >= A_0)
		{
			base.h(A_0, A_1);
			if (A_1 > 0)
			{
				for (int i = 0; i < A_1; i++)
				{
					for (int j = base.FirstRowIndex; j <= base.LastRowIndex; j++)
					{
						base.Parent.Rows[j].AllocatedCells[A_0 + i].a(this);
					}
				}
			}
		}
	}

	// Token: 0x04000560 RID: 1376
	private new object a;

	// Token: 0x04000561 RID: 1377
	private CellStyle b;

	// Token: 0x04000562 RID: 1378
	private new ExcelComment c;

	// Token: 0x04000563 RID: 1379
	private new SpreadsheetHyperlink d;
}
