using System;
using System.IO;

namespace ComponentAce.Compression.Libs.PPMd
{
	// Token: 0x02000004 RID: 4
	public class Coder
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00008427 File Offset: 0x00007427
		public static void RangeEncoderInitialize()
		{
			Coder.c = 0U;
			Coder.e = uint.MaxValue;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00008438 File Offset: 0x00007438
		public static void RangeEncoderNormalize(Stream stream)
		{
			for (;;)
			{
				if ((Coder.c ^ Coder.c + Coder.e) >= 16777216U)
				{
					if (Coder.e >= 32768U)
					{
						break;
					}
					Coder.e = ((uint)(-(uint)((ulong)Coder.c)) & 32767U);
				}
				stream.WriteByte((byte)(Coder.c >> 24));
				Coder.e <<= 8;
				Coder.c <<= 8;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000084A7 File Offset: 0x000074A7
		public static void RangeEncodeSymbol()
		{
			Coder.c += Coder.LowCount * (Coder.e /= Coder.Scale);
			Coder.e *= Coder.HighCount - Coder.LowCount;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000084E1 File Offset: 0x000074E1
		public static void RangeShiftEncodeSymbol(int rangeShift)
		{
			Coder.c += Coder.LowCount * (Coder.e >>= rangeShift);
			Coder.e *= Coder.HighCount - Coder.LowCount;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000851C File Offset: 0x0000751C
		public static void RangeEncoderFlush(Stream stream)
		{
			for (uint num = 0U; num < 4U; num += 1U)
			{
				stream.WriteByte((byte)(Coder.c >> 24));
				Coder.c <<= 8;
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008550 File Offset: 0x00007550
		public static void RangeDecoderInitialize(Stream stream)
		{
			Coder.c = 0U;
			Coder.d = 0U;
			Coder.e = uint.MaxValue;
			for (uint num = 0U; num < 4U; num += 1U)
			{
				Coder.d = (Coder.d << 8 | (uint)((byte)stream.ReadByte()));
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00008590 File Offset: 0x00007590
		public static void RangeDecoderNormalize(Stream stream)
		{
			for (;;)
			{
				if ((Coder.c ^ Coder.c + Coder.e) >= 16777216U)
				{
					if (Coder.e >= 32768U)
					{
						break;
					}
					Coder.e = ((uint)(-(uint)((ulong)Coder.c)) & 32767U);
				}
				Coder.d = (Coder.d << 8 | (uint)((byte)stream.ReadByte()));
				Coder.e <<= 8;
				Coder.c <<= 8;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00008604 File Offset: 0x00007604
		public static bool SafeRangeDecoderNormalize(Stream stream)
		{
			uint num = Coder.c;
			uint num2 = Coder.e;
			uint num3 = 16777216U;
			uint num4 = 32768U;
			uint num5 = Coder.d;
			long position = stream.Position;
			for (;;)
			{
				if ((num ^ num + num2) >= num3)
				{
					if (num2 >= num4)
					{
						goto IL_6B;
					}
					num2 = ((uint)(-(uint)((ulong)num)) & num4 - 1U);
				}
				int num6 = stream.ReadByte();
				if (num6 == -1)
				{
					break;
				}
				num5 = (num5 << 8 | (uint)((byte)num6));
				num2 <<= 8;
				num <<= 8;
			}
			stream.Seek(position, SeekOrigin.Begin);
			return false;
			IL_6B:
			Coder.c = num;
			Coder.e = num2;
			Coder.d = num5;
			return true;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00008690 File Offset: 0x00007690
		public static uint RangeGetCurrentCount()
		{
			return (Coder.d - Coder.c) / (Coder.e /= Coder.Scale);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000086AF File Offset: 0x000076AF
		public static uint RangeGetCurrentShiftCount(int rangeShift)
		{
			return (Coder.d - Coder.c) / (Coder.e >>= rangeShift);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000086CD File Offset: 0x000076CD
		public static void RangeRemoveSubrange()
		{
			Coder.c += Coder.e * Coder.LowCount;
			Coder.e *= Coder.HighCount - Coder.LowCount;
		}

		// Token: 0x04000044 RID: 68
		private const uint a = 16777216U;

		// Token: 0x04000045 RID: 69
		private const uint b = 32768U;

		// Token: 0x04000046 RID: 70
		private static uint c;

		// Token: 0x04000047 RID: 71
		private static uint d;

		// Token: 0x04000048 RID: 72
		private static uint e;

		// Token: 0x04000049 RID: 73
		public static uint LowCount;

		// Token: 0x0400004A RID: 74
		public static uint HighCount;

		// Token: 0x0400004B RID: 75
		public static uint Scale;
	}
}
