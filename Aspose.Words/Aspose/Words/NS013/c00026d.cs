using System;
using System.Diagnostics;
using System.Text;

namespace Aspose.Words.NS013
{
	// Token: 0x020001BB RID: 443
	[DebuggerStepThrough]
	internal class c00026d
	{
		// Token: 0x06001044 RID: 4164 RVA: 0x0003D864 File Offset: 0x0003BA64
		private c00026d()
		{
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0003D86C File Offset: 0x0003BA6C
		public static bool m0007ef(char[] p0, char[] p1)
		{
			if (p0.Length != p1.Length)
			{
				return false;
			}
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] != p1[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0003D89C File Offset: 0x0003BA9C
		public static bool m0007ef(byte[] p0, byte[] p1)
		{
			if (p0.Length != p1.Length)
			{
				return false;
			}
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] != p1[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x0003D8CC File Offset: 0x0003BACC
		public static bool m0007ef(float[] p0, float[] p1)
		{
			if (p0.Length != p1.Length)
			{
				return false;
			}
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] != p1[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x0003D8FC File Offset: 0x0003BAFC
		public static string m0007f0(byte[] p0)
		{
			return c00026d.m0007f0(p0, 0, p0.Length);
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0003D908 File Offset: 0x0003BB08
		public static string m0007f0(byte[] p0, int p1, int p2)
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (p2 > 0)
			{
				stringBuilder.AppendFormat("{0:X2} ", p0[p1]);
				p1++;
				p2--;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0003D948 File Offset: 0x0003BB48
		public static int m000191(int[] p0, int p1, int p2, int p3)
		{
			p0.GetLowerBound(0);
			int i = p1;
			int num = p1 + p2 - 1;
			while (i <= num)
			{
				int num2 = i + num >> 1;
				int num3 = p0[num2];
				if (num3 == p3)
				{
					return num2;
				}
				if (num3 < p3)
				{
					i = num2 + 1;
				}
				else
				{
					num = num2 - 1;
				}
			}
			return ~i;
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0003D98C File Offset: 0x0003BB8C
		public static void m0007f1(byte[] p0, byte p1, int p2, int p3)
		{
			for (int i = 0; i < p3; i++)
			{
				p0[i + p2] = p1;
			}
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0003D9AC File Offset: 0x0003BBAC
		public static bool m0007f2(byte[] p0, byte[] p1, int p2)
		{
			for (int i = 0; i < p2; i++)
			{
				if (p0[i] != p1[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0003D9D0 File Offset: 0x0003BBD0
		public static void m0007f3(ref byte p0, ref byte p1)
		{
			byte b = p0;
			p0 = p1;
			p1 = b;
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0003D9E8 File Offset: 0x0003BBE8
		public static void m0007f4(char[] p0, char[] p1)
		{
			int num = Math.Min(p0.Length, p1.Length);
			for (int i = 0; i < num; i++)
			{
				if (p0[i] != p1[i])
				{
					throw new InvalidOperationException(string.Format(string.Intern("Array values are different at position 0x{0:X2}, 0x{1:X2}, 0x{2:X2}."), i, p0[i], p1[i]));
				}
			}
			if (p0.Length != p1.Length)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Array lengths are different: {0} and {1}."), p0.Length, p1.Length));
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0003DA74 File Offset: 0x0003BC74
		public static void m0007f4(byte[] p0, byte[] p1)
		{
			int num = Math.Min(p0.Length, p1.Length);
			for (int i = 0; i < num; i++)
			{
				if (p0[i] != p1[i])
				{
					throw new InvalidOperationException(string.Format(string.Intern("Array values are different at position 0x{0:X2}, 0x{1:X2}, 0x{2:X2}."), i, p0[i], p1[i]));
				}
			}
			if (p0.Length != p1.Length)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Array lengths are different: {0} and {1}."), p0.Length, p1.Length));
			}
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0003DB00 File Offset: 0x0003BD00
		public static void m0007f4(short[] p0, short[] p1)
		{
			int num = Math.Min(p0.Length, p1.Length);
			for (int i = 0; i < num; i++)
			{
				if (p0[i] != p1[i])
				{
					throw new InvalidOperationException(string.Format(string.Intern("Array values are different at position 0x{0:X2}, 0x{1:X2}, 0x{2:X2}."), i, p0[i], p1[i]));
				}
			}
			if (p0.Length != p1.Length)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Array lengths are different: {0} and {1}."), p0.Length, p1.Length));
			}
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0003DB8C File Offset: 0x0003BD8C
		public static void m0007f5(byte[] p0, byte[] p1)
		{
			if (p0.Length != p1.Length)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Array lengths are different: {0} and {1}."), p0.Length, p1.Length));
			}
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] != p1[i])
				{
					Console.WriteLine(string.Intern("Array values are different at position 0x{0:X2}, 0x{1:X2} 0x{2:X2}."), i, p0[i], p1[i]);
				}
			}
		}
	}
}
