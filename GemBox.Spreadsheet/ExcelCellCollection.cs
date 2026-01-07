using System;
using System.Collections;
using System.Collections.Generic;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200017F RID: 383
	public sealed class ExcelCellCollection : ExcelRowColumnCellCollectionBase, IEnumerable<ExcelCell>
	{
		// Token: 0x06000C54 RID: 3156 RVA: 0x000478E0 File Offset: 0x000468E0
		internal ExcelCellCollection(ExcelWorksheet A_0) : base(A_0)
		{
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x000478F4 File Offset: 0x000468F4
		internal ExcelCellCollection(ExcelWorksheet A_0, ExcelCellCollection A_1) : base(A_0)
		{
			foreach (ExcelCell a_ in A_1)
			{
				this.a.Add(new ExcelCell(base.Parent, a_));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00047960 File Offset: 0x00046960
		protected override ICollection ItemsCore
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00047968 File Offset: 0x00046968
		private void a(int A_0)
		{
			if (A_0 > this.a.Count - 1)
			{
				ExcelColumnCollection.a(A_0);
				int num = A_0 - (this.a.Count - 1);
				for (int i = 0; i < num; i++)
				{
					this.a.Add(new ExcelCell(base.Parent));
				}
			}
		}

		// Token: 0x17000132 RID: 306
		public ExcelCell this[int index]
		{
			get
			{
				this.a(index);
				return this.a[index];
			}
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x000479D4 File Offset: 0x000469D4
		internal void b(int A_0)
		{
			if (this.a.Count > A_0)
			{
				ExcelCell excelCell = this[A_0];
				if (excelCell.HasComment)
				{
					excelCell.Comment = null;
				}
				this.a.RemoveAt(A_0);
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00047A14 File Offset: 0x00046A14
		internal void a(int A_0, int A_1, ExcelCell A_2)
		{
			if (A_2 != null)
			{
				this.a(A_0);
			}
			if (this.a.Count > A_0)
			{
				for (int i = 0; i < A_1; i++)
				{
					ExcelCell item;
					if (A_2 == null)
					{
						item = new ExcelCell(base.Parent);
					}
					else
					{
						item = new ExcelCell(base.Parent, A_2);
					}
					this.a.Insert(A_0, item);
				}
			}
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00047A70 File Offset: 0x00046A70
		public new IEnumerator<ExcelCell> GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x04000840 RID: 2112
		private readonly List<ExcelCell> a = new List<ExcelCell>();
	}
}
