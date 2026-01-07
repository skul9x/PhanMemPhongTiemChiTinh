using System;
using System.Collections;
using System.Collections.Generic;
using \u0090\u009F\u0004;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000035 RID: 53
	public class XLNamedRangeCollection : IEnumerable
	{
		// Token: 0x06000237 RID: 567 RVA: 0x00010B74 File Offset: 0x0000D374
		internal XLNamedRangeCollection(C1XLBook book)
		{
			this.\u0002 = new List<XLNamedRange>();
			this.\u0001 = book;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00010B90 File Offset: 0x0000D390
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0002.GetEnumerator();
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00010BA4 File Offset: 0x0000D3A4
		public int Count
		{
			get
			{
				return this.\u0002.Count;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00010BB4 File Offset: 0x0000D3B4
		public C1XLBook Book
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00010BBC File Offset: 0x0000D3BC
		public void Clear()
		{
			this.\u0082\u009D\u0004(0, this.\u0002.Count - 1);
			this.\u0002.Clear();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00010BE0 File Offset: 0x0000D3E0
		public bool Contains(XLNamedRange namedRange)
		{
			return this.\u0002.Contains(namedRange);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00010BF0 File Offset: 0x0000D3F0
		public bool Contains(string name)
		{
			return this.IndexOf(name) != -1;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00010C00 File Offset: 0x0000D400
		public int IndexOf(XLNamedRange nr)
		{
			return this.\u0002.IndexOf(nr);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00010C10 File Offset: 0x0000D410
		public int IndexOf(string name)
		{
			for (int i = 0; i < this.\u0002.Count; i++)
			{
				if (this.\u0002[i].Name.ToUpper().Equals(name.ToUpper()))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00010C5C File Offset: 0x0000D45C
		public bool Remove(XLNamedRange nr)
		{
			int num = this.\u0002.IndexOf(nr);
			if (num != -1)
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00010C84 File Offset: 0x0000D484
		public void Remove(string name)
		{
			int num = this.IndexOf(name);
			if (num < 0)
			{
				throw new IndexOutOfRangeException(string.Format("Named range '{0}' not found.", name));
			}
			this.RemoveAt(num);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00010CB8 File Offset: 0x0000D4B8
		public void RemoveAt(int index)
		{
			this.\u0082\u009D\u0004(index, index);
			this.\u0002.RemoveAt(index);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00010CD0 File Offset: 0x0000D4D0
		public XLNamedRange Add(XLNamedRange namedRange)
		{
			return this.Insert(this.Count, namedRange);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00010CE0 File Offset: 0x0000D4E0
		public XLNamedRange Add(string name, XLCellRange cellRange)
		{
			return this.Add(name, new XLCellRange[]
			{
				cellRange
			});
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00010D00 File Offset: 0x0000D500
		public XLNamedRange Add(string name, XLCellRange[] cellRanges)
		{
			if (string.IsNullOrEmpty(name) || cellRanges == null || cellRanges.Length == 0)
			{
				return null;
			}
			foreach (XLCellRange xlcellRange in cellRanges)
			{
				if (xlcellRange == null || (xlcellRange.IsEmpty && !xlcellRange.IsZero))
				{
					return null;
				}
				xlcellRange.Book = this.\u0001;
				if (this.\u0001 != null && xlcellRange.SheetFrom == -1 && !xlcellRange.IsZero)
				{
					xlcellRange.SheetFrom = 0;
					xlcellRange.SheetTo = this.\u0001.Sheets.Count - 1;
				}
			}
			return this.Add(new XLNamedRange(this.\u0001, name, cellRanges));
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00010DA4 File Offset: 0x0000D5A4
		public XLNamedRange Add(string name, XLSheet sheet, int rowIndex, int colIndex)
		{
			return this.Add(name, new XLCellRange(sheet, rowIndex, rowIndex, colIndex, colIndex, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute));
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00010DC8 File Offset: 0x0000D5C8
		public XLNamedRange Add(string name, int firstSheetIndex, int lastSheetIndex, int rowIndex, int colIndex)
		{
			return this.Add(name, new XLCellRange(firstSheetIndex, lastSheetIndex, rowIndex, rowIndex, colIndex, colIndex, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute));
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00010DF0 File Offset: 0x0000D5F0
		public XLNamedRange Add(string name, XLSheet sheet, int rowIndex, int colIndex, int rowCount, int colCount)
		{
			return this.Add(name, new XLCellRange(sheet, rowIndex, rowIndex + rowCount - 1, colIndex, colIndex + colCount - 1, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute));
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00010E20 File Offset: 0x0000D620
		public XLNamedRange Insert(int index, XLNamedRange namedRange)
		{
			if (namedRange.IsEmpty && !namedRange.IsBuiltInName && !namedRange.IsNameOnly)
			{
				return null;
			}
			if (namedRange.Book != null && !namedRange.IsBuiltInName)
			{
				int num = this.IndexOf(namedRange.Name);
				if (num != -1 && this.\u0002[num].TabSheet == namedRange.TabSheet)
				{
					throw new ArgumentException(C1XLBook.\u0086\u0005\u0002("Named range is already a member of this workbook."));
				}
			}
			namedRange.\u0001 = this.\u0001;
			this.\u0002.Insert(index, namedRange);
			return namedRange;
		}

		// Token: 0x1700009D RID: 157
		public XLNamedRange this[int index]
		{
			get
			{
				if (index >= 0 && index < this.Count)
				{
					return this.\u0002[index];
				}
				return null;
			}
		}

		// Token: 0x1700009E RID: 158
		public XLNamedRange this[string name]
		{
			get
			{
				int num = this.IndexOf(name);
				if (num != -1)
				{
					return this.\u0002[num];
				}
				return null;
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00010EF4 File Offset: 0x0000D6F4
		internal XLNamedRangeCollection Clone(C1XLBook book)
		{
			XLNamedRangeCollection xlnamedRangeCollection = new XLNamedRangeCollection(book);
			foreach (object obj in ((IEnumerable)this))
			{
				XLNamedRange xlnamedRange = (XLNamedRange)obj;
				xlnamedRangeCollection.\u0002.Add(xlnamedRange.Clone(book));
			}
			return xlnamedRangeCollection;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00010F5C File Offset: 0x0000D75C
		internal void \u0008\u0003\u0005()
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (!this[i].Corrected)
				{
					this.RemoveAt(i);
					i--;
				}
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00010F94 File Offset: 0x0000D794
		private void \u0082\u009D\u0004(int begin, int end)
		{
			if (this.\u0001 == null || begin > end || begin < 0 || end >= this.\u0002.Count)
			{
				return;
			}
			if (this.\u0001.KeepFormulas)
			{
				foreach (object obj in ((IEnumerable)this.\u0001.Sheets))
				{
					XLSheet xlsheet = (XLSheet)obj;
					\u009B\u008E\u0004 u009B_u008E_u = new \u009B\u008E\u0004(xlsheet);
					for (int i = 0; i < xlsheet.Rows.Count; i++)
					{
						XLRow xlrow = xlsheet.Rows[i];
						if (xlrow.\u000E != null)
						{
							for (int j = 0; j < xlrow.\u000E.Count; j++)
							{
								XLCell xlcell = xlrow.\u000E[j];
								if (xlcell != null && xlcell.\u0005 != null)
								{
									if (xlcell.\u0005.IsShared)
									{
										foreach (\u009D\u008E\u0004 bf in u009B_u008E_u)
										{
											if (xlcell.\u0005.\u0015\u0002\u0005(bf))
											{
												xlcell.\u0005 = null;
												break;
											}
										}
									}
									if (xlcell.\u0005 != null)
									{
										bool flag = xlcell.\u0005.IsParentShared;
										\u008F\u009F\u0004[] array = flag ? xlcell.\u0005.SharedTokens : xlcell.\u0005.Tokens;
										foreach (\u008F\u009F\u0004 u008F_u009F_u in array)
										{
											if (u008F_u009F_u is \u001C\u0001\u0005)
											{
												int num = ((\u001C\u0001\u0005)u008F_u009F_u).Index - 1;
												if (begin <= num && end >= num)
												{
													if (flag)
													{
														u009B_u008E_u.Add(xlcell.\u0005);
													}
													xlcell.\u0005 = null;
													break;
												}
												if (num > end)
												{
													((\u001C\u0001\u0005)u008F_u009F_u).Index -= end - begin + 1;
													xlcell.\u0005.Data = (xlcell.\u0005.SharedData = null);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000111F4 File Offset: 0x0000D9F4
		internal void \u009A\u0001\u0005(XLSheet sheet, int delta)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Book.Sheets.Contains(sheet))
				{
					this[i].\u0012 = null;
				}
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00011238 File Offset: 0x0000DA38
		internal void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Book.Sheets.Contains(sheet))
				{
					foreach (XLCellRange xlcellRange in this[i].CellRanges)
					{
						xlcellRange.\u009B\u0001\u0005(sheet, row, delta);
					}
					this[i].\u0012 = null;
				}
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000112A4 File Offset: 0x0000DAA4
		internal void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Book.Sheets.Contains(sheet))
				{
					foreach (XLCellRange xlcellRange in this[i].CellRanges)
					{
						xlcellRange.\u009C\u0001\u0005(sheet, col, delta);
					}
					this[i].\u0012 = null;
				}
			}
		}

		// Token: 0x040002AB RID: 683
		internal C1XLBook \u0001;

		// Token: 0x040002AC RID: 684
		private List<XLNamedRange> \u0002;
	}
}
