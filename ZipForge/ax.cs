using System;
using ComponentAce.Encryption;

// Token: 0x02000055 RID: 85
internal class ax : g
{
	// Token: 0x06000345 RID: 837 RVA: 0x00013578 File Offset: 0x00012578
	public ax(byte[] A_0) : base(A_0)
	{
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00013581 File Offset: 0x00012581
	public override void a(ref int A_0, ref int A_1, ref int A_2)
	{
		A_0 = 8;
		A_1 = 56;
		A_2 = CipherUtil.Blowfish_Key.Length * 4 + CipherUtil.Blowfish_Data.Length * 4;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x000135A4 File Offset: 0x000125A4
	protected override void a(byte[] A_0, int A_1)
	{
		int num = CipherUtil.Blowfish_Data.Length * 4;
		uint num2 = DecUtil.SwapInteger(BitConverter.ToUInt32(A_0, A_1)) ^ BitConverter.ToUInt32(base.e(), num);
		num += 4;
		uint num3 = DecUtil.SwapInteger(BitConverter.ToUInt32(A_0, A_1 + 4));
		for (uint num4 = 0U; num4 <= 7U; num4 += 1U)
		{
			uint num5 = BitConverter.ToUInt32(base.e(), (int)((byte)(num2 >> 24) * 4));
			uint num6 = BitConverter.ToUInt32(base.e(), (256 + (int)((byte)(num2 >> 16 & 255U))) * 4);
			uint num7 = BitConverter.ToUInt32(base.e(), (512 + (int)((byte)(num2 >> 8 & 255U))) * 4);
			uint num8 = BitConverter.ToUInt32(base.e(), (768 + (int)((byte)(num2 & 255U))) * 4);
			num3 = (num3 ^ BitConverter.ToUInt32(base.e(), num) ^ (num5 + num6 ^ num7) + num8);
			num5 = BitConverter.ToUInt32(base.e(), (int)((byte)(num3 >> 24) * 4));
			num6 = BitConverter.ToUInt32(base.e(), (256 + (int)((byte)(num3 >> 16 & 255U))) * 4);
			num7 = BitConverter.ToUInt32(base.e(), (512 + (int)((byte)(num3 >> 8 & 255U))) * 4);
			num8 = BitConverter.ToUInt32(base.e(), (768 + (int)((byte)(num3 & 255U))) * 4);
			num2 = (num2 ^ BitConverter.ToUInt32(base.e(), num + 4) ^ (num5 + num6 ^ num7) + num8);
			num += 8;
		}
		BitConverter.GetBytes(DecUtil.SwapInteger(num3 ^ BitConverter.ToUInt32(base.e(), num))).CopyTo(A_0, A_1);
		BitConverter.GetBytes(DecUtil.SwapInteger(num2)).CopyTo(A_0, A_1 + 4);
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0001374C File Offset: 0x0001274C
	protected override void b(byte[] A_0, int A_1)
	{
		int num = CipherUtil.Blowfish_Data.Length * 4 + CipherUtil.Blowfish_Key.Length * 4 - 4;
		uint num2 = BitConverter.ToUInt32(A_0, A_1);
		uint num3 = BitConverter.ToUInt32(base.e(), num);
		uint num4 = DecUtil.SwapInteger(num2) ^ num3;
		num2 = BitConverter.ToUInt32(A_0, A_1 + 4);
		uint num5 = DecUtil.SwapInteger(num2);
		for (int i = 0; i <= 7; i++)
		{
			num -= 8;
			num2 = BitConverter.ToUInt32(base.e(), (int)((byte)(num4 >> 24) * 4));
			num3 = BitConverter.ToUInt32(base.e(), (256 + (int)((byte)(num4 >> 16 & 255U))) * 4);
			uint num6 = BitConverter.ToUInt32(base.e(), (512 + (int)((byte)(num4 >> 8 & 255U))) * 4);
			uint num7 = BitConverter.ToUInt32(base.e(), (768 + (int)((byte)(num4 & 255U))) * 4);
			num5 = (num5 ^ BitConverter.ToUInt32(base.e(), num + 4) ^ (num2 + num3 ^ num6) + num7);
			num2 = BitConverter.ToUInt32(base.e(), (int)((byte)(num5 >> 24) * 4));
			num3 = BitConverter.ToUInt32(base.e(), (256 + (int)((byte)(num5 >> 16 & 255U))) * 4);
			num6 = BitConverter.ToUInt32(base.e(), (512 + (int)((byte)(num5 >> 8 & 255U))) * 4);
			num7 = BitConverter.ToUInt32(base.e(), (768 + (int)((byte)(num5 & 255U))) * 4);
			num4 = (num4 ^ BitConverter.ToUInt32(base.e(), num) ^ (num2 + num3 ^ num6) + num7);
		}
		num -= 4;
		num2 = DecUtil.SwapInteger(num5 ^ BitConverter.ToUInt32(base.e(), num));
		BitConverter.GetBytes(num2).CopyTo(A_0, A_1);
		num3 = DecUtil.SwapInteger(num4);
		BitConverter.GetBytes(num3).CopyTo(A_0, A_1 + 4);
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00013914 File Offset: 0x00012914
	public override void a(byte[] A_0, int A_1, byte[] A_2)
	{
		byte[] array = new byte[8];
		base.a(A_1);
		byte[] array2 = DecUtil.Copy2DArrayToFlatArray(CipherUtil.Blowfish_Data);
		int length = CipherUtil.Blowfish_Data.Length;
		array2.CopyTo(base.e(), 0);
		DecUtil.IntArrayToByteArray(CipherUtil.Blowfish_Key).CopyTo(base.e(), length * 4);
		int i = 0;
		for (int j = 0; j <= 17; j++)
		{
			int num = ((int)A_0[i % A_1] << 24) + ((int)A_0[(i + 1) % A_1] << 16) + ((int)A_0[(i + 2) % A_1] << 8) + (int)A_0[(i + 3) % A_1];
			int value = BitConverter.ToInt32(base.e(), length * 4 + j * 4) ^ num;
			BitConverter.GetBytes(value).CopyTo(base.e(), length * 4 + j * 4);
			i = (i + 4) % A_1;
		}
		for (int j = 0; j <= 8; j++)
		{
			this.a(array, 0);
			int value2 = DecUtil.SwapInteger(BitConverter.ToInt32(array, 0));
			BitConverter.GetBytes(value2).CopyTo(base.e(), (length + j * 2) * 4);
			value2 = DecUtil.SwapInteger(BitConverter.ToInt32(array, 4));
			BitConverter.GetBytes(value2).CopyTo(base.e(), (length + j * 2 + 1) * 4);
		}
		for (int j = 0; j <= 3; j++)
		{
			for (i = 0; i <= 127; i++)
			{
				this.a(array, 0);
				int value2 = DecUtil.SwapInteger(BitConverter.ToInt32(array, 0));
				BitConverter.GetBytes(value2).CopyTo(base.e(), (j * 256 + i * 2) * 4);
				value2 = DecUtil.SwapInteger(BitConverter.ToInt32(array, 4));
				BitConverter.GetBytes(value2).CopyTo(base.e(), (j * 256 + i * 2 + 1) * 4);
			}
		}
		array.Initialize();
		this.b(A_2);
	}
}
