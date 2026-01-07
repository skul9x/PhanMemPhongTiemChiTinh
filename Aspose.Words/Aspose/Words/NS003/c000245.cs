using System;
using System.Collections.Specialized;
using System.IO;
using Aspose.Words.Fonts;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS026;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B7 RID: 183
	internal class c000245
	{
		// Token: 0x06000862 RID: 2146 RVA: 0x0001F3C0 File Offset: 0x0001D5C0
		internal c000245(FontInfoCollection fontInfos, c000051 revisionAuthors, ListCollection lists)
		{
			this.f000b85 = lists;
			this.f000b86 = new c000059(null, revisionAuthors);
			this.f0004dc = new c00005a(fontInfos, revisionAuthors);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0001F3EC File Offset: 0x0001D5EC
		internal void m00001a(c0000b1 p0, BinaryReader p1)
		{
			this.f0004bb = p0;
			this.f000053 = p1;
			this.m00077f();
			this.m000788();
			this.m00078f();
			this.m000791();
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0001F414 File Offset: 0x0001D614
		internal void m000006(c0000b1 p0, BinaryWriter p1)
		{
			this.f0004bb = p0;
			this.f0000c2 = p1;
			this.f0004bb.f000439 = (int)this.f0000c2.BaseStream.Position;
			this.f0004bb.f00043a = this.m000780();
			this.f0004bb.f00043b = (int)this.f0000c2.BaseStream.Position;
			this.f0004bb.f00043c = this.m000789();
			this.f0004bb.f00045d = (int)this.f0000c2.BaseStream.Position;
			this.f0004bb.f00045e = this.m000790();
			this.f0004bb.f00046d = (int)this.f0000c2.BaseStream.Position;
			this.f0004bb.f00046e = this.m000792();
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0001F4E4 File Offset: 0x0001D6E4
		private void m00077f()
		{
			if (this.f0004bb.f00043a == 0)
			{
				return;
			}
			this.f000053.BaseStream.Position = (long)this.f0004bb.f000439;
			int num = (int)this.f000053.ReadInt16();
			for (int i = 0; i < num; i++)
			{
				this.f000b85.m000c19(this.m000349());
			}
			for (int j = 0; j < num; j++)
			{
				c000236 p = this.f000b85.m000c1a(j);
				this.m000782(p);
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0001F564 File Offset: 0x0001D764
		private int m000780()
		{
			if (this.f000b85.p0002f5 == 0)
			{
				return 0;
			}
			int num = (int)this.f0000c2.BaseStream.Position;
			this.f0000c2.Write((short)this.f000b85.p0002f5);
			for (int i = 0; i < this.f000b85.p0002f5; i++)
			{
				this.m000781(this.f000b85.m000c1a(i));
			}
			int result = (int)this.f0000c2.BaseStream.Position - num;
			for (int j = 0; j < this.f000b85.p0002f5; j++)
			{
				this.m000783(this.f000b85.m000c1a(j));
			}
			return result;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0001F610 File Offset: 0x0001D810
		private c000236 m000349()
		{
			int listDefId = this.f000053.ReadInt32();
			int templateCode = this.f000053.ReadInt32();
			int[] array = new int[9];
			bool flag = true;
			for (int i = 0; i < 9; i++)
			{
				array[i] = (int)this.f000053.ReadInt16();
				if (array[i] != 0)
				{
					flag = false;
				}
			}
			if (flag)
			{
				for (int j = 0; j < 9; j++)
				{
					array[j] = 4095;
				}
			}
			int num = (int)this.f000053.ReadUInt16();
			enum0001cf listType;
			if ((num & 1) != 0)
			{
				listType = enum0001cf.f00098d;
			}
			else if ((num & 16) != 0)
			{
				listType = enum0001cf.f00098f;
			}
			else
			{
				listType = enum0001cf.f00098e;
			}
			c000236 c = new c000236(this.f000b85.Document, listDefId, listType, templateCode);
			for (int k = 0; k < c.p0001a0.Count; k++)
			{
				c.p0001a0.m000c1e(k).f0015d8 = array[k];
			}
			return c;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001F6F8 File Offset: 0x0001D8F8
		private void m000781(c000236 p0)
		{
			this.f0000c2.Write(p0.p00019a);
			this.f0000c2.Write(p0.p00019c);
			for (int i = 0; i < 9; i++)
			{
				int num = (i < p0.p0001a0.Count) ? p0.p0001a0.m000c1e(i).f0015d8 : 4095;
				this.f0000c2.Write((short)num);
			}
			int num2 = 0;
			switch (p0.p00019b)
			{
			case enum0001cf.f00098d:
				num2 |= 1;
				break;
			case enum0001cf.f00098e:
				break;
			case enum0001cf.f00098f:
				num2 |= 16;
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown list type."));
			}
			this.f0000c2.Write((ushort)num2);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0001F7B4 File Offset: 0x0001D9B4
		private void m000782(c000236 p0)
		{
			for (int i = 0; i < p0.p0001a0.Count; i++)
			{
				this.m00034a(p0.p0001a0[i]);
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0001F7EC File Offset: 0x0001D9EC
		private void m000783(c000236 p0)
		{
			for (int i = 0; i < p0.p0001a0.Count; i++)
			{
				this.m000785(p0.p0001a0[i]);
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0001F824 File Offset: 0x0001DA24
		private void m00034a(ListLevel p0)
		{
			p0.m000c27(this.f000053.ReadInt32());
			p0.NumberStyle = (NumberStyle)this.f000053.ReadByte();
			int num = (int)this.f000053.ReadByte();
			p0.Alignment = (ListLevelAlignment)(num & 3);
			p0.IsLegal = ((num & 4) != 0);
			bool flag = (num & 8) != 0;
			p0.f0015db = ((num & 16) != 0);
			p0.f0015dc = ((num & 32) != 0);
			p0.f0015da = ((num & 64) != 0);
			p0.f0015d9 = ((num & 128) != 0);
			this.f000053.ReadBytes(9);
			p0.TrailingCharacter = (ListTrailingCharacter)this.f000053.ReadByte();
			p0.f0015dd = this.f000053.ReadInt32();
			p0.f0015de = this.f000053.ReadInt32();
			int grpprlSize = (int)this.f000053.ReadByte();
			int grpprlSize2 = (int)this.f000053.ReadByte();
			int p = (int)(this.f000053.ReadInt16() - 1);
			if (flag)
			{
				p0.m000c29(p);
			}
			c000094 c = new c000094(this.f000053, grpprlSize2);
			this.f000b86.m00001a(c.p00005d, p0.p00017d, null);
			c000094 c2 = new c000094(this.f000053, grpprlSize);
			this.f0004dc.m00001a(c2.p00005d, p0.p00017e, null);
			p0.m000c2b(c00002c.m00004f(this.f000053, true, false));
			c000245.m000784(p0);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0001F9A0 File Offset: 0x0001DBA0
		private static void m000784(ListLevel p0)
		{
			object obj = p0.p00017e.m0006cd(490);
			object obj2 = p0.p00017e.m0006cd(480);
			if (obj != null && obj2 != null)
			{
				enum00005e enum00005e = (enum00005e)obj;
				if ((enum00005e & enum00005e.f0000e4) != enum00005e.f0000e3)
				{
					p0.p0002f8 = (int)obj2;
				}
			}
			p0.p00017e.m000071(490);
			p0.p00017e.m000071(480);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0001FA10 File Offset: 0x0001DC10
		private void m000785(ListLevel p0)
		{
			this.f0000c2.Write(p0.StartAt);
			this.f0000c2.Write((byte)p0.NumberStyle);
			int num = 0;
			num |= (int)((byte)p0.Alignment);
			num |= (p0.IsLegal ? 4 : 0);
			num |= (p0.p0002fc ? 8 : 0);
			num |= (p0.f0015db ? 16 : 0);
			num |= (p0.f0015dc ? 32 : 0);
			num |= (p0.f0015da ? 64 : 0);
			num |= (p0.f0015d9 ? 128 : 0);
			this.f0000c2.Write((byte)num);
			byte[] buffer = c000245.m000787(p0.NumberFormat);
			this.f0000c2.Write(buffer);
			this.f0000c2.Write((byte)p0.TrailingCharacter);
			this.f0000c2.Write(p0.f0015dd);
			this.f0000c2.Write(p0.f0015de);
			c000245.m000786(p0);
			c00009c c00009c = this.f0004dc.m000006(p0.p00017e, null);
			this.f0000c2.Write((byte)c00009c.p00005d.Length);
			c0000a3 c0000a = this.f000b86.m000006(p0.p00017d, null);
			this.f0000c2.Write((byte)c0000a.p00005d.Length);
			int num2 = p0.p0002fc ? (p0.RestartAfterLevel + 1) : 0;
			this.f0000c2.Write((short)num2);
			this.f0000c2.Write(c0000a.p00005d);
			this.f0000c2.Write(c00009c.p00005d);
			c00002c.m000050(p0.NumberFormat, this.f0000c2, true, false);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0001FBB4 File Offset: 0x0001DDB4
		private static void m000786(ListLevel p0)
		{
			c0001fe p00017e = p0.p00017e;
			if (p0.p0002f9)
			{
				p00017e.SetAttr(480, p0.p0002f8);
				p00017e.SetAttr(490, enum00005e.f0000e4);
				return;
			}
			p00017e.SetAttr(480, 0);
			p00017e.SetAttr(490, enum00005e.f0000e3);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0001FC1C File Offset: 0x0001DE1C
		private static byte[] m000787(string p0)
		{
			byte[] array = new byte[9];
			int num = 0;
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] < '\t')
				{
					array[num] = (byte)(i + 1);
					num++;
					if (num >= array.Length)
					{
						break;
					}
				}
			}
			return array;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0001FC64 File Offset: 0x0001DE64
		private void m000788()
		{
			if (this.f0004bb.f00043c == 0)
			{
				return;
			}
			this.f000053.BaseStream.Seek((long)this.f0004bb.f00043b, SeekOrigin.Begin);
			int num = this.f000053.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int p = i + 1;
				this.f000b85.m000c18(this.m00034b(p));
			}
			for (int j = 0; j < num; j++)
			{
				this.m00078b(this.f000b85[j]);
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0001FCEC File Offset: 0x0001DEEC
		private int m000789()
		{
			if (this.f000b85.Count == 0)
			{
				return 0;
			}
			int num = (int)this.f0000c2.BaseStream.Position;
			this.f0000c2.Write(this.f000b85.Count);
			for (int i = 0; i < this.f000b85.Count; i++)
			{
				this.m00078a(this.f000b85[i]);
			}
			for (int j = 0; j < this.f000b85.Count; j++)
			{
				this.m00078c(this.f000b85[j]);
			}
			return (int)this.f0000c2.BaseStream.Position - num;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0001FD98 File Offset: 0x0001DF98
		private List m00034b(int p0)
		{
			List list = new List(this.f000b85.Document, p0);
			list.p00019a = this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			int num = Math.Min((int)this.f000053.ReadByte(), 9);
			for (int i = 0; i < num; i++)
			{
				list.p0002f3.Add(new c000237(this.f000b85.Document, i));
			}
			this.f000053.ReadByte();
			this.f000053.ReadInt16();
			return list;
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0001FE38 File Offset: 0x0001E038
		private void m00078a(List p0)
		{
			this.f0000c2.Write(p0.p00019a);
			this.f0000c2.Write(0);
			this.f0000c2.Write(0);
			this.f0000c2.Write((byte)p0.p0002f3.Count);
			this.f0000c2.Write(0);
			this.f0000c2.Write(0);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001FEA0 File Offset: 0x0001E0A0
		private void m00078b(List p0)
		{
			this.f000053.ReadInt32();
			foreach (object obj in p0.p0002f3)
			{
				c000237 p = (c000237)obj;
				this.m00078d(p);
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001FF08 File Offset: 0x0001E108
		private void m00078c(List p0)
		{
			this.f0000c2.Write(uint.MaxValue);
			foreach (object obj in p0.p0002f3)
			{
				c000237 p = (c000237)obj;
				this.m00078e(p);
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0001FF70 File Offset: 0x0001E170
		private void m00078d(c000237 p0)
		{
			p0.f000b51 = this.f000053.ReadInt32();
			int num = (int)this.f000053.ReadByte();
			p0.f000b52 = ((num & 16) != 0);
			p0.f000b53 = ((num & 32) != 0);
			p0.f000b54 = (int)this.f000053.ReadInt16();
			p0.f000b55 = (int)this.f000053.ReadByte();
			if (p0.f000b53)
			{
				this.m00034a(p0.p000093);
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		private void m00078e(c000237 p0)
		{
			this.f0000c2.Write(p0.f000b51);
			int num = 0;
			num |= p0.p000093.p0002fb;
			num |= (p0.f000b52 ? 16 : 0);
			num |= (p0.f000b53 ? 32 : 0);
			this.f0000c2.Write((byte)num);
			this.f0000c2.Write((short)p0.f000b54);
			this.f0000c2.Write((byte)p0.f000b55);
			if (p0.f000b53)
			{
				this.m000785(p0.p000093);
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00020084 File Offset: 0x0001E284
		private void m00078f()
		{
			StringCollection stringCollection = new StringCollection();
			this.f000053.BaseStream.Seek((long)this.f0004bb.f00045d, SeekOrigin.Begin);
			c00001c.m00001a(this.f000053, this.f0004bb.f00045e, stringCollection);
			int num = Math.Min(stringCollection.Count, this.f000b85.p0002f5);
			for (int i = 0; i < num; i++)
			{
				c000236 c = this.f000b85.m000c1a(i);
				c.p0000a1 = stringCollection[i];
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0002010C File Offset: 0x0001E30C
		private int m000790()
		{
			StringCollection stringCollection = new StringCollection();
			for (int i = 0; i < this.f000b85.p0002f5; i++)
			{
				stringCollection.Add(this.f000b85.m000c1a(i).p0000a1);
			}
			return c00001c.m000006(this.f0000c2, stringCollection);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002015C File Offset: 0x0001E35C
		private void m000791()
		{
			if (this.f0004bb.f00046e == 0)
			{
				return;
			}
			this.f000053.BaseStream.Position = (long)this.f0004bb.f00046d;
			this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			int num = this.f000053.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int p = (int)this.f000053.ReadInt16();
				int num2 = (int)this.f000053.ReadUInt16();
				int p00019f = num2 & 4095;
				c000236 c = this.f000b85.m000c1a(p);
				c.p00019f = p00019f;
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000201FC File Offset: 0x0001E3FC
		private int m000792()
		{
			if (this.f000b85.p0002f5 == 0)
			{
				return 0;
			}
			int num = (int)this.f0000c2.BaseStream.Position;
			this.f0000c2.Write(0);
			this.f0000c2.Write(0);
			this.f0000c2.Write(0);
			for (int i = 0; i < this.f000b85.p0002f5; i++)
			{
				c000236 c = this.f000b85.m000c1a(i);
				this.f0000c2.Write((short)i);
				int num2 = c.p00019f;
				if (c.p00019d)
				{
					num2 |= 4096;
				}
				this.f0000c2.Write((short)num2);
			}
			int num3 = (int)this.f0000c2.BaseStream.Position;
			int num4 = num3 - num;
			this.f0000c2.BaseStream.Position = (long)num;
			this.f0000c2.Write(num4);
			this.f0000c2.Write(6);
			this.f0000c2.Write(this.f000b85.p0002f5);
			this.f0000c2.BaseStream.Position = (long)num3;
			return num4;
		}

		// Token: 0x04000618 RID: 1560
		private readonly ListCollection f000b85;

		// Token: 0x04000619 RID: 1561
		private readonly c000059 f000b86;

		// Token: 0x0400061A RID: 1562
		private readonly c00005a f0004dc;

		// Token: 0x0400061B RID: 1563
		private c0000b1 f0004bb;

		// Token: 0x0400061C RID: 1564
		private BinaryReader f000053;

		// Token: 0x0400061D RID: 1565
		private BinaryWriter f0000c2;
	}
}
