using System;
using System.IO;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS011
{
	// Token: 0x02000118 RID: 280
	internal class c00025c
	{
		// Token: 0x06000B3D RID: 2877 RVA: 0x0002B7D8 File Offset: 0x000299D8
		internal c00025c(c00025d context)
		{
			this.f000129 = context;
			this.f000ba8 = new c00025e(context);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0002B7F4 File Offset: 0x000299F4
		internal ShapeBase m0007a8(c000039 p0)
		{
			switch (p0.p000017.p00000a)
			{
			case enum00003a.f000066:
				return this.m0007aa((c00025a)p0);
			case enum00003a.f000067:
				return this.m0007ac((c000260)p0);
			default:
				throw new InvalidOperationException(string.Intern("Unknown escher record type in a group container."));
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0002B850 File Offset: 0x00029A50
		internal c000037 m0007a9(ShapeBase p0, enum000046 p1)
		{
			if (p0.IsGroup)
			{
				return this.m0007ab((GroupShape)p0, p1);
			}
			return this.m0007ae(p0, p1);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0002B870 File Offset: 0x00029A70
		private GroupShape m0007aa(c00025a p0)
		{
			GroupShape groupShape = new GroupShape(this.f000129.f000ade);
			this.m0007ad((c000260)p0.get_p000013(0), groupShape);
			for (int i = 1; i < p0.p000006; i++)
			{
				ShapeBase p = this.m0007a8(p0.get_p000013(i));
				groupShape.m001367(p);
			}
			return groupShape;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0002B8CC File Offset: 0x00029ACC
		private c00025a m0007ab(GroupShape p0, enum000046 p1)
		{
			c00025a c00025a = new c00025a();
			c000260 value = this.m0007ae(p0, p1);
			c00025a.p00055e.Add(value);
			for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
			{
				c000039 value2 = this.m0007a9((ShapeBase)node, enum000046.f000099);
				c00025a.p00055e.Add(value2);
			}
			return c00025a;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0002B924 File Offset: 0x00029B24
		internal Shape m0007ac(c000260 p0)
		{
			Shape shape = new Shape(this.f000129.f000ade);
			this.m0007ad(p0, shape);
			return shape;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0002B94C File Offset: 0x00029B4C
		private void m0007ad(c000260 p0, ShapeBase p1)
		{
			int i = 0;
			while (i < p0.p000006)
			{
				c000039 c = p0.get_p000013(i);
				enum00003a p00000a = c.p000017.p00000a;
				switch (p00000a)
				{
				case enum00003a.f00006c:
				{
					c00025f c00025f = (c00025f)c;
					p1.CoordOrigin = c00025f.p0001c5;
					p1.m001382(c00025f.p0001c6);
					break;
				}
				case enum00003a.f00006d:
				{
					c00025b c00025b = (c00025b)c;
					p1.m0006c5(c00025b.p0001b6);
					if (c00025b.p0001b7)
					{
						p1.m001378(ShapeType.Group);
					}
					else if (c00025b.p0001bb)
					{
						p1.m001378(ShapeType.OleObject);
					}
					else
					{
						p1.m001378(c00025b.p0001c3);
					}
					p1.FlipOrientation = c00025b.p0001c4;
					if (c00025b.p0001bc)
					{
						throw new NotImplementedException();
					}
					break;
				}
				case enum00003a.f00006e:
					goto IL_E2;
				case (enum00003a)61452:
				case enum00003a.f00006f:
				case (enum00003a)61454:
				case enum00003a.f000071:
				case enum00003a.f000072:
					break;
				case enum00003a.f000070:
				{
					c00024b c00024b = (c00024b)c;
					p1.Left = (double)c00024b.p000171;
					p1.Top = (double)c00024b.p000172;
					p1.m001379((double)c00024b.p0000e9);
					p1.m00137b((double)c00024b.p0000b3);
					break;
				}
				default:
					if (p00000a == enum00003a.f000084)
					{
						goto IL_E2;
					}
					break;
				}
				IL_13B:
				i++;
				continue;
				IL_E2:
				this.f000ba8.m00001a(((c000264)c).p0001c7, p1);
				goto IL_13B;
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0002BAA4 File Offset: 0x00029CA4
		internal c000260 m0007ae(ShapeBase p0, enum000046 p1)
		{
			c000260 c = new c000260();
			if (p0.IsGroup)
			{
				c00025f c00025f = new c00025f();
				c00025f.p0001c5 = p0.CoordOrigin;
				c00025f.p0001c6 = p0.CoordSize;
				c.p00055e.Add(c00025f);
			}
			c00025b c00025b = new c00025b();
			c00025b.p0001b6 = p0.p0000a6;
			ShapeType shapeType = p0.ShapeType;
			switch (shapeType)
			{
			case ShapeType.OleObject:
				break;
			case ShapeType.Group:
				c00025b.p0001c3 = ShapeType.NonPrimitive;
				goto IL_8C;
			default:
				if (shapeType != ShapeType.OleControl)
				{
					c00025b.p0001c3 = p0.ShapeType;
					goto IL_8C;
				}
				break;
			}
			c00025b.p0001c3 = ShapeType.Image;
			IL_8C:
			c00025b.p0001b7 = p0.IsGroup;
			c00025b.p0001c0 = (p1 == enum000046.f000097);
			c00025b.p0001b8 = (p1 == enum000046.f000099);
			c00025b.p0001bf = p0.p0001bf;
			c00025b.p0001bb = (p0.p0001bb && !p0.IsInline);
			c00025b.p0001c2 = !p0.IsGroup;
			c00025b.p0001c1 = true;
			c00025b.p0001c4 = p0.FlipOrientation;
			c.p00055e.Add(c00025b);
			c000264 c2 = new c000264(false);
			c000264 c3 = new c000264(true);
			this.f000ba8.m000006(p0, c2.p0001c7, c3.p0001c7, c00025b.p0001c0);
			if (c2.p0001c7.p000006 > 0)
			{
				c.p00055e.Add(c2);
			}
			if (c3.p0001c7.p000006 > 0)
			{
				c.p00055e.Add(c3);
			}
			if (p1 == enum000046.f00009a)
			{
				c000248 c4 = new c000248();
				c4.p000158 = enum000249.f000b8e;
				c.p00055e.Add(c4);
			}
			else
			{
				if (!c00025b.p0001c0)
				{
					if (c00025b.p0001b8)
					{
						c00024b c00024b = new c00024b();
						c00024b.p000171 = (int)p0.Left;
						c00024b.p000172 = (int)p0.Top;
						c00024b.p0000e9 = (int)p0.Width;
						c00024b.p0000b3 = (int)p0.Height;
						c.p00055e.Add(c00024b);
					}
					else
					{
						c000248 value = new c000248();
						c.p00055e.Add(value);
					}
				}
				c00024a c00024a = new c00024a();
				c00024a.p0001ae = 1;
				c.p00055e.Add(c00024a);
				if (p0.p0001ad != 0)
				{
					c000247 c5 = new c000247();
					c5.p0001ad = p0.p0001ad;
					c.p00055e.Add(c5);
				}
			}
			return c;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0002BD04 File Offset: 0x00029F04
		internal static Shape m0001bd(c000057 p0, BinaryReader p1, int p2)
		{
			if (p2 == 0)
			{
				return null;
			}
			int num = (int)p1.BaseStream.Position;
			c000036 c = new c000036();
			c.m00001a(p1, p2);
			if (c00025c.f00000d)
			{
				foreach (object obj in c)
				{
					c000039 c2 = (c000039)obj;
				}
				long position = p1.BaseStream.Position;
				long num2 = (long)(num + p2);
			}
			if (c.Count == 0)
			{
				return null;
			}
			c000260 p3 = (c000260)c.get_p000013(0);
			c000244 c3 = null;
			for (int i = 1; i < c.Count; i++)
			{
				if (c.get_p000013(i).p000017.p00000a == enum00003a.f00006a)
				{
					c3 = (c000244)c.get_p000013(i);
				}
			}
			if (c3 != null)
			{
				c000244 c4 = p0.m0000c8(c3.p0001ac.p0001af);
				if (c4 != null)
				{
					c3 = c4;
				}
				else
				{
					p0.m0000c7(c3);
				}
			}
			c00025d context = new c00025d(p0.p00001f, new c000042(c3), null);
			c00025c c00025c = new c00025c(context);
			Shape shape = c00025c.m0007ac(p3);
			shape.WrapType = WrapType.Inline;
			return shape;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0002BE40 File Offset: 0x0002A040
		internal static void m0001c6(ShapeBase p0, BinaryWriter p1)
		{
			if (p0.p00061f)
			{
				c00025c.m0007b0(p0, p1);
				return;
			}
			c00025c.m0007af(p0, p1);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0002BE5C File Offset: 0x0002A05C
		private static void m0007af(ShapeBase p0, BinaryWriter p1)
		{
			c000042 c = new c000042();
			c00025d context = new c00025d(p0.Document, c, null);
			c00025c c00025c = new c00025c(context);
			c000260 c2 = c00025c.m0007ae(p0, enum000046.f00009a);
			c000244 p2 = c.p000561;
			if (p2 != null)
			{
				p2.f000b7e = (uint)p1.BaseStream.Position;
				c2.m000006(p1);
				p2.m000006(p1);
				return;
			}
			c2.m000006(p1);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0002BEC8 File Offset: 0x0002A0C8
		private static void m0007b0(ShapeBase p0, BinaryWriter p1)
		{
			c000260 c = new c000260();
			c00025b c00025b = new c00025b();
			c00025b.p0001b6 = p0.p0000a6;
			c00025b.p0001c3 = ShapeType.Image;
			c00025b.p0001c2 = true;
			c00025b.p0001c1 = true;
			c.p00055e.Add(c00025b);
			c000264 c2 = new c000264(false);
			c2.p0001c7.m0007d9(127, 20971840);
			c.p00055e.Add(c2);
			c000264 c3 = new c000264(true);
			c3.p0001c7.m0007d9(1343, 65537);
			c.p00055e.Add(c3);
			c000248 c4 = new c000248();
			c4.p000158 = enum000249.f000b8e;
			c.p00055e.Add(c4);
			c.m000006(p1);
		}

		// Token: 0x040008EE RID: 2286
		private readonly c00025d f000129;

		// Token: 0x040008EF RID: 2287
		private readonly c00025e f000ba8;

		// Token: 0x040008F0 RID: 2288
		internal static bool f00000d;
	}
}
