using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS001;
using Aspose.Words.NS002;
using Aspose.Words.NS003;
using Aspose.Words.NS004;
using Aspose.Words.NS008;
using Aspose.Words.NS009;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS016;
using Aspose.Words.NS055;

namespace Aspose.Words.NS007
{
	// Token: 0x020000DF RID: 223
	internal class c00022f
	{
		// Token: 0x06000967 RID: 2407 RVA: 0x000250D4 File Offset: 0x000232D4
		internal c00022f(c0000b6 docReader) : this(docReader, enum0000b5.f000044)
		{
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000250E0 File Offset: 0x000232E0
		private c00022f(c0000b6 docReader, enum0000b5 subDocType)
		{
			this.f0004b7 = docReader;
			this.f00003a = subDocType;
			this.f000b42 = new c00022d(this.f0004b7.p000076);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00025118 File Offset: 0x00023318
		internal void m000171()
		{
			this.f0004b7.p000076.m0005b9();
			this.m000747(enum0000ad.f000360);
			this.m000747(enum0000ad.f000361);
			this.m000747(enum0000ad.f000362);
			this.m000747(enum0000ad.f000363);
			this.m000747(enum0000ad.f000364);
			this.m000747(enum0000ad.f000365);
			c0001e0 c0001e = this.f0004b7.m0001b9(0);
			if (c0001e == null)
			{
				c0001e = new c0001e0();
			}
			this.f0004b7.p000076.m0005bb(c0001e);
			this.m000745();
			this.f0004b7.p000076.m0005bd();
			this.m000171(0, this.f0004b7.p000068.f000393);
			this.f0004b7.p000076.m0005be();
			this.f0004b7.p000076.m0005bc();
			this.f0004b7.p000076.m0005ba(this.f0004b7.p000075);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x000251F0 File Offset: 0x000233F0
		private void m000745()
		{
			this.m000746(HeaderFooterType.HeaderEven);
			this.m000746(HeaderFooterType.HeaderPrimary);
			this.m000746(HeaderFooterType.FooterEven);
			this.m000746(HeaderFooterType.FooterPrimary);
			this.m000746(HeaderFooterType.HeaderFirst);
			this.m000746(HeaderFooterType.FooterFirst);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002521C File Offset: 0x0002341C
		private void m000746(HeaderFooterType p0)
		{
			c000093 c = this.f0004b7.p00006b.m0013ef(this.f000b43, p0);
			if (c != null && c.p00001b > 0)
			{
				c00022f c00022f = new c00022f(this.f0004b7, enum0000b5.f000045);
				this.f0004b7.p000076.m0005bf(p0);
				c00022f.m000171(c.p00005b, c.p00001b);
				this.f0004b7.p000076.m0005c0();
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00025290 File Offset: 0x00023490
		private void m000747(enum0000ad p0)
		{
			c000093 c = this.f0004b7.p00006b.m0013f0(p0);
			if (c != null && c.p00001b > 0)
			{
				c00022f c00022f = new c00022f(this.f0004b7, enum0000b5.f000045);
				this.f0004b7.p000076.m0005c1(p0);
				c00022f.m000171(c.p00005b, c.p00001b);
				this.f0004b7.p000076.m0005c2();
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000252FC File Offset: 0x000234FC
		private void m000171(int p0, int p1)
		{
			int num = this.f0004b7.p000068.m0001ad(this.f00003a, p0);
			c00001d p00006c = this.f0004b7.p00006c;
			this.f000b45 = p00006c.p000001.m00018d(num);
			this.f000b46 = p00006c.p000002.m00018d(num);
			c000004 p2 = this.f0004b7.p000073;
			this.f000b47 = p2.p000001.m00018d(num);
			this.f000b48 = p2.p000002.m00018d(num);
			int num2 = this.f0004b7.p000069.m0001b2(num);
			if (num2 == -1)
			{
				return;
			}
			int num3 = num - this.f0004b7.p000069.p000074.get_p000013(num2).p00056e.p00005b;
			int num4 = p1;
			while (num4 > 0 && num2 < this.f0004b7.p000069.p000074.Count)
			{
				c000098 c = this.f0004b7.p000069.p000074.get_p000013(num2);
				int num5 = c.f001e41;
				int num6 = c.p00056e.p00001b;
				if (num3 > 0)
				{
					num5 += num3 * (c.f001e42 ? 2 : 1);
					num6 -= num3;
				}
				this.f0004b7.p000064.BaseStream.Position = (long)num5;
				num6 = ((num6 > num4) ? num4 : num6);
				BinaryReader binaryReader = c.f001e42 ? this.f0004b7.p000064 : this.f0004b7.p000065;
				char[] chars = binaryReader.ReadChars(num6);
				c00022b p3 = new c00022b(chars, new c00022c(c, num3), num5);
				this.m000748(p3);
				num4 -= num6;
				num2++;
				num3 = 0;
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x000254B4 File Offset: 0x000236B4
		private void m000748(c00022b p0)
		{
			int num = 0;
			int i = 0;
			while (i < p0.p00018b.Length)
			{
				char c = p0.p00018b[i];
				if (c == '\a')
				{
					goto IL_C9;
				}
				switch (c)
				{
				case '\f':
				{
					c0001e0 c0001e = this.f0004b7.m0001b9(p0.m000739(i + 1));
					if (c0001e != null)
					{
						c000230 p = this.m00074a(p0, num, i);
						num = i + 1;
						if (p.f000b49.f0000cc == 0)
						{
							this.m00074b(p);
							this.f0004b7.p000076.m0005be();
							this.f0004b7.p000076.m0005bc();
							this.f000b43++;
							this.f0004b7.p000076.m0005bb(c0001e);
							this.m000745();
							this.f0004b7.p000076.m0005bd();
						}
					}
					break;
				}
				case '\r':
					goto IL_C9;
				}
				IL_EA:
				i++;
				continue;
				IL_C9:
				if (this.m000749(p0, i))
				{
					c000230 p2 = this.m00074a(p0, num, i);
					num = i + 1;
					this.m00074b(p2);
					goto IL_EA;
				}
				goto IL_EA;
			}
			if (num < p0.p00018b.Length)
			{
				this.f000b41.Add(new c00022b(p0, num, p0.p00018b.Length));
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000255E4 File Offset: 0x000237E4
		private bool m000749(c00022b p0, int p1)
		{
			int p2 = p0.m00073a(p1 + 1);
			return this.f0004b7.p000071.m00018b(p2) >= 0;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00025614 File Offset: 0x00023814
		private c000230 m00074a(c00022b p0, int p1, int p2)
		{
			this.f000b41.Add(new c00022b(p0, p1, p2 + 1));
			return this.f0004b7.m0001ba(p0.m00073a(p2), this.f000b41.m000760());
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002564C File Offset: 0x0002384C
		private void m00074b(c000230 p0)
		{
			this.f000b42.m00073b(p0.f000b49);
			if (!p0.f000b49.p00001d)
			{
				this.m00074c(p0.f000a34);
			}
			this.f000b42.m00073c(p0.f000b49, p0.f000b4a, this.f000b41.p000199.p000191);
			this.f000b41.Clear();
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000256BC File Offset: 0x000238BC
		private void m00074c(c00028a p0)
		{
			this.f0004b7.p000076.m0005c3();
			int num = this.f000b41.m00075f();
			c0001fe c0001fe = null;
			for (int i = 0; i < this.f000b41.Count; i++)
			{
				c00022b c00022b = this.f000b41.get_p000013(i);
				int j = 0;
				while (j < c00022b.p00018b.Length)
				{
					int num2 = c00022b.m00073a(j);
					c00005c p;
					int num3 = this.f0004b7.m0001bb(num2, c00022b.p00018c.p000192.p00056f, out c0001fe, out p);
					if (num3 == num2)
					{
						break;
					}
					int num4 = num3 - num2;
					int num5 = num4 >> ((c00022b.p000190 ? 1 : 0) & 31);
					int num6 = c00022b.p00018b.Length - j;
					num5 = ((num5 > num6) ? num6 : num5);
					bool p2 = num == num5;
					this.m00074d(c0001fe, p, c00022b, j, num5, p2);
					j += num5;
					num -= num5;
				}
			}
			this.f0004b7.p000076.m0005c4(p0, c0001fe);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000257C8 File Offset: 0x000239C8
		private void m00074d(c0001fe p0, c00005c p1, c00022b p2, int p3, int p4, bool p5)
		{
			if (!p1.f0000dc && p4 == 1 && p2.p00018b[p3] == '\u0015')
			{
				p1.f0000dc = true;
			}
			int num = p3;
			int i = p3;
			int num2 = p3 + p4;
			int num3 = p2.m000739(i) - i;
			while (i < num2)
			{
				int num4 = i + num3;
				if (p1.f0000dc || this.f000b45.f000342 == num4 || this.f000b46.f000342 == num4 || this.f000b47.f000342 == num4 || this.f000b48.f000342 == num4)
				{
					c0001fe c0001fe = (c0001fe)p0.Clone();
					if (!p1.f0000dc && i > num)
					{
						this.m000244(c0001fe, p2, num, i - num);
						num = i;
					}
					c00001d p00006c = this.f0004b7.p00006c;
					c000004 p6 = this.f0004b7.p000073;
					this.m00074e(num4, p00006c.p000001, this.f000b45);
					if (this.f000b47.f000342 == this.f000b46.f000342)
					{
						this.m00074e(num4, p00006c.p000002, this.f000b46);
						this.m00074e(num4, p6.p000001, this.f000b47);
						this.m00074e(num4, p6.p000002, this.f000b48);
					}
					else
					{
						this.m00074e(num4, p6.p000001, this.f000b47);
						this.m00074e(num4, p6.p000002, this.f000b48);
						this.m00074e(num4, p00006c.p000002, this.f000b46);
					}
					if (p1.f0000dc)
					{
						this.m00074f(p2.p00018b[i], num4, c0001fe, p1);
						num = i + 1;
					}
				}
				i++;
			}
			if (p5)
			{
				i--;
			}
			if (i > num)
			{
				this.m000244(p0, p2, num, i - num);
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00025990 File Offset: 0x00023B90
		private void m000244(c0001fe p0, c00022b p1, int p2, int p3)
		{
			if (p3 == 0)
			{
				return;
			}
			string p4 = new string(p1.p00018b, p2, p3);
			this.m000244(p4, p0);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000259BC File Offset: 0x00023BBC
		private void m000244(string p0, c0001fe p1)
		{
			this.f0004b7.p000076.m0005c5(p0, p1);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x000259D0 File Offset: 0x00023BD0
		private void m00074e(int p0, c000090 p1, c000099 p2)
		{
			while (p2.f000342 == p0)
			{
				i0001b1 i0001b = (i0001b1)p1.m000190(p2.f000341);
				i0001b.m0005dd(this.f0004b7, p2.f000341);
				p2.f000341++;
				p2.f000342 = p1.m00018e(p2.f000341);
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00025A2C File Offset: 0x00023C2C
		private void m00074f(char p0, int p1, c0001fe p2, c00005c p3)
		{
			int num = this.f0004b7.p000068.m0001ac(p1);
			if (p0 <= '\b')
			{
				switch (p0)
				{
				case '\u0001':
					if (p3.f0000dd)
					{
						this.m000750(p2, p3.f0000e0);
						return;
					}
					if (p3.f0000df)
					{
						this.m000751(p2, p3.f0000e0);
						return;
					}
					this.m000752(p2, p3.f0000e0);
					return;
				case '\u0002':
					if (this.f00003a != enum0000b5.f000044)
					{
						this.f0004b7.p000076.m0005c6(p0, p2);
						return;
					}
					if (!this.m000757(num, p2))
					{
						this.f0004b7.p000076.m0005c6(p0, p2);
						return;
					}
					return;
				case '\u0003':
				case '\u0004':
					break;
				case '\u0005':
					if (this.f00003a == enum0000b5.f000044)
					{
						this.m000758(num, p2);
						return;
					}
					this.f0004b7.p000076.m0005c6(p0, p2);
					return;
				default:
					if (p0 == '\b')
					{
						this.m000755(num, p2);
						return;
					}
					break;
				}
			}
			else
			{
				switch (p0)
				{
				case '\u0013':
				{
					c00009d c00009d = this.f0004b7.p00006a.m000198(this.f00003a, num);
					if (c00009d == null)
					{
						c00009d = new c00009d(19, 0);
					}
					this.f0004b7.p000076.m0005c8(p2, c00009d.p00000a);
					this.f000b44 = c00009d.p00000a;
					return;
				}
				case '\u0014':
				{
					c0001f0 p4 = null;
					if (p3.f0000de && p3.f0000df)
					{
						p4 = this.f0004b7.m0001be(p3.f0000e0);
					}
					this.f0004b7.p000076.m0005c9(p2, p4);
					return;
				}
				case '\u0015':
					this.f0004b7.p000076.m0005ca(p2);
					return;
				default:
					if (p0 == '(')
					{
						p2.p0005a6 = p3.f0000e2;
						p2.p0005a8 = p3.f0000e2;
						this.m000244(p3.f0000e1.ToString(), p2);
						return;
					}
					break;
				}
			}
			this.f0004b7.p000076.m0005c6(p0, p2);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00025C18 File Offset: 0x00023E18
		private void m000750(c0001fe p0, int p1)
		{
			if (Field.m000c05(this.f000b44))
			{
				this.f0004b7.p000067.BaseStream.Position = (long)p1;
				c0004d2 p2 = c000231.m000759(this.f0004b7.p000067);
				this.f0004b7.p000076.m0005c7(p2, p0);
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00025C6C File Offset: 0x00023E6C
		private void m000751(c0001fe p0, int p1)
		{
			c0001f0 c0001f = this.f0004b7.m0001be(p1);
			if (c0001f == null)
			{
				return;
			}
			Shape shape = new Shape(this.f0004b7.p00001f);
			shape.m001378(ShapeType.OleObject);
			shape.p00017e = p0;
			shape.WrapType = WrapType.Inline;
			MemoryStream p2 = c0001f.p000163;
			if (p2 != null)
			{
				byte[] array = new byte[p2.Length - 8L];
				p2.Position = 8L;
				p2.Read(array, 0, array.Length);
				shape.ImageData.m000bfb(array);
			}
			MemoryStream p3 = c0001f.p000164;
			if (p3 != null)
			{
				BinaryReader binaryReader = new BinaryReader(p3);
				p3.Position = 12L;
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				int p4 = binaryReader.ReadInt32();
				int p5 = binaryReader.ReadInt32();
				p3.Position = 44L;
				int num = binaryReader.ReadInt32();
				int num2 = binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				shape.m001379(c00026e.m000806(p4) * (double)num / 1000.0);
				shape.m00137b(c00026e.m000806(p5) * (double)num2 / 1000.0);
			}
			this.f0004b7.p000076.m0005cb(shape);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00025DC4 File Offset: 0x00023FC4
		private void m000752(c0001fe p0, int p1)
		{
			this.f0004b7.p000067.BaseStream.Position = (long)p1;
			c00022e c00022e = new c00022e(this.f0004b7.p000067);
			if (c00022e.f000b23 != 68)
			{
				return;
			}
			enum0000d9 f000b = c00022e.f000b24;
			if (f000b != enum0000d9.f000558)
			{
				switch (f000b)
				{
				case enum0000d9.f000559:
				{
					int p2 = c00022e.f000b22 - c00022e.f000b23;
					this.m000753(c00022e, p0, p2);
					return;
				}
				case (enum0000d9)101:
					break;
				case enum0000d9.f00055a:
				{
					string text = c00002c.m00004f(this.f0004b7.p000067, false, false);
					int p3 = c00022e.f000b22 - c00022e.f000b23 - text.Length - 1;
					this.m000753(c00022e, p0, p3);
					break;
				}
				default:
					return;
				}
				return;
			}
			int count = c00022e.f000b22 - c00022e.f000b23;
			byte[] array = this.f0004b7.p000067.ReadBytes(count);
			Shape shape = new Shape(this.f0004b7.p00001f, ShapeType.Image);
			shape.WrapType = WrapType.Inline;
			if (array.Length > 0)
			{
				shape.ImageData.m000bfb(array);
			}
			shape.p00017e = p0;
			c00022e.m000743(shape);
			this.f0004b7.p000076.m0005cb(shape);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00025EE8 File Offset: 0x000240E8
		private void m000753(c00022e p0, c0001fe p1, int p2)
		{
			Shape shape = this.f0004b7.m0001bd(p2);
			if (shape == null)
			{
				return;
			}
			if (c00022f.m000754(shape, p0))
			{
				return;
			}
			shape.p00017e = p1;
			p0.m000743(shape);
			this.f0004b7.p000076.m0005cb(shape);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00025F30 File Offset: 0x00024130
		private static bool m000754(Shape p0, c00022e p1)
		{
			return p0.IsImage && !p0.ImageData.HasImage && p1.f000b28 == enum0000d5.f00053c;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00025F58 File Offset: 0x00024158
		private void m000755(int p0, c0001fe p1)
		{
			c00001f c00001f = this.f0004b7.m0001ae(this.f00003a);
			c000023 c = c00001f.m000042(p0);
			if (c == null)
			{
				return;
			}
			ShapeBase shapeBase = this.f0004b7.m0001bc(c.f001dfe, c00002c.m00005f(this.f00003a));
			if (shapeBase == null)
			{
				return;
			}
			c.m000743(shapeBase);
			shapeBase.p00017e = p1;
			this.f0004b7.p000076.m0005cb(shapeBase);
			this.m000756(shapeBase);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00025FCC File Offset: 0x000241CC
		private void m000756(ShapeBase p0)
		{
			if (p0.IsGroup)
			{
				GroupShape groupShape = (GroupShape)p0;
				for (Node node = groupShape.FirstChild; node != null; node = node.NextSibling)
				{
					this.m000756((ShapeBase)node);
				}
				return;
			}
			c00001f c00001f = this.f0004b7.m0001ae(this.f00003a);
			c00001b c00001b = c00001f.m000044(p0.p0000a6);
			if (c00001b != null && c00001b.p00001b > 0)
			{
				Shape p = (Shape)p0;
				this.f0004b7.p000076.m0005cc(p);
				c00022f c00022f = new c00022f(this.f0004b7, c00002c.m00005e(this.f00003a));
				c00022f.m000171(c00001b.p00005b, c00001b.p00001b);
				this.f0004b7.p000076.m0005cd(p);
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0002608C File Offset: 0x0002428C
		private bool m000757(int p0, c0001fe p1)
		{
			FootnoteType p2 = FootnoteType.Footnote;
			c000008 c = this.f0004b7.p00006d.m00001c(p0);
			if (c == null)
			{
				p2 = FootnoteType.Endnote;
				c = this.f0004b7.p00006e.m00001c(p0);
				if (c == null)
				{
					return false;
				}
			}
			this.f0004b7.p000076.m0005d0(p2, c.f001def, p1);
			c00022f c00022f = new c00022f(this.f0004b7, c000027.m00004d(p2));
			c00022f.m000171(c.p00005b, c.p00001b);
			this.f0004b7.p000076.m0005d1();
			return true;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00026118 File Offset: 0x00024318
		private void m000758(int p0, c0001fe p1)
		{
			c000002 c = this.f0004b7.p00006f.m00001c(p0);
			if (c == null)
			{
				return;
			}
			this.f0004b7.p000076.m0005d2(c.p000559, c.p0000a8, c.p0003a1, p1);
			c00022f c00022f = new c00022f(this.f0004b7, enum0000b5.f00008f);
			c00022f.m000171(c.p00005b, c.p00001b);
			this.f0004b7.p000076.m0005d3();
		}

		// Token: 0x04000824 RID: 2084
		internal const char f000b40 = '(';

		// Token: 0x04000825 RID: 2085
		private readonly c0000b6 f0004b7;

		// Token: 0x04000826 RID: 2086
		private readonly c000232 f000b41 = new c000232();

		// Token: 0x04000827 RID: 2087
		private readonly enum0000b5 f00003a;

		// Token: 0x04000828 RID: 2088
		private readonly c00022d f000b42;

		// Token: 0x04000829 RID: 2089
		private int f000b43;

		// Token: 0x0400082A RID: 2090
		private FieldType f000b44;

		// Token: 0x0400082B RID: 2091
		private c000099 f000b45;

		// Token: 0x0400082C RID: 2092
		private c000099 f000b46;

		// Token: 0x0400082D RID: 2093
		private c000099 f000b47;

		// Token: 0x0400082E RID: 2094
		private c000099 f000b48;
	}
}
