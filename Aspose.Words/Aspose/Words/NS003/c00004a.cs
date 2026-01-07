using System;
using System.IO;
using Aspose.Words.NS016;

namespace Aspose.Words.NS003
{
	// Token: 0x0200008F RID: 143
	internal class c00004a
	{
		// Token: 0x0600072D RID: 1837 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		internal static Border m00008a(BinaryReader p0, Border p1)
		{
			int p0002ca = (int)p0.ReadByte();
			int num = (int)p0.ReadByte();
			if (num != 255)
			{
				if (p1 == null)
				{
					p1 = new Border();
				}
				p1.LineStyle = (LineStyle)num;
				p1.p0002ca = p0002ca;
				p1.Color = c00004d.m000098((enum000049)p0.ReadByte());
				int num2 = (int)p0.ReadByte();
				p1.p0002cb = (int)((byte)(num2 & 31));
				p1.Shadow = ((num2 & 32) != 0);
				p1.p0002c6 = ((num2 & 64) != 0);
				return p1;
			}
			p0.ReadByte();
			p0.ReadByte();
			return null;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00011C48 File Offset: 0x0000FE48
		internal static Border m00008b(BinaryReader p0, Border p1)
		{
			int p2 = p0.ReadInt32();
			int p0002ca = (int)p0.ReadByte();
			int num = (int)p0.ReadByte();
			if (num != 255)
			{
				if (p1 == null)
				{
					p1 = new Border();
				}
				p1.Color = c00004d.m00009d(p2);
				p1.p0002ca = p0002ca;
				p1.LineStyle = (LineStyle)num;
				int num2 = (int)p0.ReadByte();
				p1.p0002cb = (int)((byte)(num2 & 31));
				p1.Shadow = ((num2 & 32) != 0);
				p1.p0002c6 = ((num2 & 64) != 0);
				p0.ReadByte();
				return p1;
			}
			p0.ReadByte();
			p0.ReadByte();
			return null;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00011CE0 File Offset: 0x0000FEE0
		internal static void m00008c(Border p0, BinaryWriter p1, bool p2)
		{
			if (p0 != null)
			{
				p1.Write((byte)p0.p0002ca);
				p1.Write((byte)p0.LineStyle);
				p1.Write((byte)c00004d.m000097(p0.Color));
				int num = 0;
				num |= (p2 ? p0.p0002cb : 0);
				num |= ((p0.Shadow ? 32 : 0) | (p0.p0002c6 ? 64 : 0));
				p1.Write((byte)num);
				return;
			}
			p1.Write(uint.MaxValue);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00011D5C File Offset: 0x0000FF5C
		internal static void m00008d(Border p0, BinaryWriter p1, bool p2)
		{
			if (p0 != null)
			{
				p1.Write(c00004d.m00009c(p0.Color));
				p1.Write((byte)p0.p0002ca);
				p1.Write((byte)p0.LineStyle);
				int num = 0;
				num |= (p2 ? p0.p0002cb : 0);
				num |= ((p0.Shadow ? 32 : 0) | (p0.p0002c6 ? 64 : 0));
				p1.Write((byte)num);
				p1.Write(0);
				return;
			}
			p1.Write(uint.MaxValue);
			p1.Write(uint.MaxValue);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		internal static void m000006(Border p0, BinaryWriter p1, bool p2, bool p3)
		{
			if (p3)
			{
				c00004a.m00008d(p0, p1, p2);
				return;
			}
			c00004a.m00008c(p0, p1, p2);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00011DFC File Offset: 0x0000FFFC
		internal static int m00008e(bool p0)
		{
			if (!p0)
			{
				return 4;
			}
			return 8;
		}

		// Token: 0x04000435 RID: 1077
		internal const int f0000af = 4;

		// Token: 0x04000436 RID: 1078
		internal const int f0000b0 = 8;
	}
}
