using System;
using System.IO;
using Aspose.Words.NS016;

namespace Aspose.Words.NS003
{
	// Token: 0x02000091 RID: 145
	internal class c00004c
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x00012120 File Offset: 0x00010320
		internal static Shading m00008a(BinaryReader p0, Shading p1)
		{
			if (p1 == null)
			{
				p1 = new Shading();
			}
			int num = (int)p0.ReadUInt16();
			p1.ForegroundPatternColor = c00004d.m000098((enum000049)(num & 31));
			p1.BackgroundPatternColor = c00004d.m000098((enum000049)((num & 992) >> 5));
			p1.Texture = (TextureIndex)((num & 64512) >> 10);
			return p1;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00012174 File Offset: 0x00010374
		internal static Shading m00008b(BinaryReader p0, Shading p1)
		{
			if (p1 == null)
			{
				p1 = new Shading();
			}
			p1.ForegroundPatternColor = c00004d.m00009d(p0.ReadInt32());
			p1.BackgroundPatternColor = c00004d.m00009d(p0.ReadInt32());
			p1.Texture = (TextureIndex)p0.ReadUInt16();
			return p1;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x000121B0 File Offset: 0x000103B0
		internal static void m00008c(Shading p0, BinaryWriter p1)
		{
			int num = 0;
			num |= (int)c00004d.m000097(p0.ForegroundPatternColor);
			num |= (int)((int)c00004d.m000097(p0.BackgroundPatternColor) << 5);
			num |= (int)((int)p0.Texture << 10);
			p1.Write((ushort)num);
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000121F4 File Offset: 0x000103F4
		internal static void m00008d(Shading p0, BinaryWriter p1)
		{
			p1.Write(c00004d.m00009c(p0.ForegroundPatternColor));
			p1.Write(c00004d.m00009c(p0.BackgroundPatternColor));
			p1.Write((ushort)p0.Texture);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00012228 File Offset: 0x00010428
		internal static void m000006(Shading p0, BinaryWriter p1, bool p2)
		{
			if (p2)
			{
				c00004c.m00008d(p0, p1);
				return;
			}
			c00004c.m00008c(p0, p1);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0001223C File Offset: 0x0001043C
		internal static int m00008e(bool p0)
		{
			if (!p0)
			{
				return 2;
			}
			return 10;
		}

		// Token: 0x04000443 RID: 1091
		internal const int f0000af = 2;

		// Token: 0x04000444 RID: 1092
		internal const int f0000b0 = 10;
	}
}
