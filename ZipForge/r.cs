using System;
using ComponentAce.Encryption;

// Token: 0x02000054 RID: 84
internal class r : g
{
	// Token: 0x0600033D RID: 829 RVA: 0x000126E2 File Offset: 0x000116E2
	public r(byte[] A_0) : base(A_0)
	{
	}

	// Token: 0x0600033E RID: 830 RVA: 0x000126EB File Offset: 0x000116EB
	public override void a(ref int A_0, ref int A_1, ref int A_2)
	{
		A_0 = 16;
		A_1 = 32;
		A_2 = 480;
	}

	// Token: 0x0600033F RID: 831 RVA: 0x000126FC File Offset: 0x000116FC
	protected override void a(byte[] A_0, int A_1)
	{
		int num = 0;
		byte[] array = new byte[4];
		int num2;
		int num3;
		int num4;
		int num5;
		int num6;
		int num7;
		uint value;
		for (int i = 2; i <= this.a; i++)
		{
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num4 = (num2 ^ num3);
			num += 4;
			A_1 += 4;
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num5 = (num2 ^ num3);
			num += 4;
			A_1 += 4;
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num6 = (num2 ^ num3);
			num += 4;
			A_1 += 4;
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num7 = (num2 ^ num3);
			num += 4;
			value = (CipherUtil.Rijndael_T[0, num7 & 255] ^ CipherUtil.Rijndael_T[1, num4 >> 8 & 255] ^ CipherUtil.Rijndael_T[2, num5 >> 16 & 255] ^ CipherUtil.Rijndael_T[3, num6 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
			A_1 -= 4;
			value = (CipherUtil.Rijndael_T[0, num6 & 255] ^ CipherUtil.Rijndael_T[1, num7 >> 8 & 255] ^ CipherUtil.Rijndael_T[2, num4 >> 16 & 255] ^ CipherUtil.Rijndael_T[3, num5 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
			A_1 -= 4;
			value = (CipherUtil.Rijndael_T[0, num5 & 255] ^ CipherUtil.Rijndael_T[1, num6 >> 8 & 255] ^ CipherUtil.Rijndael_T[2, num7 >> 16 & 255] ^ CipherUtil.Rijndael_T[3, num4 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
			A_1 -= 4;
			value = (CipherUtil.Rijndael_T[0, num4 & 255] ^ CipherUtil.Rijndael_T[1, num5 >> 8 & 255] ^ CipherUtil.Rijndael_T[2, num6 >> 16 & 255] ^ CipherUtil.Rijndael_T[3, num7 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
		}
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num4 = (num2 ^ num3);
		num += 4;
		A_1 += 4;
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num5 = (num2 ^ num3);
		num += 4;
		A_1 += 4;
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num6 = (num2 ^ num3);
		num += 4;
		A_1 += 4;
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num7 = (num2 ^ num3);
		num += 4;
		value = (uint)((int)CipherUtil.Rijndael_S[0, num7 & 255] | (int)CipherUtil.Rijndael_S[0, num4 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[0, num5 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[0, num6 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		A_1 -= 4;
		value = (uint)((int)CipherUtil.Rijndael_S[0, num6 & 255] | (int)CipherUtil.Rijndael_S[0, num7 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[0, num4 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[0, num5 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		A_1 -= 4;
		value = (uint)((int)CipherUtil.Rijndael_S[0, num5 & 255] | (int)CipherUtil.Rijndael_S[0, num6 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[0, num7 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[0, num4 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		A_1 -= 4;
		value = (uint)((int)CipherUtil.Rijndael_S[0, num4 & 255] | (int)CipherUtil.Rijndael_S[0, num5 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[0, num6 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[0, num7 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		for (int j = 0; j < 4; j++)
		{
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			array = BitConverter.GetBytes(num2 ^ num3);
			array.CopyTo(A_0, A_1);
			num += 4;
			A_1 += 4;
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00012C34 File Offset: 0x00011C34
	protected override void b(byte[] A_0, int A_1)
	{
		byte[] array = new byte[4];
		int num = base.i() >> 1;
		num += (this.a * 4 + 3) * 4;
		A_1 += 12;
		int num2;
		int num3;
		int num4;
		int num5;
		int num6;
		int num7;
		uint value;
		for (int i = 1; i < this.a; i++)
		{
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num4 = (num2 ^ num3);
			num -= 4;
			A_1 -= 4;
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num5 = (num2 ^ num3);
			num -= 4;
			A_1 -= 4;
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num6 = (num2 ^ num3);
			num -= 4;
			A_1 -= 4;
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			num7 = (num2 ^ num3);
			num -= 4;
			value = (CipherUtil.Rijndael_T[4, num7 & 255] ^ CipherUtil.Rijndael_T[5, num4 >> 8 & 255] ^ CipherUtil.Rijndael_T[6, num5 >> 16 & 255] ^ CipherUtil.Rijndael_T[7, num6 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
			A_1 += 4;
			value = (CipherUtil.Rijndael_T[4, num6 & 255] ^ CipherUtil.Rijndael_T[5, num7 >> 8 & 255] ^ CipherUtil.Rijndael_T[6, num4 >> 16 & 255] ^ CipherUtil.Rijndael_T[7, num5 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
			A_1 += 4;
			value = (CipherUtil.Rijndael_T[4, num5 & 255] ^ CipherUtil.Rijndael_T[5, num6 >> 8 & 255] ^ CipherUtil.Rijndael_T[6, num7 >> 16 & 255] ^ CipherUtil.Rijndael_T[7, num4 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
			A_1 += 4;
			value = (CipherUtil.Rijndael_T[4, num4 & 255] ^ CipherUtil.Rijndael_T[5, num5 >> 8 & 255] ^ CipherUtil.Rijndael_T[6, num6 >> 16 & 255] ^ CipherUtil.Rijndael_T[7, num7 >> 24 & 255]);
			array = BitConverter.GetBytes(value);
			array.CopyTo(A_0, A_1);
		}
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num4 = (num2 ^ num3);
		num -= 4;
		A_1 -= 4;
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num5 = (num2 ^ num3);
		num -= 4;
		A_1 -= 4;
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num6 = (num2 ^ num3);
		num -= 4;
		A_1 -= 4;
		num2 = BitConverter.ToInt32(A_0, A_1);
		num3 = BitConverter.ToInt32(base.e(), num);
		num7 = (num2 ^ num3);
		num -= 4;
		value = (uint)((int)CipherUtil.Rijndael_S[1, num7 & 255] | (int)CipherUtil.Rijndael_S[1, num4 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[1, num5 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[1, num6 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		A_1 += 4;
		value = (uint)((int)CipherUtil.Rijndael_S[1, num6 & 255] | (int)CipherUtil.Rijndael_S[1, num7 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[1, num4 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[1, num5 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		A_1 += 4;
		value = (uint)((int)CipherUtil.Rijndael_S[1, num5 & 255] | (int)CipherUtil.Rijndael_S[1, num6 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[1, num7 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[1, num4 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		A_1 += 4;
		value = (uint)((int)CipherUtil.Rijndael_S[1, num4 & 255] | (int)CipherUtil.Rijndael_S[1, num5 >> 8 & 255] << 8 | (int)CipherUtil.Rijndael_S[1, num6 >> 16 & 255] << 16 | (int)CipherUtil.Rijndael_S[1, num7 >> 24 & 255] << 24);
		array = BitConverter.GetBytes(value);
		array.CopyTo(A_0, A_1);
		for (int i = 0; i < 4; i++)
		{
			num2 = BitConverter.ToInt32(A_0, A_1);
			num3 = BitConverter.ToInt32(base.e(), num);
			array = BitConverter.GetBytes(num2 ^ num3);
			array.CopyTo(A_0, A_1);
			A_1 -= 4;
			num -= 4;
		}
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00013174 File Offset: 0x00012174
	public void a(byte[] A_0, ref int A_1, ref int A_2)
	{
		int num = 0;
		while (num < this.a - 6 && A_1 <= this.a)
		{
			while (num < this.a - 6 && A_2 < 4)
			{
				Array.Copy(A_0, num * 4, base.e(), (A_1 * 4 + A_2) * 4, 4);
				num++;
				A_2++;
			}
			if (A_2 == 4)
			{
				A_2 = 0;
				A_1++;
			}
		}
	}

	// Token: 0x06000342 RID: 834 RVA: 0x000131DC File Offset: 0x000121DC
	public void a(byte[] A_0)
	{
		byte[] array = new byte[]
		{
			1,
			2,
			4,
			8,
			16,
			32,
			64,
			128,
			27,
			54,
			108,
			216,
			171,
			77,
			154,
			47,
			94,
			188,
			99,
			198,
			151,
			53,
			106,
			212,
			179,
			125,
			250,
			239,
			197,
			145
		};
		byte[] array2 = new byte[4];
		int i = 0;
		int num = 0;
		int num2 = 0;
		this.a(A_0, ref i, ref num);
		while (i <= this.a)
		{
			int num3 = 0;
			uint num4 = BitConverter.ToUInt32(A_0, (this.a - 7) * 4);
			A_0[num3] = (A_0[num3] ^ CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 >> 8 & 255U))] ^ array[num2]);
			num3++;
			A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 >> 16 & 255U))];
			num3++;
			A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 >> 24))];
			num3++;
			A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 & 255U))];
			num2++;
			if (this.a == 14)
			{
				for (int j = 1; j <= 3; j++)
				{
					uint num5 = BitConverter.ToUInt32(A_0, (j - 1) * 4);
					uint num6 = BitConverter.ToUInt32(A_0, j * 4);
					array2 = BitConverter.GetBytes(num6 ^ num5);
					array2.CopyTo(A_0, j * 4);
				}
				num3 = 16;
				num4 = BitConverter.ToUInt32(A_0, 12);
				A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 & 255U))];
				num3++;
				A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 >> 8 & 255U))];
				num3++;
				A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 >> 16 & 255U))];
				num3++;
				A_0[num3] ^= CipherUtil.Rijndael_S[(int)((UIntPtr)0), (int)((UIntPtr)(num4 >> 24))];
				for (int j = 5; j <= 7; j++)
				{
					uint num5 = BitConverter.ToUInt32(A_0, (j - 1) * 4);
					uint num6 = BitConverter.ToUInt32(A_0, j * 4);
					array2 = BitConverter.GetBytes(num6 ^ num5);
					array2.CopyTo(A_0, j * 4);
				}
			}
			else
			{
				for (int j = 1; j <= this.a - 7; j++)
				{
					uint num5 = BitConverter.ToUInt32(A_0, (j - 1) * 4);
					uint num6 = BitConverter.ToUInt32(A_0, j * 4);
					array2 = BitConverter.GetBytes(num6 ^ num5);
					array2.CopyTo(A_0, j * 4);
				}
			}
			this.a(A_0, ref i, ref num);
		}
	}

	// Token: 0x06000343 RID: 835 RVA: 0x00013458 File Offset: 0x00012458
	public void a()
	{
		int num = base.i() >> 1;
		Array.Copy(base.e(), 0, base.e(), num, num);
		num += 16;
		for (int i = 0; i <= this.a * 4 - 5; i++)
		{
			uint num2 = BitConverter.ToUInt32(base.e(), num);
			uint value = CipherUtil.Rijndael_Key[(int)((UIntPtr)(num2 & 255U))] ^ (uint)DecUtil.ROL(CipherUtil.Rijndael_Key[(int)((UIntPtr)(num2 >> 8 & 255U))], 8) ^ (uint)DecUtil.ROL(CipherUtil.Rijndael_Key[(int)((UIntPtr)(num2 >> 16 & 255U))], 16) ^ (uint)DecUtil.ROL(CipherUtil.Rijndael_Key[(int)((UIntPtr)(num2 >> 24))], 24);
			BitConverter.GetBytes(value).CopyTo(base.e(), num);
			num += 4;
		}
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00013514 File Offset: 0x00012514
	public override void a(byte[] A_0, int A_1, byte[] A_2)
	{
		byte[] array = new byte[32];
		base.a(A_1);
		if (A_1 <= 16)
		{
			this.a = 10;
		}
		else if (A_1 <= 24)
		{
			this.a = 12;
		}
		else
		{
			this.a = 14;
		}
		A_0.CopyTo(array, 0);
		this.a(array);
		this.a();
		array.Initialize();
		this.b(A_2);
	}

	// Token: 0x0400028B RID: 651
	private new int a;
}
