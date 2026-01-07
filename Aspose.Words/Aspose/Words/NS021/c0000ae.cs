using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS021
{
	// Token: 0x02000297 RID: 663
	internal class c0000ae : c0000a7
	{
		// Token: 0x060016C8 RID: 5832 RVA: 0x00063B94 File Offset: 0x00061D94
		internal c0000ae() : base(1)
		{
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00063BA0 File Offset: 0x00061DA0
		protected override object NewStructure(byte lastPXWordOffset)
		{
			return new c0000ae.c00020f(lastPXWordOffset);
		}

		// Token: 0x02000298 RID: 664
		private class c00020f : i0001ad
		{
			// Token: 0x060016CA RID: 5834 RVA: 0x00063BA8 File Offset: 0x00061DA8
			internal c00020f(byte wordOffset)
			{
				this.f000ad3 = wordOffset;
			}

			// Token: 0x060016CB RID: 5835 RVA: 0x00063BB8 File Offset: 0x00061DB8
			void i0001ad.m000006(BinaryWriter p0)
			{
				p0.Write(this.f000ad3);
			}

			// Token: 0x0400160E RID: 5646
			private readonly byte f000ad3;
		}
	}
}
