using System;
using System.Collections.Generic;
using Aspose.Words.Drawing;
using Aspose.Words.NS019;
using Aspose.Words.NS048;
using Aspose.Words.Tables;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F0 RID: 1008
	internal class c000398 : c0003a0
	{
		// Token: 0x060023F2 RID: 9202 RVA: 0x000C2750 File Offset: 0x000C0950
		internal c000398(c000395 context) : base(context)
		{
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x000C275C File Offset: 0x000C095C
		protected override bool ParseSingleToken(c000389 token)
		{
			string key;
			if ((key = token.m000a76()) != null)
			{
				if (c000341.f001332 == null)
				{
					c000341.f001332 = new Dictionary<string, int>(48)
					{
						{
							"\\trowd",
							0
						},
						{
							"\\lastrow",
							1
						},
						{
							"\\trleft",
							2
						},
						{
							"\\tblind",
							3
						},
						{
							"\\trautofit",
							4
						},
						{
							"\\trhdr",
							5
						},
						{
							"\\trkeep",
							6
						},
						{
							"\\trbrdrl",
							7
						},
						{
							"\\trbrdrr",
							8
						},
						{
							"\\trbrdrt",
							9
						},
						{
							"\\trbrdrb",
							10
						},
						{
							"\\trbrdrh",
							11
						},
						{
							"\\trbrdrv",
							12
						},
						{
							"\\tdfrmtxtLeft",
							13
						},
						{
							"\\tdfrmtxtRight",
							14
						},
						{
							"\\tdfrmtxtTop",
							15
						},
						{
							"\\tdfrmtxtBottom",
							16
						},
						{
							"\\tabsnoovrlp",
							17
						},
						{
							"\\ltrrow",
							18
						},
						{
							"\\rtlrow",
							19
						},
						{
							"\\trgaph",
							20
						},
						{
							"\\trpaddl",
							21
						},
						{
							"\\trpaddfl",
							22
						},
						{
							"\\trpaddr",
							23
						},
						{
							"\\trpaddfr",
							24
						},
						{
							"\\trpaddt",
							25
						},
						{
							"\\trpaddft",
							26
						},
						{
							"\\trpaddb",
							27
						},
						{
							"\\trpaddfb",
							28
						},
						{
							"\\trspdfl",
							29
						},
						{
							"\\trspdfr",
							30
						},
						{
							"\\trspdtr",
							31
						},
						{
							"\\trspdbr",
							32
						},
						{
							"\\trspdl",
							33
						},
						{
							"\\trspdr",
							34
						},
						{
							"\\trspdt",
							35
						},
						{
							"\\trspdb",
							36
						},
						{
							"\\trwWidth",
							37
						},
						{
							"\\trftsWidth",
							38
						},
						{
							"\\trwWidthA",
							39
						},
						{
							"\\trftsWidthA",
							40
						},
						{
							"\\trwWidthB",
							41
						},
						{
							"\\trftsWidthB",
							42
						},
						{
							"\\trrh",
							43
						},
						{
							"\\tposx",
							44
						},
						{
							"\\tposnegx",
							45
						},
						{
							"\\tposy",
							46
						},
						{
							"\\tposnegy",
							47
						}
					};
				}
				int num;
				if (c000341.f001332.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.m000abe();
						break;
					case 1:
						base.p000275.p000289.p00028e = true;
						break;
					case 2:
						base.p000275.p000289.p00028a = token.m000a81();
						this.p0000ba.SetAttr(4340, token.m000a81());
						break;
					case 3:
					{
						int num2 = token.m000a81() - (int)this.p0000ba.m0006a1(4020);
						base.p000275.p000289.p00028a = num2;
						this.p0000ba.SetAttr(4340, num2);
						break;
					}
					case 4:
						this.p0000ba.SetAttr(4240, token.m000a78());
						break;
					case 5:
						this.p0000ba.SetAttr(4040, true);
						break;
					case 6:
						this.p0000ba.SetAttr(4360, false);
						break;
					case 7:
						base.p000275.m000e87(this.p0000ba, 4060);
						break;
					case 8:
						base.p000275.m000e87(this.p0000ba, 4080);
						break;
					case 9:
						base.p000275.m000e87(this.p0000ba, 4050);
						break;
					case 10:
						base.p000275.m000e87(this.p0000ba, 4070);
						break;
					case 11:
						base.p000275.m000e87(this.p0000ba, 4090);
						break;
					case 12:
						base.p000275.m000e87(this.p0000ba, 4100);
						break;
					case 13:
						this.p0000ba.SetAttr(4210, token.m000a81());
						break;
					case 14:
						this.p0000ba.SetAttr(4270, token.m000a81());
						break;
					case 15:
						this.p0000ba.SetAttr(4220, token.m000a81());
						break;
					case 16:
						this.p0000ba.SetAttr(4280, token.m000a81());
						break;
					case 17:
						this.p0000ba.SetAttr(4350, !token.m000a78());
						break;
					case 18:
						this.p0000ba.SetAttr(4380, false);
						break;
					case 19:
						this.p0000ba.SetAttr(4380, true);
						break;
					case 20:
						this.p0000ba.SetAttr(4020, token.m000a81());
						this.p0000ba.SetAttr(4320, token.m000a81());
						break;
					case 21:
						this.f001ed6 = token.m000a81();
						break;
					case 22:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4020, this.f001ed6);
						}
						break;
					case 23:
						this.f001ed8 = token.m000a81();
						break;
					case 24:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4320, this.f001ed8);
						}
						break;
					case 25:
						this.f001eda = token.m000a81();
						break;
					case 26:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4300, this.f001eda);
						}
						break;
					case 27:
						this.f001edc = token.m000a81();
						break;
					case 28:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4310, this.f001edc);
						}
						break;
					case 29:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4290, this.f001ee1);
						}
						break;
					case 30:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4290, this.f001ee2);
						}
						break;
					case 31:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4290, this.f001ee3);
						}
						break;
					case 32:
						if (token.m000a81() == 3)
						{
							this.p0000ba.SetAttr(4290, this.f001ee4);
						}
						break;
					case 33:
						this.f001ee1 = token.m000a81();
						break;
					case 34:
						this.f001ee2 = token.m000a81();
						break;
					case 35:
						this.f001ee3 = token.m000a81();
						break;
					case 36:
						this.f001ee4 = token.m000a81();
						break;
					case 37:
						this.f001ede = token.m000a81();
						this.p0000ba.SetAttr(4230, c0001b8.m001087(this.f001ede, this.f001edf));
						break;
					case 38:
						this.f001edf = (enum0001bb)token.m000a81();
						this.p0000ba.SetAttr(4230, c0001b8.m001087(this.f001ede, this.f001edf));
						break;
					case 39:
						this.f001ee5 = token.m000a81();
						break;
					case 40:
						this.p0000ba.SetAttr(4260, c0001b8.m001087(this.f001ee5, (enum0001bb)token.m000a81()));
						break;
					case 41:
						this.f001ee6 = token.m000a81();
						break;
					case 42:
						this.p0000ba.SetAttr(4250, c0001b8.m001087(this.f001ee6, (enum0001bb)token.m000a81()));
						break;
					case 43:
						this.p0000ba.SetAttr(4120, Math.Abs(token.m000a81()));
						this.p0000ba.SetAttr(4110, this.m001346(token.m000a81()));
						break;
					case 44:
					case 45:
						this.p0000ba.SetAttr(4170, token.m000a81());
						this.p0000ba.SetAttr(4180, HorizontalAlignment.None);
						break;
					case 46:
					case 47:
						this.p0000ba.SetAttr(4190, token.m000a81());
						this.p0000ba.SetAttr(4200, VerticalAlignment.None);
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000C30EC File Offset: 0x000C12EC
		protected override bool SearchInEnums(c000389 token)
		{
			object obj = c0003ba.m000b21(token.m000a76());
			if (obj != null)
			{
				this.p0000ba.SetAttr(4810, (RowAlignment)obj);
				return true;
			}
			obj = c0003ba.m000b23(token.m000a76());
			if (obj != null)
			{
				this.p0000ba.SetAttr(4180, (HorizontalAlignment)obj);
				return true;
			}
			obj = c0003ba.m000b25(token.m000a76());
			if (obj != null)
			{
				this.p0000ba.SetAttr(4200, (VerticalAlignment)obj);
				return true;
			}
			obj = c0003ba.m000add(token.m000a76());
			if (obj != null)
			{
				this.p0000ba.SetAttr(4150, (RelativeHorizontalPosition)obj);
				return true;
			}
			obj = c0003ba.m000adf(token.m000a76());
			if (obj != null)
			{
				this.p0000ba.SetAttr(4160, (RelativeVerticalPosition)obj);
				return true;
			}
			return false;
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x000C31D8 File Offset: 0x000C13D8
		private HeightRule m001346(int p0)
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

		// Token: 0x060023F6 RID: 9206 RVA: 0x000C31E8 File Offset: 0x000C13E8
		private void m000abe()
		{
			base.p000275.p000289.m0000c3();
			this.f001ed6 = 0;
			this.f001ed8 = 0;
			this.f001eda = 0;
			this.f001edc = 0;
			this.f001ede = 0;
			this.f001ee5 = 0;
			this.f001ee6 = 0;
			if (base.p000275.p000289.p00028c && base.p000275.p000287.p000261.p000276.p00000a != enum00039f.f001423)
			{
				base.p000275.p000277.m000ab4();
			}
			if (!base.p000275.p00028b)
			{
				base.p000275.p000609 = 1;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x000C3290 File Offset: 0x000C1490
		private c000066 p0000ba
		{
			get
			{
				return base.p000275.p000289.p0000ba;
			}
		}

		// Token: 0x04001E41 RID: 7745
		private int f001ed6;

		// Token: 0x04001E42 RID: 7746
		private int f001ed8;

		// Token: 0x04001E43 RID: 7747
		private int f001eda;

		// Token: 0x04001E44 RID: 7748
		private int f001edc;

		// Token: 0x04001E45 RID: 7749
		private int f001ee1;

		// Token: 0x04001E46 RID: 7750
		private int f001ee2;

		// Token: 0x04001E47 RID: 7751
		private int f001ee3;

		// Token: 0x04001E48 RID: 7752
		private int f001ee4;

		// Token: 0x04001E49 RID: 7753
		private int f001ede;

		// Token: 0x04001E4A RID: 7754
		private enum0001bb f001edf;

		// Token: 0x04001E4B RID: 7755
		private int f001ee5;

		// Token: 0x04001E4C RID: 7756
		private int f001ee6;
	}
}
