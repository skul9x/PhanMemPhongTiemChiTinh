using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200000D RID: 13
	internal class \u0001\u008F\u0004
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x0000889C File Offset: 0x0000509C
		static \u0001\u008F\u0004()
		{
			try
			{
				\u0001\u008F\u0004.\u0004 = Encoding.GetEncoding(1252);
			}
			catch
			{
				\u0001\u008F\u0004.\u0004 = Encoding.Default;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000088D8 File Offset: 0x000050D8
		internal \u0001\u008F\u0004(Stream stream)
		{
			this.\u0001 = stream;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000088E8 File Offset: 0x000050E8
		internal void \u0005\u0093\u0002(\u0007\u008F\u0004 code)
		{
			MemoryStream output = new MemoryStream();
			this.\u0002 = new BinaryWriter(output);
			this.\u0003 = (ushort)code;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00008910 File Offset: 0x00005110
		internal void Close()
		{
			MemoryStream memoryStream = this.\u0002.BaseStream as MemoryStream;
			byte[] array = memoryStream.ToArray();
			this.\u0001.WriteByte((byte)(this.\u0003 & 255));
			this.\u0001.WriteByte((byte)(this.\u0003 >> 8));
			this.\u0001.WriteByte((byte)(array.Length & 255));
			this.\u0001.WriteByte((byte)(array.Length >> 8));
			this.\u0001.Write(array, 0, array.Length);
			this.\u0002 = null;
			memoryStream.Close();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000089A4 File Offset: 0x000051A4
		internal void Write(byte value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000089B4 File Offset: 0x000051B4
		internal void Write(byte[] value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000089C4 File Offset: 0x000051C4
		internal void Write(byte[] value, int index, int count)
		{
			this.\u0002.Write(value, index, count);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000089D4 File Offset: 0x000051D4
		internal void Write(short value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000089E4 File Offset: 0x000051E4
		internal void Write(int value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000089F4 File Offset: 0x000051F4
		internal void Write(ushort value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00008A04 File Offset: 0x00005204
		internal void Write(uint value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00008A14 File Offset: 0x00005214
		internal void Write(double value)
		{
			this.\u0002.Write(value);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00008A24 File Offset: 0x00005224
		internal void Write(string value)
		{
			this.\u000E\u0098\u0004(null, value, false);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00008A30 File Offset: 0x00005230
		internal void \u0008\u0098\u0004(string value)
		{
			this.\u000E\u0098\u0004(null, value, true);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00008A3C File Offset: 0x0000523C
		internal void Write(C1XLBook book, string value)
		{
			this.\u000E\u0098\u0004(book, value, false);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00008A48 File Offset: 0x00005248
		private void \u000E\u0098\u0004(C1XLBook book, string value, bool byteLength)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (value.Length > 32767)
			{
				value = value.Substring(0, 32767);
			}
			bool flag = false;
			byte[] array = \u0001\u008F\u0004.\u000F\u0098\u0004(value, false, out flag);
			int num = array.Length + 1 + (byteLength ? 1 : 2);
			int num2 = (int)this.\u0002.BaseStream.Length + num;
			if (num2 > 8214)
			{
				this.Close();
				this.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0008);
			}
			if (byteLength)
			{
				this.\u0002.Write((byte)value.Length);
			}
			else
			{
				this.\u0002.Write((short)value.Length);
			}
			int num3 = 8214;
			for (int i = 0; i < array.Length; i += num3)
			{
				if (i > 0)
				{
					this.Close();
					this.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0008);
				}
				int count = Math.Min(num3, array.Length - i);
				byte b = flag ? 0 : 1;
				if (dictionary.Count > 0)
				{
					b |= 8;
				}
				this.\u0002.Write(b);
				if (dictionary.Count > 0)
				{
					this.\u0002.Write((ushort)dictionary.Count);
				}
				this.\u0002.Write(array, i, count);
			}
			if (dictionary.Count > 0)
			{
				foreach (int num4 in dictionary.Keys)
				{
					this.\u0002.Write((ushort)num4);
					this.\u0002.Write((ushort)dictionary[num4]);
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00008BE4 File Offset: 0x000053E4
		private static byte[] \u000F\u0098\u0004(string text, bool unicode, out bool ascii)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text);
			byte[] bytes2 = \u0001\u008F\u0004.\u0004.GetBytes(text);
			ascii = false;
			if (!unicode && bytes.Length == 2 * bytes2.Length)
			{
				ascii = true;
				for (int i = 0; i < bytes2.Length; i++)
				{
					if (bytes[2 * i] != bytes2[i] || bytes[2 * i + 1] != 0)
					{
						ascii = false;
						break;
					}
				}
			}
			if (!ascii)
			{
				return bytes;
			}
			return bytes2;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00008C4C File Offset: 0x0000544C
		internal static bool \u0010\u0098\u0004(string text)
		{
			bool flag;
			\u0001\u008F\u0004.\u000F\u0098\u0004(text, false, out flag);
			return !flag;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00008C68 File Offset: 0x00005468
		internal void \u0011\u0098\u0004(string text, bool unicode)
		{
			bool flag;
			byte[] array = \u0001\u008F\u0004.\u000F\u0098\u0004(text, unicode, out flag);
			this.\u0002.Write(array, 0, array.Length);
		}

		// Token: 0x04000034 RID: 52
		internal Stream \u0001;

		// Token: 0x04000035 RID: 53
		internal BinaryWriter \u0002;

		// Token: 0x04000036 RID: 54
		internal ushort \u0003;

		// Token: 0x04000037 RID: 55
		private static Encoding \u0004;
	}
}
