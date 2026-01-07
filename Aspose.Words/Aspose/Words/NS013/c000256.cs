using System;
using System.IO;
using Aspose.Words.NS057;

namespace Aspose.Words.NS013
{
	// Token: 0x020001BA RID: 442
	internal class c000256
	{
		// Token: 0x06001042 RID: 4162 RVA: 0x0003D80C File Offset: 0x0003BA0C
		public MemoryStream m0007a7(Stream p0)
		{
			MemoryStream memoryStream = new MemoryStream();
			this.p0001b2.m0000c3();
			c000511 c = new c000511(memoryStream, this.p0001b2);
			c0001c3.m000646(p0, c);
			c.Close();
			return memoryStream;
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0003D848 File Offset: 0x0003BA48
		private c000509 p0001b2
		{
			get
			{
				if (this.f000b95 == null)
				{
					this.f000b95 = new c000509();
				}
				return this.f000b95;
			}
		}

		// Token: 0x04000EDE RID: 3806
		private c000509 f000b95;
	}
}
