using System;
using System.Collections;

namespace ComponentAce.Encryption
{
	// Token: 0x0200000D RID: 13
	public class DecUtil
	{
		// Token: 0x0600010C RID: 268 RVA: 0x000089EB File Offset: 0x000079EB
		public static int TableFind(char Value, string Table, int Len)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000089F2 File Offset: 0x000079F2
		public static int ROL(uint Value, int Shift)
		{
			return (int)(Value << Shift | Value >> 32 - Shift);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00008A04 File Offset: 0x00007A04
		public static int ROLADD(int Value, int Add, int Shift)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00008A0B File Offset: 0x00007A0B
		public static int ROLSUB(int Value, int Sub, int Shift)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008A12 File Offset: 0x00007A12
		public static int ROR(int Value, int Shift)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00008A19 File Offset: 0x00007A19
		public static int RORADD(int Value, int Add, int Shift)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008A20 File Offset: 0x00007A20
		public static int RORSUB(int Value, int Sub, int Shift)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00008A27 File Offset: 0x00007A27
		public static void SwapIntBuf(object Source, object Dest, int Count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00008A2E File Offset: 0x00007A2E
		public static void BSwapIntBuf(object Source, object Dest, int Count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008A35 File Offset: 0x00007A35
		public static int SwapBits(int Value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008A3C File Offset: 0x00007A3C
		public static int LSBit(int Value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00008A43 File Offset: 0x00007A43
		public static int MSBit(int Value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00008A4A File Offset: 0x00007A4A
		public static int OneBit(int Value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00008A51 File Offset: 0x00007A51
		public static int MemCompare(object P1, object P2, int Size)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00008A58 File Offset: 0x00007A58
		public static void XORBuffers(byte[] Src1, int Src1Offset, byte[] Src2, int Src2Offset, int Size, byte[] Dest, int DestOffset)
		{
			while (Size > 0)
			{
				Dest[DestOffset++] = (Src1[Src1Offset++] ^ Src2[Src2Offset++]);
				Size--;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008A83 File Offset: 0x00007A83
		public static void DoProgress(object Sender, int Current, int Maximal)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00008A88 File Offset: 0x00007A88
		public static int RndXORBuffer(int Seed, ref byte[] Buffer, int Size)
		{
			return 0;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00008A98 File Offset: 0x00007A98
		public static int RndTimeSeed()
		{
			return 0;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00008AA8 File Offset: 0x00007AA8
		public static ushort CRC16(ushort CRC, object Data, int DataSize)
		{
			return 0;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00008AB8 File Offset: 0x00007AB8
		public static int SwapInteger(int i)
		{
			byte b = (byte)(i >> 24 & 255);
			byte b2 = (byte)(i >> 16 & 255);
			byte b3 = (byte)(i >> 8 & 255);
			byte b4 = (byte)(i & 255);
			return (int)b + ((int)b2 << 8) + ((int)b3 << 16) + ((int)b4 << 24);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00008B00 File Offset: 0x00007B00
		public static uint SwapInteger(uint i)
		{
			byte b = (byte)(i >> 24 & 255U);
			byte b2 = (byte)(i >> 16 & 255U);
			byte b3 = (byte)(i >> 8 & 255U);
			byte b4 = (byte)(i & 255U);
			return (uint)((int)b + ((int)b2 << 8) + ((int)b3 << 16) + ((int)b4 << 24));
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00008B48 File Offset: 0x00007B48
		public static byte[] GetTestVector()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00008B50 File Offset: 0x00007B50
		public static byte[] Copy2DArrayToFlatArray(uint[,] source)
		{
			byte[] array = new byte[(source.GetUpperBound(0) - source.GetLowerBound(0) + 1) * (source.GetUpperBound(1) - source.GetLowerBound(1) + 1) * 4];
			for (int i = source.GetLowerBound(0); i <= source.GetUpperBound(0); i++)
			{
				for (int j = source.GetLowerBound(1); j <= source.GetUpperBound(1); j++)
				{
					int index = ((source.GetUpperBound(1) - source.GetLowerBound(1) + 1) * i + j) * 4;
					BitConverter.GetBytes(source[i, j]).CopyTo(array, index);
				}
			}
			return array;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00008BE8 File Offset: 0x00007BE8
		public static byte[] IntArrayToByteArray(uint[] source)
		{
			byte[] array = new byte[source.Length * 4];
			for (int i = 0; i < source.Length; i++)
			{
				BitConverter.GetBytes(source[i]).CopyTo(array, i * 4);
			}
			return array;
		}

		// Token: 0x040000B7 RID: 183
		public const int fmtDEFAULT = -1;

		// Token: 0x040000B8 RID: 184
		public const int fmtNONE = 0;

		// Token: 0x040000B9 RID: 185
		public const int fmtCOPY = 1;

		// Token: 0x040000BA RID: 186
		public const int fmtHEX = 16;

		// Token: 0x040000BB RID: 187
		public const int fmtHEXL = 1016;

		// Token: 0x040000BC RID: 188
		public const int fmtMIME64 = 4196;

		// Token: 0x040000BD RID: 189
		public const int fmtUU = 21845;

		// Token: 0x040000BE RID: 190
		public const int fmtXX = 22616;

		// Token: 0x040000BF RID: 191
		public const bool InitTestIsOk = true;

		// Token: 0x040000C0 RID: 192
		public const ushort IdentityBase = 4660;

		// Token: 0x040000C1 RID: 193
		public const object Progress = null;

		// Token: 0x040000C2 RID: 194
		public const int FCPUType = 0;

		// Token: 0x040000C3 RID: 195
		public const ArrayList FStrFMTs = null;

		// Token: 0x040000C4 RID: 196
		public const int FStrFMT = 4196;
	}
}
