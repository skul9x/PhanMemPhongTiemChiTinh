using System;
using System.Collections;
using System.Collections.Generic;

namespace C1.C1Excel
{
	// Token: 0x0200002F RID: 47
	public class XLCellRangeCollection : IEnumerable
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x0000E968 File Offset: 0x0000B168
		internal XLCellRangeCollection(XLSheet sheet)
		{
			this.\u0002 = new List<XLCellRange>();
			this.\u0001 = sheet;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000E984 File Offset: 0x0000B184
		internal XLCellRangeCollection(C1XLBook book)
		{
			this.\u0002 = new List<XLCellRange>();
			this.\u0001 = book;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000E9A0 File Offset: 0x0000B1A0
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0002.GetEnumerator();
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000E9B4 File Offset: 0x0000B1B4
		public int Count
		{
			get
			{
				return this.\u0002.Count;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000E9C4 File Offset: 0x0000B1C4
		public XLSheet Sheet
		{
			get
			{
				if (!(this.\u0001 is XLSheet))
				{
					return null;
				}
				return (XLSheet)this.\u0001;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000E9E0 File Offset: 0x0000B1E0
		public C1XLBook Book
		{
			get
			{
				if (this.\u0001 is C1XLBook)
				{
					return (C1XLBook)this.\u0001;
				}
				if (!(this.\u0001 is XLSheet))
				{
					return null;
				}
				return ((XLSheet)this.\u0001).Book;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000EA1C File Offset: 0x0000B21C
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000EA38 File Offset: 0x0000B238
		public int ActiveIndex
		{
			get
			{
				return Math.Max(0, Math.Min(this.\u0003, this.Count - 1));
			}
			set
			{
				if (this.\u0003 != value)
				{
					this.\u0003 = value;
				}
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000EA4C File Offset: 0x0000B24C
		public void Clear()
		{
			this.\u0002.Clear();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000EA5C File Offset: 0x0000B25C
		public bool Contains(XLCellRange cr)
		{
			return this.\u0002.Contains(cr);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000EA6C File Offset: 0x0000B26C
		public int IndexOf(XLCellRange cr)
		{
			return this.\u0002.IndexOf(cr);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000EA7C File Offset: 0x0000B27C
		public void Remove(XLCellRange cr)
		{
			this.\u0002.Remove(cr);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000EA8C File Offset: 0x0000B28C
		public void RemoveAt(int index)
		{
			this.\u0002.RemoveAt(index);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000EA9C File Offset: 0x0000B29C
		public XLCellRange Add(XLCellRange cr)
		{
			return this.Insert(this.Count, cr);
		}

		// Token: 0x17000081 RID: 129
		public XLCellRange this[int index]
		{
			get
			{
				return this.\u0002[index];
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000EABC File Offset: 0x0000B2BC
		public XLCellRange Add(int rowIndex, int colIndex, int rowCount, int colCount)
		{
			if (rowCount <= 0 || colCount <= 0)
			{
				return null;
			}
			return this.Add(new XLCellRange(rowIndex, rowIndex + rowCount - 1, colIndex, colIndex + colCount - 1));
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000EAE4 File Offset: 0x0000B2E4
		public XLCellRange Insert(int index, XLCellRange cr)
		{
			if (cr.IsEmpty)
			{
				return null;
			}
			if (this.Sheet != null && this.Sheet.MergedCells == this)
			{
				List<XLCellRange> list = new List<XLCellRange>();
				for (int i = 0; i < this.Sheet.MergedCells.Count; i++)
				{
					XLCellRange xlcellRange = this.Sheet.MergedCells[i];
					if (xlcellRange.Intersects(cr))
					{
						if (!cr.Contains(xlcellRange))
						{
							return null;
						}
						list.Add(xlcellRange);
					}
				}
				foreach (XLCellRange item in list)
				{
					this.\u0002.Remove(item);
					index--;
				}
			}
			this.\u0002.Insert(index, cr);
			return cr;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000EBC0 File Offset: 0x0000B3C0
		internal XLCellRangeCollection Clone(XLSheet sheet)
		{
			XLCellRangeCollection xlcellRangeCollection = new XLCellRangeCollection(sheet);
			foreach (object obj in ((IEnumerable)this))
			{
				XLCellRange xlcellRange = (XLCellRange)obj;
				xlcellRangeCollection.\u0002.Add(xlcellRange.Clone());
			}
			return xlcellRangeCollection;
		}

		// Token: 0x04000275 RID: 629
		private object \u0001;

		// Token: 0x04000276 RID: 630
		private List<XLCellRange> \u0002;

		// Token: 0x04000277 RID: 631
		private int \u0003;
	}
}
