using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS054
{
	// Token: 0x0200044C RID: 1100
	internal class c0004c3
	{
		// Token: 0x0600278D RID: 10125 RVA: 0x000DCE4C File Offset: 0x000DB04C
		private c0004c3()
		{
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000DCE54 File Offset: 0x000DB054
		internal static void m000c8d(Row p0, ArrayList p1)
		{
			if (p1.Count > 0)
			{
				int num = p0.p0000ba.p0006b0 - c000066.m0013f8(p0.p0000ba, p0.FirstCell.p000180);
				int num2 = 0;
				int num3 = 0;
				while (num3 < num && num2 < p1.Count)
				{
					num3 += (int)p1[num2];
					num2++;
				}
				using (IEnumerator enumerator = p0.Cells.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Cell cell = (Cell)obj;
						int num4 = cell.p000180.f001f97;
						int num5 = 0;
						while (num4 > 0 && num2 < p1.Count)
						{
							num5 += (int)p1[num2];
							num2++;
							num4--;
						}
						cell.p000180.p0000e9 = num5;
					}
					return;
				}
			}
			foreach (object obj2 in p0.Cells)
			{
				Cell cell2 = (Cell)obj2;
				int num6 = cell2.p000180.m0013fa();
				p1.Add(num6);
			}
		}
	}
}
