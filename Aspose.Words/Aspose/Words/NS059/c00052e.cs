using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS037;
using Aspose.Words.NS045;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B7 RID: 1207
	internal struct c00052e
	{
		// Token: 0x06002BAE RID: 11182 RVA: 0x000F852C File Offset: 0x000F672C
		internal c00052e(c00028a paraPr, c00052a context)
		{
			this.f000128 = 0;
			this.f0000eb = null;
			this.f0018d6 = null;
			this.f0018d7 = null;
			this.f0018d8 = null;
			this.f0018d9 = null;
			this.f0018da = null;
			this.f0018db = null;
			this.f0018dc = null;
			this.f0018dd = null;
			this.f0018de = null;
			this.f0018df = null;
			this.f0018e0 = null;
			this.f0018e1 = null;
			this.f0018e2 = null;
			this.f0018e3 = null;
			this.f0018e4 = null;
			this.f0018e5 = null;
			this.f0018e6 = null;
			this.f0018e7 = null;
			this.f0018e8 = null;
			this.f0015d2 = null;
			this.f000551 = null;
			this.f0018e9 = null;
			this.f0018ea = null;
			this.f0018eb = null;
			this.f0018ec = null;
			this.f0018ed = null;
			this.f0018ee = null;
			this.f0018ef = null;
			this.f000117 = null;
			this.f0018f0 = null;
			this.f0018f1 = null;
			this.f0018f2 = null;
			this.f0018f3 = null;
			this.f0018f4 = null;
			this.f0018f5 = null;
			this.f0018f6 = null;
			this.f0018f7 = null;
			this.f000b5e = null;
			this.f0018f8 = null;
			this.f000102 = null;
			this.f0018f9 = null;
			this.f0018fa = null;
			this.f0018fb = null;
			this.f0018fc = null;
			this.f0018fd = null;
			this.f0018fe = null;
			this.f0018ff = null;
			this.f001900 = null;
			this.f001901 = null;
			this.f001902 = null;
			this.f001903 = null;
			this.f001904 = null;
			this.f001905 = null;
			this.f001906 = null;
			this.f001907 = null;
			this.f001908 = null;
			this.f0010d6 = null;
			this.f000127 = null;
			this.m000dd0(paraPr, context);
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000F86E8 File Offset: 0x000F68E8
		internal void m000dd0(c00009f p0, c00052a p1)
		{
			int i = 0;
			while (i < p0.p000006)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				this.f000128++;
				int num2 = num;
				if (num2 <= 1260)
				{
					if (num2 <= 1125)
					{
						if (num2 <= 1060)
						{
							if (num2 <= 1030)
							{
								if (num2 != 1000)
								{
									switch (num2)
									{
									case 1020:
										this.f001905 = c0000f8.m000324((ParagraphAlignment)obj);
										break;
									case 1021:
										goto IL_7E6;
									case 1022:
										this.f001903 = obj;
										break;
									default:
										if (num2 != 1030)
										{
											goto IL_7E6;
										}
										this.f001904 = obj;
										break;
									}
								}
								else
								{
									if ((int)obj != 0)
									{
										this.f0000eb = p1.m000a47((int)obj);
									}
									else
									{
										this.f0000eb = null;
										this.f000128--;
									}
									if (this.f0000eb != null)
									{
										Style style = p1.p00001f.Styles.m000c6b((int)obj, false);
										if (style.Type == StyleType.List)
										{
											this.f0000eb = null;
											this.f000128--;
										}
									}
								}
							}
							else if (num2 != 1040)
							{
								if (num2 != 1050)
								{
									if (num2 != 1060)
									{
										goto IL_7E6;
									}
									this.f0018d8 = obj;
								}
								else
								{
									this.f0018d6 = obj;
								}
							}
							else
							{
								this.f0018d7 = obj;
							}
						}
						else if (num2 <= 1090)
						{
							if (num2 != 1070)
							{
								if (num2 != 1080)
								{
									if (num2 != 1090)
									{
										goto IL_7E6;
									}
									this.f0018f4 = obj;
								}
								else
								{
									this.f0018f3 = obj;
								}
							}
							else
							{
								this.f0018f2 = obj;
							}
						}
						else if (num2 <= 1110)
						{
							if (num2 != 1100)
							{
								if (num2 != 1110)
								{
									goto IL_7E6;
								}
								this.f000551 = obj;
							}
							else
							{
								this.f0018f5 = obj;
							}
						}
						else if (num2 != 1120)
						{
							if (num2 != 1125)
							{
								goto IL_7E6;
							}
							this.f0010d6 = (c00023b)obj;
							if (!this.f0010d6.p0005be)
							{
								this.f0010d6 = null;
								this.f000128--;
							}
						}
						else
						{
							this.f0015d2 = obj;
						}
					}
					else if (num2 <= 1190)
					{
						if (num2 <= 1150)
						{
							if (num2 != 1130)
							{
								if (num2 != 1140)
								{
									if (num2 != 1150)
									{
										goto IL_7E6;
									}
									this.f001900 = obj;
								}
								else
								{
									this.f0018f0 = (TabStopCollection)obj;
								}
							}
							else
							{
								this.f0018e9 = obj;
							}
						}
						else if (num2 <= 1170)
						{
							if (num2 != 1160)
							{
								if (num2 != 1170)
								{
									goto IL_7E6;
								}
								if ((int)obj < 0)
								{
									this.f001901 = -(int)obj;
								}
								else
								{
									this.f001902 = obj;
								}
							}
							else
							{
								this.f0018ff = obj;
							}
						}
						else if (num2 != 1180)
						{
							if (num2 != 1190)
							{
								goto IL_7E6;
							}
							this.f0018fe = c0000f8.m000322((LineSpacingRule)obj, false);
						}
						else
						{
							this.f0018fd = obj;
						}
					}
					else if (num2 <= 1220)
					{
						if (num2 != 1200)
						{
							if (num2 != 1210)
							{
								if (num2 != 1220)
								{
									goto IL_7E6;
								}
								this.f0018fb = obj;
							}
							else
							{
								this.f0018fa = obj;
							}
						}
						else
						{
							this.f0018f9 = obj;
						}
					}
					else if (num2 <= 1240)
					{
						if (num2 != 1230)
						{
							if (num2 != 1240)
							{
								goto IL_7E6;
							}
							this.f0018f6 = obj;
						}
						else
						{
							this.f0018fc = obj;
						}
					}
					else if (num2 != 1250)
					{
						if (num2 != 1260)
						{
							goto IL_7E6;
						}
						this.f000102 = obj;
					}
					else
					{
						this.f0018f7 = obj;
					}
				}
				else if (num2 <= 1400)
				{
					if (num2 <= 1330)
					{
						if (num2 <= 1292)
						{
							if (num2 != 1270)
							{
								if (num2 != 1280)
								{
									switch (num2)
									{
									case 1290:
										this.f0018e3 = c0000f8.m000318((HorizontalAlignment)obj);
										break;
									case 1291:
										goto IL_7E6;
									case 1292:
										this.f0018e2 = obj;
										break;
									default:
										goto IL_7E6;
									}
								}
								else
								{
									this.f001908 = (int)obj;
								}
							}
							else
							{
								this.f0018f8 = obj;
							}
						}
						else if (num2 <= 1310)
						{
							switch (num2)
							{
							case 1300:
								this.f0018e5 = c0000f8.m000316((VerticalAlignment)obj);
								break;
							case 1301:
								goto IL_7E6;
							case 1302:
								this.f0018e4 = obj;
								break;
							default:
								if (num2 != 1310)
								{
									goto IL_7E6;
								}
								this.f0018db = obj;
								break;
							}
						}
						else if (num2 != 1320)
						{
							if (num2 != 1330)
							{
								goto IL_7E6;
							}
							this.f0018e1 = c0000f8.m00031c((RelativeVerticalPosition)obj);
						}
						else
						{
							this.f0018e0 = c0000f8.m00031a((RelativeHorizontalPosition)obj);
						}
					}
					else if (num2 <= 1360)
					{
						if (num2 != 1340)
						{
							if (num2 != 1350)
							{
								if (num2 != 1360)
								{
									goto IL_7E6;
								}
								this.f0018eb = (Border)obj;
							}
							else
							{
								this.f0018ea = (Border)obj;
							}
						}
						else
						{
							this.f0018df = c0000f8.m00031e((WrapType)obj, false);
						}
					}
					else if (num2 <= 1380)
					{
						if (num2 != 1370)
						{
							if (num2 != 1380)
							{
								goto IL_7E6;
							}
							this.f0018ed = (Border)obj;
						}
						else
						{
							this.f0018ec = (Border)obj;
						}
					}
					else if (num2 != 1390)
					{
						if (num2 != 1400)
						{
							goto IL_7E6;
						}
						this.f0018ef = (Border)obj;
					}
					else
					{
						this.f0018ee = (Border)obj;
					}
				}
				else if (num2 <= 1470)
				{
					if (num2 <= 1430)
					{
						if (num2 != 1410)
						{
							if (num2 != 1420)
							{
								if (num2 != 1430)
								{
									goto IL_7E6;
								}
								this.f0018e6 = c0000f8.m000320((HeightRule)obj, false);
							}
							else
							{
								this.f0018dc = obj;
							}
						}
						else
						{
							this.f0018f1 = obj;
						}
					}
					else if (num2 <= 1450)
					{
						if (num2 != 1440)
						{
							if (num2 != 1450)
							{
								goto IL_7E6;
							}
							this.f0018da = obj;
						}
						else
						{
							this.f0018d9 = c0000f8.m000314((enum00028b)obj);
						}
					}
					else if (num2 != 1460)
					{
						if (num2 != 1470)
						{
							goto IL_7E6;
						}
						this.f0018e8 = obj;
					}
					else
					{
						this.f000117 = (Shading)obj;
					}
				}
				else if (num2 <= 1500)
				{
					if (num2 != 1480)
					{
						if (num2 != 1490)
						{
							if (num2 != 1500)
							{
								goto IL_7E6;
							}
							this.f0018de = obj;
						}
						else
						{
							this.f0018dd = obj;
						}
					}
					else
					{
						this.f001906 = c0001b3.m0005ed((TextOrientation)obj, false);
					}
				}
				else if (num2 <= 1520)
				{
					if (num2 != 1510)
					{
						if (num2 != 1520)
						{
							goto IL_7E6;
						}
						this.f0018e7 = obj;
					}
					else
					{
						this.f001907 = c0000f8.m000312((enum00028c)obj);
					}
				}
				else if (num2 != 1560)
				{
					if (num2 != 10010)
					{
						goto IL_7E6;
					}
					this.f000127 = (c00026c)obj;
				}
				else
				{
					this.f000b5e = obj;
				}
				IL_7F4:
				i++;
				continue;
				IL_7E6:
				this.f000128--;
				goto IL_7F4;
			}
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000F8EFC File Offset: 0x000F70FC
		internal void m0000e0(c000529 p0, c00052a p1)
		{
			p0.m000a33("w:pStyle", this.f0000eb);
			p0.m000a33("w:keepNext", this.f0018d6);
			p0.m000a33("w:keepLines", this.f0018d7);
			p0.m000a33("w:pageBreakBefore", this.f0018d8);
			if (c0001c3.m00064e(this.f0018e3))
			{
				this.f0018e2 = null;
			}
			if (c0001c3.m00064e(this.f0018e5))
			{
				this.f0018e4 = null;
			}
			p0.m000a37("w:framePr", new object[]
			{
				"w:drop-cap",
				this.f0018d9,
				"w:lines",
				this.f0018da,
				"w:w",
				this.f0018db,
				"w:h",
				this.f0018dc,
				"w:h-rule",
				this.f0018e6,
				"w:hspace",
				this.f0018de,
				"w:vspace",
				this.f0018dd,
				"w:wrap",
				this.f0018df,
				"w:vanchor",
				this.f0018e1,
				"w:hanchor",
				this.f0018e0,
				"w:x",
				this.f0018e2,
				"w:x-align",
				this.f0018e3,
				"w:y",
				this.f0018e4,
				"w:y-align",
				this.f0018e5,
				"w:anchor-lock",
				this.f0018e7
			});
			p0.m000a33("w:widowControl", this.f0018e8);
			bool flag = this.f000551 != null;
			bool flag2 = this.f0015d2 != null;
			bool flag3 = this.f0010d6 != null && this.f0010d6.p0005c0;
			bool flag4 = this.f0010d6 != null && this.f0010d6.p0005bf;
			if (flag || flag2 || flag3 || flag4)
			{
				p0.m000708("w:listPr");
				if (flag)
				{
					p0.m000a33("w:ilvl", this.f000551);
				}
				if (flag2)
				{
					p0.m000a33("w:ilfo", this.f0015d2);
				}
				if (flag3)
				{
					p0.m000708("aml:annotation");
					p0.m000a3a("aml:id", p0.m000dc7());
					p0.m000a3a("aml:author", this.f0010d6.p0000a8);
					p0.m000a3a("aml:createdate", c000239.m000769(this.f0010d6.p0003a1));
					p0.m000a3a("w:type", "Word.Insertion");
					p0.m000709();
				}
				else if (flag4)
				{
					p0.m000708("aml:annotation");
					p0.m000a3a("aml:id", p0.m000dc7());
					p0.m000a3a("aml:author", this.f0010d6.p0000a8);
					p0.m000a3a("aml:createdate", c000239.m000769(this.f0010d6.p0003a1));
					p0.m000a3a("w:type", "Word.Numbering");
					p0.m000a3a("w:original", c0001b6.m0005ef(this.f0010d6));
					p0.m000709();
				}
				p0.m000709();
			}
			p0.m000a33("w:supressLineNumbers", this.f0018e9);
			p0.m000a3e("w:pBdr", new object[]
			{
				"w:top",
				this.f0018ea,
				"w:left",
				this.f0018eb,
				"w:bottom",
				this.f0018ec,
				"w:right",
				this.f0018ed,
				"w:between",
				this.f0018ee,
				"w:bar",
				this.f0018ef
			});
			p0.m000a40(this.f000117);
			this.m0008ad(this.f0018f0, p0);
			p0.m000a33("w:suppressAutoHyphens", this.f0018f1);
			p0.m000a33("w:kinsoku", this.f0018f2);
			p0.m000a33("w:wordWrap", this.f0018f3);
			p0.m000a33("w:overflowPunct", this.f0018f4);
			p0.m000a33("w:topLinePunct", this.f0018f5);
			p0.m000a33("w:autoSpaceDE", this.f0018f6);
			p0.m000a33("w:autoSpaceDN", this.f0018f7);
			p0.m000a33("w:bidi", this.f000b5e);
			p0.m000a33("w:adjustRightInd", this.f0018f8);
			p0.m000a33("w:snapToGrid", this.f000102);
			p0.m000a37("w:spacing", new object[]
			{
				"w:before",
				this.f0018f9,
				"w:before-autospacing",
				this.f0018fa,
				"w:after",
				this.f0018fb,
				"w:after-autospacing",
				this.f0018fc,
				"w:line",
				this.f0018fd,
				"w:line-rule",
				this.f0018fe
			});
			p0.m000a37("w:ind", new object[]
			{
				"w:left",
				this.f0018ff,
				"w:right",
				this.f001900,
				"w:hanging",
				this.f001901,
				"w:first-line",
				this.f001902
			});
			p0.m000a33("w:contextualSpacing", this.f001903);
			p0.m000a33("w:suppressOverlap", this.f001904);
			p0.m000a33("w:jc", this.f001905);
			p0.m000a33("w:textDirection", this.f001906);
			p0.m000a33("w:textAlignment", this.f001907);
			p0.m000a33("w:outlineLvl", this.f001908);
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000F94DC File Offset: 0x000F76DC
		private void m0008ad(TabStopCollection p0, c000367 p1)
		{
			if (p0 == null || p0.Count == 0)
			{
				return;
			}
			p1.m000708("w:tabs");
			for (int i = 0; i < p0.Count; i++)
			{
				TabStop tabStop = p0[i];
				string text = c0000f8.m000326(tabStop.Leader, false);
				p1.m000a37("w:tab", new object[]
				{
					"w:val",
					c0000f8.m000328(tabStop.Alignment, false),
					"w:leader",
					(text != "none") ? text : null,
					"w:pos",
					tabStop.PositionTwips
				});
			}
			p1.m000709();
		}

		// Token: 0x04002333 RID: 9011
		private string f0000eb;

		// Token: 0x04002334 RID: 9012
		private object f0018d6;

		// Token: 0x04002335 RID: 9013
		private object f0018d7;

		// Token: 0x04002336 RID: 9014
		private object f0018d8;

		// Token: 0x04002337 RID: 9015
		private string f0018d9;

		// Token: 0x04002338 RID: 9016
		private object f0018da;

		// Token: 0x04002339 RID: 9017
		private object f0018db;

		// Token: 0x0400233A RID: 9018
		private object f0018dc;

		// Token: 0x0400233B RID: 9019
		private object f0018dd;

		// Token: 0x0400233C RID: 9020
		private object f0018de;

		// Token: 0x0400233D RID: 9021
		private string f0018df;

		// Token: 0x0400233E RID: 9022
		private string f0018e0;

		// Token: 0x0400233F RID: 9023
		private string f0018e1;

		// Token: 0x04002340 RID: 9024
		private object f0018e2;

		// Token: 0x04002341 RID: 9025
		private string f0018e3;

		// Token: 0x04002342 RID: 9026
		private object f0018e4;

		// Token: 0x04002343 RID: 9027
		private string f0018e5;

		// Token: 0x04002344 RID: 9028
		private string f0018e6;

		// Token: 0x04002345 RID: 9029
		private object f0018e7;

		// Token: 0x04002346 RID: 9030
		private object f0018e8;

		// Token: 0x04002347 RID: 9031
		private object f0015d2;

		// Token: 0x04002348 RID: 9032
		private object f000551;

		// Token: 0x04002349 RID: 9033
		private object f0018e9;

		// Token: 0x0400234A RID: 9034
		private Border f0018ea;

		// Token: 0x0400234B RID: 9035
		private Border f0018eb;

		// Token: 0x0400234C RID: 9036
		private Border f0018ec;

		// Token: 0x0400234D RID: 9037
		private Border f0018ed;

		// Token: 0x0400234E RID: 9038
		private Border f0018ee;

		// Token: 0x0400234F RID: 9039
		private Border f0018ef;

		// Token: 0x04002350 RID: 9040
		private Shading f000117;

		// Token: 0x04002351 RID: 9041
		private TabStopCollection f0018f0;

		// Token: 0x04002352 RID: 9042
		private object f0018f1;

		// Token: 0x04002353 RID: 9043
		private object f0018f2;

		// Token: 0x04002354 RID: 9044
		private object f0018f3;

		// Token: 0x04002355 RID: 9045
		private object f0018f4;

		// Token: 0x04002356 RID: 9046
		private object f0018f5;

		// Token: 0x04002357 RID: 9047
		private object f0018f6;

		// Token: 0x04002358 RID: 9048
		private object f0018f7;

		// Token: 0x04002359 RID: 9049
		private object f000b5e;

		// Token: 0x0400235A RID: 9050
		private object f0018f8;

		// Token: 0x0400235B RID: 9051
		private object f000102;

		// Token: 0x0400235C RID: 9052
		private object f0018f9;

		// Token: 0x0400235D RID: 9053
		private object f0018fa;

		// Token: 0x0400235E RID: 9054
		private object f0018fb;

		// Token: 0x0400235F RID: 9055
		private object f0018fc;

		// Token: 0x04002360 RID: 9056
		private object f0018fd;

		// Token: 0x04002361 RID: 9057
		private string f0018fe;

		// Token: 0x04002362 RID: 9058
		private object f0018ff;

		// Token: 0x04002363 RID: 9059
		private object f001900;

		// Token: 0x04002364 RID: 9060
		private object f001901;

		// Token: 0x04002365 RID: 9061
		private object f001902;

		// Token: 0x04002366 RID: 9062
		private object f001903;

		// Token: 0x04002367 RID: 9063
		private object f001904;

		// Token: 0x04002368 RID: 9064
		private string f001905;

		// Token: 0x04002369 RID: 9065
		private string f001906;

		// Token: 0x0400236A RID: 9066
		private string f001907;

		// Token: 0x0400236B RID: 9067
		private object f001908;

		// Token: 0x0400236C RID: 9068
		internal c00023b f0010d6;

		// Token: 0x0400236D RID: 9069
		internal c00026c f000127;

		// Token: 0x0400236E RID: 9070
		internal int f000128;
	}
}
