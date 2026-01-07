using System;
using System.Collections;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000184 RID: 388
	public sealed class ExcelRowCollection : ExcelRowColumnCollectionBase<ExcelRow>
	{
		// Token: 0x06000C8E RID: 3214 RVA: 0x00047F1D File Offset: 0x00046F1D
		internal ExcelRowCollection(ExcelWorksheet A_0) : base(A_0)
		{
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00047F28 File Offset: 0x00046F28
		internal ExcelRowCollection(ExcelWorksheet A_0, ExcelRowCollection A_1) : base(A_0)
		{
			this.a = A_1.a;
			foreach (ExcelRow a_ in A_1)
			{
				base.Items.Add(new ExcelRow(this, a_));
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00047F90 File Offset: 0x00046F90
		protected override void AdjustArraySize(int index)
		{
			if (index > base.Items.Count - 1)
			{
				ExcelRowCollection.a(index);
				int num = index - (base.Items.Count - 1);
				for (int i = 0; i < num; i++)
				{
					base.Items.Add(new ExcelRow(this, base.Items.Count));
				}
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00047FEB File Offset: 0x00046FEB
		protected override int ParseName(string name)
		{
			return ExcelRowCollection.RowNameToIndex(name);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00047FF4 File Offset: 0x00046FF4
		internal new static void a(int A_0)
		{
			if (A_0 < 0)
			{
				throw new ArgumentOutOfRangeException("index", A_0, "Index can't be negative.");
			}
			int num = 1048575;
			if (A_0 > num)
			{
				throw new ArgumentOutOfRangeException("index", A_0, "Index can't be larger than maximum row index (" + num + ").");
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0004804B File Offset: 0x0004704B
		public static int RowNameToIndex(string name)
		{
			return int.Parse(name) - 1;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00048058 File Offset: 0x00047058
		public static string RowIndexToName(int rowIndex)
		{
			return (rowIndex + 1).ToString();
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00048070 File Offset: 0x00047070
		protected override void FixMergedRegionsIndexes(int index, int offset)
		{
			cs cs = base.Parent.MergedRanges;
			cs cs2 = new cs(base.Parent);
			foreach (object obj in cs.a())
			{
				d5 d = (d5)obj;
				d.b(index, offset);
				if (d.Height >= 1)
				{
					cs2.b(d);
				}
			}
			base.Parent.MergedRanges = cs2;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00048104 File Offset: 0x00047104
		protected override void FixPageBreaksIndexes(int index, int offset)
		{
			HorizontalPageBreakCollection r = base.Parent.r;
			HorizontalPageBreakCollection horizontalPageBreakCollection = new HorizontalPageBreakCollection();
			foreach (HorizontalPageBreak horizontalPageBreak in r)
			{
				if (horizontalPageBreak.a(index, offset))
				{
					horizontalPageBreakCollection.b(horizontalPageBreak);
				}
			}
			base.Parent.r = horizontalPageBreakCollection;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00048174 File Offset: 0x00047174
		internal new void a(int A_0, int A_1, ExcelRow A_2)
		{
			Hashtable a_ = ExcelRowCollection.a(A_2);
			base.FixAllIndexes(A_0, A_1);
			ArrayList arrayList = new ArrayList();
			for (int i = A_1 - 1; i >= 0; i--)
			{
				ExcelRow excelRow;
				if (A_2 != null)
				{
					excelRow = new ExcelRow(this, A_2);
					excelRow.f = A_0 + i;
				}
				else
				{
					excelRow = new ExcelRow(this, A_0 + i);
				}
				base.Items.Insert(A_0, excelRow);
				arrayList.Add(excelRow);
			}
			ExcelRowCollection.a(a_, arrayList);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x000481E0 File Offset: 0x000471E0
		private new static Hashtable a(ExcelRow A_0)
		{
			Hashtable hashtable = new Hashtable();
			if (A_0 != null)
			{
				foreach (ExcelCell excelCell in A_0.AllocatedCells)
				{
					CellRange mergedRange = excelCell.MergedRange;
					if (mergedRange != null && mergedRange.FirstRowIndex == A_0.Index && mergedRange.LastRowIndex == A_0.Index)
					{
						hashtable[mergedRange] = null;
					}
				}
			}
			return hashtable;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00048260 File Offset: 0x00047260
		private new static void a(Hashtable A_0, ArrayList A_1)
		{
			foreach (object obj in A_1)
			{
				ExcelRow excelRow = (ExcelRow)obj;
				foreach (object obj2 in A_0)
				{
					CellRange cellRange = (CellRange)((DictionaryEntry)obj2).Key;
					excelRow.Cells.GetSubrangeAbsolute(excelRow.Index, cellRange.FirstColumnIndex, excelRow.Index, cellRange.LastColumnIndex).Merged = true;
				}
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0004832C File Offset: 0x0004732C
		protected override void RemoveComments(int index)
		{
			ExcelRow excelRow = base.Items[index];
			if (excelRow != null)
			{
				foreach (ExcelCell excelCell in excelRow.AllocatedCells)
				{
					if (excelCell.HasComment)
					{
						excelCell.Comment = null;
					}
				}
			}
		}
	}
}
