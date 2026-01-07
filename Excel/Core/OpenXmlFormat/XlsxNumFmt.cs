using System;

namespace Excel.Core.OpenXmlFormat
{
	// Token: 0x02000031 RID: 49
	internal class XlsxNumFmt
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000433D File Offset: 0x0000253D
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00004345 File Offset: 0x00002545
		public int Id
		{
			get
			{
				return this._Id;
			}
			set
			{
				this._Id = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000434E File Offset: 0x0000254E
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00004356 File Offset: 0x00002556
		public string FormatCode
		{
			get
			{
				return this._FormatCode;
			}
			set
			{
				this._FormatCode = value;
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000435F File Offset: 0x0000255F
		public XlsxNumFmt(int id, string formatCode)
		{
			this._Id = id;
			this._FormatCode = formatCode;
		}

		// Token: 0x040000F7 RID: 247
		public const string N_numFmt = "numFmt";

		// Token: 0x040000F8 RID: 248
		public const string A_numFmtId = "numFmtId";

		// Token: 0x040000F9 RID: 249
		public const string A_formatCode = "formatCode";

		// Token: 0x040000FA RID: 250
		private int _Id;

		// Token: 0x040000FB RID: 251
		private string _FormatCode;
	}
}
