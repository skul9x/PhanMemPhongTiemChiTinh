using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000181 RID: 385
	public sealed class ExcelRow : ExcelColumnRowBase
	{
		// Token: 0x06000C6D RID: 3181 RVA: 0x00047C23 File Offset: 0x00046C23
		internal ExcelRow(ExcelRowCollection A_0, int A_1) : base(A_0, A_1)
		{
			this.c = new ExcelCellCollection(A_0.Parent);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00047C45 File Offset: 0x00046C45
		internal ExcelRow(ExcelRowCollection A_0, ExcelRow A_1) : base(A_0, A_1)
		{
			this.b = A_1.b;
			this.c = new ExcelCellCollection(A_0.Parent, A_1.c);
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00047C79 File Offset: 0x00046C79
		public CellRange Cells
		{
			get
			{
				if (this.g == null)
				{
					this.g = new CellRange(base.Parent.Parent, base.Index, 0, base.Index, 16383);
				}
				return this.g;
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00047CB1 File Offset: 0x00046CB1
		internal override CellRange GetCellRange()
		{
			return this.Cells;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00047CB9 File Offset: 0x00046CB9
		public ExcelCellCollection AllocatedCells
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x00047CC1 File Offset: 0x00046CC1
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x00047CE3 File Offset: 0x00046CE3
		public int Height
		{
			get
			{
				if (this.b != -1)
				{
					return this.b;
				}
				return base.Parent.Parent.DefaultRowHeight;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00047CEC File Offset: 0x00046CEC
		public void Delete()
		{
			((ExcelRowColumnCollectionBase)base.Parent).b(base.Index);
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00047D04 File Offset: 0x00046D04
		public void InsertEmpty(int rowCount)
		{
			((ExcelRowCollection)base.Parent).a(base.Index, rowCount, null);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00047D1E File Offset: 0x00046D1E
		public void InsertCopy(int rowCount, ExcelRow sourceRow)
		{
			((ExcelRowCollection)base.Parent).a(base.Index, rowCount, sourceRow);
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00047D38 File Offset: 0x00046D38
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00047D40 File Offset: 0x00046D40
		internal override int Extent
		{
			get
			{
				return this.Height;
			}
			set
			{
				this.Height = value;
			}
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00047D4C File Offset: 0x00046D4C
		public void AutoFit()
		{
			int num = 1;
			CellRangeEnumerator readEnumerator = this.Cells.GetReadEnumerator();
			while (readEnumerator.MoveNext())
			{
				ExcelCell excelCell = readEnumerator.Current;
				CellRange mergedRange = excelCell.MergedRange;
				if (mergedRange == null || mergedRange.Height <= 1)
				{
					object value = readEnumerator.Current.Value;
					if (value != null)
					{
						int num2 = cj.a(value.ToString(), '\n') + 1;
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
			}
			this.b = num * ((ExcelRowCollection)base.Parent).Parent.DefaultRowHeight;
		}

		// Token: 0x04000848 RID: 2120
		internal new const int a = 255;

		// Token: 0x04000849 RID: 2121
		private int b = -1;

		// Token: 0x0400084A RID: 2122
		private ExcelCellCollection c;
	}
}
