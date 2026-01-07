using System;
using System.Collections.Generic;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F7 RID: 1015
	internal class c0003a1 : c0003a0
	{
		// Token: 0x06002461 RID: 9313 RVA: 0x000C499C File Offset: 0x000C2B9C
		internal c0003a1(c000395 context) : base(context)
		{
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x000C49A8 File Offset: 0x000C2BA8
		protected override bool ParseSingleToken(c000389 token)
		{
			string key;
			if ((key = token.m000a76()) != null)
			{
				if (c000341.f0012b3 == null)
				{
					c000341.f0012b3 = new Dictionary<string, int>(41)
					{
						{
							"\\sectd",
							0
						},
						{
							"\\ltrsect",
							1
						},
						{
							"\\rtlsect",
							2
						},
						{
							"\\binfsxn",
							3
						},
						{
							"\\binsxn",
							4
						},
						{
							"\\sectunlocked",
							5
						},
						{
							"\\cols",
							6
						},
						{
							"\\colsx",
							7
						},
						{
							"\\linebetcol",
							8
						},
						{
							"\\linemod",
							9
						},
						{
							"\\linex",
							10
						},
						{
							"\\linestarts",
							11
						},
						{
							"\\pgwsxn",
							12
						},
						{
							"\\pghsxn",
							13
						},
						{
							"\\marglsxn",
							14
						},
						{
							"\\margrsxn",
							15
						},
						{
							"\\margtsxn",
							16
						},
						{
							"\\margbsxn",
							17
						},
						{
							"\\guttersxn",
							18
						},
						{
							"\\headery",
							19
						},
						{
							"\\footery",
							20
						},
						{
							"\\pgnstarts",
							21
						},
						{
							"\\pgnrestart",
							22
						},
						{
							"\\titlepg",
							23
						},
						{
							"\\pgnhn",
							24
						},
						{
							"\\stextflow",
							25
						},
						{
							"\\sectlinegrid",
							26
						},
						{
							"\\rtlgutter",
							27
						},
						{
							"\\pgbrdrl",
							28
						},
						{
							"\\pgbrdrr",
							29
						},
						{
							"\\pgbrdrt",
							30
						},
						{
							"\\pgbrdrb",
							31
						},
						{
							"\\psz",
							32
						},
						{
							"\\endnhere",
							33
						},
						{
							"\\colno",
							34
						},
						{
							"\\colw",
							35
						},
						{
							"\\colsr",
							36
						},
						{
							"\\lndscpsxn",
							37
						},
						{
							"\\pgbrdropt",
							38
						},
						{
							"\\sftnstart",
							39
						},
						{
							"\\saftnstart",
							40
						}
					};
				}
				int num;
				if (c000341.f0012b3.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.m000abe();
						break;
					case 1:
						this.p0000ae.SetAttr(2450, false);
						break;
					case 2:
						this.p0000ae.SetAttr(2450, true);
						break;
					case 3:
						this.p0000ae.SetAttr(2070, (PaperTray)token.m000a81());
						break;
					case 4:
						this.p0000ae.SetAttr(2080, (PaperTray)token.m000a81());
						break;
					case 5:
						this.p0000ae.SetAttr(2390, true);
						break;
					case 6:
						this.p0000ae.SetAttr(2350, token.m000a81());
						break;
					case 7:
						this.p0000ae.SetAttr(2370, token.m000a81());
						break;
					case 8:
						this.p0000ae.SetAttr(2060, true);
						break;
					case 9:
						this.p0000ae.SetAttr(2120, token.m000a81());
						break;
					case 10:
						this.p0000ae.SetAttr(2400, token.m000a81());
						break;
					case 11:
						this.p0000ae.SetAttr(2180, token.m000a81());
						break;
					case 12:
						this.p0000ae.SetAttr(2260, token.m000a81());
						break;
					case 13:
						this.p0000ae.SetAttr(2270, token.m000a81());
						break;
					case 14:
						this.p0000ae.SetAttr(2280, token.m000a81());
						break;
					case 15:
						this.p0000ae.SetAttr(2290, token.m000a81());
						break;
					case 16:
						this.p0000ae.SetAttr(2300, token.m000a81());
						break;
					case 17:
						this.p0000ae.SetAttr(2310, token.m000a81());
						break;
					case 18:
						this.p0000ae.SetAttr(2312, token.m000a81());
						break;
					case 19:
						this.p0000ae.SetAttr(2320, token.m000a81());
						break;
					case 20:
						this.p0000ae.SetAttr(2330, token.m000a81());
						break;
					case 21:
						this.p0000ae.SetAttr(2200, token.m000a81());
						break;
					case 22:
						this.p0000ae.SetAttr(2050, true);
						break;
					case 23:
						this.p0000ae.SetAttr(2040, true);
						break;
					case 24:
						this.p0000ae.SetAttr(2190, token.m000a81());
						break;
					case 25:
						this.p0000ae.SetAttr(2440, (enum0001ca)token.m000a81());
						break;
					case 26:
						this.p0000ae.SetAttr(2170, token.m000a81());
						break;
					case 27:
						this.p0000ae.SetAttr(2410, true);
						break;
					case 28:
						base.p000275.m000e87(this.p0000ae, 2140);
						break;
					case 29:
						base.p000275.m000e87(this.p0000ae, 2160);
						break;
					case 30:
						base.p000275.m000e87(this.p0000ae, 2130);
						break;
					case 31:
						base.p000275.m000e87(this.p0000ae, 2150);
						break;
					case 32:
						this.p0000ae.SetAttr(2090, token.m000a81());
						break;
					case 33:
						this.p0000ae.SetAttr(2100, false);
						break;
					case 34:
						this.p0000ae.SetAttr(2360, false);
						this.f001447 = this.m000ac1(token.m000a81() - 1);
						break;
					case 35:
						this.m000ac2();
						this.f001447.p00034c = token.m000a81();
						break;
					case 36:
						this.m000ac2();
						this.f001447.p00034d = token.m000a81();
						break;
					case 37:
						this.p0000ae.SetAttr(2210, Orientation.Landscape);
						break;
					case 38:
						this.m000abf(token.m000a81());
						break;
					case 39:
						this.p0000ae.SetAttr(2520, token.m000a81());
						break;
					case 40:
						this.p0000ae.SetAttr(2620, token.m000a81());
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000C5164 File Offset: 0x000C3364
		protected override bool SearchInEnums(c000389 token)
		{
			object obj = c0003c4.m000b63(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2030, (SectionStart)obj);
				return true;
			}
			obj = c0003c4.m000b65(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2110, (LineNumberRestartMode)obj);
				return true;
			}
			obj = c0003c4.m000b67(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2010, (NumberStyle)obj);
				return true;
			}
			obj = c0003c4.m000b69(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2340, (PageVerticalAlignment)obj);
				return true;
			}
			obj = c0003c4.m000b6b(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2020, (enum0001d6)obj);
				return true;
			}
			obj = c0003c4.m000b55(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2500, (FootnoteLocation)obj);
				return true;
			}
			obj = c0003c4.m000b59(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2510, (FootnoteNumberingRule)obj);
				return true;
			}
			obj = c0003c4.m000b5b(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2610, (FootnoteNumberingRule)obj);
				return true;
			}
			obj = c0003c4.m000b5d(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2530, (NumberStyle)obj);
				return true;
			}
			obj = c0003c4.m000b5f(token.m000a76());
			if (obj != null)
			{
				this.p0000ae.SetAttr(2630, (NumberStyle)obj);
				return true;
			}
			return false;
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x000C532C File Offset: 0x000C352C
		private void m000abe()
		{
			this.p0000ae.ClearAttrs();
			if (base.p000275.p000444 != null)
			{
				this.p0000ae.SetAttr(2260, base.p000275.p000444);
			}
			if (base.p000275.p000445 != null)
			{
				this.p0000ae.SetAttr(2270, base.p000275.p000445);
			}
			if (base.p000275.p000605 != null)
			{
				this.p0000ae.SetAttr(2280, base.p000275.p000605);
			}
			if (base.p000275.p000606 != null)
			{
				this.p0000ae.SetAttr(2290, base.p000275.p000606);
			}
			if (base.p000275.p000607 != null)
			{
				this.p0000ae.SetAttr(2300, base.p000275.p000607);
			}
			if (base.p000275.p000608 != null)
			{
				this.p0000ae.SetAttr(2310, base.p000275.p000608);
			}
			this.f001447 = null;
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000C543C File Offset: 0x000C363C
		private void m000abf(int p0)
		{
			if ((p0 & 1) != 0)
			{
				this.p0000ae.SetAttr(2220, PageBorderAppliesTo.FirstPage);
			}
			if ((p0 & 2) != 0)
			{
				this.p0000ae.SetAttr(2220, PageBorderAppliesTo.OtherPages);
			}
			if ((p0 & 8) != 0)
			{
				this.p0000ae.SetAttr(2230, false);
			}
			if ((p0 & 32) != 0)
			{
				this.p0000ae.SetAttr(2240, PageBorderDistanceFrom.PageEdge);
			}
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000C54B8 File Offset: 0x000C36B8
		private c0001df m000ac0()
		{
			object obj = this.p0000ae.m0006ed(2380);
			if (obj == null)
			{
				obj = new c0001df();
				this.p0000ae.SetAttr(2380, obj);
			}
			return obj as c0001df;
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000C54F8 File Offset: 0x000C36F8
		private TextColumn m000ac1(int p0)
		{
			c0001df c0001df = this.m000ac0();
			while (c0001df.p000006 <= p0)
			{
				c0001df.m000063(new TextColumn());
			}
			return c0001df.get_p000013(p0);
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000C552C File Offset: 0x000C372C
		private void m000ac2()
		{
			if (this.f001447 == null)
			{
				this.f001447 = this.m000ac1(0);
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x000C5544 File Offset: 0x000C3744
		private c0001e0 p0000ae
		{
			get
			{
				return base.p000275.p000287.p000261.p0000ae;
			}
		}

		// Token: 0x04001E62 RID: 7778
		private TextColumn f001447;
	}
}
