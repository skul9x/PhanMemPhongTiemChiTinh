using System;

namespace Aspose.Words.NS022
{
	// Token: 0x0200029E RID: 670
	internal class c00007a
	{
		// Token: 0x0600170F RID: 5903 RVA: 0x000649C8 File Offset: 0x00062BC8
		internal c00007a(byte[] modulus, byte[] exponent)
		{
			this.f000171 = modulus;
			this.f000172 = exponent;
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000649E0 File Offset: 0x00062BE0
		internal void m000123(byte[] p0, byte[] p1)
		{
			c000079.m00012f(this.f000171, this.f000172, p0, p1);
		}

		// Token: 0x0400161E RID: 5662
		private byte[] f000171;

		// Token: 0x0400161F RID: 5663
		private byte[] f000172;
	}
}
