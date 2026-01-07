using System;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000470 RID: 1136
	internal class c0004e7
	{
		// Token: 0x060028C2 RID: 10434 RVA: 0x000E0350 File Offset: 0x000DE550
		internal c0004e7(c0004f0 context)
		{
			this.f000129 = context;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x000E0360 File Offset: 0x000DE560
		internal void m000006(c0001e0 p0)
		{
			this.p000277.m000cc3("\\sectd");
			this.f00177c = false;
			this.f00177d = 0;
			this.f001457 = false;
			int i = 0;
			while (i < p0.p000006)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 2220)
				{
					if (num2 <= 2110)
					{
						if (num2 <= 2050)
						{
							if (num2 <= 2020)
							{
								if (num2 != 2010)
								{
									if (num2 != 2020)
									{
										goto IL_784;
									}
									this.p000277.m000cc3(c0003c4.m000b6c((enum0001d6)obj));
								}
								else
								{
									this.p000277.m000cc3(c0003c4.m000b68((NumberStyle)obj));
								}
							}
							else if (num2 != 2030)
							{
								if (num2 != 2040)
								{
									if (num2 != 2050)
									{
										goto IL_784;
									}
									this.p000277.m000cc4("\\pgnrestart", (bool)obj);
								}
								else
								{
									this.p000277.m000cc4("\\titlepg", (bool)obj);
								}
							}
							else
							{
								this.p000277.m000cc3(c0003c4.m000b64((SectionStart)obj));
							}
						}
						else if (num2 <= 2080)
						{
							if (num2 != 2060)
							{
								if (num2 != 2070)
								{
									if (num2 != 2080)
									{
										goto IL_784;
									}
									this.p000277.m000cc3("\\binsxn", Convert.ToInt32(obj));
								}
								else
								{
									this.p000277.m000cc3("\\binfsxn", Convert.ToInt32(obj));
								}
							}
							else
							{
								this.p000277.m000cc4("\\linebetcol", (bool)obj);
							}
						}
						else if (num2 != 2090)
						{
							if (num2 != 2100)
							{
								if (num2 != 2110)
								{
									goto IL_784;
								}
								this.p000277.m000cc3(c0003c4.m000b66((LineNumberRestartMode)obj));
							}
							else
							{
								this.p000277.m000cc4("\\endnhere", !(bool)obj);
							}
						}
						else
						{
							this.p000277.m000cc3("\\psz", (int)obj);
						}
					}
					else if (num2 <= 2160)
					{
						if (num2 <= 2130)
						{
							if (num2 != 2120)
							{
								if (num2 != 2130)
								{
									goto IL_784;
								}
								this.p000277.m000cc3("\\pgbrdrt");
								c0004e9.m000006(this.f000129, (Border)obj);
							}
							else
							{
								this.p000277.m000cc3("\\linemod", (int)obj);
							}
						}
						else if (num2 != 2140)
						{
							if (num2 != 2150)
							{
								if (num2 != 2160)
								{
									goto IL_784;
								}
								this.p000277.m000cc3("\\pgbrdrr");
								c0004e9.m000006(this.f000129, (Border)obj);
							}
							else
							{
								this.p000277.m000cc3("\\pgbrdrb");
								c0004e9.m000006(this.f000129, (Border)obj);
							}
						}
						else
						{
							this.p000277.m000cc3("\\pgbrdrl");
							c0004e9.m000006(this.f000129, (Border)obj);
						}
					}
					else if (num2 <= 2190)
					{
						if (num2 != 2170)
						{
							if (num2 != 2180)
							{
								if (num2 != 2190)
								{
									goto IL_784;
								}
								this.p000277.m000cc3("\\pgnhn", (int)obj);
							}
							else
							{
								this.p000277.m000cc3("\\linestarts", (int)obj);
							}
						}
						else
						{
							this.p000277.m000cc3("\\sectlinegrid", (int)obj);
						}
					}
					else if (num2 != 2200)
					{
						if (num2 != 2210)
						{
							if (num2 != 2220)
							{
								goto IL_784;
							}
							this.m000cd5((PageBorderAppliesTo)obj);
						}
						else
						{
							this.p000277.m000cc4("\\lndscpsxn", (Orientation)obj == Orientation.Landscape);
						}
					}
					else
					{
						this.p000277.m000cc3("\\pgnstarts", (int)obj, 1);
					}
				}
				else if (num2 <= 2330)
				{
					if (num2 <= 2270)
					{
						if (num2 <= 2240)
						{
							if (num2 != 2230)
							{
								if (num2 != 2240)
								{
									goto IL_784;
								}
								if ((PageBorderDistanceFrom)obj == PageBorderDistanceFrom.PageEdge)
								{
									this.f00177d |= 32;
								}
							}
							else if (!(bool)obj)
							{
								this.f00177d |= 8;
							}
						}
						else if (num2 != 2250)
						{
							if (num2 != 2260)
							{
								if (num2 != 2270)
								{
									goto IL_784;
								}
								this.p000277.m000cc3("\\pghsxn", (int)obj);
							}
							else
							{
								this.p000277.m000cc3("\\pgwsxn", (int)obj);
							}
						}
					}
					else if (num2 <= 2300)
					{
						if (num2 != 2280)
						{
							if (num2 != 2290)
							{
								if (num2 != 2300)
								{
									goto IL_784;
								}
								this.p000277.m000cc3("\\margtsxn", (int)obj);
							}
							else
							{
								this.p000277.m000cc3("\\margrsxn", (int)obj);
							}
						}
						else
						{
							this.p000277.m000cc3("\\marglsxn", (int)obj);
						}
					}
					else
					{
						switch (num2)
						{
						case 2310:
							this.p000277.m000cc3("\\margbsxn", (int)obj);
							break;
						case 2311:
							goto IL_784;
						case 2312:
							this.p000277.m000cc3("\\guttersxn", (int)obj);
							break;
						default:
							if (num2 != 2320)
							{
								if (num2 != 2330)
								{
									goto IL_784;
								}
								this.p000277.m000cc3("\\footery", (int)obj);
							}
							else
							{
								this.p000277.m000cc3("\\headery", (int)obj);
							}
							break;
						}
					}
				}
				else if (num2 <= 2380)
				{
					if (num2 <= 2350)
					{
						if (num2 != 2340)
						{
							if (num2 != 2350)
							{
								goto IL_784;
							}
							this.p000277.m000cc3("\\cols", (int)obj);
						}
						else
						{
							this.p000277.m000cc3(c0003c4.m000b6a((PageVerticalAlignment)obj));
						}
					}
					else if (num2 != 2360)
					{
						if (num2 != 2370)
						{
							if (num2 != 2380)
							{
								goto IL_784;
							}
							this.m000cd7((c0001df)obj);
						}
						else
						{
							this.p000277.m000cc3("\\colsx", (int)obj);
						}
					}
					else
					{
						this.f00177c = (bool)obj;
					}
				}
				else if (num2 <= 2410)
				{
					if (num2 != 2390)
					{
						if (num2 != 2400)
						{
							if (num2 != 2410)
							{
								goto IL_784;
							}
							this.p000277.m000cc4("\\rtlgutter", (bool)obj);
						}
						else
						{
							this.p000277.m000cc3("\\linex", (int)obj);
						}
					}
					else
					{
						this.p000277.m000cc4("\\sectunlocked", (bool)obj);
					}
				}
				else if (num2 != 2440)
				{
					if (num2 != 2450)
					{
						if (num2 != 10010)
						{
							goto IL_784;
						}
					}
					else
					{
						this.f001457 = (bool)obj;
					}
				}
				else
				{
					this.p000277.m000cc3("\\stextflow", (int)((enum0001ca)obj));
				}
				IL_78A:
				i++;
				continue;
				IL_784:
				bool flag = c0004e7.f00000d;
				goto IL_78A;
			}
			this.m000cd8(p0);
			this.m000cd6();
			this.p000277.m000cc3("\\sectdefaultcl");
			this.p000277.m000cc3("\\pgbrdropt", this.f00177d, 0);
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x000E0B3C File Offset: 0x000DED3C
		private void m000cd5(PageBorderAppliesTo p0)
		{
			switch (p0)
			{
			case PageBorderAppliesTo.FirstPage:
				this.f00177d |= 1;
				return;
			case PageBorderAppliesTo.OtherPages:
				this.f00177d |= 2;
				return;
			default:
				return;
			}
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x000E0B7C File Offset: 0x000DED7C
		private void m000cd6()
		{
			if (!this.f000129.p00001f.SaveOptions.RtfExportCompactSize)
			{
				this.p000277.m000cc3(this.f001457 ? "\\rtlsect" : "\\ltrsect");
			}
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x000E0BB4 File Offset: 0x000DEDB4
		private void m000cd7(c0001df p0)
		{
			if (this.f00177c)
			{
				return;
			}
			for (int i = 0; i < p0.p000006; i++)
			{
				this.p000277.m000cc3("\\colno", i + 1);
				this.p000277.m000cc3("\\colw", p0.get_p000013(i).p00034c);
				this.p000277.m000cc3("\\colsr", p0.get_p000013(i).p00034d);
			}
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x000E0C28 File Offset: 0x000DEE28
		private void m000cd8(c0001e0 p0)
		{
			this.p000277.m000cc3(c0003c4.m000b56(p0.m0006ed(2500)));
			object obj = p0.m0006ed(2520);
			if (obj != null)
			{
				this.p000277.m000cc3("\\sftnstart", (int)obj, 1);
			}
			object obj2 = p0.m0006ed(2620);
			if (obj2 != null)
			{
				this.p000277.m000cc3("\\saftnstart", (int)obj2, 1);
			}
			this.p000277.m000cc3(c0003c4.m000b5a(p0.m0006ed(2510)));
			this.p000277.m000cc3(c0003c4.m000b5c(p0.m0006ed(2610)));
			this.p000277.m000cc3(c0003c4.m000b5e(p0.m0006ed(2530)));
			this.p000277.m000cc3(c0003c4.m000b60(p0.m0006ed(2630)));
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x000E0D08 File Offset: 0x000DEF08
		private void m000cd9(c0001e0 p0, c0001d1 p1)
		{
			if (!p0.p000576)
			{
				return;
			}
			c00026c p2 = p0.p000577;
			c0004e6 p3 = this.f000129.p000277;
			p3.m000cc3("\\srauth", this.f000129.p00038d.m000063(p2.p0000a8));
			p3.m000cc3("\\srdate", c0003a8.m000019(p2.p0003a1));
			p3.m000cc7("\\oldsprops");
			this.m000006((c0001e0)p2.p0005ca);
			p3.m000cc8();
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x060028C9 RID: 10441 RVA: 0x000E0D8C File Offset: 0x000DEF8C
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x04002129 RID: 8489
		private readonly c0004f0 f000129;

		// Token: 0x0400212A RID: 8490
		private bool f00177c;

		// Token: 0x0400212B RID: 8491
		private int f00177d;

		// Token: 0x0400212C RID: 8492
		private bool f001457;

		// Token: 0x0400212D RID: 8493
		internal static bool f00000d;
	}
}
