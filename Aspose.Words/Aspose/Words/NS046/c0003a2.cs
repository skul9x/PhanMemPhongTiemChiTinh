using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F8 RID: 1016
	internal class c0003a2 : c0003a0
	{
		// Token: 0x0600246A RID: 9322 RVA: 0x000C555C File Offset: 0x000C375C
		internal c0003a2(c000395 context) : base(context)
		{
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x000C5570 File Offset: 0x000C3770
		internal c0003a2(c000395 context, i00039d attrProvider) : base(context)
		{
			this.f001449 = attrProvider;
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000C558C File Offset: 0x000C378C
		protected override bool ParseSingleToken(c000389 token)
		{
			string key;
			if ((key = token.m000a76()) != null)
			{
				if (c000341.f0012b4 == null)
				{
					c000341.f0012b4 = new Dictionary<string, int>(61)
					{
						{
							"\\pard",
							0
						},
						{
							"\\intbl",
							1
						},
						{
							"\\itap",
							2
						},
						{
							"\\hyphpar",
							3
						},
						{
							"\\noline",
							4
						},
						{
							"\\nowidctlpar",
							5
						},
						{
							"\\pagebb",
							6
						},
						{
							"\\sbys",
							7
						},
						{
							"\\s",
							8
						},
						{
							"\\fi",
							9
						},
						{
							"\\sb",
							10
						},
						{
							"\\sa",
							11
						},
						{
							"\\sbauto",
							12
						},
						{
							"\\saauto",
							13
						},
						{
							"\\nosnaplinegrid",
							14
						},
						{
							"\\nooverflow",
							15
						},
						{
							"\\nowwrap",
							16
						},
						{
							"\\aspalpha",
							17
						},
						{
							"\\aspnum",
							18
						},
						{
							"\\pararsid",
							19
						},
						{
							"\\keep",
							20
						},
						{
							"\\keepn",
							21
						},
						{
							"\\brdrl",
							22
						},
						{
							"\\brdrr",
							23
						},
						{
							"\\brdrt",
							24
						},
						{
							"\\brdrb",
							25
						},
						{
							"\\brdrbtw",
							26
						},
						{
							"\\brdrbar",
							27
						},
						{
							"\\ls",
							28
						},
						{
							"\\ilvl",
							29
						},
						{
							"\\dropcapt",
							30
						},
						{
							"\\dropcapli",
							31
						},
						{
							"\\contextualspace",
							32
						},
						{
							"\\ltrpar",
							33
						},
						{
							"\\rtlpar",
							34
						},
						{
							"\\li",
							35
						},
						{
							"\\ri",
							36
						},
						{
							"\\lin",
							37
						},
						{
							"\\rin",
							38
						},
						{
							"\\sl",
							39
						},
						{
							"\\slmult",
							40
						},
						{
							"\\level",
							41
						},
						{
							"\\outlinelevel",
							42
						},
						{
							"\\tqr",
							43
						},
						{
							"\\tqc",
							44
						},
						{
							"\\tqdec",
							45
						},
						{
							"\\tb",
							46
						},
						{
							"\\tx",
							47
						},
						{
							"\\absw",
							48
						},
						{
							"\\absh",
							49
						},
						{
							"\\posnegx",
							50
						},
						{
							"\\posx",
							51
						},
						{
							"\\posnegy",
							52
						},
						{
							"\\posy",
							53
						},
						{
							"\\nowrap",
							54
						},
						{
							"\\abslock",
							55
						},
						{
							"\\dfrmtxtx",
							56
						},
						{
							"\\dfrmtxty",
							57
						},
						{
							"\\shading",
							58
						},
						{
							"\\cbpat",
							59
						},
						{
							"\\cfpat",
							60
						}
					};
				}
				int num;
				if (c000341.f0012b4.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.m000abe();
						break;
					case 1:
						base.p000275.p000609 = 1;
						break;
					case 2:
						base.p000275.p000609 = token.m000a81();
						break;
					case 3:
						this.p00017d.SetAttr(1410, !token.m000a78());
						break;
					case 4:
						this.p00017d.SetAttr(1130, true);
						break;
					case 5:
						this.p00017d.SetAttr(1470, false);
						break;
					case 6:
						this.p00017d.SetAttr(1060, true);
						break;
					case 7:
						this.p00017d.SetAttr(1030, true);
						break;
					case 8:
						this.p00017d.SetAttr(1000, base.p000275.m000c90(token.m000a81(), 0));
						break;
					case 9:
						this.p00017d.SetAttr(1170, token.m000a81());
						break;
					case 10:
						this.p00017d.SetAttr(1200, token.m000a81());
						break;
					case 11:
						this.p00017d.SetAttr(1220, token.m000a81());
						break;
					case 12:
						this.p00017d.SetAttr(1210, token.m000a78());
						break;
					case 13:
						this.p00017d.SetAttr(1230, token.m000a78());
						break;
					case 14:
						this.p00017d.SetAttr(1260, false);
						break;
					case 15:
						this.p00017d.SetAttr(1090, false);
						break;
					case 16:
						this.p00017d.SetAttr(1080, false);
						break;
					case 17:
						this.p00017d.SetAttr(1240, token.m000a78());
						break;
					case 18:
						this.p00017d.SetAttr(1250, token.m000a78());
						break;
					case 19:
						this.p00017d.SetAttr(1580, token.m000a81());
						break;
					case 20:
						this.p00017d.SetAttr(1040, true);
						break;
					case 21:
						this.p00017d.SetAttr(1050, true);
						break;
					case 22:
						base.p000275.m000e87(this.p00017d, 1360);
						break;
					case 23:
						base.p000275.m000e87(this.p00017d, 1380);
						break;
					case 24:
						base.p000275.m000e87(this.p00017d, 1350);
						break;
					case 25:
						base.p000275.m000e87(this.p00017d, 1370);
						break;
					case 26:
						base.p000275.m000e87(this.p00017d, 1390);
						break;
					case 27:
						base.p000275.m000e87(this.p00017d, 1400);
						break;
					case 28:
						this.p00017d.SetAttr(1120, token.m000a81());
						break;
					case 29:
						this.p00017d.SetAttr(1110, token.m000a81());
						break;
					case 30:
						this.p00017d.SetAttr(1440, (enum00028b)token.m000a81());
						break;
					case 31:
						this.p00017d.SetAttr(1450, token.m000a81());
						break;
					case 32:
						this.p00017d.SetAttr(1022, true);
						break;
					case 33:
						this.p00017d.SetAttr(1560, false);
						break;
					case 34:
						this.p00017d.SetAttr(1560, true);
						break;
					case 35:
						this.p00017d.SetAttr(1620, token.m000a81());
						break;
					case 36:
						this.p00017d.SetAttr(1630, token.m000a81());
						break;
					case 37:
						this.p00017d.SetAttr(1160, token.m000a81());
						break;
					case 38:
						this.p00017d.SetAttr(1150, token.m000a81());
						break;
					case 39:
					{
						int num2 = token.m000a81();
						this.p00017d.SetAttr(1180, Math.Abs(num2));
						this.p00017d.SetAttr(1190, (num2 >= 0) ? LineSpacingRule.AtLeast : LineSpacingRule.Exactly);
						break;
					}
					case 40:
						if (token.m000a78())
						{
							this.p00017d.SetAttr(1190, LineSpacingRule.Multiple);
						}
						break;
					case 41:
					case 42:
						this.p00017d.SetAttr(1280, (OutlineLevel)token.m000a81());
						break;
					case 43:
						this.f001448.Alignment = TabAlignment.Right;
						break;
					case 44:
						this.f001448.Alignment = TabAlignment.Center;
						break;
					case 45:
						this.f001448.Alignment = TabAlignment.Decimal;
						break;
					case 46:
						this.f001448.Alignment = TabAlignment.Bar;
						this.m000ac9(token);
						break;
					case 47:
						this.m000ac9(token);
						break;
					case 48:
						this.p00017d.SetAttr(1310, token.m000a81());
						break;
					case 49:
						this.p00017d.SetAttr(1420, Math.Abs(token.m000a81()));
						this.p00017d.SetAttr(1430, this.m000ac8(token.m000a81()));
						break;
					case 50:
					case 51:
						this.p00017d.SetAttr(1292, token.m000a81());
						this.p00017d.SetAttr(1290, HorizontalAlignment.None);
						break;
					case 52:
					case 53:
						this.p00017d.SetAttr(1302, token.m000a81());
						this.p00017d.SetAttr(1300, HorizontalAlignment.None);
						break;
					case 54:
						this.p00017d.SetAttr(1340, WrapType.None);
						break;
					case 55:
						this.p00017d.SetAttr(1520, token.m000a78());
						break;
					case 56:
						this.p00017d.SetAttr(1500, token.m000a81());
						break;
					case 57:
						this.p00017d.SetAttr(1490, token.m000a81());
						break;
					case 58:
						c000377.m000a62(this.p000218, token);
						break;
					case 59:
						c000377.m000a63(base.p000275, this.p000218, token);
						break;
					case 60:
						c000377.m000a64(base.p000275, this.p000218, token);
						break;
					default:
						goto IL_B14;
					}
					return true;
				}
			}
			IL_B14:
			return this.m000ac3(token);
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x000C60B8 File Offset: 0x000C42B8
		private bool m000ac3(c000389 p0)
		{
			string key;
			if ((key = p0.m000a76()) != null)
			{
				if (c000341.f0012b5 == null)
				{
					c000341.f0012b5 = new Dictionary<string, int>(9)
					{
						{
							"\\pnrauth",
							0
						},
						{
							"\\pnrdate",
							1
						},
						{
							"\\pnrnot",
							2
						},
						{
							"\\pnrstart",
							3
						},
						{
							"\\pnrstop",
							4
						},
						{
							"\\pnrxst",
							5
						},
						{
							"\\pnrrgb",
							6
						},
						{
							"\\pnrnfc",
							7
						},
						{
							"\\pnrpnbr",
							8
						}
					};
				}
				int num;
				if (c000341.f0012b5.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.m000ac7();
						this.f00144a.p0000a8 = base.p000275.p00038d.get_p000013(p0.m000a81());
						break;
					case 1:
						this.m000ac7();
						this.f00144a.p0003a1 = c0003a8.m000018(p0.m000a81());
						break;
					case 2:
						this.m000ac7();
						this.f00144a.p0005c1 = false;
						this.f00144a.p0005c0 = true;
						break;
					case 3:
						this.m000ac4(p0);
						break;
					case 4:
						this.m000ac5(p0);
						break;
					case 5:
						this.f00144c.Add((byte)p0.m000a81());
						break;
					case 6:
						if (this.f00144d < 9)
						{
							this.f00144a.p0005c2[this.f00144d++] = (byte)p0.m000a81();
						}
						break;
					case 7:
						if (this.f00144e < 18)
						{
							int num2 = this.f00144e & 1;
							this.f00144f |= (int)((byte)p0.m000a81()) << num2 * 8;
							if (c0001c3.m00063f((long)this.f00144e))
							{
								this.f00144a.p0005c3[this.f00144e / 2] = (NumberStyle)this.f00144f;
								this.f00144f = 0;
							}
							this.f00144e++;
						}
						break;
					case 8:
						if (this.f001450 < 36)
						{
							int num3 = this.f001450 / 4;
							int num4 = this.f001450 & 3;
							this.f00144a.p0005c4[num3] |= (int)((byte)p0.m000a81()) << num4 * 8;
							this.f001450++;
						}
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000C633C File Offset: 0x000C453C
		private void m000ac4(c000389 p0)
		{
			this.f00144b = p0.m000a81();
			switch (this.f00144b)
			{
			case 0:
				this.f00144c = new ArrayList();
				return;
			case 1:
				this.f00144d = 0;
				return;
			case 2:
				this.f00144f = 0;
				this.f00144e = 0;
				return;
			case 3:
				this.f001450 = 0;
				return;
			default:
				return;
			}
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000C63A0 File Offset: 0x000C45A0
		private void m000ac5(c000389 p0)
		{
			int num = this.f00144b;
			if (num != 0)
			{
				return;
			}
			this.m000ac6();
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000C63C0 File Offset: 0x000C45C0
		private void m000ac6()
		{
			int num = this.f00144c.Count - 2;
			if (num <= 0)
			{
				return;
			}
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (byte)this.f00144c[i + 2];
			}
			this.f00144a.p00035f = Encoding.Unicode.GetString(array);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000C6420 File Offset: 0x000C4620
		private void m000ac7()
		{
			if (this.f00144a == null)
			{
				this.f00144a = new c00023b();
			}
			this.f00144a.p0005c1 = true;
			this.p00017d.p0005d2 = this.f00144a;
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000C6454 File Offset: 0x000C4654
		private void m000abe()
		{
			this.p00017d.ClearAttrs();
			this.f001448 = new TabStop();
			base.p000275.p000609 = 0;
			this.f00144a = null;
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000C6480 File Offset: 0x000C4680
		private HeightRule m000ac8(int p0)
		{
			if (p0 < 0)
			{
				return HeightRule.Exactly;
			}
			if (p0 > 0)
			{
				return HeightRule.AtLeast;
			}
			return HeightRule.Auto;
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x000C6490 File Offset: 0x000C4690
		private void m000ac9(c000389 p0)
		{
			if (this.p00017d.p00021c == null)
			{
				this.p00017d.p00021c = new TabStopCollection();
			}
			this.f001448.PositionTwips = p0.m000a81();
			this.p00017d.p00021c.Add(this.f001448);
			this.f001448 = new TabStop();
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000C64EC File Offset: 0x000C46EC
		protected override bool SearchInEnums(c000389 token)
		{
			object obj = c0003c5.m000b6d(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1610, (ParagraphAlignment)obj);
				return true;
			}
			obj = c0003c5.m000b71(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1510, (enum00028c)obj);
				return true;
			}
			obj = c0003c5.m000b6f(token.m000a76());
			if (obj != null)
			{
				this.f001448.Leader = (TabLeader)obj;
				return true;
			}
			obj = c0003c5.m000b23(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1290, (HorizontalAlignment)obj);
				return true;
			}
			obj = c0003c5.m000b25(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1300, (VerticalAlignment)obj);
				return true;
			}
			obj = c0003c5.m000add(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1320, (RelativeHorizontalPosition)obj);
				return true;
			}
			obj = c0003c5.m000adf(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1330, (RelativeVerticalPosition)obj);
				return true;
			}
			obj = c0003c5.m000ae3(token.m000a76());
			if (obj != null)
			{
				c000377.m000a65(this.p000218, (TextureIndex)obj);
				return true;
			}
			obj = c0003c5.m000b73(token.m000a76());
			if (obj != null)
			{
				this.p00017d.SetAttr(1480, (TextOrientation)obj);
				return true;
			}
			return false;
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x000C6674 File Offset: 0x000C4874
		private c00028a p00017d
		{
			get
			{
				return this.p00028f.p00017d;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06002477 RID: 9335 RVA: 0x000C6684 File Offset: 0x000C4884
		private i00039d p00028f
		{
			get
			{
				if (this.f001449 == null)
				{
					return base.p000275.p000287.p000261;
				}
				return this.f001449;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x000C66A8 File Offset: 0x000C48A8
		private Shading p000218
		{
			get
			{
				return c000377.m000a61(this.p00017d, 1460);
			}
		}

		// Token: 0x04001E63 RID: 7779
		private TabStop f001448 = new TabStop();

		// Token: 0x04001E64 RID: 7780
		private i00039d f001449;

		// Token: 0x04001E65 RID: 7781
		private c00023b f00144a;

		// Token: 0x04001E66 RID: 7782
		private int f00144b;

		// Token: 0x04001E67 RID: 7783
		private ArrayList f00144c;

		// Token: 0x04001E68 RID: 7784
		private int f00144d;

		// Token: 0x04001E69 RID: 7785
		private int f00144e;

		// Token: 0x04001E6A RID: 7786
		private int f00144f;

		// Token: 0x04001E6B RID: 7787
		private int f001450;
	}
}
