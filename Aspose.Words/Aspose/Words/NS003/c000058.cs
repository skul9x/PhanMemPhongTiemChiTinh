using System;
using System.IO;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS003
{
	// Token: 0x0200009A RID: 154
	internal class c000058
	{
		// Token: 0x060007A1 RID: 1953 RVA: 0x000157F4 File Offset: 0x000139F4
		internal static void m00001a(BinaryReader p0, c000068 p1)
		{
			int num = (int)p0.ReadInt16();
			bool flag = (num & 1) != 0;
			bool flag2 = (num & 2) != 0;
			CellMerge cellMerge;
			if (flag)
			{
				cellMerge = CellMerge.First;
			}
			else if (flag2)
			{
				cellMerge = CellMerge.Previous;
			}
			else
			{
				cellMerge = CellMerge.None;
			}
			p1.SetAttr(3040, cellMerge);
			p1.SetAttr(3050, (TextOrientation)((num & 28) >> 2));
			bool flag3 = (num & 32) != 0;
			bool flag4 = (num & 64) != 0;
			CellMerge cellMerge2;
			if (flag4)
			{
				cellMerge2 = CellMerge.First;
			}
			else if (flag3)
			{
				cellMerge2 = CellMerge.Previous;
			}
			else
			{
				cellMerge2 = CellMerge.None;
			}
			p1.SetAttr(3030, cellMerge2);
			p1.SetAttr(3060, (CellVerticalAlignment)((num & 384) >> 7));
			enum0001bb p2 = (enum0001bb)((num & 1536) >> 9);
			int p3 = (int)p0.ReadInt16();
			p1.SetAttr(3020, c0001b8.m001087(p3, p2));
			p1.SetAttr(3190, (num & 4096) != 0);
			p1.SetAttr(3180, (num & 8192) == 0);
			c000058.m0000d0(p0, p1, 3110);
			c000058.m0000d0(p0, p1, 3120);
			c000058.m0000d0(p0, p1, 3130);
			c000058.m0000d0(p0, p1, 3140);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001593C File Offset: 0x00013B3C
		internal static void m000006(c000068 p0, BinaryWriter p1)
		{
			int num = 0;
			num |= ((p0.p0000b7 == CellMerge.First) ? 1 : 0);
			num |= ((p0.p0000b7 == CellMerge.Previous) ? 2 : 0);
			num |= (int)((int)p0.p00058a << 2);
			num |= ((p0.p0000b8 != CellMerge.None) ? 32 : 0);
			num |= ((p0.p0000b8 == CellMerge.First) ? 64 : 0);
			num |= (int)((int)p0.p0002ef << 7);
			num |= (int)((int)p0.p000030.p00000a << 9);
			num |= (p0.p0006b4 ? 4096 : 0);
			num |= (p0.p0006b3 ? 0 : 8192);
			p1.Write((short)num);
			p1.Write((short)p0.p000030.p0004a5);
			c000058.m0000d1(p0, 3110, p1);
			c000058.m0000d1(p0, 3120, p1);
			c000058.m0000d1(p0, 3130, p1);
			c000058.m0000d1(p0, 3140, p1);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00015A24 File Offset: 0x00013C24
		private static void m0000d0(BinaryReader p0, c000068 p1, int p2)
		{
			Border border = c00004a.m00008a(p0, null);
			if (border == null)
			{
				p1.SetAttr(p2, new Border());
				return;
			}
			if (border.LineStyle != LineStyle.None)
			{
				p1.SetAttr(p2, border);
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00015A5C File Offset: 0x00013C5C
		private static void m0000d1(c000068 p0, int p1, BinaryWriter p2)
		{
			Border border = (Border)p0.m0006ed(p1);
			if (border == null || border.p0002cc)
			{
				p2.Write(0U);
				return;
			}
			if (border.LineStyle == LineStyle.None)
			{
				p2.Write(uint.MaxValue);
				return;
			}
			c00004a.m00008c(border, p2, false);
		}

		// Token: 0x04000464 RID: 1124
		internal const int f0000d5 = 20;
	}
}
