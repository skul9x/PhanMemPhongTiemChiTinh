using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS021
{
	// Token: 0x02000296 RID: 662
	internal class c0000aa : i0001ad
	{
		// Token: 0x060016C6 RID: 5830 RVA: 0x00063B74 File Offset: 0x00061D74
		internal c0000aa(int pn)
		{
			this.f001e53 = pn;
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x00063B84 File Offset: 0x00061D84
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001e53);
		}

		// Token: 0x0400160C RID: 5644
		internal const int f0000d5 = 4;

		// Token: 0x0400160D RID: 5645
		internal int f001e53;
	}
}
