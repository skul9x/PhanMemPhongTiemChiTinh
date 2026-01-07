using System;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000476 RID: 1142
	internal class c0004ed
	{
		// Token: 0x0600290B RID: 10507 RVA: 0x000E4718 File Offset: 0x000E2918
		internal c0004ed(c0004f0 context)
		{
			this.f000129 = context;
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x000E4728 File Offset: 0x000E2928
		internal void m000006(c00028a p0, bool p1, bool p2)
		{
			this.f001782 = p2;
			this.f001457 = false;
			this.f001783 = 0;
			this.f001784 = 0;
			this.f000a0b = 0;
			ParagraphAlignment p3 = ParagraphAlignment.Left;
			this.f001785 = LineSpacingRule.Multiple;
			this.f001786 = enum00028c.f00009e;
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				if (!this.f001782 || c0004ed.m000d08(num))
				{
					object obj = p0.m00006b(i);
					int num2 = num;
					if (num2 <= 1280)
					{
						if (num2 <= 1140)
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
											p3 = (ParagraphAlignment)obj;
											goto IL_9E2;
										case 1021:
											break;
										case 1022:
											if ((bool)obj)
											{
												this.p000277.m000cc3("\\contextualspace");
												goto IL_9E2;
											}
											goto IL_9E2;
										default:
											if (num2 == 1030)
											{
												this.p000277.m000cc4("\\sbys", (bool)obj);
												goto IL_9E2;
											}
											break;
										}
									}
									else
									{
										if (p1)
										{
											this.p000277.m000cc3("\\s", (int)obj);
											goto IL_9E2;
										}
										goto IL_9E2;
									}
								}
								else
								{
									if (num2 == 1040)
									{
										this.p000277.m000cc4("\\keep", (bool)obj);
										goto IL_9E2;
									}
									if (num2 == 1050)
									{
										this.p000277.m000cc4("\\keepn", (bool)obj);
										goto IL_9E2;
									}
									if (num2 == 1060)
									{
										this.p000277.m000cc4("\\pagebb", (bool)obj);
										goto IL_9E2;
									}
								}
							}
							else if (num2 <= 1110)
							{
								if (num2 == 1080)
								{
									this.p000277.m000cc4("\\nowwrap", !(bool)obj);
									goto IL_9E2;
								}
								if (num2 == 1090)
								{
									this.p000277.m000cc4("\\nooverflow", !(bool)obj);
									goto IL_9E2;
								}
								if (num2 == 1110)
								{
									this.p000277.m000cc3("\\ilvl", (int)obj);
									goto IL_9E2;
								}
							}
							else if (num2 <= 1125)
							{
								if (num2 == 1120)
								{
									int p4 = (int)obj;
									this.p000277.m000cc3("\\ls", p4, 0);
									goto IL_9E2;
								}
								if (num2 == 1125)
								{
									this.m000d07((c00023b)obj);
									goto IL_9E2;
								}
							}
							else
							{
								if (num2 == 1130)
								{
									this.p000277.m000cc4("\\noline", (bool)obj);
									goto IL_9E2;
								}
								if (num2 == 1140)
								{
									this.m000d04((TabStopCollection)obj);
									goto IL_9E2;
								}
							}
						}
						else if (num2 <= 1210)
						{
							if (num2 <= 1170)
							{
								if (num2 == 1150)
								{
									this.f001784 = (int)obj;
									goto IL_9E2;
								}
								if (num2 == 1160)
								{
									this.f001783 = (int)obj;
									goto IL_9E2;
								}
								if (num2 == 1170)
								{
									this.p000277.m000cc3("\\fi", (int)obj);
									goto IL_9E2;
								}
							}
							else if (num2 <= 1190)
							{
								if (num2 == 1180)
								{
									this.f000a0b = (int)obj;
									goto IL_9E2;
								}
								if (num2 == 1190)
								{
									this.f001785 = (LineSpacingRule)obj;
									goto IL_9E2;
								}
							}
							else
							{
								if (num2 == 1200)
								{
									this.p000277.m000cc3("\\sb", (int)obj);
									goto IL_9E2;
								}
								if (num2 == 1210)
								{
									this.p000277.m000cc6("\\sbauto", (bool)obj);
									goto IL_9E2;
								}
							}
						}
						else if (num2 <= 1240)
						{
							if (num2 == 1220)
							{
								this.p000277.m000cc3("\\sa", (int)obj);
								goto IL_9E2;
							}
							if (num2 == 1230)
							{
								this.p000277.m000cc6("\\saauto", (bool)obj);
								goto IL_9E2;
							}
							if (num2 == 1240)
							{
								this.p000277.m000cc5("\\aspalpha", (bool)obj);
								goto IL_9E2;
							}
						}
						else if (num2 <= 1260)
						{
							if (num2 == 1250)
							{
								this.p000277.m000cc5("\\aspnum", (bool)obj);
								goto IL_9E2;
							}
							if (num2 == 1260)
							{
								this.p000277.m000cc4("\\nosnaplinegrid", !(bool)obj);
								goto IL_9E2;
							}
						}
						else
						{
							if (num2 == 1270)
							{
								this.p000277.m000cc4("\\adjustright", (bool)obj);
								goto IL_9E2;
							}
							if (num2 == 1280)
							{
								this.p000277.m000cc3("\\outlinelevel", Convert.ToInt32(obj));
								goto IL_9E2;
							}
						}
					}
					else if (num2 <= 1410)
					{
						if (num2 <= 1340)
						{
							if (num2 <= 1310)
							{
								switch (num2)
								{
								case 1290:
								case 1292:
									goto IL_9E2;
								case 1291:
									break;
								default:
									switch (num2)
									{
									case 1300:
									case 1302:
										goto IL_9E2;
									case 1301:
										break;
									default:
										if (num2 == 1310)
										{
											goto IL_9E2;
										}
										break;
									}
									break;
								}
							}
							else if (num2 != 1320)
							{
								if (num2 != 1330)
								{
									if (num2 == 1340)
									{
										if (p0.p0005e7)
										{
											this.p000277.m000cc4("\\nowrap", (WrapType)obj != WrapType.Square);
											goto IL_9E2;
										}
										goto IL_9E2;
									}
								}
								else
								{
									if (p0.p0005e7)
									{
										this.p000277.m000cc3(c0003c5.m000ae0((RelativeVerticalPosition)obj));
										goto IL_9E2;
									}
									goto IL_9E2;
								}
							}
							else
							{
								if (p0.p0005e7)
								{
									this.p000277.m000cc3(c0003c5.m000ade((RelativeHorizontalPosition)obj));
									goto IL_9E2;
								}
								goto IL_9E2;
							}
						}
						else if (num2 <= 1370)
						{
							if (num2 == 1350)
							{
								this.p000277.m000cc3("\\brdrt");
								c0004e9.m000006(this.f000129, (Border)obj);
								goto IL_9E2;
							}
							if (num2 == 1360)
							{
								this.p000277.m000cc3("\\brdrl");
								c0004e9.m000006(this.f000129, (Border)obj);
								goto IL_9E2;
							}
							if (num2 == 1370)
							{
								this.p000277.m000cc3("\\brdrb");
								c0004e9.m000006(this.f000129, (Border)obj);
								goto IL_9E2;
							}
						}
						else if (num2 <= 1390)
						{
							if (num2 == 1380)
							{
								this.p000277.m000cc3("\\brdrr");
								c0004e9.m000006(this.f000129, (Border)obj);
								goto IL_9E2;
							}
							if (num2 == 1390)
							{
								this.p000277.m000cc3("\\brdrbtw");
								c0004e9.m000006(this.f000129, (Border)obj);
								goto IL_9E2;
							}
						}
						else
						{
							if (num2 == 1400)
							{
								this.p000277.m000cc3("\\brdrbar");
								c0004e9.m000006(this.f000129, (Border)obj);
								goto IL_9E2;
							}
							if (num2 == 1410)
							{
								this.p000277.m000cc5("\\hyphpar", !(bool)obj);
								goto IL_9E2;
							}
						}
					}
					else if (num2 <= 1480)
					{
						if (num2 <= 1440)
						{
							if (num2 == 1420 || num2 == 1430)
							{
								goto IL_9E2;
							}
							if (num2 == 1440)
							{
								this.p000277.m000cc3("\\dropcapt", Convert.ToInt32(obj), 0);
								goto IL_9E2;
							}
						}
						else if (num2 <= 1460)
						{
							if (num2 == 1450)
							{
								this.p000277.m000cc3("\\dropcapli", (int)obj);
								goto IL_9E2;
							}
							if (num2 == 1460)
							{
								Shading shading = (Shading)obj;
								c0004ea.m000006(this.f000129, shading, "\\shading", "\\cbpat", "\\cfpat", c0003c5.m000ae4(shading.Texture));
								goto IL_9E2;
							}
						}
						else
						{
							if (num2 == 1470)
							{
								this.p000277.m000cc4("\\nowidctlpar", !(bool)obj);
								goto IL_9E2;
							}
							if (num2 == 1480)
							{
								if (p0.p0005e7)
								{
									this.p000277.m000cc3(c0003c5.m000b74((TextOrientation)obj));
									goto IL_9E2;
								}
								goto IL_9E2;
							}
						}
					}
					else if (num2 <= 1510)
					{
						if (num2 != 1490)
						{
							if (num2 != 1500)
							{
								if (num2 == 1510)
								{
									this.f001786 = (enum00028c)obj;
									goto IL_9E2;
								}
							}
							else
							{
								if (p0.p0005e7)
								{
									this.p000277.m000cc3("\\dfrmtxtx", (int)obj);
									goto IL_9E2;
								}
								goto IL_9E2;
							}
						}
						else
						{
							if (p0.p0005e7)
							{
								this.p000277.m000cc3("\\dfrmtxty", (int)obj);
								goto IL_9E2;
							}
							goto IL_9E2;
						}
					}
					else if (num2 <= 1560)
					{
						if (num2 != 1520)
						{
							if (num2 == 1560)
							{
								this.f001457 = (bool)obj;
								goto IL_9E2;
							}
						}
						else
						{
							if (p0.p0005e7)
							{
								this.p000277.m000cc6("\\abslock", (bool)obj);
								goto IL_9E2;
							}
							goto IL_9E2;
						}
					}
					else
					{
						if (num2 == 1580)
						{
							int num3 = (int)obj;
							this.f000129.p00038e.m000063(num3);
							this.p000277.m000cc3("\\pararsid", num3);
							goto IL_9E2;
						}
						if (num2 == 10010)
						{
							goto IL_9E2;
						}
					}
					bool flag = c0004ed.f00000d;
				}
				IL_9E2:;
			}
			if (!p2 && !this.f000129.p00001f.SaveOptions.RtfExportCompactSize)
			{
				this.p000277.m000cc3(this.f001457 ? "\\rtlpar" : "\\ltrpar");
			}
			this.m000d02();
			if (!p2)
			{
				if (p0.p000590)
				{
					p3 = c00028a.m0012ff(p3);
				}
				this.p000277.m000cc3(c0003c5.m000b6e(p3));
				this.p000277.m000cc3(c0003c5.m000b72(this.f001786));
				this.m000d03();
				this.m000d05(p0);
				this.m000d06(p0);
			}
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x000E51B4 File Offset: 0x000E33B4
		private void m000d02()
		{
			this.p000277.m000cc3("\\li", this.f001457 ? this.f001784 : this.f001783);
			this.p000277.m000cc3("\\lin", this.f001783);
			if (!this.f001782)
			{
				this.p000277.m000cc3("\\ri", this.f001457 ? this.f001783 : this.f001784);
				this.p000277.m000cc3("\\rin", this.f001784);
			}
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x000E5244 File Offset: 0x000E3444
		private void m000d03()
		{
			if (this.f000a0b == 0)
			{
				return;
			}
			switch (this.f001785)
			{
			case LineSpacingRule.Exactly:
				this.p000277.m000cc3("\\sl", -this.f000a0b);
				this.p000277.m000cc3("\\slmult0");
				return;
			case LineSpacingRule.Multiple:
				this.p000277.m000cc3("\\sl", this.f000a0b);
				this.p000277.m000cc3("\\slmult1");
				return;
			}
			this.p000277.m000cc3("\\sl", this.f000a0b);
			this.p000277.m000cc3("\\slmult0");
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x000E52EC File Offset: 0x000E34EC
		private void m000d04(TabStopCollection p0)
		{
			for (int i = 0; i < p0.Count; i++)
			{
				TabStop tabStop = p0[i];
				switch (tabStop.Alignment)
				{
				case TabAlignment.Center:
					this.p000277.m000cc3("\\tqc");
					break;
				case TabAlignment.Right:
					this.p000277.m000cc3("\\tqr");
					break;
				case TabAlignment.Decimal:
					this.p000277.m000cc3("\\tqdec");
					break;
				}
				this.p000277.m000cc4("\\jclisttab", this.f001782);
				this.p000277.m000cc3(c0003c5.m000b70(tabStop.Leader));
				this.p000277.m000cc3((tabStop.Alignment == TabAlignment.Bar) ? "\\tb" : "\\tx", tabStop.PositionTwips);
			}
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000E53BC File Offset: 0x000E35BC
		private void m000d05(c00028a p0)
		{
			if (!p0.p0005e7)
			{
				return;
			}
			if (p0.p0005e1)
			{
				if (p0.p000322 == HorizontalAlignment.None)
				{
					if (p0.p0005dc)
					{
						this.p000277.m000cc3((p0.p00031f < 0) ? "\\posnegx" : "\\posx", p0.p00031f);
					}
				}
				else
				{
					this.p000277.m000cc3(c0003c5.m000b24(p0.p000322));
				}
			}
			if (p0.p0005e2)
			{
				if (p0.p0002ef == VerticalAlignment.None)
				{
					if (p0.p0005dd)
					{
						this.p000277.m000cc3((p0.p000320 < 0) ? "\\posnegy" : "\\posy", p0.p000320);
						return;
					}
				}
				else
				{
					this.p000277.m000cc3(c0003c5.m000b26(p0.p0002ef));
				}
			}
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x000E5480 File Offset: 0x000E3680
		private void m000d06(c00028a p0)
		{
			if (!p0.p0005e7)
			{
				return;
			}
			if (p0.p0005de)
			{
				this.p000277.m000cc3("\\absw", p0.p00031d);
			}
			if (p0.p0005df)
			{
				switch (p0.p0005e0 ? p0.p000321 : HeightRule.Auto)
				{
				case HeightRule.AtLeast:
					this.p000277.m000cc3("\\absh", p0.p00031e);
					return;
				case HeightRule.Exactly:
					this.p000277.m000cc3("\\absh", -p0.p00031e);
					return;
				}
				this.p000277.m000cc3("\\absh", 0);
			}
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000E5524 File Offset: 0x000E3724
		private void m000d07(c00023b p0)
		{
			if (p0 == null)
			{
				return;
			}
			this.p000277.m000cc3("\\pnrauth", this.f000129.p00038d.m000063(p0.p0000a8));
			this.p000277.m000cc3("\\pnrdate", c0003a8.m000019(p0.p0003a1));
			if (p0.p0005c0)
			{
				this.p000277.m000cc3("\\pnrnot1");
				return;
			}
			if (p0.p0005bf)
			{
				this.p000277.m000cc3("\\pnrstart0");
				this.p000277.m000cc3("\\pnrxst", p0.p00035f.Length & 255);
				this.p000277.m000cc3("\\pnrxst", p0.p00035f.Length >> 8 & 255);
				byte[] bytes = Encoding.Unicode.GetBytes(p0.p00035f);
				for (int i = 0; i < bytes.Length; i++)
				{
					this.p000277.m000cc3("\\pnrxst", (int)bytes[i]);
				}
				this.p000277.m000cc3("\\pnrstop", bytes.Length + 2);
				this.p000277.m000cc3("\\pnrstart1");
				for (int j = 0; j < 9; j++)
				{
					this.p000277.m000cc3("\\pnrrgb", (int)p0.p0005c2[j]);
				}
				this.p000277.m000cc3("\\pnrstop", 9);
				this.p000277.m000cc3("\\pnrstart2");
				for (int k = 0; k < 9; k++)
				{
					int num = Convert.ToInt32(p0.p0005c3[k]);
					this.p000277.m000cc3("\\pnrnfc", num & 255);
					this.p000277.m000cc3("\\pnrnfc", num >> 8 & 255);
				}
				this.p000277.m000cc3("\\pnrstop", 18);
				this.p000277.m000cc3("\\pnrstart3");
				for (int l = 0; l < 9; l++)
				{
					int num2 = p0.p0005c4[l];
					this.p000277.m000cc3("\\pnrpnbr", num2 & 255);
					this.p000277.m000cc3("\\pnrpnbr", num2 >> 8 & 255);
					this.p000277.m000cc3("\\pnrpnbr", num2 >> 16 & 255);
					this.p000277.m000cc3("\\pnrpnbr", num2 >> 24 & 255);
				}
				this.p000277.m000cc3("\\pnrstop", 36);
			}
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000E579C File Offset: 0x000E399C
		private static bool m000d08(int p0)
		{
			return p0 == 1140 || p0 == 1160 || p0 == 1170;
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002914 RID: 10516 RVA: 0x000E57C8 File Offset: 0x000E39C8
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x04002136 RID: 8502
		private readonly c0004f0 f000129;

		// Token: 0x04002137 RID: 8503
		private bool f001782;

		// Token: 0x04002138 RID: 8504
		private bool f001457;

		// Token: 0x04002139 RID: 8505
		private int f001783;

		// Token: 0x0400213A RID: 8506
		private int f001784;

		// Token: 0x0400213B RID: 8507
		private int f000a0b;

		// Token: 0x0400213C RID: 8508
		private LineSpacingRule f001785;

		// Token: 0x0400213D RID: 8509
		private enum00028c f001786;

		// Token: 0x0400213E RID: 8510
		internal static bool f00000d;
	}
}
