using System;

namespace Excel.Core.OpenXmlFormat
{
	// Token: 0x02000035 RID: 53
	internal class XlsxWorksheet
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000047CC File Offset: 0x000029CC
		// (set) Token: 0x0600010E RID: 270 RVA: 0x000047D4 File Offset: 0x000029D4
		public bool IsEmpty { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000047DD File Offset: 0x000029DD
		// (set) Token: 0x06000110 RID: 272 RVA: 0x000047E5 File Offset: 0x000029E5
		public XlsxDimension Dimension
		{
			get
			{
				return this._dimension;
			}
			set
			{
				this._dimension = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000047EE File Offset: 0x000029EE
		public int ColumnsCount
		{
			get
			{
				if (this.IsEmpty)
				{
					return 0;
				}
				if (this._dimension != null)
				{
					return this._dimension.LastCol;
				}
				return -1;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000480F File Offset: 0x00002A0F
		public int RowsCount
		{
			get
			{
				if (this._dimension != null)
				{
					return this._dimension.LastRow - this._dimension.FirstRow + 1;
				}
				return -1;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00004834 File Offset: 0x00002A34
		public string Name
		{
			get
			{
				return this._Name;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000483C File Offset: 0x00002A3C
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00004844 File Offset: 0x00002A44
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000484C File Offset: 0x00002A4C
		public string RID
		{
			get
			{
				return this._rid;
			}
			set
			{
				this._rid = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00004855 File Offset: 0x00002A55
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000485D File Offset: 0x00002A5D
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004866 File Offset: 0x00002A66
		public XlsxWorksheet(string name, int id, string rid)
		{
			this._Name = name;
			this._id = id;
			this._rid = rid;
		}

		// Token: 0x0400010C RID: 268
		public const string N_dimension = "dimension";

		// Token: 0x0400010D RID: 269
		public const string N_worksheet = "worksheet";

		// Token: 0x0400010E RID: 270
		public const string N_row = "row";

		// Token: 0x0400010F RID: 271
		public const string N_col = "col";

		// Token: 0x04000110 RID: 272
		public const string N_c = "c";

		// Token: 0x04000111 RID: 273
		public const string N_v = "v";

		// Token: 0x04000112 RID: 274
		public const string N_t = "t";

		// Token: 0x04000113 RID: 275
		public const string A_ref = "ref";

		// Token: 0x04000114 RID: 276
		public const string A_r = "r";

		// Token: 0x04000115 RID: 277
		public const string A_t = "t";

		// Token: 0x04000116 RID: 278
		public const string A_s = "s";

		// Token: 0x04000117 RID: 279
		public const string N_sheetData = "sheetData";

		// Token: 0x04000118 RID: 280
		public const string N_inlineStr = "inlineStr";

		// Token: 0x04000119 RID: 281
		private XlsxDimension _dimension;

		// Token: 0x0400011A RID: 282
		private string _Name;

		// Token: 0x0400011B RID: 283
		private int _id;

		// Token: 0x0400011C RID: 284
		private string _rid;

		// Token: 0x0400011D RID: 285
		private string _path;
	}
}
