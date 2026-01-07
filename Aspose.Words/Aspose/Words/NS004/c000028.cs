using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS004
{
	// Token: 0x020000C6 RID: 198
	internal class c000028 : i0001ad
	{
		// Token: 0x060008A3 RID: 2211 RVA: 0x00021574 File Offset: 0x0001F774
		internal c000028()
		{
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0002157C File Offset: 0x0001F77C
		internal c000028(BinaryReader reader)
		{
			this.f001e0c = (reader.ReadInt16() != 0);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00021598 File Offset: 0x0001F798
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001e0c ? 1 : 0);
		}

		// Token: 0x040007B1 RID: 1969
		internal const int f0000d5 = 2;

		// Token: 0x040007B2 RID: 1970
		internal bool f001e0c;
	}
}
