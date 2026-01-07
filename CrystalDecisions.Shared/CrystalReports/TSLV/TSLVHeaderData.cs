using System;

namespace CrystalDecisions.CrystalReports.TSLV
{
	// Token: 0x02000181 RID: 385
	public class TSLVHeaderData
	{
		// Token: 0x060006C5 RID: 1733 RVA: 0x0001A37C File Offset: 0x0001937C
		public TSLVHeaderData(short rt, short s, int bl, int hl)
		{
			this.recordType = rt;
			this.schema = s;
			this.byteValueLength = bl;
			this.headerLength = hl;
		}

		// Token: 0x04000F91 RID: 3985
		public short recordType;

		// Token: 0x04000F92 RID: 3986
		public short schema;

		// Token: 0x04000F93 RID: 3987
		public int byteValueLength;

		// Token: 0x04000F94 RID: 3988
		public int headerLength;
	}
}
