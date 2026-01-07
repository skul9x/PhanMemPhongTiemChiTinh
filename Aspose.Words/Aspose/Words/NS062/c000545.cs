using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004CE RID: 1230
	internal class c000545
	{
		// Token: 0x06002CE2 RID: 11490 RVA: 0x00101714 File Offset: 0x000FF914
		internal c000545(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x00101724 File Offset: 0x000FF924
		internal void m000006(c000539 p0, Shape p1)
		{
			this.f00199c = new c000546();
			this.m000e3f(p0, p1);
			this.m000006(p1.IsInline);
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x00101748 File Offset: 0x000FF948
		internal void m000006(c000539 p0, Paragraph p1)
		{
			this.f00199c = new c000546();
			this.m000e3f(p1);
			this.m000006(false);
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x00101764 File Offset: 0x000FF964
		internal void m000006(bool p0)
		{
			if (this.f00199c.f000128 <= 0)
			{
				return;
			}
			c00053c p = this.f0000c2.p000277;
			p.m000708("style:graphic-properties");
			p.m000a3a("draw:marker-start-width", this.f00199c.f0019ac);
			p.m000a3a("draw:marker-end-width", this.f00199c.f0019ad);
			p.m000a3a("draw:marker-start", this.f00199c.f0019ae);
			p.m000a3a("draw:marker-end", this.f00199c.f0019af);
			p.m000a3a("draw:stroke", this.f00199c.f0019b0);
			p.m000a3a("draw:stroke-dash", this.f00199c.f0019b1);
			p.m000a3a("svg:stroke-width", this.f00199c.f0019b3);
			p.m000a3a("svg:stroke-color", this.f00199c.f0019b2);
			p.m000a3a("svg:stroke-opacity", this.f00199c.f0019b4);
			p.m000a3a("draw:fill-color", this.f00199c.f0007ab);
			p.m000a3a("draw:fill", this.f00199c.f000d75 ? this.f00199c.f001189 : "none");
			p.m000a3a("draw:opacity", this.f00199c.f0019b5);
			p.m000a3a("style:background-transparency", this.f00199c.f0019b6);
			p.m000a3a("draw:shadow-color", this.f00199c.f000da3);
			p.m000a3a("draw:shadow", this.f00199c.f000a3d);
			p.m000a3a("draw:shadow-opacity", this.f00199c.f000da6);
			p.m000a3a("draw:shadow-offset-x", this.f00199c.f000da7);
			p.m000a3a("draw:shadow-offset-y", this.f00199c.f000da8);
			p.m000a3a("fo:background-color", (this.f00199c.f00198d == null) ? this.f00199c.f0007ab : this.f00199c.f00198d);
			p.m000a3a("draw:luminance", this.f00199c.f00199f);
			p.m000a3a("draw:contrast", this.f00199c.f00199e);
			p.m000a3a("draw:color-mode", this.f00199c.f0019a0);
			this.f00199c.f00199d.m000006(p);
			if (!p0)
			{
				p.m000a3a("style:horizontal-pos", this.f00199c.f0019a3);
				p.m000a3a("style:horizontal-rel", this.f00199c.f0019a4);
				p.m000a3a("style:vertical-pos", this.f00199c.f0019a1);
				p.m000a3a("style:vertical-rel", this.f00199c.f0019a2);
			}
			p.m000a3a("fo:clip", this.f00199c.f0019a9);
			p.m000a3a("style:flow-with-text", this.f00199c.f0019aa);
			p.m000a3a("style:wrap", this.f00199c.f000f33);
			p.m000a3a("style:run-through", this.f00199c.f0019ab);
			p.m000709();
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x00101A74 File Offset: 0x000FFC74
		private void m000e3f(Paragraph p0)
		{
			c00028a p00017d = p0.p00017d;
			int i = 0;
			while (i < p00017d.p000006)
			{
				int num = p00017d.m00006c(i);
				object obj = p00017d.m00006b(i);
				this.f00199c.f000128++;
				int num2 = num;
				if (num2 <= 1320)
				{
					if (num2 != 1290)
					{
						if (num2 != 1300)
						{
							if (num2 != 1320)
							{
								goto IL_1C6;
							}
							this.f00199c.f0019a4 = c000159.m00044d((RelativeHorizontalPosition)obj);
						}
						else
						{
							VerticalAlignment verticalAlignment = (VerticalAlignment)obj;
							this.f00199c.f0019a1 = c000159.m000449(verticalAlignment);
							if (verticalAlignment != VerticalAlignment.Outside)
							{
								this.f00199c.f0019aa = "true";
							}
						}
					}
					else
					{
						this.f00199c.f0019a3 = c000159.m00044f((HorizontalAlignment)obj);
					}
				}
				else if (num2 <= 1340)
				{
					if (num2 != 1330)
					{
						if (num2 != 1340)
						{
							goto IL_1C6;
						}
						this.f00199c.f000e69 = (WrapType)obj;
					}
					else
					{
						this.f00199c.f0019a2 = c000159.m000447((RelativeVerticalPosition)obj);
					}
				}
				else if (num2 != 1490)
				{
					if (num2 != 1500)
					{
						goto IL_1C6;
					}
					this.f00199c.f00199d.f000e70.f000c82 = c000158.m000407((double)((int)obj));
					this.f00199c.f00199d.f000e72.f000c82 = c000158.m000407((double)((int)obj));
				}
				else
				{
					this.f00199c.f00199d.f000e6f.f000c82 = c000158.m000407((double)((int)obj));
					this.f00199c.f00199d.f000e71.f000c82 = c000158.m000407((double)((int)obj));
				}
				IL_1D9:
				i++;
				continue;
				IL_1C6:
				this.f00199c.f000128--;
				goto IL_1D9;
			}
			if (this.f00199c.f0019a1 == null)
			{
				this.f00199c.f0019a1 = "from-top";
				this.f00199c.f000128++;
			}
			if (this.f00199c.f0019a3 == null)
			{
				this.f00199c.f0019a3 = "from-left";
				this.f00199c.f000128++;
			}
			this.f00199c.f000f33 = c000159.m00043e(this.f00199c.f000e69, this.f00199c.f000e6a);
			if (this.f00199c.f000f33 != null)
			{
				this.f00199c.f000128++;
			}
			if (this.f00199c.f0019aa == null)
			{
				this.f00199c.f0019aa = "false";
				this.f00199c.f000128++;
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x00101D40 File Offset: 0x000FFF40
		private void m000e3f(c000539 p0, Shape p1)
		{
			c0001be p00027b = p1.p00027b;
			c000157 c = null;
			ArrowWidth p2 = ArrowWidth.Medium;
			ArrowWidth p3 = ArrowWidth.Medium;
			string p0000ce = null;
			this.f00199c.f000d75 = true;
			int i = 0;
			while (i < p00027b.p000006)
			{
				int num = p00027b.m00006c(i);
				object obj = p00027b.m00006b(i);
				this.f00199c.f000128++;
				int num2 = num;
				if (num2 <= 471)
				{
					if (num2 <= 387)
					{
						switch (num2)
						{
						case 256:
							this.f00199c.f0019a7 = c00026e.m000811((int)obj);
							break;
						case 257:
							this.f00199c.f0019a8 = c00026e.m000811((int)obj);
							break;
						case 258:
							this.f00199c.f0019a5 = c00026e.m000811((int)obj);
							break;
						case 259:
							this.f00199c.f0019a6 = c00026e.m000811((int)obj);
							break;
						case 260:
						case 261:
						case 262:
						case 263:
							goto IL_909;
						case 264:
							this.f00199c.f00199e = c000158.m0003fc((int)obj);
							break;
						case 265:
							this.f00199c.f00199f = c000158.m0003fd((int)obj);
							break;
						default:
							switch (num2)
							{
							case 317:
								if ((bool)obj)
								{
									this.f00199c.f0019a0 = "greyscale";
								}
								else
								{
									this.f00199c.f000128--;
								}
								break;
							case 318:
								if ((bool)obj)
								{
									this.f00199c.f0019a0 = "mono";
								}
								else
								{
									this.f00199c.f000128--;
								}
								break;
							default:
								switch (num2)
								{
								case 384:
									this.f00199c.f001189 = c000159.m000436((enum0001a9)obj);
									break;
								case 385:
									this.f00199c.f0007ab = c000158.m000420((Color)obj);
									break;
								case 386:
									this.f00199c.f0019b5 = c000158.m000424((int)obj);
									this.f00199c.f0019b6 = c000158.m000425((int)obj);
									break;
								case 387:
								{
									Color color = (Color)obj;
									if (color != Color.FromArgb(255, 0, 0, 0))
									{
										this.f00199c.f00198d = c000158.m000420(color);
									}
									break;
								}
								default:
									goto IL_909;
								}
								break;
							}
							break;
						}
					}
					else if (num2 != 443)
					{
						switch (num2)
						{
						case 448:
						{
							string text = c000158.m000420((Color)obj);
							string f000a = c0001c3.m00064e(text) ? string.Format("{0} {1}", text, "0.088cm solid") : "0.088cm solid";
							this.f00199c.f00199d.f000e6f.f000a23 = f000a;
							this.f00199c.f00199d.f000e71.f000a23 = f000a;
							this.f00199c.f00199d.f000e70.f000a23 = f000a;
							this.f00199c.f00199d.f000e72.f000a23 = f000a;
							this.f00199c.f0019b2 = text;
							break;
						}
						case 449:
							this.f00199c.f0019b4 = c000158.m000424((int)obj);
							break;
						default:
							switch (num2)
							{
							case 459:
								this.f00199c.f0019b3 = c000158.m000411((int)obj);
								break;
							case 460:
							case 461:
							case 463:
							case 467:
							case 469:
							case 470:
								goto IL_909;
							case 462:
							{
								DashStyle dashStyle = (DashStyle)obj;
								if (dashStyle != DashStyle.Solid && dashStyle != DashStyle.Solid)
								{
									c = c000159.m00042e(p1);
									this.f00199c.f0019b1 = c.p0000a1;
									this.f00199c.f0019b0 = "dash";
								}
								else
								{
									this.f00199c.f0019b0 = "solid";
								}
								break;
							}
							case 464:
							{
								c000155 c2 = c000158.m000416(p1, (ArrowType)obj, true);
								if (p0.p0003d3.get_p000013(c2.p0000a1, null, false, false) == null)
								{
									p0.p0003d3.m000063(c2, false, false);
								}
								this.f00199c.f0019ae = c2.p0000a1;
								break;
							}
							case 465:
							{
								c000155 c3 = c000158.m000416(p1, (ArrowType)obj, false);
								if (p0.p0003d3.get_p000013(c3.p0000a1, null, false, false) == null)
								{
									p0.p0003d3.m000063(c3, false, false);
								}
								this.f00199c.f0019af = c3.p0000a1;
								break;
							}
							case 466:
								p2 = (ArrowWidth)obj;
								break;
							case 468:
								p3 = (ArrowWidth)obj;
								break;
							case 471:
								p0000ce = (((EndCap)p1.p00027b.m0006ed(471) == EndCap.Round) ? "round" : "rect");
								break;
							default:
								goto IL_909;
							}
							break;
						}
					}
					else
					{
						this.f00199c.f000d75 = (bool)obj;
					}
				}
				else if (num2 <= 574)
				{
					if (num2 != 508)
					{
						switch (num2)
						{
						case 513:
							this.f00199c.f000da3 = c000158.m000420((Color)obj);
							break;
						case 514:
						case 515:
							goto IL_909;
						case 516:
							this.f00199c.f000da6 = c000158.m000424((int)obj);
							break;
						case 517:
							this.f00199c.f000da7 = c000158.m000411((int)obj);
							break;
						case 518:
							this.f00199c.f000da8 = c000158.m000411((int)obj);
							break;
						default:
							if (num2 != 574)
							{
								goto IL_909;
							}
							this.f00199c.f000a3d = (((bool)obj) ? "visible" : "hidden");
							break;
						}
					}
					else if (!(bool)obj)
					{
						this.f00199c.f0019b0 = "none";
					}
					else
					{
						this.f00199c.f000128--;
					}
				}
				else if (num2 <= 954)
				{
					switch (num2)
					{
					case 900:
						this.m000e40(this.f00199c.f00199d.f000e70, obj);
						break;
					case 901:
						this.m000e40(this.f00199c.f00199d.f000e6f, obj);
						break;
					case 902:
						this.m000e40(this.f00199c.f00199d.f000e72, obj);
						break;
					case 903:
						this.m000e40(this.f00199c.f00199d.f000e71, obj);
						break;
					case 904:
					case 905:
					case 906:
					case 907:
					case 908:
					case 909:
					case 910:
						goto IL_909;
					case 911:
						this.f00199c.f0019a3 = c000159.m00044f((HorizontalAlignment)obj);
						break;
					case 912:
						this.f00199c.f0019a4 = c000159.m00044d((RelativeHorizontalPosition)obj);
						break;
					case 913:
					{
						VerticalAlignment p4 = (VerticalAlignment)obj;
						this.f00199c.f0019a1 = c000159.m000449(p4);
						break;
					}
					case 914:
						this.f00199c.f0019a2 = c000159.m000447((RelativeVerticalPosition)obj);
						break;
					default:
						if (num2 != 954)
						{
							goto IL_909;
						}
						this.f00199c.f0019ab = (((bool)obj) ? "background" : "foreground");
						break;
					}
				}
				else
				{
					switch (num2)
					{
					case 4097:
						this.f00199c.f000e69 = (WrapType)obj;
						break;
					case 4098:
						this.f00199c.f000e6a = (WrapSide)obj;
						break;
					default:
						switch (num2)
						{
						case 4106:
							if (!this.f00199c.f00199d.m0001af((Border)obj, 0, this.f00199c.f00199d.f000e6f))
							{
								this.f00199c.f000128--;
							}
							break;
						case 4107:
							if (!this.f00199c.f00199d.m0001af((Border)obj, 0, this.f00199c.f00199d.f000e70))
							{
								this.f00199c.f000128--;
							}
							break;
						case 4108:
							if (!this.f00199c.f00199d.m0001af((Border)obj, 0, this.f00199c.f00199d.f000e71))
							{
								this.f00199c.f000128--;
							}
							break;
						case 4109:
							if (!this.f00199c.f00199d.m0001af((Border)obj, 0, this.f00199c.f00199d.f000e72))
							{
								this.f00199c.f000128--;
							}
							break;
						default:
							goto IL_909;
						}
						break;
					}
				}
				IL_91C:
				i++;
				continue;
				IL_909:
				this.f00199c.f000128--;
				goto IL_91C;
			}
			this.f00199c.f0019ac = c000545.m000e41(p00027b, p2, true);
			this.f00199c.f0019ad = c000545.m000e41(p00027b, p3, true);
			if (c != null)
			{
				c.p0000ce = p0000ce;
				if (p0.p0003d2.get_p000013(c.p0000a1, null, false, false) == null)
				{
					p0.p0003d2.m000063(c, false, false);
				}
			}
			if (p1.IsTopLevel && (this.f00199c.f0019a5 != 0.0 || this.f00199c.f0019a6 != 0.0 || this.f00199c.f0019a7 != 0.0 || this.f00199c.f0019a8 != 0.0))
			{
				this.f00199c.f0019a9 = string.Format("rect({0} {1} {2} {3})", new object[]
				{
					c000158.m000407(this.f00199c.f0019a6 * p1.Width),
					c000158.m000407(this.f00199c.f0019a7 * p1.Height),
					c000158.m000407(this.f00199c.f0019a8 * p1.Height),
					c000158.m000407(this.f00199c.f0019a5 * p1.Width)
				});
				this.f00199c.f000128++;
			}
			if (this.f00199c.f0019a1 == null)
			{
				this.f00199c.f0019a1 = "from-top";
				this.f00199c.f000128++;
			}
			if (this.f00199c.f0019a3 == null)
			{
				this.f00199c.f0019a3 = "from-left";
				this.f00199c.f000128++;
			}
			this.f00199c.f000f33 = c000159.m00043e(this.f00199c.f000e69, this.f00199c.f000e6a);
			if (this.f00199c.f000f33 != null)
			{
				this.f00199c.f000128++;
			}
			if (this.f00199c.f0019aa == null)
			{
				this.f00199c.f0019aa = "false";
				this.f00199c.f000128++;
			}
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x001028AC File Offset: 0x00100AAC
		private void m000e40(c000548 p0, object p1)
		{
			int num = (int)p1;
			if (num == 0)
			{
				this.f00199c.f000128--;
				return;
			}
			p0.f000c82 = c000158.m000407(c00026e.m00080d(num));
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x001028E8 File Offset: 0x00100AE8
		private static string m000e41(c0001be p0, ArrowWidth p1, bool p2)
		{
			int p3 = p2 ? 464 : 465;
			if (!p0.m000066(p3))
			{
				return null;
			}
			ArrowType p4 = (ArrowType)p0.m0006ed(p3);
			if (p1 == ArrowWidth.Wide)
			{
				return c000545.m000e41(p4, "741", "617");
			}
			if (p1 == ArrowWidth.Medium)
			{
				return c000545.m000e41(p4, "556", "37");
			}
			return c000545.m000e41(p4, "432", "247");
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x00102958 File Offset: 0x00100B58
		private static string m000e41(ArrowType p0, string p1, string p2)
		{
			string arg = (p0 == ArrowType.Open) ? p1 : p2;
			return string.Format("0.{0}cm", arg);
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06002CEB RID: 11499 RVA: 0x0010297C File Offset: 0x00100B7C
		// (set) Token: 0x06002CEC RID: 11500 RVA: 0x00102984 File Offset: 0x00100B84
		internal c000546 p0003d6
		{
			get
			{
				return this.f00199c;
			}
			set
			{
				this.f00199c = value;
			}
		}

		// Token: 0x0400243E RID: 9278
		private c000546 f00199c;

		// Token: 0x0400243F RID: 9279
		private readonly c000539 f0000c2;
	}
}
