using System;
using System.Collections;
using System.Collections.Generic;
using \u0017\u0004\u0002;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x0200004B RID: 75
	public class XLRowCollection : IEnumerable
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x00026FD8 File Offset: 0x000237D8
		internal XLRowCollection(XLSheet sheet)
		{
			this.\u0001 = sheet;
			this.\u0002 = new List<XLRow>();
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00026FF4 File Offset: 0x000237F4
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0002.GetEnumerator();
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00027008 File Offset: 0x00023808
		public C1XLBook Book
		{
			get
			{
				return this.\u0001.Book;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00027018 File Offset: 0x00023818
		public int Count
		{
			get
			{
				return this.\u0002.Count;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00027028 File Offset: 0x00023828
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00027030 File Offset: 0x00023830
		public void Clear()
		{
			this.\u0002.Clear();
			this.\u0003 = 0;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00027044 File Offset: 0x00023844
		public XLRow Add()
		{
			return this.Insert(this.Count);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00027054 File Offset: 0x00023854
		public XLRow Add(XLRow row)
		{
			return this.Insert(this.Count, row);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00027064 File Offset: 0x00023864
		public XLRow Insert(int index)
		{
			return this.Insert(index, new XLRow());
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00027074 File Offset: 0x00023874
		public bool Contains(XLRow row)
		{
			return this.\u0002.Contains(row);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00027084 File Offset: 0x00023884
		public int IndexOf(XLRow row)
		{
			return this.\u0002.IndexOf(row);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00027094 File Offset: 0x00023894
		public XLRow RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				this.\u0002.RemoveAt(index);
			}
			return this.Remove(this[index]);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x000270BC File Offset: 0x000238BC
		public XLRow Insert(int index, XLRow row)
		{
			C1XLBook book = this.Book;
			int num = (book != null) ? book.MaxRows : 65536;
			if (this.Count >= num)
			{
				string text = \u0019\u0004\u0002.\u0086\u0005\u0002("Maximum number of rows exceeded ({0:N0}).");
				text = string.Format(text, num);
				throw new ArgumentException(text);
			}
			if (row.\u0001 != null)
			{
				if (this.\u0002.Contains(row))
				{
					throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Row is already a member of this sheet."));
				}
				if (row.\u0001.Rows.Contains(row))
				{
					throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Row belongs to another sheet."));
				}
			}
			if (book != null && !book.\u001B)
			{
				book.NamedRanges.\u009B\u0001\u0005(this.\u0001, index, 1);
				new List<XLCellRange>();
				foreach (object obj in ((IEnumerable)this.\u0001.MergedCells))
				{
					XLCellRange xlcellRange = (XLCellRange)obj;
					xlcellRange.\u009B\u0001\u0005(this.\u0001, index, 1);
				}
				book.\u001F.\u009B\u0001\u0005(this.\u0001, index, 1);
			}
			row.\u0001 = this.\u0001;
			if (row.\u000E != null)
			{
				while (this.\u0001.\u0004.Count < row.\u000E.Count)
				{
					this.\u0001.\u0004.Add();
				}
			}
			this.\u0002.Insert(index, row);
			return row;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00027240 File Offset: 0x00023A40
		public XLRow Remove(XLRow row)
		{
			C1XLBook book = this.Book;
			int num = this.IndexOf(row);
			if (book != null)
			{
				book.NamedRanges.\u009B\u0001\u0005(this.\u0001, num + 1, -1);
			}
			List<XLCellRange> list = new List<XLCellRange>();
			foreach (object obj in ((IEnumerable)this.\u0001.MergedCells))
			{
				XLCellRange xlcellRange = (XLCellRange)obj;
				if (xlcellRange.SheetCount == 1 && xlcellRange.RowFrom == num && xlcellRange.RowTo == num)
				{
					list.Add(xlcellRange);
				}
				else
				{
					xlcellRange.\u009B\u0001\u0005(this.\u0001, num + 1, -1);
				}
			}
			foreach (XLCellRange cr in list)
			{
				this.\u0001.MergedCells.Remove(cr);
			}
			if (book != null)
			{
				book.\u001F.\u009B\u0001\u0005(this.\u0001, num + 1, -1);
			}
			this.\u0002.Remove(row);
			return row;
		}

		// Token: 0x170000EB RID: 235
		public XLRow this[int index]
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

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00027390 File Offset: 0x00023B90
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00027398 File Offset: 0x00023B98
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

		// Token: 0x060003B8 RID: 952 RVA: 0x000273A8 File Offset: 0x00023BA8
		internal XLRowCollection Clone(XLSheet sheet)
		{
			XLRowCollection xlrowCollection = new XLRowCollection(sheet);
			xlrowCollection.Frozen = this.Frozen;
			for (int i = 0; i < this.Count; i++)
			{
				XLRow item = this[i].Clone(sheet);
				xlrowCollection.\u0002.Add(item);
			}
			return xlrowCollection;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000273F4 File Offset: 0x00023BF4
		internal void Load(\u009F\u008E\u0004 br)
		{
			int index = (int)br.\u0002\u0098\u0004();
			br.\u0002\u0098\u0004();
			br.\u0002\u0098\u0004();
			int num = (int)br.\u0002\u0098\u0004();
			br.\u0001\u0098\u0004();
			int num2 = (int)br.\u0002\u0098\u0004();
			int num3 = (int)br.\u0005\u0098\u0004();
			XLRow xlrow = this.\u0001.Rows[index];
			if ((num & 32768) == 0)
			{
				xlrow.Height = num;
			}
			xlrow.\u0008 = (num2 & 15);
			xlrow.\u0004 = ((num2 & 16) != 0);
			xlrow.\u0003 = ((num2 & 32) != 0);
			if ((num2 & 128) != 0)
			{
				if (num3 > 0 && num3 < this.\u0001.Book.\u0007.Count)
				{
					xlrow.Style = this.\u0001.Book.\u0007[num3];
					return;
				}
				num3 &= 4095;
				if (num3 > 0 && num3 < this.\u0001.Book.\u0007.Count)
				{
					xlrow.Style = this.\u0001.Book.\u0007[num3];
				}
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00027508 File Offset: 0x00023D08
		internal void Save(\u0001\u008F\u0004 bw)
		{
			for (int i = 0; i < this.Count; i++)
			{
				this.\u007F\u009D\u0004(bw, i);
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00027530 File Offset: 0x00023D30
		internal void \u007F\u009D\u0004(\u0001\u008F\u0004 bw, int rowIndex)
		{
			XLRow xlrow = this.\u0001.Rows[rowIndex];
			int count = this.\u0001.Columns.Count;
			if (count == 0 && xlrow.Style == null && xlrow.Height < 0 && xlrow.Visible)
			{
				return;
			}
			int num = (int)(this.\u0001.\u0013 | 32768);
			if (xlrow.\u0002 >= 0)
			{
				num = (xlrow.\u0002 & 32767);
			}
			int num2 = 256;
			if (xlrow.\u0003)
			{
				num2 |= 32;
			}
			if (xlrow.\u0004)
			{
				num2 |= 16;
			}
			if (xlrow.\u0002 >= 0)
			{
				num2 |= 64;
			}
			if (xlrow.\u0006 != null)
			{
				num2 |= 128;
			}
			if (xlrow.\u0008 > 0)
			{
				num2 |= xlrow.\u0008;
			}
			if (num2 != (int)this.\u0001.\u0012 || xlrow.\u0002 > 0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0013);
				bw.Write((ushort)rowIndex);
				bw.Write(0);
				bw.Write((ushort)count);
				bw.Write((ushort)num);
				bw.Write(0U);
				bw.Write((ushort)num2);
				bw.Write((ushort)xlrow.\u0007);
				bw.Close();
			}
		}

		// Token: 0x04000343 RID: 835
		private XLSheet \u0001;

		// Token: 0x04000344 RID: 836
		private List<XLRow> \u0002;

		// Token: 0x04000345 RID: 837
		private int \u0003;
	}
}
