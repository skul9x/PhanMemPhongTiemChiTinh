using System;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS040;
using Aspose.Words.NS073;

namespace Aspose.Words.NS074
{
	// Token: 0x0200060E RID: 1550
	internal class c000685
	{
		// Token: 0x06003B48 RID: 15176 RVA: 0x0013CBA0 File Offset: 0x0013ADA0
		public static c00066d m001215(c0001d4 p0)
		{
			c00066d c00066d = c000671.m00115e(p0.p0000a1, p0.p0000ce, false);
			if (c00066d == null)
			{
				c00066d = c000671.m00115e("Times New Roman", p0.p0000ce, false);
			}
			return c00066d;
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x0013CBD8 File Offset: 0x0013ADD8
		public static c0001f2 m001216(c00066d p0, string p1)
		{
			byte[] p2;
			using (FileStream fileStream = File.OpenRead(p0.p00052f))
			{
				p2 = c0001c3.m000647(fileStream);
			}
			return c000685.m001216(p2, p1);
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x0013CC1C File Offset: 0x0013AE1C
		public static c0001f2 m001216(c000670 p0, string p1)
		{
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				p0.m0011d4(memoryStream, true);
				buffer = memoryStream.GetBuffer();
			}
			return c000685.m001216(buffer, p1);
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x0013CC64 File Offset: 0x0013AE64
		private static c0001f2 m001216(byte[] p0, string p1)
		{
			byte[] array = c000685.m001217(p0, p1);
			c0001f2 c0001f = new c0001f2(p1, "application/vnd.ms-package.obfuscated-opentype");
			c0001f.p0000a4.Write(array, 0, array.Length);
			return c0001f;
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x0013CC98 File Offset: 0x0013AE98
		private static byte[] m001217(byte[] p0, string p1)
		{
			byte[] array = c000685.m001218(p1);
			for (int i = 0; i < 32; i++)
			{
				int num = array.Length - i % array.Length - 1;
				int num2 = i;
				p0[num2] ^= array[num];
			}
			return p0;
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x0013CCD8 File Offset: 0x0013AED8
		private static byte[] m001218(string p0)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(p0);
			string text = new Guid(fileNameWithoutExtension).ToString("N");
			byte[] array = new byte[16];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
			}
			return array;
		}
	}
}
