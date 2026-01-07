using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000185 RID: 389
	public sealed class ExcelColumn : ExcelColumnRowBase
	{
		// Token: 0x06000C9B RID: 3227 RVA: 0x00048394 File Offset: 0x00047394
		internal ExcelColumn(ExcelColumnCollection A_0, int A_1) : base(A_0, A_1)
		{
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x000483A5 File Offset: 0x000473A5
		internal ExcelColumn(ExcelColumnCollection A_0, ExcelColumn A_1) : base(A_0, A_1)
		{
			this.a = A_1.a;
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x000483C2 File Offset: 0x000473C2
		public CellRange Cells
		{
			get
			{
				if (this.g == null)
				{
					this.g = new CellRange(base.Parent.Parent, 0, base.Index, 1048575, base.Index);
				}
				return this.g;
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000483FA File Offset: 0x000473FA
		internal override CellRange GetCellRange()
		{
			return this.Cells;
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x00048402 File Offset: 0x00047402
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x00048424 File Offset: 0x00047424
		public int Width
		{
			get
			{
				if (this.a != -1)
				{
					return this.a;
				}
				return base.Parent.Parent.DefaultColumnWidth;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0004842D File Offset: 0x0004742D
		public void AutoFit()
		{
			this.a(0f, null, null, false, false);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0004843E File Offset: 0x0004743E
		public void AutoFitAdvanced(float scaling)
		{
			this.a(scaling, null, null, true, false);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0004844B File Offset: 0x0004744B
		public void AutoFitAdvanced(float scaling, ExcelRow firstRow, ExcelRow lastRow)
		{
			this.a(scaling, firstRow, lastRow, true, true);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00048458 File Offset: 0x00047458
		private void a(float A_0, ExcelRow A_1, ExcelRow A_2, bool A_3, bool A_4)
		{
			int num = 2;
			CellRangeEnumerator readEnumerator = this.Cells.GetReadEnumerator();
			while (readEnumerator.MoveNext())
			{
				ExcelCell excelCell = readEnumerator.Current;
				CellRange mergedRange = excelCell.MergedRange;
				if (mergedRange == null || mergedRange.Width <= 1)
				{
					if (A_4)
					{
						if (readEnumerator.CurrentRow < A_1.Index)
						{
							continue;
						}
						if (readEnumerator.CurrentRow > A_2.Index)
						{
							break;
						}
					}
					object value = readEnumerator.Current.Value;
					if (value != null)
					{
						if (A_3)
						{
							string text = value.ToString();
							if (text != null)
							{
								int num2 = cj.a(text, readEnumerator.Current.Style.Font.Name, 8f, readEnumerator.Current.Style.Font.Weight == 700);
								if (num2 > num)
								{
									num = num2;
								}
							}
						}
						else
						{
							string[] array = value.ToString().Split(new char[]
							{
								'\n'
							});
							foreach (string text2 in array)
							{
								if (text2.Length > num)
								{
									num = text2.Length;
								}
							}
						}
					}
				}
			}
			if (A_3)
			{
				this.Width = (int)((float)(num * 45) * A_0);
				return;
			}
			this.a = num * 340;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x000485A0 File Offset: 0x000475A0
		public void Delete()
		{
			foreach (ExcelRow excelRow in base.Parent.Parent.Rows)
			{
				excelRow.AllocatedCells.b(base.Index);
			}
			((ExcelRowColumnCollectionBase)base.Parent).b(base.Index);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00048618 File Offset: 0x00047618
		public void InsertEmpty(int columnCount)
		{
			foreach (ExcelRow excelRow in base.Parent.Parent.Rows)
			{
				excelRow.AllocatedCells.a(base.Index, columnCount, null);
			}
			((ExcelColumnCollection)base.Parent).a(base.Index, columnCount, null);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00048694 File Offset: 0x00047694
		public void InsertCopy(int columnCount, ExcelColumn sourceColumn)
		{
			ExcelRowCollection rows = sourceColumn.Parent.Parent.Rows;
			int num = 0;
			foreach (ExcelRow excelRow in base.Parent.Parent.Rows)
			{
				ExcelCellCollection allocatedCells = rows[num].AllocatedCells;
				ExcelCell a_ = null;
				if (allocatedCells.Count > sourceColumn.Index)
				{
					a_ = allocatedCells[sourceColumn.Index];
				}
				excelRow.AllocatedCells.a(base.Index, columnCount, a_);
				num++;
			}
			((ExcelColumnCollection)base.Parent).a(base.Index, columnCount, sourceColumn);
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00048758 File Offset: 0x00047758
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x00048760 File Offset: 0x00047760
		internal override int Extent
		{
			get
			{
				return this.Width;
			}
			set
			{
				this.Width = value;
			}
		}

		// Token: 0x0400084D RID: 2125
		private new int a = -1;
	}
}
