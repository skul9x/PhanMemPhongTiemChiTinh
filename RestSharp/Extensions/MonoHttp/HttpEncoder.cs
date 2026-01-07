using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RestSharp.Extensions.MonoHttp
{
	// Token: 0x02000029 RID: 41
	internal class HttpEncoder
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00005E88 File Offset: 0x00004088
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00005ED4 File Offset: 0x000040D4
		public static HttpEncoder Current
		{
			get
			{
				return HttpEncoder.currentEncoder;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00005EDB File Offset: 0x000040DB
		public static HttpEncoder Default
		{
			get
			{
				return HttpEncoder.defaultEncoder;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005F11 File Offset: 0x00004111
		internal static void HeaderNameValueEncode(string headerName, string headerValue, out string encodedHeaderName, out string encodedHeaderValue)
		{
			encodedHeaderName = (string.IsNullOrEmpty(headerName) ? headerName : HttpEncoder.EncodeHeaderString(headerName));
			encodedHeaderValue = (string.IsNullOrEmpty(headerValue) ? headerValue : HttpEncoder.EncodeHeaderString(headerValue));
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00005F39 File Offset: 0x00004139
		private static void StringBuilderAppend(string s, ref StringBuilder sb)
		{
			if (sb == null)
			{
				sb = new StringBuilder(s);
				return;
			}
			sb.Append(s);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00005F54 File Offset: 0x00004154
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
			if (stringBuilder == null)
			{
				return input;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005FB0 File Offset: 0x000041B0
		internal static string UrlPathEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			MemoryStream memoryStream = new MemoryStream();
			int length = value.Length;
			for (int i = 0; i < length; i++)
			{
				HttpEncoder.UrlPathEncodeChar(value[i], memoryStream);
			}
			byte[] array = memoryStream.ToArray();
			return Encoding.ASCII.GetString(array, 0, array.Length);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006004 File Offset: 0x00004204
		internal static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			int num = bytes.Length;
			if (num == 0)
			{
				return new byte[0];
			}
			if (offset < 0 || offset >= num)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > num - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			MemoryStream memoryStream = new MemoryStream(count);
			int num2 = offset + count;
			for (int i = offset; i < num2; i++)
			{
				HttpEncoder.UrlEncodeChar((char)bytes[i], memoryStream, false);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000607C File Offset: 0x0000427C
		internal static string HtmlEncode(string s)
		{
			if (s == null)
			{
				return null;
			}
			if (s.Length == 0)
			{
				return string.Empty;
			}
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
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int length = s.Length;
			int j = 0;
			while (j < length)
			{
				char c2 = s[j];
				if (c2 <= '&')
				{
					if (c2 != '"')
					{
						if (c2 != '&')
						{
							goto IL_118;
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
						goto IL_118;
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
							goto IL_118;
						case '＞':
							stringBuilder.Append("&#65310;");
							break;
						default:
							goto IL_118;
						}
						break;
					}
				}
				IL_16E:
				j++;
				continue;
				IL_118:
				char c3 = s[j];
				if (c3 > '\u009f' && c3 < 'Ā')
				{
					stringBuilder.Append("&#");
					StringBuilder stringBuilder2 = stringBuilder;
					int num = (int)c3;
					stringBuilder2.Append(num.ToString(Helpers.InvariantCulture));
					stringBuilder.Append(";");
					goto IL_16E;
				}
				stringBuilder.Append(c3);
				goto IL_16E;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000620C File Offset: 0x0000440C
		internal static string HtmlAttributeEncode(string s)
		{
			if (s == null)
			{
				return null;
			}
			if (s.Length == 0)
			{
				return string.Empty;
			}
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
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int length = s.Length;
			for (int j = 0; j < length; j++)
			{
				char c2 = s[j];
				if (c2 != '"')
				{
					if (c2 != '&')
					{
						if (c2 != '<')
						{
							stringBuilder.Append(s[j]);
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
			return stringBuilder.ToString();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000062DC File Offset: 0x000044DC
		internal static string HtmlDecode(string s)
		{
			if (s == null)
			{
				return null;
			}
			if (s.Length == 0)
			{
				return string.Empty;
			}
			if (s.IndexOf('&') == -1)
			{
				return s;
			}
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
						stringBuilder.Append(num2.ToString(Helpers.InvariantCulture));
						flag2 = false;
					}
					stringBuilder2.Append(stringBuilder);
					stringBuilder.Length = 0;
					stringBuilder.Append('&');
				}
				else
				{
					switch (num)
					{
					case 1:
						if (c == ';')
						{
							num = 0;
							stringBuilder2.Append(stringBuilder);
							stringBuilder2.Append(c);
							stringBuilder.Length = 0;
						}
						else
						{
							num2 = 0;
							flag = false;
							num = ((c != '#') ? 2 : 3);
							stringBuilder.Append(c);
						}
						break;
					case 2:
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
						break;
					case 3:
						if (c == ';')
						{
							if (num2 > 65535)
							{
								stringBuilder2.Append("&#");
								stringBuilder2.Append(num2.ToString(Helpers.InvariantCulture));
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
								stringBuilder.Append(num2.ToString(Helpers.InvariantCulture));
								flag2 = false;
							}
							stringBuilder.Append(c);
						}
						break;
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append(stringBuilder);
			}
			else if (flag2)
			{
				stringBuilder2.Append(num2.ToString(Helpers.InvariantCulture));
			}
			return stringBuilder2.ToString();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006586 File Offset: 0x00004786
		internal static bool NotEncoded(char c)
		{
			return c == '!' || c == '(' || c == ')' || c == '*' || c == '-' || c == '.' || c == '_';
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000065B0 File Offset: 0x000047B0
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
				return;
			}
			if (c > ' ' && HttpEncoder.NotEncoded(c))
			{
				result.WriteByte((byte)c);
				return;
			}
			if (c == ' ')
			{
				result.WriteByte(43);
				return;
			}
			if (c < '0' || (c < 'A' && c > '9') || (c > 'Z' && c < 'a') || c > 'z')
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
				int num2 = (int)(c >> 4);
				result.WriteByte((byte)HttpEncoder.hexChars[num2]);
				num2 = (int)(c & '\u000f');
				result.WriteByte((byte)HttpEncoder.hexChars[num2]);
				return;
			}
			result.WriteByte((byte)c);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000066CC File Offset: 0x000048CC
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
				return;
			}
			if (c == ' ')
			{
				result.WriteByte(37);
				result.WriteByte(50);
				result.WriteByte(48);
				return;
			}
			result.WriteByte((byte)c);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000675C File Offset: 0x0000495C
		private static void InitEntities()
		{
			HttpEncoder.entities = new SortedDictionary<string, char>(StringComparer.Ordinal)
			{
				{
					"nbsp",
					'\u00a0'
				},
				{
					"iexcl",
					'¡'
				},
				{
					"cent",
					'¢'
				},
				{
					"pound",
					'£'
				},
				{
					"curren",
					'¤'
				},
				{
					"yen",
					'¥'
				},
				{
					"brvbar",
					'¦'
				},
				{
					"sect",
					'§'
				},
				{
					"uml",
					'¨'
				},
				{
					"copy",
					'©'
				},
				{
					"ordf",
					'ª'
				},
				{
					"laquo",
					'«'
				},
				{
					"not",
					'¬'
				},
				{
					"shy",
					'­'
				},
				{
					"reg",
					'®'
				},
				{
					"macr",
					'¯'
				},
				{
					"deg",
					'°'
				},
				{
					"plusmn",
					'±'
				},
				{
					"sup2",
					'²'
				},
				{
					"sup3",
					'³'
				},
				{
					"acute",
					'´'
				},
				{
					"micro",
					'µ'
				},
				{
					"para",
					'¶'
				},
				{
					"middot",
					'·'
				},
				{
					"cedil",
					'¸'
				},
				{
					"sup1",
					'¹'
				},
				{
					"ordm",
					'º'
				},
				{
					"raquo",
					'»'
				},
				{
					"frac14",
					'¼'
				},
				{
					"frac12",
					'½'
				},
				{
					"frac34",
					'¾'
				},
				{
					"iquest",
					'¿'
				},
				{
					"Agrave",
					'À'
				},
				{
					"Aacute",
					'Á'
				},
				{
					"Acirc",
					'Â'
				},
				{
					"Atilde",
					'Ã'
				},
				{
					"Auml",
					'Ä'
				},
				{
					"Aring",
					'Å'
				},
				{
					"AElig",
					'Æ'
				},
				{
					"Ccedil",
					'Ç'
				},
				{
					"Egrave",
					'È'
				},
				{
					"Eacute",
					'É'
				},
				{
					"Ecirc",
					'Ê'
				},
				{
					"Euml",
					'Ë'
				},
				{
					"Igrave",
					'Ì'
				},
				{
					"Iacute",
					'Í'
				},
				{
					"Icirc",
					'Î'
				},
				{
					"Iuml",
					'Ï'
				},
				{
					"ETH",
					'Ð'
				},
				{
					"Ntilde",
					'Ñ'
				},
				{
					"Ograve",
					'Ò'
				},
				{
					"Oacute",
					'Ó'
				},
				{
					"Ocirc",
					'Ô'
				},
				{
					"Otilde",
					'Õ'
				},
				{
					"Ouml",
					'Ö'
				},
				{
					"times",
					'×'
				},
				{
					"Oslash",
					'Ø'
				},
				{
					"Ugrave",
					'Ù'
				},
				{
					"Uacute",
					'Ú'
				},
				{
					"Ucirc",
					'Û'
				},
				{
					"Uuml",
					'Ü'
				},
				{
					"Yacute",
					'Ý'
				},
				{
					"THORN",
					'Þ'
				},
				{
					"szlig",
					'ß'
				},
				{
					"agrave",
					'à'
				},
				{
					"aacute",
					'á'
				},
				{
					"acirc",
					'â'
				},
				{
					"atilde",
					'ã'
				},
				{
					"auml",
					'ä'
				},
				{
					"aring",
					'å'
				},
				{
					"aelig",
					'æ'
				},
				{
					"ccedil",
					'ç'
				},
				{
					"egrave",
					'è'
				},
				{
					"eacute",
					'é'
				},
				{
					"ecirc",
					'ê'
				},
				{
					"euml",
					'ë'
				},
				{
					"igrave",
					'ì'
				},
				{
					"iacute",
					'í'
				},
				{
					"icirc",
					'î'
				},
				{
					"iuml",
					'ï'
				},
				{
					"eth",
					'ð'
				},
				{
					"ntilde",
					'ñ'
				},
				{
					"ograve",
					'ò'
				},
				{
					"oacute",
					'ó'
				},
				{
					"ocirc",
					'ô'
				},
				{
					"otilde",
					'õ'
				},
				{
					"ouml",
					'ö'
				},
				{
					"divide",
					'÷'
				},
				{
					"oslash",
					'ø'
				},
				{
					"ugrave",
					'ù'
				},
				{
					"uacute",
					'ú'
				},
				{
					"ucirc",
					'û'
				},
				{
					"uuml",
					'ü'
				},
				{
					"yacute",
					'ý'
				},
				{
					"thorn",
					'þ'
				},
				{
					"yuml",
					'ÿ'
				},
				{
					"fnof",
					'ƒ'
				},
				{
					"Alpha",
					'Α'
				},
				{
					"Beta",
					'Β'
				},
				{
					"Gamma",
					'Γ'
				},
				{
					"Delta",
					'Δ'
				},
				{
					"Epsilon",
					'Ε'
				},
				{
					"Zeta",
					'Ζ'
				},
				{
					"Eta",
					'Η'
				},
				{
					"Theta",
					'Θ'
				},
				{
					"Iota",
					'Ι'
				},
				{
					"Kappa",
					'Κ'
				},
				{
					"Lambda",
					'Λ'
				},
				{
					"Mu",
					'Μ'
				},
				{
					"Nu",
					'Ν'
				},
				{
					"Xi",
					'Ξ'
				},
				{
					"Omicron",
					'Ο'
				},
				{
					"Pi",
					'Π'
				},
				{
					"Rho",
					'Ρ'
				},
				{
					"Sigma",
					'Σ'
				},
				{
					"Tau",
					'Τ'
				},
				{
					"Upsilon",
					'Υ'
				},
				{
					"Phi",
					'Φ'
				},
				{
					"Chi",
					'Χ'
				},
				{
					"Psi",
					'Ψ'
				},
				{
					"Omega",
					'Ω'
				},
				{
					"alpha",
					'α'
				},
				{
					"beta",
					'β'
				},
				{
					"gamma",
					'γ'
				},
				{
					"delta",
					'δ'
				},
				{
					"epsilon",
					'ε'
				},
				{
					"zeta",
					'ζ'
				},
				{
					"eta",
					'η'
				},
				{
					"theta",
					'θ'
				},
				{
					"iota",
					'ι'
				},
				{
					"kappa",
					'κ'
				},
				{
					"lambda",
					'λ'
				},
				{
					"mu",
					'μ'
				},
				{
					"nu",
					'ν'
				},
				{
					"xi",
					'ξ'
				},
				{
					"omicron",
					'ο'
				},
				{
					"pi",
					'π'
				},
				{
					"rho",
					'ρ'
				},
				{
					"sigmaf",
					'ς'
				},
				{
					"sigma",
					'σ'
				},
				{
					"tau",
					'τ'
				},
				{
					"upsilon",
					'υ'
				},
				{
					"phi",
					'φ'
				},
				{
					"chi",
					'χ'
				},
				{
					"psi",
					'ψ'
				},
				{
					"omega",
					'ω'
				},
				{
					"thetasym",
					'ϑ'
				},
				{
					"upsih",
					'ϒ'
				},
				{
					"piv",
					'ϖ'
				},
				{
					"bull",
					'•'
				},
				{
					"hellip",
					'…'
				},
				{
					"prime",
					'′'
				},
				{
					"Prime",
					'″'
				},
				{
					"oline",
					'‾'
				},
				{
					"frasl",
					'⁄'
				},
				{
					"weierp",
					'℘'
				},
				{
					"image",
					'ℑ'
				},
				{
					"real",
					'ℜ'
				},
				{
					"trade",
					'™'
				},
				{
					"alefsym",
					'ℵ'
				},
				{
					"larr",
					'←'
				},
				{
					"uarr",
					'↑'
				},
				{
					"rarr",
					'→'
				},
				{
					"darr",
					'↓'
				},
				{
					"harr",
					'↔'
				},
				{
					"crarr",
					'↵'
				},
				{
					"lArr",
					'⇐'
				},
				{
					"uArr",
					'⇑'
				},
				{
					"rArr",
					'⇒'
				},
				{
					"dArr",
					'⇓'
				},
				{
					"hArr",
					'⇔'
				},
				{
					"forall",
					'∀'
				},
				{
					"part",
					'∂'
				},
				{
					"exist",
					'∃'
				},
				{
					"empty",
					'∅'
				},
				{
					"nabla",
					'∇'
				},
				{
					"isin",
					'∈'
				},
				{
					"notin",
					'∉'
				},
				{
					"ni",
					'∋'
				},
				{
					"prod",
					'∏'
				},
				{
					"sum",
					'∑'
				},
				{
					"minus",
					'−'
				},
				{
					"lowast",
					'∗'
				},
				{
					"radic",
					'√'
				},
				{
					"prop",
					'∝'
				},
				{
					"infin",
					'∞'
				},
				{
					"ang",
					'∠'
				},
				{
					"and",
					'∧'
				},
				{
					"or",
					'∨'
				},
				{
					"cap",
					'∩'
				},
				{
					"cup",
					'∪'
				},
				{
					"int",
					'∫'
				},
				{
					"there4",
					'∴'
				},
				{
					"sim",
					'∼'
				},
				{
					"cong",
					'≅'
				},
				{
					"asymp",
					'≈'
				},
				{
					"ne",
					'≠'
				},
				{
					"equiv",
					'≡'
				},
				{
					"le",
					'≤'
				},
				{
					"ge",
					'≥'
				},
				{
					"sub",
					'⊂'
				},
				{
					"sup",
					'⊃'
				},
				{
					"nsub",
					'⊄'
				},
				{
					"sube",
					'⊆'
				},
				{
					"supe",
					'⊇'
				},
				{
					"oplus",
					'⊕'
				},
				{
					"otimes",
					'⊗'
				},
				{
					"perp",
					'⊥'
				},
				{
					"sdot",
					'⋅'
				},
				{
					"lceil",
					'⌈'
				},
				{
					"rceil",
					'⌉'
				},
				{
					"lfloor",
					'⌊'
				},
				{
					"rfloor",
					'⌋'
				},
				{
					"lang",
					'〈'
				},
				{
					"rang",
					'〉'
				},
				{
					"loz",
					'◊'
				},
				{
					"spades",
					'♠'
				},
				{
					"clubs",
					'♣'
				},
				{
					"hearts",
					'♥'
				},
				{
					"diams",
					'♦'
				},
				{
					"quot",
					'"'
				},
				{
					"amp",
					'&'
				},
				{
					"lt",
					'<'
				},
				{
					"gt",
					'>'
				},
				{
					"OElig",
					'Œ'
				},
				{
					"oelig",
					'œ'
				},
				{
					"Scaron",
					'Š'
				},
				{
					"scaron",
					'š'
				},
				{
					"Yuml",
					'Ÿ'
				},
				{
					"circ",
					'ˆ'
				},
				{
					"tilde",
					'˜'
				},
				{
					"ensp",
					'\u2002'
				},
				{
					"emsp",
					'\u2003'
				},
				{
					"thinsp",
					'\u2009'
				},
				{
					"zwnj",
					'‌'
				},
				{
					"zwj",
					'‍'
				},
				{
					"lrm",
					'‎'
				},
				{
					"rlm",
					'‏'
				},
				{
					"ndash",
					'–'
				},
				{
					"mdash",
					'—'
				},
				{
					"lsquo",
					'‘'
				},
				{
					"rsquo",
					'’'
				},
				{
					"sbquo",
					'‚'
				},
				{
					"ldquo",
					'“'
				},
				{
					"rdquo",
					'”'
				},
				{
					"bdquo",
					'„'
				},
				{
					"dagger",
					'†'
				},
				{
					"Dagger",
					'‡'
				},
				{
					"permil",
					'‰'
				},
				{
					"lsaquo",
					'‹'
				},
				{
					"rsaquo",
					'›'
				},
				{
					"euro",
					'€'
				}
			};
		}

		// Token: 0x040000A8 RID: 168
		private static readonly char[] hexChars = "0123456789abcdef".ToCharArray();

		// Token: 0x040000A9 RID: 169
		private static readonly object entitiesLock = new object();

		// Token: 0x040000AA RID: 170
		private static SortedDictionary<string, char> entities;

		// Token: 0x040000AB RID: 171
		private static readonly HttpEncoder defaultEncoder = new HttpEncoder();

		// Token: 0x040000AC RID: 172
		private static readonly HttpEncoder currentEncoder = HttpEncoder.defaultEncoder;
	}
}
