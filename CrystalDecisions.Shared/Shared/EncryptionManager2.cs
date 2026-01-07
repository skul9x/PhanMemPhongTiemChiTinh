using System;
using System.Text;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200000B RID: 11
	[CLSCompliant(true)]
	public class EncryptionManager2
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00003EA8 File Offset: 0x00002EA8
		public byte[] EncryptData(string inStr)
		{
			byte[] array = null;
			byte[] array2 = this.EncodeString(inStr);
			byte[] result;
			if (array2 == null || array2.Length == 0)
			{
				array = new byte[0];
				result = array;
			}
			else
			{
				int num = EncryptionManager2.LengthInAscii(array2.Length) + 4;
				EncryptionManager2.DoEncryptPassword(ref array2, EncryptionManager2.GLOBALE_SCHEMA);
				array = new byte[num];
				array[0] = 122;
				num--;
				EncryptionManager2.BinToAscii(array2, 1, ref array, ref num);
				byte[] array3 = new byte[num + 1];
				Array.Copy(array, array3, num + 1);
				result = array3;
			}
			return result;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003F34 File Offset: 0x00002F34
		public string DecryptData(byte[] bIn)
		{
			string result;
			if (bIn == null || bIn.Length == 0)
			{
				result = string.Empty;
			}
			else if (bIn[0] != 122)
			{
				result = string.Empty;
			}
			else
			{
				byte[] sourceArray = new byte[0];
				int num = 0;
				EncryptionManager2.AsciiToBin(bIn, 1, ref sourceArray, ref num);
				sourceArray = new byte[num];
				EncryptionManager2.AsciiToBin(bIn, 1, ref sourceArray, ref num);
				byte[] array = new byte[num];
				Array.Copy(sourceArray, array, num);
				EncryptionManager2.DoDecryptPassword(ref array, EncryptionManager2.GLOBALE_SCHEMA);
				string text = this.DecodeString(array);
				result = text;
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003FCC File Offset: 0x00002FCC
		public static string EncryptDataToBase64String(string inStr)
		{
			string result;
			if (inStr == null || inStr.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				EncryptionManager2 encryptionManager = new EncryptionManager2();
				byte[] inArray = encryptionManager.EncryptData(inStr);
				string text = Convert.ToBase64String(inArray);
				result = text;
			}
			return result;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004018 File Offset: 0x00003018
		public static string DecryptDataFromBase64String(string inStr)
		{
			string result;
			if (inStr == null || inStr.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				byte[] bIn = Convert.FromBase64String(inStr);
				EncryptionManager2 encryptionManager = new EncryptionManager2();
				string text = encryptionManager.DecryptData(bIn);
				result = text;
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004064 File Offset: 0x00003064
		private static void DoEncryptPassword(ref byte[] bInOut, int schema)
		{
			int i = 0;
			int num = bInOut.Length;
			while (i < num)
			{
				int j;
				for (j = (i + 1) % 43 + 19 * (i / 43) + 10; j < 0; j += 128)
				{
				}
				byte keyChar = EncryptionManager2.getKeyChar(schema, j % 128);
				bInOut[i] = ~(~keyChar ^ bInOut[i]);
				i++;
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000040CC File Offset: 0x000030CC
		private static void DoDecryptPassword(ref byte[] bInOut, int schema)
		{
			int i = 0;
			int num = bInOut.Length;
			while (i < num)
			{
				int j;
				for (j = (i + 1) % 43 + 19 * (i / 43) + 10; j < 0; j += 128)
				{
				}
				byte keyChar = EncryptionManager2.getKeyChar(schema, j % 128);
				bInOut[i] ^= keyChar;
				i++;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004134 File Offset: 0x00003134
		private static byte getKeyChar(int schema, int iChar)
		{
			if (schema == 0)
			{
			}
			return EncryptionManager2.SearchFilesInterval[(iChar + 32) % 128];
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004164 File Offset: 0x00003164
		private static bool BinToAscii(byte[] bIn, int startOut, ref byte[] bOut, ref int lengthOut)
		{
			byte[] array = new byte[3];
			int num = bIn.Length;
			int num2 = EncryptionManager2.LengthInAscii(num);
			array[0] = EncryptionManager2.LOBYTE(EncryptionManager2.HIWORD(num));
			array[1] = EncryptionManager2.HIBYTE(EncryptionManager2.LOWORD(num));
			array[2] = EncryptionManager2.LOBYTE(EncryptionManager2.LOWORD(num));
			bool result;
			if (lengthOut < num2)
			{
				lengthOut = num2;
				result = false;
			}
			else
			{
				EncryptionManager2.Pack3(array, 0, bOut, startOut);
				startOut += 4;
				int i;
				for (i = 0; i < num - 2; i += 3)
				{
					EncryptionManager2.Pack3(bIn, i, bOut, startOut);
					startOut += 4;
				}
				array[0] = 0;
				array[1] = 0;
				array[2] = 0;
				if (num - i != 0)
				{
					for (int j = 0; j < num - i; j++)
					{
						array[j] = bIn[j + i];
					}
					EncryptionManager2.Pack3(array, 0, bOut, startOut);
				}
				lengthOut = num2;
				result = true;
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004254 File Offset: 0x00003254
		private static bool AsciiToBin(byte[] bIn, int startIn, ref byte[] bOut, ref int lengthOut)
		{
			int num = bIn.Length;
			byte[] array = new byte[3];
			bool result;
			if (EncryptionManager2.isASCII4(bIn, startIn))
			{
				EncryptionManager2.UnPack3(bIn, startIn, array, 0);
				int num2 = (int)array[0] << 16 | (int)array[1] << 8 | (int)array[2];
				if (bIn.Length - startIn != EncryptionManager2.LengthInAscii(num2))
				{
					lengthOut = 0;
					result = false;
				}
				else if (lengthOut < num2 + 3)
				{
					lengthOut = num2 + 3;
					result = false;
				}
				else
				{
					int i = 4 + startIn;
					int num3 = 0;
					while (i < num)
					{
						if (!EncryptionManager2.isASCII4(bIn, i))
						{
							lengthOut = 0;
							return false;
						}
						EncryptionManager2.UnPack3(bIn, i, bOut, num3);
						i += 4;
						num3 += 3;
					}
					lengthOut = num2;
					result = true;
				}
			}
			else
			{
				lengthOut = 0;
				result = false;
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004334 File Offset: 0x00003334
		private byte[] EncodeString(string str)
		{
			return Encoding.Unicode.GetBytes(str);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004354 File Offset: 0x00003354
		private string DecodeString(byte[] bytes)
		{
			return Encoding.Unicode.GetString(bytes);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004374 File Offset: 0x00003374
		private static byte HIBYTE(short s)
		{
			return (byte)(s >> 8 & 255);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004390 File Offset: 0x00003390
		private static short HIWORD(int l)
		{
			return (short)(l >> 16 & 65535);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000043B0 File Offset: 0x000033B0
		private static byte LOBYTE(short s)
		{
			return (byte)s;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000043C4 File Offset: 0x000033C4
		private static short LOWORD(int l)
		{
			return (short)l;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000043D8 File Offset: 0x000033D8
		private static int LengthInAscii(int cbBin)
		{
			int num = cbBin + 2;
			num /= 3;
			num *= 4;
			return num + 4;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004400 File Offset: 0x00003400
		private static void Pack3(byte[] InBuf, int startIn, byte[] OutBuf, int startOut)
		{
			OutBuf[startOut] = (InBuf[startIn] & 63);
			OutBuf[1 + startOut] = (byte)(InBuf[startIn] >> 2 & 48);
			int num = 1 + startOut;
			OutBuf[num] |= (InBuf[1 + startIn] & 15);
			OutBuf[2 + startOut] = (byte)(InBuf[1 + startIn] >> 4 & 15);
			int num2 = 2 + startOut;
			OutBuf[num2] |= (byte)(InBuf[2 + startIn] >> 2 & 48);
			OutBuf[3 + startOut] = (InBuf[2 + startIn] & 63);
			OutBuf[startOut] += EncryptionManager2.ZERO;
			int num3 = 1 + startOut;
			OutBuf[num3] += EncryptionManager2.ZERO;
			int num4 = 2 + startOut;
			OutBuf[num4] += EncryptionManager2.ZERO;
			int num5 = 3 + startOut;
			OutBuf[num5] += EncryptionManager2.ZERO;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000044F0 File Offset: 0x000034F0
		private static void UnPack3(byte[] InBuf, int startIn, byte[] OutBuf, int startOut)
		{
			byte[] array = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				array[i] = InBuf[i + startIn];
				byte[] array2 = array;
				int num = i;
				array2[num] -= EncryptionManager2.ZERO;
			}
			OutBuf[startOut] = (byte)((int)array[0] | (int)(array[1] & 48) << 2);
			OutBuf[1 + startOut] = (byte)((int)(array[1] & 15) | (int)(array[2] & 15) << 4);
			OutBuf[2 + startOut] = (byte)((int)array[3] | (int)(array[2] & 48) << 2);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004570 File Offset: 0x00003570
		private static bool isASCII4(byte[] ach, int index)
		{
			int num = 192;
			return ((int)(ach[index] - EncryptionManager2.ZERO) & num) == 0 && ((int)(ach[1 + index] - EncryptionManager2.ZERO) & num) == 0 && ((int)(ach[2 + index] - EncryptionManager2.ZERO) & num) == 0 && ((int)(ach[3 + index] - EncryptionManager2.ZERO) & num) == 0;
		}

		// Token: 0x0400003F RID: 63
		private static int GLOBALE_SCHEMA = 800;

		// Token: 0x04000040 RID: 64
		private static byte ZERO = 48;

		// Token: 0x04000041 RID: 65
		private static byte[] SearchFilesInterval = new byte[]
		{
			84,
			241,
			152,
			115,
			46,
			134,
			52,
			36,
			198,
			148,
			82,
			39,
			166,
			91,
			97,
			139,
			211,
			167,
			242,
			231,
			107,
			235,
			141,
			233,
			112,
			217,
			13,
			17,
			62,
			144,
			169,
			226,
			127,
			205,
			56,
			175,
			246,
			72,
			145,
			38,
			229,
			202,
			69,
			52,
			191,
			199,
			252,
			94,
			52,
			36,
			198,
			38,
			229,
			202,
			13,
			17,
			62,
			233,
			198,
			148,
			91,
			199,
			233,
			89,
			134,
			130,
			4,
			247,
			211,
			86,
			244,
			58,
			100,
			175,
			211,
			47,
			182,
			195,
			170,
			182,
			120,
			77,
			58,
			15,
			131,
			247,
			106,
			104,
			139,
			91,
			211,
			42,
			58,
			211,
			77,
			137,
			95,
			158,
			233,
			239,
			143,
			127,
			212,
			221,
			218,
			173,
			66,
			141,
			97,
			144,
			139,
			100,
			252,
			1,
			2,
			48,
			49,
			50,
			233,
			131,
			236,
			86,
			236,
			91,
			95,
			19,
			233,
			141
		};
	}
}
