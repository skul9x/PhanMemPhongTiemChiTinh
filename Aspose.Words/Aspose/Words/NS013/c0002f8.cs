using System;
using System.IO;

namespace Aspose.Words.NS013
{
	// Token: 0x020001CC RID: 460
	internal class c0002f8
	{
		// Token: 0x06001158 RID: 4440 RVA: 0x000410B8 File Offset: 0x0003F2B8
		private c0002f8()
		{
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x000410C0 File Offset: 0x0003F2C0
		public c0002f8(Stream stream)
		{
			this.f0000c2 = new BinaryWriter(stream);
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x000410D4 File Offset: 0x0003F2D4
		public Stream p000110
		{
			get
			{
				return this.f0000c2.BaseStream;
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x000410E4 File Offset: 0x0003F2E4
		public void m0000a9(int p0)
		{
			this.f0000c2.Write(c0001c3.m000636(p0));
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x000410F8 File Offset: 0x0003F2F8
		public void m000990(uint p0)
		{
			this.f0000c2.Write(c0001c3.m000637(p0));
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0004110C File Offset: 0x0003F30C
		public void m0000a7(short p0)
		{
			this.f0000c2.Write(c0001c3.m000638(p0));
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00041120 File Offset: 0x0003F320
		public void m000991(ushort p0)
		{
			this.f0000c2.Write(c0001c3.m000639(p0));
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00041134 File Offset: 0x0003F334
		public void m0000a5(byte p0)
		{
			this.f0000c2.Write(p0);
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00041144 File Offset: 0x0003F344
		public void m000992(byte[] p0, int p1, int p2)
		{
			this.f0000c2.Write(p0, p1, p2);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00041154 File Offset: 0x0003F354
		public void m00019d()
		{
			this.f0000c2.Flush();
		}

		// Token: 0x04000F60 RID: 3936
		private readonly BinaryWriter f0000c2;
	}
}
