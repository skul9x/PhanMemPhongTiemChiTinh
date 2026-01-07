using System;

namespace Excel.Core.OpenXmlFormat
{
	// Token: 0x02000036 RID: 54
	internal class XlsxXf
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00004883 File Offset: 0x00002A83
		// (set) Token: 0x0600011B RID: 283 RVA: 0x0000488B File Offset: 0x00002A8B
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00004894 File Offset: 0x00002A94
		// (set) Token: 0x0600011D RID: 285 RVA: 0x0000489C File Offset: 0x00002A9C
		public int NumFmtId
		{
			get
			{
				return this._numFmtId;
			}
			set
			{
				this._numFmtId = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000048A5 File Offset: 0x00002AA5
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000048AD File Offset: 0x00002AAD
		public bool ApplyNumberFormat
		{
			get
			{
				return this._applyNumberFormat;
			}
			set
			{
				this._applyNumberFormat = value;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000048B6 File Offset: 0x00002AB6
		public XlsxXf(int id, int numFmtId, string applyNumberFormat)
		{
			this._Id = id;
			this._numFmtId = numFmtId;
			this._applyNumberFormat = (applyNumberFormat != null && applyNumberFormat == "1");
		}

		// Token: 0x0400011F RID: 287
		public const string N_xf = "xf";

		// Token: 0x04000120 RID: 288
		public const string A_numFmtId = "numFmtId";

		// Token: 0x04000121 RID: 289
		public const string A_xfId = "xfId";

		// Token: 0x04000122 RID: 290
		public const string A_applyNumberFormat = "applyNumberFormat";

		// Token: 0x04000123 RID: 291
		private int _Id;

		// Token: 0x04000124 RID: 292
		private int _numFmtId;

		// Token: 0x04000125 RID: 293
		private bool _applyNumberFormat;
	}
}
