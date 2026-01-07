using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS028;
using Aspose.Words.NS037;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B5 RID: 1205
	internal struct c00052c
	{
		// Token: 0x06002BA8 RID: 11176 RVA: 0x000F7420 File Offset: 0x000F5620
		internal c00052c(c0001fe runPr, i0001ff attrSource, c00052a context, bool writeStyleRef)
		{
			this.f000128 = 0;
			this.f0000eb = null;
			this.f0000ec = null;
			this.f0000ed = null;
			this.f0000ee = null;
			this.f0000ef = null;
			this.f0000f4 = null;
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
			this.f000109 = null;
			this.f00010a = null;
			this.f00010b = null;
			this.f00010c = null;
			this.f00010d = null;
			this.f00010e = null;
			this.f00010f = null;
			this.f000110 = null;
			this.f000111 = null;
			this.f000115 = null;
			this.f000116 = null;
			this.f000117 = null;
			this.f000118 = null;
			this.f000119 = null;
			this.f00011a = null;
			this.f00011b = null;
			this.f00011c = null;
			this.f00011d = null;
			this.f0018d1 = null;
			this.f0018d2 = null;
			this.f00011e = null;
			this.f00011f = null;
			this.f000120 = null;
			this.f000121 = null;
			this.f000122 = null;
			this.f000123 = null;
			this.f000124 = null;
			this.f0018d3 = null;
			this.f0018d4 = null;
			this.f0018d5 = null;
			this.f000125 = null;
			this.f000126 = null;
			this.f000127 = null;
			this.m000dd0(runPr, attrSource, context, writeStyleRef);
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000F75C8 File Offset: 0x000F57C8
		internal void m000dd0(c00009f p0, i0001ff p1, c00052a p2, bool p3)
		{
			int i = 0;
			while (i < p0.p000006)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				this.f000128++;
				int num2 = num;
				if (num2 <= 235)
				{
					if (num2 <= 120)
					{
						if (num2 <= 60)
						{
							if (num2 <= 20)
							{
								switch (num2)
								{
								case 10:
									this.f000124 = this.m0000e1((enum000165)obj, p1, num);
									break;
								case 11:
								case 13:
									goto IL_76C;
								case 12:
									this.f000126 = (c0001f9)obj;
									break;
								case 14:
									this.f000125 = (c0001f9)obj;
									break;
								default:
									if (num2 != 20)
									{
										goto IL_76C;
									}
									this.f00010f = c0000c3.m000205((Color)obj);
									break;
								}
							}
							else if (num2 != 45)
							{
								if (num2 != 50)
								{
									if (num2 != 60)
									{
										goto IL_76C;
									}
									this.f0000f5 = this.m0000e1((enum000165)obj, p1, num);
								}
								else if (p3)
								{
									this.f0000eb = p2.m000a47((int)obj);
								}
								else
								{
									this.f0000eb = null;
									this.f000128--;
								}
							}
							else
							{
								this.f000128--;
							}
						}
						else if (num2 <= 90)
						{
							if (num2 != 70)
							{
								if (num2 != 80)
								{
									if (num2 != 90)
									{
										goto IL_76C;
									}
									this.f0000fd = this.m0000e1((enum000165)obj, p1, num);
								}
								else
								{
									this.f0000fb = this.m0000e1((enum000165)obj, p1, num);
								}
							}
							else
							{
								this.f0000f7 = this.m0000e1((enum000165)obj, p1, num);
							}
						}
						else if (num2 != 100)
						{
							if (num2 != 110)
							{
								if (num2 != 120)
								{
									goto IL_76C;
								}
								this.f0000f9 = this.m0000e1((enum000165)obj, p1, num);
							}
							else
							{
								this.f0000fa = this.m0000e1((enum000165)obj, p1, num);
							}
						}
						else
						{
							this.f0000fe = this.m0000e1((enum000165)obj, p1, num);
						}
					}
					else if (num2 <= 180)
					{
						if (num2 <= 150)
						{
							switch (num2)
							{
							case 130:
								this.f000103 = this.m0000e1((enum000165)obj, p1, num);
								break;
							case 131:
								goto IL_76C;
							case 132:
								this.f000104 = this.m0000e1((enum000165)obj, p1, num);
								break;
							default:
								if (num2 != 140)
								{
									if (num2 != 150)
									{
										goto IL_76C;
									}
									this.f000109 = obj;
								}
								else
								{
									this.f000110 = c0000c3.m000201((Underline)obj);
								}
								break;
							}
						}
						else if (num2 != 160)
						{
							if (num2 != 170)
							{
								if (num2 != 180)
								{
									goto IL_76C;
								}
								this.f000100 = this.m0000e1((enum000165)obj, p1, num);
							}
							else
							{
								this.f0000ff = this.m0000e1((enum000165)obj, p1, num);
							}
						}
						else
						{
							this.f000105 = obj;
						}
					}
					else if (num2 <= 210)
					{
						if (num2 != 190)
						{
							if (num2 != 200)
							{
								if (num2 != 210)
								{
									goto IL_76C;
								}
								this.f00011a = c0000c3.m000207((enum000061)obj);
							}
							else
							{
								this.f00010c = obj;
							}
						}
						else
						{
							this.f00010d = obj;
						}
					}
					else if (num2 != 220)
					{
						if (num2 != 230)
						{
							if (num2 != 235)
							{
								goto IL_76C;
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
				else if (num2 <= 360)
				{
					if (num2 <= 290)
					{
						if (num2 <= 260)
						{
							if (num2 != 240)
							{
								if (num2 != 250)
								{
									if (num2 != 260)
									{
										goto IL_76C;
									}
									this.f0000f8 = this.m0000e1((enum000165)obj, p1, num);
								}
								else
								{
									this.f0000f6 = this.m0000e1((enum000165)obj, p1, num);
								}
							}
							else
							{
								this.f0000ed = (string)obj;
							}
						}
						else if (num2 != 265)
						{
							switch (num2)
							{
							case 268:
								this.f00011c = this.m0000e1((enum000165)obj, p1, num);
								break;
							case 269:
								goto IL_76C;
							case 270:
								this.f0000ef = (string)obj;
								break;
							default:
								if (num2 != 290)
								{
									goto IL_76C;
								}
								this.f00010a = obj;
								break;
							}
						}
						else
						{
							this.f00011b = this.m0000e1((enum000165)obj, p1, num);
						}
					}
					else if (num2 <= 330)
					{
						if (num2 != 300)
						{
							if (num2 != 310)
							{
								if (num2 != 330)
								{
									goto IL_76C;
								}
								this.f000102 = this.m0000e1((enum000165)obj, p1, num);
							}
							else
							{
								this.f000115 = c0000c3.m0001ff((TextEffect)obj);
							}
						}
						else
						{
							this.f0000fc = this.m0000e1((enum000165)obj, p1, num);
						}
					}
					else if (num2 != 340)
					{
						if (num2 != 350)
						{
							if (num2 != 360)
							{
								goto IL_76C;
							}
							this.f000116 = (Border)obj;
						}
						else
						{
							this.f00010e = obj;
						}
					}
					else
					{
						this.f000120 = c0000c3.m0001f5((int)obj);
						if (this.f000120 == null)
						{
							this.f000128--;
						}
					}
				}
				else if (num2 <= 420)
				{
					if (num2 <= 390)
					{
						if (num2 != 370)
						{
							if (num2 != 380)
							{
								if (num2 != 390)
								{
									goto IL_76C;
								}
								this.f00011f = c0000c3.m0001f5((int)obj);
								if (this.f00011f == null)
								{
									this.f000128--;
								}
							}
							else
							{
								this.f00011e = c0000c3.m0001f5((int)obj);
								if (this.f00011e == null)
								{
									this.f000128--;
								}
							}
						}
						else
						{
							this.f000117 = (Shading)obj;
						}
					}
					else if (num2 != 400)
					{
						if (num2 != 410)
						{
							if (num2 != 420)
							{
								goto IL_76C;
							}
							this.f000122 = c0000c3.m0001f5((int)obj, p3);
						}
						else
						{
							this.f000121 = c0000c3.m0001f5((int)obj, p3);
						}
					}
					else
					{
						this.f0000f4 = c0000c3.m0001f7((enum0001bd)obj);
					}
				}
				else if (num2 <= 450)
				{
					if (num2 != 430)
					{
						if (num2 != 440)
						{
							if (num2 != 450)
							{
								goto IL_76C;
							}
							this.f000111 = c0001b6.m0005f9((Color)obj);
						}
						else
						{
							this.f000101 = this.m0000e1((enum000165)obj, p1, num);
						}
					}
					else
					{
						this.f000123 = c0000c3.m0001f5((int)obj, p3);
					}
				}
				else if (num2 != 460)
				{
					if (num2 != 470)
					{
						if (num2 != 10010)
						{
							goto IL_76C;
						}
						this.f000127 = (c00026c)obj;
					}
				}
				else
				{
					this.f0018d2 = c0000c3.m000203((enum0001c0)obj);
				}
				IL_77A:
				i++;
				continue;
				IL_76C:
				this.f000128--;
				goto IL_77A;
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

		// Token: 0x06002BAA RID: 11178 RVA: 0x000F7DD4 File Offset: 0x000F5FD4
		internal void m0000e0(c000529 p0)
		{
			p0.m000a33("w:rStyle", this.f0000eb);
			p0.m000a37("w:rFonts", new object[]
			{
				"w:ascii",
				this.f0000ec,
				"w:fareast",
				this.f0000ee,
				"w:h-ansi",
				this.f0000ed,
				"w:cs",
				this.f0000ef,
				"w:hint",
				this.f0000f4
			});
			p0.m000a33("w:b", this.f0000f5);
			p0.m000a33("w:b-cs", this.f0000f6);
			p0.m000a33("w:i", this.f0000f7);
			p0.m000a33("w:i-cs", this.f0000f8);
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
			p0.m000a33("w:color", this.f000105);
			p0.m000a33("w:spacing", this.f000109);
			p0.m000a33("w:w", this.f00010a);
			p0.m000a33("w:kern", this.f00010b);
			p0.m000a33("w:position", this.f00010c);
			p0.m000a33("w:sz", this.f00010d);
			p0.m000a33("w:sz-cs", this.f00010e);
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
			p0.m000a37("w:hyphen", new object[]
			{
				"w:val",
				this.f0018d1,
				"w:rule",
				this.f0018d2
			});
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
					"w:fareast",
					this.f00011f,
					"w:bidi",
					this.f000120
				});
			}
			p0.m000a33("w:specVanish", this.f000124);
			p0.m000a33("wx:font", this.f0018d3);
			p0.m000a37("wx:sym", new object[]
			{
				"wx:font",
				this.f0018d4,
				"wx:char",
				this.f0018d5
			});
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000F8218 File Offset: 0x000F6418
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

		// Token: 0x040022FA RID: 8954
		private string f0000eb;

		// Token: 0x040022FB RID: 8955
		private string f0000ec;

		// Token: 0x040022FC RID: 8956
		private string f0000ed;

		// Token: 0x040022FD RID: 8957
		private string f0000ee;

		// Token: 0x040022FE RID: 8958
		private string f0000ef;

		// Token: 0x040022FF RID: 8959
		private string f0000f4;

		// Token: 0x04002300 RID: 8960
		private object f0000f5;

		// Token: 0x04002301 RID: 8961
		private object f0000f6;

		// Token: 0x04002302 RID: 8962
		private object f0000f7;

		// Token: 0x04002303 RID: 8963
		private object f0000f8;

		// Token: 0x04002304 RID: 8964
		private object f0000f9;

		// Token: 0x04002305 RID: 8965
		private object f0000fa;

		// Token: 0x04002306 RID: 8966
		private object f0000fb;

		// Token: 0x04002307 RID: 8967
		private object f0000fc;

		// Token: 0x04002308 RID: 8968
		private object f0000fd;

		// Token: 0x04002309 RID: 8969
		private object f0000fe;

		// Token: 0x0400230A RID: 8970
		private object f0000ff;

		// Token: 0x0400230B RID: 8971
		private object f000100;

		// Token: 0x0400230C RID: 8972
		private object f000101;

		// Token: 0x0400230D RID: 8973
		private object f000102;

		// Token: 0x0400230E RID: 8974
		private object f000103;

		// Token: 0x0400230F RID: 8975
		private object f000104;

		// Token: 0x04002310 RID: 8976
		private object f000105;

		// Token: 0x04002311 RID: 8977
		private object f000109;

		// Token: 0x04002312 RID: 8978
		private object f00010a;

		// Token: 0x04002313 RID: 8979
		private object f00010b;

		// Token: 0x04002314 RID: 8980
		private object f00010c;

		// Token: 0x04002315 RID: 8981
		private object f00010d;

		// Token: 0x04002316 RID: 8982
		private object f00010e;

		// Token: 0x04002317 RID: 8983
		private string f00010f;

		// Token: 0x04002318 RID: 8984
		private string f000110;

		// Token: 0x04002319 RID: 8985
		private string f000111;

		// Token: 0x0400231A RID: 8986
		private string f000115;

		// Token: 0x0400231B RID: 8987
		private Border f000116;

		// Token: 0x0400231C RID: 8988
		private Shading f000117;

		// Token: 0x0400231D RID: 8989
		private string f000118;

		// Token: 0x0400231E RID: 8990
		private string f000119;

		// Token: 0x0400231F RID: 8991
		private string f00011a;

		// Token: 0x04002320 RID: 8992
		private object f00011b;

		// Token: 0x04002321 RID: 8993
		private object f00011c;

		// Token: 0x04002322 RID: 8994
		private string f00011d;

		// Token: 0x04002323 RID: 8995
		private string f0018d1;

		// Token: 0x04002324 RID: 8996
		private string f0018d2;

		// Token: 0x04002325 RID: 8997
		private string f00011e;

		// Token: 0x04002326 RID: 8998
		private string f00011f;

		// Token: 0x04002327 RID: 8999
		private string f000120;

		// Token: 0x04002328 RID: 9000
		private string f000121;

		// Token: 0x04002329 RID: 9001
		private string f000122;

		// Token: 0x0400232A RID: 9002
		private string f000123;

		// Token: 0x0400232B RID: 9003
		private object f000124;

		// Token: 0x0400232C RID: 9004
		private string f0018d3;

		// Token: 0x0400232D RID: 9005
		private string f0018d4;

		// Token: 0x0400232E RID: 9006
		private string f0018d5;

		// Token: 0x0400232F RID: 9007
		internal c0001f9 f000125;

		// Token: 0x04002330 RID: 9008
		internal c0001f9 f000126;

		// Token: 0x04002331 RID: 9009
		internal c00026c f000127;

		// Token: 0x04002332 RID: 9010
		internal int f000128;
	}
}
