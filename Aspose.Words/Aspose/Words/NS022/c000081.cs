using System;
using Aspose.Words.NS024;

namespace Aspose.Words.NS022
{
	// Token: 0x0200029F RID: 671
	internal class c000081
	{
		// Token: 0x06001711 RID: 5905 RVA: 0x000649F8 File Offset: 0x00062BF8
		internal c000081(byte[] modulusBytes, byte[] exponentBytes)
		{
			this.f000171 = new c000089(modulusBytes);
			this.f000172 = new c000089(exponentBytes);
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x00064A18 File Offset: 0x00062C18
		internal byte[] m00014c(byte[] p0)
		{
			c000089 c = new c000089(p0);
			c000089 c2 = c.m000180(this.f000172, this.f000171);
			byte[] result = c2.m00017b();
			c.m000064();
			c2.m000064();
			return result;
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x00064A54 File Offset: 0x00062C54
		internal c000089 p000041
		{
			get
			{
				return this.f000171;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x00064A5C File Offset: 0x00062C5C
		internal c000089 p000042
		{
			get
			{
				return this.f000172;
			}
		}

		// Token: 0x04001620 RID: 5664
		internal c000089 f000171;

		// Token: 0x04001621 RID: 5665
		internal c000089 f000172;
	}
}
