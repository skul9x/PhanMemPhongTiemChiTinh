using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x02000260 RID: 608
	internal class c000060
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x00053864 File Offset: 0x00051A64
		internal c000060(c000063 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00053888 File Offset: 0x00051A88
		internal void m0000d5(Inline p0)
		{
			string text = p0.GetText();
			if (!c0001c3.m00064e(text))
			{
				return;
			}
			if (text[0] == '\u0001')
			{
				return;
			}
			bool flag = char.GetUnicodeCategory(text[0]) == UnicodeCategory.PrivateUse;
			bool flag2 = p0.p00017e.m000066(230);
			if (flag && flag2)
			{
				for (int i = 0; i < text.Length; i++)
				{
					this.m0000d6(p0);
					this.f0000c2.p000568.m000a37("w:sym", new object[]
					{
						"w:font",
						p0.p00017e.p0005a6,
						"w:char",
						((int)text[i]).ToString("X4")
					});
					this.m0000d7(p0.p00017e);
				}
				return;
			}
			this.m0000d6(p0);
			MatchCollection matchCollection = c000060.f0000e7.Matches(text);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Groups["t"].Value;
				if (c0001c3.m00064e(value))
				{
					this.m0000d9(value, p0.IsDeleteRevision);
				}
				else
				{
					value = match.Groups["ftnRef"].Value;
					if (c0001c3.m00064e(value))
					{
						this.m0000d8();
					}
					else
					{
						value = match.Groups["ftnSep"].Value;
						if (c0001c3.m00064e(value))
						{
							this.f0000c2.p000568.m00070c("w:separator");
						}
						else
						{
							value = match.Groups["ftnCnt"].Value;
							if (c0001c3.m00064e(value))
							{
								this.f0000c2.p000568.m00070c("w:continuationSeparator");
							}
							else
							{
								value = match.Groups["atnRef"].Value;
								if (c0001c3.m00064e(value))
								{
									this.f0000c2.p000568.m00070c("w:annotationRef");
								}
								else
								{
									value = match.Groups["tab"].Value;
									if (c0001c3.m00064e(value))
									{
										this.m0000da();
									}
									else
									{
										value = match.Groups["cr"].Value;
										if (c0001c3.m00064e(value))
										{
											this.f0000c2.p000568.m00070c("w:cr");
										}
										else
										{
											value = match.Groups["br"].Value;
											if (c0001c3.m00064e(value))
											{
												this.m0000db(value[0], p0.p00017e.p000599);
											}
											else
											{
												value = match.Groups["softHyphen"].Value;
												if (c0001c3.m00064e(value))
												{
													if (!text.StartsWith(ControlChar.f000f27))
													{
														this.m0000d7(p0.p00017e);
														this.m0000d6(p0);
													}
													this.f0000c2.p000568.m00070c("w:softHyphen");
												}
												else
												{
													value = match.Groups["noBreakHyphen"].Value;
													if (c0001c3.m00064e(value))
													{
														if (!text.StartsWith(ControlChar.f000f26))
														{
															this.m0000d7(p0.p00017e);
															this.m0000d6(p0);
														}
														this.f0000c2.p000568.m00070c("w:noBreakHyphen");
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			this.m0000d7(p0.p00017e);
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x00053C3C File Offset: 0x00051E3C
		private void m0000d6(Inline p0)
		{
			this.m0000d6(p0.p00017e, p0, true);
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x00053C4C File Offset: 0x00051E4C
		internal void m0000d6(c0001fe p0, i0001ff p1, bool p2)
		{
			if (p0.p000593 != null)
			{
				this.f0000c2.m00128c(p0.p000593);
			}
			if (p0.p000592 != null)
			{
				this.f0000c2.m00128c(p0.p000592);
			}
			c00005f p3 = this.f0000c2.p000568;
			p3.m000708("w:r");
			if (p2)
			{
				p3.m000a3a("w:rsidRPr", c0001b6.m0005f5(p0.m0006ed(30)));
				if (p0.m000067(40))
				{
					string text = c0001b6.m0005f5(p0.m0006ed(40));
					if (text != p3.p000564)
					{
						p3.m000a3a("w:rsidR", text);
					}
				}
			}
			c000064.m0000dc(p0, p1, false, this.f0000c2);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00053D00 File Offset: 0x00051F00
		internal void m0000d7(c0001fe p0)
		{
			this.f0000c2.p000568.m000709();
			if (p0.p000592 != null)
			{
				this.f0000c2.m00128d();
			}
			if (p0.p000593 != null)
			{
				this.f0000c2.m00128d();
			}
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00053D38 File Offset: 0x00051F38
		private void m0000d8()
		{
			string p = (this.f0000e6 == FootnoteType.Footnote) ? "w:footnoteRef" : "w:endnoteRef";
			this.f0000c2.p000568.m00070c(p);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00053D6C File Offset: 0x00051F6C
		private void m0000d9(string p0, bool p1)
		{
			string p2;
			if (this.f0000c2.p0003b4)
			{
				if (p1)
				{
					p2 = "w:delInstrText";
				}
				else
				{
					p2 = "w:instrText";
				}
			}
			else if (p1)
			{
				p2 = "w:delText";
			}
			else
			{
				p2 = "w:t";
			}
			c00005f p3 = this.f0000c2.p000568;
			p3.m000708(p2);
			if (p0[0] == ' ' || p0[p0.Length - 1] == ' ')
			{
				p3.m000710("xml:space", "preserve");
			}
			p3.m00070f(p0);
			p3.m000709();
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00053DF8 File Offset: 0x00051FF8
		private void m0000da()
		{
			this.f0000c2.p000568.m00070c("w:tab");
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x00053E10 File Offset: 0x00052010
		private void m0000db(char p0, enum000201 p1)
		{
			string text = null;
			if (p0 == '\v' && p1 != enum000201.f0000e3)
			{
				text = c000112.m000378(p1);
			}
			if (p0 == '\v' && p1 == enum000201.f0000e3)
			{
				this.f0000c2.p000568.m00070c("w:br");
				return;
			}
			this.f0000c2.p000568.m000a37("w:br", new object[]
			{
				"w:type",
				c000112.m00037a(p0),
				"w:clear",
				text
			});
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x00053E88 File Offset: 0x00052088
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x00053E90 File Offset: 0x00052090
		internal FootnoteType p000021
		{
			get
			{
				return this.f0000e6;
			}
			set
			{
				this.f0000e6 = value;
			}
		}

		// Token: 0x04001501 RID: 5377
		private readonly c000063 f0000c2;

		// Token: 0x04001502 RID: 5378
		private FootnoteType f0000e6;

		// Token: 0x04001503 RID: 5379
		private static readonly Regex f0000e7 = new Regex("(?<ftnRef>\u0002)|(?<ftnSep>\u0003)|(?<ftnCnt>\u0004)|(?<atnRef>\u0005)|(?<tab>\t)|(?<cr>\r)|(?<br>\f|\v|\u000e)|(?<noBreakHyphen>\u001e)|(?<softHyphen>\u001f)|(?<t>[^\u0002\u0003\u0004\u0005\t\r\f\v\u000e\u001e\u001f]*)", RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
