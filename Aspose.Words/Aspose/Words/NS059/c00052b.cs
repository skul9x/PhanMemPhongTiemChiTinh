using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS028;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B4 RID: 1204
	internal class c00052b
	{
		// Token: 0x06002B94 RID: 11156 RVA: 0x000F6C64 File Offset: 0x000F4E64
		internal c00052b(c00052a context)
		{
			this.f000129 = context;
			this.f00012d = context.p000277;
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000F6C94 File Offset: 0x000F4E94
		internal void m000d14(Run p0)
		{
			this.m0000d5(p0);
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000F6CA0 File Offset: 0x000F4EA0
		internal void m000dcb(SpecialChar p0)
		{
			this.m0000d5(p0);
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000F6CAC File Offset: 0x000F4EAC
		private void m0000d5(Inline p0)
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
					this.m000dcc(p0);
					this.f00012d.m000a37("w:sym", new object[]
					{
						"w:font",
						p0.p00017e.p0005a6,
						"w:char",
						((int)text[i]).ToString("X4")
					});
					this.m0000d7();
				}
				return;
			}
			this.m000dcc(p0);
			MatchCollection matchCollection = c00052b.f0000e7.Matches(text);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Groups["t"].Value;
				if (c0001c3.m00064e(value))
				{
					this.m0000d9(value);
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
							this.f00012d.m00070c("w:separator");
						}
						else
						{
							value = match.Groups["ftnCnt"].Value;
							if (c0001c3.m00064e(value))
							{
								this.f00012d.m00070c("w:continuationSeparator");
							}
							else
							{
								value = match.Groups["atnRef"].Value;
								if (c0001c3.m00064e(value))
								{
									this.f00012d.m00070c("w:annotationRef");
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
											this.f00012d.m00070c("w:cr");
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
														this.m0000d7();
														this.m000dcc(p0);
													}
													this.f00012d.m00070c("w:softHyphen");
												}
												else
												{
													value = match.Groups["noBreakHyphen"].Value;
													if (c0001c3.m00064e(value))
													{
														if (!text.StartsWith(ControlChar.f000f26))
														{
															this.m0000d7();
															this.m000dcc(p0);
														}
														this.f00012d.m00070c("w:noBreakHyphen");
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
			this.m0000d7();
			if (this.f0018cf)
			{
				this.m000dcf();
				this.f0018cf = false;
			}
			if (this.f0018d0)
			{
				this.m000dcf();
				this.f0018d0 = false;
			}
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000F7044 File Offset: 0x000F5244
		private void m000dcc(Inline p0)
		{
			if (p0.p00017e.p000006 == 0)
			{
				this.f00012d.m000708("w:r");
				return;
			}
			this.m0000e0(p0.p00017e, p0, true, false, true);
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000F7078 File Offset: 0x000F5278
		private void m0000d7()
		{
			this.f00012d.m000709();
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000F7088 File Offset: 0x000F5288
		private void m000dcd(c0001f9 p0)
		{
			this.m000dce(p0);
			this.f00012d.m000708("aml:content");
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x000F70A4 File Offset: 0x000F52A4
		private void m0000de(c0001f9 p0)
		{
			if (p0 != null)
			{
				this.m000dce(p0);
				this.f00012d.m000709();
			}
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000F70BC File Offset: 0x000F52BC
		private void m000dce(c0001f9 p0)
		{
			this.f00012d.m000708("aml:annotation");
			this.f00012d.m000a3a("aml:id", this.f00012d.m000dc7());
			this.f00012d.m000a3a("aml:author", p0.p0000a8);
			this.f00012d.m000a3a("aml:createdate", c000239.m000769(p0.p0003a1));
			this.f00012d.m000a3a("w:type", c0000c3.m0001fb(p0.p00000a));
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x000F7140 File Offset: 0x000F5340
		private void m000dcf()
		{
			this.f00012d.m000709();
			this.f00012d.m000709();
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000F7158 File Offset: 0x000F5358
		private void m0000d8()
		{
			string p = (this.f0000e6 == FootnoteType.Footnote) ? "w:footnoteRef" : "w:endnoteRef";
			this.f00012d.m00070c(p);
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000F7188 File Offset: 0x000F5388
		private void m0000d9(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			string p;
			if (this.f0018ce)
			{
				if (this.f0018d0)
				{
					p = "w:delInstrText";
				}
				else
				{
					p = "w:instrText";
				}
			}
			else if (this.f0018d0)
			{
				p = "w:delText";
			}
			else
			{
				p = "w:t";
			}
			this.f00012d.m00070d(p, p0);
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000F71E4 File Offset: 0x000F53E4
		private void m0000da()
		{
			this.f00012d.m00070c("w:tab");
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000F71F8 File Offset: 0x000F53F8
		private void m0000db(char p0, enum000201 p1)
		{
			string text = null;
			if (p0 == '\v' && p1 != enum000201.f0000e3)
			{
				text = c0000c3.m0001f9(p1);
			}
			if (p0 == '\v' && p1 == enum000201.f0000e3)
			{
				this.f00012d.m00070c("w:br");
				return;
			}
			this.f00012d.m000a37("w:br", new object[]
			{
				"w:type",
				c0000c3.m0001fd(p0),
				"w:clear",
				text
			});
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000F7264 File Offset: 0x000F5464
		internal bool m0000e0(c0001fe p0, i0001ff p1, bool p2, bool p3, bool p4)
		{
			if (p0 == null || p0.p000006 == 0)
			{
				return false;
			}
			c00052c c00052c = new c00052c(p0, p1, this.f000129, p2);
			if (p4)
			{
				if (c00052c.f000125 != null)
				{
					this.f0018cf = true;
					this.m000dcd(c00052c.f000125);
					c00052c.f000128--;
				}
				if (c00052c.f000126 != null)
				{
					this.f0018d0 = true;
					this.m000dcd(c00052c.f000126);
					c00052c.f000128--;
				}
				this.f00012d.m000708("w:r");
			}
			if (c00052c.f000128 == 0)
			{
				return false;
			}
			if (p3)
			{
				this.f00012d.m000708("w:pPr");
			}
			this.f00012d.m000708("w:rPr");
			if (!p4)
			{
				this.m0000de(c00052c.f000125);
				this.m0000de(c00052c.f000126);
			}
			if (c00052c.f000127 != null)
			{
				c00052c c00052c2 = c00052c;
				c00052c.m000dd0(c00052c.f000127.p0005ca, p1, this.f000129, p2);
				c00052c.m0000e0(this.f00012d);
				this.f00012d.m000dc5(c00052c.f000127, this.f00012d.m000dc7());
				this.f00012d.m000708("w:rPr");
				c00052c2.f000125 = null;
				c00052c2.f000126 = null;
				c00052c2.m0000e0(this.f00012d);
				this.f00012d.m000709();
				this.f00012d.m000dc6();
			}
			else
			{
				c00052c.m0000e0(this.f00012d);
			}
			this.f00012d.m000709();
			return true;
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x000F73F8 File Offset: 0x000F55F8
		// (set) Token: 0x06002BA5 RID: 11173 RVA: 0x000F7400 File Offset: 0x000F5600
		internal bool p0003b4
		{
			get
			{
				return this.f0018ce;
			}
			set
			{
				this.f0018ce = value;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x000F740C File Offset: 0x000F560C
		// (set) Token: 0x06002BA7 RID: 11175 RVA: 0x000F7414 File Offset: 0x000F5614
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

		// Token: 0x040022F3 RID: 8947
		private bool f0018ce;

		// Token: 0x040022F4 RID: 8948
		private bool f0018cf;

		// Token: 0x040022F5 RID: 8949
		private bool f0018d0;

		// Token: 0x040022F6 RID: 8950
		private FootnoteType f0000e6;

		// Token: 0x040022F7 RID: 8951
		private readonly c00052a f000129;

		// Token: 0x040022F8 RID: 8952
		private readonly c000529 f00012d;

		// Token: 0x040022F9 RID: 8953
		private static readonly Regex f0000e7 = new Regex("(?<ftnRef>\u0002)|(?<ftnSep>\u0003)|(?<ftnCnt>\u0004)|(?<atnRef>\u0005)|(?<tab>\t)|(?<cr>\r)|(?<br>\f|\v|\u000e)|(?<noBreakHyphen>\u001e)|(?<softHyphen>\u001f)|(?<t>[^\u0002\u0003\u0004\u0005\t\r\f\v\u000e\u001e\u001f]*)", RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
