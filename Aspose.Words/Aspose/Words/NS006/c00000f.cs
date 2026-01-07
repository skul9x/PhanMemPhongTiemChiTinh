using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS006
{
	// Token: 0x020000D0 RID: 208
	internal class c00000f
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x00021ED4 File Offset: 0x000200D4
		internal void m000022(byte[] p0)
		{
			for (int i = 0; i < 256; i++)
			{
				this.f00001a[i] = (byte)i;
			}
			this.f00001b = 0;
			this.f00001c = 0;
			byte b = 0;
			byte b2 = 0;
			for (int j = 0; j < 256; j++)
			{
				b2 = (byte)((int)(p0[(int)b] + this.f00001a[j] + b2) % 256);
				c00026d.m0007f3(ref this.f00001a[j], ref this.f00001a[(int)b2]);
				b = (byte)((int)(b + 1) % p0.Length);
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00021F5C File Offset: 0x0002015C
		internal void m000023(byte[] p0, int p1)
		{
			byte b = this.f00001b;
			byte b2 = this.f00001c;
			for (int i = 0; i < p1; i++)
			{
				b = (byte)((int)(b + 1) % 256);
				b2 = (byte)((int)(this.f00001a[(int)b] + b2) % 256);
				c00026d.m0007f3(ref this.f00001a[(int)b], ref this.f00001a[(int)b2]);
				byte b3 = (byte)((int)(this.f00001a[(int)b] + this.f00001a[(int)b2]) % 256);
				int num = i;
				p0[num] ^= this.f00001a[(int)b3];
			}
			this.f00001b = b;
			this.f00001c = b2;
		}

		// Token: 0x040007D3 RID: 2003
		private byte[] f00001a = new byte[256];

		// Token: 0x040007D4 RID: 2004
		private byte f00001b;

		// Token: 0x040007D5 RID: 2005
		private byte f00001c;
	}
}
