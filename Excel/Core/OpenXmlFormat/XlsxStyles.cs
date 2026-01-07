using System;
using System.Collections.Generic;

namespace Excel.Core.OpenXmlFormat
{
	// Token: 0x02000033 RID: 51
	internal class XlsxStyles
	{
		// Token: 0x060000FE RID: 254 RVA: 0x0000437D File Offset: 0x0000257D
		public XlsxStyles()
		{
			this._cellXfs = new List<XlsxXf>();
			this._NumFmts = new List<XlsxNumFmt>();
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000439B File Offset: 0x0000259B
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000043A3 File Offset: 0x000025A3
		public List<XlsxXf> CellXfs
		{
			get
			{
				return this._cellXfs;
			}
			set
			{
				this._cellXfs = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000043AC File Offset: 0x000025AC
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000043B4 File Offset: 0x000025B4
		public List<XlsxNumFmt> NumFmts
		{
			get
			{
				return this._NumFmts;
			}
			set
			{
				this._NumFmts = value;
			}
		}

		// Token: 0x040000FC RID: 252
		private List<XlsxXf> _cellXfs;

		// Token: 0x040000FD RID: 253
		private List<XlsxNumFmt> _NumFmts;
	}
}
