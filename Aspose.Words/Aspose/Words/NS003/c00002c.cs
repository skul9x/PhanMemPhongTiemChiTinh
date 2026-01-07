using System;
using System.IO;
using System.Text;
using Aspose.Words.NS011;

namespace Aspose.Words.NS003
{
	// Token: 0x0200008E RID: 142
	internal class c00002c
	{
		// Token: 0x06000718 RID: 1816 RVA: 0x000117F4 File Offset: 0x0000F9F4
		private c00002c()
		{
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00011818 File Offset: 0x0000FA18
		internal static Encoding m00004e(bool p0)
		{
			if (!p0)
			{
				return c00002c.f000047;
			}
			return c00002c.f000046;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00011828 File Offset: 0x0000FA28
		internal static string m00004f(BinaryReader p0, bool p1, bool p2)
		{
			if (p1)
			{
				int count = (int)(p0.ReadUInt16() * 2);
				byte[] bytes = p0.ReadBytes(count);
				string @string = c00002c.m00004e(p1).GetString(bytes);
				if (p2)
				{
					p0.ReadUInt16();
				}
				return @string;
			}
			int count2 = (int)p0.ReadByte();
			byte[] bytes2 = p0.ReadBytes(count2);
			string string2 = c00002c.m00004e(p1).GetString(bytes2);
			if (p2)
			{
				p0.ReadByte();
			}
			return string2;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00011890 File Offset: 0x0000FA90
		internal static int m000050(string p0, BinaryWriter p1, bool p2, bool p3)
		{
			int num = (int)p1.BaseStream.Position;
			string text = (p0 != null) ? p0 : "";
			if (p2)
			{
				p1.Write((ushort)text.Length);
				byte[] bytes = c00002c.m00004e(true).GetBytes(text);
				p1.Write(bytes);
				if (p3)
				{
					p1.Write(0);
				}
			}
			else
			{
				byte b = (byte)Math.Min(text.Length, 255);
				p1.Write(b);
				byte[] bytes2 = c00002c.m00004e(false).GetBytes(text);
				p1.Write(bytes2, 0, (int)b);
				if (p3)
				{
					p1.Write(0);
				}
			}
			return (int)p1.BaseStream.Position - num;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00011930 File Offset: 0x0000FB30
		internal static string m000051(BinaryReader p0, int p1)
		{
			int num = (int)p0.BaseStream.Position;
			int num2 = (int)(p0.ReadUInt16() * 2);
			num2 = Math.Min(num2, p1 - 2);
			byte[] bytes = p0.ReadBytes(num2);
			string @string = c00002c.f000046.GetString(bytes);
			p0.BaseStream.Position = (long)(num + p1);
			return @string;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00011984 File Offset: 0x0000FB84
		internal static void m000052(string p0, BinaryWriter p1, byte p2)
		{
			int val = (int)(p2 / 2 - 1);
			int num = Math.Min(p0.Length, val);
			p1.Write((ushort)num);
			byte[] bytes = c00002c.f000046.GetBytes(p0);
			int num2 = num * 2;
			p1.Write(bytes, 0, num2);
			int num3 = (int)p2 - num2 - 2;
			p1.Write(new byte[num3]);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000119DC File Offset: 0x0000FBDC
		internal static string m000053(BinaryReader p0, int p1)
		{
			if (p1 == 0)
			{
				return string.Empty;
			}
			byte[] bytes = p0.ReadBytes(p1);
			return c00002c.f000046.GetString(bytes, 0, p1 - 2);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00011A0C File Offset: 0x0000FC0C
		internal static string m000054(BinaryReader p0)
		{
			int p = p0.ReadInt32();
			return c00002c.m000053(p0, p);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00011A28 File Offset: 0x0000FC28
		internal static string m000055(BinaryReader p0)
		{
			int p = p0.ReadInt32() * 2;
			return c00002c.m000053(p0, p);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00011A48 File Offset: 0x0000FC48
		internal static int m000056(string p0, BinaryWriter p1)
		{
			byte[] array = new byte[c00002c.m000059(p0)];
			c00002c.f000046.GetBytes(p0, 0, p0.Length, array, 0);
			p1.Write(array);
			return array.Length;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00011A80 File Offset: 0x0000FC80
		internal static void m000057(string p0, BinaryWriter p1)
		{
			p1.Write(c00002c.m00005a(p0));
			c00002c.m000056(p0, p1);
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00011A98 File Offset: 0x0000FC98
		internal static void m000058(string p0, BinaryWriter p1)
		{
			p1.Write(c00002c.m000059(p0));
			c00002c.m000056(p0, p1);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00011AB0 File Offset: 0x0000FCB0
		internal static int m000059(string p0)
		{
			return c00002c.m00005a(p0) * 2;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00011ABC File Offset: 0x0000FCBC
		internal static int m00005a(string p0)
		{
			return p0.Length + 1;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00011AC8 File Offset: 0x0000FCC8
		internal static string m00005b(BinaryReader p0, int p1)
		{
			if (p1 == 0)
			{
				return string.Empty;
			}
			byte[] bytes = p0.ReadBytes(p1);
			return c00002c.f000047.GetString(bytes, 0, p1 - 1);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00011AF8 File Offset: 0x0000FCF8
		internal static string m00005c(BinaryReader p0)
		{
			int p = p0.ReadInt32();
			return c00002c.m00005b(p0, p);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00011B14 File Offset: 0x0000FD14
		internal static char[] m00005d(BinaryReader p0, bool p1, int p2)
		{
			byte[] bytes = p0.ReadBytes(p1 ? (p2 * 2) : p2);
			return c00002c.m00004e(p1).GetChars(bytes);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00011B40 File Offset: 0x0000FD40
		internal static enum0000b5 m00005e(enum0000b5 p0)
		{
			switch (p0)
			{
			case enum0000b5.f000044:
				return enum0000b5.f0004d7;
			case enum0000b5.f000045:
				return enum0000b5.f0004d8;
			}
			throw new InvalidOperationException(string.Intern("Requested text box subdocument type for invalid current subdocument type."));
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00011B78 File Offset: 0x0000FD78
		internal static enum00002b m00005f(enum0000b5 p0)
		{
			switch (p0)
			{
			case enum0000b5.f000044:
				return enum00002b.f000044;
			case enum0000b5.f000045:
				return enum00002b.f000045;
			}
			throw new InvalidOperationException(string.Intern("Unexpected subdocument type."));
		}

		// Token: 0x04000433 RID: 1075
		private static readonly Encoding f000046 = Encoding.Unicode;

		// Token: 0x04000434 RID: 1076
		private static readonly Encoding f000047 = Encoding.GetEncoding(1252);
	}
}
