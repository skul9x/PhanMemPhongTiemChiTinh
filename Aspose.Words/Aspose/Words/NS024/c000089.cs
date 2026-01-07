using System;

namespace Aspose.Words.NS024
{
	// Token: 0x020002BD RID: 701
	internal class c000089
	{
		// Token: 0x0600187F RID: 6271 RVA: 0x00071D5C File Offset: 0x0006FF5C
		internal c000089()
		{
			this.f0001d8 = new uint[20];
			this.f0001d7 = 20U;
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x00071D84 File Offset: 0x0006FF84
		internal c000089(c000089.enum000205 sign, uint len)
		{
			this.f0001d8 = new uint[len];
			this.f0001d7 = len;
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x00071DA8 File Offset: 0x0006FFA8
		internal c000089(c000089 bi)
		{
			this.f0001d8 = (uint[])bi.f0001d8.Clone();
			this.f0001d7 = bi.f0001d7;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x00071DDC File Offset: 0x0006FFDC
		internal c000089(c000089 bi, uint len)
		{
			this.f0001d8 = new uint[len];
			for (uint num = 0U; num < bi.f0001d7; num += 1U)
			{
				this.f0001d8[(int)((UIntPtr)num)] = bi.f0001d8[(int)((UIntPtr)num)];
			}
			this.f0001d7 = bi.f0001d7;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00071E34 File Offset: 0x00070034
		internal c000089(byte[] inData)
		{
			this.f0001d7 = (uint)inData.Length >> 2;
			int num = inData.Length & 3;
			if (num != 0)
			{
				this.f0001d7 += 1U;
			}
			this.f0001d8 = new uint[this.f0001d7];
			int i = inData.Length - 1;
			int num2 = 0;
			while (i >= 3)
			{
				this.f0001d8[num2] = (uint)((int)inData[i - 3] << 24 | (int)inData[i - 2] << 16 | (int)inData[i - 1] << 8 | (int)inData[i]);
				i -= 4;
				num2++;
			}
			switch (num)
			{
			case 1:
				this.f0001d8[(int)((UIntPtr)(this.f0001d7 - 1U))] = (uint)inData[0];
				break;
			case 2:
				this.f0001d8[(int)((UIntPtr)(this.f0001d7 - 1U))] = (uint)((int)inData[0] << 8 | (int)inData[1]);
				break;
			case 3:
				this.f0001d8[(int)((UIntPtr)(this.f0001d7 - 1U))] = (uint)((int)inData[0] << 16 | (int)inData[1] << 8 | (int)inData[2]);
				break;
			}
			this.m00017d();
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00071F2C File Offset: 0x0007012C
		internal c000089(uint[] inData)
		{
			this.f0001d7 = (uint)inData.Length;
			this.f0001d8 = new uint[this.f0001d7];
			int i = (int)(this.f0001d7 - 1U);
			int num = 0;
			while (i >= 0)
			{
				this.f0001d8[num] = inData[i];
				i--;
				num++;
			}
			this.m00017d();
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x00071F8C File Offset: 0x0007018C
		internal c000089(uint ui)
		{
			this.f0001d8 = new uint[]
			{
				ui
			};
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00071FB8 File Offset: 0x000701B8
		internal c000089(ulong ul)
		{
			this.f0001d8 = new uint[]
			{
				(uint)ul,
				(uint)(ul >> 32)
			};
			this.f0001d7 = 2U;
			this.m00017d();
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x00072018 File Offset: 0x00070218
		public static implicit operator c000089(uint value)
		{
			return new c000089(value);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00072020 File Offset: 0x00070220
		public static implicit operator c000089(int value)
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			return new c000089((uint)value);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x00072038 File Offset: 0x00070238
		public static implicit operator c000089(ulong value)
		{
			return new c000089(value);
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x00072040 File Offset: 0x00070240
		internal static c000089 m000171(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("number");
			}
			int i = 0;
			int length = p0.Length;
			bool flag = false;
			c000089 c = new c000089(0U);
			if (p0[i] == '+')
			{
				i++;
			}
			else if (p0[i] == '-')
			{
				throw new ArgumentException(string.Intern("Operation would return a negative value"));
			}
			while (i < length)
			{
				char c2 = p0[i];
				if (c2 == '\0')
				{
					i = length;
				}
				else if (c2 >= '0' && c2 <= '9')
				{
					c = c * 10 + (int)(c2 - '0');
					flag = true;
				}
				else
				{
					if (char.IsWhiteSpace(c2))
					{
						for (i++; i < length; i++)
						{
							if (!char.IsWhiteSpace(p0[i]))
							{
								throw new FormatException();
							}
						}
						break;
					}
					throw new FormatException();
				}
				i++;
			}
			if (!flag)
			{
				throw new FormatException();
			}
			return c;
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00072124 File Offset: 0x00070324
		public static c000089 operator +(c000089 bi1, c000089 bi2)
		{
			if (bi1 == 0U)
			{
				return new c000089(bi2);
			}
			if (bi2 == 0U)
			{
				return new c000089(bi1);
			}
			return c000089.c000209.m0006db(bi1, bi2);
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00072150 File Offset: 0x00070350
		public static c000089 operator -(c000089 bi1, c000089 bi2)
		{
			if (bi2 == 0U)
			{
				return new c000089(bi1);
			}
			if (bi1 == 0U)
			{
				throw new ArithmeticException(string.Intern("Operation would return a negative value"));
			}
			switch (c000089.c000209.m00017c(bi1, bi2))
			{
			case c000089.enum000205.f000ac7:
				throw new ArithmeticException(string.Intern("Operation would return a negative value"));
			case c000089.enum000205.f000ac8:
				return 0;
			case c000089.enum000205.f000ac9:
				return c000089.c000209.m000172(bi1, bi2);
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000721CC File Offset: 0x000703CC
		public static int operator %(c000089 bi, int i)
		{
			if (i > 0)
			{
				return (int)c000089.c000209.m0006df(bi, (uint)i);
			}
			return (int)(-(int)c000089.c000209.m0006df(bi, (uint)(-(uint)i)));
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000721E4 File Offset: 0x000703E4
		public static uint operator %(c000089 bi, uint ui)
		{
			return c000089.c000209.m0006df(bi, ui);
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000721F0 File Offset: 0x000703F0
		public static c000089 operator %(c000089 bi1, c000089 bi2)
		{
			return c000089.c000209.m0006e2(bi1, bi2)[1];
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x000721FC File Offset: 0x000703FC
		public static c000089 operator /(c000089 bi, int i)
		{
			if (i > 0)
			{
				return c000089.c000209.m0006e0(bi, (uint)i);
			}
			throw new ArithmeticException(string.Intern("Operation would return a negative value"));
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x0007221C File Offset: 0x0007041C
		public static c000089 operator /(c000089 bi1, c000089 bi2)
		{
			return c000089.c000209.m0006e2(bi1, bi2)[0];
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00072228 File Offset: 0x00070428
		public static c000089 operator *(c000089 bi1, c000089 bi2)
		{
			if (bi1 == 0U || bi2 == 0U)
			{
				return 0;
			}
			if ((long)bi1.f0001d8.Length < (long)((ulong)bi1.f0001d7))
			{
				throw new IndexOutOfRangeException(string.Intern("bi1 out of range"));
			}
			if ((long)bi2.f0001d8.Length < (long)((ulong)bi2.f0001d7))
			{
				throw new IndexOutOfRangeException(string.Intern("bi2 out of range"));
			}
			c000089 c = new c000089(c000089.enum000205.f000ac9, bi1.f0001d7 + bi2.f0001d7);
			c000089.c000209.m000175(bi1.f0001d8, 0U, bi1.f0001d7, bi2.f0001d8, 0U, bi2.f0001d7, c.f0001d8, 0U);
			c.m00017d();
			return c;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x000722D8 File Offset: 0x000704D8
		public static c000089 operator *(c000089 bi, int i)
		{
			if (i < 0)
			{
				throw new ArithmeticException(string.Intern("Operation would return a negative value"));
			}
			if (i == 0)
			{
				return 0;
			}
			if (i == 1)
			{
				return new c000089(bi);
			}
			return c000089.c000209.m0006e5(bi, (uint)i);
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0007230C File Offset: 0x0007050C
		public static c000089 operator <<(c000089 bi1, int shiftVal)
		{
			return c000089.c000209.m0006e3(bi1, shiftVal);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00072318 File Offset: 0x00070518
		public static c000089 operator >>(c000089 bi1, int shiftVal)
		{
			return c000089.c000209.m0006e4(bi1, shiftVal);
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00072324 File Offset: 0x00070524
		internal static c000089 m000063(c000089 p0, c000089 p1)
		{
			return p0 + p1;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00072330 File Offset: 0x00070530
		internal static c000089 m000172(c000089 p0, c000089 p1)
		{
			return p0 - p1;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0007233C File Offset: 0x0007053C
		internal static int m000173(c000089 p0, int p1)
		{
			return p0 % p1;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00072348 File Offset: 0x00070548
		internal static uint m000173(c000089 p0, uint p1)
		{
			return p0 % p1;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x00072354 File Offset: 0x00070554
		internal static c000089 m000173(c000089 p0, c000089 p1)
		{
			return p0 % p1;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00072360 File Offset: 0x00070560
		internal static c000089 m000174(c000089 p0, int p1)
		{
			return p0 / p1;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0007236C File Offset: 0x0007056C
		internal static c000089 m000174(c000089 p0, c000089 p1)
		{
			return p0 / p1;
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00072378 File Offset: 0x00070578
		internal static c000089 m000175(c000089 p0, c000089 p1)
		{
			return p0 * p1;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00072384 File Offset: 0x00070584
		internal static c000089 m000175(c000089 p0, int p1)
		{
			return p0 * p1;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00072390 File Offset: 0x00070590
		internal int m000176()
		{
			this.m00017d();
			uint num = this.f0001d8[(int)((UIntPtr)(this.f0001d7 - 1U))];
			uint num2 = 2147483648U;
			uint num3 = 32U;
			while (num3 > 0U && (num & num2) == 0U)
			{
				num3 -= 1U;
				num2 >>= 1;
			}
			return (int)(num3 + (this.f0001d7 - 1U << 5));
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x000723E0 File Offset: 0x000705E0
		internal bool m000177(uint p0)
		{
			uint num = p0 >> 5;
			byte b = (byte)(p0 & 31U);
			uint num2 = 1U << (int)b;
			return (this.f0001d8[(int)((UIntPtr)num)] & num2) != 0U;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00072410 File Offset: 0x00070610
		internal bool m000177(int p0)
		{
			if (p0 < 0)
			{
				throw new IndexOutOfRangeException(string.Intern("bitNum out of range"));
			}
			uint num = (uint)p0 >> 5;
			byte b = (byte)(p0 & 31);
			uint num2 = 1U << (int)b;
			return (this.f0001d8[(int)((UIntPtr)num)] | num2) == this.f0001d8[(int)((UIntPtr)num)];
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0007245C File Offset: 0x0007065C
		internal void m000178(uint p0)
		{
			this.m000178(p0, true);
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00072468 File Offset: 0x00070668
		internal void m000179(uint p0)
		{
			this.m000178(p0, false);
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x00072474 File Offset: 0x00070674
		internal void m000178(uint p0, bool p1)
		{
			uint num = p0 >> 5;
			if (num < this.f0001d7)
			{
				uint num2 = 1U << (int)p0;
				if (p1)
				{
					this.f0001d8[(int)((UIntPtr)num)] |= num2;
					return;
				}
				this.f0001d8[(int)((UIntPtr)num)] &= ~num2;
			}
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x000724C4 File Offset: 0x000706C4
		internal int m00017a()
		{
			if (this == 0U)
			{
				return -1;
			}
			int num = 0;
			while (!this.m000177(num))
			{
				num++;
			}
			return num;
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x000724F0 File Offset: 0x000706F0
		internal byte[] m00017b()
		{
			if (this == 0U)
			{
				return new byte[1];
			}
			int num = this.m000176();
			int num2 = num >> 3;
			if ((num & 7) != 0)
			{
				num2++;
			}
			byte[] array = new byte[num2];
			int num3 = num2 & 3;
			if (num3 == 0)
			{
				num3 = 4;
			}
			int num4 = 0;
			for (int i = (int)(this.f0001d7 - 1U); i >= 0; i--)
			{
				uint num5 = this.f0001d8[i];
				for (int j = num3 - 1; j >= 0; j--)
				{
					array[num4 + j] = (byte)(num5 & 255U);
					num5 >>= 8;
				}
				num4 += num3;
				num3 = 4;
			}
			return array;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00072588 File Offset: 0x00070788
		public static bool operator ==(c000089 bi1, uint ui)
		{
			if (bi1.f0001d7 != 1U)
			{
				bi1.m00017d();
			}
			return bi1.f0001d7 == 1U && bi1.f0001d8[0] == ui;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x000725B0 File Offset: 0x000707B0
		public static bool operator !=(c000089 bi1, uint ui)
		{
			if (bi1.f0001d7 != 1U)
			{
				bi1.m00017d();
			}
			return bi1.f0001d7 != 1U || bi1.f0001d8[0] != ui;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x000725DC File Offset: 0x000707DC
		public static bool operator ==(c000089 bi1, c000089 bi2)
		{
			return bi1 == bi2 || (!(null == bi1) && !(null == bi2) && c000089.c000209.m00017c(bi1, bi2) == c000089.enum000205.f000ac8);
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00072604 File Offset: 0x00070804
		public static bool operator !=(c000089 bi1, c000089 bi2)
		{
			return bi1 != bi2 && (null == bi1 || null == bi2 || c000089.c000209.m00017c(bi1, bi2) != c000089.enum000205.f000ac8);
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x00072630 File Offset: 0x00070830
		public static bool operator >(c000089 bi1, c000089 bi2)
		{
			return c000089.c000209.m00017c(bi1, bi2) > c000089.enum000205.f000ac8;
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x0007263C File Offset: 0x0007083C
		public static bool operator <(c000089 bi1, c000089 bi2)
		{
			return c000089.c000209.m00017c(bi1, bi2) < c000089.enum000205.f000ac8;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x00072648 File Offset: 0x00070848
		public static bool operator >=(c000089 bi1, c000089 bi2)
		{
			return c000089.c000209.m00017c(bi1, bi2) >= c000089.enum000205.f000ac8;
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x00072658 File Offset: 0x00070858
		public static bool operator <=(c000089 bi1, c000089 bi2)
		{
			return c000089.c000209.m00017c(bi1, bi2) <= c000089.enum000205.f000ac8;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x00072668 File Offset: 0x00070868
		internal c000089.enum000205 m00017c(c000089 p0)
		{
			return c000089.c000209.m00017c(this, p0);
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x00072674 File Offset: 0x00070874
		internal string ToString(uint radix)
		{
			return this.ToString(radix, "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ");
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00072684 File Offset: 0x00070884
		internal string ToString(uint radix, string characterSet)
		{
			if ((long)characterSet.Length < (long)((ulong)radix))
			{
				throw new ArgumentException(string.Intern("charSet length less than radix"), "characterSet");
			}
			if (radix == 1U)
			{
				throw new ArgumentException(string.Intern("There is no such thing as radix one notation"), "radix");
			}
			if (this == 0U)
			{
				return "0";
			}
			if (this == 1U)
			{
				return "1";
			}
			string text = "";
			c000089 c = new c000089(this);
			while (c != 0U)
			{
				uint index = c000089.c000209.m0006de(c, radix);
				text = characterSet[(int)index] + text;
			}
			return text;
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x00072720 File Offset: 0x00070920
		private void m00017d()
		{
			while (this.f0001d7 > 0U && this.f0001d8[(int)((UIntPtr)(this.f0001d7 - 1U))] == 0U)
			{
				this.f0001d7 -= 1U;
			}
			if (this.f0001d7 == 0U)
			{
				this.f0001d7 += 1U;
			}
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x00072770 File Offset: 0x00070970
		internal void m000064()
		{
			int num = 0;
			while ((long)num < (long)((ulong)this.f0001d7))
			{
				this.f0001d8[num] = 0U;
				num++;
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0007279C File Offset: 0x0007099C
		public override int GetHashCode()
		{
			uint num = 0U;
			for (uint num2 = 0U; num2 < this.f0001d7; num2 += 1U)
			{
				num ^= this.f0001d8[(int)((UIntPtr)num2)];
			}
			return (int)num;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x000727CC File Offset: 0x000709CC
		public override string ToString()
		{
			return this.ToString(10U);
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x000727D8 File Offset: 0x000709D8
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			if (o is int)
			{
				return (int)o >= 0 && this == (uint)o;
			}
			return c000089.c000209.m00017c(this, (c000089)o) == c000089.enum000205.f000ac8;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00072810 File Offset: 0x00070A10
		internal c000089 m00017e(c000089 p0)
		{
			return c000089.c000209.m0006e8(this, p0);
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0007281C File Offset: 0x00070A1C
		internal c000089 m00017f(c000089 p0)
		{
			return c000089.c000209.m0006e9(this, p0);
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x00072828 File Offset: 0x00070A28
		internal c000089 m000180(c000089 p0, c000089 p1)
		{
			c000089.c000207 c = new c000089.c000207(p1);
			return c.m0006d8(this, p0);
		}

		// Token: 0x04001778 RID: 6008
		private const uint f0001d5 = 20U;

		// Token: 0x04001779 RID: 6009
		private const string f0001d6 = "Operation would return a negative value";

		// Token: 0x0400177A RID: 6010
		private uint f0001d7 = 1U;

		// Token: 0x0400177B RID: 6011
		private uint[] f0001d8;

		// Token: 0x0400177C RID: 6012
		internal static readonly uint[] f0001d9 = new uint[]
		{
			2U,
			3U,
			5U,
			7U,
			11U,
			13U,
			17U,
			19U,
			23U,
			29U,
			31U,
			37U,
			41U,
			43U,
			47U,
			53U,
			59U,
			61U,
			67U,
			71U,
			73U,
			79U,
			83U,
			89U,
			97U,
			101U,
			103U,
			107U,
			109U,
			113U,
			127U,
			131U,
			137U,
			139U,
			149U,
			151U,
			157U,
			163U,
			167U,
			173U,
			179U,
			181U,
			191U,
			193U,
			197U,
			199U,
			211U,
			223U,
			227U,
			229U,
			233U,
			239U,
			241U,
			251U,
			257U,
			263U,
			269U,
			271U,
			277U,
			281U,
			283U,
			293U,
			307U,
			311U,
			313U,
			317U,
			331U,
			337U,
			347U,
			349U,
			353U,
			359U,
			367U,
			373U,
			379U,
			383U,
			389U,
			397U,
			401U,
			409U,
			419U,
			421U,
			431U,
			433U,
			439U,
			443U,
			449U,
			457U,
			461U,
			463U,
			467U,
			479U,
			487U,
			491U,
			499U,
			503U,
			509U,
			521U,
			523U,
			541U,
			547U,
			557U,
			563U,
			569U,
			571U,
			577U,
			587U,
			593U,
			599U,
			601U,
			607U,
			613U,
			617U,
			619U,
			631U,
			641U,
			643U,
			647U,
			653U,
			659U,
			661U,
			673U,
			677U,
			683U,
			691U,
			701U,
			709U,
			719U,
			727U,
			733U,
			739U,
			743U,
			751U,
			757U,
			761U,
			769U,
			773U,
			787U,
			797U,
			809U,
			811U,
			821U,
			823U,
			827U,
			829U,
			839U,
			853U,
			857U,
			859U,
			863U,
			877U,
			881U,
			883U,
			887U,
			907U,
			911U,
			919U,
			929U,
			937U,
			941U,
			947U,
			953U,
			967U,
			971U,
			977U,
			983U,
			991U,
			997U,
			1009U,
			1013U,
			1019U,
			1021U,
			1031U,
			1033U,
			1039U,
			1049U,
			1051U,
			1061U,
			1063U,
			1069U,
			1087U,
			1091U,
			1093U,
			1097U,
			1103U,
			1109U,
			1117U,
			1123U,
			1129U,
			1151U,
			1153U,
			1163U,
			1171U,
			1181U,
			1187U,
			1193U,
			1201U,
			1213U,
			1217U,
			1223U,
			1229U,
			1231U,
			1237U,
			1249U,
			1259U,
			1277U,
			1279U,
			1283U,
			1289U,
			1291U,
			1297U,
			1301U,
			1303U,
			1307U,
			1319U,
			1321U,
			1327U,
			1361U,
			1367U,
			1373U,
			1381U,
			1399U,
			1409U,
			1423U,
			1427U,
			1429U,
			1433U,
			1439U,
			1447U,
			1451U,
			1453U,
			1459U,
			1471U,
			1481U,
			1483U,
			1487U,
			1489U,
			1493U,
			1499U,
			1511U,
			1523U,
			1531U,
			1543U,
			1549U,
			1553U,
			1559U,
			1567U,
			1571U,
			1579U,
			1583U,
			1597U,
			1601U,
			1607U,
			1609U,
			1613U,
			1619U,
			1621U,
			1627U,
			1637U,
			1657U,
			1663U,
			1667U,
			1669U,
			1693U,
			1697U,
			1699U,
			1709U,
			1721U,
			1723U,
			1733U,
			1741U,
			1747U,
			1753U,
			1759U,
			1777U,
			1783U,
			1787U,
			1789U,
			1801U,
			1811U,
			1823U,
			1831U,
			1847U,
			1861U,
			1867U,
			1871U,
			1873U,
			1877U,
			1879U,
			1889U,
			1901U,
			1907U,
			1913U,
			1931U,
			1933U,
			1949U,
			1951U,
			1973U,
			1979U,
			1987U,
			1993U,
			1997U,
			1999U,
			2003U,
			2011U,
			2017U,
			2027U,
			2029U,
			2039U,
			2053U,
			2063U,
			2069U,
			2081U,
			2083U,
			2087U,
			2089U,
			2099U,
			2111U,
			2113U,
			2129U,
			2131U,
			2137U,
			2141U,
			2143U,
			2153U,
			2161U,
			2179U,
			2203U,
			2207U,
			2213U,
			2221U,
			2237U,
			2239U,
			2243U,
			2251U,
			2267U,
			2269U,
			2273U,
			2281U,
			2287U,
			2293U,
			2297U,
			2309U,
			2311U,
			2333U,
			2339U,
			2341U,
			2347U,
			2351U,
			2357U,
			2371U,
			2377U,
			2381U,
			2383U,
			2389U,
			2393U,
			2399U,
			2411U,
			2417U,
			2423U,
			2437U,
			2441U,
			2447U,
			2459U,
			2467U,
			2473U,
			2477U,
			2503U,
			2521U,
			2531U,
			2539U,
			2543U,
			2549U,
			2551U,
			2557U,
			2579U,
			2591U,
			2593U,
			2609U,
			2617U,
			2621U,
			2633U,
			2647U,
			2657U,
			2659U,
			2663U,
			2671U,
			2677U,
			2683U,
			2687U,
			2689U,
			2693U,
			2699U,
			2707U,
			2711U,
			2713U,
			2719U,
			2729U,
			2731U,
			2741U,
			2749U,
			2753U,
			2767U,
			2777U,
			2789U,
			2791U,
			2797U,
			2801U,
			2803U,
			2819U,
			2833U,
			2837U,
			2843U,
			2851U,
			2857U,
			2861U,
			2879U,
			2887U,
			2897U,
			2903U,
			2909U,
			2917U,
			2927U,
			2939U,
			2953U,
			2957U,
			2963U,
			2969U,
			2971U,
			2999U,
			3001U,
			3011U,
			3019U,
			3023U,
			3037U,
			3041U,
			3049U,
			3061U,
			3067U,
			3079U,
			3083U,
			3089U,
			3109U,
			3119U,
			3121U,
			3137U,
			3163U,
			3167U,
			3169U,
			3181U,
			3187U,
			3191U,
			3203U,
			3209U,
			3217U,
			3221U,
			3229U,
			3251U,
			3253U,
			3257U,
			3259U,
			3271U,
			3299U,
			3301U,
			3307U,
			3313U,
			3319U,
			3323U,
			3329U,
			3331U,
			3343U,
			3347U,
			3359U,
			3361U,
			3371U,
			3373U,
			3389U,
			3391U,
			3407U,
			3413U,
			3433U,
			3449U,
			3457U,
			3461U,
			3463U,
			3467U,
			3469U,
			3491U,
			3499U,
			3511U,
			3517U,
			3527U,
			3529U,
			3533U,
			3539U,
			3541U,
			3547U,
			3557U,
			3559U,
			3571U,
			3581U,
			3583U,
			3593U,
			3607U,
			3613U,
			3617U,
			3623U,
			3631U,
			3637U,
			3643U,
			3659U,
			3671U,
			3673U,
			3677U,
			3691U,
			3697U,
			3701U,
			3709U,
			3719U,
			3727U,
			3733U,
			3739U,
			3761U,
			3767U,
			3769U,
			3779U,
			3793U,
			3797U,
			3803U,
			3821U,
			3823U,
			3833U,
			3847U,
			3851U,
			3853U,
			3863U,
			3877U,
			3881U,
			3889U,
			3907U,
			3911U,
			3917U,
			3919U,
			3923U,
			3929U,
			3931U,
			3943U,
			3947U,
			3967U,
			3989U,
			4001U,
			4003U,
			4007U,
			4013U,
			4019U,
			4021U,
			4027U,
			4049U,
			4051U,
			4057U,
			4073U,
			4079U,
			4091U,
			4093U,
			4099U,
			4111U,
			4127U,
			4129U,
			4133U,
			4139U,
			4153U,
			4157U,
			4159U,
			4177U,
			4201U,
			4211U,
			4217U,
			4219U,
			4229U,
			4231U,
			4241U,
			4243U,
			4253U,
			4259U,
			4261U,
			4271U,
			4273U,
			4283U,
			4289U,
			4297U,
			4327U,
			4337U,
			4339U,
			4349U,
			4357U,
			4363U,
			4373U,
			4391U,
			4397U,
			4409U,
			4421U,
			4423U,
			4441U,
			4447U,
			4451U,
			4457U,
			4463U,
			4481U,
			4483U,
			4493U,
			4507U,
			4513U,
			4517U,
			4519U,
			4523U,
			4547U,
			4549U,
			4561U,
			4567U,
			4583U,
			4591U,
			4597U,
			4603U,
			4621U,
			4637U,
			4639U,
			4643U,
			4649U,
			4651U,
			4657U,
			4663U,
			4673U,
			4679U,
			4691U,
			4703U,
			4721U,
			4723U,
			4729U,
			4733U,
			4751U,
			4759U,
			4783U,
			4787U,
			4789U,
			4793U,
			4799U,
			4801U,
			4813U,
			4817U,
			4831U,
			4861U,
			4871U,
			4877U,
			4889U,
			4903U,
			4909U,
			4919U,
			4931U,
			4933U,
			4937U,
			4943U,
			4951U,
			4957U,
			4967U,
			4969U,
			4973U,
			4987U,
			4993U,
			4999U,
			5003U,
			5009U,
			5011U,
			5021U,
			5023U,
			5039U,
			5051U,
			5059U,
			5077U,
			5081U,
			5087U,
			5099U,
			5101U,
			5107U,
			5113U,
			5119U,
			5147U,
			5153U,
			5167U,
			5171U,
			5179U,
			5189U,
			5197U,
			5209U,
			5227U,
			5231U,
			5233U,
			5237U,
			5261U,
			5273U,
			5279U,
			5281U,
			5297U,
			5303U,
			5309U,
			5323U,
			5333U,
			5347U,
			5351U,
			5381U,
			5387U,
			5393U,
			5399U,
			5407U,
			5413U,
			5417U,
			5419U,
			5431U,
			5437U,
			5441U,
			5443U,
			5449U,
			5471U,
			5477U,
			5479U,
			5483U,
			5501U,
			5503U,
			5507U,
			5519U,
			5521U,
			5527U,
			5531U,
			5557U,
			5563U,
			5569U,
			5573U,
			5581U,
			5591U,
			5623U,
			5639U,
			5641U,
			5647U,
			5651U,
			5653U,
			5657U,
			5659U,
			5669U,
			5683U,
			5689U,
			5693U,
			5701U,
			5711U,
			5717U,
			5737U,
			5741U,
			5743U,
			5749U,
			5779U,
			5783U,
			5791U,
			5801U,
			5807U,
			5813U,
			5821U,
			5827U,
			5839U,
			5843U,
			5849U,
			5851U,
			5857U,
			5861U,
			5867U,
			5869U,
			5879U,
			5881U,
			5897U,
			5903U,
			5923U,
			5927U,
			5939U,
			5953U,
			5981U,
			5987U
		};

		// Token: 0x020002BE RID: 702
		internal class c000207
		{
			// Token: 0x060018BB RID: 6331 RVA: 0x00072844 File Offset: 0x00070A44
			internal c000207(c000089 modulus)
			{
				this.f000acb = modulus;
				uint num = this.f000acb.f0001d7 << 1;
				this.f000acc = new c000089(c000089.enum000205.f000ac9, num + 1U);
				this.f000acc.f0001d8[(int)((UIntPtr)num)] = 1U;
				this.f000acc /= this.f000acb;
			}

			// Token: 0x060018BC RID: 6332 RVA: 0x000728A4 File Offset: 0x00070AA4
			internal void m0006d6(c000089 p0)
			{
				c000089 c = this.f000acb;
				uint f0001d = c.f0001d7;
				uint num = f0001d + 1U;
				uint num2 = f0001d - 1U;
				if (p0.f0001d7 < f0001d)
				{
					return;
				}
				if ((long)p0.f0001d8.Length < (long)((ulong)p0.f0001d7))
				{
					throw new IndexOutOfRangeException("x out of range");
				}
				c000089 c2 = new c000089(c000089.enum000205.f000ac9, p0.f0001d7 - num2 + this.f000acc.f0001d7);
				c000089.c000209.m000175(p0.f0001d8, num2, p0.f0001d7 - num2, this.f000acc.f0001d8, 0U, this.f000acc.f0001d7, c2.f0001d8, 0U);
				uint f0001d2 = (p0.f0001d7 > num) ? num : p0.f0001d7;
				p0.f0001d7 = f0001d2;
				p0.m00017d();
				c000089 c3 = new c000089(c000089.enum000205.f000ac9, num);
				c000089.c000209.m0006e6(c2.f0001d8, (int)num, (int)(c2.f0001d7 - num), c.f0001d8, 0, (int)c.f0001d7, c3.f0001d8, 0, (int)num);
				c3.m00017d();
				if (c3 <= p0)
				{
					c000089.c000209.m0006dc(p0, c3);
				}
				else
				{
					c000089 c4 = new c000089(c000089.enum000205.f000ac9, num + 1U);
					c4.f0001d8[(int)((UIntPtr)num)] = 1U;
					c000089.c000209.m0006dc(c4, c3);
					c000089.c000209.m0006dd(p0, c4);
				}
				while (p0 >= c)
				{
					c000089.c000209.m0006dc(p0, c);
				}
			}

			// Token: 0x060018BD RID: 6333 RVA: 0x000729E8 File Offset: 0x00070BE8
			internal c000089 m000175(c000089 p0, c000089 p1)
			{
				if (p0 == 0U || p1 == 0U)
				{
					return 0;
				}
				if (p0.f0001d7 >= this.f000acb.f0001d7 << 1)
				{
					p0 %= this.f000acb;
				}
				if (p1.f0001d7 >= this.f000acb.f0001d7 << 1)
				{
					p1 %= this.f000acb;
				}
				if (p0.f0001d7 >= this.f000acb.f0001d7)
				{
					this.m0006d6(p0);
				}
				if (p1.f0001d7 >= this.f000acb.f0001d7)
				{
					this.m0006d6(p1);
				}
				c000089 c = new c000089(p0 * p1);
				this.m0006d6(c);
				return c;
			}

			// Token: 0x060018BE RID: 6334 RVA: 0x00072AA0 File Offset: 0x00070CA0
			internal c000089 m0006d7(c000089 p0, c000089 p1)
			{
				c000089.enum000205 @enum = c000089.c000209.m00017c(p0, p1);
				c000089 c;
				switch (@enum)
				{
				case c000089.enum000205.f000ac7:
					c = p1 - p0;
					break;
				case c000089.enum000205.f000ac8:
					return 0;
				case c000089.enum000205.f000ac9:
					c = p0 - p1;
					break;
				default:
					throw new InvalidOperationException();
				}
				if (c >= this.f000acb)
				{
					if (c.f0001d7 >= this.f000acb.f0001d7 << 1)
					{
						c %= this.f000acb;
					}
					else
					{
						this.m0006d6(c);
					}
				}
				if (@enum == c000089.enum000205.f000ac7)
				{
					c = this.f000acb - c;
				}
				return c;
			}

			// Token: 0x060018BF RID: 6335 RVA: 0x00072B3C File Offset: 0x00070D3C
			internal c000089 m0006d8(c000089 p0, c000089 p1)
			{
				if ((this.f000acb.f0001d8[0] & 1U) == 1U)
				{
					return this.m0006da(p0, p1);
				}
				return this.m0006d9(p0, p1);
			}

			// Token: 0x060018C0 RID: 6336 RVA: 0x00072B64 File Offset: 0x00070D64
			internal c000089 m0006d9(c000089 p0, c000089 p1)
			{
				c000089 c = new c000089(1, this.f000acb.f0001d7 << 1);
				c000089 c2 = new c000089(p0 % this.f000acb, this.f000acb.f0001d7 << 1);
				uint num = (uint)p1.m000176();
				uint[] array = new uint[this.f000acb.f0001d7 << 1];
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					if (p1.m000177(num2))
					{
						Array.Clear(array, 0, array.Length);
						c000089.c000209.m000175(c.f0001d8, 0U, c.f0001d7, c2.f0001d8, 0U, c2.f0001d7, array, 0U);
						c.f0001d7 += c2.f0001d7;
						uint[] f0001d = array;
						array = c.f0001d8;
						c.f0001d8 = f0001d;
						this.m0006d6(c);
					}
					c000089.c000209.m0006e7(c2, ref array);
					this.m0006d6(c2);
					if (c2 == 1U)
					{
						return c;
					}
				}
				return c;
			}

			// Token: 0x060018C1 RID: 6337 RVA: 0x00072C58 File Offset: 0x00070E58
			private c000089 m0006da(c000089 p0, c000089 p1)
			{
				c000089 c = new c000089(c000089.c00020a.m0006eb(1, this.f000acb), this.f000acb.f0001d7 << 1);
				c000089 c2 = new c000089(c000089.c00020a.m0006eb(p0, this.f000acb), this.f000acb.f0001d7 << 1);
				uint p2 = c000089.c00020a.m0006ea(this.f000acb.f0001d8[0]);
				uint num = (uint)p1.m000176();
				uint[] array = new uint[this.f000acb.f0001d7 << 1];
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					if (p1.m000177(num2))
					{
						Array.Clear(array, 0, array.Length);
						c000089.c000209.m000175(c.f0001d8, 0U, c.f0001d7, c2.f0001d8, 0U, c2.f0001d7, array, 0U);
						c.f0001d7 += c2.f0001d7;
						uint[] f0001d = array;
						array = c.f0001d8;
						c.f0001d8 = f0001d;
						c000089.c00020a.m0006ec(c, this.f000acb, p2);
					}
					c000089.c000209.m0006e7(c2, ref array);
					c000089.c00020a.m0006ec(c2, this.f000acb, p2);
				}
				c000089.c00020a.m0006ec(c, this.f000acb, p2);
				return c;
			}

			// Token: 0x060018C2 RID: 6338 RVA: 0x00072D80 File Offset: 0x00070F80
			internal c000089 m0006d8(uint p0, c000089 p1)
			{
				if ((this.f000acb.f0001d8[0] & 1U) == 1U)
				{
					return this.m0006da(p0, p1);
				}
				return this.m0006d9(p0, p1);
			}

			// Token: 0x060018C3 RID: 6339 RVA: 0x00072DA8 File Offset: 0x00070FA8
			private c000089 m0006da(uint p0, c000089 p1)
			{
				p1.m00017d();
				uint[] array = new uint[this.f000acb.f0001d7 << 2];
				c000089 c = c000089.c00020a.m0006eb(p0, this.f000acb);
				c = new c000089(c, this.f000acb.f0001d7 << 2);
				uint p2 = c000089.c00020a.m0006ea(this.f000acb.f0001d8[0]);
				uint p3 = (uint)(p1.m000176() - 2);
				do
				{
					c000089.c000209.m0006e7(c, ref array);
					c = c000089.c00020a.m0006ec(c, this.f000acb, p2);
					if (p1.m000177(p3))
					{
						uint[] f0001d = c.f0001d8;
						uint num = 0U;
						ulong num2 = 0UL;
						do
						{
							num2 += (ulong)f0001d[(int)((UIntPtr)num)] * (ulong)p0;
							f0001d[(int)((UIntPtr)num)] = (uint)num2;
							num2 >>= 32;
						}
						while ((num += 1U) < c.f0001d7);
						if (c.f0001d7 < this.f000acb.f0001d7)
						{
							if (num2 != 0UL)
							{
								f0001d[(int)((UIntPtr)num)] = (uint)num2;
								c.f0001d7 += 1U;
								while (c >= this.f000acb)
								{
									c000089.c000209.m0006dc(c, this.f000acb);
								}
							}
						}
						else if (num2 != 0UL)
						{
							uint num3 = (uint)num2;
							uint num4;
							if (this.f000acb.f0001d8[(int)((UIntPtr)(this.f000acb.f0001d7 - 1U))] < 4294967295U)
							{
								num4 = (uint)(((ulong)num3 << 32 | (ulong)f0001d[(int)((UIntPtr)(num - 1U))]) / (ulong)(this.f000acb.f0001d8[(int)((UIntPtr)(this.f000acb.f0001d7 - 1U))] + 1U));
							}
							else
							{
								num4 = (uint)(((ulong)num3 << 32 | (ulong)f0001d[(int)((UIntPtr)(num - 1U))]) / (ulong)this.f000acb.f0001d8[(int)((UIntPtr)(this.f000acb.f0001d7 - 1U))]);
							}
							num = 0U;
							num2 = 0UL;
							do
							{
								num2 += (ulong)this.f000acb.f0001d8[(int)((UIntPtr)num)] * (ulong)num4;
								uint num5 = f0001d[(int)((UIntPtr)num)];
								f0001d[(int)((UIntPtr)num)] -= (uint)num2;
								num2 >>= 32;
								if (f0001d[(int)((UIntPtr)num)] > num5)
								{
									num2 += 1UL;
								}
								num += 1U;
							}
							while (num < c.f0001d7);
							num3 -= (uint)num2;
							if (num3 != 0U)
							{
								uint num6 = 0U;
								uint num7 = 0U;
								uint[] f0001d2 = this.f000acb.f0001d8;
								do
								{
									uint num8 = f0001d2[(int)((UIntPtr)num7)];
									if ((num8 += num6) < num6 | (f0001d[(int)((UIntPtr)num7)] -= num8) > ~num8)
									{
										num6 = 1U;
									}
									else
									{
										num6 = 0U;
									}
									num7 += 1U;
								}
								while (num7 < c.f0001d7);
								num3 -= num6;
							}
							while (c >= this.f000acb)
							{
								c000089.c000209.m0006dc(c, this.f000acb);
							}
						}
						else
						{
							while (c >= this.f000acb)
							{
								c000089.c000209.m0006dc(c, this.f000acb);
							}
						}
					}
				}
				while (p3-- > 0U);
				return c000089.c00020a.m0006ec(c, this.f000acb, p2);
			}

			// Token: 0x060018C4 RID: 6340 RVA: 0x00073074 File Offset: 0x00071274
			private c000089 m0006d9(uint p0, c000089 p1)
			{
				p1.m00017d();
				uint[] array = new uint[this.f000acb.f0001d7 << 2];
				c000089 c = new c000089(p0, this.f000acb.f0001d7 << 2);
				uint p2 = (uint)(p1.m000176() - 2);
				do
				{
					c000089.c000209.m0006e7(c, ref array);
					if (c.f0001d7 >= this.f000acb.f0001d7)
					{
						this.m0006d6(c);
					}
					if (p1.m000177(p2))
					{
						uint[] f0001d = c.f0001d8;
						uint num = 0U;
						ulong num2 = 0UL;
						do
						{
							num2 += (ulong)f0001d[(int)((UIntPtr)num)] * (ulong)p0;
							f0001d[(int)((UIntPtr)num)] = (uint)num2;
							num2 >>= 32;
						}
						while ((num += 1U) < c.f0001d7);
						if (c.f0001d7 < this.f000acb.f0001d7)
						{
							if (num2 != 0UL)
							{
								f0001d[(int)((UIntPtr)num)] = (uint)num2;
								c.f0001d7 += 1U;
								while (c >= this.f000acb)
								{
									c000089.c000209.m0006dc(c, this.f000acb);
								}
							}
						}
						else if (num2 != 0UL)
						{
							uint num3 = (uint)num2;
							uint num4 = (uint)(((ulong)num3 << 32 | (ulong)f0001d[(int)((UIntPtr)(num - 1U))]) / (ulong)(this.f000acb.f0001d8[(int)((UIntPtr)(this.f000acb.f0001d7 - 1U))] + 1U));
							num = 0U;
							num2 = 0UL;
							do
							{
								num2 += (ulong)this.f000acb.f0001d8[(int)((UIntPtr)num)] * (ulong)num4;
								uint num5 = f0001d[(int)((UIntPtr)num)];
								f0001d[(int)((UIntPtr)num)] -= (uint)num2;
								num2 >>= 32;
								if (f0001d[(int)((UIntPtr)num)] > num5)
								{
									num2 += 1UL;
								}
								num += 1U;
							}
							while (num < c.f0001d7);
							num3 -= (uint)num2;
							if (num3 != 0U)
							{
								uint num6 = 0U;
								uint num7 = 0U;
								uint[] f0001d2 = this.f000acb.f0001d8;
								do
								{
									uint num8 = f0001d2[(int)((UIntPtr)num7)];
									if ((num8 += num6) < num6 | (f0001d[(int)((UIntPtr)num7)] -= num8) > ~num8)
									{
										num6 = 1U;
									}
									else
									{
										num6 = 0U;
									}
									num7 += 1U;
								}
								while (num7 < c.f0001d7);
								num3 -= num6;
							}
							while (c >= this.f000acb)
							{
								c000089.c000209.m0006dc(c, this.f000acb);
							}
						}
						else
						{
							while (c >= this.f000acb)
							{
								c000089.c000209.m0006dc(c, this.f000acb);
							}
						}
					}
				}
				while (p2-- > 0U);
				return c;
			}

			// Token: 0x0400177D RID: 6013
			private c000089 f000acb;

			// Token: 0x0400177E RID: 6014
			private c000089 f000acc;
		}

		// Token: 0x020002BF RID: 703
		private class c000209
		{
			// Token: 0x060018C6 RID: 6342 RVA: 0x000732D0 File Offset: 0x000714D0
			internal static c000089 m0006db(c000089 p0, c000089 p1)
			{
				uint num = 0U;
				uint[] f0001d;
				uint f0001d2;
				uint[] f0001d3;
				uint f0001d4;
				if (p0.f0001d7 < p1.f0001d7)
				{
					f0001d = p1.f0001d8;
					f0001d2 = p1.f0001d7;
					f0001d3 = p0.f0001d8;
					f0001d4 = p0.f0001d7;
				}
				else
				{
					f0001d = p0.f0001d8;
					f0001d2 = p0.f0001d7;
					f0001d3 = p1.f0001d8;
					f0001d4 = p1.f0001d7;
				}
				c000089 c = new c000089(c000089.enum000205.f000ac9, f0001d2 + 1U);
				uint[] f0001d5 = c.f0001d8;
				ulong num2 = 0UL;
				do
				{
					num2 = (ulong)f0001d[(int)((UIntPtr)num)] + (ulong)f0001d3[(int)((UIntPtr)num)] + num2;
					f0001d5[(int)((UIntPtr)num)] = (uint)num2;
					num2 >>= 32;
				}
				while ((num += 1U) < f0001d4);
				bool flag = num2 != 0UL;
				if (flag)
				{
					if (num < f0001d2)
					{
						do
						{
							flag = ((f0001d5[(int)((UIntPtr)num)] = f0001d[(int)((UIntPtr)num)] + 1U) == 0U);
						}
						while ((num += 1U) < f0001d2 && flag);
					}
					if (flag)
					{
						f0001d5[(int)((UIntPtr)num)] = 1U;
						c.f0001d7 = num + 1U;
						return c;
					}
				}
				if (num < f0001d2)
				{
					do
					{
						f0001d5[(int)((UIntPtr)num)] = f0001d[(int)((UIntPtr)num)];
					}
					while ((num += 1U) < f0001d2);
				}
				c.m00017d();
				return c;
			}

			// Token: 0x060018C7 RID: 6343 RVA: 0x000733D4 File Offset: 0x000715D4
			internal static c000089 m000172(c000089 p0, c000089 p1)
			{
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7);
				uint[] f0001d = c.f0001d8;
				uint[] f0001d2 = p0.f0001d8;
				uint[] f0001d3 = p1.f0001d8;
				uint num = 0U;
				uint num2 = 0U;
				do
				{
					uint num3 = f0001d3[(int)((UIntPtr)num)];
					if ((num3 += num2) < num2 | (f0001d[(int)((UIntPtr)num)] = f0001d2[(int)((UIntPtr)num)] - num3) > ~num3)
					{
						num2 = 1U;
					}
					else
					{
						num2 = 0U;
					}
				}
				while ((num += 1U) < p1.f0001d7);
				if (num != p0.f0001d7)
				{
					if (num2 == 1U)
					{
						do
						{
							f0001d[(int)((UIntPtr)num)] = f0001d2[(int)((UIntPtr)num)] - 1U;
						}
						while (f0001d2[(int)((UIntPtr)(num++))] == 0U && num < p0.f0001d7);
						if (num == p0.f0001d7)
						{
							goto IL_C0;
						}
					}
					do
					{
						f0001d[(int)((UIntPtr)num)] = f0001d2[(int)((UIntPtr)num)];
					}
					while ((num += 1U) < p0.f0001d7);
				}
				IL_C0:
				c.m00017d();
				return c;
			}

			// Token: 0x060018C8 RID: 6344 RVA: 0x000734A8 File Offset: 0x000716A8
			internal static void m0006dc(c000089 p0, c000089 p1)
			{
				uint[] f0001d = p0.f0001d8;
				uint[] f0001d2 = p1.f0001d8;
				uint num = 0U;
				uint num2 = 0U;
				do
				{
					uint num3 = f0001d2[(int)((UIntPtr)num)];
					if ((num3 += num2) < num2 | (f0001d[(int)((UIntPtr)num)] -= num3) > ~num3)
					{
						num2 = 1U;
					}
					else
					{
						num2 = 0U;
					}
				}
				while ((num += 1U) < p1.f0001d7);
				if (num != p0.f0001d7 && num2 == 1U)
				{
					do
					{
						f0001d[(int)((UIntPtr)num)] -= 1U;
						if (f0001d[(int)((UIntPtr)(num++))] != 0U)
						{
							break;
						}
					}
					while (num < p0.f0001d7);
				}
				while (p0.f0001d7 > 0U && p0.f0001d8[(int)((UIntPtr)(p0.f0001d7 - 1U))] == 0U)
				{
					p0.f0001d7 -= 1U;
				}
				if (p0.f0001d7 == 0U)
				{
					p0.f0001d7 += 1U;
				}
			}

			// Token: 0x060018C9 RID: 6345 RVA: 0x00073574 File Offset: 0x00071774
			internal static void m0006dd(c000089 p0, c000089 p1)
			{
				uint num = 0U;
				bool flag = false;
				uint[] f0001d;
				uint f0001d2;
				uint[] f0001d3;
				uint f0001d4;
				if (p0.f0001d7 < p1.f0001d7)
				{
					flag = true;
					f0001d = p1.f0001d8;
					f0001d2 = p1.f0001d7;
					f0001d3 = p0.f0001d8;
					f0001d4 = p0.f0001d7;
				}
				else
				{
					f0001d = p0.f0001d8;
					f0001d2 = p0.f0001d7;
					f0001d3 = p1.f0001d8;
					f0001d4 = p1.f0001d7;
				}
				uint[] f0001d5 = p0.f0001d8;
				ulong num2 = 0UL;
				do
				{
					num2 += (ulong)f0001d[(int)((UIntPtr)num)] + (ulong)f0001d3[(int)((UIntPtr)num)];
					f0001d5[(int)((UIntPtr)num)] = (uint)num2;
					num2 >>= 32;
				}
				while ((num += 1U) < f0001d4);
				bool flag2 = num2 != 0UL;
				if (flag2)
				{
					if (num < f0001d2)
					{
						do
						{
							flag2 = ((f0001d5[(int)((UIntPtr)num)] = f0001d[(int)((UIntPtr)num)] + 1U) == 0U);
						}
						while ((num += 1U) < f0001d2 && flag2);
					}
					if (flag2)
					{
						f0001d5[(int)((UIntPtr)num)] = 1U;
						p0.f0001d7 = num + 1U;
						return;
					}
				}
				if (flag && num < f0001d2 - 1U)
				{
					do
					{
						f0001d5[(int)((UIntPtr)num)] = f0001d[(int)((UIntPtr)num)];
					}
					while ((num += 1U) < f0001d2);
				}
				p0.f0001d7 = f0001d2 + 1U;
				p0.m00017d();
			}

			// Token: 0x060018CA RID: 6346 RVA: 0x0007367C File Offset: 0x0007187C
			internal static c000089.enum000205 m00017c(c000089 p0, c000089 p1)
			{
				uint num = p0.f0001d7;
				uint num2 = p1.f0001d7;
				while (num > 0U)
				{
					if (p0.f0001d8[(int)((UIntPtr)(num - 1U))] != 0U)
					{
						break;
					}
					num -= 1U;
				}
				while (num2 > 0U && p1.f0001d8[(int)((UIntPtr)(num2 - 1U))] == 0U)
				{
					num2 -= 1U;
				}
				if (num == 0U && num2 == 0U)
				{
					return c000089.enum000205.f000ac8;
				}
				if (num < num2)
				{
					return c000089.enum000205.f000ac7;
				}
				if (num > num2)
				{
					return c000089.enum000205.f000ac9;
				}
				uint num3 = num - 1U;
				while (num3 != 0U && p0.f0001d8[(int)((UIntPtr)num3)] == p1.f0001d8[(int)((UIntPtr)num3)])
				{
					num3 -= 1U;
				}
				if (p0.f0001d8[(int)((UIntPtr)num3)] < p1.f0001d8[(int)((UIntPtr)num3)])
				{
					return c000089.enum000205.f000ac7;
				}
				if (p0.f0001d8[(int)((UIntPtr)num3)] > p1.f0001d8[(int)((UIntPtr)num3)])
				{
					return c000089.enum000205.f000ac9;
				}
				return c000089.enum000205.f000ac8;
			}

			// Token: 0x060018CB RID: 6347 RVA: 0x00073728 File Offset: 0x00071928
			internal static uint m0006de(c000089 p0, uint p1)
			{
				ulong num = 0UL;
				uint f0001d = p0.f0001d7;
				while (f0001d-- > 0U)
				{
					num <<= 32;
					num |= (ulong)p0.f0001d8[(int)((UIntPtr)f0001d)];
					p0.f0001d8[(int)((UIntPtr)f0001d)] = (uint)(num / (ulong)p1);
					num %= (ulong)p1;
				}
				p0.m00017d();
				return (uint)num;
			}

			// Token: 0x060018CC RID: 6348 RVA: 0x00073778 File Offset: 0x00071978
			internal static uint m0006df(c000089 p0, uint p1)
			{
				ulong num = 0UL;
				uint f0001d = p0.f0001d7;
				while (f0001d-- > 0U)
				{
					num <<= 32;
					num |= (ulong)p0.f0001d8[(int)((UIntPtr)f0001d)];
					num %= (ulong)p1;
				}
				return (uint)num;
			}

			// Token: 0x060018CD RID: 6349 RVA: 0x000737B4 File Offset: 0x000719B4
			internal static c000089 m0006e0(c000089 p0, uint p1)
			{
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7);
				ulong num = 0UL;
				uint f0001d = p0.f0001d7;
				while (f0001d-- > 0U)
				{
					num <<= 32;
					num |= (ulong)p0.f0001d8[(int)((UIntPtr)f0001d)];
					c.f0001d8[(int)((UIntPtr)f0001d)] = (uint)(num / (ulong)p1);
					num %= (ulong)p1;
				}
				c.m00017d();
				return c;
			}

			// Token: 0x060018CE RID: 6350 RVA: 0x00073810 File Offset: 0x00071A10
			internal static c000089[] m0006e1(c000089 p0, uint p1)
			{
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7);
				ulong num = 0UL;
				uint f0001d = p0.f0001d7;
				while (f0001d-- > 0U)
				{
					num <<= 32;
					num |= (ulong)p0.f0001d8[(int)((UIntPtr)f0001d)];
					c.f0001d8[(int)((UIntPtr)f0001d)] = (uint)(num / (ulong)p1);
					num %= (ulong)p1;
				}
				c.m00017d();
				c000089 c2 = (uint)num;
				return new c000089[]
				{
					c,
					c2
				};
			}

			// Token: 0x060018CF RID: 6351 RVA: 0x00073888 File Offset: 0x00071A88
			internal static c000089[] m0006e2(c000089 p0, c000089 p1)
			{
				if (c000089.c000209.m00017c(p0, p1) == c000089.enum000205.f000ac7)
				{
					return new c000089[]
					{
						0,
						new c000089(p0)
					};
				}
				p0.m00017d();
				p1.m00017d();
				if (p1.f0001d7 == 1U)
				{
					return c000089.c000209.m0006e1(p0, p1.f0001d8[0]);
				}
				uint num = p0.f0001d7 + 1U;
				int num2 = (int)(p1.f0001d7 + 1U);
				uint num3 = 2147483648U;
				uint num4 = p1.f0001d8[(int)((UIntPtr)(p1.f0001d7 - 1U))];
				int num5 = 0;
				int num6 = (int)(p0.f0001d7 - p1.f0001d7);
				while (num3 != 0U && (num4 & num3) == 0U)
				{
					num5++;
					num3 >>= 1;
				}
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7 - p1.f0001d7 + 1U);
				c000089 c2 = p0 << num5;
				uint[] f0001d = c2.f0001d8;
				p1 <<= num5;
				int i = (int)(num - p1.f0001d7);
				int num7 = (int)(num - 1U);
				uint num8 = p1.f0001d8[(int)((UIntPtr)(p1.f0001d7 - 1U))];
				ulong num9 = (ulong)p1.f0001d8[(int)((UIntPtr)(p1.f0001d7 - 2U))];
				while (i > 0)
				{
					ulong num10 = ((ulong)f0001d[num7] << 32) + (ulong)f0001d[num7 - 1];
					ulong num11 = num10 / (ulong)num8;
					ulong num12 = num10 % (ulong)num8;
					while (num11 == 4294967296UL || num11 * num9 > (num12 << 32) + (ulong)f0001d[num7 - 2])
					{
						num11 -= 1UL;
						num12 += (ulong)num8;
						if (num12 >= 4294967296UL)
						{
							break;
						}
					}
					uint num13 = 0U;
					int num14 = num7 - num2 + 1;
					ulong num15 = 0UL;
					uint num16 = (uint)num11;
					do
					{
						num15 += (ulong)p1.f0001d8[(int)((UIntPtr)num13)] * (ulong)num16;
						uint num17 = f0001d[num14];
						f0001d[num14] -= (uint)num15;
						num15 >>= 32;
						if (f0001d[num14] > num17)
						{
							num15 += 1UL;
						}
						num13 += 1U;
						num14++;
					}
					while ((ulong)num13 < (ulong)((long)num2));
					num14 = num7 - num2 + 1;
					num13 = 0U;
					if (num15 != 0UL)
					{
						num16 -= 1U;
						ulong num18 = 0UL;
						do
						{
							num18 = (ulong)f0001d[num14] + (ulong)p1.f0001d8[(int)((UIntPtr)num13)] + num18;
							f0001d[num14] = (uint)num18;
							num18 >>= 32;
							num13 += 1U;
							num14++;
						}
						while ((ulong)num13 < (ulong)((long)num2));
					}
					c.f0001d8[num6--] = num16;
					num7--;
					i--;
				}
				c.m00017d();
				c2.m00017d();
				c000089[] array = new c000089[]
				{
					c,
					c2
				};
				if (num5 != 0)
				{
					c000089[] array2;
					(array2 = array)[1] = array2[1] >> num5;
				}
				return array;
			}

			// Token: 0x060018D0 RID: 6352 RVA: 0x00073B20 File Offset: 0x00071D20
			internal static c000089 m0006e3(c000089 p0, int p1)
			{
				if (p1 == 0)
				{
					return new c000089(p0, p0.f0001d7 + 1U);
				}
				int num = p1 >> 5;
				p1 &= 31;
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7 + 1U + (uint)num);
				uint num2 = 0U;
				uint f0001d = p0.f0001d7;
				if (p1 != 0)
				{
					uint num3 = 0U;
					while (num2 < f0001d)
					{
						uint num4 = p0.f0001d8[(int)((UIntPtr)num2)];
						c.f0001d8[(int)(checked((IntPtr)(unchecked((ulong)num2 + (ulong)((long)num)))))] = (num4 << p1 | num3);
						num3 = num4 >> 32 - p1;
						num2 += 1U;
					}
					c.f0001d8[(int)(checked((IntPtr)(unchecked((ulong)num2 + (ulong)((long)num)))))] = num3;
				}
				else
				{
					while (num2 < f0001d)
					{
						c.f0001d8[(int)(checked((IntPtr)(unchecked((ulong)num2 + (ulong)((long)num)))))] = p0.f0001d8[(int)((UIntPtr)num2)];
						num2 += 1U;
					}
				}
				c.m00017d();
				return c;
			}

			// Token: 0x060018D1 RID: 6353 RVA: 0x00073BD8 File Offset: 0x00071DD8
			internal static c000089 m0006e4(c000089 p0, int p1)
			{
				if (p1 == 0)
				{
					return new c000089(p0);
				}
				int num = p1 >> 5;
				int num2 = p1 & 31;
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7 - (uint)num + 1U);
				uint num3 = (uint)(c.f0001d8.Length - 1);
				if (num2 != 0)
				{
					uint num4 = 0U;
					while (num3-- > 0U)
					{
						uint num5 = p0.f0001d8[(int)(checked((IntPtr)(unchecked((ulong)num3 + (ulong)((long)num)))))];
						c.f0001d8[(int)((UIntPtr)num3)] = (num5 >> p1 | num4);
						num4 = num5 << 32 - p1;
					}
				}
				else
				{
					while (num3-- > 0U)
					{
						c.f0001d8[(int)((UIntPtr)num3)] = p0.f0001d8[(int)(checked((IntPtr)(unchecked((ulong)num3 + (ulong)((long)num)))))];
					}
				}
				c.m00017d();
				return c;
			}

			// Token: 0x060018D2 RID: 6354 RVA: 0x00073C7C File Offset: 0x00071E7C
			internal static c000089 m0006e5(c000089 p0, uint p1)
			{
				c000089 c = new c000089(c000089.enum000205.f000ac9, p0.f0001d7 + 1U);
				uint num = 0U;
				ulong num2 = 0UL;
				do
				{
					num2 += (ulong)p0.f0001d8[(int)((UIntPtr)num)] * (ulong)p1;
					c.f0001d8[(int)((UIntPtr)num)] = (uint)num2;
					num2 >>= 32;
				}
				while ((num += 1U) < p0.f0001d7);
				c.f0001d8[(int)((UIntPtr)num)] = (uint)num2;
				c.m00017d();
				return c;
			}

			// Token: 0x060018D3 RID: 6355 RVA: 0x00073CDC File Offset: 0x00071EDC
			internal static void m000175(uint[] p0, uint p1, uint p2, uint[] p3, uint p4, uint p5, uint[] p6, uint p7)
			{
				uint num = p1;
				uint num2 = num + p2;
				uint num3 = p4 + p5;
				uint num4 = p7;
				while (num < num2)
				{
					if (p0[(int)((UIntPtr)num)] != 0U)
					{
						ulong num5 = 0UL;
						uint num6 = num4;
						uint num7 = p4;
						while (num7 < num3)
						{
							num5 += (ulong)p0[(int)((UIntPtr)num)] * (ulong)p3[(int)((UIntPtr)num7)] + (ulong)p6[(int)((UIntPtr)num6)];
							p6[(int)((UIntPtr)num6)] = (uint)num5;
							num5 >>= 32;
							num7 += 1U;
							num6 += 1U;
						}
						if (num5 != 0UL)
						{
							p6[(int)((UIntPtr)num6)] = (uint)num5;
						}
					}
					num += 1U;
					num4 += 1U;
				}
			}

			// Token: 0x060018D4 RID: 6356 RVA: 0x00073D68 File Offset: 0x00071F68
			internal static void m0006e6(uint[] p0, int p1, int p2, uint[] p3, int p4, int p5, uint[] p6, int p7, int p8)
			{
				uint num = (uint)p1;
				uint num2 = num + (uint)p2;
				uint num3 = (uint)(p4 + p5);
				uint num4 = (uint)p7;
				uint num5 = num4 + (uint)p8;
				while (num < num2)
				{
					if (p0[(int)((UIntPtr)num)] != 0U)
					{
						ulong num6 = 0UL;
						uint num7 = num4;
						uint num8 = (uint)p4;
						while (num8 < num3 && num7 < num5)
						{
							num6 += (ulong)p0[(int)((UIntPtr)num)] * (ulong)p3[(int)((UIntPtr)num8)] + (ulong)p6[(int)((UIntPtr)num7)];
							p6[(int)((UIntPtr)num7)] = (uint)num6;
							num6 >>= 32;
							num8 += 1U;
							num7 += 1U;
						}
						if (num6 != 0UL && num7 < num5)
						{
							p6[(int)((UIntPtr)num7)] = (uint)num6;
						}
					}
					num += 1U;
					num4 += 1U;
				}
			}

			// Token: 0x060018D5 RID: 6357 RVA: 0x00073E0C File Offset: 0x0007200C
			internal static void m0006e7(c000089 p0, ref uint[] p1)
			{
				uint[] array = p1;
				p1 = p0.f0001d8;
				uint[] f0001d = p0.f0001d8;
				uint f0001d2 = p0.f0001d7;
				p0.f0001d8 = array;
				uint num = (uint)array.Length;
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					array[(int)((UIntPtr)num2)] = 0U;
				}
				uint num3 = 0U;
				uint num4 = 0U;
				uint num5 = 0U;
				while (num5 < f0001d2)
				{
					if (f0001d[(int)((UIntPtr)num3)] != 0U)
					{
						ulong num6 = 0UL;
						uint num7 = f0001d[(int)((UIntPtr)num3)];
						uint num8 = num3 + 1U;
						uint num9 = num4 + 2U * num5 + 1U;
						uint num10 = num5 + 1U;
						while (num10 < f0001d2)
						{
							num6 += (ulong)num7 * (ulong)f0001d[(int)((UIntPtr)num8)] + (ulong)array[(int)((UIntPtr)num9)];
							array[(int)((UIntPtr)num9)] = (uint)num6;
							num6 >>= 32;
							num10 += 1U;
							num9 += 1U;
							num8 += 1U;
						}
						if (num6 != 0UL)
						{
							array[(int)((UIntPtr)num9)] = (uint)num6;
						}
					}
					num5 += 1U;
					num3 += 1U;
				}
				num4 = 0U;
				uint num11 = 0U;
				while (num4 < num)
				{
					uint num12 = array[(int)((UIntPtr)num4)];
					array[(int)((UIntPtr)num4)] = (num12 << 1 | num11);
					num11 = num12 >> 31;
					num4 += 1U;
				}
				if (num11 != 0U)
				{
					array[(int)((UIntPtr)num4)] = num11;
				}
				num3 = 0U;
				num4 = 0U;
				uint num13 = num3 + f0001d2;
				while (num3 < num13)
				{
					ulong num14 = (ulong)f0001d[(int)((UIntPtr)num3)] * (ulong)f0001d[(int)((UIntPtr)num3)] + (ulong)array[(int)((UIntPtr)num4)];
					array[(int)((UIntPtr)num4)] = (uint)num14;
					num14 >>= 32;
					array[(int)((UIntPtr)(num4 += 1U))] += (uint)num14;
					if (array[(int)((UIntPtr)num4)] < (uint)num14)
					{
						uint num15 = num4;
						array[(int)((UIntPtr)(num15 += 1U))] += 1U;
						while (array[(int)((UIntPtr)(num15++))] == 0U)
						{
							array[(int)((UIntPtr)num15)] += 1U;
						}
					}
					num3 += 1U;
					num4 += 1U;
				}
				p0.f0001d7 <<= 1;
				while (array[(int)((UIntPtr)(p0.f0001d7 - 1U))] == 0U && p0.f0001d7 > 1U)
				{
					p0.f0001d7 -= 1U;
				}
			}

			// Token: 0x060018D6 RID: 6358 RVA: 0x00073FF4 File Offset: 0x000721F4
			internal static c000089 m0006e8(c000089 p0, c000089 p1)
			{
				c000089 c = p0;
				c000089 c2 = p1;
				c000089 c3 = c2;
				while (c.f0001d7 > 1U)
				{
					c3 = c;
					c = c2 % c;
					c2 = c3;
				}
				if (c == 0U)
				{
					return c3;
				}
				uint num = c.f0001d8[0];
				uint num2 = c2 % num;
				int num3 = 0;
				while (((num2 | num) & 1U) == 0U)
				{
					num2 >>= 1;
					num >>= 1;
					num3++;
				}
				while (num2 != 0U)
				{
					while ((num2 & 1U) == 0U)
					{
						num2 >>= 1;
					}
					while ((num & 1U) == 0U)
					{
						num >>= 1;
					}
					if (num2 >= num)
					{
						num2 = num2 - num >> 1;
					}
					else
					{
						num = num - num2 >> 1;
					}
				}
				return num << num3;
			}

			// Token: 0x060018D7 RID: 6359 RVA: 0x00074098 File Offset: 0x00072298
			internal static uint m0006e9(c000089 p0, uint p1)
			{
				uint num = p1;
				uint num2 = p0 % p1;
				uint num3 = 0U;
				uint num4 = 1U;
				while (num2 != 0U)
				{
					if (num2 == 1U)
					{
						return num4;
					}
					num3 += num / num2 * num4;
					num %= num2;
					if (num == 0U)
					{
						break;
					}
					if (num == 1U)
					{
						return p1 - num3;
					}
					num4 += num2 / num * num3;
					num2 %= num;
				}
				return 0U;
			}

			// Token: 0x060018D8 RID: 6360 RVA: 0x000740E4 File Offset: 0x000722E4
			internal static c000089 m0006e9(c000089 p0, c000089 p1)
			{
				if (p1.f0001d7 == 1U)
				{
					return c000089.c000209.m0006e9(p0, p1.f0001d8[0]);
				}
				c000089[] array = new c000089[]
				{
					0,
					1
				};
				c000089[] array2 = new c000089[2];
				c000089[] array3 = new c000089[]
				{
					0,
					0
				};
				int num = 0;
				c000089 p2 = p1;
				c000089 c = p0;
				c000089.c000207 c2 = new c000089.c000207(p1);
				while (c != 0U)
				{
					if (num > 1)
					{
						c000089 c3 = c2.m0006d7(array[0], array[1] * array2[0]);
						array[0] = array[1];
						array[1] = c3;
					}
					c000089[] array4 = c000089.c000209.m0006e2(p2, c);
					array2[0] = array2[1];
					array2[1] = array4[0];
					array3[0] = array3[1];
					array3[1] = array4[1];
					p2 = c;
					c = array4[1];
					num++;
				}
				if (array3[0] != 1U)
				{
					throw new ArithmeticException(string.Intern("No inverse!"));
				}
				return c2.m0006d7(array[0], array[1] * array2[0]);
			}
		}

		// Token: 0x020002C0 RID: 704
		internal class c00020a
		{
			// Token: 0x060018D9 RID: 6361 RVA: 0x000741FC File Offset: 0x000723FC
			private c00020a()
			{
			}

			// Token: 0x060018DA RID: 6362 RVA: 0x00074204 File Offset: 0x00072404
			internal static uint m0006ea(uint p0)
			{
				uint num = p0;
				uint num2;
				while ((num2 = p0 * num) != 1U)
				{
					num *= 2U - num2;
				}
				return (uint)(-(uint)((ulong)num));
			}

			// Token: 0x060018DB RID: 6363 RVA: 0x00074228 File Offset: 0x00072428
			internal static c000089 m0006eb(c000089 p0, c000089 p1)
			{
				p0.m00017d();
				p1.m00017d();
				p0 <<= (int)(p1.f0001d7 * 32U);
				p0 %= p1;
				return p0;
			}

			// Token: 0x060018DC RID: 6364 RVA: 0x00074254 File Offset: 0x00072454
			internal static c000089 m0006ec(c000089 p0, c000089 p1, uint p2)
			{
				uint[] f0001d = p0.f0001d8;
				uint[] f0001d2 = p1.f0001d8;
				uint num = 0U;
				IL_10F:
				while (num < p1.f0001d7)
				{
					uint num2 = f0001d[0] * p2;
					uint num3 = 0U;
					uint num4 = 0U;
					uint num5 = 0U;
					ulong num6 = (ulong)num2 * (ulong)f0001d2[(int)((UIntPtr)(num3++))] + (ulong)f0001d[(int)((UIntPtr)(num4++))];
					num6 >>= 32;
					uint num7;
					for (num7 = 1U; num7 < p1.f0001d7; num7 += 1U)
					{
						num6 += (ulong)num2 * (ulong)f0001d2[(int)((UIntPtr)(num3++))] + (ulong)f0001d[(int)((UIntPtr)(num4++))];
						f0001d[(int)((UIntPtr)(num5++))] = (uint)num6;
						num6 >>= 32;
					}
					while (num7 < p0.f0001d7)
					{
						num6 += (ulong)f0001d[(int)((UIntPtr)(num4++))];
						f0001d[(int)((UIntPtr)(num5++))] = (uint)num6;
						num6 >>= 32;
						if (num6 == 0UL)
						{
							num7 += 1U;
							IL_F4:
							while (num7 < p0.f0001d7)
							{
								f0001d[(int)((UIntPtr)(num5++))] = f0001d[(int)((UIntPtr)(num4++))];
								num7 += 1U;
							}
							f0001d[(int)((UIntPtr)(num5++))] = (uint)num6;
							num += 1U;
							goto IL_10F;
						}
						num7 += 1U;
					}
					goto IL_F4;
				}
				while (p0.f0001d7 > 1U && f0001d[(int)((UIntPtr)(p0.f0001d7 - 1U))] == 0U)
				{
					p0.f0001d7 -= 1U;
				}
				if (p0 >= p1)
				{
					c000089.c000209.m0006dc(p0, p1);
				}
				return p0;
			}
		}

		// Token: 0x020002C1 RID: 705
		internal enum enum000205
		{
			// Token: 0x04001780 RID: 6016
			f000ac7 = -1,
			// Token: 0x04001781 RID: 6017
			f000ac8,
			// Token: 0x04001782 RID: 6018
			f000ac9
		}
	}
}
