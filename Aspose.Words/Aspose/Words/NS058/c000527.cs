using System;

namespace Aspose.Words.NS058
{
	// Token: 0x020004AF RID: 1199
	internal class c000527
	{
		// Token: 0x06002B2B RID: 11051 RVA: 0x000F3D4C File Offset: 0x000F1F4C
		public c000527()
		{
			this.m000da8(enum000523.f0018aa);
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x000F3DA0 File Offset: 0x000F1FA0
		public c000527(enum000523 encoding)
		{
			this.m000da8(encoding);
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06002B2D RID: 11053 RVA: 0x000F3DF4 File Offset: 0x000F1FF4
		public enum000523 p0003af
		{
			get
			{
				return this.f0018c1;
			}
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x000F3DFC File Offset: 0x000F1FFC
		private void m000da8(enum000523 p0)
		{
			this.f0018c1 = p0;
			switch (p0)
			{
			case enum000523.f0018a9:
				this.f0018b5 = 16;
				this.f0018b7 = 1;
				this.f0018b6 = 32773UL;
				this.f0018b8 = 0UL;
				this.f0018b9 = 0UL;
				this.f0018ba = 1;
				this.f0018bb = 1;
				goto IL_115;
			case enum000523.f0018ab:
				this.f0018b5 = 16;
				this.f0018b7 = 1;
				this.f0018b6 = 4129UL;
				this.f0018b8 = 65535UL;
				this.f0018b9 = 0UL;
				this.f0018ba = 0;
				this.f0018bb = 0;
				goto IL_115;
			case enum000523.f0018ac:
				this.f0018b5 = 16;
				this.f0018b7 = 1;
				this.f0018b6 = 4129UL;
				this.f0018b8 = 0UL;
				this.f0018b9 = 0UL;
				this.f0018ba = 1;
				this.f0018bb = 1;
				goto IL_115;
			}
			this.f0018b5 = 32;
			this.f0018b7 = 1;
			this.f0018b6 = 79764919UL;
			this.f0018b8 = (ulong)-1;
			this.f0018b9 = (ulong)-1;
			this.f0018ba = 1;
			this.f0018bb = 1;
			IL_115:
			this.f0018bc = ((1UL << this.f0018b5 - 1) - 1UL << 1 | 1UL);
			this.f0018bd = 1UL << this.f0018b5 - 1;
			this.m000dab();
			ulong num;
			if (this.f0018b7 == 0)
			{
				this.f0018bf = this.f0018b8;
				num = this.f0018b8;
				for (int i = 0; i < this.f0018b5; i++)
				{
					ulong num2 = num & this.f0018bd;
					num <<= 1;
					if (num2 != 0UL)
					{
						num ^= this.f0018b6;
					}
				}
				num &= this.f0018bc;
				this.f0018be = num;
				return;
			}
			this.f0018be = this.f0018b8;
			num = this.f0018b8;
			for (int i = 0; i < this.f0018b5; i++)
			{
				ulong num2 = num & 1UL;
				if (num2 != 0UL)
				{
					num ^= this.f0018b6;
				}
				num >>= 1;
				if (num2 != 0UL)
				{
					num |= this.f0018bd;
				}
			}
			this.f0018bf = num;
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x000F3FFC File Offset: 0x000F21FC
		public int m000da9(byte[] p0)
		{
			ulong num = this.f0018be;
			if (this.f0018ba != 0)
			{
				num = this.m000daa(num, this.f0018b5);
			}
			if (this.f0018ba == 0)
			{
				for (int i = 0; i < p0.Length; i++)
				{
					num = (num << 8 ^ this.f0018c0[(int)(checked((IntPtr)(unchecked((num >> this.f0018b5 - 8 & 255UL) ^ (ulong)p0[i]))))]);
				}
			}
			else
			{
				for (int j = 0; j < p0.Length; j++)
				{
					num = (num >> 8 ^ this.f0018c0[(int)(checked((IntPtr)((num & 255UL) ^ unchecked((ulong)p0[j]))))]);
				}
			}
			if ((this.f0018bb ^ this.f0018ba) != 0)
			{
				num = this.m000daa(num, this.f0018b5);
			}
			num ^= this.f0018b9;
			num &= this.f0018bc;
			return (int)num;
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000F40C0 File Offset: 0x000F22C0
		private ulong m000daa(ulong p0, int p1)
		{
			ulong num = 1UL;
			ulong num2 = 0UL;
			for (ulong num3 = 1UL << p1 - 1; num3 != 0UL; num3 >>= 1)
			{
				if ((p0 & num3) != 0UL)
				{
					num2 |= num;
				}
				num <<= 1;
			}
			return num2;
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x000F40F8 File Offset: 0x000F22F8
		private void m000dab()
		{
			for (int i = 0; i < 256; i++)
			{
				ulong num = (ulong)((long)i);
				if (this.f0018ba != 0)
				{
					num = this.m000daa(num, 8);
				}
				num <<= this.f0018b5 - 8;
				for (int j = 0; j < 8; j++)
				{
					ulong num2 = num & this.f0018bd;
					num <<= 1;
					if (num2 != 0UL)
					{
						num ^= this.f0018b6;
					}
				}
				if (this.f0018ba != 0)
				{
					num = this.m000daa(num, this.f0018b5);
				}
				num &= this.f0018bc;
				this.f0018c0[i] = num;
			}
		}

		// Token: 0x040022CB RID: 8907
		private int f0018b5 = 16;

		// Token: 0x040022CC RID: 8908
		private ulong f0018b6 = 4129UL;

		// Token: 0x040022CD RID: 8909
		private int f0018b7 = 1;

		// Token: 0x040022CE RID: 8910
		private ulong f0018b8 = 65535UL;

		// Token: 0x040022CF RID: 8911
		private ulong f0018b9;

		// Token: 0x040022D0 RID: 8912
		private int f0018ba;

		// Token: 0x040022D1 RID: 8913
		private int f0018bb;

		// Token: 0x040022D2 RID: 8914
		private ulong f0018bc;

		// Token: 0x040022D3 RID: 8915
		private ulong f0018bd;

		// Token: 0x040022D4 RID: 8916
		private ulong f0018be;

		// Token: 0x040022D5 RID: 8917
		private ulong f0018bf;

		// Token: 0x040022D6 RID: 8918
		private ulong[] f0018c0 = new ulong[256];

		// Token: 0x040022D7 RID: 8919
		private enum000523 f0018c1;
	}
}
