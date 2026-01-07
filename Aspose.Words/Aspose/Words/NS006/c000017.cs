using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS041;

namespace Aspose.Words.NS006
{
	// Token: 0x020000D2 RID: 210
	internal class c000017
	{
		// Token: 0x060008D4 RID: 2260 RVA: 0x00022948 File Offset: 0x00020B48
		internal void m000023(c0001f5 p0, string p1, string p2)
		{
			Stream input = p0.p00016e.m000603(p1);
			BinaryReader binaryReader = new BinaryReader(input);
			int num = binaryReader.ReadInt32();
			int num2 = num;
			if (num2 != 65537)
			{
				switch (num2)
				{
				case 131074:
				case 131075:
					throw new UnsupportedFileFormatException("The document is encrypted using the RC4 CryptoAPI Encryption and this not currently supported.");
				default:
					throw new InvalidOperationException("Unexpected encryption version.");
				}
			}
			else
			{
				byte[] p3 = binaryReader.ReadBytes(16);
				byte[] array = new byte[64];
				binaryReader.Read(array, 0, 16);
				byte[] p4 = binaryReader.ReadBytes(16);
				if (!this.m000034(p2, p3, array, p4))
				{
					throw new IncorrectPasswordException(string.Intern("The document password is incorrect."));
				}
				c00000f p5 = new c00000f();
				this.m000032(p0, p1, p5);
				this.m000032(p0, "WordDocument", p5);
				this.m000032(p0, "Data", p5);
				return;
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00022A20 File Offset: 0x00020C20
		private void m000032(c0001f5 p0, string p1, c00000f p2)
		{
			Stream stream = (MemoryStream)p0.p00016e[p1];
			if (stream == null)
			{
				return;
			}
			stream.Position = 0L;
			Stream stream2 = new MemoryStream();
			uint num = 0U;
			this.m000033(num, p2);
			byte[] array = new byte[16];
			int num2 = 0;
			while ((long)num2 < stream.Length)
			{
				int num3 = stream.Read(array, 0, array.Length);
				p2.m000023(array, num3);
				stream2.Write(array, 0, num3);
				num2 += num3;
				if (num2 % 512 == 0)
				{
					num += 1U;
					this.m000033(num, p2);
				}
			}
			stream2.Position = 0L;
			p0.p00016e[p1] = stream2;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00022AC8 File Offset: 0x00020CC8
		private void m000033(uint p0, c00000f p1)
		{
			byte[] array = new byte[64];
			Array.Copy(this.f000036.p000005, array, 5);
			array[5] = (byte)(p0 & 255U);
			array[6] = (byte)(p0 >> 8 & 255U);
			array[7] = (byte)(p0 >> 16 & 255U);
			array[8] = (byte)(p0 >> 24 & 255U);
			array[9] = 128;
			array[56] = 72;
			c000013 c = new c000013();
			c.m000024(array, 64);
			c.m000026();
			p1.m000022(c.p000005);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00022B54 File Offset: 0x00020D54
		private bool m000034(string p0, byte[] p1, byte[] p2, byte[] p3)
		{
			c000013 c = new c000013();
			byte[] array = c000017.m000035(p0);
			c.m000024(array, 64);
			c.m000026();
			int num = 0;
			int sourceIndex = 0;
			int num2 = 5;
			while (num != 16)
			{
				if (64 - num < 5)
				{
					num2 = 64 - num;
				}
				Array.Copy(c.p000005, sourceIndex, array, num, num2);
				num += num2;
				if (num == 64)
				{
					this.f000036.m000024(array, 64);
					sourceIndex = num2;
					num2 = 5 - num2;
					num = 0;
				}
				else
				{
					sourceIndex = 0;
					num2 = 5;
					Array.Copy(p1, 0, array, num, 16);
					num += 16;
				}
			}
			array[16] = 128;
			c00026d.m0007f1(array, 0, 17, 47);
			array[56] = 128;
			array[57] = 10;
			this.f000036.m000024(array, 64);
			this.f000036.m000026();
			c00000f c00000f = new c00000f();
			this.m000033(0U, c00000f);
			c00000f.m000023(p2, 16);
			c00000f.m000023(p3, 16);
			p2[16] = 128;
			c00026d.m0007f1(p2, 0, 17, 47);
			p2[56] = 128;
			c000013 c2 = new c000013();
			c2.m000024(p2, 64);
			c2.m000026();
			return c00026d.m0007f2(c2.p000005, p3, 16);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00022C88 File Offset: 0x00020E88
		private static byte[] m000035(string p0)
		{
			if (p0 == null)
			{
				p0 = "";
			}
			byte[] array = new byte[64];
			int num = Math.Min(p0.Length, 28);
			Encoding.Unicode.GetBytes(p0, 0, num, array, 0);
			array[2 * num] = 128;
			array[56] = (byte)(num << 4);
			return array;
		}

		// Token: 0x040007EB RID: 2027
		private readonly c000013 f000036 = new c000013();
	}
}
