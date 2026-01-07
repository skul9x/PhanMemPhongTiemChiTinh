using System;
using System.IO;
using Aspose.Words.NS012;

namespace Aspose.Words.NS003
{
	// Token: 0x02000093 RID: 147
	internal class c000050 : c000052, i0001af
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x000122B4 File Offset: 0x000104B4
		internal c000050(c000051 revisionAuthors) : base(revisionAuthors)
		{
			this.f001e17 = new c00005b(this, null);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000122CC File Offset: 0x000104CC
		internal void m00001a(byte[] p0, c0001e0 p1)
		{
			this.f0000c0 = p1;
			this.f001e17.m00001a(p0);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000122E4 File Offset: 0x000104E4
		internal c0000a2 m000006(c0001e0 p0)
		{
			return new c0000a2(base.m000006(p0));
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000122F4 File Offset: 0x000104F4
		protected override void WriteCore()
		{
			base.m0000a5(enum000097.f000247, 2030);
			base.m0000a5(enum000097.f00024c, 2010);
			base.m0000a5(enum000097.f00023f, 2020);
			base.m0000a2(enum000097.f000248, 2040);
			base.m0000a2(enum000097.f00024d, 2050);
			base.m0000a2(enum000097.f000255, 2060);
			base.m0000a7(enum000097.f000245, 2070);
			base.m0000a7(enum000097.f000246, 2080);
			base.m0000a7(enum000097.f000261, 2090);
			base.m0000a4(enum000097.f00024e, 2100);
			base.m0000a5(enum000097.f00024f, 2110);
			base.m0000a7(enum000097.f000251, 2120);
			base.m0000af(enum000097.f000264, 2130);
			base.m0000af(enum000097.f000265, 2140);
			base.m0000af(enum000097.f000266, 2150);
			base.m0000af(enum000097.f000267, 2160);
			base.m0000a7(enum000097.f00026a, 2170);
			if (this.f0000c0.m000067(2180))
			{
				this.f0000c2.m000194(enum000097.f000257, (int)this.f0000c0.m0006a1(2180) - 1);
			}
			base.m0000a5(enum000097.f000240, 2190);
			base.m0000a7(enum000097.f000258, 2200);
			base.m0000a5(enum000097.f000259, 2210);
			this.m001266();
			base.m0000b1(enum000097.f00026d, 2130);
			base.m0000b1(enum000097.f00026e, 2140);
			base.m0000b1(enum000097.f00026f, 2150);
			base.m0000b1(enum000097.f000270, 2160);
			base.m0000a9(enum000097.f000272, 2250);
			base.m0000a7(enum000097.f00025a, 2260);
			base.m0000a7(enum000097.f00025b, 2270);
			base.m0000a7(enum000097.f00025c, 2280);
			base.m0000a7(enum000097.f00025d, 2290);
			base.m0000a7(enum000097.f00025e, 2300);
			base.m0000a7(enum000097.f00025f, 2310);
			base.m0000a7(enum000097.f000260, 2312);
			base.m0000a7(enum000097.f000253, 2320);
			base.m0000a7(enum000097.f000254, 2330);
			base.m0000a5(enum000097.f000256, 2340);
			this.m000e46();
			base.m0000a2(enum000097.f000244, 2390);
			base.m0000a7(enum000097.f000252, 2400);
			base.m0000a2(enum000097.f000263, 2410);
			base.m0000a9(enum000097.f000269, 2420);
			base.m0000a7(enum000097.f00026b, 2430);
			base.m0000a7(enum000097.f00026c, 2440);
			base.m0000a2(enum000097.f000262, 2450);
			base.m0000a5(enum000097.f000273, 2500);
			base.m0000a5(enum000097.f000274, 2510);
			base.m0000a5(enum000097.f000275, 2610);
			base.m0000a7(enum000097.f000276, 2520);
			base.m0000a7(enum000097.f000277, 2530);
			base.m0000a7(enum000097.f000278, 2620);
			base.m0000a7(enum000097.f000279, 2630);
			base.m0000bc(enum000097.f00027a, enum000097.f000271);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00012668 File Offset: 0x00010868
		bool i0001af.m0005dc(enum000097 p0, enum000053 p1, int p2, BinaryReader p3)
		{
			if (p1 != enum000053.f0000c7)
			{
				return true;
			}
			this.f000053 = p3;
			if (p0 <= enum000097.f000279)
			{
				if (p0 <= enum000097.f000271)
				{
					if (p0 <= enum000097.f000259)
					{
						switch (p0)
						{
						case enum000097.f00023f:
							this.f0000c0.SetAttr(2020, (enum0001d6)this.f000053.ReadByte());
							return true;
						case enum000097.f000240:
							this.f0000c0.SetAttr(2190, (int)this.f000053.ReadByte());
							return true;
						case (enum000097)12290:
						case (enum000097)12291:
						case (enum000097)12292:
						case (enum000097)12295:
						case (enum000097)12296:
						case (enum000097)12299:
						case (enum000097)12300:
						case enum000097.f00024b:
						case (enum000097)12303:
						case (enum000097)12304:
							break;
						case enum000097.f000243:
							this.f0000c0.SetAttr(2360, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000244:
							this.f0000c0.SetAttr(2390, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000247:
							this.f0000c0.SetAttr(2030, (SectionStart)this.f000053.ReadByte());
							return true;
						case enum000097.f000248:
							this.f0000c0.SetAttr(2040, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f00024c:
							this.f0000c0.SetAttr(2010, (NumberStyle)this.f000053.ReadByte());
							return true;
						case enum000097.f00024d:
							this.f0000c0.SetAttr(2050, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f00024e:
							this.f0000c0.SetAttr(2100, this.f000053.ReadByte() != 1);
							return true;
						case enum000097.f00024f:
							this.f0000c0.SetAttr(2110, (LineNumberRestartMode)this.f000053.ReadByte());
							return true;
						case enum000097.f000250:
							return true;
						default:
							switch (p0)
							{
							case enum000097.f000255:
								this.f0000c0.SetAttr(2060, this.f000053.ReadByte() == 1);
								return true;
							case enum000097.f000256:
								this.f0000c0.SetAttr(2340, (PageVerticalAlignment)this.f000053.ReadByte());
								return true;
							case enum000097.f000259:
								this.f0000c0.SetAttr(2210, (Orientation)this.f000053.ReadByte());
								return true;
							}
							break;
						}
					}
					else
					{
						switch (p0)
						{
						case enum000097.f000273:
							this.f0000c0.SetAttr(2500, (FootnoteLocation)this.f000053.ReadByte());
							return true;
						case enum000097.f000274:
							this.f0000c0.SetAttr(2510, (FootnoteNumberingRule)this.f000053.ReadByte());
							return true;
						case (enum000097)12349:
							break;
						case enum000097.f000275:
							this.f0000c0.SetAttr(2610, (FootnoteNumberingRule)this.f000053.ReadByte());
							return true;
						default:
							switch (p0)
							{
							case enum000097.f000262:
								this.f0000c0.SetAttr(2450, this.f000053.ReadByte() == 1);
								return true;
							case (enum000097)12841:
								break;
							case enum000097.f000263:
								this.f0000c0.SetAttr(2410, this.f000053.ReadByte() == 1);
								return true;
							default:
								if (p0 == enum000097.f000271)
								{
									this.f000053.ReadByte();
									return true;
								}
								break;
							}
							break;
						}
					}
				}
				else if (p0 <= enum000097.f000258)
				{
					switch (p0)
					{
					case enum000097.f000245:
						this.f0000c0.SetAttr(2070, (PaperTray)this.f000053.ReadInt16());
						return true;
					case enum000097.f000246:
						this.f0000c0.SetAttr(2080, (PaperTray)this.f000053.ReadInt16());
						return true;
					case (enum000097)20489:
					case (enum000097)20490:
						break;
					case enum000097.f000249:
						this.f0000c0.SetAttr(2350, (int)(this.f000053.ReadInt16() + 1));
						return true;
					default:
						if (p0 == enum000097.f000251)
						{
							this.f0000c0.SetAttr(2120, (int)this.f000053.ReadInt16());
							return true;
						}
						switch (p0)
						{
						case enum000097.f000257:
							this.f0000c0.SetAttr(2180, (int)(this.f000053.ReadInt16() + 1));
							return true;
						case enum000097.f000258:
							this.f0000c0.SetAttr(2200, (int)this.f000053.ReadInt16());
							return true;
						}
						break;
					}
				}
				else
				{
					if (p0 == enum000097.f000261)
					{
						this.f0000c0.SetAttr(2090, (int)this.f000053.ReadInt16());
						return true;
					}
					switch (p0)
					{
					case enum000097.f00026b:
						this.f0000c0.SetAttr(2430, (int)this.f000053.ReadInt16());
						return true;
					case enum000097.f00026c:
						this.f0000c0.SetAttr(2440, (enum0001ca)this.f000053.ReadInt16());
						return true;
					default:
						switch (p0)
						{
						case enum000097.f000276:
							this.f0000c0.SetAttr(2520, (int)this.f000053.ReadInt16());
							return true;
						case enum000097.f000277:
							this.f0000c0.SetAttr(2530, (NumberStyle)this.f000053.ReadInt16());
							return true;
						case enum000097.f000278:
							this.f0000c0.SetAttr(2620, (int)this.f000053.ReadInt16());
							return true;
						case enum000097.f000279:
							this.f0000c0.SetAttr(2630, (NumberStyle)this.f000053.ReadInt16());
							return true;
						}
						break;
					}
				}
			}
			else if (p0 <= enum000097.f00025f)
			{
				if (p0 <= enum000097.f000272)
				{
					if (p0 == enum000097.f000268)
					{
						int num = (int)this.f000053.ReadUInt16();
						this.f0000c0.SetAttr(2220, (PageBorderAppliesTo)(num & 7));
						this.f0000c0.SetAttr(2230, (num & 24) >> 3 == 0);
						this.f0000c0.SetAttr(2240, (PageBorderDistanceFrom)((num & 224) >> 5));
						return true;
					}
					switch (p0)
					{
					case enum000097.f000264:
						base.m0000b7(2130);
						return true;
					case enum000097.f000265:
						base.m0000b7(2140);
						return true;
					case enum000097.f000266:
						base.m0000b7(2150);
						return true;
					case enum000097.f000267:
						base.m0000b7(2160);
						return true;
					case (enum000097)28719:
						break;
					case enum000097.f000269:
						this.f0000c0.SetAttr(2420, this.f000053.ReadInt32());
						return true;
					default:
						if (p0 == enum000097.f000272)
						{
							this.f0000c0.SetAttr(2250, this.f000053.ReadInt32());
							return true;
						}
						break;
					}
				}
				else
				{
					if (p0 == enum000097.f00024a)
					{
						this.f0000c0.SetAttr(2370, (int)this.f000053.ReadInt16());
						return true;
					}
					if (p0 == enum000097.f000252)
					{
						this.f0000c0.SetAttr(2400, (int)this.f000053.ReadInt16());
						return true;
					}
					switch (p0)
					{
					case enum000097.f00025e:
						this.f0000c0.SetAttr(2300, (int)this.f000053.ReadInt16());
						return true;
					case enum000097.f00025f:
						this.f0000c0.SetAttr(2310, (int)this.f000053.ReadInt16());
						return true;
					}
				}
			}
			else if (p0 <= enum000097.f000260)
			{
				if (p0 == enum000097.f00026a)
				{
					this.f0000c0.SetAttr(2170, (int)this.f000053.ReadInt16());
					return true;
				}
				switch (p0)
				{
				case enum000097.f000253:
					this.f0000c0.SetAttr(2320, (int)this.f000053.ReadInt16());
					return true;
				case enum000097.f000254:
					this.f0000c0.SetAttr(2330, (int)this.f000053.ReadInt16());
					return true;
				default:
					switch (p0)
					{
					case enum000097.f00025a:
						this.f0000c0.SetAttr(2260, (int)this.f000053.ReadInt16());
						return true;
					case enum000097.f00025b:
						this.f0000c0.SetAttr(2270, (int)this.f000053.ReadInt16());
						return true;
					case enum000097.f00025c:
						this.f0000c0.SetAttr(2280, (int)this.f000053.ReadInt16());
						return true;
					case enum000097.f00025d:
						this.f0000c0.SetAttr(2290, (int)this.f000053.ReadInt16());
						return true;
					case enum000097.f000260:
						this.f0000c0.SetAttr(2312, (int)this.f000053.ReadInt16());
						return true;
					}
					break;
				}
			}
			else
			{
				switch (p0)
				{
				case enum000097.f00026d:
					base.m0000b8(2130);
					return true;
				case enum000097.f00026e:
					base.m0000b8(2140);
					return true;
				case enum000097.f00026f:
					base.m0000b8(2150);
					return true;
				case enum000097.f000270:
					base.m0000b8(2160);
					return true;
				default:
					if (p0 == enum000097.f00027a)
					{
						base.m0000bb(new c0001e0());
						return true;
					}
					switch (p0)
					{
					case enum000097.f000241:
					{
						int p4 = (int)this.f000053.ReadByte();
						this.m000ac1(p4).p00034c = (int)this.f000053.ReadInt16();
						return true;
					}
					case enum000097.f000242:
					{
						int p5 = (int)this.f000053.ReadByte();
						this.m000ac1(p5).p00034d = (int)this.f000053.ReadInt16();
						return true;
					}
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000130FC File Offset: 0x000112FC
		private void m000e46()
		{
			object obj = this.f0000c0.m0006ed(2350);
			if (obj != null)
			{
				this.f0000c2.m000194(enum000097.f000249, (int)obj - 1);
			}
			base.m0000a2(enum000097.f000243, 2360);
			base.m0000a7(enum000097.f00024a, 2370);
			c0001df c0001df = (c0001df)this.f0000c0.m0006ed(2380);
			if (c0001df != null)
			{
				for (int i = 0; i < c0001df.p000006; i++)
				{
					this.f0000c2.m000193(enum000097.f000241, i);
					this.f0000c2.Write((short)c0001df.get_p000013(i).p00034c);
					if (i < c0001df.p000006 - 1)
					{
						this.f0000c2.m000193(enum000097.f000242, i);
						this.f0000c2.Write((short)c0001df.get_p000013(i).p00034d);
					}
				}
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x000131DC File Offset: 0x000113DC
		private void m001266()
		{
			if (this.f0000c0.m000067(2220) || this.f0000c0.m000067(2230) || this.f0000c0.m000067(2240))
			{
				int num = (int)this.f0000c0.m0006a1(2220);
				int num2 = ((bool)this.f0000c0.m0006a1(2230)) ? 0 : 1;
				int num3 = (int)this.f0000c0.m0006a1(2240);
				int p = num | num2 << 3 | num3 << 5;
				this.f0000c2.m000194(enum000097.f000268, p);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00013284 File Offset: 0x00011484
		private c0001df m000ac0()
		{
			object obj = this.f0000c0.m0006ed(2380);
			if (obj == null)
			{
				obj = new c0001df();
				this.f0000c0.SetAttr(2380, obj);
			}
			return obj as c0001df;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000132C4 File Offset: 0x000114C4
		private TextColumn m000ac1(int p0)
		{
			c0001df c0001df = this.m000ac0();
			while (c0001df.p000006 <= p0)
			{
				c0001df.m000063(new TextColumn());
			}
			return c0001df.get_p000013(p0);
		}

		// Token: 0x04000448 RID: 1096
		private c00005b f001e17;
	}
}
