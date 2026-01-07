using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;
using Aspose.Words.NS042;
using Aspose.Words.NS047;

namespace Aspose.Words.NS043
{
	// Token: 0x020003BA RID: 954
	internal class c000340
	{
		// Token: 0x060021DC RID: 8668 RVA: 0x000B3A6C File Offset: 0x000B1C6C
		internal c000340(Document targetDocument, Hashtable loadedResources)
		{
			this.f001262 = targetDocument.Styles;
			this.f001255 = loadedResources;
			this.f001263 = new Hashtable();
			this.f001264 = new c00028d();
			this.f001265 = CollectionsUtil.CreateCaseInsensitiveHashtable();
			this.f001266 = new Hashtable();
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x000B3B10 File Offset: 0x000B1D10
		internal void m0009ea(string p0, string p1, string p2)
		{
			this.f001264.Clear();
			if (p1 != null)
			{
				this.f001264.Add(p1, null);
			}
			this.m000a0d(p0, p2);
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x000B3B38 File Offset: 0x000B1D38
		private void m000a0d(string p0, string p1)
		{
			p0 = c000340.m000a1c(p0);
			bool flag = false;
			int num = 0;
			Match match;
			while (num < p0.Length && (match = c000340.f001268.Match(p0, num)).Success && match.Index == num)
			{
				num += match.Length;
				Group group = match.Groups["atRuleId"];
				if (group.Success)
				{
					string a;
					if ((a = group.Value.ToLower()) != null)
					{
						if (!(a == "import"))
						{
							if (a == "page")
							{
								this.m000a0f(match.Groups["atRuleBody"].Value);
							}
						}
						else if (!flag)
						{
							this.m000a0e(match.Groups["atRuleBody"].Value, p1);
						}
					}
				}
				else
				{
					flag = true;
					CaptureCollection captures = match.Groups["element"].Captures;
					CaptureCollection captures2 = match.Groups["class"].Captures;
					int count = captures.Count;
					if (count != 0)
					{
						string value = match.Groups["props"].Value;
						c0002a7 c0002a = new c0002a7(value);
						bool makeCopy = false;
						for (int i = 0; i < count; i++)
						{
							string text = captures[i].Value.ToLower();
							string value2 = captures2[i].Value;
							string text2 = c000340.m000a1b(text, value2);
							c00033a c00033a = this.m000a1a(text2);
							if (c00033a == null)
							{
								this.f001263.Add(text2, new c00033a(text, value2, c0002a, makeCopy));
								makeCopy = true;
							}
							else
							{
								c00033a.m000776(c0002a);
							}
						}
					}
				}
			}
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x000B3CFC File Offset: 0x000B1EFC
		private void m000a0e(string p0, string p1)
		{
			Match match = c000340.f001269.Match(p0);
			if (match.Success)
			{
				string text = match.Groups["url"].Value;
				byte[] array = (byte[])this.f001255[text];
				if (!c0001c4.m00066c(text))
				{
					text = c0001c4.m000673(p1, text);
				}
				if (!this.f001264.ContainsKey(text))
				{
					this.f001264.Add(text, null);
					string text2 = string.Empty;
					try
					{
						using (Stream stream = (array != null) ? new MemoryStream(array) : c0001c4.m000676(text))
						{
							using (StreamReader streamReader = new StreamReader(stream))
							{
								text2 = streamReader.ReadToEnd();
							}
						}
					}
					catch (Exception ex)
					{
					}
					if (text2.Length != 0)
					{
						this.m000a0d(text2, c0001c4.m000674(text));
					}
				}
			}
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x000B3E00 File Offset: 0x000B2000
		private void m000a0f(string p0)
		{
			Match match = c000340.f00126a.Match(p0);
			if (match.Success)
			{
				string value = match.Groups["name"].Value;
				string value2 = match.Groups["props"].Value;
				this.f001265[value] = new c0002a7(value2);
			}
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x000B3E60 File Offset: 0x000B2060
		internal void m0009eb()
		{
			c00033a c00033a = this.m000a1a("html");
			c00033a c00033a2 = this.m000a1a("body");
			c00033a c00033a3 = this.m000a1a("p");
			c00033a[] array = new c00033a[]
			{
				c00033a,
				c00033a2,
				c00033a3
			};
			this.m000a11(array, StyleIdentifier.Normal);
			for (StyleIdentifier styleIdentifier = StyleIdentifier.Heading1; styleIdentifier <= StyleIdentifier.Heading6; styleIdentifier++)
			{
				string p = string.Format("h{0}", (int)styleIdentifier);
				c00033a c00033a4 = this.m000a1a(p);
				if (c00033a4 != null)
				{
					array[2] = c00033a4;
					this.m000a11(array, styleIdentifier);
				}
			}
			IDictionaryEnumerator enumerator = this.f001263.GetEnumerator();
			while (enumerator.MoveNext())
			{
				c00033a c00033a5 = (c00033a)enumerator.Value;
				if (c00033a5.f00124d == null && this.m000a10(c00033a5))
				{
					c00033a p2 = null;
					string f00124a = c00033a5.f00124a;
					string f00124b = c00033a5.f00124b;
					if (f00124a.Length != 0)
					{
						if (f00124b.Length != 0)
						{
							bool flag;
							p2 = this.m000a12(f00124a, out flag);
							if (flag)
							{
								enumerator = this.f001263.GetEnumerator();
							}
							this.m000a13(this.m000a19(string.Empty, f00124b), null);
						}
					}
					else
					{
						this.m000a13(this.m000a1a(f00124b), null);
						this.m000a13(c00033a5, null);
					}
					this.m000a13(c00033a5, p2);
				}
			}
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x000B3FB4 File Offset: 0x000B21B4
		private bool m000a10(c00033a p0)
		{
			if (p0.f00124a == "div" && p0.f00124b.Length != 0)
			{
				c0002a7 f00124c = p0.f00124c;
				if (f00124c.Count == 1)
				{
					c0002c3 c0002c = f00124c.get_p000013("page");
					if (c0002c != null)
					{
						string text = f00124c.get_p000013("page").m000017();
						if (text.Length != 0)
						{
							this.f001266[p0.f00124b] = this.f001265[text];
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x000B4038 File Offset: 0x000B2238
		private void m000a11(c00033a[] p0, StyleIdentifier p1)
		{
			c0002a7 c0002a = null;
			Style style = null;
			foreach (c00033a c00033a in p0)
			{
				if (c00033a != null)
				{
					if (c0002a == null)
					{
						c0002a = new c0002a7();
						style = this.f001262.m000c6d(p1, true);
					}
					c0002a.m00089f(c00033a.f00124c);
					if (c00033a.f00124d == null)
					{
						c00033a.f00124d = style;
					}
				}
			}
			if (c0002a != null)
			{
				c000340.m000a15(c0002a, style);
			}
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x000B409C File Offset: 0x000B229C
		private c00033a m000a12(string p0, out bool p1)
		{
			p1 = false;
			c00033a c00033a = this.m000a1a(p0);
			if (c00033a == null && p0.Length == 2 && p0[0] == 'h')
			{
				char c = p0[1];
				if (c >= '1' && c <= '6')
				{
					StyleIdentifier p2 = StyleIdentifier.Heading1 + (int)(c - '1');
					c00033a = new c00033a(p0, string.Empty, new c0002a7(), false);
					this.f001263.Add(p0, c00033a);
					p1 = true;
					c00033a[] p3 = new c00033a[]
					{
						this.m000a1a("html"),
						this.m000a1a("body"),
						c00033a
					};
					this.m000a11(p3, p2);
				}
			}
			this.m000a13(c00033a, null);
			return c00033a;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x000B4148 File Offset: 0x000B2348
		private void m000a13(c00033a p0, c00033a p1)
		{
			this.m000a13(p0, p1, false);
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x000B4154 File Offset: 0x000B2354
		private void m000a13(c00033a p0, c00033a p1, bool p2)
		{
			if (p0 != null && p0.f00124d == null)
			{
				StyleType styleType = c000340.m000a14(p0, p1);
				string text = p0.m0009e4(p2);
				text = this.f001262.m000c69(text);
				p0.f00124d = this.f001262.Add(styleType, text);
				c000340.m000a15(p0.f00124c, p0.f00124d);
				string baseStyle = (p1 != null) ? p1.f00124d.Name : ((styleType == StyleType.Character) ? "Default Paragraph Font" : "Normal");
				p0.f00124d.BaseStyle = baseStyle;
			}
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x000B41E0 File Offset: 0x000B23E0
		private static StyleType m000a14(c00033a p0, c00033a p1)
		{
			c0002c3 c0002c = p0.f00124c.get_p000013("display");
			if (c0002c == null && p1 != null)
			{
				c0002c = p1.f00124c.get_p000013("display");
			}
			bool flag;
			if (c0002c != null)
			{
				flag = c0001c3.m000666(c0002c.m000017(), "inline");
			}
			else
			{
				string f00124a;
				switch (f00124a = p0.f00124a)
				{
				case "a":
				case "em":
				case "strong":
				case "dfn":
				case "code":
				case "samp":
				case "kbd":
				case "var":
				case "cite":
				case "abbr":
				case "acronym":
				case "q":
				case "sub":
				case "sup":
				case "b":
				case "i":
				case "u":
				case "s":
				case "strike":
				case "big":
				case "small":
				case "tt":
				case "font":
				case "basefont":
				case "del":
				case "ins":
				case "span":
					flag = true;
					goto IL_249;
				}
				flag = false;
			}
			IL_249:
			if (!flag)
			{
				return StyleType.Paragraph;
			}
			return StyleType.Character;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x000B443C File Offset: 0x000B263C
		private static void m000a15(c0002a7 p0, Style p1)
		{
			ParagraphFormat paragraphFormat = p1.ParagraphFormat;
			if (paragraphFormat != null)
			{
				c0003a6.m000ace(p0, paragraphFormat);
			}
			Font font = p1.Font;
			if (font != null)
			{
				c0003b4.m000b01(p0, font);
			}
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x000B446C File Offset: 0x000B266C
		internal Style m000a16(string p0, string p1)
		{
			c00033a c00033a = this.m000a19(p0, p1);
			if (c00033a == null && p1.Length != 0)
			{
				c00033a = this.m000a19(string.Empty, p1);
				if (c00033a != null)
				{
					StyleType type = c00033a.f00124d.Type;
					if ((type != StyleType.Paragraph || !(p0 == "p")) && (type != StyleType.Character || !(p0 == "span")))
					{
						bool flag;
						c00033a p2 = this.m000a12(p0, out flag);
						c00033a = new c00033a(p0, p1, c00033a.f00124c, true);
						this.m000a13(c00033a, p2, true);
					}
				}
				else
				{
					c00033a = this.m000a1a(p0);
				}
			}
			if (c00033a != null)
			{
				return c00033a.f00124d;
			}
			return null;
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x000B4508 File Offset: 0x000B2708
		internal void m000a17(string p0, PageSetup p1)
		{
			c0002a7 c0002a = (c0002a7)this.f001266[p0];
			if (c0002a != null)
			{
				c0003c2.m000b50(c0002a, p1);
			}
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x000B4534 File Offset: 0x000B2734
		internal Hashtable m000a18()
		{
			return this.f001263;
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x000B453C File Offset: 0x000B273C
		private c00033a m000a19(string p0, string p1)
		{
			return this.m000a1a(c000340.m000a1b(p0, p1));
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x000B454C File Offset: 0x000B274C
		private c00033a m000a1a(string p0)
		{
			return (c00033a)this.f001263[p0];
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x000B4560 File Offset: 0x000B2760
		internal static string m000a1b(string p0, string p1)
		{
			if (p1.Length != 0)
			{
				return string.Format("{0}.{1}", p0, p1);
			}
			return p0;
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000B4578 File Offset: 0x000B2778
		internal static string m000a1c(string p0)
		{
			return c000340.f001267.Replace(p0, " ");
		}

		// Token: 0x04001D4B RID: 7499
		private const string f00125a = "[a-zA-Z][-a-zA-Z0-9]*";

		// Token: 0x04001D4C RID: 7500
		private const string f00125b = "((?<element>([a-zA-Z][-a-zA-Z0-9]*)?)\\.(?<class>[a-zA-Z][-a-zA-Z0-9]*)|(?<element>[a-zA-Z][-a-zA-Z0-9]*)(?<class>))";

		// Token: 0x04001D4D RID: 7501
		private const string f00125c = "{(?<props>.*?)}";

		// Token: 0x04001D4E RID: 7502
		private const string f00125d = "(((?<element>([a-zA-Z][-a-zA-Z0-9]*)?)\\.(?<class>[a-zA-Z][-a-zA-Z0-9]*)|(?<element>[a-zA-Z][-a-zA-Z0-9]*)(?<class>))\\s*(,\\s*((?<element>([a-zA-Z][-a-zA-Z0-9]*)?)\\.(?<class>[a-zA-Z][-a-zA-Z0-9]*)|(?<element>[a-zA-Z][-a-zA-Z0-9]*)(?<class>))\\s*)*|.*?){(?<props>.*?)}";

		// Token: 0x04001D4F RID: 7503
		private const string f00125e = "{.*?({.*?({.*?}.*?)*}.*?)*}";

		// Token: 0x04001D50 RID: 7504
		private const string f00125f = "@(?<atRuleId>[a-zA-Z][-a-zA-Z0-9]*)\\s*(?<atRuleBody>.*?({.*?({.*?({.*?}.*?)*}.*?)*}|;))";

		// Token: 0x04001D51 RID: 7505
		private const string f001260 = "(?<url>.*?)";

		// Token: 0x04001D52 RID: 7506
		private const string f001261 = "\"(?<url>.*?)\"|'(?<url>.*?)'|(?<url>.*?)";

		// Token: 0x04001D53 RID: 7507
		private readonly StyleCollection f001262;

		// Token: 0x04001D54 RID: 7508
		private readonly Hashtable f001255;

		// Token: 0x04001D55 RID: 7509
		private readonly Hashtable f001263;

		// Token: 0x04001D56 RID: 7510
		private readonly c00028d f001264;

		// Token: 0x04001D57 RID: 7511
		private readonly Hashtable f001265;

		// Token: 0x04001D58 RID: 7512
		private readonly Hashtable f001266;

		// Token: 0x04001D59 RID: 7513
		private static readonly Regex f001267 = new Regex("/\\*.*?\\*/|\\<!--|(//)?--\\>|[\\t\\r\\n\\f]+", RegexOptions.Multiline | RegexOptions.Compiled);

		// Token: 0x04001D5A RID: 7514
		private static readonly Regex f001268 = new Regex("\\s*((@(?<atRuleId>[a-zA-Z][-a-zA-Z0-9]*)\\s*(?<atRuleBody>.*?({.*?({.*?({.*?}.*?)*}.*?)*}|;)))|((((?<element>([a-zA-Z][-a-zA-Z0-9]*)?)\\.(?<class>[a-zA-Z][-a-zA-Z0-9]*)|(?<element>[a-zA-Z][-a-zA-Z0-9]*)(?<class>))\\s*(,\\s*((?<element>([a-zA-Z][-a-zA-Z0-9]*)?)\\.(?<class>[a-zA-Z][-a-zA-Z0-9]*)|(?<element>[a-zA-Z][-a-zA-Z0-9]*)(?<class>))\\s*)*|.*?){(?<props>.*?)}))\\s*", RegexOptions.Compiled);

		// Token: 0x04001D5B RID: 7515
		private static readonly Regex f001269 = new Regex("^(url\\s*\\(\\s*(\"(?<url>.*?)\"|'(?<url>.*?)'|(?<url>.*?))\\s*\\)|(\"(?<url>.*?)\"|'(?<url>.*?)'|(?<url>.*?)))\\s*;$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04001D5C RID: 7516
		private static readonly Regex f00126a = new Regex("^(?<name>[a-zA-Z][-a-zA-Z0-9]*)\\s*{(?<props>.*?)}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
