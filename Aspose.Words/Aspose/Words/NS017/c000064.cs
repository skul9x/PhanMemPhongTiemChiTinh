using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS033;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x02000263 RID: 611
	internal class c000064
	{
		// Token: 0x060014BB RID: 5307 RVA: 0x000559C4 File Offset: 0x00053BC4
		private c000064(c00009f attrs, i0001ff attrSource, bool isWriteStyleRef, c000063 writer)
		{
			this.f000128 = 0;
			this.f0000eb = null;
			this.f0000ec = null;
			this.f0000ed = null;
			this.f0000ee = null;
			this.f0000ef = null;
			this.f0000f4 = null;
			this.f0000f0 = null;
			this.f0000f1 = null;
			this.f0000f2 = null;
			this.f0000f3 = null;
			this.f0000f5 = null;
			this.f0000f6 = null;
			this.f0000f7 = null;
			this.f0000f8 = null;
			this.f0000f9 = null;
			this.f0000fa = null;
			this.f0000fb = null;
			this.f0000fc = null;
			this.f0000fd = null;
			this.f0000fe = null;
			this.f0000ff = null;
			this.f000100 = null;
			this.f000101 = null;
			this.f000102 = null;
			this.f000103 = null;
			this.f000104 = null;
			this.f000105 = null;
			this.f000106 = null;
			this.f000107 = null;
			this.f000108 = null;
			this.f000109 = null;
			this.f00010a = null;
			this.f00010b = null;
			this.f00010c = null;
			this.f00010d = null;
			this.f00010e = null;
			this.f00010f = null;
			this.f000110 = null;
			this.f000111 = null;
			this.f000112 = null;
			this.f000113 = null;
			this.f000114 = null;
			this.f000115 = null;
			this.f000116 = null;
			this.f000117 = null;
			this.f000118 = null;
			this.f000119 = null;
			this.f00011a = null;
			this.f00011b = null;
			this.f00011c = null;
			this.f00011d = null;
			this.f00011e = null;
			this.f00011f = null;
			this.f000120 = null;
			this.f000121 = null;
			this.f000122 = null;
			this.f000123 = null;
			this.f000124 = null;
			this.f000125 = null;
			this.f000126 = null;
			this.f000127 = null;
			int i = 0;
			while (i < attrs.p000006)
			{
				int num = attrs.m00006c(i);
				object obj = attrs.m00006b(i);
				this.f000128++;
				int num2 = num;
				if (num2 <= 265)
				{
					if (num2 <= 140)
					{
						if (num2 <= 70)
						{
							if (num2 <= 45)
							{
								switch (num2)
								{
								case 10:
									this.f000124 = this.m0000e1((enum000165)obj, attrSource, num);
									break;
								case 11:
								case 13:
									goto IL_ABE;
								case 12:
									this.f000126 = (c0001f9)obj;
									if (!(attrSource is Paragraph))
									{
										this.f000128--;
									}
									break;
								case 14:
									this.f000125 = (c0001f9)obj;
									if (!(attrSource is Paragraph))
									{
										this.f000128--;
									}
									break;
								default:
									if (num2 != 20)
									{
										if (num2 != 45)
										{
											goto IL_ABE;
										}
										this.f000128--;
									}
									else
									{
										this.f00010f = c000112.m000380((Color)obj);
									}
									break;
								}
							}
							else if (num2 != 50)
							{
								if (num2 != 60)
								{
									if (num2 != 70)
									{
										goto IL_ABE;
									}
									this.f0000f7 = this.m0000e1((enum000165)obj, attrSource, num);
								}
								else
								{
									this.f0000f5 = this.m0000e1((enum000165)obj, attrSource, num);
								}
							}
							else if (isWriteStyleRef)
							{
								this.f0000eb = writer.m000a47((int)obj);
							}
							else
							{
								this.f0000eb = null;
								this.f000128--;
							}
						}
						else if (num2 <= 100)
						{
							if (num2 != 80)
							{
								if (num2 != 90)
								{
									if (num2 != 100)
									{
										goto IL_ABE;
									}
									this.f0000fe = this.m0000e1((enum000165)obj, attrSource, num);
								}
								else
								{
									this.f0000fd = this.m0000e1((enum000165)obj, attrSource, num);
								}
							}
							else
							{
								this.f0000fb = this.m0000e1((enum000165)obj, attrSource, num);
							}
						}
						else if (num2 <= 120)
						{
							if (num2 != 110)
							{
								if (num2 != 120)
								{
									goto IL_ABE;
								}
								this.f0000f9 = this.m0000e1((enum000165)obj, attrSource, num);
							}
							else
							{
								this.f0000fa = this.m0000e1((enum000165)obj, attrSource, num);
							}
						}
						else
						{
							switch (num2)
							{
							case 130:
								this.f000103 = this.m0000e1((enum000165)obj, attrSource, num);
								break;
							case 131:
								goto IL_ABE;
							case 132:
								this.f000104 = this.m0000e1((enum000165)obj, attrSource, num);
								break;
							default:
								if (num2 != 140)
								{
									goto IL_ABE;
								}
								this.f000110 = c000112.m00037e((Underline)obj);
								break;
							}
						}
					}
					else if (num2 <= 210)
					{
						if (num2 <= 170)
						{
							if (num2 != 150)
							{
								if (num2 != 160)
								{
									if (num2 != 170)
									{
										goto IL_ABE;
									}
									this.f0000ff = this.m0000e1((enum000165)obj, attrSource, num);
								}
								else
								{
									this.f000105 = obj;
								}
							}
							else
							{
								this.f000109 = obj;
							}
						}
						else if (num2 <= 190)
						{
							if (num2 != 180)
							{
								if (num2 != 190)
								{
									goto IL_ABE;
								}
								this.f00010d = obj;
							}
							else
							{
								this.f000100 = this.m0000e1((enum000165)obj, attrSource, num);
							}
						}
						else if (num2 != 200)
						{
							if (num2 != 210)
							{
								goto IL_ABE;
							}
							this.f00011a = c000112.m000382((enum000061)obj);
						}
						else
						{
							this.f00010c = obj;
						}
					}
					else if (num2 <= 235)
					{
						if (num2 != 220)
						{
							if (num2 != 230)
							{
								if (num2 != 235)
								{
									goto IL_ABE;
								}
								this.f0000ee = (string)obj;
							}
							else
							{
								this.f0000ec = (string)obj;
							}
						}
						else
						{
							this.f00010b = obj;
						}
					}
					else if (num2 <= 250)
					{
						if (num2 != 240)
						{
							if (num2 != 250)
							{
								goto IL_ABE;
							}
							this.f0000f6 = this.m0000e1((enum000165)obj, attrSource, num);
						}
						else
						{
							this.f0000ed = (string)obj;
						}
					}
					else if (num2 != 260)
					{
						if (num2 != 265)
						{
							goto IL_ABE;
						}
						this.f00011b = this.m0000e1((enum000165)obj, attrSource, num);
					}
					else
					{
						this.f0000f8 = this.m0000e1((enum000165)obj, attrSource, num);
					}
				}
				else if (num2 <= 410)
				{
					if (num2 <= 340)
					{
						if (num2 <= 300)
						{
							switch (num2)
							{
							case 268:
								this.f00011c = this.m0000e1((enum000165)obj, attrSource, num);
								break;
							case 269:
								goto IL_ABE;
							case 270:
								this.f0000ef = (string)obj;
								break;
							default:
								if (num2 != 290)
								{
									if (num2 != 300)
									{
										goto IL_ABE;
									}
									this.f0000fc = this.m0000e1((enum000165)obj, attrSource, num);
								}
								else
								{
									this.f00010a = obj;
								}
								break;
							}
						}
						else if (num2 != 310)
						{
							if (num2 != 330)
							{
								if (num2 != 340)
								{
									goto IL_ABE;
								}
								this.f000120 = c000112.m000374((int)obj);
								if (this.f000120 == null)
								{
									this.f000128--;
								}
							}
							else
							{
								this.f000102 = this.m0000e1((enum000165)obj, attrSource, num);
							}
						}
						else
						{
							this.f000115 = c000112.m00037c((TextEffect)obj);
						}
					}
					else if (num2 <= 370)
					{
						if (num2 != 350)
						{
							if (num2 != 360)
							{
								if (num2 != 370)
								{
									goto IL_ABE;
								}
								this.f000117 = (Shading)obj;
							}
							else
							{
								this.f000116 = (Border)obj;
							}
						}
						else
						{
							this.f00010e = obj;
						}
					}
					else if (num2 <= 390)
					{
						if (num2 != 380)
						{
							if (num2 != 390)
							{
								goto IL_ABE;
							}
							this.f00011f = c000112.m000374((int)obj);
							if (this.f00011f == null)
							{
								this.f000128--;
							}
						}
						else
						{
							this.f00011e = c000112.m000374((int)obj);
							if (this.f00011e == null)
							{
								this.f000128--;
							}
						}
					}
					else if (num2 != 400)
					{
						if (num2 != 410)
						{
							goto IL_ABE;
						}
						this.f000121 = c000112.m000374((int)obj, isWriteStyleRef);
					}
					else
					{
						this.f0000f4 = c000112.m000376((enum0001bd)obj);
					}
				}
				else if (num2 <= 500)
				{
					if (num2 <= 440)
					{
						if (num2 != 420)
						{
							if (num2 != 430)
							{
								if (num2 != 440)
								{
									goto IL_ABE;
								}
								this.f000101 = this.m0000e1((enum000165)obj, attrSource, num);
							}
							else
							{
								this.f000123 = c000112.m000374((int)obj, isWriteStyleRef);
							}
						}
						else
						{
							this.f000122 = c000112.m000374((int)obj, isWriteStyleRef);
						}
					}
					else if (num2 <= 460)
					{
						if (num2 != 450)
						{
							if (num2 != 460)
							{
								goto IL_ABE;
							}
							this.f000128--;
						}
						else
						{
							this.f000111 = c0001b6.m0005f9((Color)obj);
						}
					}
					else if (num2 != 470)
					{
						if (num2 != 500)
						{
							goto IL_ABE;
						}
						this.f000106 = obj;
					}
					else
					{
						this.f000128--;
					}
				}
				else if (num2 <= 530)
				{
					if (num2 != 510)
					{
						switch (num2)
						{
						case 520:
							this.f000108 = obj;
							break;
						case 521:
							this.f000112 = (string)obj;
							break;
						case 522:
							this.f000113 = (string)obj;
							break;
						case 523:
							this.f000114 = (string)obj;
							break;
						default:
							if (num2 != 530)
							{
								goto IL_ABE;
							}
							this.f0000f0 = c000112.m000372((enum0001b2)obj);
							break;
						}
					}
					else
					{
						this.f000107 = obj;
					}
				}
				else if (num2 <= 550)
				{
					if (num2 != 540)
					{
						if (num2 != 550)
						{
							goto IL_ABE;
						}
						this.f0000f2 = c000112.m000372((enum0001b2)obj);
					}
					else
					{
						this.f0000f1 = c000112.m000372((enum0001b2)obj);
					}
				}
				else if (num2 != 560)
				{
					if (num2 != 10010)
					{
						goto IL_ABE;
					}
					this.f000127 = (c00026c)obj;
				}
				else
				{
					this.f0000f3 = c000112.m000372((enum0001b2)obj);
				}
				IL_ACC:
				i++;
				continue;
				IL_ABE:
				this.f000128--;
				goto IL_ACC;
			}
			if (!c0001c3.m00064e(this.f00011e) && c0001c3.m00064e(this.f000121))
			{
				this.f00011e = this.f000121;
			}
			if (!c0001c3.m00064e(this.f00011f) && c0001c3.m00064e(this.f000122))
			{
				this.f00011f = this.f000122;
			}
			if (!c0001c3.m00064e(this.f000120) && c0001c3.m00064e(this.f000123))
			{
				this.f000120 = this.f000123;
			}
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x00056520 File Offset: 0x00054720
		internal static bool m0000dc(c0001fe p0, i0001ff p1, bool p2, c000063 p3)
		{
			c00005f p4 = p3.p000568;
			if (p0.p000577 != null)
			{
				c0001fe c0001fe = (c0001fe)p0.Clone();
				c0001fe c0001fe2 = (c0001fe)p0.Clone();
				c0001fe2.m0012b1(true);
				c000064.m0000df(c0001fe2, p1, true, p2, p3);
				p3.m00128c("w:rPrChange", p0.p000577);
				c0001fe.m000071(14);
				c0001fe.m000071(12);
				c000064.m0000df(c0001fe, p1, true, false, p3);
				p4.m000709();
				p3.m00128d();
				p4.m000709();
				return true;
			}
			if (c000064.m0000df(p0, p1, true, p2, p3))
			{
				p4.m000709();
				return true;
			}
			return false;
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x000565BC File Offset: 0x000547BC
		internal static void m0000dd(c0001fe p0, i0001ff p1, c000063 p2)
		{
			if (c000064.m0000df(p0, p1, false, false, p2))
			{
				p2.p000568.m000709();
			}
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x000565D8 File Offset: 0x000547D8
		private static void m0000de(c0001f9 p0, c000063 p1)
		{
			if (p0 != null)
			{
				p1.m00128c(p0);
				p1.m00128d();
			}
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x000565EC File Offset: 0x000547EC
		private static bool m0000df(c0001fe p0, i0001ff p1, bool p2, bool p3, c000063 p4)
		{
			if (p0 == null)
			{
				return false;
			}
			c000064 c = new c000064(p0, p1, p2, p4);
			c00005f p5 = p4.p000568;
			if (c.f000128 > 0)
			{
				if (p3)
				{
					p5.m000708("w:pPr");
				}
				p5.m000708("w:rPr");
				if (p1 is Paragraph)
				{
					c000064.m0000de(p0.p000593, p4);
					c000064.m0000de(p0.p000592, p4);
				}
				c.m0000e0(p5);
				return true;
			}
			return false;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00056660 File Offset: 0x00054860
		private void m0000e0(c00005f p0)
		{
			p0.m000a33("w:rStyle", this.f0000eb);
			p0.m000a37("w:rFonts", new object[]
			{
				"w:ascii",
				this.f0000ec,
				"w:eastAsia",
				this.f0000ee,
				"w:hAnsi",
				this.f0000ed,
				"w:asciiTheme",
				this.f0000f0,
				"w:eastAsiaTheme",
				this.f0000f2,
				"w:hAnsiTheme",
				this.f0000f1,
				"w:cs",
				this.f0000ef,
				"w:cstheme",
				this.f0000f3,
				"w:hint",
				this.f0000f4
			});
			p0.m000a33("w:b", this.f0000f5);
			p0.m000a33("w:bCs", this.f0000f6);
			p0.m000a33("w:i", this.f0000f7);
			p0.m000a33("w:iCs", this.f0000f8);
			p0.m000a33("w:caps", this.f0000f9);
			p0.m000a33("w:smallCaps", this.f0000fa);
			p0.m000a33("w:strike", this.f0000fb);
			p0.m000a33("w:dstrike", this.f0000fc);
			p0.m000a33("w:outline", this.f0000fd);
			p0.m000a33("w:shadow", this.f0000fe);
			p0.m000a33("w:emboss", this.f0000ff);
			p0.m000a33("w:imprint", this.f000100);
			p0.m000a33("w:noProof", this.f000101);
			p0.m000a33("w:snapToGrid", this.f000102);
			p0.m000a33("w:vanish", this.f000103);
			p0.m000a33("w:webHidden", this.f000104);
			p0.m000a37("w:color", new object[]
			{
				"w:val",
				this.f000105,
				"w:themeColor",
				this.f000106,
				"w:themeShade",
				this.f000107,
				"w:themeTint",
				this.f000108
			});
			p0.m000a33("w:spacing", this.f000109);
			p0.m000a33("w:w", this.f00010a);
			p0.m000a33("w:kern", this.f00010b);
			p0.m000a33("w:position", this.f00010c);
			p0.m000a33("w:sz", this.f00010d);
			p0.m000a33("w:szCs", this.f00010e);
			p0.m000a33("w:highlight", this.f00010f);
			p0.m000a37("w:u", new object[]
			{
				"w:val",
				this.f000110,
				"w:color",
				this.f000111
			});
			p0.m000a33("w:effect", this.f000115);
			p0.m000a3f("w:bdr", this.f000116);
			p0.m000a40(this.f000117);
			p0.m000a37("w:fitText", new object[]
			{
				"w:val",
				this.f000118,
				"w:id",
				this.f000119
			});
			p0.m000a33("w:vertAlign", this.f00011a);
			p0.m000a33("w:rtl", this.f00011b);
			p0.m000a33("w:cs", this.f00011c);
			p0.m000a33("w:em", this.f00011d);
			if ((this.f00011e == "" || this.f00011f == "" || this.f000120 == "") && this.f00011e + this.f00011f + this.f000120 == "")
			{
				p0.m00070c("w:lang");
			}
			else
			{
				p0.m000a37("w:lang", new object[]
				{
					"w:val",
					this.f00011e,
					"w:eastAsia",
					this.f00011f,
					"w:bidi",
					this.f000120
				});
			}
			p0.m000a33("w:specVanish", this.f000124);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x00056AB4 File Offset: 0x00054CB4
		private object m0000e1(enum000165 p0, i0001ff p1, int p2)
		{
			switch (p0)
			{
			case enum000165.f000723:
				return false;
			case enum000165.f000724:
				return true;
			default:
				switch (p0)
				{
				case enum000165.f000725:
					return null;
				case enum000165.f000726:
					return c000272.m000817(c000272.m000815((enum000165)p1.m0006cf(p2)));
				default:
					throw new InvalidOperationException(string.Intern("Unknown BoolEx value."));
				}
				break;
			}
		}

		// Token: 0x0400151F RID: 5407
		private string f0000eb;

		// Token: 0x04001520 RID: 5408
		private string f0000ec;

		// Token: 0x04001521 RID: 5409
		private string f0000ed;

		// Token: 0x04001522 RID: 5410
		private string f0000ee;

		// Token: 0x04001523 RID: 5411
		private string f0000ef;

		// Token: 0x04001524 RID: 5412
		private string f0000f0;

		// Token: 0x04001525 RID: 5413
		private string f0000f1;

		// Token: 0x04001526 RID: 5414
		private string f0000f2;

		// Token: 0x04001527 RID: 5415
		private string f0000f3;

		// Token: 0x04001528 RID: 5416
		private string f0000f4;

		// Token: 0x04001529 RID: 5417
		private object f0000f5;

		// Token: 0x0400152A RID: 5418
		private object f0000f6;

		// Token: 0x0400152B RID: 5419
		private object f0000f7;

		// Token: 0x0400152C RID: 5420
		private object f0000f8;

		// Token: 0x0400152D RID: 5421
		private object f0000f9;

		// Token: 0x0400152E RID: 5422
		private object f0000fa;

		// Token: 0x0400152F RID: 5423
		private object f0000fb;

		// Token: 0x04001530 RID: 5424
		private object f0000fc;

		// Token: 0x04001531 RID: 5425
		private object f0000fd;

		// Token: 0x04001532 RID: 5426
		private object f0000fe;

		// Token: 0x04001533 RID: 5427
		private object f0000ff;

		// Token: 0x04001534 RID: 5428
		private object f000100;

		// Token: 0x04001535 RID: 5429
		private object f000101;

		// Token: 0x04001536 RID: 5430
		private object f000102;

		// Token: 0x04001537 RID: 5431
		private object f000103;

		// Token: 0x04001538 RID: 5432
		private object f000104;

		// Token: 0x04001539 RID: 5433
		private object f000105;

		// Token: 0x0400153A RID: 5434
		private object f000106;

		// Token: 0x0400153B RID: 5435
		private object f000107;

		// Token: 0x0400153C RID: 5436
		private object f000108;

		// Token: 0x0400153D RID: 5437
		private object f000109;

		// Token: 0x0400153E RID: 5438
		private object f00010a;

		// Token: 0x0400153F RID: 5439
		private object f00010b;

		// Token: 0x04001540 RID: 5440
		private object f00010c;

		// Token: 0x04001541 RID: 5441
		private object f00010d;

		// Token: 0x04001542 RID: 5442
		private object f00010e;

		// Token: 0x04001543 RID: 5443
		private string f00010f;

		// Token: 0x04001544 RID: 5444
		private string f000110;

		// Token: 0x04001545 RID: 5445
		private string f000111;

		// Token: 0x04001546 RID: 5446
		private string f000112;

		// Token: 0x04001547 RID: 5447
		private string f000113;

		// Token: 0x04001548 RID: 5448
		private string f000114;

		// Token: 0x04001549 RID: 5449
		private string f000115;

		// Token: 0x0400154A RID: 5450
		private Border f000116;

		// Token: 0x0400154B RID: 5451
		private Shading f000117;

		// Token: 0x0400154C RID: 5452
		private string f000118;

		// Token: 0x0400154D RID: 5453
		private string f000119;

		// Token: 0x0400154E RID: 5454
		private string f00011a;

		// Token: 0x0400154F RID: 5455
		private object f00011b;

		// Token: 0x04001550 RID: 5456
		private object f00011c;

		// Token: 0x04001551 RID: 5457
		private string f00011d;

		// Token: 0x04001552 RID: 5458
		private string f00011e;

		// Token: 0x04001553 RID: 5459
		private string f00011f;

		// Token: 0x04001554 RID: 5460
		private string f000120;

		// Token: 0x04001555 RID: 5461
		private string f000121;

		// Token: 0x04001556 RID: 5462
		private string f000122;

		// Token: 0x04001557 RID: 5463
		private string f000123;

		// Token: 0x04001558 RID: 5464
		private object f000124;

		// Token: 0x04001559 RID: 5465
		internal c0001f9 f000125;

		// Token: 0x0400155A RID: 5466
		internal c0001f9 f000126;

		// Token: 0x0400155B RID: 5467
		internal c00026c f000127;

		// Token: 0x0400155C RID: 5468
		internal int f000128;
	}
}
