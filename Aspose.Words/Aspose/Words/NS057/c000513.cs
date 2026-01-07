using System;

namespace Aspose.Words.NS057
{
	// Token: 0x02000499 RID: 1177
	internal class c000513
	{
		// Token: 0x06002A89 RID: 10889 RVA: 0x000EEAD8 File Offset: 0x000ECCD8
		public void m000006(int p0)
		{
			if (this.f001848++ == c000513.f001845)
			{
				throw new InvalidOperationException("Window full");
			}
			this.f0017dd[this.f001847++] = (byte)p0;
			this.f001847 &= c000513.f001846;
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000EEB34 File Offset: 0x000ECD34
		private void m000d6c(int p0, int p1, int p2)
		{
			while (p1-- > 0)
			{
				this.f0017dd[this.f001847++] = this.f0017dd[p0++];
				this.f001847 &= c000513.f001846;
				p0 &= c000513.f001846;
			}
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000EEB8C File Offset: 0x000ECD8C
		public void m000d6d(int p0, int p1)
		{
			if ((this.f001848 += p0) > c000513.f001845)
			{
				throw new InvalidOperationException("Window full");
			}
			int num = this.f001847 - p1 & c000513.f001846;
			int num2 = c000513.f001845 - p0;
			if (num > num2 || this.f001847 >= num2)
			{
				this.m000d6c(num, p0, p1);
				return;
			}
			if (p0 <= p1)
			{
				Array.Copy(this.f0017dd, num, this.f0017dd, this.f001847, p0);
				this.f001847 += p0;
				return;
			}
			while (p0-- > 0)
			{
				this.f0017dd[this.f001847++] = this.f0017dd[num++];
			}
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000EEC44 File Offset: 0x000ECE44
		public int m000d6e(c000518 p0, int p1)
		{
			p1 = Math.Min(Math.Min(p1, c000513.f001845 - this.f001848), p0.p0003ac);
			int num = c000513.f001845 - this.f001847;
			int num2;
			if (p1 > num)
			{
				num2 = p0.m000d90(this.f0017dd, this.f001847, num);
				if (num2 == num)
				{
					num2 += p0.m000d90(this.f0017dd, 0, p1 - num);
				}
			}
			else
			{
				num2 = p0.m000d90(this.f0017dd, this.f001847, p1);
			}
			this.f001847 = (this.f001847 + num2 & c000513.f001846);
			this.f001848 += num2;
			return num2;
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x000EECE8 File Offset: 0x000ECEE8
		public void m000d6f(byte[] p0, int p1, int p2)
		{
			if (this.f001848 > 0)
			{
				throw new InvalidOperationException();
			}
			if (p2 > c000513.f001845)
			{
				p1 += p2 - c000513.f001845;
				p2 = c000513.f001845;
			}
			Array.Copy(p0, p1, this.f0017dd, 0, p2);
			this.f001847 = (p2 & c000513.f001846);
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x000EED3C File Offset: 0x000ECF3C
		public int m000d70()
		{
			return c000513.f001845 - this.f001848;
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x000EED4C File Offset: 0x000ECF4C
		public int m000d71()
		{
			return this.f001848;
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x000EED54 File Offset: 0x000ECF54
		public int m000d72(byte[] p0, int p1, int p2)
		{
			int num = this.f001847;
			if (p2 > this.f001848)
			{
				p2 = this.f001848;
			}
			else
			{
				num = (this.f001847 - this.f001848 + p2 & c000513.f001846);
			}
			int num2 = p2;
			int num3 = p2 - num;
			if (num3 > 0)
			{
				Array.Copy(this.f0017dd, c000513.f001845 - num3, p0, p1, num3);
				p1 += num3;
				p2 = num;
			}
			Array.Copy(this.f0017dd, num - p2, p0, p1, p2);
			this.f001848 -= num2;
			if (this.f001848 < 0)
			{
				throw new InvalidOperationException();
			}
			return num2;
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x000EEDE8 File Offset: 0x000ECFE8
		public void m0000c3()
		{
			this.f001848 = (this.f001847 = 0);
		}

		// Token: 0x04002234 RID: 8756
		private static int f001845 = 32768;

		// Token: 0x04002235 RID: 8757
		private static int f001846 = c000513.f001845 - 1;

		// Token: 0x04002236 RID: 8758
		private byte[] f0017dd = new byte[c000513.f001845];

		// Token: 0x04002237 RID: 8759
		private int f001847;

		// Token: 0x04002238 RID: 8760
		private int f001848;
	}
}
