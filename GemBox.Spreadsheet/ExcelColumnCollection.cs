using System;
using System.Collections;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000186 RID: 390
	public sealed class ExcelColumnCollection : ExcelRowColumnCollectionBase<ExcelColumn>
	{
		// Token: 0x06000CAA RID: 3242 RVA: 0x00048769 File Offset: 0x00047769
		internal ExcelColumnCollection(ExcelWorksheet A_0) : base(A_0)
		{
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00048774 File Offset: 0x00047774
		internal ExcelColumnCollection(ExcelWorksheet A_0, ExcelColumnCollection A_1) : base(A_0)
		{
			this.a = A_1.a;
			foreach (ExcelColumn a_ in A_1)
			{
				base.Items.Add(new ExcelColumn(this, a_));
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000487DC File Offset: 0x000477DC
		protected override void AdjustArraySize(int index)
		{
			if (index > base.Items.Count - 1)
			{
				ExcelColumnCollection.a(index);
				int num = index - (base.Items.Count - 1);
				for (int i = 0; i < num; i++)
				{
					base.Items.Add(new ExcelColumn(this, base.Items.Count));
				}
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00048837 File Offset: 0x00047837
		protected override int ParseName(string name)
		{
			return ExcelColumnCollection.ColumnNameToIndex(name);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00048840 File Offset: 0x00047840
		internal new static void a(int A_0)
		{
			if (A_0 < 0)
			{
				throw new ArgumentOutOfRangeException("index", A_0, "Index can't be negative.");
			}
			int num = 16383;
			if (A_0 > num)
			{
				throw new ArgumentOutOfRangeException("index", A_0, "Index can't be lager than maximum column index (" + num + ").");
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00048898 File Offset: 0x00047898
		private new static int a(char A_0)
		{
			int num = (int)(char.ToUpper(A_0) - 'A');
			if (num < 0 || num > 25)
			{
				throw new ArgumentOutOfRangeException("letter", A_0, "Column name must be made from valid letters of English alphabet.");
			}
			return num;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000488D0 File Offset: 0x000478D0
		public static int ColumnNameToIndex(string name)
		{
			int num = -1;
			foreach (char a_ in name)
			{
				num = (num + 1) * 26 + ExcelColumnCollection.a(a_);
			}
			if (num < 0 || num > 16384)
			{
				throw new ArgumentOutOfRangeException("name", name, "Column name must be one-letter or two-letter name from A to XFD.");
			}
			return num;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00048928 File Offset: 0x00047928
		public static string ColumnIndexToName(int columnIndex)
		{
			string text = "";
			do
			{
				text = ((char)(65 + columnIndex % 26)).ToString() + text;
				columnIndex = columnIndex / 26 - 1;
			}
			while (columnIndex >= 0);
			return text;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00048960 File Offset: 0x00047960
		protected override void FixMergedRegionsIndexes(int index, int offset)
		{
			cs cs = base.Parent.MergedRanges;
			cs cs2 = new cs(base.Parent);
			foreach (object obj in cs.a())
			{
				d5 d = (d5)obj;
				d.a(index, offset);
				if (d.Width >= 1)
				{
					cs2.b(d);
				}
			}
			base.Parent.MergedRanges = cs2;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000489F4 File Offset: 0x000479F4
		protected override void FixPageBreaksIndexes(int index, int offset)
		{
			VerticalPageBreakCollection s = base.Parent.s;
			VerticalPageBreakCollection verticalPageBreakCollection = new VerticalPageBreakCollection();
			foreach (VerticalPageBreak verticalPageBreak in s)
			{
				if (verticalPageBreak.a(index, offset))
				{
					verticalPageBreakCollection.b(verticalPageBreak);
				}
			}
			base.Parent.s = verticalPageBreakCollection;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00048A64 File Offset: 0x00047A64
		internal new void a(int A_0, int A_1, ExcelColumn A_2)
		{
			ArrayList arrayList = new ArrayList();
			if (A_2 != null)
			{
				foreach (object obj in base.Parent.MergedRanges.a())
				{
					d5 d = (d5)obj;
					if (d.FirstColumnIndex == A_2.Index && d.LastColumnIndex == A_2.Index)
					{
						arrayList.Add(d);
					}
				}
			}
			base.FixAllIndexes(A_0, A_1);
			int i = A_1 - 1;
			while (i >= 0)
			{
				ExcelColumn excelColumn;
				if (A_2 != null)
				{
					excelColumn = new ExcelColumn(this, A_2);
					excelColumn.f = A_0 + i;
					using (IEnumerator enumerator2 = arrayList.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							CellRange cellRange = (CellRange)obj2;
							excelColumn.Cells.GetSubrangeAbsolute(cellRange.FirstRowIndex, excelColumn.Index, cellRange.LastRowIndex, excelColumn.Index).Merged = true;
						}
						goto IL_105;
					}
					goto IL_FB;
				}
				goto IL_FB;
				IL_105:
				base.Items.Insert(A_0, excelColumn);
				i--;
				continue;
				IL_FB:
				excelColumn = new ExcelColumn(this, A_0 + i);
				goto IL_105;
			}
		}
	}
}
