using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200048B RID: 1163
	internal sealed class c000502 : i000512
	{
		// Token: 0x060029C3 RID: 10691 RVA: 0x000EAE48 File Offset: 0x000E9048
		public c000502()
		{
			this.m0000c3();
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060029C5 RID: 10693 RVA: 0x000EAE64 File Offset: 0x000E9064
		public long p000158
		{
			get
			{
				return (long)((ulong)this.f001f1f);
			}
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x000EAE70 File Offset: 0x000E9070
		public void m0000c3()
		{
			this.f001f1f = 1U;
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x000EAE7C File Offset: 0x000E907C
		public void m000024(int p0)
		{
			uint num = this.f001f1f & 65535U;
			uint num2 = this.f001f1f >> 16;
			num = (num + (uint)(p0 & 255)) % c000502.f001f1e;
			num2 = (num + num2) % c000502.f001f1e;
			this.f001f1f = (num2 << 16) + num;
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x000EAEC8 File Offset: 0x000E90C8
		public void m000024(byte[] p0)
		{
			this.m000024(p0, 0, p0.Length);
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x000EAED8 File Offset: 0x000E90D8
		public void m000024(byte[] p0, int p1, int p2)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("buf");
			}
			if (p1 < 0 || p2 < 0 || p1 + p2 > p0.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			uint num = this.f001f1f & 65535U;
			uint num2 = this.f001f1f >> 16;
			while (p2 > 0)
			{
				int num3 = 3800;
				if (num3 > p2)
				{
					num3 = p2;
				}
				p2 -= num3;
				while (--num3 >= 0)
				{
					num += (uint)(p0[p1++] & byte.MaxValue);
					num2 += num;
				}
				num %= c000502.f001f1e;
				num2 %= c000502.f001f1e;
			}
			this.f001f1f = (num2 << 16 | num);
		}

		// Token: 0x0400217F RID: 8575
		private static readonly uint f001f1e = 65521U;

		// Token: 0x04002180 RID: 8576
		private uint f001f1f;
	}
}
