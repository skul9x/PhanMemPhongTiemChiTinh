using System;
using System.Collections.Generic;
using \u0090\u009F\u0004;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000036 RID: 54
	public class XLNamedRange : ICloneable
	{
		// Token: 0x06000252 RID: 594 RVA: 0x00011310 File Offset: 0x0000DB10
		internal XLNamedRange(C1XLBook book, string name, XLCellRange[] crs)
		{
			this.\u0001 = book;
			this.Name = name;
			this.\u0002 = new List<XLCellRange>();
			foreach (XLCellRange xlcellRange in crs)
			{
				if (!xlcellRange.IsZero)
				{
					xlcellRange.RowFromRef = XLReferenceType.Absolute;
					xlcellRange.RowToRef = XLReferenceType.Absolute;
					xlcellRange.ColumnFromRef = XLReferenceType.Absolute;
					xlcellRange.ColumnToRef = XLReferenceType.Absolute;
				}
				xlcellRange.Book = book;
				this.\u0002.Add(xlcellRange);
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00011388 File Offset: 0x0000DB88
		internal XLNamedRange(C1XLBook book, \u009F\u008E\u0004 br)
		{
			this.\u0001 = book;
			this.\u0002 = new List<XLCellRange>();
			this.\u0003 = (\u008C\u009F\u0004)br.\u009F\u0097\u0004();
			this.\u0010 = br.ReadByte();
			int len = (int)br.ReadByte();
			int num = (int)br.\u009F\u0097\u0004();
			br.\u009F\u0097\u0004();
			this.\u000F = (int)br.\u009F\u0097\u0004();
			int num2 = (int)br.ReadByte();
			int num3 = (int)br.ReadByte();
			int num4 = (int)br.ReadByte();
			int num5 = (int)br.ReadByte();
			byte b = br.ReadByte();
			Stack<\u008F\u009F\u0004> stack = null;
			bool unicode = b > 0;
			if ((short)(this.\u0003 & \u008C\u009F\u0004.\u0007) != 0)
			{
				this.\u0011 = br.ReadByte();
				this.\u0004 = null;
				switch (this.\u0011)
				{
				case 6:
				case 7:
					stack = \u009D\u008E\u0004.\u0013\u0006\u0004(br.\u001D\u001E\u0004(num), book, num);
					goto IL_1A9;
				}
				byte[] sourceArray = br.\u001D\u001E\u0004((int)(br.Size - 16));
				this.\u0012 = new byte[num];
				Array.Copy(sourceArray, 0, this.\u0012, 0, num);
			}
			else
			{
				this.\u0004 = br.\u0006\u0098\u0004(unicode, len);
				try
				{
					stack = \u009D\u008E\u0004.\u0013\u0006\u0004(br.\u001D\u001E\u0004(num), book, num);
				}
				catch (Exception)
				{
					stack = null;
				}
				if (num2 > 0)
				{
					this.\u0005 = br.\u0006\u0098\u0004(unicode, num2);
				}
				if (num3 > 0)
				{
					this.\u0006 = br.\u0006\u0098\u0004(unicode, num3);
				}
				if (num4 > 0)
				{
					this.\u0007 = br.\u0006\u0098\u0004(unicode, num4);
				}
				if (num5 > 0)
				{
					this.\u0008 = br.\u0006\u0098\u0004(unicode, num5);
				}
			}
			IL_1A9:
			if (stack != null)
			{
				if (stack.Count > 0)
				{
					this.\u0002.AddRange(XLNamedRange.\u0017\u0003\u0005(stack));
					return;
				}
				this.\u0002.Add(new XLCellRange());
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00011580 File Offset: 0x0000DD80
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00011588 File Offset: 0x0000DD88
		public XLNamedRange Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00011594 File Offset: 0x0000DD94
		internal XLNamedRange Clone(C1XLBook book)
		{
			XLNamedRange xlnamedRange = (XLNamedRange)base.MemberwiseClone();
			xlnamedRange.\u0002 = new List<XLCellRange>();
			foreach (XLCellRange xlcellRange in this.\u0002)
			{
				xlnamedRange.\u0002.Add(xlcellRange.Clone(book));
			}
			xlnamedRange.\u0001 = book;
			return xlnamedRange;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00011614 File Offset: 0x0000DE14
		public bool IsEmpty
		{
			get
			{
				return this.Name == string.Empty || this.\u008F\u0091\u0017();
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00011630 File Offset: 0x0000DE30
		public bool IsNameOnly
		{
			get
			{
				return this.Name != string.Empty && this.\u0090\u0091\u0017();
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0001164C File Offset: 0x0000DE4C
		public bool IsBuiltInName
		{
			get
			{
				return (short)(this.\u0003 & \u008C\u009F\u0004.\u0007) != 0;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00011660 File Offset: 0x0000DE60
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00011668 File Offset: 0x0000DE68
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00011674 File Offset: 0x0000DE74
		public XLCellRange CellRange
		{
			get
			{
				if (this.\u0002.Count > 0)
				{
					return this.CellRanges[0];
				}
				return null;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00011690 File Offset: 0x0000DE90
		public XLCellRange[] CellRanges
		{
			get
			{
				foreach (XLCellRange xlcellRange in this.\u0002)
				{
					xlcellRange.Book = this.\u0001;
				}
				return this.\u0002.ToArray();
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600025E RID: 606 RVA: 0x000116F4 File Offset: 0x0000DEF4
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0001171C File Offset: 0x0000DF1C
		public string Name
		{
			get
			{
				if (this.IsBuiltInName)
				{
					return this.\u0016\u0003\u0005();
				}
				if (this.\u0004 == null)
				{
					return string.Empty;
				}
				return this.\u0004;
			}
			set
			{
				if (this.\u0004 != value && value != null)
				{
					this.\u0004 = null;
					int num = XLNamedRange.\u0018\u0003\u0005(value);
					if (num > 0)
					{
						this.\u0003 |= \u008C\u009F\u0004.\u0007;
						this.\u0011 = (byte)num;
						return;
					}
				}
				this.\u0004 = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0001176C File Offset: 0x0000DF6C
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00011784 File Offset: 0x0000DF84
		internal string MenuText
		{
			get
			{
				if (this.\u0005 == null)
				{
					return string.Empty;
				}
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00011790 File Offset: 0x0000DF90
		// (set) Token: 0x06000263 RID: 611 RVA: 0x000117A8 File Offset: 0x0000DFA8
		internal string Description
		{
			get
			{
				if (this.\u0006 == null)
				{
					return string.Empty;
				}
				return this.\u0006;
			}
			set
			{
				this.\u0006 = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000264 RID: 612 RVA: 0x000117B4 File Offset: 0x0000DFB4
		// (set) Token: 0x06000265 RID: 613 RVA: 0x000117CC File Offset: 0x0000DFCC
		internal string HelpTopic
		{
			get
			{
				if (this.\u0007 == null)
				{
					return string.Empty;
				}
				return this.\u0007;
			}
			set
			{
				this.\u0007 = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000266 RID: 614 RVA: 0x000117D8 File Offset: 0x0000DFD8
		// (set) Token: 0x06000267 RID: 615 RVA: 0x000117F0 File Offset: 0x0000DFF0
		internal string StatusText
		{
			get
			{
				if (this.\u0008 == null)
				{
					return string.Empty;
				}
				return this.\u0008;
			}
			set
			{
				this.\u0008 = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000268 RID: 616 RVA: 0x000117FC File Offset: 0x0000DFFC
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00011814 File Offset: 0x0000E014
		public string Comment
		{
			get
			{
				if (this.\u000E == null)
				{
					return string.Empty;
				}
				return this.\u000E;
			}
			set
			{
				this.\u000E = value;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00011820 File Offset: 0x0000E020
		public bool Contains(XLSheet sheet, int row, int col)
		{
			foreach (XLCellRange xlcellRange in this.\u0002)
			{
				if (xlcellRange.Contains(sheet, row, col))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00011880 File Offset: 0x0000E080
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00011888 File Offset: 0x0000E088
		internal \u008C\u009F\u0004 Options
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00011894 File Offset: 0x0000E094
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00011910 File Offset: 0x0000E110
		internal int TabSheet
		{
			get
			{
				if (this.\u000F > 0 && this.\u0002.Count > 0)
				{
					int result = 0;
					foreach (XLCellRange xlcellRange in this.\u0002)
					{
						result = Math.Max(0, xlcellRange.SheetFrom + 1);
					}
					return result;
				}
				return this.\u000F;
			}
			set
			{
				this.\u000F = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0001191C File Offset: 0x0000E11C
		internal bool Corrected
		{
			get
			{
				if (this.Name == string.Empty)
				{
					return false;
				}
				if (this.\u0002.Count > 0 && (short)(this.Options & \u008C\u009F\u0004.\u0004) != 0)
				{
					return true;
				}
				if (this.IsNameOnly)
				{
					return true;
				}
				if (this.\u008F\u0091\u0017())
				{
					return false;
				}
				foreach (XLCellRange xlcellRange in this.\u0002)
				{
					if (xlcellRange.SheetFrom < 0 || xlcellRange.SheetFrom >= this.\u0001.Sheets.Count)
					{
						return false;
					}
					if (xlcellRange.SheetTo < 0 || xlcellRange.SheetTo >= this.\u0001.Sheets.Count)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000119F8 File Offset: 0x0000E1F8
		internal bool \u008F\u0091\u0017()
		{
			foreach (XLCellRange xlcellRange in this.\u0002)
			{
				if (!xlcellRange.IsEmpty)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00011A54 File Offset: 0x0000E254
		internal bool \u0090\u0091\u0017()
		{
			if (this.\u0002.Count == 0)
			{
				return false;
			}
			foreach (XLCellRange xlcellRange in this.\u0002)
			{
				if (!xlcellRange.IsZero)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00011AC0 File Offset: 0x0000E2C0
		internal bool \u0015\u0003\u0005(XLSheet sheet)
		{
			if (sheet == null || sheet.Book != this.\u0001)
			{
				return false;
			}
			int num = this.\u0001.Sheets.IndexOf(sheet);
			foreach (XLCellRange xlcellRange in this.\u0002)
			{
				if (num > xlcellRange.SheetTo)
				{
					return false;
				}
				if (num < xlcellRange.SheetFrom)
				{
					xlcellRange.SheetFrom--;
					xlcellRange.SheetTo--;
					return false;
				}
				if (xlcellRange.SheetCount == 1)
				{
					return true;
				}
				xlcellRange.SheetTo--;
			}
			return false;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00011B88 File Offset: 0x0000E388
		internal void Save(\u0001\u008F\u0004 bw)
		{
			Stack<\u008F\u009F\u0004> stack = null;
			int num;
			if (this.\u0002.Count == 0)
			{
				num = this.\u0012.Length;
			}
			else if (this.IsNameOnly)
			{
				num = 0;
			}
			else
			{
				stack = new Stack<\u008F\u009F\u0004>();
				foreach (XLCellRange xlcellRange in this.\u0002)
				{
					\u008F\u009F\u0004 u008F_u009F_u;
					if (xlcellRange.SheetCount > 1 || xlcellRange.RowCount > 1 || xlcellRange.ColumnCount > 1)
					{
						u008F_u009F_u = new \u008A\u0001\u0005(this.\u0001);
						((\u008A\u0001\u0005)u008F_u009F_u).SheetIndexLast = ((xlcellRange.SheetCount > 1) ? xlcellRange.SheetTo : xlcellRange.SheetFrom);
						((\u008A\u0001\u0005)u008F_u009F_u).RowLast = xlcellRange.RowTo;
						((\u008A\u0001\u0005)u008F_u009F_u).RowLastRef = XLReferenceType.Absolute;
						((\u008A\u0001\u0005)u008F_u009F_u).ColumnLast = xlcellRange.ColumnTo;
						((\u008A\u0001\u0005)u008F_u009F_u).ColumnLastRef = XLReferenceType.Absolute;
					}
					else
					{
						u008F_u009F_u = new \u0089\u0001\u0005(this.\u0001);
					}
					((\u0089\u0001\u0005)u008F_u009F_u).SheetIndex = xlcellRange.SheetFrom;
					((\u0089\u0001\u0005)u008F_u009F_u).Row = xlcellRange.RowFrom;
					((\u0089\u0001\u0005)u008F_u009F_u).RowRef = XLReferenceType.Absolute;
					((\u0089\u0001\u0005)u008F_u009F_u).Column = xlcellRange.ColumnFrom;
					((\u0089\u0001\u0005)u008F_u009F_u).ColumnRef = XLReferenceType.Absolute;
					((\u0089\u0001\u0005)u008F_u009F_u).ExtSheetIndex = xlcellRange.ExtSheetIndex;
					if (xlcellRange.RangeType == XLRangeType.Indirect)
					{
						stack.Push(new \u0013\u0001\u0005(this.\u0001, \u008F\u0001\u0005.\u0001, 0));
						stack.Push(u008F_u009F_u);
						stack.Push(new \u0019\u0001\u0005(this.\u0001, "INDIRECT", 1));
						break;
					}
					if (xlcellRange.RangeType == XLRangeType.Offset)
					{
						stack.Push(u008F_u009F_u);
						break;
					}
					stack.Push(u008F_u009F_u);
					if (stack.Count > 1)
					{
						stack.Push(new \u0001\u0001\u0005(this.\u0001));
						\u009D\u008E\u0004.\u0089\u0002\u0005(this.\u0001, stack, 0, \u008E\u0001\u0005.\u0002);
					}
					if (xlcellRange.Value is DateTime)
					{
						stack.Peek().ParamClass = \u008E\u0001\u0005.\u0002;
					}
				}
				num = \u009D\u008E\u0004.\u001F\u0008\u0003(stack);
			}
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u000E\u0002);
			bw.Write((short)this.\u0003);
			bw.Write(this.\u0010);
			bw.Write((byte)((this.\u0004 != null) ? this.\u0004.Length : 1));
			bool flag = false;
			if (!string.IsNullOrEmpty(this.\u0004))
			{
				flag = \u0001\u008F\u0004.\u0010\u0098\u0004(this.\u0004);
			}
			bw.Write((short)num);
			bw.Write(0);
			bw.Write((ushort)this.TabSheet);
			bw.Write((byte)this.MenuText.Length);
			bw.Write((byte)this.Description.Length);
			bw.Write((byte)this.HelpTopic.Length);
			bw.Write((byte)this.StatusText.Length);
			bw.Write(flag ? 1 : 0);
			if (this.IsBuiltInName)
			{
				bw.Write(this.\u0011);
				switch (this.\u0011)
				{
				case 6:
				case 7:
				{
					byte[] array = \u009D\u008E\u0004.\u0005\u001F(stack);
					bw.Write(array, 2, array.Length - 2);
					goto IL_3E7;
				}
				}
				bw.Write(this.\u0012);
			}
			else
			{
				bw.\u0011\u0098\u0004(this.\u0004, flag);
				if (num > 0)
				{
					byte[] array2 = \u009D\u008E\u0004.\u0005\u001F(stack);
					bw.Write(array2, 2, array2.Length - 2);
				}
				if (this.MenuText.Length > 0)
				{
					bw.\u0011\u0098\u0004(this.\u0005, flag);
				}
				if (this.Description.Length > 0)
				{
					bw.\u0011\u0098\u0004(this.\u0006, flag);
				}
				if (this.HelpTopic.Length > 0)
				{
					bw.\u0011\u0098\u0004(this.\u0007, flag);
				}
				if (this.StatusText.Length > 0)
				{
					bw.\u0011\u0098\u0004(this.\u0008, flag);
				}
			}
			IL_3E7:
			bw.Close();
			if (!string.IsNullOrEmpty(this.\u000E))
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u000F\u0002);
				bw.Write(2196);
				bw.Write(0);
				bw.Write(0);
				bw.Write(0);
				bw.Write((ushort)this.Name.Length);
				bw.Write((ushort)this.\u000E.Length);
				bw.Write(flag ? 1 : 0);
				bw.\u0011\u0098\u0004(this.\u0004, flag);
				flag = \u0001\u008F\u0004.\u0010\u0098\u0004(this.\u000E);
				bw.Write(flag ? 1 : 0);
				bw.\u0011\u0098\u0004(this.\u000E, flag);
				bw.Close();
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00012048 File Offset: 0x0000E848
		internal string \u0016\u0003\u0005()
		{
			string str = string.Empty;
			foreach (XLCellRange xlcellRange in this.\u0002)
			{
				if (xlcellRange != null && xlcellRange.SheetCount == 1)
				{
					str = xlcellRange.SheetFrom.ToString();
					break;
				}
			}
			string str2 = XLNamedRange.\u0016\u0003\u0005((int)this.\u0011);
			return str2 + str;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000120CC File Offset: 0x0000E8CC
		internal static XLCellRange[] \u0017\u0003\u0005(Stack<\u008F\u009F\u0004> definition)
		{
			List<XLCellRange> list = new List<XLCellRange>();
			XLRangeType rangeType = XLRangeType.Default;
			foreach (\u008F\u009F\u0004 u008F_u009F_u in definition.ToArray())
			{
				if (u008F_u009F_u is \u0019\u0001\u0005 && ((\u0019\u0001\u0005)u008F_u009F_u).Name.Equals("INDIRECT"))
				{
					rangeType = XLRangeType.Indirect;
				}
				else
				{
					if (u008F_u009F_u is \u0019\u0001\u0005 && ((\u0019\u0001\u0005)u008F_u009F_u).Name.Equals("OFFSET"))
					{
						return null;
					}
					if (u008F_u009F_u is \u008A\u0001\u0005)
					{
						int sheetFrom = ((\u008A\u0001\u0005)u008F_u009F_u).SheetIndex;
						int sheetTo = ((\u008A\u0001\u0005)u008F_u009F_u).SheetIndexLast;
						int row = ((\u008A\u0001\u0005)u008F_u009F_u).Row;
						int column = ((\u008A\u0001\u0005)u008F_u009F_u).Column;
						int rowTo = ((\u008A\u0001\u0005)u008F_u009F_u).RowLast;
						int colTo = ((\u008A\u0001\u0005)u008F_u009F_u).ColumnLast;
						list.Insert(0, new XLCellRange(sheetFrom, sheetTo, row, rowTo, column, colTo, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute)
						{
							RangeType = rangeType,
							Book = u008F_u009F_u.Book
						});
					}
					else if (u008F_u009F_u is \u0089\u0001\u0005)
					{
						int num = ((\u0089\u0001\u0005)u008F_u009F_u).SheetIndex;
						int row2 = ((\u0089\u0001\u0005)u008F_u009F_u).Row;
						int column2 = ((\u0089\u0001\u0005)u008F_u009F_u).Column;
						list.Insert(0, new XLCellRange(num, num, row2, row2, column2, column2, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute, XLReferenceType.Absolute)
						{
							RangeType = rangeType,
							Book = u008F_u009F_u.Book
						});
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00012254 File Offset: 0x0000EA54
		internal static string \u0016\u0003\u0005(int builtInName)
		{
			switch (builtInName)
			{
			case 1:
				return "Consolidate_Area";
			case 2:
				return "Auto_Open";
			case 3:
				return "Auto_Close";
			case 4:
				return "Database";
			case 5:
				return "Criteria";
			case 6:
				return "Print_Area";
			case 7:
				return "Print_Titles";
			case 8:
				return "Recorder";
			case 9:
				return "Data_Form";
			case 10:
				return "Auto_Activate";
			case 11:
				return "Auto_Deactivate";
			case 12:
				return "Sheet_Title";
			case 13:
				return "_FilterDatabase";
			default:
				return "Unknown";
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000122F4 File Offset: 0x0000EAF4
		internal static int \u0018\u0003\u0005(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				string[] array = name.Split(new char[]
				{
					'.'
				});
				string text = (array.Length > 1) ? array[1] : array[0];
				if (!string.IsNullOrEmpty(text))
				{
					int i = 1;
					while (i <= 13)
					{
						if (text.StartsWith(XLNamedRange.\u0016\u0003\u0005(i)))
						{
							if (i == 6 || i == 7)
							{
								return i;
							}
							return 0;
						}
						else
						{
							i++;
						}
					}
				}
			}
			return -1;
		}

		// Token: 0x040002AD RID: 685
		internal C1XLBook \u0001;

		// Token: 0x040002AE RID: 686
		private List<XLCellRange> \u0002;

		// Token: 0x040002AF RID: 687
		private \u008C\u009F\u0004 \u0003;

		// Token: 0x040002B0 RID: 688
		private string \u0004;

		// Token: 0x040002B1 RID: 689
		private string \u0005;

		// Token: 0x040002B2 RID: 690
		private string \u0006;

		// Token: 0x040002B3 RID: 691
		private string \u0007;

		// Token: 0x040002B4 RID: 692
		private string \u0008;

		// Token: 0x040002B5 RID: 693
		private string \u000E;

		// Token: 0x040002B6 RID: 694
		private int \u000F;

		// Token: 0x040002B7 RID: 695
		private byte \u0010;

		// Token: 0x040002B8 RID: 696
		internal byte \u0011;

		// Token: 0x040002B9 RID: 697
		internal byte[] \u0012;
	}
}
