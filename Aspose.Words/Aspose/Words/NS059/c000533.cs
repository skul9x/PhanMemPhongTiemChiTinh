using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS028;

namespace Aspose.Words.NS059
{
	// Token: 0x020004BC RID: 1212
	internal struct c000533
	{
		// Token: 0x06002BC5 RID: 11205 RVA: 0x000FB254 File Offset: 0x000F9454
		internal c000533(c000528 writer, c0001e0 sectPr)
		{
			this.f0000c2 = writer;
			this.f001066 = sectPr;
			this.f001913 = null;
			this.f001914 = null;
			this.f001915 = null;
			this.f001916 = null;
			this.f0006de = null;
			this.f000713 = null;
			this.f0006df = null;
			this.f000712 = null;
			this.f001917 = null;
			this.f001918 = null;
			this.f001919 = null;
			this.f00191a = null;
			this.f00191b = null;
			this.f00191c = null;
			this.f00191d = null;
			this.f00191e = null;
			this.f0006da = null;
			this.f0006dc = null;
			this.f0006db = null;
			this.f0006dd = null;
			this.f00191f = null;
			this.f001920 = null;
			this.f001921 = null;
			this.f001922 = null;
			this.f001923 = null;
			this.f001924 = null;
			this.f001925 = null;
			this.f001926 = null;
			this.f001927 = null;
			this.f001928 = null;
			this.f001929 = null;
			this.f00192a = null;
			this.f00014f = null;
			this.f00192b = null;
			this.f00192c = null;
			this.f00192d = null;
			this.f00192e = null;
			this.f00011a = null;
			this.f000b5e = null;
			this.f00192f = null;
			this.f001930 = null;
			this.f001931 = null;
			this.f001932 = null;
			this.f001910 = null;
			this.f000127 = null;
			this.m000dd0(sectPr);
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000FB3B4 File Offset: 0x000F95B4
		internal void m000dd0(c00009f p0)
		{
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 2230)
				{
					if (num2 <= 2120)
					{
						if (num2 <= 2060)
						{
							if (num2 <= 2020)
							{
								if (num2 != 2010)
								{
									if (num2 == 2020)
									{
										this.f001926 = c0000e4.m000297((enum0001d6)obj);
									}
								}
								else
								{
									this.f001923 = c0000fe.m00033b((NumberStyle)obj);
								}
							}
							else if (num2 != 2030)
							{
								if (num2 != 2040)
								{
									if (num2 == 2060)
									{
										this.f00192a = obj;
									}
								}
								else
								{
									this.f001930 = obj;
								}
							}
							else
							{
								this.f00192e = c0000e4.m0002a1((SectionStart)obj);
							}
						}
						else if (num2 <= 2090)
						{
							if (num2 != 2070)
							{
								if (num2 != 2080)
								{
									if (num2 == 2090)
									{
										this.f001916 = c000239.m00076b((int)obj);
									}
								}
								else
								{
									this.f00191b = c000239.m00076b((int)obj);
								}
							}
							else
							{
								this.f00191a = c000239.m00076b((int)obj);
							}
						}
						else if (num2 != 2100)
						{
							if (num2 != 2110)
							{
								if (num2 == 2120)
								{
									this.f00191f = c000239.m00076b((int)obj);
								}
							}
							else
							{
								this.f001922 = c0000e4.m000299((LineNumberRestartMode)obj);
							}
						}
						else
						{
							this.f001932 = obj;
						}
					}
					else if (num2 <= 2170)
					{
						if (num2 <= 2140)
						{
							if (num2 != 2130)
							{
								if (num2 == 2140)
								{
									this.f0006dc = (Border)obj;
								}
							}
							else
							{
								this.f0006da = (Border)obj;
							}
						}
						else if (num2 != 2150)
						{
							if (num2 != 2160)
							{
								if (num2 == 2170)
								{
									this.f00192c = c000239.m00076b((int)obj);
								}
							}
							else
							{
								this.f0006dd = (Border)obj;
							}
						}
						else
						{
							this.f0006db = (Border)obj;
						}
					}
					else if (num2 <= 2200)
					{
						if (num2 != 2180)
						{
							if (num2 != 2190)
							{
								if (num2 == 2200)
								{
									bool flag = (bool)p0.m0006a1(2050);
									if (flag)
									{
										this.f001924 = c000239.m00076b((int)obj);
									}
								}
							}
							else
							{
								this.f001925 = c000239.m00076b((int)obj);
							}
						}
						else
						{
							this.f001920 = c000239.m00076b((int)obj - 1);
						}
					}
					else if (num2 != 2210)
					{
						if (num2 != 2220)
						{
							if (num2 == 2230)
							{
								if ((bool)obj)
								{
									this.f00191c = "front";
								}
								else
								{
									this.f00191c = "back";
								}
							}
						}
						else
						{
							this.f00191d = c0000e4.m00029d((PageBorderAppliesTo)obj);
						}
					}
					else
					{
						this.f001915 = c0000e4.m00029f((Orientation)obj);
					}
				}
				else if (num2 <= 2350)
				{
					if (num2 <= 2290)
					{
						if (num2 <= 2260)
						{
							if (num2 != 2240)
							{
								if (num2 == 2260)
								{
									this.f001913 = c000239.m00076b((int)obj);
								}
							}
							else
							{
								this.f00191e = c0000e4.m00029b((PageBorderDistanceFrom)obj);
							}
						}
						else if (num2 != 2270)
						{
							if (num2 != 2280)
							{
								if (num2 == 2290)
								{
									this.f000713 = c000239.m00076b((int)obj);
								}
							}
							else
							{
								this.f000712 = c000239.m00076b((int)obj);
							}
						}
						else
						{
							this.f001914 = c000239.m00076b((int)obj);
						}
					}
					else if (num2 <= 2320)
					{
						if (num2 != 2300)
						{
							switch (num2)
							{
							case 2310:
								this.f0006df = c000239.m00076b((int)obj);
								break;
							case 2311:
								break;
							case 2312:
								this.f001919 = c000239.m00076b((int)obj);
								break;
							default:
								if (num2 == 2320)
								{
									this.f001917 = c000239.m00076b((int)obj);
								}
								break;
							}
						}
						else
						{
							this.f0006de = c000239.m00076b((int)obj);
						}
					}
					else if (num2 != 2330)
					{
						if (num2 != 2340)
						{
							if (num2 == 2350)
							{
								this.f001929 = c000239.m00076b((int)obj);
							}
						}
						else
						{
							this.f00011a = c0000e4.m000295((PageVerticalAlignment)obj);
						}
					}
					else
					{
						this.f001918 = c000239.m00076b((int)obj);
					}
				}
				else if (num2 <= 2400)
				{
					if (num2 <= 2370)
					{
						if (num2 != 2360)
						{
							if (num2 == 2370)
							{
								this.f001928 = c000239.m00076b((int)obj);
							}
						}
						else
						{
							this.f001927 = obj;
						}
					}
					else if (num2 != 2380)
					{
						if (num2 != 2390)
						{
							if (num2 == 2400)
							{
								this.f001921 = c000239.m00076b((int)obj);
							}
						}
						else
						{
							this.f001931 = obj;
						}
					}
					else
					{
						this.f00014f = (c0001df)obj;
					}
				}
				else if (num2 <= 2430)
				{
					if (num2 != 2410)
					{
						if (num2 != 2420)
						{
							if (num2 == 2430)
							{
								this.f00192b = c0000e4.m00028d((enum0001dd)obj);
							}
						}
						else
						{
							this.f00192d = c000239.m00076b((int)obj);
						}
					}
					else
					{
						this.f00192f = obj;
					}
				}
				else if (num2 != 2440)
				{
					if (num2 != 2450)
					{
						if (num2 == 10010)
						{
							this.f000127 = (c00026c)obj;
						}
					}
					else
					{
						this.f000b5e = obj;
					}
				}
				else
				{
					this.f001910 = c0000fe.m00033d((enum0001ca)obj);
				}
			}
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000FBA38 File Offset: 0x000F9C38
		internal void m0000e0(c000529 p0)
		{
			if (this.f001917 == null)
			{
				this.f001917 = c000239.m00076b((int)c0001e0.m0012dd(2320));
			}
			if (this.f001918 == null)
			{
				this.f001918 = c000239.m00076b((int)c0001e0.m0012dd(2330));
			}
			if (this.f001928 == null)
			{
				this.f001928 = c000239.m00076b((int)c0001e0.m0012dd(2370));
			}
			c000532.m00016e(this.f0000c2, this.f001066, false);
			p0.m000a33("w:type", this.f00192e);
			p0.m000a37("w:pgSz", new object[]
			{
				"w:w",
				this.f001913,
				"w:h",
				this.f001914,
				"w:orient",
				this.f001915,
				"w:code",
				this.f001916
			});
			p0.m000a37("w:pgMar", new object[]
			{
				"w:top",
				this.f0006de,
				"w:right",
				this.f000713,
				"w:bottom",
				this.f0006df,
				"w:left",
				this.f000712,
				"w:header",
				this.f001917,
				"w:footer",
				this.f001918,
				"w:gutter",
				this.f001919
			});
			p0.m000a37("w:paperSrc", new object[]
			{
				"w:first",
				this.f00191a,
				"w:other",
				this.f00191b
			});
			if (this.f0006da != null || this.f0006dc != null || this.f0006db != null || this.f0006dd != null)
			{
				p0.m000708("w:pgBorders");
				p0.m000a3a("w:z-order", this.f00191c);
				p0.m000a3a("w:display", this.f00191d);
				p0.m000a3a("w:offset-from", this.f00191e);
				p0.m000a3f("w:top", this.f0006da);
				p0.m000a3f("w:left", this.f0006dc);
				p0.m000a3f("w:bottom", this.f0006db);
				p0.m000a3f("w:right", this.f0006dd);
				p0.m000709();
			}
			p0.m000a37("w:lnNumType", new object[]
			{
				"w:count-by",
				this.f00191f,
				"w:start",
				this.f001920,
				"w:distance",
				this.f001921,
				"w:restart",
				this.f001922
			});
			p0.m000a37("w:pgNumType", new object[]
			{
				"w:fmt",
				this.f001923,
				"w:start",
				this.f001924,
				"w:chap-style",
				this.f001925,
				"w:chap-sep",
				this.f001926
			});
			p0.m000a38("w:cols", new object[]
			{
				"w:num",
				this.f001929,
				"w:sep",
				this.f00192a,
				"w:space",
				this.f001928,
				"w:equalWidth",
				this.f001927
			});
			if (this.f00014f != null)
			{
				for (int i = 0; i < this.f00014f.p000006; i++)
				{
					p0.m000a37("w:col", new object[]
					{
						"w:w",
						this.f00014f.get_p000013(i).p00034c,
						"w:space",
						(this.f00014f.get_p000013(i).p00034d > 0) ? this.f00014f.get_p000013(i).p00034d : null
					});
				}
			}
			p0.m000709();
			p0.m000a33("w:formProt", this.f001931);
			p0.m000a33("w:vAlign", this.f00011a);
			p0.m000a33("w:noEndnote", this.f001932);
			p0.m000a33("w:titlePg", this.f001930);
			p0.m000a33("w:textFlow", this.f001910);
			p0.m000a33("w:bidi", this.f000b5e);
			p0.m000a33("w:rtlGutter", this.f00192f);
			p0.m000a37("w:docGrid", new object[]
			{
				"w:type",
				this.f00192b,
				"w:line-pitch",
				this.f00192c,
				"w:char-space",
				this.f00192d
			});
		}

