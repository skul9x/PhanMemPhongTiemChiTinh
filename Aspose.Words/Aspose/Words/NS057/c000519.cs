using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200049F RID: 1183
	internal class c000519
	{
		// Token: 0x06002AD1 RID: 10961 RVA: 0x000F0D94 File Offset: 0x000EEF94
		public bool m000d8b(c000518 p0)
		{
			for (;;)
			{
				switch (this.f00187a)
				{
				case 0:
					this.f001894 = p0.m000d8c(5);
					if (this.f001894 < 0)
					{
						return false;
					}
					this.f001894 += 257;
					p0.m000d8d(5);
					this.f00187a = 1;
					goto IL_5F;
				case 1:
					goto IL_5F;
				case 2:
					goto IL_B7;
				case 3:
					break;
				case 4:
					goto IL_1A4;
				case 5:
					goto IL_1EA;
				default:
					continue;
				}
				IL_139:
				while (this.f00189a < this.f001896)
				{
					int num = p0.m000d8c(3);
					if (num < 0)
					{
						return false;
					}
					p0.m000d8d(3);
					this.f001892[c000519.f001855[this.f00189a]] = (byte)num;
					this.f00189a++;
				}
				this.f001859 = new c000514(this.f001892);
				this.f001892 = null;
				this.f00189a = 0;
				this.f00187a = 4;
				IL_1A4:
				int num2;
				while (((num2 = this.f001859.m000d74(p0)) & -16) == 0)
				{
					this.f001893[this.f00189a++] = (this.f001899 = (byte)num2);
					if (this.f00189a == this.f001897)
					{
						return true;
					}
				}
				if (num2 < 0)
				{
					return false;
				}
				if (num2 >= 17)
				{
					this.f001899 = 0;
				}
				else if (this.f00189a == 0)
				{
					goto Block_10;
				}
				this.f001898 = num2 - 16;
				this.f00187a = 5;
				IL_1EA:
				int p = c000519.f001891[this.f001898];
				int num3 = p0.m000d8c(p);
				if (num3 < 0)
				{
					return false;
				}
				p0.m000d8d(p);
				num3 += c000519.f001890[this.f001898];
				if (this.f00189a + num3 > this.f001897)
				{
					goto Block_12;
				}
				while (num3-- > 0)
				{
					this.f001893[this.f00189a++] = this.f001899;
				}
				if (this.f00189a == this.f001897)
				{
					return true;
				}
				this.f00187a = 4;
				continue;
				IL_B7:
				this.f001896 = p0.m000d8c(4);
				if (this.f001896 < 0)
				{
					return false;
				}
				this.f001896 += 4;
				p0.m000d8d(4);
				this.f001892 = new byte[19];
				this.f00189a = 0;
				this.f00187a = 3;
				goto IL_139;
				IL_5F:
				this.f001895 = p0.m000d8c(5);
				if (this.f001895 < 0)
				{
					return false;
				}
				this.f001895++;
				p0.m000d8d(5);
				this.f001897 = this.f001894 + this.f001895;
				this.f001893 = new byte[this.f001897];
				this.f00187a = 2;
				goto IL_B7;
			}
			return false;
			Block_10:
			throw new InvalidOperationException();
			Block_12:
			throw new InvalidOperationException();
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000F1020 File Offset: 0x000EF220
		public c000514 m000d91()
		{
			byte[] array = new byte[this.f001894];
			Array.Copy(this.f001893, 0, array, 0, this.f001894);
			return new c000514(array);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000F1054 File Offset: 0x000EF254
		public c000514 m000d92()
		{
			byte[] array = new byte[this.f001895];
			Array.Copy(this.f001893, this.f001894, array, 0, this.f001895);
			return new c000514(array);
		}

		// Token: 0x04002281 RID: 8833
		private const int f00188a = 0;

		// Token: 0x04002282 RID: 8834
		private const int f00188b = 1;

		// Token: 0x04002283 RID: 8835
		private const int f00188c = 2;

		// Token: 0x04002284 RID: 8836
		private const int f00188d = 3;

		// Token: 0x04002285 RID: 8837
		private const int f00188e = 4;

		// Token: 0x04002286 RID: 8838
		private const int f00188f = 5;

		// Token: 0x04002287 RID: 8839
		private static readonly int[] f001890 = new int[]
		{
			3,
			3,
			11
		};

		// Token: 0x04002288 RID: 8840
		private static readonly int[] f001891 = new int[]
		{
			2,
			3,
			7
		};

		// Token: 0x04002289 RID: 8841
		private byte[] f001892;

		// Token: 0x0400228A RID: 8842
		private byte[] f001893;

		// Token: 0x0400228B RID: 8843
		private c000514 f001859;

		// Token: 0x0400228C RID: 8844
		private int f00187a;

		// Token: 0x0400228D RID: 8845
		private int f001894;

		// Token: 0x0400228E RID: 8846
		private int f001895;

		// Token: 0x0400228F RID: 8847
		private int f001896;

		// Token: 0x04002290 RID: 8848
		private int f001897;

		// Token: 0x04002291 RID: 8849
		private int f001898;

		// Token: 0x04002292 RID: 8850
		private byte f001899;

		// Token: 0x04002293 RID: 8851
		private int f00189a;

		// Token: 0x04002294 RID: 8852
		private static readonly int[] f001855 = new int[]
		{
			16,
			17,
			18,
			0,
			8,
			7,
			9,
			6,
			10,
			5,
			11,
			4,
			12,
			3,
			13,
			2,
			14,
			1,
			15
		};
	}
}
