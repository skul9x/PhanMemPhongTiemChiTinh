using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x02000601 RID: 1537
	internal struct c000678
	{
		// Token: 0x06003AD4 RID: 15060 RVA: 0x0013A7CC File Offset: 0x001389CC
		internal c000678(ushort advanceWidth, short leftSideBearing)
		{
			this.f001d45 = advanceWidth;
			this.f001d46 = leftSideBearing;
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x0013A7DC File Offset: 0x001389DC
		internal void m000006(c0002f8 p0)
		{
			p0.m000991(this.f001d45);
			p0.m0000a7(this.f001d46);
		}

		// Token: 0x04002AAF RID: 10927
		internal ushort f001d45;

		// Token: 0x04002AB0 RID: 10928
		internal short f001d46;
	}
}