		// Token: 0x04002384 RID: 9092
		private readonly c000528 f0000c2;

		// Token: 0x04002385 RID: 9093
		private readonly c000212 f001066;

		// Token: 0x04002386 RID: 9094
		private string f001913;

		// Token: 0x04002387 RID: 9095
		private string f001914;

		// Token: 0x04002388 RID: 9096
		private string f001915;

		// Token: 0x04002389 RID: 9097
		private string f001916;

		// Token: 0x0400238A RID: 9098
		private string f0006de;

		// Token: 0x0400238B RID: 9099
		private string f000713;

		// Token: 0x0400238C RID: 9100
		private string f0006df;

		// Token: 0x0400238D RID: 9101
		private string f000712;

		// Token: 0x0400238E RID: 9102
		private string f001917;

		// Token: 0x0400238F RID: 9103
		private string f001918;

		// Token: 0x04002390 RID: 9104
		private string f001919;

		// Token: 0x04002391 RID: 9105
		private string f00191a;

		// Token: 0x04002392 RID: 9106
		private string f00191b;

		// Token: 0x04002393 RID: 9107
		private string f00191c;

		// Token: 0x04002394 RID: 9108
		private string f00191d;

		// Token: 0x04002395 RID: 9109
		private string f00191e;

		// Token: 0x04002396 RID: 9110
		private Border f0006da;

