using System;
using System.Collections;
using System.Collections.Generic;
using \u0017\u0004\u0002;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x0200004C RID: 76
	public class XLColumnCollection : IEnumerable
	{
		// Token: 0x060003BC RID: 956 RVA: 0x00027658 File Offset: 0x00023E58
		internal XLColumnCollection(XLSheet sheet)
		{
			this.\u0001 = sheet;
			this.\u0002 = new List<XLColumn>();
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00027674 File Offset: 0x00023E74
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0002.GetEnumerator();
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00027688 File Offset: 0x00023E88
		public int Count
		{
			get
			{
				return this.\u0002.Count;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00027698 File Offset: 0x00023E98
		public C1XLBook Book
		{
			get
			{
				return this.\u0001.Book;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x000276A8 File Offset: 0x00023EA8
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000276B0 File Offset: 0x00023EB0
		public void Clear()
		{
			foreach (object obj in ((IEnumerable)this.\u0001.Rows))
			{
				XLRow xlrow = (XLRow)obj;
				xlrow.\u000E = null;
			}
			this.\u0002.Clear();
			this.\u0003 = 0;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00027720 File Offset: 0x00023F20
		public XLColumn Add()
		{
			return this.Insert(this.Count);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00027730 File Offset: 0x00023F30
		public XLColumn Add(XLColumn col)
		{
			return this.Insert(this.Count, col);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00027740 File Offset: 0x00023F40
		public XLColumn Insert(int index)
		{
			return this.Insert(index, new XLColumn());
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00027750 File Offset: 0x00023F50
		public bool Contains(XLColumn col)
		{
			return this.\u0002.Contains(col);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00027760 File Offset: 0x00023F60
		public int IndexOf(XLColumn col)
		{
			return this.\u0002.IndexOf(col);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00027770 File Offset: 0x00023F70
		public XLColumn RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				this.\u0002.RemoveAt(index);
			}
			return this.Remove(this[index]);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00027798 File Offset: 0x00023F98
		public XLColumn Insert(int index, XLColumn col)
		{
			C1XLBook book = this.Book;
			int num = (book != null) ? book.MaxColumns : 256;
			if (this.Count >= num)
			{
				string text = \u0019\u0004\u0002.\u0086\u0005\u0002("Maximum number of columns exceeded ({0:N0}).");
				text = string.Format(text, num);
				throw new ArgumentException(text);
			}
			if (this.\u0002.Contains(col))
			{
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Column is already a member of this sheet."));
			}
			if (col.\u0001 != null && col.\u0001.Columns.Contains(col))
			{
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Column belongs to another sheet."));
			}
			if (book != null && !book.\u001B)
			{
				book.NamedRanges.\u009C\u0001\u0005(this.\u0001, index, 1);
				new List<XLCellRange>();
				foreach (object obj in ((IEnumerable)this.\u0001.MergedCells))
				{
					XLCellRange xlcellRange = (XLCellRange)obj;
					xlcellRange.\u009C\u0001\u0005(this.\u0001, index, 1);
				}
				book.\u001F.\u009C\u0001\u0005(this.\u0001, index, 1);
			}
			foreach (object obj2 in ((IEnumerable)this.\u0001.Rows))
			{
				XLRow xlrow = (XLRow)obj2;
				List<XLCell> u000E = xlrow.\u000E;
				if (u000E != null && index < u000E.Count)
				{
					u000E.Insert(index, null);
				}
			}
			col.\u0001 = this.\u0001;
			this.\u0002.Insert(index, col);
			return col;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00027950 File Offset: 0x00024150
		public XLColumn Remove(XLColumn col)
		{
			C1XLBook book = this.Book;
			int num = this.IndexOf(col);
			if (book != null)
			{
				book.NamedRanges.\u009C\u0001\u0005(this.\u0001, num + 1, -1);
			}
			List<XLCellRange> list = new List<XLCellRange>();
			foreach (object obj in ((IEnumerable)this.\u0001.MergedCells))
			{
				XLCellRange xlcellRange = (XLCellRange)obj;
				if (xlcellRange.SheetCount == 1 && xlcellRange.ColumnFrom == num && xlcellRange.ColumnTo == num)
				{
					list.Add(xlcellRange);
				}
				else
				{
					xlcellRange.\u009C\u0001\u0005(this.\u0001, num + 1, -1);
				}
			}
			foreach (XLCellRange cr in list)
			{
				this.\u0001.MergedCells.Remove(cr);
			}
			if (book != null)
			{
				book.\u001F.\u009C\u0001\u0005(this.\u0001, num + 1, -1);
			}
			foreach (object obj2 in ((IEnumerable)this.\u0001.Rows))
			{
				XLRow xlrow = (XLRow)obj2;
				List<XLCell> u000E = xlrow.\u000E;
				if (u000E != null && num < u000E.Count)
				{
					u000E.RemoveAt(num);
				}
			}
			this.\u0002.Remove(col);
			return col;
		}

		// Token: 0x170000F0 RID: 240
		public XLColumn this[int index]
		{
			get
			{
				while (this.Count <= index)
				{
					this.Add();
				}
				return this.\u0002[index];
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00027B0C File Offset: 0x0002430C
		// (set) Token: 0x060003CC RID: 972 RVA: 0x00027B14 File Offset: 0x00024314
		public int Frozen
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = Math.Max(0, value);
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00027B24 File Offset: 0x00024324
		internal XLColumnCollection Clone(XLSheet sheet)
		{
			XLColumnCollection xlcolumnCollection = new XLColumnCollection(sheet);
			xlcolumnCollection.Frozen = this.Frozen;
			for (int i = 0; i < this.Count; i++)
			{
				XLColumn xlcolumn = this[i].Clone();
				xlcolumn.\u0001 = sheet;
				xlcolumnCollection.\u0002.Add(xlcolumn);
			}
			return xlcolumnCollection;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00027B78 File Offset: 0x00024378
		internal void Load(\u009F\u008E\u0004 br)
		{
			int num = (int)br.\u0002\u0098\u0004();
			int num2 = (int)br.\u0002\u0098\u0004();
			int u = (int)br.\u0002\u0098\u0004();
			int num3 = (int)br.\u0005\u0098\u0004();
			int num4 = (int)br.\u0002\u0098\u0004();
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num2 == 255 && num < 100 && num4 == 0 && num3 == 15)
			{
				return;
			}
			XLStyle style = this.\u0001.Book.\u0007[num3];
			for (int i = num; i <= num2; i++)
			{
				XLColumn xlcolumn = this.\u0001.Columns[i];
				xlcolumn.\u0002 = u;
				xlcolumn.\u0003 = ((num4 & 1) != 0);
				xlcolumn.\u0004 = ((num4 & 4096) != 0);
				xlcolumn.\u0008 = (num4 & 3840) >> 8;
				xlcolumn.Style = style;
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00027C54 File Offset: 0x00024454
		internal void Save(\u0001\u008F\u0004 bw)
		{
			for (int i = 0; i < this.Count; i++)
			{
				XLColumn xlcolumn = this[i];
				if (xlcolumn.Width >= 0 || !xlcolumn.Visible || xlcolumn.Style != null)
				{
					int num = (xlcolumn.\u0002 < 0) ? ((int)this.\u0001.\u0014) : xlcolumn.\u0002;
					if (num > 65535)
					{
						num = 65535;
					}
					int num2 = 0;
					if (xlcolumn.\u0003)
					{
						num2 |= 1;
					}
					if (xlcolumn.\u0002 >= 0)
					{
						num2 |= 2;
					}
					if (xlcolumn.\u0004)
					{
						num2 |= 4096;
					}
					if (xlcolumn.\u0008 > 0)
					{
						num2 |= xlcolumn.\u0008 << 8;
					}
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0014);
					bw.Write((ushort)i);
					bw.Write((ushort)i);
					bw.Write((ushort)num);
					bw.Write((ushort)xlcolumn.\u0007);
					bw.Write((ushort)num2);
					bw.Write(0);
					bw.Close();
				}
			}
		}

		// Token: 0x04000346 RID: 838
		private XLSheet \u0001;

		// Token: 0x04000347 RID: 839
		private List<XLColumn> \u0002;

		// Token: 0x04000348 RID: 840
		private int \u0003;
	}
}
