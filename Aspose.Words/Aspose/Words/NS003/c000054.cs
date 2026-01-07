using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x02000096 RID: 150
	internal class c000054
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x00013BA4 File Offset: 0x00011DA4
		internal static TabStopCollection m00001a(BinaryReader p0, TabStopCollection p1, bool p2)
		{
			p1.HasTolerances = p2;
			int num = (int)p0.ReadByte();
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (int)p0.ReadInt16();
			}
			int[] array2 = null;
			if (p2)
			{
				array2 = new int[num];
				for (int j = 0; j < num; j++)
				{
					array2[j] = (int)p0.ReadInt16();
				}
			}
			for (int k = 0; k < num; k++)
			{
				TabStop tabStop = new TabStop(array[k], TabAlignment.Clear, TabLeader.None);
				if (p2)
				{
					tabStop.ToleranceTwips = array2[k];
				}
				p1.Add(tabStop);
			}
			int num2 = (int)p0.ReadByte();
			int[] array3 = new int[num2];
			for (int l = 0; l < num2; l++)
			{
				array3[l] = (int)p0.ReadInt16();
			}
			byte[] array4 = new byte[num2];
			Stream baseStream = p0.BaseStream;
			if (baseStream.Position < baseStream.Length)
			{
				for (int m = 0; m < num2; m++)
				{
					array4[m] = p0.ReadByte();
				}
			}
			for (int n = 0; n < num2; n++)
			{
				TabStop tabStop2 = new TabStop(array3[n], (TabAlignment)(array4[n] & 7), (TabLeader)((array4[n] & 56) >> 3));
				if (tabStop2.Alignment == (TabAlignment)5)
				{
					tabStop2.Alignment = TabAlignment.Left;
				}
				tabStop2.Undocumented40 = ((array4[n] & 64) != 0);
				p1.Add(tabStop2);
			}
			return p1;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00013D00 File Offset: 0x00011F00
		internal static void m000006(TabStopCollection p0, c00009b p1)
		{
			if (p0.Count == 0)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < p0.Count; i++)
			{
				if (p0[i].IsClear)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
			bool hasTolerances = p0.HasTolerances;
			p1.m000197(hasTolerances ? enum000097.f000304 : enum000097.f000303);
			int num3 = 1 + num * 2 + (hasTolerances ? (num * 2) : 0) + 1 + num2 * 2 + num2;
			p1.Write((byte)num3);
			p1.Write((byte)num);
			for (int j = 0; j < p0.Count; j++)
			{
				if (p0[j].IsClear)
				{
					p1.Write((short)p0.GetPositionTwipsByIndex(j));
				}
			}
			if (hasTolerances)
			{
				for (int k = 0; k < p0.Count; k++)
				{
					TabStop tabStop = p0[k];
					if (tabStop.IsClear)
					{
						p1.Write((short)tabStop.ToleranceTwips);
					}
				}
			}
			p1.Write((byte)num2);
			for (int l = 0; l < p0.Count; l++)
			{
				if (!p0[l].IsClear)
				{
					p1.Write((short)p0.GetPositionTwipsByIndex(l));
				}
			}
			for (int m = 0; m < p0.Count; m++)
			{
				TabStop tabStop2 = p0[m];
				if (!tabStop2.IsClear)
				{
					int num4 = 0;
					num4 |= (int)tabStop2.Alignment;
					num4 |= (int)((int)tabStop2.Leader << 3);
					num4 |= (tabStop2.Undocumented40 ? 64 : 0);
					p1.Write((byte)num4);
				}
			}
		}
	}
}
