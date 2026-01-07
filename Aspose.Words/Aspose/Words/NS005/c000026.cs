using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS058;

namespace Aspose.Words.NS005
{
	// Token: 0x020000C9 RID: 201
	internal class c000026
	{
		// Token: 0x060008AA RID: 2218 RVA: 0x0002164C File Offset: 0x0001F84C
		internal c000026(c000043 header, c00000e verifier)
		{
			if (header.f000088 != (enum000035.f00005e | enum000035.f000061))
			{
				throw new InvalidOperationException("Unexpected encryption flags.");
			}
			if (header.f00008a != enum000033.f000057 && header.f00008a != enum000033.f000058 && header.f00008a != enum000033.f000059)
			{
				throw new InvalidOperationException("Unexpected encryption algorithm id.");
			}
			if (header.f00008b != enum000010.f00001d)
			{
				throw new InvalidOperationException("Unexpected encryption algorithm hash id.");
			}
			this.f00003e = header;
			this.f00003f = verifier;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x000216CC File Offset: 0x0001F8CC
		internal void m000034(string p0)
		{
			c000525 c = new c000525();
			byte[] p = this.m000046(this.f00003e.f00008c, c, p0);
			this.m000045(p);
			byte[] p2 = this.f000040.TransformFinalBlock(this.f00003f.f000017, 0, this.f00003f.f000017.Length);
			byte[] p3 = this.f000040.TransformFinalBlock(this.f00003f.f000019, 0, this.f00003f.f000019.Length);
			byte[] p4 = c.m000da1(p2);
			if (!c00026d.m0007f2(p3, p4, this.f00003f.f000018))
			{
				throw new IncorrectPasswordException(string.Intern("The document password is incorrect."));
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00021774 File Offset: 0x0001F974
		internal void m000023(Stream p0, Stream p1)
		{
			p0.Position = 0L;
			BinaryReader binaryReader = new BinaryReader(p0);
			long num = binaryReader.ReadInt64();
			p1.Position = 0L;
			p1.SetLength((long)c0001c3.m000641(num, 512));
			CryptoStream p2 = new CryptoStream(p0, this.f000040, CryptoStreamMode.Read);
			c0001c3.m000646(p2, p1);
			p1.SetLength(num);
			p1.Position = 0L;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x000217D8 File Offset: 0x0001F9D8
		private void m000045(byte[] p0)
		{
			this.f000040 = new RijndaelManaged
			{
				BlockSize = 128,
				KeySize = p0.Length * 8,
				Key = p0,
				IV = p0,
				Mode = CipherMode.ECB,
				Padding = PaddingMode.None
			}.CreateDecryptor();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002182C File Offset: 0x0001FA2C
		private byte[] m000046(int p0, c000525 p1, string p2)
		{
			byte[] p3 = c000026.m000047(p1, p2, this.f00003f.f000016);
			byte[] array = c000026.m000048(p1, 54, p3);
			byte[] array2 = c000026.m000048(p1, 92, p3);
			byte[] array3 = new byte[array.Length + array2.Length];
			array.CopyTo(array3, 0);
			array2.CopyTo(array3, array.Length);
			byte[] array4 = new byte[p0 / 8];
			Array.Copy(array3, 0, array4, 0, array4.Length);
			return array4;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0002189C File Offset: 0x0001FA9C
		private static byte[] m000047(c000525 p0, string p1, byte[] p2)
		{
			if (p1 == null)
			{
				p1 = "";
			}
			byte[] bytes = Encoding.Unicode.GetBytes(p1);
			byte[] array = new byte[p2.Length + bytes.Length];
			p2.CopyTo(array, 0);
			bytes.CopyTo(array, p2.Length);
			byte[] array2 = p0.m000da1(array);
			byte[] array3 = new byte[4 + array2.Length];
			for (int i = 0; i < 50000; i++)
			{
				c0001c3.m00063a(i, array3, 0);
				array2.CopyTo(array3, 4);
				array2 = p0.m000da1(array3);
			}
			array2.CopyTo(array3, 0);
			c0001c3.m00063a(0, array3, array2.Length);
			return p0.m000da1(array3);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00021938 File Offset: 0x0001FB38
		private static byte[] m000048(c000525 p0, byte p1, byte[] p2)
		{
			byte[] array = new byte[64];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = p1;
			}
			for (int j = 0; j < p2.Length; j++)
			{
				array[j] ^= p2[j];
			}
			return p0.m000da1(array);
		}

		// Token: 0x040007B8 RID: 1976
		private readonly c000043 f00003e;

		// Token: 0x040007B9 RID: 1977
		private readonly c00000e f00003f;

		// Token: 0x040007BA RID: 1978
		private ICryptoTransform f000040;
	}
}
