using System;
using System.IO;
using Aspose.Words.Fonts;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B8 RID: 184
	internal class c000246
	{
		// Token: 0x0600087C RID: 2172 RVA: 0x00020314 File Offset: 0x0001E514
		internal c000246(FontInfoCollection fontInfos, c000051 revisionAuthors, StyleCollection styles)
		{
			this.f000b89 = fontInfos;
			this.f000545 = styles;
			this.f000b86 = new c000059(null, revisionAuthors);
			this.f0004dc = new c00005a(this.f000b89, revisionAuthors);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0002036C File Offset: 0x0001E56C
		internal void m00001a(BinaryReader p0, c0000b1 p1)
		{
			if (p1.f0003aa == 0)
			{
				return;
			}
			this.f000053 = p0;
			p0.BaseStream.Position = (long)p1.f0003a9;
			int num = (int)p0.ReadUInt16();
			long position = p0.BaseStream.Position;
			int p2 = (int)p0.ReadUInt16();
			int p3 = (int)p0.ReadUInt16();
			p0.ReadUInt16();
			int num2 = (int)p0.ReadUInt16();
			int num3 = (int)p0.ReadUInt16();
			if (num3 != 15)
			{
				return;
			}
			p0.ReadUInt16();
			c0001fe p4 = this.f000545.p000348;
			p4.p0005a6 = this.f000b89.m000acb((int)p0.ReadInt16());
			p4.p0005a7 = this.f000b89.m000acb((int)p0.ReadInt16());
			p4.p0005a8 = this.f000b89.m000acb((int)p0.ReadInt16());
			p4.p0005a9 = (string)c0001fe.m0012dd(270);
			long num4 = position + (long)num;
			if (p0.BaseStream.Position < num4)
			{
				p4.p0005a9 = this.f000b89.m000acb((int)p0.ReadInt16());
			}
			if (p0.BaseStream.Position < num4)
			{
				if (num2 <= 156)
				{
					this.f000545.p00027d.m000765();
				}
				this.m000794(num2);
			}
			else
			{
				this.f000545.p00027d.m000766();
			}
			if (p0.BaseStream.Position < num4)
			{
				this.m000795();
			}
			p0.BaseStream.Position = num4;
			this.m00048d(p1, p2, p3);
			if (num2 <= 156)
			{
				this.m000793();
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000204F8 File Offset: 0x0001E6F8
		private void m000793()
		{
			c000238 p00027d = this.f000545.p00027d;
			foreach (object obj in this.f000545)
			{
				Style style = (Style)obj;
				if (style.StyleIdentifier != StyleIdentifier.DefaultParagraphFont)
				{
					c000291 c = p00027d.p0001a9.get_p000013(style.StyleIdentifier);
					if (c != null)
					{
						style.p0001d1 = c.p0001d1;
						style.p0001d2 = c.p0001d2;
						style.p0001d4 = c.p0001d4;
						if (c.p0001d5)
						{
							style.p0001d3 = false;
							style.p0001d5 = false;
							c.p0001d3 = false;
							c.p0001d5 = false;
						}
					}
				}
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x000205C4 File Offset: 0x0001E7C4
		private void m000794(int p0)
		{
			this.f000053.ReadUInt16();
			c000238 p00027d = this.f000545.p00027d;
			for (int i = 0; i < p0; i++)
			{
				int num = this.f000053.ReadInt32();
				bool locked = (num & 1) != 0;
				bool semiHidden = (num & 2) != 0;
				bool unhideWhenUsed = (num & 4) != 0;
				bool quickFormat = (num & 8) != 0;
				int uiPriority = num >> 4 & 4095;
				c000291 p = new c000291((StyleIdentifier)i, locked, quickFormat, semiHidden, uiPriority, unhideWhenUsed);
				if (!p00027d.m000764(p))
				{
					p00027d.p0001a9.m000063(p);
				}
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00020660 File Offset: 0x0001E860
		private void m000795()
		{
			int count = this.f000053.ReadInt32();
			byte[] p = this.f000053.ReadBytes(count);
			this.f0004dc.m00001a(p, this.f000545.p000348, this.f000b8b);
			int count2 = this.f000053.ReadInt32();
			byte[] p2 = this.f000053.ReadBytes(count2);
			this.f000b86.m00001a(p2, this.f000545.p000349, this.f000b8a);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000206DC File Offset: 0x0001E8DC
		private void m00048d(c0000b1 p0, int p1, int p2)
		{
			bool p3 = p0.f00037d != 0;
			int num = p0.f0003a9 + p0.f0003aa;
			for (int i = 0; i < p1; i++)
			{
				if (this.f000053.BaseStream.Position >= (long)num)
				{
					return;
				}
				this.m000223(i, p2, p3);
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00020730 File Offset: 0x0001E930
		internal int m000006(BinaryWriter p0)
		{
			this.f0000c2 = p0;
			int p = this.f000545.m000c67();
			int num = (int)this.f0000c2.BaseStream.Position;
			this.f0000c2.Write(0);
			int num2 = (int)this.f0000c2.BaseStream.Position;
			this.m000796(p, 267);
			this.m000797(267);
			this.m000798();
			int num3 = (int)this.f0000c2.BaseStream.Position;
			int num4 = num3 - num2;
			this.f0000c2.BaseStream.Position = (long)num;
			this.f0000c2.Write((ushort)num4);
			this.f0000c2.BaseStream.Position = (long)num3;
			this.m000799(p);
			return (int)this.f0000c2.BaseStream.Position - num;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00020800 File Offset: 0x0001EA00
		private void m000796(int p0, int p1)
		{
			this.f0000c2.Write((ushort)p0);
			this.f0000c2.Write(18);
			this.f0000c2.Write(1);
			this.f0000c2.Write((ushort)p1);
			this.f0000c2.Write(15);
			this.f0000c2.Write(7);
			this.f0000c2.Write((ushort)this.f000b89.m000c0e(this.f000545.p000348.p0005a6));
			this.f0000c2.Write((ushort)this.f000b89.m000c0e(this.f000545.p000348.p0005a7));
			this.f0000c2.Write((ushort)this.f000b89.m000c0e(this.f000545.p000348.p0005a8));
			this.f0000c2.Write((ushort)this.f000b89.m000c0e(this.f000545.p000348.p0005a9));
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x000208F8 File Offset: 0x0001EAF8
		private void m000797(int p0)
		{
			this.f0000c2.Write(4);
			c000238 p00027d = this.f000545.p00027d;
			int num = 0;
			num |= (p00027d.p0001a3 ? 1 : 0);
			num |= (p00027d.p0001a5 ? 2 : 0);
			num |= (p00027d.p0001a7 ? 4 : 0);
			num |= (p00027d.p0001a4 ? 8 : 0);
			num |= p00027d.p0001a6 << 4;
			for (int i = 0; i < p0; i++)
			{
				int num2 = 0;
				c000291 c = p00027d.p0001a9.get_p000013((StyleIdentifier)i);
				if (c != null)
				{
					num2 |= (c.p0001d1 ? 1 : 0);
					num2 |= (c.p0001d3 ? 2 : 0);
					num2 |= (c.p0001d5 ? 4 : 0);
					num2 |= (c.p0001d2 ? 8 : 0);
					num2 |= c.p0001d4 << 4;
				}
				else
				{
					num2 = num;
				}
				this.f0000c2.Write(num2);
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x000209E8 File Offset: 0x0001EBE8
		private void m000798()
		{
			c00009c c00009c = this.f0004dc.m000006(this.f000545.p000348, this.f000b8b);
			this.f0000c2.Write(c00009c.p00005d.Length);
			this.f0000c2.Write(c00009c.p00005d);
			c0000a3 c0000a = this.f000b86.m000006(this.f000545.p000349, this.f000b8a);
			this.f0000c2.Write(c0000a.p00005d.Length);
			this.f0000c2.Write(c0000a.p00005d);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00020A78 File Offset: 0x0001EC78
		private void m000799(int p0)
		{
			int i = 0;
			for (int j = 0; j < this.f000545.Count; j++)
			{
				Style style = this.f000545[j];
				while (i < style.p0002ee)
				{
					this.f0000c2.Write(0);
					i++;
				}
				this.m00079a(style);
				i++;
			}
			while (i < p0)
			{
				this.f0000c2.Write(0);
				i++;
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00020AE8 File Offset: 0x0001ECE8
		private void m000223(int p0, int p1, bool p2)
		{
			int num = (int)this.f000053.ReadUInt16();
			if (num == 0)
			{
				return;
			}
			int num2 = (int)this.f000053.BaseStream.Position;
			int num3 = (int)this.f000053.ReadUInt16();
			StyleIdentifier p3 = (StyleIdentifier)(num3 & 4095);
			bool f = (num3 & 8192) != 0;
			bool f2 = (num3 & 16384) != 0;
			num3 = (int)this.f000053.ReadUInt16();
			StyleType p4 = (StyleType)(num3 & 15);
			Style style = Style.m000c57(p4, p0, p3, null);
			style.p00033c = (num3 >> 4 & 4095);
			style.f001655 = f;
			style.f001656 = f2;
			num3 = (int)this.f000053.ReadUInt16();
			style.p00033d = (num3 >> 4 & 4095);
			this.f000053.ReadUInt16();
			num3 = (int)this.f000053.ReadUInt16();
			style.p000340 = ((num3 & 1) != 0);
			style.p000341 = ((num3 & 2) != 0);
			style.p000345 = ((num3 & 12) != 0);
			style.p000342 = ((num3 & 16) != 0);
			style.p000343 = ((num3 & 32) != 0);
			style.p000344 = ((num3 & 64) != 0);
			style.p0001d3 = ((num3 & 256) != 0);
			style.p0001d1 = ((num3 & 512) != 0);
			style.f001657 = ((num3 & 1024) != 0);
			style.p0001d5 = ((num3 & 2048) != 0);
			style.p0001d2 = ((num3 & 4096) != 0);
			if (p1 > 10)
			{
				num3 = (int)this.f000053.ReadUInt16();
				style.p00033e = (num3 & 4095);
				if (style.p00033e == 0)
				{
					style.p00033e = 4095;
				}
				style.p00033f = this.f000053.ReadInt32();
				num3 = (int)this.f000053.ReadUInt16();
				style.p0001d4 = (num3 >> 4 & 4095);
			}
			this.f000053.BaseStream.Position = (long)(num2 + p1);
			c000246.m00079f(this.f000053.BaseStream, num2);
			string text = c00002c.m00004f(this.f000053, p2, true);
			string[] array = text.Split(new char[]
			{
				','
			});
			style.m000c0d(array[0]);
			switch (style.Type)
			{
			case StyleType.Paragraph:
				c000246.m00079f(this.f000053.BaseStream, num2);
				this.m00079b(style.p00017d);
				c000246.m00079f(this.f000053.BaseStream, num2);
				this.m00079c(style.p00017e);
				break;
			case StyleType.Character:
				c000246.m00079f(this.f000053.BaseStream, num2);
				this.m00079c(style.p00017e);
				break;
			case StyleType.List:
				c000246.m00079f(this.f000053.BaseStream, num2);
				this.m00079b(style.p00017d);
				break;
			}
			c000246.m00079f(this.f000053.BaseStream, num2);
			int num4 = num2 + num;
			int num5 = num4 - (int)this.f000053.BaseStream.Position;
			if (num5 >= 0)
			{
				style.f001654 = this.f000053.ReadBytes(num5);
			}
			c000246.m00079f(this.f000053.BaseStream, num2);
			string[] array2 = new string[array.Length - 1];
			Array.Copy(array, 1, array2, 0, array2.Length);
			this.f000545.m000c68(style, array2);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00020E64 File Offset: 0x0001F064
		private void m00079a(Style p0)
		{
			int num = (int)this.f0000c2.BaseStream.Position;
			this.f0000c2.Write(0);
			int num2 = (int)this.f0000c2.BaseStream.Position;
			int num3 = (int)p0.StyleIdentifier;
			num3 |= (p0.f001655 ? 8192 : 0);
			num3 |= (p0.f001656 ? 16384 : 0);
			this.f0000c2.Write((ushort)num3);
			num3 = (int)p0.Type;
			num3 |= p0.p00033c << 4;
			this.f0000c2.Write((ushort)num3);
			num3 = c000246.m0007a0(p0.Type);
			num3 |= p0.p00033d << 4;
			this.f0000c2.Write((ushort)num3);
			int num4 = (int)this.f0000c2.BaseStream.Position;
			this.f0000c2.Write(0);
			num3 = 0;
			num3 |= (p0.p000340 ? 1 : 0);
			num3 |= (p0.p000341 ? 2 : 0);
			num3 |= (p0.p000345 ? 12 : 0);
			num3 |= (p0.p000342 ? 16 : 0);
			num3 |= (p0.p000343 ? 32 : 0);
			num3 |= (p0.p000344 ? 64 : 0);
			num3 |= (p0.p0001d3 ? 256 : 0);
			num3 |= (p0.p0001d1 ? 512 : 0);
			num3 |= (p0.f001657 ? 1024 : 0);
			num3 |= (p0.p0001d5 ? 2048 : 0);
			num3 |= (p0.p0001d2 ? 4096 : 0);
			this.f0000c2.Write((ushort)num3);
			int num5 = (p0.p00033e == 4095) ? 0 : p0.p00033e;
			this.f0000c2.Write((ushort)num5);
			this.f0000c2.Write(p0.p00033f);
			num3 = 0;
			num3 |= p0.p0001d4 << 4;
			this.f0000c2.Write((ushort)num3);
			c000246.m00079f(this.f0000c2.BaseStream, num2);
			string p = this.f000545.m000c6a(p0, true);
			c00002c.m000050(p, this.f0000c2, true, true);
			switch (p0.Type)
			{
			case StyleType.Paragraph:
				c000246.m00079f(this.f0000c2.BaseStream, num2);
				this.m00079d(p0.p00017d);
				c000246.m00079f(this.f0000c2.BaseStream, num2);
				this.m00079e(p0.p00017e);
				break;
			case StyleType.Character:
				c000246.m00079f(this.f0000c2.BaseStream, num2);
				this.m00079e(p0.p00017e);
				break;
			case StyleType.List:
				c000246.m00079f(this.f0000c2.BaseStream, num2);
				this.m00079d(p0.p00017d);
				break;
			}
			c000246.m00079f(this.f0000c2.BaseStream, num2);
			if (p0.f001654 != null)
			{
				this.f0000c2.Write(p0.f001654);
			}
			c000246.m00079f(this.f0000c2.BaseStream, num2);
			int num6 = (int)this.f0000c2.BaseStream.Position;
			int num7 = num6 - num2;
			if (c0001c3.m00063f((long)num7))
			{
				throw new InvalidOperationException(string.Intern("Length of a style definition is expected to be even number of bytes."));
			}
			this.f0000c2.BaseStream.Seek((long)num, SeekOrigin.Begin);
			this.f0000c2.Write((ushort)num7);
			this.f0000c2.BaseStream.Seek((long)num4, SeekOrigin.Begin);
			this.f0000c2.Write((ushort)num7);
			this.f0000c2.BaseStream.Seek((long)num6, SeekOrigin.Begin);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000211F0 File Offset: 0x0001F3F0
		private void m00079b(c00028a p0)
		{
			c0000a3 p = new c0000a3(this.f000053, false);
			this.f000b86.m00001a(p, p0, this.f000b8a);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00021220 File Offset: 0x0001F420
		private void m00079c(c0001fe p0)
		{
			c00009c c00009c = new c00009c(this.f000053, false);
			this.f0004dc.m00001a(c00009c.p00005d, p0, this.f000b8b);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00021254 File Offset: 0x0001F454
		private void m00079d(c00028a p0)
		{
			c0000a3 c0000a = this.f000b86.m000006(p0, this.f000b8a);
			c0000a.m000006(this.f0000c2, false);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00021284 File Offset: 0x0001F484
		private void m00079e(c0001fe p0)
		{
			c00009c c00009c = this.f0004dc.m000006(p0, this.f000b8b);
			c00009c.m000006(this.f0000c2, false);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x000212B4 File Offset: 0x0001F4B4
		internal static void m00079f(Stream p0, int p1)
		{
			int num = (int)p0.Position - p1;
			if (c0001c3.m00063f((long)num))
			{
				int num2 = (int)p0.Position + 1;
				if (p0.Length < (long)num2)
				{
					p0.SetLength((long)num2);
				}
				p0.Position = (long)num2;
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000212F8 File Offset: 0x0001F4F8
		private static int m0007a0(StyleType p0)
		{
			switch (p0)
			{
			case StyleType.Paragraph:
				return 2;
			case StyleType.Character:
				return 1;
			case StyleType.Table:
				return 3;
			case StyleType.List:
				return 1;
			default:
				throw new InvalidOperationException(string.Intern("Unknown style type."));
			}
		}

		// Token: 0x0400061E RID: 1566
		private const int f000b87 = 10;

		// Token: 0x0400061F RID: 1567
		private const int f000b88 = 18;

		// Token: 0x04000620 RID: 1568
		private readonly FontInfoCollection f000b89;

		// Token: 0x04000621 RID: 1569
		private readonly StyleCollection f000545;

		// Token: 0x04000622 RID: 1570
		private readonly c000059 f000b86;

		// Token: 0x04000623 RID: 1571
		private readonly c00005a f0004dc;

		// Token: 0x04000624 RID: 1572
		private BinaryReader f000053;

		// Token: 0x04000625 RID: 1573
		private BinaryWriter f0000c2;

		// Token: 0x04000626 RID: 1574
		private readonly c000055 f000b8a = new c000055();

		// Token: 0x04000627 RID: 1575
		private readonly c00005c f000b8b = new c00005c();
	}
}
