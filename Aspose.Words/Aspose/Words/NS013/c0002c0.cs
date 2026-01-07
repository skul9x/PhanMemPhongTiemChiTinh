using System;
using System.IO;
using Aspose.Words.NS057;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C3 RID: 451
	internal class c0002c0
	{
		// Token: 0x0600109B RID: 4251 RVA: 0x0003E7B4 File Offset: 0x0003C9B4
		private c0002c0()
		{
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0003E7BC File Offset: 0x0003C9BC
		public static byte[] m0008c6(byte[] p0, int p1)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				result = c0002c0.m0008c6(memoryStream, p1);
			}
			return result;
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0003E7F8 File Offset: 0x0003C9F8
		public static byte[] m0008c6(Stream p0, int p1)
		{
			return c0002c0.m0008c6(p0, p1, false);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x0003E804 File Offset: 0x0003CA04
		public static byte[] m0008c6(Stream p0, int p1, bool p2)
		{
			if (p1 == 0)
			{
				p1 = (int)p0.Length;
			}
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(p1))
			{
				using (Stream stream = new c000505(p0, new c000517(p2)))
				{
					c0001c3.m000646(stream, memoryStream);
					stream.Flush();
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0003E878 File Offset: 0x0003CA78
		public static byte[] m0007a7(byte[] p0)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				result = c0002c0.m0007a7(memoryStream);
			}
			return result;
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0003E8B0 File Offset: 0x0003CAB0
		public static byte[] m0007a7(Stream p0)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				c0002c0.m0007a7(p0, memoryStream);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0003E8F0 File Offset: 0x0003CAF0
		public static int m0007a7(Stream p0, MemoryStream p1)
		{
			int num = (int)p1.Position;
			int result;
			using (c000511 c = new c000511(p1))
			{
				c0001c3.m000646(p0, c);
				c.Finish();
				result = (int)p1.Position - num;
			}
			return result;
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0003E940 File Offset: 0x0003CB40
		public static Stream m0008c7(c000510 p0)
		{
			MemoryStream memoryStream = new MemoryStream();
			c0002c0.m0008c7(p0, memoryStream);
			return memoryStream;
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0003E95C File Offset: 0x0003CB5C
		public static void m0008c7(c000510 p0, MemoryStream p1)
		{
			c0001c3.m000646(p0, p1);
			p1.Position = 0L;
		}
	}
}
