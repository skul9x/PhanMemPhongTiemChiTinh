using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x0200009F RID: 159
	internal class c00008e
	{
		// Token: 0x060007C8 RID: 1992 RVA: 0x00019284 File Offset: 0x00017484
		internal static void m00001a(BinaryReader p0, int p1, int p2, c00008f p3, string p4)
		{
			if (p1 == 0)
			{
				return;
			}
			int p5 = (p1 - 4) / (4 + p2);
			bool flag = c00008e.f00000d;
			c00008e.m00001a(p0, p5, p3);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000192AC File Offset: 0x000174AC
		internal static void m00001a(BinaryReader p0, int p1, c00008f p2)
		{
			int num = p1 + 1;
			bool flag = c00008e.f00000d;
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = p0.ReadInt32();
				bool flag2 = c00008e.f00000d;
			}
			bool flag3 = c00008e.f00000d;
			for (int j = 0; j < p1; j++)
			{
				p2(p0, array[j], array[j + 1]);
			}
		}

		// Token: 0x0400047A RID: 1146
		internal static bool f00000d;
	}
}
