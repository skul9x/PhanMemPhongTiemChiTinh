using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS009
{
	// Token: 0x020000EE RID: 238
	internal class c00001d
	{
		// Token: 0x060009D2 RID: 2514 RVA: 0x000270FC File Offset: 0x000252FC
		internal c00001d()
		{
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00027134 File Offset: 0x00025334
		internal c00001d(c0000b1 fib, BinaryReader tableStreamReader)
		{
			tableStreamReader.BaseStream.Seek((long)fib.f0003d1, SeekOrigin.Begin);
			c00001c.m00001a(tableStreamReader, fib.f0003d2, this.f000038);
			tableStreamReader.BaseStream.Seek((long)fib.f0003d5, SeekOrigin.Begin);
			c00008e.m00001a(tableStreamReader, fib.f0003d6, 0, new c00008f(this.m00003d), "Plcfbkl");
			tableStreamReader.BaseStream.Seek((long)fib.f0003d3, SeekOrigin.Begin);
			c00008e.m00001a(tableStreamReader, fib.f0003d4, 4, new c00008f(this.m00003e), "Plcfbkf");
			this.f000005.m000063(int.MaxValue);
			this.f000006.m000063(int.MaxValue);
			this.m000037(fib);
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00027228 File Offset: 0x00025428
		private void m000037(c0000b1 p0)
		{
			c000093 c = new c000093(0, p0.f000393);
			for (int i = 0; i < this.f000005.p00005a; i++)
			{
				int p = this.m000039(i);
				if (c.m000066(p))
				{
					c000025 c2 = this.m00003b(i);
					int p00055a = (int)c2.p00055a;
					int p2 = this.m00003a(p00055a);
					if (!c.m000066(p2))
					{
						this.f000006.m00018f(p00055a, c.p00005c - 1);
					}
				}
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000272A4 File Offset: 0x000254A4
		internal void m000006(c0000b1 p0, BinaryWriter p1, int p2)
		{
			p0.f0003d1 = (int)p1.BaseStream.Position;
			p0.f0003d2 = c00001c.m000006(p1, this.f000038);
			p0.f0003d3 = (int)p1.BaseStream.Position;
			p0.f0003d4 = this.m00003f(p1, p2);
			p0.f0003d5 = (int)p1.BaseStream.Position;
			p0.f0003d6 = this.m000040(p1, p2);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00027318 File Offset: 0x00025518
		internal void m000038(c00001d p0, int p1)
		{
			for (int i = 0; i < p0.f000005.p00005a; i++)
			{
				int num = p0.m000039(i);
				c000025 c = p0.m00003b(i);
				this.m00000c(p1 + num, c.p0000a1, (int)c.p00010c);
			}
			for (int j = 0; j < p0.f000006.p00005a; j++)
			{
				int num2 = p0.m00003a(j);
				c00002d c00002d = p0.m00003c(j);
				this.m00000d(p1 + num2, c00002d.p0000a1);
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002739C File Offset: 0x0002559C
		private int m000039(int p0)
		{
			return this.f000005.m00018e(p0);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x000273AC File Offset: 0x000255AC
		private int m00003a(int p0)
		{
			return this.f000006.m00018e(p0);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000273BC File Offset: 0x000255BC
		private c000025 m00003b(int p0)
		{
			return (c000025)this.f000005.m000190(p0);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x000273D0 File Offset: 0x000255D0
		private c00002d m00003c(int p0)
		{
			return (c00002d)this.f000006.m000190(p0);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000273E4 File Offset: 0x000255E4
		internal void m00000c(int p0, string p1, int p2)
		{
			this.f000038.Add(p1);
			int num = this.f000005.m000063(p0, new c000025(p1, -1, (ushort)p2));
			this.f000039.Add(p1, num);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00027428 File Offset: 0x00025628
		internal void m00000d(int p0, string p1)
		{
			int num = this.f000006.m000063(p0, new c00002d(p1));
			int p2 = this.m000041(p1);
			this.m00003b(p2).p00055a = (short)num;
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00027460 File Offset: 0x00025660
		internal int p000006
		{
			get
			{
				return this.f000005.p00005a;
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00027470 File Offset: 0x00025670
		private void m00003d(BinaryReader p0, int p1, int p2)
		{
			this.f000006.m000063(p1, new c00002d());
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00027484 File Offset: 0x00025684
		private void m00003e(BinaryReader p0, int p1, int p2)
		{
			string text = this.f000038[this.f000005.p00005a];
			short num = p0.ReadInt16();
			ushort flags = p0.ReadUInt16();
			c000025 p3 = new c000025(text, num, flags);
			this.f000005.m000063(p1, p3);
			this.m00003c((int)num).p0000a1 = text;
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000274DC File Offset: 0x000256DC
		private int m00003f(BinaryWriter p0, int p1)
		{
			if (this.f000005.p00005a == 0)
			{
				return 0;
			}
			long position = p0.BaseStream.Position;
			for (int i = 0; i < this.f000005.p00005a; i++)
			{
				p0.Write(this.m000039(i));
			}
			p0.Write(p1);
			for (int j = 0; j < this.f000005.p00005a; j++)
			{
				c000025 c = this.m00003b(j);
				p0.Write(c.p00055a);
				p0.Write(c.p00010c);
			}
			return (int)(p0.BaseStream.Position - position);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00027574 File Offset: 0x00025774
		private int m000040(BinaryWriter p0, int p1)
		{
			if (this.f000006.p00005a == 0)
			{
				return 0;
			}
			long position = p0.BaseStream.Position;
			for (int i = 0; i < this.f000006.p00005a; i++)
			{
				p0.Write(this.m00003a(i));
			}
			p0.Write(p1);
			return (int)(p0.BaseStream.Position - position);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000275D4 File Offset: 0x000257D4
		private int m000041(string p0)
		{
			object obj = this.f000039[p0];
			if (obj != null)
			{
				return (int)obj;
			}
			return -1;
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x000275FC File Offset: 0x000257FC
		internal c000090 p000001
		{
			get
			{
				return this.f000005;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00027604 File Offset: 0x00025804
		internal c000090 p000002
		{
			get
			{
				return this.f000006;
			}
		}

		// Token: 0x04000884 RID: 2180
		internal const string f000037 = "_PictureBullets";

		// Token: 0x04000885 RID: 2181
		private readonly StringCollection f000038 = new StringCollection();

		// Token: 0x04000886 RID: 2182
		private readonly c000090 f000005 = new c000090(0);

		// Token: 0x04000887 RID: 2183
		private readonly c000090 f000006 = new c000090(0);

		// Token: 0x04000888 RID: 2184
		private readonly Hashtable f000039 = CollectionsUtil.CreateCaseInsensitiveHashtable();
	}
}
