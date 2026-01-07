using System;
using Aspose.Words.NS012;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D2 RID: 1234
	internal class c000549
	{
		// Token: 0x06002CF4 RID: 11508 RVA: 0x00102BAC File Offset: 0x00100DAC
		internal c000549(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f0019bb = false;
			this.f0019ba = false;
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x00102BCC File Offset: 0x00100DCC
		internal void m000006(i0001dc p0, c000212 p1)
		{
			this.m000006(p0, p1, false);
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x00102BD8 File Offset: 0x00100DD8
		internal void m000006(i0001dc p0, c000212 p1, bool p2)
		{
			c00053c p3 = this.f0000c2.p000277;
			this.f0019bc = new c00054a();
			this.m000e45(p0, p1);
			if (this.f0019bc.f000127 != null)
			{
				this.m000e45(p0, this.f0019bc.f000127.p0005ca);
			}
			bool flag = this.f0000c2.p00001f.p000619.f0009fa && p0 is Style && (p0 as Style).StyleIdentifier == StyleIdentifier.Normal;
			bool flag2 = this.f0019bc.f000128 > 0 || this.p0003d8 || this.p0003d7 || this.f0019bc.f0009fa || flag || p2;
			if (flag2)
			{
				p3.m000708("style:paragraph-properties");
				p3.m000a3a("style:text-autospace", this.f0019bc.f0019cb);
				p3.m000a3a("fo:text-align", this.f0019bc.f0019c0);
				p3.m000a3a("fo:text-align-last", this.f0019bc.f0019c1);
				object obj = (p0 is Paragraph) ? this.f0000c2.p0000e5.p0000ae.m0006ed(2350) : null;
				bool flag3 = obj != null && (int)obj > 0;
				if (this.p0003d8 || (this.p0003d7 && !flag3))
				{
					this.f0019bc.f0010d0 = "page";
				}
				else if (this.p0003d7 && flag3 && this.f0019bc.f0010d0 == null)
				{
					this.f0019bc.f0010d0 = "column";
				}
				p3.m000a3a("fo:break-before", this.f0019bc.f0010d0);
				p3.m000a3a("fo:background-color", this.f0019bc.f00198d);
				p3.m000a3a("fo:text-indent", this.f0019bc.f0019c4);
				if (this.f0019bc.f0019c6 == LineSpacingRule.AtLeast)
				{
					p3.m000a3a("style:line-height-at-least", this.f0019bc.f0019c5);
				}
				else
				{
					p3.m000a3a("fo:line-height", this.f0019bc.f0019c5);
				}
				this.f0019bc.f00199d.m000006(p3);
				p3.m000a3a("fo:keep-with-next", this.f0019bc.f0010cf);
				p3.m000a3a("fo:keep-together", this.f0019bc.f0010ce);
				if (this.f0019bc.f0009fa || flag)
				{
					p3.m000a3a("fo:orphans", "2");
					p3.m000a3a("fo:widows", "2");
				}
				p3.m000a3a("style:writing-mode", this.f0019bc.f0019c7);
				p3.m000a3a("text:number-lines", this.f0019bc.f0019c8);
				p3.m000a3a("text:line-number", this.f0019bc.f0019c9);
				p3.m000a3a("style:snap-to-layout-grid", this.f0019bc.f0019ca);
				p3.m000a3a("style:punctuation-wrap", this.f0019bc.f0019cc);
				p3.m000a3a("fo:hyphenation-ladder-count", this.f0019bc.f0019cd);
				p3.m000a3a("style:vertical-align", this.f0019bc.f0019ce);
				if (p2 && this.f0000c2.p00001f.p000619.f0009c0 != 0 && this.f0000c2.p00001f.p000619.f0009c0 != 1134)
				{
					p3.m000a3a("style:tab-stop-distance", c000158.m000403(this.f0000c2.p00001f.p000619.f0009c0));
				}
			}
			if (this.m000e42(this.m000d04(p0, flag2) || flag2))
			{
				p3.m000709();
			}
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x00102F68 File Offset: 0x00101168
		private bool m000e42(bool p0)
		{
			if (this.f0019bc.f0019c2 != null || this.f0019bc.f0019c3 != null)
			{
				if (!p0)
				{
					this.f0000c2.p000277.m000708("style:paragraph-properties");
				}
				this.f0000c2.p000277.m000a37("style:drop-cap", new object[]
				{
					"style:lines",
					this.f0019bc.f0019c2,
					"style:distance",
					this.f0019bc.f0019c3
				});
				return true;
			}
			return p0;
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x00102FF4 File Offset: 0x001011F4
		private bool m000d04(i0001dc p0, bool p1)
		{
			Paragraph paragraph = (p0 is Paragraph) ? ((Paragraph)p0) : null;
			TabStopCollection f0010d = this.f0019bc.f0010d8;
			if (f0010d == null || f0010d.Count == 0)
			{
				return false;
			}
			c00053c p2 = this.f0000c2.p000277;
			bool flag = true;
			if (paragraph != null && paragraph.p000640 != null)
			{
				TabStopCollection p00021c = paragraph.p000640.p00017d.p00021c;
				if (p00021c != null)
				{
					for (int i = 0; i < p00021c.Count; i++)
					{
						TabStop tabStop = p00021c[i];
						if (!c000549.m000e43(f0010d, tabStop))
						{
							flag = this.m000e44(tabStop, flag, p1);
						}
					}
				}
			}
			for (int j = 0; j < f0010d.Count; j++)
			{
				flag = this.m000e44(f0010d[j], flag, p1);
			}
			if (!flag)
			{
				p2.m000709();
				return true;
			}
			return false;
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x001030C4 File Offset: 0x001012C4
		private static bool m000e43(TabStopCollection p0, TabStop p1)
		{
			for (int i = 0; i < p0.Count; i++)
			{
				if (p1.PositionTwips == p0[i].PositionTwips)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x001030FC File Offset: 0x001012FC
		private bool m000e44(TabStop p0, bool p1, bool p2)
		{
			if (c000159.m00045a(p0.Alignment) != null)
			{
				c00053c p3 = this.f0000c2.p000277;
				if (p1)
				{
					if (!p2)
					{
						p3.m000708("style:paragraph-properties");
					}
					p3.m000708("style:tab-stops");
				}
				p3.m000a37("style:tab-stop", new object[]
				{
					"style:type",
					c000159.m00045a(p0.Alignment),
					"style:leader-style",
					c000159.m00045e(p0.Leader),
					"style:leader-text",
					c000159.m00045d(p0.Leader),
					"style:char",
					(p0.Alignment == TabAlignment.Decimal) ? "," : null,
					"style:position",
					c000158.m000403(p0.PositionTwips - this.f0019bc.f0019bf)
				});
				return false;
			}
			return p1;
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x001031E0 File Offset: 0x001013E0
		private void m000e45(i0001dc p0, c000212 p1)
		{
			this.f0019bc.f00199d.f000a3d = false;
			if (p0 is Paragraph)
			{
				Section p0000e = this.f0000c2.p0000e5;
				Paragraph paragraph = p0 as Paragraph;
				c0001e0 p0000ae = p0000e.p0000ae;
				object obj = p0000ae.m0006ed(2180);
				object obj2 = p0000ae.m0006ed(2110);
				if (paragraph == p0000e.Body.FirstParagraph && (obj != null || obj2 != null))
				{
					this.f0019bc.f0019c8 = "true";
					if ((LineNumberRestartMode)obj2 != LineNumberRestartMode.Continuous)
					{
						this.f0019bc.f0019c9 = ((obj == null) ? "1" : ((int)obj).ToString());
					}
					this.f0019bc.f000128++;
				}
			}
			int i = 0;
			while (i < p1.p000006)
			{
				int num = p1.m00006c(i);
				object obj3 = p1.m00006b(i);
				this.f0019bc.f000128++;
				int num2 = num;
				if (num2 <= 1230)
				{
					if (num2 <= 1150)
					{
						if (num2 <= 1060)
						{
							if (num2 <= 1040)
							{
								if (num2 != 1020)
								{
									if (num2 != 1040)
									{
										goto IL_B0C;
									}
									if ((bool)obj3)
									{
										this.f0019bc.f0010ce = "always";
									}
									else
									{
										this.f0019bc.f000128--;
									}
								}
								else
								{
									ParagraphFormat paragraphFormat;
									if (p0 is Paragraph)
									{
										paragraphFormat = (p0 as Paragraph).ParagraphFormat;
									}
									else
									{
										if (!(p0 is Style))
										{
											goto IL_B1F;
										}
										paragraphFormat = (p0 as Style).ParagraphFormat;
									}
									ParagraphAlignment paragraphAlignment = (ParagraphAlignment)obj3;
									if (paragraphFormat != null)
									{
										this.f0019bc.f0019c0 = c000159.m00045f(paragraphAlignment, paragraphFormat.Bidi);
									}
									if (paragraphAlignment == ParagraphAlignment.Distributed)
									{
										this.f0019bc.f0019c1 = "justify";
									}
								}
							}
							else if (num2 != 1050)
							{
								if (num2 != 1060)
								{
									goto IL_B0C;
								}
								this.f0019bc.f0010d0 = (((bool)obj3) ? "page" : "auto");
							}
							else if ((bool)obj3)
							{
								this.f0019bc.f0010cf = "always";
							}
							else
							{
								this.f0019bc.f000128--;
							}
						}
						else if (num2 <= 1130)
						{
							if (num2 != 1090)
							{
								if (num2 != 1130)
								{
									goto IL_B0C;
								}
								if (!(bool)obj3)
								{
									this.f0019bc.f0019c8 = "true";
									this.f0019bc.f0019c9 = "1";
								}
								else
								{
									this.f0019bc.f000128--;
								}
							}
							else if (!(bool)obj3)
							{
								this.f0019bc.f0019cc = "simple";
							}
							else
							{
								this.f0019bc.f000128--;
							}
						}
						else if (num2 != 1140)
						{
							if (num2 != 1150)
							{
								goto IL_B0C;
							}
							this.f0019bc.f00199d.f000e72.f000c82 = c000158.m000403((int)obj3);
						}
						else
						{
							if (obj3 != null && ((TabStopCollection)obj3).Count != 0)
							{
								this.f0019bc.f0010d8 = (TabStopCollection)obj3;
							}
							this.f0019bc.f000128--;
						}
					}
					else if (num2 <= 1190)
					{
						if (num2 <= 1170)
						{
							if (num2 != 1160)
							{
								if (num2 != 1170)
								{
									goto IL_B0C;
								}
								if ((int)obj3 >= 0)
								{
									this.f0019bc.f0019c4 = c000158.m000403((int)obj3);
								}
								else if (p0.m0006a3(1120) == null || (int)p0.m0006a3(1120) == 0)
								{
									this.f0019bc.f0019c4 = c000158.m000403((int)obj3);
								}
								else
								{
									this.f0019bc.f000128--;
								}
							}
							else
							{
								this.f0019bc.f00199d.f000e70.f000c82 = c000158.m000403((int)obj3);
								this.f0019bc.f0019bf = (int)obj3;
							}
						}
						else if (num2 != 1180)
						{
							if (num2 != 1190)
							{
								goto IL_B0C;
							}
							this.f0019bc.f0019c6 = (LineSpacingRule)obj3;
							this.f0019bc.f000128--;
						}
						else
						{
							bool flag = p0 is Paragraph && ((Paragraph)p0).p00017d.p0005e2;
							if ((int)obj3 != 0 && !flag)
							{
								bool flag2 = false;
								object obj4 = p0.m0006a3(1190);
								if (obj4 != null)
								{
									flag2 = ((LineSpacingRule)obj4 == LineSpacingRule.Multiple);
								}
								if (flag2 && (p0 is Paragraph || p0 is Style))
								{
									ParagraphFormat paragraphFormat2 = (p0 is Paragraph) ? ((Paragraph)p0).ParagraphFormat : ((Style)p0).ParagraphFormat;
									string arg = c000158.m000406(Math.Round(paragraphFormat2.p00031c * 100.0));
									this.f0019bc.f0019c5 = string.Format("{0}%", arg);
								}
								else
								{
									this.f0019bc.f0019c5 = c000158.m000403(obj3);
								}
							}
							else
							{
								this.f0019bc.f000128--;
							}
						}
					}
					else if (num2 <= 1210)
					{
						if (num2 != 1200)
						{
							if (num2 != 1210)
							{
								goto IL_B0C;
							}
							this.f0019bc.f0019bd = (bool)obj3;
						}
						else
						{
							this.f0019bc.f00199d.f000e6f.f000c82 = c000158.m000403((int)obj3);
						}
					}
					else if (num2 != 1220)
					{
						if (num2 != 1230)
						{
							goto IL_B0C;
						}
						this.f0019bc.f0019be = (bool)obj3;
					}
					else if (p0 is Paragraph)
					{
						Paragraph paragraph2 = (Paragraph)p0;
						if (paragraph2.NextSibling == null || !(paragraph2.NextSibling is Paragraph))
						{
							this.f0019bc.f00199d.f000e71.f000c82 = c000158.m000403((int)obj3);
						}
						else
						{
							Paragraph paragraph3 = (Paragraph)paragraph2.NextSibling;
							object obj5 = paragraph3.p00017d.m0006a3(1200);
							if (obj5 == null || (int)obj5 < (int)obj3)
							{
								this.f0019bc.f00199d.f000e71.f000c82 = c000158.m000403((int)obj3);
							}
							else
							{
								this.f0019bc.f000128--;
							}
						}
					}
					else
					{
						this.f0019bc.f00199d.f000e71.f000c82 = c000158.m000403((int)obj3);
					}
				}
				else if (num2 <= 1410)
				{
					if (num2 <= 1350)
					{
						if (num2 <= 1260)
						{
							if (num2 != 1240)
							{
								if (num2 != 1260)
								{
									goto IL_B0C;
								}
								if ((bool)obj3)
								{
									this.f0019bc.f0019ca = "true";
								}
								else
								{
									this.f0019bc.f000128--;
								}
							}
							else
							{
								this.f0019bc.f0019cb = (((bool)obj3) ? "ideograph-alpha" : "none");
							}
						}
						else if (num2 != 1310)
						{
							if (num2 != 1350)
							{
								goto IL_B0C;
							}
							if (!this.f0019bc.f00199d.m0001af((Border)obj3, 0, this.f0019bc.f00199d.f000e6f))
							{
								this.f0019bc.f000128--;
							}
						}
					}
					else if (num2 <= 1370)
					{
						if (num2 != 1360)
						{
							if (num2 != 1370)
							{
								goto IL_B0C;
							}
							if (!this.f0019bc.f00199d.m0001af((Border)obj3, 0, this.f0019bc.f00199d.f000e71))
							{
								this.f0019bc.f000128--;
							}
						}
						else if (!this.f0019bc.f00199d.m0001af((Border)obj3, 0, this.f0019bc.f00199d.f000e70))
						{
							this.f0019bc.f000128--;
						}
					}
					else if (num2 != 1380)
					{
						if (num2 != 1410)
						{
							goto IL_B0C;
						}
						if ((bool)obj3)
						{
							this.f0019bc.f0019cd = "no-limit";
						}
						else
						{
							this.f0019bc.f000128--;
						}
					}
					else if (!this.f0019bc.f00199d.m0001af((Border)obj3, 0, this.f0019bc.f00199d.f000e72))
					{
						this.f0019bc.f000128--;
					}
				}
				else if (num2 <= 1470)
				{
					if (num2 <= 1450)
					{
						if (num2 != 1420)
						{
							if (num2 != 1450)
							{
								goto IL_B0C;
							}
							this.f0019bc.f0019c2 = ((int)obj3).ToString();
							this.f0019bc.f000128--;
						}
					}
					else if (num2 != 1460)
					{
						if (num2 != 1470)
						{
							goto IL_B0C;
						}
						this.f0019bc.f0009fa = (bool)obj3;
					}
					else
					{
						this.f0019bc.f00198d = c000158.m000426((Shading)obj3);
					}
				}
				else if (num2 <= 1510)
				{
					if (num2 != 1500)
					{
						if (num2 != 1510)
						{
							goto IL_B0C;
						}
						this.f0019bc.f0019ce = c000159.m00044b((enum00028c)obj3);
						if (this.f0019bc.f0019ce == null)
						{
							this.f0019bc.f000128--;
						}
					}
					else
					{
						this.f0019bc.f0019c3 = c000158.m000403(obj3);
						this.f0019bc.f000128--;
					}
				}
				else if (num2 != 1560)
				{
					if (num2 != 10010)
					{
						goto IL_B0C;
					}
					this.f0019bc.f000127 = (c00026c)obj3;
				}
				else if ((bool)obj3)
				{
					this.f0019bc.f0019c7 = "rl-tb";
				}
				else
				{
					this.f0019bc.f000128--;
				}
				IL_B1F:
				i++;
				continue;
				IL_B0C:
				this.f0019bc.f000128--;
				goto IL_B1F;
			}
			if (this.f0019bc.f0019bd && this.f0019bc.f00199d.f000e6f.f000c82 != null)
			{
				if (p0 is Paragraph && ((Paragraph)p0).PreviousSibling == null)
				{
					this.f0019bc.f00199d.f000e6f.f000c82 = null;
					this.f0019bc.f000128--;
				}
				else
				{
					this.f0019bc.f00199d.f000e6f.f000c82 = "0.494cm";
				}
			}
			if (this.f0019bc.f0019be && this.f0019bc.f00199d.f000e71.f000c82 != null)
			{
				if (p0 is Paragraph && ((Paragraph)p0).NextSibling == null)
				{
					this.f0019bc.f00199d.f000e71.f000c82 = null;
					this.f0019bc.f000128--;
				}
				else
				{
					this.f0019bc.f00199d.f000e71.f000c82 = "0.494cm";
				}
				this.f0019bc.f000128--;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06002CFC RID: 11516 RVA: 0x00103E34 File Offset: 0x00102034
		// (set) Token: 0x06002CFD RID: 11517 RVA: 0x00103E3C File Offset: 0x0010203C
		internal bool p0003d7
		{
			get
			{
				return this.f0019ba;
			}
			set
			{
				this.f0019ba = value;
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x00103E48 File Offset: 0x00102048
		// (set) Token: 0x06002CFF RID: 11519 RVA: 0x00103E50 File Offset: 0x00102050
		internal bool p0003d8
		{
			get
			{
				return this.f0019bb;
			}
			set
			{
				this.f0019bb = value;
			}
		}

		// Token: 0x04002471 RID: 9329
		private readonly c000539 f0000c2;

		// Token: 0x04002472 RID: 9330
		private bool f0019ba;

		// Token: 0x04002473 RID: 9331
		private bool f0019bb;

		// Token: 0x04002474 RID: 9332
		private c00054a f0019bc;
	}
}
