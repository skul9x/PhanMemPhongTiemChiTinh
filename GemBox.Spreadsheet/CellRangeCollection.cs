using System;
using System.Collections.ObjectModel;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200016A RID: 362
	public sealed class CellRangeCollection : Collection<CellRange>
	{
		// Token: 0x06000BAB RID: 2987 RVA: 0x00045E07 File Offset: 0x00044E07
		internal CellRangeCollection()
		{
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00045E10 File Offset: 0x00044E10
		internal CellRangeCollection(CellRangeCollection A_0, ExcelWorksheet A_1)
		{
			foreach (CellRange a_ in A_0)
			{
				base.Add(CellRangeCollection.a(a_, A_1));
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00045E64 File Offset: 0x00044E64
		private static CellRange a(CellRange A_0, ExcelWorksheet A_1)
		{
			return A_1.Cells.GetSubrangeAbsolute(A_0.FirstRowIndex, A_0.FirstColumnIndex, A_0.LastRowIndex, A_0.LastColumnIndex);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00045E8C File Offset: 0x00044E8C
		public CellRange Add(ExcelWorksheet worksheet, string cellReference)
		{
			if (worksheet == null)
			{
				throw new ArgumentNullException("worksheet");
			}
			if (cellReference == null)
			{
				throw new ArgumentNullException("cellReference");
			}
			if (string.IsNullOrEmpty(cellReference))
			{
				throw new ArgumentException("Value cannot be empty.", "cellReference");
			}
			CellRange cellRange = DataValidation.a.b(cellReference, worksheet);
			base.Add(cellRange);
			return cellRange;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00045EDD File Offset: 0x00044EDD
		protected override void InsertItem(int index, CellRange item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00045EF5 File Offset: 0x00044EF5
		protected override void SetItem(int index, CellRange item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}
	}
}
