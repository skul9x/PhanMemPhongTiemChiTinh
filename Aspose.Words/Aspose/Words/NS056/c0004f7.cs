using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;
using Aspose.Words.NS048;
using Aspose.Words.Tables;

namespace Aspose.Words.NS056
{
	// Token: 0x02000480 RID: 1152
	internal class c0004f7
	{
		// Token: 0x06002982 RID: 10626 RVA: 0x000E86DC File Offset: 0x000E68DC
		internal c0004f7(c0004f0 context)
		{
			this.f000129 = context;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x000E86EC File Offset: 0x000E68EC
		internal void m000006(Cell p0)
		{
			c000068 p = p0.p000180;
			Border p2 = null;
			Border p3 = null;
			Border p4 = null;
			Border p5 = null;
			Border p6 = null;
			Border p7 = null;
			Shading p8 = null;
			int i = 0;
			while (i < p.p000006)
			{
				int num = p.m00006c(i);
				object obj = p.m00006b(i);
				int num2 = num;
				if (num2 <= 3100)
				{
					if (num2 <= 3050)
					{
						if (num2 <= 3020)
						{
							if (num2 != 3010)
							{
								if (num2 != 3020)
								{
									goto IL_33C;
								}
								this.p000277.m000a41("\\clwWidth", "\\clftsWidth", (c0001b8)obj);
							}
						}
						else if (num2 != 3030)
						{
							if (num2 != 3040)
							{
								if (num2 != 3050)
								{
									goto IL_33C;
								}
								this.p000277.m000cc3(c0003bb.m000b2a((TextOrientation)obj));
							}
							else
							{
								this.m000d25((CellMerge)obj);
							}
						}
						else
						{
							this.m000d26((CellMerge)obj);
						}
					}
					else if (num2 <= 3070)
					{
						if (num2 != 3060)
						{
							if (num2 != 3070)
							{
								goto IL_33C;
							}
							this.p000277.m000cc3("\\clpadl", (int)obj);
							this.p000277.m000cc3("\\clpadfl3");
						}
						else
						{
							this.p000277.m000cc3(c0003bb.m000b28((CellVerticalAlignment)obj));
						}
					}
					else if (num2 != 3080)
					{
						if (num2 != 3090)
						{
							if (num2 != 3100)
							{
								goto IL_33C;
							}
							this.p000277.m000cc3("\\clpadr", (int)obj);
							this.p000277.m000cc3("\\clpadfr3");
						}
						else
						{
							this.p000277.m000cc3("\\clpadt", (int)obj);
							this.p000277.m000cc3("\\clpadft3");
						}
					}
					else
					{
						this.p000277.m000cc3("\\clpadb", (int)obj);
						this.p000277.m000cc3("\\clpadfb3");
					}
				}
				else if (num2 <= 3150)
				{
					if (num2 <= 3120)
					{
						if (num2 != 3110)
						{
							if (num2 != 3120)
							{
								goto IL_33C;
							}
							p2 = (Border)obj;
						}
						else
						{
							p4 = (Border)obj;
						}
					}
					else if (num2 != 3130)
					{
						if (num2 != 3140)
						{
							if (num2 != 3150)
							{
								goto IL_33C;
							}
							p7 = (Border)obj;
						}
						else
						{
							p3 = (Border)obj;
						}
					}
					else
					{
						p5 = (Border)obj;
					}
				}
				else if (num2 <= 3170)
				{
					if (num2 != 3160)
					{
						if (num2 != 3170)
						{
							goto IL_33C;
						}
						p8 = (Shading)obj;
					}
					else
					{
						p6 = (Border)obj;
					}
				}
				else if (num2 != 3180)
				{
					if (num2 != 3190)
					{
						if (num2 != 10010)
						{
							goto IL_33C;
						}
					}
					else
					{
						this.p000277.m000cc4("\\clFitText", (bool)obj);
					}
				}
				else
				{
					this.p000277.m000cc4("\\clNoWrap", !(bool)obj);
				}
				IL_342:
				i++;
				continue;
				IL_33C:
				bool flag = c0004f7.f00000d;
				goto IL_342;
			}
			this.m000a3f(p2, p0, 3120, "\\clbrdrl");
			this.m000a3f(p3, p0, 3140, "\\clbrdrr");
			this.m000a3f(p4, p0, 3110, "\\clbrdrt");
			this.m000a3f(p5, p0, 3130, "\\clbrdrb");
			this.m000a3f(p6, p0, 3160, "\\cldgll");
			this.m000a3f(p7, p0, 3150, "\\cldglu");
			this.m000d27(p8, p0);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x000E8AC8 File Offset: 0x000E6CC8
		private void m000d25(CellMerge p0)
		{
			switch (p0)
			{
			case CellMerge.None:
				break;
			case CellMerge.First:
				this.p000277.m000cc3("\\clmgf");
				return;
			case CellMerge.Previous:
				this.p000277.m000cc3("\\clmrg");
				break;
			default:
				return;
			}
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x000E8B0C File Offset: 0x000E6D0C
		private void m000d26(CellMerge p0)
		{
			switch (p0)
			{
			case CellMerge.None:
				break;
			case CellMerge.First:
				this.p000277.m000cc3("\\clvmgf");
				return;
			case CellMerge.Previous:
				this.p000277.m000cc3("\\clvmrg");
				break;
			default:
				return;
			}
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000E8B50 File Offset: 0x000E6D50
		private void m000a3f(Border p0, i0001ab p1, int p2, string p3)
		{
			if (p0 == null || p0.p0002cc)
			{
				p0 = (Border)p1.m0005b6(p2);
			}
			if (!p0.IsVisible && this.f000129.p00001f.SaveOptions.RtfExportCompactSize)
			{
				return;
			}
			this.p000277.m000cc3(p3);
			if (p0.IsVisible)
			{
				c0004e9.m000cef(this.f000129, p0);
				return;
			}
			this.p000277.m000cc3("\\brdrnone");
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000E8BC8 File Offset: 0x000E6DC8
		private void m000d27(Shading p0, i0001ab p1)
		{
			if (p0 == null || p0.p0002cc)
			{
				p0 = (Shading)p1.m0005b6(3170);
			}
			if (p0.p000235)
			{
				c0004ea.m000006(this.f000129, p0, "\\clshdng", "\\clcbpat", "\\clcfpat", c0003bb.m000ae4(p0.Texture));
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002988 RID: 10632 RVA: 0x000E8C20 File Offset: 0x000E6E20
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x04002176 RID: 8566
		private c0004f0 f000129;

		// Token: 0x04002177 RID: 8567
		internal static bool f00000d;
	}
}
