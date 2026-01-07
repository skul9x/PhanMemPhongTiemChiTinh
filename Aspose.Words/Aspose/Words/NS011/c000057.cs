using System;
using System.Collections;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;

namespace Aspose.Words.NS011
{
	// Token: 0x02000101 RID: 257
	internal class c000057
	{
		// Token: 0x06000A8A RID: 2698 RVA: 0x00029850 File Offset: 0x00027A50
		internal c000057(Document document)
		{
			this.f0000cf = document;
			this.f0000d2[0] = new Hashtable();
			this.f0000d2[1] = new Hashtable();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00029890 File Offset: 0x00027A90
		internal ShapeBase m0000c4(int p0, enum00002b p1)
		{
			Hashtable hashtable = this.m0000cf(p1);
			return (ShapeBase)hashtable[p0];
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000298B8 File Offset: 0x00027AB8
		internal void m0000c5(int p0, enum00002b p1)
		{
			Hashtable hashtable = this.m0000cf(p1);
			hashtable.Remove(p0);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000298DC File Offset: 0x00027ADC
		internal void m0000c6(ShapeBase p0, enum00002b p1)
		{
			Hashtable hashtable = this.m0000cf(p1);
			hashtable.Add(p0.p0000a6, p0);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00029904 File Offset: 0x00027B04
		internal void m00001a(BinaryReader p0, int p1, int p2, BinaryReader p3)
		{
			bool flag = c000057.f00000d;
			if (p2 == 0)
			{
				return;
			}
			p0.BaseStream.Position = (long)p1;
			int num = Convert.ToInt32(p1 + p2);
			this.f0000d0 = (c000038)c000032.m000074(p0);
			this.f0000d0.m00125a(p3);
			if (this.f0000d0.p00055f != null)
			{
				foreach (object obj in this.f0000d0.p00055f.p00055e)
				{
					c000244 c = (c000244)obj;
					if (c.p0001ac != null)
					{
						this.m0000c7(c);
					}
				}
			}
			bool flag2 = c000057.f00000d;
			this.f0000d1 = new c000036();
			while (p0.BaseStream.Position < (long)num)
			{
				enum00002b p0005c = (enum00002b)p0.ReadByte();
				c000257 c2 = (c000257)c000032.m000074(p0);
				c2.p0005c7 = p0005c;
				this.f0000d1.Add(c2);
				bool flag3 = c000057.f00000d;
			}
			foreach (object obj2 in this.f0000d1)
			{
				c000257 p4 = (c000257)obj2;
				this.m0000cd(p4);
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00029A60 File Offset: 0x00027C60
		internal void m0000c7(c000244 p0)
		{
			this.f0000d4[p0.p0001ac.p0001af] = p0;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00029A80 File Offset: 0x00027C80
		internal c000244 m0000c8(Guid p0)
		{
			return (c000244)this.f0000d4[p0];
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00029A98 File Offset: 0x00027C98
		internal int m000006(BinaryWriter p0, BinaryWriter p1, bool p2)
		{
			if (!this.p000020)
			{
				return 0;
			}
			this.f0000d0 = c000038.m001259();
			this.f0000d1 = new c000036();
			this.m0000c9(enum00002b.f000044);
			if (p2)
			{
				this.m0000c9(enum00002b.f000045);
			}
			this.f0000d0.m00125b(p1);
			this.f0000d0.m00125c();
			this.m0000cb();
			return this.m0000cc(p0);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00029AFC File Offset: 0x00027CFC
		private void m0000c9(enum00002b p0)
		{
			c000257 c = c000257.m001259(p0);
			c000261 c2 = new c000261();
			c00025d context = new c00025d(this.f0000cf, this.f0000d0.p00055f, c2);
			c00025c c00025c = new c00025c(context);
			Hashtable p = this.m0000cf(p0);
			ShapeBase[] array = c000057.m0000ca(p);
			c00025a p0005c = c.p0005c8;
			for (int i = 0; i < array.Length; i++)
			{
				p0005c.p00055e.Add(c00025c.m0007a9(array[i], enum000046.f000098));
			}
			if (p0 == enum00002b.f000044 && this.f0000d3 != null)
			{
				c000260 value = c00025c.m0007ae(this.f0000d3, enum000046.f000097);
				c.p00055e.Add(value);
			}
			if (c2.p000006 > 0)
			{
				c.p00055e.Add(c2);
			}
			this.f0000d1.Add(c);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00029BC8 File Offset: 0x00027DC8
		private static ShapeBase[] m0000ca(Hashtable p0)
		{
			int num = 0;
			ShapeBase[] array = new ShapeBase[p0.Count];
			foreach (object obj in p0)
			{
				ShapeBase shapeBase = (ShapeBase)((DictionaryEntry)obj).Value;
				array[num] = shapeBase;
				num++;
			}
			Array.Sort(array, new c00003e());
			return array;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00029C4C File Offset: 0x00027E4C
		private void m0000cb()
		{
			c000031 p = this.f0000d0.p000560;
			p.p00055d.Clear();
			int num = 0;
			foreach (object obj in this.f0000d1)
			{
				c000257 c = (c000257)obj;
				c.p0005c8.p0005c9.p0001b6 = (p.p00055d.Count + 1) * 1024;
				c.m0000cb();
				int num2;
				for (int i = c.p0005c5.p0001b4 + 1; i > 0; i -= num2)
				{
					num2 = Math.Min(i, 1024);
					p.p00055d.Add(new c000240(c.p0005c5.p0001b3, num2));
				}
				num += c.p0005c5.p0001b4;
				p.p00055c++;
			}
			p.p0001b4 = num;
			p.p00055b = (p.p00055d.Count + 1) * 1024 + 2;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00029D70 File Offset: 0x00027F70
		private int m0000cc(BinaryWriter p0)
		{
			int num = (int)p0.BaseStream.Position;
			this.f0000d0.m000006(p0);
			foreach (object obj in this.f0000d1)
			{
				c000257 c = (c000257)obj;
				p0.Write((byte)c.p0005c7);
				c.m000006(p0);
			}
			return (int)p0.BaseStream.Position - num;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00029E00 File Offset: 0x00028000
		private void m0000cd(c000257 p0)
		{
			c00025d context = new c00025d(this.f0000cf, this.f0000d0.p00055f, p0.p0005c6);
			c00025c c00025c = new c00025c(context);
			Hashtable p = this.m0000cf(p0.p0005c7);
			int i = 0;
			while (i < p0.p000006)
			{
				c000039 c = p0.get_p000013(i);
				enum00003a p00000a = c.p000017.p00000a;
				switch (p00000a)
				{
				case enum00003a.f000066:
				{
					c00025a c00025a = (c00025a)c;
					if (c00025a.p0005c9.p0001b9 && !c00025a.p0005c9.p0001ba)
					{
						c000057.m0000ce(c00025a, c00025c, p);
					}
					break;
				}
				case enum00003a.f000067:
				{
					c000260 c2 = (c000260)c;
					if (c2.p0005c9.p0001c0 && !c2.p0005c9.p0001ba)
					{
						this.f0000d3 = c00025c.m0007ac(c2);
					}
					break;
				}
				case enum00003a.f000068:
				case enum00003a.f00006b:
					break;
				case enum00003a.f000069:
				case enum00003a.f00006a:
					goto IL_E7;
				default:
					if (p00000a != enum00003a.f000080)
					{
						goto IL_E7;
					}
					break;
				}
				i++;
				continue;
				IL_E7:
				throw new InvalidOperationException(string.Intern("Unknown record type in an escher drawing."));
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00029F18 File Offset: 0x00028118
		private static void m0000ce(c00025a p0, c00025c p1, Hashtable p2)
		{
			for (int i = 1; i < p0.p000006; i++)
			{
				c000037 p3 = (c000037)p0.get_p000013(i);
				ShapeBase shapeBase = p1.m0007a8(p3);
				shapeBase.ZOrder = i - 1;
				p2[shapeBase.p0000a6] = shapeBase;
			}
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00029F68 File Offset: 0x00028168
		private Hashtable m0000cf(enum00002b p0)
		{
			return this.f0000d2[(int)p0];
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00029F74 File Offset: 0x00028174
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00029F7C File Offset: 0x0002817C
		internal Shape p00001e
		{
			get
			{
				return this.f0000d3;
			}
			set
			{
				this.f0000d3 = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00029F88 File Offset: 0x00028188
		internal Document p00001f
		{
			get
			{
				return this.f0000cf;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00029F90 File Offset: 0x00028190
		private bool p000020
		{
			get
			{
				if (this.f0000d3 != null)
				{
					return true;
				}
				foreach (Hashtable hashtable in this.f0000d2)
				{
					if (hashtable.Count > 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x040008AC RID: 2220
		private const int f0000cd = 2;

		// Token: 0x040008AD RID: 2221
		private const int f0000ce = 1024;

		// Token: 0x040008AE RID: 2222
		private readonly Document f0000cf;

		// Token: 0x040008AF RID: 2223
		private c000038 f0000d0;

		// Token: 0x040008B0 RID: 2224
		private c000036 f0000d1;

		// Token: 0x040008B1 RID: 2225
		private readonly Hashtable[] f0000d2 = new Hashtable[2];

		// Token: 0x040008B2 RID: 2226
		private Shape f0000d3;

		// Token: 0x040008B3 RID: 2227
		private readonly Hashtable f0000d4 = new Hashtable();

		// Token: 0x040008B4 RID: 2228
		internal static bool f00000d;
	}
}
