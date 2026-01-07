using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004CA RID: 1226
	internal class c000541
	{
		// Token: 0x06002C9F RID: 11423 RVA: 0x000FF124 File Offset: 0x000FD324
		internal c000541(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x000FF134 File Offset: 0x000FD334
		internal void m000006(i0001ff p0, c0001fe p1)
		{
			this.m000006(p0, p1, false);
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x000FF140 File Offset: 0x000FD340
		internal void m000006(i0001ff p0, c0001fe p1, bool p2)
		{
			this.m000e15(p0, p1, p2);
			if (this.f00196a.f000128 > 0)
			{
				this.m000e14(p0, p1, p2);
			}
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000FF164 File Offset: 0x000FD364
		internal void m000e14(i0001ff p0, c0001fe p1)
		{
			this.m000e14(p0, p1, false);
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x000FF170 File Offset: 0x000FD370
		internal void m000e14(i0001ff p0, c0001fe p1, bool p2)
		{
			c00053c p3 = this.f0000c2.p000277;
			p3.m000708("style:text-properties");
			p3.m000a3a("fo:letter-spacing", this.f00196a.f001994);
			p3.m000a3a("style:text-scale", this.f00196a.f001993);
			p3.m000a3a("style:text-blinking", this.f00196a.f001992);
			p3.m000a3a("text:display", this.f00196a.f001991);
			p3.m000a3a("fo:text-shadow", this.f00196a.f00198f);
			p3.m000a3a("style:font-relief", this.f00196a.f001990);
			p3.m000a3a("style:text-outline", this.f00196a.f00198e);
			p3.m000a3a("style:use-window-font-color", this.f00196a.f001995);
			p3.m000a3a("fo:background-color", this.f00196a.f00198d);
			p3.m000a3a("style:text-position", this.f00196a.f00198c);
			p3.m000a3a("style:text-line-through-type", this.f00196a.f00198b);
			p3.m000a3a("style:text-line-through-style", this.f00196a.f00198a);
			p3.m000a3a("fo:text-transform", this.f00196a.f001989);
			p3.m000a3a("fo:font-variant", this.f00196a.f001988);
			p3.m000a3a("fo:font-style", this.f00196a.f001985);
			p3.m000a3a("style:font-style-asian", this.f00196a.f001986);
			p3.m000a3a("style:font-style-complex", this.f00196a.f001987);
			p3.m000a3a("fo:color", this.f00196a.f0008dd);
			p3.m000a3a("style:font-name", this.f00196a.f00196b);
			p3.m000a3a("fo:font-size", this.f00196a.f00196e);
			p3.m000a3a("style:font-name-asian", this.f00196a.f00196d);
			p3.m000a3a("style:font-size-asian", this.f00196a.f001970);
			p3.m000a3a("style:font-name-complex", this.f00196a.f00196c);
			p3.m000a3a("style:font-size-complex", this.f00196a.f00196f);
			p3.m000a3a("fo:language", this.f00196a.f001722);
			p3.m000a3a("fo:language-asian", this.f00196a.f001971);
			p3.m000a3a("fo:language-complex", this.f00196a.f001972);
			p3.m000a3a("fo:country", this.f00196a.f001979);
			p3.m000a3a("fo:country-asian", this.f00196a.f00197a);
			p3.m000a3a("fo:country-complex", this.f00196a.f00197b);
			p3.m000a3a("fo:font-weight", this.f00196a.f001981);
			p3.m000a3a("style:font-weight-asian", this.f00196a.f001982);
			p3.m000a3a("style:font-weight-complex", this.f00196a.f001983);
			p3.m000a3a("style:text-rotation-angle", this.f00196a.f001984);
			p3.m000a3a("style:text-underline-style", this.f00196a.f00197c);
			if (this.f00196a.f00197c != "none" && this.f00196a.f00197c != null)
			{
				p3.m000a3a("style:text-underline-type", this.f00196a.f00197d);
				p3.m000a3a("style:text-underline-width", this.f00196a.f00197f);
				p3.m000a3a("style:text-underline-mode", this.f00196a.f00197e);
				if (this.f00196a.f0008dd == this.f00196a.f001980 || this.f00196a.f001980 == null)
				{
					p3.m000a3a("style:text-underline-color", "font-color");
				}
				else
				{
					p3.m000a3a("style:text-underline-color", this.f00196a.f001980);
				}
			}
			if (p2)
			{
				if (this.f0000c2.p00001f.p000619.f0009c1)
				{
					p3.m000a3a("fo:hyphenate", this.f0000c2.p00001f.p000619.f0009c1.ToString().ToLower());
				}
			}
			else
			{
				p3.m000a3a("fo:hyphenate", this.f00196a.f001996);
			}
			p3.m000a3a("fo:hyphenation-remain-char-count", this.f00196a.f001997);
			p3.m000a3a("fo:hyphenation-push-char-count", this.f00196a.f001998);
			p3.m000709();
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x000FF5E4 File Offset: 0x000FD7E4
		internal bool m000e15(i0001ff p0, c0001fe p1)
		{
			return this.m000e15(p0, p1, false);
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x000FF5F0 File Offset: 0x000FD7F0
		internal bool m000e15(i0001ff p0, c0001fe p1, bool p2)
		{
			this.f00196a = new c000542();
			this.m000e16(p0, p1, p2);
			if (this.f00196a.f000127 != null)
			{
				this.m000e16(p0, this.f00196a.f000127.p0005ca, p2);
			}
			return this.f00196a.f000128 > 0;
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000FF644 File Offset: 0x000FD844
		private void m000e16(i0001ff p0, c00009f p1, bool p2)
		{
			bool flag = p0 != null && p0 is Paragraph;
			Paragraph paragraph = flag ? ((Paragraph)p0) : null;
			char c = c000543.m000e28(paragraph);
			if ((flag && (paragraph.ParagraphFormat.PageBreakBefore || paragraph.Runs.Count == 0 || c == '\f' || c == '\u000e' || paragraph.IsListItem)) || !flag)
			{
				int i = 0;
				while (i < p1.p000006)
				{
					int num = p1.m00006c(i);
					object obj = p1.m00006b(i);
					this.f00196a.f000128++;
					int num2 = num;
					if (num2 <= 210)
					{
						if (num2 <= 120)
						{
							if (num2 <= 80)
							{
								if (num2 <= 60)
								{
									if (num2 != 20)
									{
										if (num2 != 60)
										{
											goto IL_7E9;
										}
										this.f00196a.f001981 = c000158.m000428((enum000165)obj, p0, num, "bold", "normal");
									}
									else
									{
										this.f00196a.f00198d = c000158.m000420((Color)obj);
									}
								}
								else if (num2 != 70)
								{
									if (num2 != 80)
									{
										goto IL_7E9;
									}
									this.f00196a.f00198a = c000158.m000428((enum000165)obj, p0, num, "solid");
									if (this.f00196a.f00198a == null)
									{
										this.f00196a.f00198a = "none";
									}
								}
								else
								{
									this.f00196a.f001985 = c000158.m000428((enum000165)obj, p0, num, "italic", "normal");
								}
							}
							else if (num2 <= 100)
							{
								if (num2 != 90)
								{
									if (num2 != 100)
									{
										goto IL_7E9;
									}
									this.f00196a.f00198f = c000158.m000428((enum000165)obj, p0, num, "1pt 1pt");
								}
								else
								{
									this.f00196a.f00198e = c000158.m000428((enum000165)obj, p0, num, "true");
								}
							}
							else if (num2 != 110)
							{
								if (num2 != 120)
								{
									goto IL_7E9;
								}
								this.f00196a.f001989 = c000158.m000428((enum000165)obj, p0, num, "uppercase");
							}
							else
							{
								this.f00196a.f001988 = c000158.m000428((enum000165)obj, p0, num, "small-caps");
							}
						}
						else if (num2 <= 160)
						{
							if (num2 <= 140)
							{
								if (num2 != 130)
								{
									if (num2 != 140)
									{
										goto IL_7E9;
									}
									Underline underline = (Underline)obj;
									this.f00196a.f00197c = c000159.m000462(underline);
									this.f00196a.f00197f = c000159.m000461(underline);
									if (underline == Underline.Double || underline == Underline.WavyDouble)
									{
										this.f00196a.f00197d = "double";
									}
									if (underline == Underline.Words)
									{
										this.f00196a.f00197e = "skip-white-space";
									}
								}
								else
								{
									this.f00196a.f001991 = c000158.m000428((enum000165)obj, p0, num, "true");
								}
							}
							else if (num2 != 150)
							{
								if (num2 != 160)
								{
									goto IL_7E9;
								}
								this.f00196a.f0008dd = c000158.m000420((Color)obj);
							}
							else
							{
								this.f00196a.f001994 = c000158.m000403(obj);
							}
						}
						else if (num2 <= 180)
						{
							if (num2 != 170)
							{
								if (num2 != 180)
								{
									goto IL_7E9;
								}
								this.f00196a.f001990 = c000158.m000428((enum000165)obj, p0, num, "engraved");
							}
							else
							{
								this.f00196a.f001990 = c000158.m000428((enum000165)obj, p0, num, "embossed");
							}
						}
						else if (num2 != 190)
						{
							if (num2 != 200)
							{
								if (num2 != 210)
								{
									goto IL_7E9;
								}
								this.f00196a.f00198c = c000159.m000468((enum000061)obj);
							}
							else
							{
								this.f00196a.f00198c = c000158.m00041c(obj, ((c0001fe)p1).p00013c);
							}
						}
						else
						{
							this.f00196a.f00196e = c000158.m000418(obj);
						}
					}
					else if (num2 <= 340)
					{
						if (num2 <= 260)
						{
							if (num2 <= 235)
							{
								if (num2 != 230)
								{
									if (num2 != 235)
									{
										goto IL_7E9;
									}
									this.f00196a.f00196d = (string)obj;
								}
								else
								{
									this.f00196a.f00196b = (string)obj;
								}
							}
							else if (num2 != 250)
							{
								if (num2 != 260)
								{
									goto IL_7E9;
								}
								this.f00196a.f001986 = (this.f00196a.f001987 = c000158.m000428((enum000165)obj, p0, num, "italic", "normal"));
							}
							else
							{
								this.f00196a.f001982 = (this.f00196a.f001983 = c000158.m000428((enum000165)obj, p0, num, "bold", "normal"));
							}
						}
						else if (num2 <= 290)
						{
							if (num2 != 270)
							{
								if (num2 != 290)
								{
									goto IL_7E9;
								}
								this.f00196a.f001993 = string.Format("{0}%", (int)obj);
							}
							else
							{
								this.f00196a.f00196c = (string)obj;
							}
						}
						else if (num2 != 300)
						{
							if (num2 != 310)
							{
								if (num2 != 340)
								{
									goto IL_7E9;
								}
								this.f00196a.f001975 = c000159.m00046f((int)obj);
							}
							else if ((TextEffect)obj == TextEffect.None)
							{
								this.f00196a.f000128--;
							}
							else
							{
								this.f00196a.f001992 = "true";
							}
						}
						else
						{
							this.f00196a.f00198b = c000158.m000428((enum000165)obj, p0, num, "double");
							if (this.f00196a.f00198a == null)
							{
								this.f00196a.f00198a = "none";
							}
						}
					}
					else if (num2 <= 390)
					{
						if (num2 <= 370)
						{
							if (num2 != 350)
							{
								if (num2 != 370)
								{
									goto IL_7E9;
								}
								this.f00196a.f00198d = c000158.m000426((Shading)obj);
							}
							else
							{
								this.f00196a.f001970 = (this.f00196a.f00196f = c000158.m000418(obj));
							}
						}
						else if (num2 != 380)
						{
							if (num2 != 390)
							{
								goto IL_7E9;
							}
							this.f00196a.f001974 = c000159.m00046f((int)obj);
						}
						else
						{
							this.f00196a.f001973 = c000159.m00046f((int)obj);
						}
					}
					else if (num2 <= 420)
					{
						if (num2 != 410)
						{
							if (num2 != 420)
							{
								goto IL_7E9;
							}
							this.f00196a.f001977 = c000159.m00046f((int)obj);
						}
						else
						{
							this.f00196a.f001976 = c000159.m00046f((int)obj);
						}
					}
					else if (num2 != 430)
					{
						if (num2 != 450)
						{
							if (num2 != 10010)
							{
								goto IL_7E9;
							}
							this.f00196a.f000127 = (c00026c)obj;
						}
						else
						{
							this.f00196a.f001980 = c000158.m000420((Color)obj);
						}
					}
					else
					{
						this.f00196a.f001978 = c000159.m00046f((int)obj);
					}
					IL_7FC:
					i++;
					continue;
					IL_7E9:
					this.f00196a.f000128--;
					goto IL_7FC;
				}
				this.f00196a.f001722 = c000159.m000471(this.f00196a.f001973, this.f00196a.f001976);
				this.f00196a.f001979 = c000159.m000472(this.f00196a.f001973, this.f00196a.f001976);
				this.f00196a.f001971 = c000159.m000471(this.f00196a.f001974, this.f00196a.f001977);
				this.f00196a.f00197a = c000159.m000472(this.f00196a.f001974, this.f00196a.f001977);
				this.f00196a.f001972 = c000159.m000471(this.f00196a.f001975, this.f00196a.f001978);
				this.f00196a.f00197b = c000159.m000472(this.f00196a.f001975, this.f00196a.f001978);
				if (p0 is Style)
				{
					if (this.m000e17(this.f00196a.f00196e, 190))
					{
						if (p2)
						{
							this.f00196a.f00196e = "12pt";
							this.f00196a.f000128++;
						}
						else if ((p0 as Style).StyleIdentifier == StyleIdentifier.Normal)
						{
							this.f00196a.f00196e = "10pt";
							this.f00196a.f000128++;
						}
					}
					if (this.m000e17(this.f00196a.f001970, 350))
					{
						if (p2)
						{
							this.f00196a.f001970 = (this.f00196a.f00196f = "12pt");
							this.f00196a.f000128++;
						}
						else if ((p0 as Style).StyleIdentifier == StyleIdentifier.Normal)
						{
							this.f00196a.f001970 = (this.f00196a.f00196f = "10pt");
							this.f00196a.f000128++;
						}
					}
				}
			}
			if (paragraph != null)
			{
				object obj2 = null;
				if (paragraph.IsInCell || paragraph.p000637)
				{
					obj2 = paragraph.p00063c.p000180.m0005b5(3050);
				}
				if (obj2 != null)
				{
					this.f00196a.f001984 = c000159.m000464((TextOrientation)obj2);
					if (this.f00196a.f001984 != null)
					{
						this.f00196a.f000128++;
					}
				}
				object obj3 = paragraph.p00017d.m0006a3(1410);
				if (obj3 != null && (bool)obj3)
				{
					this.f00196a.f001996 = "false";
					this.f00196a.f001997 = "2";
					this.f00196a.f001998 = "2";
					this.f00196a.f000128++;
				}
			}
			if (p0 != null && p0 is Style && ((Style)p0).StyleIdentifier == StyleIdentifier.Normal)
			{
				this.f00196a.f001995 = "true";
				this.f00196a.f000128++;
			}
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x00100158 File Offset: 0x000FE358
		private bool m000e17(string p0, int p1)
		{
			return !c0001c3.m00064e(p0) && !this.f0000c2.p00001f.Styles.p000348.m000066(p1);
		}

		// Token: 0x04002402 RID: 9218
		private readonly c000539 f0000c2;

		// Token: 0x04002403 RID: 9219
		private c000542 f00196a;
	}
}
