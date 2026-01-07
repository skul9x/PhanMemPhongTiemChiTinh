using System;
using Aspose.Words.NS038;

namespace Aspose.Words.NS039
{
	// Token: 0x02000367 RID: 871
	internal class c00018d : c00017e
	{
		// Token: 0x06001F59 RID: 8025 RVA: 0x000A8534 File Offset: 0x000A6734
		protected override bool DoPlayRecord(enum000284 recordType, int dataSize)
		{
			switch (recordType)
			{
			case enum000284.f000c38:
			case enum000284.f000c39:
				return true;
			default:
			{
				if (recordType != enum000284.f000c69)
				{
					return false;
				}
				base.p000016.BaseStream.Position += 22L;
				int p = dataSize - 22;
				this.f001e5f = c0001c1.m00061c(base.p000016, p);
				return false;
			}
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x000A8598 File Offset: 0x000A6798
		internal byte[] p000580
		{
			get
			{
				return this.f001e5f;
			}
		}

		// Token: 0x04001A12 RID: 6674
		private byte[] f001e5f;
	}
}
