using System;
using System.Collections;
using System.Collections.Generic;

namespace C1.C1Excel
{
	// Token: 0x02000050 RID: 80
	public class XLSheetCollection : IEnumerable
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x00028038 File Offset: 0x00024838
		internal XLSheetCollection(C1XLBook book)
		{
			this.\u0001 = book;
			this.\u0002 = new List<XLSheet>();
			this.\u0004 = 0;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0002805C File Offset: 0x0002485C
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0002.GetEnumerator();
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00028070 File Offset: 0x00024870
		public C1XLBook Book
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00028078 File Offset: 0x00024878
		public int Count
		{
			get
			{
				return this.\u0002.Count;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00028088 File Offset: 0x00024888
		public XLSheet Add()
		{
			return this.Insert(this.Count);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00028098 File Offset: 0x00024898
		public XLSheet Add(XLSheet sheet)
		{
			return this.Insert(this.Count, sheet);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000280A8 File Offset: 0x000248A8
		public XLSheet Insert(int index)
		{
			return this.Insert(index, new XLSheet(this.Book));
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000280BC File Offset: 0x000248BC
		public bool Contains(XLSheet sheet)
		{
			return this.\u0002.Contains(sheet);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000280CC File Offset: 0x000248CC
		public bool Contains(string sheetName)
		{
			return this.IndexOf(sheetName) > -1;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000280D8 File Offset: 0x000248D8
		public int IndexOf(XLSheet sheet)
		{
			return this.\u0002.IndexOf(sheet);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x000280E8 File Offset: 0x000248E8
		public void Remove(XLSheet sheet)
		{
			this.\u0082\u009D\u0004(sheet);
			this.\u0002.Remove(sheet);
			this.\u0083\u009D\u0004();
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00028104 File Offset: 0x00024904
		public void RemoveAt(int index)
		{
			this.\u0082\u009D\u0004(this.\u0002[index]);
			this.\u0002.RemoveAt(index);
			this.\u0083\u009D\u0004();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0002812C File Offset: 0x0002492C
		public void Clear()
		{
			foreach (XLSheet sheet in this.\u0002)
			{
				this.\u0082\u009D\u0004(sheet);
			}
			this.\u0002.Clear();
			this.\u0083\u009D\u0004();
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00028190 File Offset: 0x00024990
		public XLSheet Add(string name)
		{
			return this.Add(new XLSheet(this.\u0001)
			{
				Name = name
			});
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000281B8 File Offset: 0x000249B8
		public void Remove(string name)
		{
			int num = this.IndexOf(name);
			if (num < 0)
			{
				string format = C1XLBook.\u0086\u0005\u0002("Sheet '{0}' not found.");
				throw new IndexOutOfRangeException(string.Format(format, name));
			}
			this.RemoveAt(num);
			this.\u0083\u009D\u0004();
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000281F8 File Offset: 0x000249F8
		public XLSheet Insert(int index, XLSheet sheet)
		{
			if (sheet.Book != this.Book && sheet.Book != null && sheet.Book.Sheets.Contains(sheet))
			{
				string text = "Sheet belongs to another book.";
				throw new ArgumentException(C1XLBook.\u0086\u0005\u0002(text));
			}
			if (this.Contains(sheet))
			{
				string text2 = "Sheet is already a member of this book.";
				throw new ArgumentException(C1XLBook.\u0086\u0005\u0002(text2));
			}
			if (this.Contains(sheet.Name))
			{
				string text3 = "Sheet names must be unique.";
				throw new ArgumentException(C1XLBook.\u0086\u0005\u0002(text3));
			}
			sheet.\u0002 = this.Book;
			this.\u0002.Insert(index, sheet);
			this.\u0083\u009D\u0004();
			return sheet;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0002829C File Offset: 0x00024A9C
		public int IndexOf(string name)
		{
			foreach (XLSheet xlsheet in this.\u0002)
			{
				if (string.Compare(xlsheet.Name, name, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					return this.\u0002.IndexOf(xlsheet);
				}
			}
			return -1;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0002830C File Offset: 0x00024B0C
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x00028314 File Offset: 0x00024B14
		public int FirstIndex
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = value;
				this.\u0083\u009D\u0004();
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00028324 File Offset: 0x00024B24
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0002832C File Offset: 0x00024B2C
		public int SelectedIndex
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
				this.\u0083\u009D\u0004();
			}
		}

		// Token: 0x17000108 RID: 264
		public XLSheet this[int index]
		{
			get
			{
				return this.\u0002[index];
			}
		}

		// Token: 0x17000109 RID: 265
		public XLSheet this[string name]
		{
			get
			{
				int num = this.IndexOf(name);
				if (num < 0)
				{
					string format = C1XLBook.\u0086\u0005\u0002("Sheet '{0}' not found.");
					throw new IndexOutOfRangeException(string.Format(format, name));
				}
				return this.\u0002[num];
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0002838C File Offset: 0x00024B8C
		internal XLSheetCollection Clone(C1XLBook book)
		{
			XLSheetCollection xlsheetCollection = new XLSheetCollection(book);
			xlsheetCollection.SelectedIndex = this.SelectedIndex;
			for (int i = 0; i < this.Count; i++)
			{
				XLSheet item = this[i].Clone(book);
				xlsheetCollection.\u0002.Add(item);
			}
			return xlsheetCollection;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000283D8 File Offset: 0x00024BD8
		private void \u0082\u009D\u0004(XLSheet sheet)
		{
			if (sheet == null || sheet.Book == null)
			{
				return;
			}
			sheet.Book.Sheets.IndexOf(sheet);
			int i = 0;
			while (i < sheet.Book.NamedRanges.Count)
			{
				XLNamedRange xlnamedRange = sheet.Book.NamedRanges[i];
				if (xlnamedRange.\u0015\u0003\u0005(sheet))
				{
					sheet.Book.NamedRanges.Remove(xlnamedRange);
				}
				else
				{
					i++;
				}
			}
			sheet.Book.\u001F.\u009A\u0001\u0005(sheet, -1);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00028460 File Offset: 0x00024C60
		private void \u0083\u009D\u0004()
		{
			if (this.\u0003 < 0)
			{
				this.\u0003 = 0;
			}
			else if (this.\u0003 > this.Count - 1)
			{
				this.\u0003 = this.Count - 1;
			}
			if (this.\u0004 < this.\u0003 || this.\u0004 > this.Count - 1)
			{
				this.\u0004 = 0;
			}
		}

		// Token: 0x04000366 RID: 870
		private C1XLBook \u0001;

		// Token: 0x04000367 RID: 871
		private List<XLSheet> \u0002;

		// Token: 0x04000368 RID: 872
		private int \u0003;

		// Token: 0x04000369 RID: 873
		private int \u0004;
	}
}
