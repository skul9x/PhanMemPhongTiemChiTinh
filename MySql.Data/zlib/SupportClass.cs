using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace zlib
{
	// Token: 0x02000045 RID: 69
	internal class SupportClass
	{
		// Token: 0x06000358 RID: 856 RVA: 0x00014CFF File Offset: 0x00013CFF
		public static long Identity(long literal)
		{
			return literal;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00014D02 File Offset: 0x00013D02
		public static ulong Identity(ulong literal)
		{
			return literal;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00014D05 File Offset: 0x00013D05
		public static float Identity(float literal)
		{
			return literal;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00014D08 File Offset: 0x00013D08
		public static double Identity(double literal)
		{
			return literal;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00014D0B File Offset: 0x00013D0B
		public static int URShift(int number, int bits)
		{
			if (number >= 0)
			{
				return number >> bits;
			}
			return (number >> bits) + (2 << ~bits);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00014D26 File Offset: 0x00013D26
		public static int URShift(int number, long bits)
		{
			return SupportClass.URShift(number, (int)bits);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00014D30 File Offset: 0x00013D30
		public static long URShift(long number, int bits)
		{
			if (number >= 0L)
			{
				return number >> bits;
			}
			return (number >> bits) + (2L << ~bits);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00014D4D File Offset: 0x00013D4D
		public static long URShift(long number, long bits)
		{
			return SupportClass.URShift(number, (int)bits);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00014D58 File Offset: 0x00013D58
		public static int ReadInput(Stream sourceStream, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			byte[] array = new byte[target.Length];
			int num = sourceStream.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = array[i];
			}
			return num;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00014D9C File Offset: 0x00013D9C
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00014DDE File Offset: 0x00013DDE
		public static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00014DEB File Offset: 0x00013DEB
		public static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00014DF8 File Offset: 0x00013DF8
		public static void Serialize(Stream stream, object objectToSend)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(stream, objectToSend);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00014E14 File Offset: 0x00013E14
		public static void Serialize(BinaryWriter binaryWriter, object objectToSend)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(binaryWriter.BaseStream, objectToSend);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00014E34 File Offset: 0x00013E34
		public static object Deserialize(BinaryReader binaryReader)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			return binaryFormatter.Deserialize(binaryReader.BaseStream);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00014E53 File Offset: 0x00013E53
		public static void WriteStackTrace(Exception throwable, TextWriter stream)
		{
			stream.Write(throwable.StackTrace);
			stream.Flush();
		}
	}
}