		// Token: 0x04002397 RID: 9111
		private Border f0006dc;

		// Token: 0x04002398 RID: 9112
		private Border f0006db;

		// Token: 0x04002399 RID: 9113
		private Border f0006dd;

		// Token: 0x0400239A RID: 9114
		private string f00191f;

		// Token: 0x0400239B RID: 9115
		private string f001920;

		// Token: 0x0400239C RID: 9116
		private string f001921;

		// Token: 0x0400239D RID: 9117
		private string f001922;

		// Token: 0x0400239E RID: 9118
		private string f001923;

		// Token: 0x0400239F RID: 9119
		private string f001924;

		// Token: 0x040023A0 RID: 9120
		private string f001925;

		// Token: 0x040023A1 RID: 9121
		private string f001926;

		// Token: 0x040023A2 RID: 9122
		private object f001927;

		// Token: 0x040023A3 RID: 9123
		private string f001928;

		// Token: 0x040023A4 RID: 9124
		private string f001929;

		// Token: 0x040023A5 RID: 9125
		private object f00192a;

		// Token: 0x040023A6 RID: 9126
		private c0001df f00014f;

		// Token: 0x040023A7 RID: 9127
		private string f00192b;

		// Token: 0x040023A8 RID: 9128
		private string f00192c;

		// Token: 0x040023A9 RID: 9129
		private string f00192d;

		// Token: 0x040023AA RID: 9130
		private string f00192e;

		// Token: 0x040023AB RID: 9131
		private string f00011a;

		// Token: 0x040023AC RID: 9132
		private object f000b5e;

		// Token: 0x040023AD RID: 9133
		private object f00192f;

		// Token: 0x040023AE RID: 9134
		private object f001930;

		// Token: 0x040023AF RID: 9135
		private object f001931;

		// Token: 0x040023B0 RID: 9136
		private object f001932;

		// Token: 0x040023B1 RID: 9137
		private object f001910;

		// Token: 0x040023B2 RID: 9138
		internal c00026c f000127;
	}
}
