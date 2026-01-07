using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using \u0017\u0004\u0002;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000051 RID: 81
	public class XLSheet : ICloneable
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x000284C4 File Offset: 0x00024CC4
		internal XLSheet(C1XLBook book)
		{
			if (book == null)
			{
				string key = "Invalid parameter in XLSheet ctor ('book' must be non-null).";
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002(key));
			}
			this.\u0002 = book;
			this.\u0011 = XLSheet.\u0096\u009D\u0004(book);
			this.\u0016\u001E();
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00028510 File Offset: 0x00024D10
		internal XLSheet(C1XLBook book, \u009F\u008E\u0004 br)
		{
			if (book == null)
			{
				string message = \u0019\u0004\u0002.\u0086\u0005\u0002("Invalid parameter in XLSheet ctor ('book' must be non-null).");
				throw new ArgumentException(message);
			}
			this.\u0002 = book;
			this.\u0008 = br.\u0003\u0098\u0004();
			this.\u000E = br.ReadByte();
			this.\u0010 = br.ReadByte();
			this.\u0011 = br.\u001D\u0005\u0002(true);
			this.\u0016\u001E();
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00028584 File Offset: 0x00024D84
		private void \u0016\u001E()
		{
			this.\u0014 = (ushort)Math.Round(2355.199951171875);
			this.\u0012 = 13;
			this.\u000F = 100;
			this.\u0010 = 0;
			this.\u0018 = 64;
			this.\u0019 = Color.Empty;
			this.\u0003 = new XLRowCollection(this);
			this.\u0004 = new XLColumnCollection(this);
			this.\u0005 = new XLCellRangeCollection(this);
			this.\u0007 = new XLCellRangeCollection(this);
			this.\u001E = new \u009B\u008E\u0004(this);
			this.\u001F = new \u0090\u0001\u0010(this);
			this.\u007F = new ShapeCollection(this);
			XLCellRange cr = new XLCellRange(this, 0, 0, 0, 0);
			this.\u0007.Add(cr);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0002863C File Offset: 0x00024E3C
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00028644 File Offset: 0x00024E44
		public XLSheet Clone()
		{
			XLSheet xlsheet = this.Clone(this.\u0002);
			xlsheet.\u0002 = null;
			return xlsheet;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00028668 File Offset: 0x00024E68
		internal XLSheet Clone(C1XLBook book)
		{
			XLSheet xlsheet = (XLSheet)base.MemberwiseClone();
			xlsheet.\u0002 = book;
			xlsheet.\u0003 = this.Rows.Clone(xlsheet);
			xlsheet.\u0004 = this.Columns.Clone(xlsheet);
			xlsheet.\u0005 = this.MergedCells.Clone(xlsheet);
			if (this.PrintSettings != null)
			{
				xlsheet.\u0006 = this.PrintSettings.Clone();
			}
			xlsheet.\u007F = this.\u007F.Clone(xlsheet);
			if (this.\u001A != null)
			{
				xlsheet.\u001A = (\u008A\u008F\u0004)this.\u001A.Clone();
			}
			return xlsheet;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00028708 File Offset: 0x00024F08
		public C1XLBook Book
		{
			get
			{
				return this.\u0002;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00028710 File Offset: 0x00024F10
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00028718 File Offset: 0x00024F18
		public string Name
		{
			get
			{
				return this.\u0011;
			}
			set
			{
				if (this.\u0011 == value)
				{
					return;
				}
				if (value == null || value.Length == 0 || value.Length > 31 || value.IndexOfAny(XLSheet.\u001D) > -1)
				{
					throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Invalid sheet name."));
				}
				if (this.\u0002 != null && this.\u0002.Sheets.Contains(value) && this.\u0002.Sheets[value] != this)
				{
					throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("This sheet name is already in use."));
				}
				this.\u0011 = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x000287B0 File Offset: 0x00024FB0
		public XLRowCollection Rows
		{
			get
			{
				return this.\u0003;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x000287B8 File Offset: 0x00024FB8
		public XLColumnCollection Columns
		{
			get
			{
				return this.\u0004;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x000287C0 File Offset: 0x00024FC0
		public XLCellRangeCollection MergedCells
		{
			get
			{
				return this.\u0005;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x000287C8 File Offset: 0x00024FC8
		public XLCellRangeCollection SelectedCells
		{
			get
			{
				return this.\u0007;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x000287D0 File Offset: 0x00024FD0
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x000287E8 File Offset: 0x00024FE8
		public int DefaultRowHeight
		{
			get
			{
				if (this.\u0012 <= 0)
				{
					return 255;
				}
				return (int)this.\u0013;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				if (value > 65535)
				{
					value = 65535;
				}
				this.\u0013 = (ushort)value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00028808 File Offset: 0x00025008
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0002882C File Offset: 0x0002502C
		public int DefaultColumnWidth
		{
			get
			{
				return (int)Math.Round((double)((float)((int)this.\u0014 * this.Book.TwipsPerChar) / 256f), 0);
			}
			set
			{
				value = (int)Math.Round((double)((float)value * 256f / (float)this.Book.TwipsPerChar), 0);
				if (value < 0)
				{
					value = 0;
				}
				if (value > 65535)
				{
					value = 65535;
				}
				this.\u0014 = (ushort)value;
			}
		}

		// Token: 0x17000112 RID: 274
		public XLCell this[int rowIndex, int colIndex]
		{
			get
			{
				bool u001B = false;
				if (this.\u0002 != null)
				{
					u001B = this.\u0002.\u001B;
					this.\u0002.\u001B = true;
				}
				while (this.\u0003.Count <= rowIndex)
				{
					this.\u0003.Add();
				}
				while (this.\u0004.Count <= colIndex)
				{
					this.\u0004.Add();
				}
				XLRow xlrow = this.\u0003[rowIndex];
				if (xlrow.\u000E == null)
				{
					xlrow.\u000E = new List<XLCell>();
				}
				List<XLCell> u000E = xlrow.\u000E;
				while (u000E.Count <= colIndex)
				{
					u000E.Add(null);
				}
				if (u000E[colIndex] == null)
				{
					u000E[colIndex] = new XLCell();
				}
				if (this.\u0002 != null)
				{
					this.\u0002.\u001B = u001B;
				}
				return u000E[colIndex];
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0002893C File Offset: 0x0002513C
		public XLCell GetCell(int rowIndex, int colIndex)
		{
			if (rowIndex >= this.\u0003.Count || colIndex >= this.\u0004.Count)
			{
				return null;
			}
			XLRow xlrow = this.\u0003[rowIndex];
			if (xlrow == null || xlrow.\u000E == null || colIndex >= xlrow.\u000E.Count)
			{
				return null;
			}
			return xlrow.\u000E[colIndex];
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0002899C File Offset: 0x0002519C
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x000289A4 File Offset: 0x000251A4
		public bool Locked
		{
			get
			{
				return this.\u0015;
			}
			set
			{
				this.\u0015 = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x000289B0 File Offset: 0x000251B0
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x000289BC File Offset: 0x000251BC
		public bool Visible
		{
			get
			{
				return this.\u000E == 0;
			}
			set
			{
				this.\u000E = (value ? 0 : 1);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x000289CC File Offset: 0x000251CC
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x000289D8 File Offset: 0x000251D8
		public bool ShowGridLines
		{
			get
			{
				return !this.\u0017;
			}
			set
			{
				this.\u0017 = !value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x000289E4 File Offset: 0x000251E4
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x000289F0 File Offset: 0x000251F0
		public bool ShowHeaders
		{
			get
			{
				return !this.\u0016;
			}
			set
			{
				this.\u0016 = !value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x000289FC File Offset: 0x000251FC
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00028A04 File Offset: 0x00025204
		public int Scale
		{
			get
			{
				return this.\u000F;
			}
			set
			{
				this.\u000F = Math.Max(10, Math.Min(value, 400));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00028A20 File Offset: 0x00025220
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00028A3C File Offset: 0x0002523C
		public Color GridColor
		{
			get
			{
				if (this.\u0018 != 0)
				{
					return XLStyle.\u009C\u009D\u0004((int)this.\u0018);
				}
				return Color.Transparent;
			}
			set
			{
				this.\u0018 = ((value.A != byte.MaxValue) ? 0 : XLStyle.\u009D\u009D\u0004(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00028A5C File Offset: 0x0002525C
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00028A7C File Offset: 0x0002527C
		public Color TabColor
		{
			get
			{
				if (!(this.\u0019 == Color.Empty))
				{
					return this.\u0019;
				}
				return Color.Transparent;
			}
			set
			{
				this.\u0019 = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00028A88 File Offset: 0x00025288
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00028AA4 File Offset: 0x000252A4
		public XLPrintSettings PrintSettings
		{
			get
			{
				if (this.\u0006 == null)
				{
					this.\u0006 = new XLPrintSettings();
				}
				return this.\u0006;
			}
			set
			{
				this.\u0006 = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00028AB0 File Offset: 0x000252B0
		public ShapeCollection Shapes
		{
			get
			{
				return this.\u007F;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00028AB8 File Offset: 0x000252B8
		public bool TotalsBelowData
		{
			get
			{
				return this.RowMaxLevel > 0 || this.ColumnMaxLevel > 0;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00028AD0 File Offset: 0x000252D0
		public int RowMaxLevel
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.\u0003.Count; i++)
				{
					num = Math.Max(num, this.\u0003[i].OutlineLevel);
				}
				return num;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00028B10 File Offset: 0x00025310
		public int ColumnMaxLevel
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.\u0004.Count; i++)
				{
					num = Math.Max(num, this.\u0004[i].OutlineLevel);
				}
				return num;
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00028B50 File Offset: 0x00025350
		public void Load(string fileName, bool last)
		{
			if (this.Book == null || !this.Book.\u001B)
			{
				string text = "It is earlier necessary to load the workbook from this file without fill worksheets.";
				throw new FormatException(C1XLBook.\u0086\u0005\u0002(text));
			}
			if (this.\u0008 != 0U)
			{
				using (\u0082\u008F\u0004 u0082_u008F_u = \u0082\u008F\u0004.\u0005\u0093\u0002(fileName))
				{
					using (\u0083\u008F\u0004 u0083_u008F_u = u0082_u008F_u.\u0087\u009A\u0004("Workbook"))
					{
						this.Load(u0083_u008F_u);
					}
					goto IL_85;
				}
			}
			\u008C\u008F\u0004 u008C_u008F_u = new \u008C\u008F\u0004(this.Book);
			u008C_u008F_u.\u0080\u0096\u0004(fileName, this.Book.Sheets.IndexOf(this));
			IL_85:
			if (last)
			{
				this.Book.\u008A\u0098\u0004();
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00028C0C File Offset: 0x0002540C
		public void Load(Stream stream, bool last)
		{
			if (this.Book == null || !this.Book.\u001B)
			{
				string text = "It is earlier necessary to load the workbook from this file without fill worksheets.";
				throw new FormatException(C1XLBook.\u0086\u0005\u0002(text));
			}
			if (this.\u0008 != 0U)
			{
				using (\u0082\u008F\u0004 u0082_u008F_u = \u0082\u008F\u0004.\u0005\u0093\u0002(stream))
				{
					using (\u0083\u008F\u0004 u0083_u008F_u = u0082_u008F_u.\u0087\u009A\u0004("Workbook"))
					{
						this.Load(u0083_u008F_u);
					}
					goto IL_85;
				}
			}
			\u008C\u008F\u0004 u008C_u008F_u = new \u008C\u008F\u0004(this.Book);
			u008C_u008F_u.\u0080\u0096\u0004(stream, this.Book.Sheets.IndexOf(this));
			IL_85:
			if (last)
			{
				this.Book.\u008A\u0098\u0004();
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00028CC8 File Offset: 0x000254C8
		internal bool HasDrawingEx
		{
			get
			{
				return this.DrawingExCount > 0;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00028CD4 File Offset: 0x000254D4
		internal int DrawingExCount
		{
			get
			{
				int num = 0;
				return num + this.PrintSettings.DrawingExCount;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00028CF4 File Offset: 0x000254F4
		internal static string \u0096\u009D\u0004(C1XLBook book)
		{
			int num = book.Sheets.Count;
			string text;
			for (;;)
			{
				text = string.Format("Sheet{0}", num + 1);
				if (!book.Sheets.Contains(text))
				{
					break;
				}
				num++;
			}
			return text;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00028D38 File Offset: 0x00025538
		internal bool IsWorkSheet
		{
			get
			{
				return this.\u0010 == 0;
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00028D44 File Offset: 0x00025544
		internal void Load(Stream stream)
		{
			bool flag = false;
			this.\u001A = null;
			stream.Position = (long)((ulong)this.\u0008);
			\u009F\u008E\u0004 u009F_u008E_u = new \u009F\u008E\u0004(stream);
			u009F_u008E_u.Read();
			if (u009F_u008E_u.Code != \u0007\u008F\u0004.\u0001)
			{
				C1XLBook.\u008F("Invalid file format.");
			}
			\u0002\u008F\u0004 u0002_u008F_u = new \u0002\u008F\u0004(u009F_u008E_u);
			if (!u0002_u008F_u.IsExcel97 || u0002_u008F_u.StreamType != \u0008\u008F\u0004.\u0003)
			{
				C1XLBook.\u008F("Invalid file format.");
			}
			for (;;)
			{
				u009F_u008E_u.Read();
				if (u009F_u008E_u.Code == \u0007\u008F\u0004.\u0002)
				{
					break;
				}
				\u0007\u008F\u0004 u0007_u008F_u = u009F_u008E_u.Code;
				if (u0007_u008F_u <= \u0007\u008F\u0004.\u0082)
				{
					if (u0007_u008F_u <= \u0007\u008F\u0004.\u0087)
					{
						if (u0007_u008F_u <= \u0007\u008F\u0004.\u009F)
						{
							if (u0007_u008F_u == \u0007\u008F\u0004.\u001A)
							{
								goto IL_3C3;
							}
							switch (u0007_u008F_u)
							{
							case \u0007\u008F\u0004.\u0086:
								this.Locked = (u009F_u008E_u.\u009F\u0097\u0004() != 0);
								continue;
							case \u0007\u008F\u0004.\u0002\u0002:
								goto IL_687;
							case \u0007\u008F\u0004.\u008C:
							case \u0007\u008F\u0004.\u008D:
							case \u0007\u008F\u0004.\u0091:
							case \u0007\u008F\u0004.\u0092:
							case \u0007\u008F\u0004.\u0093:
							case \u0007\u008F\u0004.\u0094:
							case \u0007\u008F\u0004.\u0089:
							case \u0007\u008F\u0004.\u008A:
								break;
							case \u0007\u008F\u0004.\u0004\u0002:
							case \u0007\u008F\u0004.\u0005\u0002:
							case \u0007\u008F\u0004.\u000E\u0002:
							case (\u0007\u008F\u0004)25:
							case (\u0007\u008F\u0004)30:
							case (\u0007\u008F\u0004)31:
							case (\u0007\u008F\u0004)32:
							case (\u0007\u008F\u0004)33:
							case \u0007\u008F\u0004.\u0097\u0002:
							case \u0007\u008F\u0004.\u0006\u0002:
							case (\u0007\u008F\u0004)36:
							case (\u0007\u008F\u0004)37:
								continue;
							case \u0007\u008F\u0004.\u001F\u0002:
							{
								int num = (int)u009F_u008E_u.\u009F\u0097\u0004();
								for (int i = 0; i < num; i++)
								{
									int num2 = (int)(u009F_u008E_u.\u009F\u0097\u0004() - 1);
									u009F_u008E_u.\u009F\u0097\u0004();
									u009F_u008E_u.\u009F\u0097\u0004();
									if (num2 > 0)
									{
										while (this.Columns.Count <= num2)
										{
											this.Columns.Add();
										}
										this.Columns[num2].PageBreak = true;
									}
								}
								continue;
							}
							case \u0007\u008F\u0004.\u007F\u0002:
							{
								int num3 = (int)u009F_u008E_u.\u009F\u0097\u0004();
								for (int j = 0; j < num3; j++)
								{
									int num4 = (int)(u009F_u008E_u.\u009F\u0097\u0004() - 1);
									u009F_u008E_u.\u009F\u0097\u0004();
									u009F_u008E_u.\u009F\u0097\u0004();
									if (num4 > 0)
									{
										while (this.Rows.Count <= num4)
										{
											this.Rows.Add();
										}
										this.Rows[num4].PageBreak = true;
									}
								}
								continue;
							}
							case \u0007\u008F\u0004.\u001A\u0002:
								goto IL_638;
							case \u0007\u008F\u0004.\u009E:
							{
								u009F_u008E_u.ReadByte();
								u009F_u008E_u.\u0002\u0098\u0004();
								u009F_u008E_u.\u0002\u0098\u0004();
								int activeIndex = (int)u009F_u008E_u.\u0002\u0098\u0004();
								int num5 = (int)u009F_u008E_u.\u0002\u0098\u0004();
								this.\u0007.Clear();
								for (int k = 0; k < num5; k++)
								{
									XLCellRange cr = new XLCellRange(this, (int)u009F_u008E_u.\u0002\u0098\u0004(), (int)u009F_u008E_u.\u0002\u0098\u0004(), (int)u009F_u008E_u.ReadByte(), (int)u009F_u008E_u.ReadByte());
									this.\u0007.Add(cr);
								}
								this.\u0007.ActiveIndex = activeIndex;
								continue;
							}
							default:
								if (u0007_u008F_u != \u0007\u008F\u0004.\u009F)
								{
									continue;
								}
								if (flag)
								{
									this.Columns.Frozen = (int)u009F_u008E_u.\u009F\u0097\u0004();
									this.Rows.Frozen = (int)u009F_u008E_u.\u009F\u0097\u0004();
									continue;
								}
								continue;
							}
						}
						else
						{
							if (u0007_u008F_u == \u0007\u008F\u0004.\u0011)
							{
								this.\u0014 = (ushort)Math.Round((double)((float)(u009F_u008E_u.\u0002\u0098\u0004() * 256) * 1.15f));
								continue;
							}
							if (u0007_u008F_u != \u0007\u008F\u0004.\u0018\u0002 && u0007_u008F_u != \u0007\u008F\u0004.\u0087)
							{
								continue;
							}
							goto IL_687;
						}
					}
					else if (u0007_u008F_u <= \u0007\u008F\u0004.\u0019)
					{
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0014:
							this.Columns.Load(u009F_u008E_u);
							continue;
						case (\u0007\u008F\u0004)126:
						case \u0007\u008F\u0004.\u008B:
							continue;
						case \u0007\u008F\u0004.\u0017\u0002:
							goto IL_687;
						case \u0007\u008F\u0004.\u0081\u0002:
							this.\u001B = (int)u009F_u008E_u.\u0002\u0098\u0004();
							this.\u001C = (int)u009F_u008E_u.\u0002\u0098\u0004();
							u009F_u008E_u.\u0002\u0098\u0004();
							u009F_u008E_u.\u0002\u0098\u0004();
							continue;
						case \u0007\u008F\u0004.\u0090:
						case \u0007\u008F\u0004.\u008E:
						case \u0007\u008F\u0004.\u008F:
							break;
						default:
							switch (u0007_u008F_u)
							{
							case \u0007\u008F\u0004.\u0012:
								this.\u0014 = u009F_u008E_u.\u0002\u0098\u0004();
								continue;
							case (\u0007\u008F\u0004)154:
							case (\u0007\u008F\u0004)156:
							case (\u0007\u008F\u0004)159:
								continue;
							case \u0007\u008F\u0004.\u0012\u0002:
							case \u0007\u008F\u0004.\u0011\u0002:
							case \u0007\u008F\u0004.\u0010\u0002:
								goto IL_638;
							case \u0007\u008F\u0004.\u0096:
								this.Scale = (int)(100 * u009F_u008E_u.\u009F\u0097\u0004() / u009F_u008E_u.\u009F\u0097\u0004());
								continue;
							case \u0007\u008F\u0004.\u0095:
								break;
							default:
								switch (u0007_u008F_u)
								{
								case \u0007\u008F\u0004.\u0018:
								case \u0007\u008F\u0004.\u0019:
									goto IL_3C3;
								default:
									continue;
								}
								break;
							}
							break;
						}
					}
					else
					{
						if (u0007_u008F_u == \u0007\u008F\u0004.\u008D\u0002)
						{
							goto IL_687;
						}
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u008E\u0002:
						case \u0007\u008F\u0004.\u0088:
							goto IL_687;
						default:
						{
							if (u0007_u008F_u != \u0007\u008F\u0004.\u0082)
							{
								continue;
							}
							int num6 = (int)u009F_u008E_u.\u0002\u0098\u0004();
							for (int l = 0; l < num6; l++)
							{
								XLCellRange cr2 = new XLCellRange((int)u009F_u008E_u.\u0002\u0098\u0004(), (int)u009F_u008E_u.\u0002\u0098\u0004(), (int)u009F_u008E_u.\u0002\u0098\u0004(), (int)u009F_u008E_u.\u0002\u0098\u0004());
								this.\u0005.Add(cr2);
							}
							continue;
						}
						}
					}
					this.PrintSettings.Read(u009F_u008E_u);
					continue;
				}
				if (u0007_u008F_u <= \u0007\u008F\u0004.\u0010)
				{
					if (u0007_u008F_u <= \u0007\u008F\u0004.\u001E\u0002)
					{
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0013\u0002:
						case \u0007\u008F\u0004.\u0014\u0002:
						case \u0007\u008F\u0004.\u0015\u0002:
							goto IL_687;
						default:
							if (u0007_u008F_u != \u0007\u008F\u0004.\u0015)
							{
								switch (u0007_u008F_u)
								{
								case \u0007\u008F\u0004.\u008F\u0002:
									goto IL_687;
								case \u0007\u008F\u0004.\u0003\u0002:
								case (\u0007\u008F\u0004)431:
									continue;
								case \u0007\u008F\u0004.\u001D\u0002:
								case \u0007\u008F\u0004.\u001E\u0002:
									goto IL_638;
								default:
									continue;
								}
							}
							break;
						}
					}
					else
					{
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0019\u0002:
							goto IL_638;
						case (\u0007\u008F\u0004)439:
							continue;
						case \u0007\u008F\u0004.\u0083:
						{
							\u0080\u008F\u0004 u0080_u008F_u = new \u0080\u008F\u0004(u009F_u008E_u);
							for (int m = u0080_u008F_u.\u0001; m <= u0080_u008F_u.\u0003; m++)
							{
								for (int n = u0080_u008F_u.\u0002; n <= u0080_u008F_u.\u0004; n++)
								{
									this[m, n].\u0004 = u0080_u008F_u.\u0005;
								}
							}
							continue;
						}
						default:
							switch (u0007_u008F_u)
							{
							case \u0007\u008F\u0004.\u001E:
							case \u0007\u008F\u0004.\u0016:
							case \u0007\u008F\u0004.\u007F:
							case \u0007\u008F\u0004.\u001F:
								break;
							case (\u0007\u008F\u0004)514:
							case (\u0007\u008F\u0004)518:
							case \u0007\u008F\u0004.\u0081:
								continue;
							case \u0007\u008F\u0004.\u0013:
								this.Rows.Load(u009F_u008E_u);
								continue;
							default:
								if (u0007_u008F_u != \u0007\u008F\u0004.\u0010)
								{
									continue;
								}
								this.\u0012 = u009F_u008E_u.\u0002\u0098\u0004();
								this.\u0013 = u009F_u008E_u.\u0002\u0098\u0004();
								continue;
							}
							break;
						}
					}
				}
				else if (u0007_u008F_u <= \u0007\u008F\u0004.\u0095\u0002)
				{
					if (u0007_u008F_u == \u0007\u008F\u0004.\u009D)
					{
						short num7 = u009F_u008E_u.\u009F\u0097\u0004();
						if ((num7 & 512) != 0)
						{
							this.Book.Sheets.SelectedIndex = this.Book.Sheets.IndexOf(this);
						}
						this.\u0017 = ((num7 & 2) == 0);
						this.\u0016 = ((num7 & 4) == 0);
						flag = ((num7 & 8) != 0);
						u009F_u008E_u.\u009F\u0097\u0004();
						u009F_u008E_u.\u009F\u0097\u0004();
						this.\u0018 = u009F_u008E_u.\u009F\u0097\u0004();
						continue;
					}
					if (u0007_u008F_u != \u0007\u008F\u0004.\u0017)
					{
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u001B\u0002:
							goto IL_638;
						case (\u0007\u008F\u0004)2049:
						case (\u0007\u008F\u0004)2056:
							continue;
						case \u0007\u008F\u0004.\u0090\u0002:
						case \u0007\u008F\u0004.\u0091\u0002:
						case \u0007\u008F\u0004.\u0092\u0002:
						case \u0007\u008F\u0004.\u0084\u0002:
						case \u0007\u008F\u0004.\u0093\u0002:
						case \u0007\u008F\u0004.\u0094\u0002:
						case \u0007\u008F\u0004.\u0095\u0002:
							goto IL_687;
						case \u0007\u008F\u0004.\u0001:
							while (u009F_u008E_u.Code != \u0007\u008F\u0004.\u0002)
							{
								u009F_u008E_u.Read();
							}
							continue;
						default:
							continue;
						}
					}
				}
				else
				{
					if (u0007_u008F_u == \u0007\u008F\u0004.\u0096\u0002)
					{
						u009F_u008E_u.\u009F\u0097\u0004();
						u009F_u008E_u.\u009F\u0097\u0004();
						u009F_u008E_u.\u001D\u001E\u0004(8);
						u009F_u008E_u.\u0001\u0098\u0004();
						short num8 = (short)(127 & u009F_u008E_u.\u0001\u0098\u0004());
						this.\u0019 = ((num8 != 127) ? XLStyle.\u009C\u009D\u0004((int)num8) : Color.Transparent);
						continue;
					}
					if (u0007_u008F_u == \u0007\u008F\u0004.\u0016\u0002)
					{
						goto IL_687;
					}
					switch (u0007_u008F_u)
					{
					case \u0007\u008F\u0004.\u0089\u0002:
					case \u0007\u008F\u0004.\u008A\u0002:
					case \u0007\u008F\u0004.\u008B\u0002:
					case \u0007\u008F\u0004.\u008C\u0002:
					case \u0007\u008F\u0004.\u0088\u0002:
					case \u0007\u008F\u0004.\u001C\u0002:
						goto IL_687;
					case (\u0007\u008F\u0004)2163:
					case \u0007\u008F\u0004.\u0087\u0002:
						continue;
					default:
						continue;
					}
				}
				IL_3C3:
				XLCell.Read(this, u009F_u008E_u);
				continue;
				IL_638:
				if (this.\u001A == null)
				{
					this.\u001A = new \u008A\u008F\u0004();
				}
				this.\u001A.Read(u009F_u008E_u);
				continue;
				IL_687:
				if (this.\u001A == null)
				{
					this.\u001A = new \u008A\u008F\u0004();
				}
				this.\u001A.Read(u009F_u008E_u);
			}
			this.\u008C\u0098\u0004();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000294D8 File Offset: 0x00025CD8
		internal void \u008C\u0098\u0004()
		{
			if (this.\u001A != null && this.\u001A.Count > 0)
			{
				\u0089\u008F\u0004 u0089_u008F_u = new \u0089\u008F\u0004(this.\u001A, this);
				u0089_u008F_u.\u0013\u0006\u0004();
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00029510 File Offset: 0x00025D10
		internal void \u008B\u0098\u0004()
		{
			if (this.\u001A == null)
			{
				this.\u001A = new \u008A\u008F\u0004();
			}
			\u0088\u008F\u0004 u0088_u008F_u = new \u0088\u008F\u0004(this.\u001A, this);
			u0088_u008F_u.\u0002\u001B();
			if (this.\u001A.Count == 0)
			{
				this.\u001A = null;
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00029558 File Offset: 0x00025D58
		internal void \u0098\u009D\u0004(\u0001\u008F\u0004 bw)
		{
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u000E);
			bw.Write(this.\u0008);
			bw.Write(this.\u000E);
			bw.Write(this.\u0010);
			bw.\u0008\u0098\u0004(this.\u0011);
			bw.Close();
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000295A8 File Offset: 0x00025DA8
		internal void Save(Stream stream)
		{
			this.\u0008 = (uint)stream.Position;
			\u0001\u008F\u0004 u0001_u008F_u = new \u0001\u008F\u0004(stream);
			\u0002\u008F\u0004 u0002_u008F_u = new \u0002\u008F\u0004(\u0008\u008F\u0004.\u0003);
			u0002_u008F_u.Save(u0001_u008F_u);
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0080\u0002);
			u0001_u008F_u.Write((short)this.Book.CalculationMode);
			u0001_u008F_u.Close();
			if (this.\u0006 != null)
			{
				if (this.PrintSettings.PrintHeaders)
				{
					u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0089);
					u0001_u008F_u.Write(1);
					u0001_u008F_u.Close();
				}
				if (this.PrintSettings.PrintGridlines)
				{
					u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u008A);
					u0001_u008F_u.Write(1);
					u0001_u008F_u.Close();
				}
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0010);
			u0001_u008F_u.Write(this.\u0012 & 4095);
			u0001_u008F_u.Write(this.\u0013);
			u0001_u008F_u.Close();
			if (this.\u0006 != null)
			{
				this.PrintSettings.Write(u0001_u008F_u);
			}
			int num = 0;
			for (int i = 0; i < this.Rows.Count; i++)
			{
				if (this.Rows[i].PageBreak)
				{
					num++;
				}
			}
			if (num > 0)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u007F\u0002);
				u0001_u008F_u.Write((short)num);
				for (int j = 0; j < this.Rows.Count; j++)
				{
					if (this.Rows[j].PageBreak)
					{
						u0001_u008F_u.Write((short)(j + 1));
						u0001_u008F_u.Write(0);
						u0001_u008F_u.Write(255);
					}
				}
				u0001_u008F_u.Close();
			}
			num = 0;
			for (int k = 0; k < this.Columns.Count; k++)
			{
				if (this.Columns[k].PageBreak)
				{
					num++;
				}
			}
			if (num > 0)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001F\u0002);
				u0001_u008F_u.Write((short)num);
				for (int l = 0; l < this.Columns.Count; l++)
				{
					if (this.Columns[l].PageBreak)
					{
						u0001_u008F_u.Write((short)(l + 1));
						u0001_u008F_u.Write(0);
						u0001_u008F_u.Write(-1);
					}
				}
				u0001_u008F_u.Close();
			}
			if (this.Locked)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0086);
				u0001_u008F_u.Write(1);
				u0001_u008F_u.Close();
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0087);
				u0001_u008F_u.Write(1);
				u0001_u008F_u.Close();
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0088);
				u0001_u008F_u.Write(1);
				u0001_u008F_u.Close();
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0011);
			u0001_u008F_u.Write((ushort)Math.Round((double)((float)(this.\u0014 / 256) / 1.15f)));
			u0001_u008F_u.Close();
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0012);
			u0001_u008F_u.Write(this.\u0014);
			u0001_u008F_u.Close();
			this.Columns.Save(u0001_u008F_u);
			int num2 = this.Rows.Count;
			int num3 = this.Columns.Count;
			foreach (object obj in ((IEnumerable)this.\u0005))
			{
				XLCellRange xlcellRange = (XLCellRange)obj;
				num2 = Math.Max(num2, xlcellRange.RowTo + 1);
				num3 = Math.Max(num3, xlcellRange.ColumnTo + 1);
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u000F);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Write(num2);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Write((short)num3);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Close();
			this.Rows.Save(u0001_u008F_u);
			for (int m = 0; m < this.Rows.Count; m++)
			{
				for (int n = 0; n < this.Columns.Count; n += XLCell.\u0097\u0099\u0004(this, u0001_u008F_u, m, n))
				{
				}
			}
			XLSheet.\u009C\u008F\u0004 u009C_u008F_u = XLSheet.\u0080;
			if (this.Book.Sheets.IndexOf(this) == this.Book.Sheets.SelectedIndex)
			{
				u009C_u008F_u |= XLSheet.\u009C\u008F\u0004.\u000F;
				u009C_u008F_u |= XLSheet.\u009C\u008F\u0004.\u0010;
			}
			if (this.\u0017)
			{
				u009C_u008F_u &= ~XLSheet.\u009C\u008F\u0004.\u0002;
			}
			if (this.\u0016)
			{
				u009C_u008F_u &= ~XLSheet.\u009C\u008F\u0004.\u0003;
			}
			if (this.Rows.Frozen > 0 || this.Columns.Frozen > 0)
			{
				u009C_u008F_u |= XLSheet.\u009C\u008F\u0004.\u0004;
				u009C_u008F_u |= XLSheet.\u009C\u008F\u0004.\u000E;
			}
			if (this.\u0018 != 0)
			{
				u009C_u008F_u &= ~XLSheet.\u009C\u008F\u0004.\u0006;
			}
			int frozen = this.Rows.Frozen;
			int frozen2 = this.Columns.Frozen;
			int num4 = this.TopRow;
			int num5 = this.LeftColumn;
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u009D);
			u0001_u008F_u.Write((short)u009C_u008F_u);
			if (frozen < num4 || frozen2 < num5)
			{
				u0001_u008F_u.Write((short)frozen);
				u0001_u008F_u.Write((short)frozen2);
			}
			else
			{
				u0001_u008F_u.Write(0);
				u0001_u008F_u.Write(0);
			}
			u0001_u008F_u.Write(this.\u0018);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Write(0);
			u0001_u008F_u.Close();
			if (this.\u000F != 100)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0096);
				int num6 = XLSheet.\u009B\u009D\u0004(this.\u000F, 100);
				u0001_u008F_u.Write((short)(this.\u000F / num6));
				u0001_u008F_u.Write((short)(100 / num6));
				u0001_u008F_u.Close();
			}
			if (this.Rows.Frozen > 0 || this.Columns.Frozen > 0)
			{
				int num7 = (int)this.PaneIndex;
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u009F);
				u0001_u008F_u.Write((short)frozen2);
				u0001_u008F_u.Write((short)frozen);
				u0001_u008F_u.Write((short)num4);
				u0001_u008F_u.Write((short)num5);
				u0001_u008F_u.Write((byte)num7);
				u0001_u008F_u.Write(0);
				u0001_u008F_u.Close();
			}
			if (this.\u0019 != Color.Empty)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0096\u0002);
				u0001_u008F_u.Write(2146);
				u0001_u008F_u.Write(0);
				u0001_u008F_u.Write(0);
				u0001_u008F_u.Write(0);
				u0001_u008F_u.Write(20);
				u0001_u008F_u.Write((int)((this.\u0019 == Color.Transparent) ? 127 : XLStyle.\u009D\u009D\u0004(this.\u0019)));
				u0001_u008F_u.Close();
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u009E);
			u0001_u008F_u.Write(3);
			int activeIndex = this.\u0007.ActiveIndex;
			XLCellRange xlcellRange2 = (this.\u0007.Count > 0) ? this.\u0007[activeIndex] : new XLCellRange(this, "A1");
			int num8 = (this.\u0007.Count > 0) ? this.\u0007.Count : 1;
			u0001_u008F_u.Write((ushort)xlcellRange2.RowFrom);
			u0001_u008F_u.Write((ushort)xlcellRange2.ColumnFrom);
			u0001_u008F_u.Write((short)activeIndex);
			u0001_u008F_u.Write((short)num8);
			for (int num9 = 0; num9 < num8; num9++)
			{
				XLCellRange xlcellRange3 = (this.\u0007.Count > 0) ? this.\u0007[num9] : xlcellRange2;
				u0001_u008F_u.Write((ushort)xlcellRange3.RowFrom);
				u0001_u008F_u.Write((ushort)xlcellRange3.RowTo);
				u0001_u008F_u.Write((byte)xlcellRange3.ColumnFrom);
				u0001_u008F_u.Write((byte)xlcellRange3.ColumnTo);
			}
			u0001_u008F_u.Close();
			if (this.\u0005 != null && this.\u0005.Count > 0)
			{
				int num10 = 0;
				int num11 = this.\u0005.Count;
				while (num11 > 0)
				{
					int num12 = Math.Min(num11, 1024);
					u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0082);
					u0001_u008F_u.Write((short)num12);
					for (int num13 = num10; num13 < num10 + num12; num13++)
					{
						XLCellRange xlcellRange4 = this.\u0005[num13];
						u0001_u008F_u.Write((short)xlcellRange4.RowFrom);
						u0001_u008F_u.Write((short)xlcellRange4.RowTo);
						u0001_u008F_u.Write((short)xlcellRange4.ColumnFrom);
						u0001_u008F_u.Write((short)xlcellRange4.ColumnTo);
					}
					u0001_u008F_u.Close();
					num11 -= num12;
					num10 += num12;
				}
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0081\u0002);
			int rowMaxLevel = this.RowMaxLevel;
			int columnMaxLevel = this.ColumnMaxLevel;
			u0001_u008F_u.Write((ushort)((rowMaxLevel > 0) ? ((this.\u001B == 0) ? 41 : this.\u001B) : 0));
			u0001_u008F_u.Write((ushort)((columnMaxLevel > 0) ? ((this.\u001C == 0) ? 41 : this.\u001C) : 0));
			u0001_u008F_u.Write((ushort)((rowMaxLevel > 0) ? (rowMaxLevel + 1) : 0));
			u0001_u008F_u.Write((ushort)((columnMaxLevel > 0) ? (columnMaxLevel + 1) : 0));
			u0001_u008F_u.Close();
			this.\u008B\u0098\u0004();
			if (this.\u001A != null)
			{
				this.\u001A.Save(u0001_u008F_u);
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0002);
			u0001_u008F_u.Close();
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00029E34 File Offset: 0x00026634
		internal int \u0008\u0092\u0003(int row)
		{
			int num = 0;
			for (int i = 0; i < row; i++)
			{
				int num2 = (i < this.\u0003.Count) ? this.\u0003[i].Height : -1;
				if (num2 == -1)
				{
					num2 = this.DefaultRowHeight;
				}
				num += num2;
			}
			return num;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00029E84 File Offset: 0x00026684
		internal int \u0016\u0092\u0003(int col)
		{
			int num = 0;
			for (int i = 0; i < col; i++)
			{
				int num2 = (i < this.\u0004.Count) ? this.\u0004[i].Width : -1;
				if (num2 == -1)
				{
					num2 = this.DefaultColumnWidth;
				}
				num += num2;
			}
			return num;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00029ED4 File Offset: 0x000266D4
		internal int \u0099\u009D\u0004(int height)
		{
			return this.\u0099\u009D\u0004(0, height);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00029EE0 File Offset: 0x000266E0
		internal int \u0099\u009D\u0004(int row, int height)
		{
			int num;
			return this.\u0099\u009D\u0004(0, height, out num);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00029EF8 File Offset: 0x000266F8
		internal int \u0099\u009D\u0004(int row, int height, out int delta)
		{
			int num = 0;
			int num2 = (this.\u0002 != null) ? (this.\u0002.MaxRows - 1) : 32767;
			int num3 = row;
			int num4;
			for (;;)
			{
				num4 = ((num3 < this.\u0003.Count) ? this.\u0003[num3].Height : -1);
				if (num4 == -1)
				{
					num4 = this.DefaultRowHeight;
				}
				num += num4;
				if (num3 == num2)
				{
					break;
				}
				if (num >= height)
				{
					goto Block_5;
				}
				num3++;
			}
			delta = 0;
			return num3;
			Block_5:
			if (num == height)
			{
				delta = 0;
				return num3 + 1;
			}
			delta = height - num + num4;
			return num3;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00029F80 File Offset: 0x00026780
		internal int \u009A\u009D\u0004(int width)
		{
			return this.\u009A\u009D\u0004(0, width);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00029F8C File Offset: 0x0002678C
		internal int \u009A\u009D\u0004(int col, int width)
		{
			int num;
			return this.\u009A\u009D\u0004(0, width, out num);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00029FA4 File Offset: 0x000267A4
		internal int \u009A\u009D\u0004(int col, int width, out int delta)
		{
			int num = 0;
			int num2 = (this.\u0002 != null) ? (this.\u0002.MaxColumns - 1) : 32767;
			int num3 = col;
			int num4;
			for (;;)
			{
				num4 = ((num3 < this.\u0004.Count) ? this.\u0004[num3].Width : -1);
				if (num4 == -1)
				{
					num4 = this.DefaultColumnWidth;
				}
				num += num4;
				if (num3 == num2)
				{
					break;
				}
				if (num >= width)
				{
					goto Block_5;
				}
				num3++;
			}
			delta = 0;
			return num3;
			Block_5:
			if (num == width)
			{
				delta = 0;
				return num3 + 1;
			}
			delta = width - num + num4;
			return num3;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0002A02C File Offset: 0x0002682C
		internal ushort \u0097\u0096\u0015(int col, int dx)
		{
			int num = -1;
			if (col < this.Columns.Count)
			{
				num = this.Columns[col].Width;
			}
			if (num == -1)
			{
				num = this.DefaultColumnWidth;
			}
			return (ushort)Math.Round((double)((float)dx * (float)num / 1024f + 0.5f));
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0002A080 File Offset: 0x00026880
		internal ushort \u0098\u0096\u0015(int row, int dy)
		{
			int num = -1;
			if (row < this.Rows.Count)
			{
				num = this.Rows[row].Height;
			}
			if (num == -1)
			{
				num = this.DefaultRowHeight;
			}
			return (ushort)Math.Round((double)((float)dy * (float)num / 256f + 0.5f));
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0002A0D4 File Offset: 0x000268D4
		internal ushort \u0099\u0096\u0015(int col, int dx)
		{
			int num = -1;
			if (col < this.Columns.Count)
			{
				num = this.Columns[col].Width;
			}
			if (num == -1)
			{
				num = this.DefaultColumnWidth;
			}
			return (ushort)Math.Round((double)(((float)dx - 0.5f) * 1024f / (float)num));
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0002A128 File Offset: 0x00026928
		internal ushort \u009A\u0096\u0015(int row, int dy)
		{
			int num = -1;
			if (row < this.Rows.Count)
			{
				num = this.Rows[row].Height;
			}
			if (num == -1)
			{
				num = this.DefaultRowHeight;
			}
			return (ushort)Math.Round((double)(((float)dy - 0.5f) * 256f / (float)num));
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0002A17C File Offset: 0x0002697C
		internal static int \u009B\u009D\u0004(int a, int b)
		{
			a = Math.Abs(a);
			b = Math.Abs(b);
			int num;
			if (a == 0 | b == 0)
			{
				num = a + b;
			}
			else
			{
				int num2 = 1;
				int num3 = 1;
				while (2 * (a / 2) == a)
				{
					a /= 2;
					num2 *= 2;
				}
				while (2 * (b / 2) == b)
				{
					b /= 2;
					num3 *= 2;
				}
				int num4 = num3;
				if (num4 > num2)
				{
					num4 = num2;
				}
				while (a != b)
				{
					if (a > b)
					{
						a -= b;
					}
					else
					{
						b -= a;
						num = b;
						b = a;
						a = num;
					}
					do
					{
						a /= 2;
					}
					while (2 * (a / 2) == a);
				}
				num = a * num4;
			}
			return num;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0002A218 File Offset: 0x00026A18
		internal XLSheet.\u008E\u009F\u0004 PaneIndex
		{
			get
			{
				int frozen = this.Rows.Frozen;
				int frozen2 = this.Columns.Frozen;
				if (frozen > 0 && frozen2 == 0)
				{
					return XLSheet.\u008E\u009F\u0004.\u0003;
				}
				if (frozen == 0 && frozen2 > 0)
				{
					return XLSheet.\u008E\u009F\u0004.\u0002;
				}
				if (frozen > 0 && frozen2 > 0)
				{
					return XLSheet.\u008E\u009F\u0004.\u0001;
				}
				return XLSheet.\u008E\u009F\u0004.\u0004;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0002A25C File Offset: 0x00026A5C
		internal XLSheet.\u008D\u009F\u0004 \u0081\u0003\u0005(int row, int col)
		{
			int num = this.TopRow;
			int num2 = this.LeftColumn;
			if (num > 0 && num2 == 0)
			{
				if (row >= num)
				{
					return XLSheet.\u008D\u009F\u0004.\u0003;
				}
				return XLSheet.\u008D\u009F\u0004.\u0001;
			}
			else if (num == 0 && num2 > 0)
			{
				if (col >= num2)
				{
					return XLSheet.\u008D\u009F\u0004.\u0002;
				}
				return XLSheet.\u008D\u009F\u0004.\u0001;
			}
			else
			{
				if (num <= 0 || num2 <= 0)
				{
					return XLSheet.\u008D\u009F\u0004.\u0001;
				}
				if (row < num && col < num2)
				{
					return XLSheet.\u008D\u009F\u0004.\u0001;
				}
				if (row < num)
				{
					return XLSheet.\u008D\u009F\u0004.\u0003;
				}
				if (col < num2)
				{
					return XLSheet.\u008D\u009F\u0004.\u0002;
				}
				return XLSheet.\u008D\u009F\u0004.\u0004;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0002A2B8 File Offset: 0x00026AB8
		internal XLSheet.\u008D\u009F\u0004 \u0081\u0003\u0005(XLCellRange cr)
		{
			return this.\u0081\u0003\u0005(cr.RowFrom, cr.ColumnFrom);
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0002A2DC File Offset: 0x00026ADC
		internal int TopRow
		{
			get
			{
				int num = 0;
				int num2 = this.Rows.Frozen;
				for (int i = 0; i < this.Rows.Frozen; i++)
				{
					if (this.\u0003[i] != null && !this.\u0003[i].Visible)
					{
						num++;
					}
				}
				if (num2 > 0 && num == num2)
				{
					num2++;
				}
				return num2;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0002A340 File Offset: 0x00026B40
		internal int LeftColumn
		{
			get
			{
				int num = 0;
				int num2 = this.Columns.Frozen;
				for (int i = 0; i < this.Columns.Frozen; i++)
				{
					if (this.\u0004[i] != null && !this.\u0004[i].Visible)
					{
						num++;
					}
				}
				if (num2 > 0 && num == num2)
				{
					num2++;
				}
				return num2;
			}
		}

		// Token: 0x0400036A RID: 874
		internal const int \u0001 = 256;

		// Token: 0x0400036B RID: 875
		internal C1XLBook \u0002;

		// Token: 0x0400036C RID: 876
		internal XLRowCollection \u0003;

		// Token: 0x0400036D RID: 877
		internal XLColumnCollection \u0004;

		// Token: 0x0400036E RID: 878
		internal XLCellRangeCollection \u0005;

		// Token: 0x0400036F RID: 879
		internal XLPrintSettings \u0006;

		// Token: 0x04000370 RID: 880
		internal XLCellRangeCollection \u0007;

		// Token: 0x04000371 RID: 881
		internal uint \u0008;

		// Token: 0x04000372 RID: 882
		internal byte \u000E;

		// Token: 0x04000373 RID: 883
		internal int \u000F;

		// Token: 0x04000374 RID: 884
		internal byte \u0010;

		// Token: 0x04000375 RID: 885
		internal string \u0011;

		// Token: 0x04000376 RID: 886
		internal ushort \u0012;

		// Token: 0x04000377 RID: 887
		internal ushort \u0013 = 255;

		// Token: 0x04000378 RID: 888
		internal ushort \u0014;

		// Token: 0x04000379 RID: 889
		internal bool \u0015;

		// Token: 0x0400037A RID: 890
		internal bool \u0016;

		// Token: 0x0400037B RID: 891
		internal bool \u0017;

		// Token: 0x0400037C RID: 892
		internal short \u0018;

		// Token: 0x0400037D RID: 893
		internal Color \u0019;

		// Token: 0x0400037E RID: 894
		internal \u008A\u008F\u0004 \u001A;

		// Token: 0x0400037F RID: 895
		internal int \u001B;

		// Token: 0x04000380 RID: 896
		internal int \u001C;

		// Token: 0x04000381 RID: 897
		private static char[] \u001D = new char[]
		{
			':',
			'*',
			'?',
			'\\',
			'/',
			'[',
			']'
		};

		// Token: 0x04000382 RID: 898
		internal \u009B\u008E\u0004 \u001E;

		// Token: 0x04000383 RID: 899
		internal \u0090\u0001\u0010 \u001F;

		// Token: 0x04000384 RID: 900
		internal ShapeCollection \u007F;

		// Token: 0x04000385 RID: 901
		internal static XLSheet.\u009C\u008F\u0004 \u0080 = XLSheet.\u009C\u008F\u0004.\u0002 | XLSheet.\u009C\u008F\u0004.\u0003 | XLSheet.\u009C\u008F\u0004.\u0005 | XLSheet.\u009C\u008F\u0004.\u0006 | XLSheet.\u009C\u008F\u0004.\u0008;

		// Token: 0x02000052 RID: 82
		internal enum \u008D\u009F\u0004 : byte
		{
			// Token: 0x04000387 RID: 903
			\u0001,
			// Token: 0x04000388 RID: 904
			\u0002,
			// Token: 0x04000389 RID: 905
			\u0003,
			// Token: 0x0400038A RID: 906
			\u0004
		}

		// Token: 0x02000053 RID: 83
		internal enum \u008E\u009F\u0004 : byte
		{
			// Token: 0x0400038C RID: 908
			\u0001,
			// Token: 0x0400038D RID: 909
			\u0002,
			// Token: 0x0400038E RID: 910
			\u0003,
			// Token: 0x0400038F RID: 911
			\u0004
		}

		// Token: 0x02000054 RID: 84
		[Flags]
		internal enum \u009C\u008F\u0004 : short
		{
			// Token: 0x04000391 RID: 913
			\u0001 = 1,
			// Token: 0x04000392 RID: 914
			\u0002 = 2,
			// Token: 0x04000393 RID: 915
			\u0003 = 4,
			// Token: 0x04000394 RID: 916
			\u0004 = 8,
			// Token: 0x04000395 RID: 917
			\u0005 = 16,
			// Token: 0x04000396 RID: 918
			\u0006 = 32,
			// Token: 0x04000397 RID: 919
			\u0007 = 64,
			// Token: 0x04000398 RID: 920
			\u0008 = 128,
			// Token: 0x04000399 RID: 921
			\u000E = 256,
			// Token: 0x0400039A RID: 922
			\u000F = 512,
			// Token: 0x0400039B RID: 923
			\u0010 = 1024,
			// Token: 0x0400039C RID: 924
			\u0011 = 2048
		}
	}
}
