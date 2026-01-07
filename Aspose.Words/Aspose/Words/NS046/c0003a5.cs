using System;
using System.Collections.Generic;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003FB RID: 1019
	internal class c0003a5 : c0003a0
	{
		// Token: 0x0600248B RID: 9355 RVA: 0x000C67F8 File Offset: 0x000C49F8
		internal c0003a5(c000395 context) : base(context)
		{
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x000C6804 File Offset: 0x000C4A04
		internal c0003a5(c000395 context, i00039d attrProvider) : base(context)
		{
			this.f001449 = attrProvider;
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x000C6814 File Offset: 0x000C4A14
		protected override bool ParseSingleToken(c000389 token)
		{
			string key;
			if ((key = token.m000a76()) != null)
			{
				if (c000341.f0012f9 == null)
				{
					c000341.f0012f9 = new Dictionary<string, int>(55)
					{
						{
							"\\plain",
							0
						},
						{
							"\\animtext",
							1
						},
						{
							"\\caps",
							2
						},
						{
							"\\charscalex",
							3
						},
						{
							"\\embo",
							4
						},
						{
							"\\impr",
							5
						},
						{
							"\\noproof",
							6
						},
						{
							"\\outl",
							7
						},
						{
							"\\scaps",
							8
						},
						{
							"\\shad",
							9
						},
						{
							"\\v",
							10
						},
						{
							"\\webhidden",
							11
						},
						{
							"\\cs",
							12
						},
						{
							"\\cf",
							13
						},
						{
							"\\insrsid",
							14
						},
						{
							"\\charrsid",
							15
						},
						{
							"\\highlight",
							16
						},
						{
							"\\ulc",
							17
						},
						{
							"\\strike",
							18
						},
						{
							"\\striked",
							19
						},
						{
							"\\kerning",
							20
						},
						{
							"\\lbr",
							21
						},
						{
							"\\chbrdr",
							22
						},
						{
							"\\sub",
							23
						},
						{
							"\\super",
							24
						},
						{
							"\\ltrch",
							25
						},
						{
							"\\rtlch",
							26
						},
						{
							"\\fcs",
							27
						},
						{
							"\\f",
							28
						},
						{
							"\\af",
							29
						},
						{
							"\\alang",
							30
						},
						{
							"\\lang",
							31
						},
						{
							"\\langnp",
							32
						},
						{
							"\\langfe",
							33
						},
						{
							"\\langfenp",
							34
						},
						{
							"\\fs",
							35
						},
						{
							"\\afs",
							36
						},
						{
							"\\b",
							37
						},
						{
							"\\ab",
							38
						},
						{
							"\\i",
							39
						},
						{
							"\\ai",
							40
						},
						{
							"\\up",
							41
						},
						{
							"\\dn",
							42
						},
						{
							"\\expnd",
							43
						},
						{
							"\\expndtw",
							44
						},
						{
							"\\chshdng",
							45
						},
						{
							"\\chcbpat",
							46
						},
						{
							"\\chcfpat",
							47
						},
						{
							"\\revised",
							48
						},
						{
							"\\revauth",
							49
						},
						{
							"\\revdttm",
							50
						},
						{
							"\\deleted",
							51
						},
						{
							"\\revauthdel",
							52
						},
						{
							"\\revdttmdel",
							53
						},
						{
							"\\ul",
							54
						}
					};
				}
				int num;
				if (c000341.f0012f9.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.m000abe();
						break;
					case 1:
						this.p00017e.SetAttr(310, (TextEffect)token.m000a81());
						break;
					case 2:
						this.p00017e.SetAttr(120, token.m000a79());
						break;
					case 3:
						this.p00017e.SetAttr(290, token.m000a81());
						break;
					case 4:
						this.p00017e.SetAttr(170, token.m000a79());
						break;
					case 5:
						this.p00017e.SetAttr(180, token.m000a79());
						break;
					case 6:
						this.p00017e.SetAttr(440, enum000165.f000724);
						break;
					case 7:
						this.p00017e.SetAttr(90, enum000165.f000724);
						break;
					case 8:
						this.p00017e.SetAttr(110, token.m000a79());
						break;
					case 9:
						this.p00017e.SetAttr(100, token.m000a79());
						break;
					case 10:
						this.p00017e.SetAttr(130, token.m000a79());
						break;
					case 11:
						this.p00017e.SetAttr(132, token.m000a79());
						break;
					case 12:
						this.p00017e.SetAttr(50, base.p000275.m000c90(token.m000a81(), 10));
						break;
					case 13:
						this.p00017e.SetAttr(160, base.p000275.p00038c.get_p000013(token.m000a81()));
						break;
					case 14:
						this.p00017e.SetAttr(40, token.m000a81());
						break;
					case 15:
						this.p00017e.SetAttr(30, token.m000a81());
						break;
					case 16:
						this.p00017e.SetAttr(20, base.p000275.p00038c.get_p000013(token.m000a81()));
						break;
					case 17:
						this.p00017e.SetAttr(450, base.p000275.p00038c.get_p000013(token.m000a81()));
						break;
					case 18:
						this.p00017e.SetAttr(80, token.m000a79());
						break;
					case 19:
						this.p00017e.SetAttr(300, token.m000a79());
						break;
					case 20:
						this.p00017e.SetAttr(220, token.m000a81());
						break;
					case 21:
						this.p00017e.SetAttr(45, (enum000201)token.m000a81());
						break;
					case 22:
						base.p000275.m000e87(this.p00017e, 360);
						break;
					case 23:
						this.p00017e.SetAttr(210, enum000061.f0000ea);
						break;
					case 24:
						this.p00017e.SetAttr(210, enum000061.f0000e9);
						break;
					case 25:
						this.p00017e.SetAttr(265, enum000165.f000723);
						this.f001457 = false;
						this.m000acc();
						break;
					case 26:
						this.p00017e.SetAttr(265, enum000165.f000724);
						this.f001457 = true;
						this.m000acc();
						break;
					case 27:
						this.f001458 = token.m000a78();
						this.p00017e.SetAttr(268, c000272.m000816(this.f001458));
						this.m000acc();
						break;
					case 28:
						this.m000acd(token, false);
						this.p000261.p00060c = token.m000a81();
						break;
					case 29:
						this.m000acd(token, true);
						this.p000261.p00060d = token.m000a81();
						break;
					case 30:
					case 31:
					case 32:
						this.p00017e.SetAttr(this.f001457 ? 340 : 380, token.m000a81());
						break;
					case 33:
					case 34:
						this.p00017e.SetAttr(390, token.m000a81());
						break;
					case 35:
					case 36:
						this.p00017e.SetAttr(this.f001457 ? 350 : 190, token.m000a81());
						break;
					case 37:
					case 38:
						this.p00017e.SetAttr(this.f001457 ? 250 : 60, token.m000a79());
						break;
					case 39:
					case 40:
						this.p00017e.SetAttr(this.f001457 ? 260 : 70, token.m000a79());
						break;
					case 41:
						this.p00017e.SetAttr(200, token.m000a81());
						break;
					case 42:
						this.p00017e.SetAttr(200, -token.m000a81());
						break;
					case 43:
						this.p00017e.SetAttr(150, c0003a8.m000ada((double)token.m000a81()));
						break;
					case 44:
						this.p00017e.SetAttr(150, token.m000a81());
						break;
					case 45:
						c000377.m000a62(this.p000218, token);
						break;
					case 46:
						c000377.m000a63(base.p000275, this.p000218, token);
						break;
					case 47:
						c000377.m000a64(base.p000275, this.p000218, token);
						break;
					case 48:
						this.f001459 = new c0001f9(enum0001fa.f000ab5);
						this.p00017e.SetAttr(14, this.f001459);
						break;
					case 49:
						this.f001459.p0000a8 = base.p000275.p00038d.get_p000013(token.m000a81());
						break;
					case 50:
						this.f001459.p0003a1 = c0003a8.m000018(token.m000a81());
						break;
					case 51:
						this.f00145a = new c0001f9(enum0001fa.f000ab6);
						this.p00017e.SetAttr(12, this.f00145a);
						break;
					case 52:
						this.f00145a.p0000a8 = base.p000275.p00038d.get_p000013(token.m000a81());
						break;
					case 53:
						this.f00145a.p0003a1 = c0003a8.m000018(token.m000a81());
						break;
					case 54:
						this.p00017e.SetAttr(140, token.m000a78() ? Underline.Single : Underline.None);
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000C7264 File Offset: 0x000C5464
		private void m000acc()
		{
			if (this.p000261.p00060c != 0)
			{
				this.m000acd(this.p000261.p00060c, false);
			}
			if (this.p000261.p00060d != 0)
			{
				this.m000acd(this.p000261.p00060d, true);
			}
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000C72A4 File Offset: 0x000C54A4
		private void m000acd(c000389 p0, bool p1)
		{
			this.m000acd(p0.m000a81(), p1);
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000C72B4 File Offset: 0x000C54B4
		private void m000acd(int p0, bool p1)
		{
			string text = base.p000275.m001340(p0);
			bool flag = this.f001457 || this.f001458;
			if (p1)
			{
				flag = !flag;
			}
			if (flag)
			{
				this.p00017e.p0005a9 = text;
				this.p00017e.p0005a7 = text;
				return;
			}
			this.p00017e.p0005a6 = text;
			this.p00017e.p0005a8 = text;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000C731C File Offset: 0x000C551C
		protected override bool SearchInEnums(c000389 token)
		{
			object obj = c0003aa.m000ae1(token.m000a76());
			if (obj != null)
			{
				this.p00017e.SetAttr(140, (Underline)obj);
				return true;
			}
			obj = c0003aa.m000ae3(token.m000a76());
			if (obj != null)
			{
				c000377.m000a65(this.p000218, (TextureIndex)obj);
				return true;
			}
			return false;
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000C7378 File Offset: 0x000C5578
		private void m000abe()
		{
			this.p000261.m001348();
			this.p00017e.ClearAttrs();
			this.p00017e.SetAttr(190, 24);
			this.p00017e.SetAttr(350, 24);
			this.f001457 = false;
			this.f001458 = false;
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x000C73D8 File Offset: 0x000C55D8
		private c0001fe p00017e
		{
			get
			{
				return this.p00028f.p00017e;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06002494 RID: 9364 RVA: 0x000C73E8 File Offset: 0x000C55E8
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

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x000C740C File Offset: 0x000C560C
		private Shading p000218
		{
			get
			{
				return c000377.m000a61(this.p00017e, 370);
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002496 RID: 9366 RVA: 0x000C7420 File Offset: 0x000C5620
		private c00039c p000261
		{
			get
			{
				return base.p000275.p000287.p000261;
			}
		}

		// Token: 0x04001E75 RID: 7797
		private bool f001457;

		// Token: 0x04001E76 RID: 7798
		private bool f001458;

		// Token: 0x04001E77 RID: 7799
		private readonly i00039d f001449;

		// Token: 0x04001E78 RID: 7800
		private c0001f9 f001459;

		// Token: 0x04001E79 RID: 7801
		private c0001f9 f00145a;
	}
}
