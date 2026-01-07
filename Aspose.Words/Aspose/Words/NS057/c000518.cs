using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200049E RID: 1182
	internal class c000518
	{
		// Token: 0x06002AC5 RID: 10949 RVA: 0x000F0A34 File Offset: 0x000EEC34
		public int m000d8c(int p0)
		{
			if (this.f001889 < p0)
			{
				if (this.f001886 == this.f001887)
				{
					return -1;
				}
				this.f001888 |= (uint)((uint)((int)(this.f0017dd[this.f001886++] & byte.MaxValue) | (int)(this.f0017dd[this.f001886++] & byte.MaxValue) << 8) << this.f001889);
				this.f001889 += 16;
			}
			return (int)((ulong)this.f001888 & (ulong)((long)((1 << p0) - 1)));
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000F0AD4 File Offset: 0x000EECD4
		public void m000d8d(int p0)
		{
			this.f001888 >>= p0;
			this.f001889 -= p0;
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000F0AF8 File Offset: 0x000EECF8
		public int m000d8e(int p0)
		{
			int num = this.m000d8c(p0);
			if (num >= 0)
			{
				this.m000d8d(p0);
			}
			return num;
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x000F0B1C File Offset: 0x000EED1C
		public int p0003ab
		{
			get
			{
				return this.f001889;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x000F0B24 File Offset: 0x000EED24
		public int p0003ac
		{
			get
			{
				return this.f001887 - this.f001886 + (this.f001889 >> 3);
			}
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000F0B3C File Offset: 0x000EED3C
		public void m000d8f()
		{
			this.f001888 >>= (this.f001889 & 7);
			this.f001889 &= -8;
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06002ACB RID: 10955 RVA: 0x000F0B68 File Offset: 0x000EED68
		public bool p00039d
		{
			get
			{
				return this.f001886 == this.f001887;
			}
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000F0B78 File Offset: 0x000EED78
		public int m000d90(byte[] p0, int p1, int p2)
		{
			if (p2 < 0)
			{
				throw new ArgumentOutOfRangeException(string.Intern("length negative"));
			}
			if ((this.f001889 & 7) != 0)
			{
				throw new InvalidOperationException(string.Intern("Bit buffer is not aligned!"));
			}
			int num = 0;
			while (this.f001889 > 0 && p2 > 0)
			{
				p0[p1++] = (byte)this.f001888;
				this.f001888 >>= 8;
				this.f001889 -= 8;
				p2--;
				num++;
			}
			if (p2 == 0)
			{
				return num;
			}
			int num2 = this.f001887 - this.f001886;
			if (p2 > num2)
			{
				p2 = num2;
			}
			Array.Copy(this.f0017dd, this.f001886, p0, p1, p2);
			this.f001886 += p2;
			if ((this.f001886 - this.f001887 & 1) != 0)
			{
				this.f001888 = (uint)(this.f0017dd[this.f001886++] & byte.MaxValue);
				this.f001889 = 8;
			}
			return num + p2;
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000F0C78 File Offset: 0x000EEE78
		public void m0000c3()
		{
			this.f001888 = (uint)(this.f001886 = (this.f001887 = (this.f001889 = 0)));
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000F0CA8 File Offset: 0x000EEEA8
		public void m000d5a(byte[] p0, int p1, int p2)
		{
			if (this.f001886 < this.f001887)
			{
				throw new InvalidOperationException(string.Intern("Old input was not completely processed"));
			}
			int num = p1 + p2;
			if (0 > p1 || p1 > num || num > p0.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			if ((p2 & 1) != 0)
			{
				this.f001888 |= (uint)((uint)(p0[p1++] & byte.MaxValue) << this.f001889);
				this.f001889 += 8;
			}
			this.f0017dd = p0;
			this.f001886 = p1;
			this.f001887 = num;
		}

		// Token: 0x0400227C RID: 8828
		private byte[] f0017dd;

		// Token: 0x0400227D RID: 8829
		private int f001886;

		// Token: 0x0400227E RID: 8830
		private int f001887;

		// Token: 0x0400227F RID: 8831
		private uint f001888;

		// Token: 0x04002280 RID: 8832
		private int f001889;
	}
}
