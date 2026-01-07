using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x020000E6 RID: 230
internal static class a0
{
	// Token: 0x060007A1 RID: 1953 RVA: 0x00038ED8 File Offset: 0x00037ED8
	private static List<a0.b[]> a(CellRange A_0)
	{
		ExcelRowCollection rows = A_0.Parent.Rows;
		List<a0.b[]> list = new List<a0.b[]>();
		int num = A_0.FirstRowIndex;
		while (num <= A_0.LastRowIndex && num < rows.Count)
		{
			ExcelCellCollection allocatedCells = rows[num].AllocatedCells;
			if (!a0.a(allocatedCells, A_0.FirstColumnIndex, A_0.LastColumnIndex))
			{
				a0.b[] array = new a0.b[A_0.Width];
				int num2 = A_0.FirstColumnIndex;
				int num3 = 0;
				while (num2 <= A_0.LastColumnIndex && num2 < allocatedCells.Count)
				{
					array[num3] = a0.b.a(allocatedCells[num2]);
					num2++;
					num3++;
				}
				list.Add(array);
			}
			num++;
		}
		return list;
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x00038F9C File Offset: 0x00037F9C
	private static bool a(ExcelCellCollection A_0, int A_1, int A_2)
	{
		int num = A_1;
		while (num <= A_2 && num < A_0.Count)
		{
			if (!a0.a(A_0[num]))
			{
				return false;
			}
			num++;
		}
		return true;
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x00038FCF File Offset: 0x00037FCF
	private static bool a(ExcelCell A_0)
	{
		return A_0.Value == null && A_0.ValueInternal == null && A_0.IsStyleDefault && !A_0.HasComment && !A_0.HasHyperlink;
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x00038FFC File Offset: 0x00037FFC
	private static void a(CellRange A_0, List<a0.b[]> A_1)
	{
		ExcelRowCollection rows = A_0.Parent.Rows;
		a0.b b = default(a0.b);
		int num = 0;
		int num2 = A_0.FirstRowIndex;
		while (num2 <= A_0.LastRowIndex && num2 < rows.Count)
		{
			ExcelCellCollection allocatedCells = rows[num2].AllocatedCells;
			if (num < A_1.Count)
			{
				a0.b[] array = A_1[num];
				int i = 0;
				int num3 = A_0.FirstColumnIndex;
				while (i < array.Length)
				{
					a0.b b2 = array[i];
					if (num3 < allocatedCells.Count || !b2.b())
					{
						b2.b(allocatedCells[num3]);
					}
					i++;
					num3++;
				}
			}
			else
			{
				for (int j = A_0.FirstColumnIndex; j <= A_0.LastColumnIndex; j++)
				{
					if (j < allocatedCells.Count)
					{
						b.b(allocatedCells[j]);
					}
				}
			}
			num++;
			num2++;
		}
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x000390F4 File Offset: 0x000380F4
	private static bool a(a0.b[] A_0)
	{
		foreach (a0.b b in A_0)
		{
			if (!b.b())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x00039130 File Offset: 0x00038130
	public static void a(CellRange A_0, List<SortDescription> A_1)
	{
		a0.c c = new a0.c();
		c.a = A_0;
		if (c.a == null)
		{
			throw new ArgumentNullException("cellRange");
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException("sortDescriptions");
		}
		if ((long)c.a.FirstRowIndex + (long)c.a.Height > 1048576L)
		{
			throw new SpreadsheetException("Maximum number of rows exceeded. Maximum number of rows is " + 1048576.ToString() + ".");
		}
		A_1.ForEach(new Action<SortDescription>(c.a));
		if (A_1.Count == 0)
		{
			for (int i = 0; i <= c.a.LastColumnIndex - c.a.FirstColumnIndex; i++)
			{
				A_1.Add(new SortDescription(i));
			}
		}
		List<a0.b[]> list = a0.a(c.a);
		if (list.Count > 0)
		{
			list.Sort(new a0.a(A_1));
			a0.a(c.a, list);
		}
	}

	// Token: 0x020000E7 RID: 231
	private struct a : IComparer<a0.b[]>
	{
		// Token: 0x060007A7 RID: 1959 RVA: 0x00039228 File Offset: 0x00038228
		public a(List<SortDescription> A_0)
		{
			this.a = A_0;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00039231 File Offset: 0x00038231
		public int a(a0.b[] A_0, a0.b[] A_1)
		{
			return this.a(A_0, A_1, 0);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0003923C File Offset: 0x0003823C
		private int a(a0.b[] A_0, a0.b[] A_1, int A_2)
		{
			if (A_2 < 0 || A_2 >= this.a.Count)
			{
				return 0;
			}
			SortDescription sortDescription = this.a[A_2];
			int num = a0.a.a(A_0[sortDescription.ColumnRangeIndex].f(), A_1[sortDescription.ColumnRangeIndex].f(), sortDescription.Comparison, sortDescription.IsAscending);
			if (num == 0)
			{
				return this.a(A_0, A_1, A_2 + 1);
			}
			return num;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000392B0 File Offset: 0x000382B0
		private static int a(object A_0, object A_1, Comparison<object> A_2, bool A_3)
		{
			if (A_0 != null && A_1 != null)
			{
				int num = (A_2 != null) ? A_2(A_0, A_1) : a0.a.a(A_0, A_1);
				if (!A_3)
				{
					return -num;
				}
				return num;
			}
			else if (A_0 == null)
			{
				if (A_1 != null)
				{
					return 1;
				}
				return 0;
			}
			else
			{
				if (A_0 != null)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000392F0 File Offset: 0x000382F0
		private static bool b(TypeCode A_0)
		{
			return A_0 == TypeCode.Byte || A_0 == TypeCode.SByte || A_0 == TypeCode.Int16 || A_0 == TypeCode.UInt16 || A_0 == TypeCode.Int32 || A_0 == TypeCode.Char;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0003930D File Offset: 0x0003830D
		private static bool a(TypeCode A_0)
		{
			return A_0 == TypeCode.UInt32 || A_0 == TypeCode.Int64 || A_0 == TypeCode.UInt64 || A_0 == TypeCode.Single || A_0 == TypeCode.Double || A_0 == TypeCode.Decimal;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00039330 File Offset: 0x00038330
		private static int a(object A_0, object A_1)
		{
			if (A_0 is StringBuilder)
			{
				A_0 = A_0.ToString();
			}
			if (A_1 is StringBuilder)
			{
				A_1 = A_1.ToString();
			}
			if (A_0.GetType() == A_1.GetType())
			{
				return Comparer.DefaultInvariant.Compare(A_0, A_1);
			}
			TypeCode typeCode = Convert.GetTypeCode(A_0);
			TypeCode typeCode2 = Convert.GetTypeCode(A_1);
			if (a0.a.b(typeCode) && a0.a.b(typeCode2))
			{
				return Comparer<int>.Default.Compare((int)A_0, (int)A_1);
			}
			if (a0.a.a(typeCode) && a0.a.a(typeCode2))
			{
				return Comparer<double>.Default.Compare((double)A_0, (double)A_1);
			}
			return Comparer<TypeCode>.Default.Compare(typeCode, typeCode2);
		}

		// Token: 0x04000559 RID: 1369
		private readonly List<SortDescription> a;
	}

	// Token: 0x020000E8 RID: 232
	private struct b
	{
		// Token: 0x060007AE RID: 1966 RVA: 0x000393E0 File Offset: 0x000383E0
		private b(object A_0, object A_1, CellStyle A_2, ExcelComment A_3, SpreadsheetHyperlink A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00039407 File Offset: 0x00038407
		public object f()
		{
			return this.a;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0003940F File Offset: 0x0003840F
		public object a()
		{
			return this.b;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00039417 File Offset: 0x00038417
		public CellStyle d()
		{
			return this.c;
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0003941F File Offset: 0x0003841F
		public ExcelComment e()
		{
			return this.d;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00039427 File Offset: 0x00038427
		public SpreadsheetHyperlink c()
		{
			return this.e;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00039430 File Offset: 0x00038430
		public void b(ExcelCell A_0)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("cell");
			}
			A_0.ValueInternal = this.b;
			A_0.Value = this.a;
			if (!A_0.IsStyleDefault || this.c != null)
			{
				A_0.Style = (this.c ?? new CellStyle(A_0.Parent.ParentExcelFile.CellStyleCache));
			}
			A_0.Comment = this.d;
			A_0.Hyperlink = this.e;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000394B0 File Offset: 0x000384B0
		public static a0.b a(ExcelCell A_0)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("cell");
			}
			return new a0.b(A_0.Value, A_0.ValueInternal, A_0.IsStyleDefault ? null : A_0.Style, A_0.HasComment ? A_0.Comment : null, A_0.HasHyperlink ? A_0.Hyperlink : null);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0003950F File Offset: 0x0003850F
		public bool b()
		{
			return this.a == null && this.b == null && this.c == null && this.d == null && this.e == null;
		}

		// Token: 0x0400055A RID: 1370
		private readonly object a;

		// Token: 0x0400055B RID: 1371
		private readonly object b;

		// Token: 0x0400055C RID: 1372
		private readonly CellStyle c;

		// Token: 0x0400055D RID: 1373
		private readonly ExcelComment d;

		// Token: 0x0400055E RID: 1374
		private readonly SpreadsheetHyperlink e;
	}

	// Token: 0x020000E9 RID: 233
	[CompilerGenerated]
	private sealed class c
	{
		// Token: 0x060007B8 RID: 1976 RVA: 0x00039544 File Offset: 0x00038544
		public void a(SortDescription A_0)
		{
			if (A_0 == null)
			{
				throw new ArgumentException("Sort description cannot be null.", "sortDescriptions");
			}
			if (A_0.ColumnRangeIndex < 0 || A_0.ColumnRangeIndex >= this.a.Width)
			{
				throw new ArgumentException("Sort description's column range index must be positive number lower than cell range width.");
			}
		}

		// Token: 0x0400055F RID: 1375
		public CellRange a;
	}
}
