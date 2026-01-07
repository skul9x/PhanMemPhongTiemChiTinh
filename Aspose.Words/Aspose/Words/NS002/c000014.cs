using System;
using System.IO;
using Aspose.Words.NS003;
using Aspose.Words.NS013;

namespace Aspose.Words.NS002
{
	// Token: 0x02000086 RID: 134
	internal class c000014
	{
		// Token: 0x060006F4 RID: 1780 RVA: 0x00011210 File Offset: 0x0000F410
		private c000014()
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00011218 File Offset: 0x0000F418
		internal static string m00001a(BinaryReader p0)
		{
			int num = (int)p0.ReadUInt16();
			int num2 = num & 32767;
			bool flag = (num & 32768) == 0;
			if (num2 > 0)
			{
				int count = flag ? (num2 * 2) : num2;
				byte[] bytes = p0.ReadBytes(count);
				return c00002c.m00004e(flag).GetString(bytes);
			}
			return "";
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001126C File Offset: 0x0000F46C
		internal static void m000006(BinaryWriter p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				p0.Write((ushort)p1.Length);
				byte[] bytes = c00002c.m00004e(true).GetBytes(p1);
				p0.Write(bytes);
				return;
			}
			p0.Write(0);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000112AC File Offset: 0x0000F4AC
		internal static int m000031(string p0)
		{
			if (c0001c3.m00064e(p0))
			{
				return 2 + p0.Length * 2;
			}
			return 2;
		}
	}
}
