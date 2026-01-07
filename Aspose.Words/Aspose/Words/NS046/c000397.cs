using System;
using System.Collections.Generic;
using Aspose.Words.NS019;
using Aspose.Words.NS048;
using Aspose.Words.Tables;

namespace Aspose.Words.NS046
{
	// Token: 0x020003EF RID: 1007
	internal class c000397 : c0003a0
	{
		// Token: 0x060023EA RID: 9194 RVA: 0x000C1FAC File Offset: 0x000C01AC
		internal c000397(c000395 context) : base(context)
		{
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000C1FC0 File Offset: 0x000C01C0
		protected override bool ParseSingleToken(c000389 token)
		{
			string key;
			if ((key = token.m000a76()) != null)
			{
				if (c000341.f001283 == null)
				{
					c000341.f001283 = new Dictionary<string, int>(28)
					{
						{
							"\\tcelld",
							0
						},
						{
							"\\clmgf",
							1
						},
						{
							"\\clmrg",
							2
						},
						{
							"\\clvmgf",
							3
						},
						{
							"\\clvmrg",
							4
						},
						{
							"\\clFitText",
							5
						},
						{
							"\\clNoWrap",
							6
						},
						{
							"\\clbrdrl",
							7
						},
						{
							"\\clbrdrr",
							8
						},
						{
							"\\clbrdrt",
							9
						},
						{
							"\\clbrdrb",
							10
						},
						{
							"\\cldgll",
							11
						},
						{
							"\\cldglu",
							12
						},
						{
							"\\clpadt",
							13
						},
						{
							"\\clpadft",
							14
						},
						{
							"\\clpadr",
							15
						},
						{
							"\\clpadfr",
							16
						},
						{
							"\\clpadl",
							17
						},
						{
							"\\clpadfl",
							18
						},
						{
							"\\clpadb",
							19
						},
						{
							"\\clpadfb",
							20
						},
						{
							"\\clwWidth",
							21
						},
						{
							"\\clftsWidth",
							22
						},
						{
							"\\cellx",
							23
						},
						{
							"\\clshdng",
							24
						},
						{
							"\\clcbpat",
							25
						},
						{
							"\\clcfpat",
							26
						},
						{
							"\\clshdrawnil",
							27
						}
					};
				}
				int num;
				if (c000341.f001283.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						base.p000275.p000289.p00028a = this.p0000ba.p0005d3;
						this.m000abe();
						break;
					case 1:
						this.f000add.SetAttr(3040, CellMerge.First);
						break;
					case 2:
						this.f000add.SetAttr(3040, CellMerge.Previous);
						break;
					case 3:
						this.f000add.SetAttr(3030, CellMerge.First);
						break;
					case 4:
						this.f000add.SetAttr(3030, CellMerge.Previous);
						break;
					case 5:
						this.f000add.SetAttr(3190, true);
						break;
					case 6:
						this.f000add.SetAttr(3180, false);
						break;
					case 7:
						base.p000275.m000e87(this.f000add, 3120);
						break;
					case 8:
						base.p000275.m000e87(this.f000add, 3140);
						break;
					case 9:
						base.p000275.m000e87(this.f000add, 3110);
						break;
					case 10:
						base.p000275.m000e87(this.f000add, 3130);
						break;
					case 11:
						base.p000275.m000e87(this.f000add, 3160);
						break;
					case 12:
						base.p000275.m000e87(this.f000add, 3150);
						break;
					case 13:
						this.f001ed6 = token.m000a81();
						break;
					case 14:
						this.f001ed7 = (enum0001bb)token.m000a81();
						break;
					case 15:
						this.f001ed8 = token.m000a81();
						break;
					case 16:
						this.f001ed9 = (enum0001bb)token.m000a81();
						break;
					case 17:
						this.f001eda = token.m000a81();
						break;
					case 18:
						this.f001edb = (enum0001bb)token.m000a81();
						break;
					case 19:
						this.f001edc = token.m000a81();
						break;
					case 20:
						this.f001edd = (enum0001bb)token.m000a81();
						break;
					case 21:
						this.f001ede = token.m000a81();
						break;
					case 22:
						this.f001edf = (enum0001bb)token.m000a81();
						break;
					case 23:
						this.m001344(token);
						break;
					case 24:
						c000377.m000a62(this.p000218, token);
						break;
					case 25:
						c000377.m000a63(base.p000275, this.p000218, token);
						break;
					case 26:
						c000377.m000a64(base.p000275, this.p000218, token);
						break;
					case 27:
						this.f000add.SetAttr(3170, null);
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000C2450 File Offset: 0x000C0650
		protected override bool SearchInEnums(c000389 token)
		{
			object obj = c0003bb.m000b27(token.m000a76());
			if (obj != null)
			{
				this.f000add.SetAttr(3060, (CellVerticalAlignment)obj);
				return true;
			}
			obj = c0003bb.m000b29(token.m000a76());
			if (obj != null)
			{
				this.f000add.SetAttr(3050, (TextOrientation)obj);
				return true;
			}
			return false;
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000C24B8 File Offset: 0x000C06B8
		private void m001344(c000389 p0)
		{
			if (this.f001ed6 != 0)
			{
				this.f000add.SetAttr(3090, this.f001ed6);
			}
			if (this.f001ed8 != 0)
			{
				this.f000add.SetAttr(3100, this.f001ed8);
			}
			if (this.f001eda != 0)
			{
				this.f000add.SetAttr(3070, this.f001eda);
			}
			if (this.f001edc != 0)
			{
				this.f000add.SetAttr(3080, this.f001edc);
			}
			c000069 c = this.m001345();
			if (c.Count == 0)
			{
				this.f001ee0 = c000066.m0013f8(this.p0000ba, this.f000add);
				base.p000275.p000289.p00028a += this.f001ee0;
				this.p0000ba.p0005d3 = base.p000275.p000289.p00028a;
			}
			this.f000add.SetAttr(3020, c0001b8.m001087(this.f001ede, this.f001edf));
			this.f000add.SetAttr(3010, this.f001ee0 + p0.m000a81() - base.p000275.p000289.p00028a - this.p0000ba.p000268 * 2);
			base.p000275.p000289.p00028a = this.f001ee0 + p0.m000a81();
			c.Add(this.f000add);
			this.m000abe();
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000C2644 File Offset: 0x000C0844
		private void m000abe()
		{
			this.f000add = new c000068();
			this.f000add.SetAttr(3120, new Border());
			this.f000add.SetAttr(3140, new Border());
			this.f000add.SetAttr(3110, new Border());
			this.f000add.SetAttr(3130, new Border());
			this.f001ed6 = 0;
			this.f001ed7 = enum0001bb.f0000e3;
			this.f001ed8 = 0;
			this.f001ed9 = enum0001bb.f0000e3;
			this.f001eda = 0;
			this.f001edb = enum0001bb.f0000e3;
			this.f001edc = 0;
			this.f001edd = enum0001bb.f0000e3;
			this.f001ede = 0;
			this.f001edf = enum0001bb.f0000e3;
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000C26F8 File Offset: 0x000C08F8
		private c000069 m001345()
		{
			if (this.p0000ba.p0006b1 == null)
			{
				this.p0000ba.SetAttr(4122, new c000069());
			}
			return this.p0000ba.p0006b1;
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060023F0 RID: 9200 RVA: 0x000C2728 File Offset: 0x000C0928
		private c000066 p0000ba
		{
			get
			{
				return base.p000275.p000289.p0000ba;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x000C273C File Offset: 0x000C093C
		private Shading p000218
		{
			get
			{
				return c000377.m000a61(this.f000add, 3170);
			}
		}

		// Token: 0x04001E35 RID: 7733
		private c000068 f000add = new c000068();

		// Token: 0x04001E36 RID: 7734
		private int f001ed6;

		// Token: 0x04001E37 RID: 7735
		private enum0001bb f001ed7;

		// Token: 0x04001E38 RID: 7736
		private int f001ed8;

		// Token: 0x04001E39 RID: 7737
		private enum0001bb f001ed9;

		// Token: 0x04001E3A RID: 7738
		private int f001eda;

		// Token: 0x04001E3B RID: 7739
		private enum0001bb f001edb;

		// Token: 0x04001E3C RID: 7740
		private int f001edc;

		// Token: 0x04001E3D RID: 7741
		private enum0001bb f001edd;

		// Token: 0x04001E3E RID: 7742
		private int f001ede;

		// Token: 0x04001E3F RID: 7743
		private enum0001bb f001edf;

		// Token: 0x04001E40 RID: 7744
		private int f001ee0;
	}
}
