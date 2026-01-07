using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using \u0017\u0004\u0002;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000030 RID: 48
	public class XLCellRange : ICloneable
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x0000EC28 File Offset: 0x0000B428
		public XLCellRange()
		{
			this.\u0002 = XLReferenceType.Relative;
			this.\u0003 = XLReferenceType.Relative;
			this.\u0004 = XLReferenceType.Relative;
			this.\u0005 = XLReferenceType.Relative;
			this.\u0006 = -1;
			this.\u0007 = -1;
			this.\u0008 = 0;
			this.\u000F = -1;
			this.\u000E = 0;
			this.\u0010 = -1;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000EC88 File Offset: 0x0000B488
		public XLCellRange(int rowFrom, int rowTo, int colFrom, int colTo) : this(0, -1, rowFrom, rowTo, colFrom, colTo, XLReferenceType.Relative, XLReferenceType.Relative, XLReferenceType.Relative, XLReferenceType.Relative)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000ECA8 File Offset: 0x0000B4A8
		public XLCellRange(XLSheet sheet, int rowFrom, int rowTo, int colFrom, int colTo) : this(sheet, rowFrom, rowTo, colFrom, colTo, XLReferenceType.Relative, XLReferenceType.Relative, XLReferenceType.Relative, XLReferenceType.Relative)
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000ECC8 File Offset: 0x0000B4C8
		public XLCellRange(XLSheet sheet, int rowFrom, int rowTo, int colFrom, int colTo, XLReferenceType rowFromRef, XLReferenceType rowToRef, XLReferenceType colFromRef, XLReferenceType colToRef) : this(0, -1, rowFrom, rowTo, colFrom, colTo, rowFromRef, rowToRef, colFromRef, colToRef)
		{
			if (sheet != null)
			{
				if (sheet.Book != null)
				{
					this.\u0001 = sheet.Book;
					this.\u0006 = (this.\u0007 = this.\u0001.Sheets.IndexOf(sheet));
					if (this.\u000F >= this.\u0001.MaxRows)
					{
						string format = \u0019\u0004\u0002.\u0086\u0005\u0002("Maximum number of rows exceeded ({0}).");
						throw new ArgumentException(string.Format(format, this.\u0001.MaxRows - 1));
					}
					if (this.\u0010 >= this.\u0001.MaxColumns)
					{
						string format2 = \u0019\u0004\u0002.\u0086\u0005\u0002("Maximum number of columns exceeded ({0}).");
						throw new ArgumentException(string.Format(format2, this.\u0001.MaxColumns - 1));
					}
				}
				else
				{
					this.\u0006 = (this.\u0007 = 0);
				}
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000EDB0 File Offset: 0x0000B5B0
		public XLCellRange(XLSheet ws, int row, int col, XLReferenceType rowRef, XLReferenceType colRef) : this(ws, row, row, col, col, rowRef, colRef, rowRef, colRef)
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000EDD0 File Offset: 0x0000B5D0
		public XLCellRange(int sheetFrom, int sheetTo, int rowFrom, int rowTo, int colFrom, int colTo, XLReferenceType rowFromRef, XLReferenceType rowToRef, XLReferenceType colFromRef, XLReferenceType colToRef)
		{
			if (rowFrom < 0 && colFrom < 0)
			{
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Negative begin index of cell range."));
			}
			if (sheetFrom > 32767 || sheetTo > 32767)
			{
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Maximum number of sheets (32767)."));
			}
			this.\u0002 = rowFromRef;
			this.\u0003 = rowToRef;
			this.\u0004 = colFromRef;
			this.\u0005 = colToRef;
			this.\u0006 = sheetFrom;
			this.\u0007 = sheetTo;
			this.\u0008 = rowFrom;
			this.\u000F = rowTo;
			this.\u000E = colFrom;
			this.\u0010 = colTo;
			this.\u0011\u0007\u0003();
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000EE78 File Offset: 0x0000B678
		public XLCellRange(XLSheet sheet, string reference) : this(sheet.Book, string.Format("{0}!{1}", sheet.Name, reference))
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000EE98 File Offset: 0x0000B698
		public XLCellRange(C1XLBook book, string reference) : this()
		{
			this.\u0001 = book;
			string text = reference.Trim();
			if (text.StartsWith("INDIRECT(") && text.EndsWith(")"))
			{
				text = text.Substring(9, text.Length - 10);
				this.\u0011 = XLRangeType.Indirect;
			}
			else if (text.StartsWith("OFFSET(") && text.EndsWith(")"))
			{
				text = text.Substring(7, text.Length - 8);
				this.\u0011 = XLRangeType.Offset;
			}
			string[] array = text.Split(new char[]
			{
				'!'
			});
			string text2;
			if (array.Length == 1)
			{
				text2 = array[0];
			}
			else
			{
				string[] array2 = array[0].Split(new char[]
				{
					':'
				});
				if (array2.Length == 1)
				{
					this.\u0006 = (this.\u0007 = book.Sheets.IndexOf(array2[0].Trim(new char[]
					{
						'\''
					})));
				}
				else
				{
					this.\u0006 = book.Sheets.IndexOf(array2[0].Trim(new char[]
					{
						'\''
					}));
					this.SheetTo = book.Sheets.IndexOf(array2[1].Trim(new char[]
					{
						'\''
					}));
				}
				text2 = array[1];
			}
			string[] array3 = text2.Trim().Split(new char[]
			{
				':'
			});
			\u0094\u008F\u0004 u0094_u008F_u;
			if (array3.Length == 1)
			{
				u0094_u008F_u = new \u0094\u008F\u0004(array3[0].Trim());
				this.\u0003 = (this.\u0005 = u0094_u008F_u.ColumnRef);
				this.\u0002 = (this.\u0004 = u0094_u008F_u.RowRef);
				this.\u000E = (this.\u0010 = u0094_u008F_u.Column);
				this.\u0008 = (this.\u000F = u0094_u008F_u.Row);
				return;
			}
			u0094_u008F_u = new \u0094\u008F\u0004(array3[0].Trim());
			this.\u0003 = u0094_u008F_u.ColumnRef;
			this.\u0002 = u0094_u008F_u.RowRef;
			this.\u000E = u0094_u008F_u.Column;
			this.\u0008 = u0094_u008F_u.Row;
			u0094_u008F_u = new \u0094\u008F\u0004(array3[1].Trim());
			this.\u0005 = u0094_u008F_u.ColumnRef;
			this.\u0004 = u0094_u008F_u.RowRef;
			this.\u0010 = u0094_u008F_u.Column;
			this.\u000F = u0094_u008F_u.Row;
			this.\u0011\u0007\u0003();
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000F114 File Offset: 0x0000B914
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000F11C File Offset: 0x0000B91C
		public XLCellRange Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000F128 File Offset: 0x0000B928
		internal XLCellRange Clone(C1XLBook book)
		{
			XLCellRange xlcellRange = (XLCellRange)base.MemberwiseClone();
			xlcellRange.\u0001 = book;
			return xlcellRange;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000F14C File Offset: 0x0000B94C
		public override string ToString()
		{
			if (this.RowCount < 1 && this.ColumnCount < 1)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (this.Book != null && this.SheetCount > 0 && this.\u0006 >= 0)
			{
				XLSheetCollection sheets = this.Book.Sheets;
				if (this.\u0006 < sheets.Count)
				{
					if (this.SheetFrom != this.SheetTo)
					{
						stringBuilder.Append(XLCellRange.\u0099\u008E(sheets[this.\u0006].Name)).Append(':').Append(XLCellRange.\u0099\u008E(sheets[this.\u0007].Name));
					}
					else
					{
						stringBuilder.Append(XLCellRange.\u0099\u008E(sheets[this.\u0006].Name));
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append('!');
					}
				}
			}
			stringBuilder.Append(this.\u008C\u009D\u0010(false));
			switch (this.\u0011)
			{
			case XLRangeType.Indirect:
				stringBuilder.Insert(0, "INDIRECT(");
				stringBuilder.Append(')');
				break;
			case XLRangeType.Offset:
				stringBuilder.Insert(0, "OFFSET(");
				stringBuilder.Append(')');
				break;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000F290 File Offset: 0x0000BA90
		internal string \u008C\u009D\u0010()
		{
			return this.\u008C\u009D\u0010(true);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000F29C File Offset: 0x0000BA9C
		private string \u008C\u009D\u0010(bool show)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.RowFrom != this.RowTo || this.ColumnFrom != this.ColumnTo)
			{
				int row = (this.RowCount > 0 && this.RowCount != this.Book.MaxRows) ? this.RowFrom : -1;
				int col = (this.ColumnCount > 0 && this.ColumnCount != this.Book.MaxColumns) ? this.ColumnFrom : -1;
				\u0094\u008F\u0004 u0094_u008F_u = this.\u008D\u009D\u0010(show, row, col, this.RowFromRef, this.ColumnFromRef);
				stringBuilder.Append(u0094_u008F_u.ToString()).Append(':');
				row = ((show || this.RowCount != this.Book.MaxRows) ? this.RowTo : -1);
				col = ((show || this.ColumnCount != this.Book.MaxColumns) ? this.ColumnTo : -1);
				u0094_u008F_u = this.\u008D\u009D\u0010(show, row, col, this.RowToRef, this.ColumnToRef);
				stringBuilder.Append(u0094_u008F_u.ToString());
			}
			else
			{
				int row2 = (this.RowCount > 0) ? this.RowFrom : -1;
				int col2 = (this.ColumnCount > 0 && this.ColumnCount != this.Book.MaxColumns) ? this.ColumnFrom : -1;
				\u0094\u008F\u0004 u0094_u008F_u = this.\u008D\u009D\u0010(show, row2, col2, this.RowFromRef, this.ColumnFromRef);
				stringBuilder.Append(u0094_u008F_u.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000F410 File Offset: 0x0000BC10
		private \u0094\u008F\u0004 \u008D\u009D\u0010(bool show, int row, int col, XLReferenceType rowRef, XLReferenceType colRef)
		{
			if (show)
			{
				row = Math.Min(Math.Max(0, row), this.Book.MaxRows - 1);
				col = Math.Min(Math.Max(0, col), this.Book.MaxColumns - 1);
			}
			return new \u0094\u008F\u0004(row, col, rowRef, colRef);
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000F464 File Offset: 0x0000BC64
		public bool IsEmpty
		{
			get
			{
				return this.RowCount < 1 && this.ColumnCount < 1;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000F47C File Offset: 0x0000BC7C
		public int RowFrom
		{
			get
			{
				return this.\u0008;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000F484 File Offset: 0x0000BC84
		public int ColumnFrom
		{
			get
			{
				return this.\u000E;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000F48C File Offset: 0x0000BC8C
		public int RowCount
		{
			get
			{
				if (this.\u000F < 0 || this.\u0008 < 0)
				{
					return 0;
				}
				return this.\u000F - this.\u0008 + 1;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000F4B4 File Offset: 0x0000BCB4
		public int ColumnCount
		{
			get
			{
				if (this.\u0010 < 0 || this.\u000E < 0)
				{
					return 0;
				}
				return this.\u0010 - this.\u000E + 1;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000F4DC File Offset: 0x0000BCDC
		public int SheetCount
		{
			get
			{
				if (this.\u0007 < 0 || this.\u0006 < 0)
				{
					return 0;
				}
				return this.\u0007 - this.\u0006 + 1;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000F504 File Offset: 0x0000BD04
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000F50C File Offset: 0x0000BD0C
		public int RowTo
		{
			get
			{
				return this.\u000F;
			}
			set
			{
				this.\u000F = value;
				this.\u0011\u0007\u0003();
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000F51C File Offset: 0x0000BD1C
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000F524 File Offset: 0x0000BD24
		public int ColumnTo
		{
			get
			{
				return this.\u0010;
			}
			set
			{
				this.\u0010 = value;
				this.\u0011\u0007\u0003();
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000F534 File Offset: 0x0000BD34
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000F53C File Offset: 0x0000BD3C
		public XLReferenceType RowFromRef
		{
			get
			{
				return this.\u0002;
			}
			internal set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000F548 File Offset: 0x0000BD48
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000F550 File Offset: 0x0000BD50
		public XLReferenceType ColumnFromRef
		{
			get
			{
				return this.\u0003;
			}
			internal set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000F55C File Offset: 0x0000BD5C
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000F564 File Offset: 0x0000BD64
		public XLReferenceType RowToRef
		{
			get
			{
				return this.\u0004;
			}
			internal set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000F570 File Offset: 0x0000BD70
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000F578 File Offset: 0x0000BD78
		public XLReferenceType ColumnToRef
		{
			get
			{
				return this.\u0005;
			}
			internal set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000F584 File Offset: 0x0000BD84
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000F58C File Offset: 0x0000BD8C
		public C1XLBook Book
		{
			get
			{
				return this.\u0001;
			}
			internal set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000F598 File Offset: 0x0000BD98
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000F5A0 File Offset: 0x0000BDA0
		public XLRangeType RangeType
		{
			get
			{
				return this.\u0011;
			}
			set
			{
				this.\u0011 = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000F5AC File Offset: 0x0000BDAC
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000F5B4 File Offset: 0x0000BDB4
		public int SheetFrom
		{
			get
			{
				return this.\u0006;
			}
			internal set
			{
				this.\u0006 = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000F5C0 File Offset: 0x0000BDC0
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000F5C8 File Offset: 0x0000BDC8
		public int SheetTo
		{
			get
			{
				return this.\u0007;
			}
			set
			{
				this.\u0007 = value;
				this.\u0011\u0007\u0003();
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000F5D8 File Offset: 0x0000BDD8
		public XLSheet[] Sheets
		{
			get
			{
				List<XLSheet> list = new List<XLSheet>();
				if (this.Book != null && this.\u0006 >= 0 && this.\u0007 >= 0)
				{
					for (int i = this.\u0006; i <= this.\u0007; i++)
					{
						list.Add(this.Book.Sheets[i]);
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000F638 File Offset: 0x0000BE38
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000F8C4 File Offset: 0x0000C0C4
		public object Value
		{
			get
			{
				if (this.Book == null)
				{
					return null;
				}
				XLSheet[] sheets = this.Sheets;
				if (sheets.Length == 0)
				{
					return null;
				}
				if (sheets.Length == 1 && this.RowCount == 1 && this.ColumnCount == 1)
				{
					XLCell cell = sheets[0].GetCell(this.\u0008, this.\u000E);
					if (cell == null)
					{
						return null;
					}
					return cell.Value;
				}
				else
				{
					if (sheets.Length == 1 && sheets[0].MergedCells.Contains(this))
					{
						return sheets[0][this.\u0008, this.\u000E].Value;
					}
					StringBuilder stringBuilder = new StringBuilder();
					foreach (XLSheet xlsheet in sheets)
					{
						for (int j = this.\u0008; j <= this.\u000F; j++)
						{
							for (int k = this.\u000E; k <= this.\u0010; k++)
							{
								XLCell cell2 = xlsheet.GetCell(j, k);
								if (cell2 != null)
								{
									if (stringBuilder.Length > 0)
									{
										stringBuilder.Append("\n");
									}
									XLStyle style = cell2.Style;
									object value = cell2.Value;
									if (value != null && !(value is XLShape) && !(value is Image))
									{
										if (value is string)
										{
											stringBuilder.Append(((string)value).Replace(Environment.NewLine, "\n"));
										}
										else if (value is double || value is float)
										{
											if (style != null && style.Format.IndexOf("$") > -1)
											{
												stringBuilder.Append(((double)value).ToString("c", CultureInfo.InvariantCulture));
											}
											else if (style != null && style.Format.IndexOf(CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol) > -1)
											{
												stringBuilder.Append(((double)value).ToString("c", CultureInfo.CurrentCulture));
											}
											else if (style != null && style.Format.IndexOf(CultureInfo.CurrentUICulture.NumberFormat.CurrencySymbol) > -1)
											{
												stringBuilder.Append(((double)value).ToString("c", CultureInfo.CurrentUICulture));
											}
											else
											{
												stringBuilder.Append(((double)value).ToString("f"));
											}
										}
										else
										{
											stringBuilder.Append(value.ToString());
										}
									}
								}
							}
						}
					}
					return stringBuilder.ToString();
				}
			}
			set
			{
				if (this.Book == null)
				{
					return;
				}
				this.Book.\u001B = true;
				XLSheet[] sheets = this.Sheets;
				if (sheets.Length == 0)
				{
					return;
				}
				if (sheets.Length == 1 && sheets[0].MergedCells.Contains(this))
				{
					sheets[0][this.\u0008, this.\u000E].Value = value;
					return;
				}
				foreach (XLSheet xlsheet in sheets)
				{
					for (int j = this.\u0008; j <= this.\u000F; j++)
					{
						for (int k = this.\u000E; k <= this.\u0010; k++)
						{
							xlsheet[j, k].Value = value;
						}
					}
				}
				this.Book.\u001B = false;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000F988 File Offset: 0x0000C188
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000FA60 File Offset: 0x0000C260
		public XLStyle Style
		{
			get
			{
				if (this.Book == null)
				{
					return null;
				}
				XLSheet[] sheets = this.Sheets;
				if (sheets.Length == 0)
				{
					return null;
				}
				if (sheets.Length == 1 && sheets[0].MergedCells.Contains(this))
				{
					return sheets[0][this.\u0008, this.\u000E].Style;
				}
				XLStyle xlstyle = null;
				foreach (XLSheet xlsheet in sheets)
				{
					for (int j = this.\u0008; j <= this.\u000F; j++)
					{
						for (int k = this.\u000E; k <= this.\u0010; k++)
						{
							XLCell cell = xlsheet.GetCell(j, k);
							if (cell != null)
							{
								if (xlstyle == null)
								{
									xlstyle = cell.Style;
								}
								else
								{
									XLStyle style = cell.Style;
									if (style != null)
									{
										xlstyle = style.\u0083\u0090(xlstyle, false);
									}
								}
							}
						}
					}
				}
				return xlstyle;
			}
			set
			{
				if (this.Book == null)
				{
					return;
				}
				this.Book.\u001B = true;
				XLSheet[] sheets = this.Sheets;
				if (sheets.Length == 0)
				{
					return;
				}
				if (sheets.Length == 1 && sheets[0].MergedCells.Contains(this))
				{
					sheets[0][this.\u0008, this.\u000E].Style = value;
					return;
				}
				foreach (XLSheet xlsheet in sheets)
				{
					for (int j = this.\u0008; j <= this.\u000F; j++)
					{
						for (int k = this.\u000E; k <= this.\u0010; k++)
						{
							xlsheet[j, k].Style = value;
						}
					}
				}
				this.Book.\u001B = false;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000FB24 File Offset: 0x0000C324
		public bool Contains(XLSheet sheet, int row, int col)
		{
			if (sheet != null && sheet.Book != null)
			{
				if (sheet.Book != this.Book)
				{
					return false;
				}
				int num = sheet.Book.Sheets.IndexOf(sheet);
				if (this.\u0006 > num || num > this.\u0007)
				{
					return false;
				}
			}
			return this.\u0008 <= row && this.\u000F >= row && this.\u000E <= col && this.\u0010 >= col;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000FB9C File Offset: 0x0000C39C
		public bool Contains(XLCellRange cr)
		{
			if (this.Book != null && cr.Book != null)
			{
				if (cr.Book != this.Book)
				{
					return false;
				}
				if (this.\u0006 <= cr.SheetFrom || this.\u0006 >= cr.SheetTo)
				{
					return false;
				}
			}
			return this.\u0008 <= cr.RowFrom && this.\u000F >= cr.RowTo && this.\u000E <= cr.ColumnFrom && this.\u0010 >= cr.ColumnTo;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000FC24 File Offset: 0x0000C424
		public bool Intersects(XLCellRange cr)
		{
			if (this.Book != null && cr.Book != null)
			{
				if (this.Book != cr.Book)
				{
					return false;
				}
				if (this.\u0006 > cr.SheetTo || this.\u0007 < cr.SheetFrom)
				{
					return false;
				}
			}
			return this.\u0008 <= cr.RowTo && this.\u000F >= cr.RowFrom && this.\u000E <= cr.ColumnTo && this.\u0010 >= cr.ColumnFrom;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000FCAC File Offset: 0x0000C4AC
		internal bool IsZero
		{
			get
			{
				return this.\u0002 == XLReferenceType.Relative && this.\u0003 == XLReferenceType.Relative && this.\u0004 == XLReferenceType.Relative && this.\u0005 == XLReferenceType.Relative && this.\u0006 == -1 && this.\u0007 == -1 && this.\u0008 == 0 && this.\u000F == -1 && this.\u000E == 0 && this.\u0010 == -1;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000FD28 File Offset: 0x0000C528
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000FD30 File Offset: 0x0000C530
		internal short ExtSheetIndex
		{
			get
			{
				return this.\u0012;
			}
			set
			{
				this.\u0012 = value;
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000FD3C File Offset: 0x0000C53C
		internal void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
			if (sheet == null || row < 0 || delta == 0)
			{
				return;
			}
			C1XLBook c1XLBook = (this.\u0001 != null) ? this.\u0001 : sheet.Book;
			int num = (this.\u0001 != null) ? c1XLBook.Sheets.IndexOf(sheet) : this.\u0006;
			if (num == this.\u0006 && num == this.\u0007)
			{
				if (row <= this.\u0008)
				{
					this.\u0008 += delta;
				}
				if (row <= this.\u000F)
				{
					this.\u000F += delta;
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000FDC8 File Offset: 0x0000C5C8
		internal void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
			if (sheet == null || col < 0 || delta == 0)
			{
				return;
			}
			C1XLBook c1XLBook = (this.\u0001 != null) ? this.\u0001 : sheet.Book;
			int num = (this.\u0001 != null) ? c1XLBook.Sheets.IndexOf(sheet) : this.\u0006;
			if (num == this.\u0006 && num == this.\u0007)
			{
				if (col <= this.\u000E)
				{
					this.\u000E += delta;
				}
				if (col <= this.\u0010)
				{
					this.\u0010 += delta;
				}
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000FE54 File Offset: 0x0000C654
		internal void \u001D\u0094\u0004(XLCellRange cr)
		{
			if (this.Book != null && cr.Book != null && this.Book != cr.Book)
			{
				this.\u0006 = Math.Min(this.\u0006, cr.SheetFrom);
				this.\u0007 = Math.Max(this.\u0007, cr.SheetTo);
			}
			this.\u0008 = Math.Min(this.\u0008, cr.RowFrom);
			this.\u000F = Math.Max(this.\u000F, cr.RowTo);
			this.\u000E = Math.Min(this.\u000E, cr.ColumnFrom);
			this.\u0010 = Math.Max(this.\u0010, cr.ColumnTo);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000FF0C File Offset: 0x0000C70C
		internal void \u0011\u0007\u0003()
		{
			int num = this.\u0007;
			int num2 = this.\u000F;
			int num3 = this.\u0010;
			if (num < -1)
			{
				num = 0;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			if (this.\u0006 < -1)
			{
				this.\u0006 = num;
			}
			if (this.\u0008 < 0)
			{
				this.\u0008 = num2;
			}
			if (this.\u000E < 0)
			{
				this.\u000E = num3;
			}
			if (this.\u0006 > num)
			{
				this.\u0007 = this.\u0006;
				this.\u0006 = num;
			}
			if (this.\u0008 > num2 && this.\u0002 == this.\u0004)
			{
				this.\u000F = this.\u0008;
				this.\u0008 = num2;
			}
			if (this.\u000E > num3 && this.\u0003 == this.\u0005)
			{
				this.\u0010 = this.\u000E;
				this.\u000E = num3;
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000FFE0 File Offset: 0x0000C7E0
		internal static string \u0099\u008E(string name)
		{
			if (name.IndexOf(' ') != -1 || name.IndexOf('-') != -1 || name.IndexOf('_') != -1)
			{
				return '\'' + name + '\'';
			}
			return name;
		}

		// Token: 0x04000278 RID: 632
		private C1XLBook \u0001;

		// Token: 0x04000279 RID: 633
		private XLReferenceType \u0002;

		// Token: 0x0400027A RID: 634
		private XLReferenceType \u0003;

		// Token: 0x0400027B RID: 635
		private XLReferenceType \u0004;

		// Token: 0x0400027C RID: 636
		private XLReferenceType \u0005;

		// Token: 0x0400027D RID: 637
		private int \u0006;

		// Token: 0x0400027E RID: 638
		private int \u0007;

		// Token: 0x0400027F RID: 639
		private int \u0008;

		// Token: 0x04000280 RID: 640
		private int \u000E;

		// Token: 0x04000281 RID: 641
		private int \u000F;

		// Token: 0x04000282 RID: 642
		private int \u0010;

		// Token: 0x04000283 RID: 643
		private XLRangeType \u0011;

		// Token: 0x04000284 RID: 644
		private short \u0012 = -1;
	}
}
