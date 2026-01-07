using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace SolrNet.Utils
{
	// Token: 0x02000148 RID: 328
	internal class HttpEncoder
	{
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0001F4E0 File Offset: 0x0001D6E0
		private static IDictionary<string, char> Entities
		{
			get
			{
				IDictionary<string, char> result;
				lock (HttpEncoder.entitiesLock)
				{
					if (HttpEncoder.entities == null)
					{
						HttpEncoder.InitEntities();
					}
					result = HttpEncoder.entities;
				}
				return result;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x0001F540 File Offset: 0x0001D740
		public static HttpEncoder Current
		{
			get
			{
				return HttpEncoder.currentEncoder;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x0001F558 File Offset: 0x0001D758
		public static HttpEncoder Default
		{
			get
			{
				return HttpEncoder.defaultEncoder;
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0001F5AC File Offset: 0x0001D7AC
		internal static void HeaderNameValueEncode(string headerName, string headerValue, out string encodedHeaderName, out string encodedHeaderValue)
		{
			if (string.IsNullOrEmpty(headerName))
			{
				encodedHeaderName = headerName;
			}
			else
			{
				encodedHeaderName = HttpEncoder.EncodeHeaderString(headerName);
			}
			if (string.IsNullOrEmpty(headerValue))
			{
				encodedHeaderValue = headerValue;
			}
			else
			{
				encodedHeaderValue = HttpEncoder.EncodeHeaderString(headerValue);
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0001F5F0 File Offset: 0x0001D7F0
		private static void StringBuilderAppend(string s, ref StringBuilder sb)
		{
			if (sb == null)
			{
				sb = new StringBuilder(s);
			}
			else
			{
				sb.Append(s);
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0001F620 File Offset: 0x0001D820
		private static string EncodeHeaderString(string input)
		{
			StringBuilder stringBuilder = null;
			foreach (char c in input)
			{
				if ((c < ' ' && c != '\t') || c == '\u007f')
				{
					HttpEncoder.StringBuilderAppend(string.Format("%{0:x2}", (int)c), ref stringBuilder);
				}
			}
			string result;
			if (stringBuilder != null)
			{
				result = stringBuilder.ToString();
			}
			else
			{
				result = input;
			}
			return result;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0001F6A0 File Offset: 0x0001D8A0
		internal static string UrlPathEncode(string value)
		{
			string result;
			if (string.IsNullOrEmpty(value))
			{
				result = value;
			}
			else
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					int length = value.Length;
					for (int i = 0; i < length; i++)
					{
						HttpEncoder.UrlPathEncodeChar(value[i], memoryStream);
					}
					result = Encoding.ASCII.GetString(memoryStream.ToArray());
				}
			}
			return result;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0001F728 File Offset: 0x0001D928
		internal static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			int num = bytes.Length;
			byte[] result;
			if (num == 0)
			{
				result = new byte[0];
			}
			else
			{
				if (offset < 0 || offset >= num)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				if (count < 0 || count > num - offset)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				using (MemoryStream memoryStream = new MemoryStream(count))
				{
					int num2 = offset + count;
					for (int i = offset; i < num2; i++)
					{
						HttpEncoder.UrlEncodeChar((char)bytes[i], memoryStream, false);
					}
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0001F804 File Offset: 0x0001DA04
		internal static string HtmlEncode(string s)
		{
			string result;
			if (s == null)
			{
				result = null;
			}
			else if (s.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				bool flag = false;
				foreach (char c in s)
				{
					if (c == '&' || c == '"' || c == '<' || c == '>' || c > '\u009f')
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					result = s;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					int length = s.Length;
					int i = 0;
					while (i < length)
					{
						char c2 = s[i];
						if (c2 <= '&')
						{
							if (c2 != '"')
							{
								if (c2 != '&')
								{
									goto IL_15B;
								}
								stringBuilder.Append("&amp;");
							}
							else
							{
								stringBuilder.Append("&quot;");
							}
						}
						else
						{
							switch (c2)
							{
							case '<':
								stringBuilder.Append("&lt;");
								break;
							case '=':
								goto IL_15B;
							case '>':
								stringBuilder.Append("&gt;");
								break;
							default:
								switch (c2)
								{
								case '＜':
									stringBuilder.Append("&#65308;");
									break;
								case '＝':
									goto IL_15B;
								case '＞':
									stringBuilder.Append("&#65310;");
									break;
								default:
									goto IL_15B;
								}
								break;
							}
						}
						IL_1C1:
						i++;
						continue;
						IL_15B:
						char c3 = s[i];
						if (c3 > '\u009f' && c3 < 'Ā')
						{
							stringBuilder.Append("&#");
							StringBuilder stringBuilder2 = stringBuilder;
							int num = (int)c3;
							stringBuilder2.Append(num.ToString(CultureInfo.InvariantCulture));
							stringBuilder.Append(";");
						}
						else
						{
							stringBuilder.Append(c3);
						}
						goto IL_1C1;
					}
					result = stringBuilder.ToString();
				}
			}
			return result;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
		internal static string HtmlAttributeEncode(string s)
		{
			string result;
			if (s == null)
			{
				result = null;
			}
			else if (s.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				bool flag = false;
				foreach (char c in s)
				{
					if (c == '&' || c == '"' || c == '<')
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					result = s;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					int length = s.Length;
					for (int i = 0; i < length; i++)
					{
						char c2 = s[i];
						if (c2 != '"')
						{
							if (c2 != '&')
							{
								if (c2 != '<')
								{
									stringBuilder.Append(s[i]);
								}
								else
								{
									stringBuilder.Append("&lt;");
								}
							}
							else
							{
								stringBuilder.Append("&amp;");
							}
						}
						else
						{
							stringBuilder.Append("&quot;");
						}
					}
					result = stringBuilder.ToString();
				}
			}
			return result;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0001FB0C File Offset: 0x0001DD0C
		internal static string HtmlDecode(string s)
		{
			string result;
			if (s == null)
			{
				result = null;
			}
			else if (s.Length == 0)
			{
				result = string.Empty;
			}
			else if (s.IndexOf('&') == -1)
			{
				result = s;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				int length = s.Length;
				int num = 0;
				int num2 = 0;
				bool flag = false;
				bool flag2 = false;
				for (int i = 0; i < length; i++)
				{
					char c = s[i];
					if (num == 0)
					{
						if (c == '&')
						{
							stringBuilder.Append(c);
							num = 1;
						}
						else
						{
							stringBuilder2.Append(c);
						}
					}
					else if (c == '&')
					{
						num = 1;
						if (flag2)
						{
							stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
							flag2 = false;
						}
						stringBuilder2.Append(stringBuilder.ToString());
						stringBuilder.Length = 0;
						stringBuilder.Append('&');
					}
					else if (num == 1)
					{
						if (c == ';')
						{
							num = 0;
							stringBuilder2.Append(stringBuilder.ToString());
							stringBuilder2.Append(c);
							stringBuilder.Length = 0;
						}
						else
						{
							num2 = 0;
							flag = false;
							if (c != '#')
							{
								num = 2;
							}
							else
							{
								num = 3;
							}
							stringBuilder.Append(c);
						}
					}
					else if (num == 2)
					{
						stringBuilder.Append(c);
						if (c == ';')
						{
							string text = stringBuilder.ToString();
							if (text.Length > 1 && HttpEncoder.Entities.ContainsKey(text.Substring(1, text.Length - 2)))
							{
								text = HttpEncoder.Entities[text.Substring(1, text.Length - 2)].ToString();
							}
							stringBuilder2.Append(text);
							num = 0;
							stringBuilder.Length = 0;
						}
					}
					else if (num == 3)
					{
						if (c == ';')
						{
							if (num2 > 65535)
							{
								stringBuilder2.Append("&#");
								stringBuilder2.Append(num2.ToString(CultureInfo.InvariantCulture));
								stringBuilder2.Append(";");
							}
							else
							{
								stringBuilder2.Append((char)num2);
							}
							num = 0;
							stringBuilder.Length = 0;
							flag2 = false;
						}
						else if (flag && Uri.IsHexDigit(c))
						{
							num2 = num2 * 16 + Uri.FromHex(c);
							flag2 = true;
						}
						else if (char.IsDigit(c))
						{
							num2 = num2 * 10 + (int)(c - '0');
							flag2 = true;
						}
						else if (num2 == 0 && (c == 'x' || c == 'X'))
						{
							flag = true;
						}
						else
						{
							num = 2;
							if (flag2)
							{
								stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
								flag2 = false;
							}
							stringBuilder.Append(c);
						}
					}
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder2.Append(stringBuilder.ToString());
				}
				else if (flag2)
				{
					stringBuilder2.Append(num2.ToString(CultureInfo.InvariantCulture));
				}
				result = stringBuilder2.ToString();
			}
			return result;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0001FED0 File Offset: 0x0001E0D0
		internal static bool NotEncoded(char c)
		{
			return c == '!' || c == '(' || c == ')' || c == '*' || c == '-' || c == '.' || c == '_' || c == '\'';
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0001FF10 File Offset: 0x0001E110
		internal static void UrlEncodeChar(char c, Stream result, bool isUnicode)
		{
			if (c > 'ÿ')
			{
				result.WriteByte(37);
				result.WriteByte(117);
				int num = (int)(c >> 12);
				result.WriteByte((byte)HttpEncoder.hexChars[num]);
				num = (int)(c >> 8 & '\u000f');
				result.WriteByte((byte)HttpEncoder.hexChars[num]);
				num = (int)(c >> 4 & '\u000f');
				result.WriteByte((byte)HttpEncoder.hexChars[num]);
				num = (int)(c & '\u000f');
				result.WriteByte((byte)HttpEncoder.hexChars[num]);
			}
			else if (c > ' ' && HttpEncoder.NotEncoded(c))
			{
				result.WriteByte((byte)c);
			}
			else if (c == ' ')
			{
				result.WriteByte(43);
			}
			else if (c < '0' || (c < 'A' && c > '9') || (c > 'Z' && c < 'a') || c > 'z')
			{
				if (isUnicode && c > '\u007f')
				{
					result.WriteByte(37);
					result.WriteByte(117);
					result.WriteByte(48);
					result.WriteByte(48);
				}
				else
				{
					result.WriteByte(37);
				}
				int num = (int)(c >> 4);
				result.WriteByte((byte)HttpEncoder.hexChars[num]);
				num = (int)(c & '\u000f');
				result.WriteByte((byte)HttpEncoder.hexChars[num]);
			}
			else
			{
				result.WriteByte((byte)c);
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002007C File Offset: 0x0001E27C
		internal static void UrlPathEncodeChar(char c, Stream result)
		{
			if (c < '!' || c > '~')
			{
				byte[] bytes = Encoding.UTF8.GetBytes(c.ToString());
				for (int i = 0; i < bytes.Length; i++)
				{
					result.WriteByte(37);
					int num = bytes[i] >> 4;
					result.WriteByte((byte)HttpEncoder.hexChars[num]);
					num = (int)(bytes[i] & 15);
					result.WriteByte((byte)HttpEncoder.hexChars[num]);
				}
			}
			else if (c == ' ')
			{
				result.WriteByte(37);
				result.WriteByte(50);
				result.WriteByte(48);
			}
			else
			{
				result.WriteByte((byte)c);
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00020134 File Offset: 0x0001E334
		private static void InitEntities()
		{
			HttpEncoder.entities = new SortedDictionary<string, char>(StringComparer.Ordinal);
			HttpEncoder.entities.Add("nbsp", '\u00a0');
			HttpEncoder.entities.Add("iexcl", '¡');
			HttpEncoder.entities.Add("cent", '¢');
			HttpEncoder.entities.Add("pound", '£');
			HttpEncoder.entities.Add("curren", '¤');
			HttpEncoder.entities.Add("yen", '¥');
			HttpEncoder.entities.Add("brvbar", '¦');
			HttpEncoder.entities.Add("sect", '§');
			HttpEncoder.entities.Add("uml", '¨');
			HttpEncoder.entities.Add("copy", '©');
			HttpEncoder.entities.Add("ordf", 'ª');
			HttpEncoder.entities.Add("laquo", '«');
			HttpEncoder.entities.Add("not", '¬');
			HttpEncoder.entities.Add("shy", '­');
			HttpEncoder.entities.Add("reg", '®');
			HttpEncoder.entities.Add("macr", '¯');
			HttpEncoder.entities.Add("deg", '°');
			HttpEncoder.entities.Add("plusmn", '±');
			HttpEncoder.entities.Add("sup2", '²');
			HttpEncoder.entities.Add("sup3", '³');
			HttpEncoder.entities.Add("acute", '´');
			HttpEncoder.entities.Add("micro", 'µ');
			HttpEncoder.entities.Add("para", '¶');
			HttpEncoder.entities.Add("middot", '·');
			HttpEncoder.entities.Add("cedil", '¸');
			HttpEncoder.entities.Add("sup1", '¹');
			HttpEncoder.entities.Add("ordm", 'º');
			HttpEncoder.entities.Add("raquo", '»');
			HttpEncoder.entities.Add("frac14", '¼');
			HttpEncoder.entities.Add("frac12", '½');
			HttpEncoder.entities.Add("frac34", '¾');
			HttpEncoder.entities.Add("iquest", '¿');
			HttpEncoder.entities.Add("Agrave", 'À');
			HttpEncoder.entities.Add("Aacute", 'Á');
			HttpEncoder.entities.Add("Acirc", 'Â');
			HttpEncoder.entities.Add("Atilde", 'Ã');
			HttpEncoder.entities.Add("Auml", 'Ä');
			HttpEncoder.entities.Add("Aring", 'Å');
			HttpEncoder.entities.Add("AElig", 'Æ');
			HttpEncoder.entities.Add("Ccedil", 'Ç');
			HttpEncoder.entities.Add("Egrave", 'È');
			HttpEncoder.entities.Add("Eacute", 'É');
			HttpEncoder.entities.Add("Ecirc", 'Ê');
			HttpEncoder.entities.Add("Euml", 'Ë');
			HttpEncoder.entities.Add("Igrave", 'Ì');
			HttpEncoder.entities.Add("Iacute", 'Í');
			HttpEncoder.entities.Add("Icirc", 'Î');
			HttpEncoder.entities.Add("Iuml", 'Ï');
			HttpEncoder.entities.Add("ETH", 'Ð');
			HttpEncoder.entities.Add("Ntilde", 'Ñ');
			HttpEncoder.entities.Add("Ograve", 'Ò');
			HttpEncoder.entities.Add("Oacute", 'Ó');
			HttpEncoder.entities.Add("Ocirc", 'Ô');
			HttpEncoder.entities.Add("Otilde", 'Õ');
			HttpEncoder.entities.Add("Ouml", 'Ö');
			HttpEncoder.entities.Add("times", '×');
			HttpEncoder.entities.Add("Oslash", 'Ø');
			HttpEncoder.entities.Add("Ugrave", 'Ù');
			HttpEncoder.entities.Add("Uacute", 'Ú');
			HttpEncoder.entities.Add("Ucirc", 'Û');
			HttpEncoder.entities.Add("Uuml", 'Ü');
			HttpEncoder.entities.Add("Yacute", 'Ý');
			HttpEncoder.entities.Add("THORN", 'Þ');
			HttpEncoder.entities.Add("szlig", 'ß');
			HttpEncoder.entities.Add("agrave", 'à');
			HttpEncoder.entities.Add("aacute", 'á');
			HttpEncoder.entities.Add("acirc", 'â');
			HttpEncoder.entities.Add("atilde", 'ã');
			HttpEncoder.entities.Add("auml", 'ä');
			HttpEncoder.entities.Add("aring", 'å');
			HttpEncoder.entities.Add("aelig", 'æ');
			HttpEncoder.entities.Add("ccedil", 'ç');
			HttpEncoder.entities.Add("egrave", 'è');
			HttpEncoder.entities.Add("eacute", 'é');
			HttpEncoder.entities.Add("ecirc", 'ê');
			HttpEncoder.entities.Add("euml", 'ë');
			HttpEncoder.entities.Add("igrave", 'ì');
			HttpEncoder.entities.Add("iacute", 'í');
			HttpEncoder.entities.Add("icirc", 'î');
			HttpEncoder.entities.Add("iuml", 'ï');
			HttpEncoder.entities.Add("eth", 'ð');
			HttpEncoder.entities.Add("ntilde", 'ñ');
			HttpEncoder.entities.Add("ograve", 'ò');
			HttpEncoder.entities.Add("oacute", 'ó');
			HttpEncoder.entities.Add("ocirc", 'ô');
			HttpEncoder.entities.Add("otilde", 'õ');
			HttpEncoder.entities.Add("ouml", 'ö');
			HttpEncoder.entities.Add("divide", '÷');
			HttpEncoder.entities.Add("oslash", 'ø');
			HttpEncoder.entities.Add("ugrave", 'ù');
			HttpEncoder.entities.Add("uacute", 'ú');
			HttpEncoder.entities.Add("ucirc", 'û');
			HttpEncoder.entities.Add("uuml", 'ü');
			HttpEncoder.entities.Add("yacute", 'ý');
			HttpEncoder.entities.Add("thorn", 'þ');
			HttpEncoder.entities.Add("yuml", 'ÿ');
			HttpEncoder.entities.Add("fnof", 'ƒ');
			HttpEncoder.entities.Add("Alpha", 'Α');
			HttpEncoder.entities.Add("Beta", 'Β');
			HttpEncoder.entities.Add("Gamma", 'Γ');
			HttpEncoder.entities.Add("Delta", 'Δ');
			HttpEncoder.entities.Add("Epsilon", 'Ε');
			HttpEncoder.entities.Add("Zeta", 'Ζ');
			HttpEncoder.entities.Add("Eta", 'Η');
			HttpEncoder.entities.Add("Theta", 'Θ');
			HttpEncoder.entities.Add("Iota", 'Ι');
			HttpEncoder.entities.Add("Kappa", 'Κ');
			HttpEncoder.entities.Add("Lambda", 'Λ');
			HttpEncoder.entities.Add("Mu", 'Μ');
			HttpEncoder.entities.Add("Nu", 'Ν');
			HttpEncoder.entities.Add("Xi", 'Ξ');
			HttpEncoder.entities.Add("Omicron", 'Ο');
			HttpEncoder.entities.Add("Pi", 'Π');
			HttpEncoder.entities.Add("Rho", 'Ρ');
			HttpEncoder.entities.Add("Sigma", 'Σ');
			HttpEncoder.entities.Add("Tau", 'Τ');
			HttpEncoder.entities.Add("Upsilon", 'Υ');
			HttpEncoder.entities.Add("Phi", 'Φ');
			HttpEncoder.entities.Add("Chi", 'Χ');
			HttpEncoder.entities.Add("Psi", 'Ψ');
			HttpEncoder.entities.Add("Omega", 'Ω');
			HttpEncoder.entities.Add("alpha", 'α');
			HttpEncoder.entities.Add("beta", 'β');
			HttpEncoder.entities.Add("gamma", 'γ');
			HttpEncoder.entities.Add("delta", 'δ');
			HttpEncoder.entities.Add("epsilon", 'ε');
			HttpEncoder.entities.Add("zeta", 'ζ');
			HttpEncoder.entities.Add("eta", 'η');
			HttpEncoder.entities.Add("theta", 'θ');
			HttpEncoder.entities.Add("iota", 'ι');
			HttpEncoder.entities.Add("kappa", 'κ');
			HttpEncoder.entities.Add("lambda", 'λ');
			HttpEncoder.entities.Add("mu", 'μ');
			HttpEncoder.entities.Add("nu", 'ν');
			HttpEncoder.entities.Add("xi", 'ξ');
			HttpEncoder.entities.Add("omicron", 'ο');
			HttpEncoder.entities.Add("pi", 'π');
			HttpEncoder.entities.Add("rho", 'ρ');
			HttpEncoder.entities.Add("sigmaf", 'ς');
			HttpEncoder.entities.Add("sigma", 'σ');
			HttpEncoder.entities.Add("tau", 'τ');
			HttpEncoder.entities.Add("upsilon", 'υ');
			HttpEncoder.entities.Add("phi", 'φ');
			HttpEncoder.entities.Add("chi", 'χ');
			HttpEncoder.entities.Add("psi", 'ψ');
			HttpEncoder.entities.Add("omega", 'ω');
			HttpEncoder.entities.Add("thetasym", 'ϑ');
			HttpEncoder.entities.Add("upsih", 'ϒ');
			HttpEncoder.entities.Add("piv", 'ϖ');
			HttpEncoder.entities.Add("bull", '•');
			HttpEncoder.entities.Add("hellip", '…');
			HttpEncoder.entities.Add("prime", '′');
			HttpEncoder.entities.Add("Prime", '″');
			HttpEncoder.entities.Add("oline", '‾');
			HttpEncoder.entities.Add("frasl", '⁄');
			HttpEncoder.entities.Add("weierp", '℘');
			HttpEncoder.entities.Add("image", 'ℑ');
			HttpEncoder.entities.Add("real", 'ℜ');
			HttpEncoder.entities.Add("trade", '™');
			HttpEncoder.entities.Add("alefsym", 'ℵ');
			HttpEncoder.entities.Add("larr", '←');
			HttpEncoder.entities.Add("uarr", '↑');
			HttpEncoder.entities.Add("rarr", '→');
			HttpEncoder.entities.Add("darr", '↓');
			HttpEncoder.entities.Add("harr", '↔');
			HttpEncoder.entities.Add("crarr", '↵');
			HttpEncoder.entities.Add("lArr", '⇐');
			HttpEncoder.entities.Add("uArr", '⇑');
			HttpEncoder.entities.Add("rArr", '⇒');
			HttpEncoder.entities.Add("dArr", '⇓');
			HttpEncoder.entities.Add("hArr", '⇔');
			HttpEncoder.entities.Add("forall", '∀');
			HttpEncoder.entities.Add("part", '∂');
			HttpEncoder.entities.Add("exist", '∃');
			HttpEncoder.entities.Add("empty", '∅');
			HttpEncoder.entities.Add("nabla", '∇');
			HttpEncoder.entities.Add("isin", '∈');
			HttpEncoder.entities.Add("notin", '∉');
			HttpEncoder.entities.Add("ni", '∋');
			HttpEncoder.entities.Add("prod", '∏');
			HttpEncoder.entities.Add("sum", '∑');
			HttpEncoder.entities.Add("minus", '−');
			HttpEncoder.entities.Add("lowast", '∗');
			HttpEncoder.entities.Add("radic", '√');
			HttpEncoder.entities.Add("prop", '∝');
			HttpEncoder.entities.Add("infin", '∞');
			HttpEncoder.entities.Add("ang", '∠');
			HttpEncoder.entities.Add("and", '∧');
			HttpEncoder.entities.Add("or", '∨');
			HttpEncoder.entities.Add("cap", '∩');
			HttpEncoder.entities.Add("cup", '∪');
			HttpEncoder.entities.Add("int", '∫');
			HttpEncoder.entities.Add("there4", '∴');
			HttpEncoder.entities.Add("sim", '∼');
			HttpEncoder.entities.Add("cong", '≅');
			HttpEncoder.entities.Add("asymp", '≈');
			HttpEncoder.entities.Add("ne", '≠');
			HttpEncoder.entities.Add("equiv", '≡');
			HttpEncoder.entities.Add("le", '≤');
			HttpEncoder.entities.Add("ge", '≥');
			HttpEncoder.entities.Add("sub", '⊂');
			HttpEncoder.entities.Add("sup", '⊃');
			HttpEncoder.entities.Add("nsub", '⊄');
			HttpEncoder.entities.Add("sube", '⊆');
			HttpEncoder.entities.Add("supe", '⊇');
			HttpEncoder.entities.Add("oplus", '⊕');
			HttpEncoder.entities.Add("otimes", '⊗');
			HttpEncoder.entities.Add("perp", '⊥');
			HttpEncoder.entities.Add("sdot", '⋅');
			HttpEncoder.entities.Add("lceil", '⌈');
			HttpEncoder.entities.Add("rceil", '⌉');
			HttpEncoder.entities.Add("lfloor", '⌊');
			HttpEncoder.entities.Add("rfloor", '⌋');
			HttpEncoder.entities.Add("lang", '〈');
			HttpEncoder.entities.Add("rang", '〉');
			HttpEncoder.entities.Add("loz", '◊');
			HttpEncoder.entities.Add("spades", '♠');
			HttpEncoder.entities.Add("clubs", '♣');
			HttpEncoder.entities.Add("hearts", '♥');
			HttpEncoder.entities.Add("diams", '♦');
			HttpEncoder.entities.Add("quot", '"');
			HttpEncoder.entities.Add("amp", '&');
			HttpEncoder.entities.Add("lt", '<');
			HttpEncoder.entities.Add("gt", '>');
			HttpEncoder.entities.Add("OElig", 'Œ');
			HttpEncoder.entities.Add("oelig", 'œ');
			HttpEncoder.entities.Add("Scaron", 'Š');
			HttpEncoder.entities.Add("scaron", 'š');
			HttpEncoder.entities.Add("Yuml", 'Ÿ');
			HttpEncoder.entities.Add("circ", 'ˆ');
			HttpEncoder.entities.Add("tilde", '˜');
			HttpEncoder.entities.Add("ensp", '\u2002');
			HttpEncoder.entities.Add("emsp", '\u2003');
			HttpEncoder.entities.Add("thinsp", '\u2009');
			HttpEncoder.entities.Add("zwnj", '‌');
			HttpEncoder.entities.Add("zwj", '‍');
			HttpEncoder.entities.Add("lrm", '‎');
			HttpEncoder.entities.Add("rlm", '‏');
			HttpEncoder.entities.Add("ndash", '–');
			HttpEncoder.entities.Add("mdash", '—');
			HttpEncoder.entities.Add("lsquo", '‘');
			HttpEncoder.entities.Add("rsquo", '’');
			HttpEncoder.entities.Add("sbquo", '‚');
			HttpEncoder.entities.Add("ldquo", '“');
			HttpEncoder.entities.Add("rdquo", '”');
			HttpEncoder.entities.Add("bdquo", '„');
			HttpEncoder.entities.Add("dagger", '†');
			HttpEncoder.entities.Add("Dagger", '‡');
			HttpEncoder.entities.Add("permil", '‰');
			HttpEncoder.entities.Add("lsaquo", '‹');
			HttpEncoder.entities.Add("rsaquo", '›');
			HttpEncoder.entities.Add("euro", '€');
		}

		// Token: 0x040002A8 RID: 680
		private static char[] hexChars = "0123456789abcdef".ToCharArray();

		// Token: 0x040002A9 RID: 681
		private static object entitiesLock = new object();

		// Token: 0x040002AA RID: 682
		private static SortedDictionary<string, char> entities;

		// Token: 0x040002AB RID: 683
		private static HttpEncoder defaultEncoder = new HttpEncoder();

		// Token: 0x040002AC RID: 684
		private static HttpEncoder currentEncoder = HttpEncoder.defaultEncoder;
	}
}
