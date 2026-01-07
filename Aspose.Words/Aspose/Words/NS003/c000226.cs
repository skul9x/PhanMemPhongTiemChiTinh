using System;
using System.IO;
using Aspose.Words.Fonts;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B3 RID: 179
	internal class c000226
	{
		// Token: 0x06000844 RID: 2116 RVA: 0x0001C774 File Offset: 0x0001A974
		private c000226()
		{
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0001C798 File Offset: 0x0001A998
		internal static void m00001a(FontInfoCollection p0, c0000b1 p1, BinaryReader p2, BinaryReader p3)
		{
			p2.BaseStream.Position = (long)p1.f0003c5;
			c000226.m00072f(p0, p2, p1.f0003c6);
			p2.BaseStream.Position = (long)p1.f000421;
			c000226.m000730(p0, p2, p1.f000422, p3);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0001C7E4 File Offset: 0x0001A9E4
		private static void m00072f(FontInfoCollection p0, BinaryReader p1, int p2)
		{
			if (p2 == 0)
			{
				return;
			}
			int num = p1.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				p0.m000063(c000226.m000734(p1));
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0001C818 File Offset: 0x0001AA18
		private static void m000730(FontInfoCollection p0, BinaryReader p1, int p2, BinaryReader p3)
		{
			if (p2 == 0)
			{
				return;
			}
			p1.ReadInt16();
			int num = (int)p1.ReadInt16();
			p1.ReadInt32();
			p1.ReadInt16();
			for (int i = 0; i < num; i++)
			{
				int num2 = p1.ReadInt32();
				int index = (int)p1.ReadInt16();
				p1.ReadInt16();
				p1.ReadInt32();
				p3.BaseStream.Position = (long)num2;
				int num3 = p3.ReadInt32();
				int count = num3 - 4;
				p0[index].EmbeddedData = p3.ReadBytes(count);
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0001C89C File Offset: 0x0001AA9C
		internal static void m000006(FontInfoCollection p0, c0000b1 p1, BinaryWriter p2, BinaryWriter p3)
		{
			p1.f0003c5 = (int)p2.BaseStream.Position;
			p1.f0003c6 = c000226.m000731(p0, p2);
			p1.f000421 = (int)p2.BaseStream.Position;
			p1.f000422 = c000226.m000732(p0, p2, p3);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0001C8E8 File Offset: 0x0001AAE8
		private static int m000731(FontInfoCollection p0, BinaryWriter p1)
		{
			int num = (int)p1.BaseStream.Position;
			p1.Write(p0.Count);
			foreach (object obj in p0)
			{
				FontInfo p2 = (FontInfo)obj;
				c000226.m000735(p2, p1);
			}
			return (int)p1.BaseStream.Position - num;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0001C964 File Offset: 0x0001AB64
		private static int m000732(FontInfoCollection p0, BinaryWriter p1, BinaryWriter p2)
		{
			int num = (int)p1.BaseStream.Position;
			p1.Write(0);
			p1.Write((short)c000226.m000733(p0));
			p1.Write(64);
			p1.Write(26);
			for (int i = 0; i < p0.Count; i++)
			{
				FontInfo fontInfo = p0[i];
				if (fontInfo.EmbeddedData != null)
				{
					p1.Write((int)p2.BaseStream.Position);
					p1.Write((short)i);
					p1.Write(0);
					p1.Write(uint.MaxValue);
					int value = fontInfo.EmbeddedData.Length + 4;
					p2.Write(value);
					p2.Write(fontInfo.EmbeddedData);
				}
			}
			return (int)p1.BaseStream.Position - num;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0001CA18 File Offset: 0x0001AC18
		private static int m000733(FontInfoCollection p0)
		{
			int num = 0;
			foreach (object obj in p0)
			{
				FontInfo fontInfo = (FontInfo)obj;
				if (fontInfo.EmbeddedData != null)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0001CA74 File Offset: 0x0001AC74
		private static FontInfo m000734(BinaryReader p0)
		{
			FontInfo fontInfo = new FontInfo();
			int num = (int)p0.BaseStream.Position;
			int num2 = (int)p0.ReadByte();
			int num3 = (int)p0.ReadByte();
			fontInfo.Pitch = (FontPitch)(num3 & 3);
			fontInfo.IsTrueType = ((num3 & 4) != 0);
			fontInfo.Family = (FontFamily)((num3 & 112) >> 4);
			fontInfo.p0002f0 = (int)p0.ReadInt16();
			fontInfo.Charset = (int)p0.ReadByte();
			p0.ReadByte();
			fontInfo.Panose = new byte[10];
			p0.Read(fontInfo.Panose, 0, fontInfo.Panose.Length);
			fontInfo.p0002f1 = new byte[24];
			p0.Read(fontInfo.p0002f1, 0, fontInfo.p0002f1.Length);
			int num4 = (int)p0.BaseStream.Position - num;
			int p = num2 - num4 + 1;
			string text = c00002c.m000053(p0, p);
			int num5 = text.IndexOf('\0');
			if (num5 < 0)
			{
				fontInfo.m000c0d(text);
			}
			else
			{
				fontInfo.m000c0d(text.Substring(0, num5));
				fontInfo.AltName = text.Substring(num5 + 1);
			}
			return fontInfo;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0001CB88 File Offset: 0x0001AD88
		private static void m000735(FontInfo p0, BinaryWriter p1)
		{
			int num = (int)p1.BaseStream.Position;
			p1.Write(0);
			int num2 = 0;
			num2 |= (int)p0.Pitch;
			num2 |= (p0.IsTrueType ? 4 : 0);
			num2 |= (int)((int)p0.Family << 4);
			p1.Write((byte)num2);
			p1.Write((short)p0.p0002f0);
			p1.Write((byte)p0.Charset);
			int num3 = c0001c3.m00064e(p0.AltName) ? (p0.Name.Length + 1) : 0;
			p1.Write((byte)num3);
			p1.Write((p0.Panose != null) ? p0.Panose : c000226.f000b03);
			p1.Write((p0.p0002f1 != null) ? p0.p0002f1 : c000226.f000b04);
			c00002c.m000056(p0.Name, p1);
			if (c0001c3.m00064e(p0.AltName))
			{
				c00002c.m000056(p0.AltName, p1);
			}
			int num4 = (int)p1.BaseStream.Position;
			int num5 = num4 - num - 1;
			p1.BaseStream.Seek((long)num, SeekOrigin.Begin);
			p1.Write((byte)num5);
			p1.BaseStream.Seek((long)num4, SeekOrigin.Begin);
		}

		// Token: 0x04000608 RID: 1544
		private static readonly byte[] f000b03 = new byte[10];

		// Token: 0x04000609 RID: 1545
		private static readonly byte[] f000b04 = new byte[24];
	}
}
