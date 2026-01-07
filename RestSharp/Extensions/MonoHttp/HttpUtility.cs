using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Text;

namespace RestSharp.Extensions.MonoHttp
{
	// Token: 0x0200002A RID: 42
	public sealed class HttpUtility
	{
		// Token: 0x06000163 RID: 355 RVA: 0x00007736 File Offset: 0x00005936
		public static void HtmlAttributeEncode(string s, TextWriter output)
		{
			if (output == null)
			{
				throw new NullReferenceException(".NET emulation");
			}
			output.Write(HttpEncoder.HtmlAttributeEncode(s));
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007752 File Offset: 0x00005952
		public static string HtmlAttributeEncode(string s)
		{
			return HttpEncoder.HtmlAttributeEncode(s);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000775A File Offset: 0x0000595A
		public static string UrlDecode(string str)
		{
			return HttpUtility.UrlDecode(str, Encoding.UTF8);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007767 File Offset: 0x00005967
		private static char[] GetChars(MemoryStream b, Encoding e)
		{
			return e.GetChars(b.GetBuffer(), 0, (int)b.Length);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007780 File Offset: 0x00005980
		private static void WriteCharBytes(IList buf, char ch, Encoding e)
		{
			if (ch > 'ÿ')
			{
				foreach (byte b in e.GetBytes(new char[]
				{
					ch
				}))
				{
					buf.Add(b);
				}
				return;
			}
			buf.Add((byte)ch);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000077D8 File Offset: 0x000059D8
		public static string UrlDecode(string s, Encoding e)
		{
			if (s == null)
			{
				return null;
			}
			if (s.IndexOf('%') == -1 && s.IndexOf('+') == -1)
			{
				return s;
			}
			if (e == null)
			{
				e = Encoding.UTF8;
			}
			long num = (long)s.Length;
			List<byte> list = new List<byte>();
			int num2 = 0;
			while ((long)num2 < num)
			{
				char c = s[num2];
				if (c == '%' && (long)(num2 + 2) < num && s[num2 + 1] != '%')
				{
					int @char;
					if (s[num2 + 1] == 'u' && (long)(num2 + 5) < num)
					{
						@char = HttpUtility.GetChar(s, num2 + 2, 4);
						if (@char != -1)
						{
							HttpUtility.WriteCharBytes(list, (char)@char, e);
							num2 += 5;
						}
						else
						{
							HttpUtility.WriteCharBytes(list, '%', e);
						}
					}
					else if ((@char = HttpUtility.GetChar(s, num2 + 1, 2)) != -1)
					{
						HttpUtility.WriteCharBytes(list, (char)@char, e);
						num2 += 2;
					}
					else
					{
						HttpUtility.WriteCharBytes(list, '%', e);
					}
				}
				else if (c == '+')
				{
					HttpUtility.WriteCharBytes(list, ' ', e);
				}
				else
				{
					HttpUtility.WriteCharBytes(list, c, e);
				}
				num2++;
			}
			byte[] array = list.ToArray();
			return e.GetString(array, 0, array.Length);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000078E6 File Offset: 0x00005AE6
		public static string UrlDecode(byte[] bytes, Encoding e)
		{
			if (bytes == null)
			{
				return null;
			}
			return HttpUtility.UrlDecode(bytes, 0, bytes.Length, e);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000078F8 File Offset: 0x00005AF8
		private static int GetInt(byte b)
		{
			if (b >= 48 && b <= 57)
			{
				return (int)(b - 48);
			}
			if (b >= 97 && b <= 102)
			{
				return (int)(b - 97 + 10);
			}
			if (b >= 65 && b <= 70)
			{
				return (int)(b - 65 + 10);
			}
			return -1;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000793C File Offset: 0x00005B3C
		private static int GetChar(byte[] bytes, int offset, int length)
		{
			int num = 0;
			int num2 = length + offset;
			for (int i = offset; i < num2; i++)
			{
				int @int = HttpUtility.GetInt(bytes[i]);
				if (@int == -1)
				{
					return -1;
				}
				num = (num << 4) + @int;
			}
			return num;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00007974 File Offset: 0x00005B74
		private static int GetChar(string str, int offset, int length)
		{
			int num = 0;
			int num2 = length + offset;
			for (int i = offset; i < num2; i++)
			{
				char c = str[i];
				if (c > '\u007f')
				{
					return -1;
				}
				int @int = HttpUtility.GetInt((byte)c);
				if (@int == -1)
				{
					return -1;
				}
				num = (num << 4) + @int;
			}
			return num;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000079BC File Offset: 0x00005BBC
		public static string UrlDecode(byte[] bytes, int offset, int count, Encoding e)
		{
			if (bytes == null)
			{
				return null;
			}
			if (count == 0)
			{
				return string.Empty;
			}
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			if (offset < 0 || offset > bytes.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || offset + count > bytes.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			StringBuilder stringBuilder = new StringBuilder();
			MemoryStream memoryStream = new MemoryStream();
			int num = count + offset;
			int i = offset;
			while (i < num)
			{
				if (bytes[i] != 37 || i + 2 >= count || bytes[i + 1] == 37)
				{
					goto IL_E4;
				}
				if (bytes[i + 1] == 117 && i + 5 < num)
				{
					if (memoryStream.Length > 0L)
					{
						stringBuilder.Append(HttpUtility.GetChars(memoryStream, e));
						memoryStream.SetLength(0L);
					}
					int @char = HttpUtility.GetChar(bytes, i + 2, 4);
					if (@char == -1)
					{
						goto IL_E4;
					}
					stringBuilder.Append((char)@char);
					i += 5;
				}
				else
				{
					int @char;
					if ((@char = HttpUtility.GetChar(bytes, i + 1, 2)) == -1)
					{
						goto IL_E4;
					}
					memoryStream.WriteByte((byte)@char);
					i += 2;
				}
				IL_120:
				i++;
				continue;
				IL_E4:
				if (memoryStream.Length > 0L)
				{
					stringBuilder.Append(HttpUtility.GetChars(memoryStream, e));
					memoryStream.SetLength(0L);
				}
				if (bytes[i] == 43)
				{
					stringBuilder.Append(' ');
					goto IL_120;
				}
				stringBuilder.Append((char)bytes[i]);
				goto IL_120;
			}
			if (memoryStream.Length > 0L)
			{
				stringBuilder.Append(HttpUtility.GetChars(memoryStream, e));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00007B12 File Offset: 0x00005D12
		public static byte[] UrlDecodeToBytes(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			return HttpUtility.UrlDecodeToBytes(bytes, 0, bytes.Length);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007B23 File Offset: 0x00005D23
		public static byte[] UrlDecodeToBytes(string str)
		{
			return HttpUtility.UrlDecodeToBytes(str, Encoding.UTF8);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00007B30 File Offset: 0x00005D30
		public static byte[] UrlDecodeToBytes(string str, Encoding e)
		{
			if (str == null)
			{
				return null;
			}
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			return HttpUtility.UrlDecodeToBytes(e.GetBytes(str));
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007B54 File Offset: 0x00005D54
		public static byte[] UrlDecodeToBytes(byte[] bytes, int offset, int count)
		{
			if (bytes == null)
			{
				return null;
			}
			if (count == 0)
			{
				return new byte[0];
			}
			int num = bytes.Length;
			if (offset < 0 || offset >= num)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || offset > num - count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			MemoryStream memoryStream = new MemoryStream();
			int num2 = offset + count;
			for (int i = offset; i < num2; i++)
			{
				char c = (char)bytes[i];
				if (c == '+')
				{
					c = ' ';
				}
				else if (c == '%' && i < num2 - 2)
				{
					int @char = HttpUtility.GetChar(bytes, i + 1, 2);
					if (@char != -1)
					{
						c = (char)@char;
						i += 2;
					}
				}
				memoryStream.WriteByte((byte)c);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public static string UrlEncode(string str)
		{
			return HttpUtility.UrlEncode(str, Encoding.UTF8);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007C08 File Offset: 0x00005E08
		public static string UrlEncode(string s, Encoding enc)
		{
			if (s == null)
			{
				return null;
			}
			if (s == string.Empty)
			{
				return string.Empty;
			}
			bool flag = false;
			int length = s.Length;
			for (int i = 0; i < length; i++)
			{
				char c = s[i];
				if ((c < '0' || (c < 'A' && c > '9') || (c > 'Z' && c < 'a') || c > 'z') && !HttpEncoder.NotEncoded(c))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return s;
			}
			byte[] bytes = new byte[enc.GetMaxByteCount(s.Length)];
			int bytes2 = enc.GetBytes(s, 0, s.Length, bytes, 0);
			byte[] array = HttpUtility.UrlEncodeToBytes(bytes, 0, bytes2);
			return Encoding.ASCII.GetString(array, 0, array.Length);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00007CBC File Offset: 0x00005EBC
		public static string UrlEncode(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			if (bytes.Length == 0)
			{
				return string.Empty;
			}
			byte[] array = HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length);
			return Encoding.ASCII.GetString(array, 0, array.Length);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00007CF4 File Offset: 0x00005EF4
		public static string UrlEncode(byte[] bytes, int offset, int count)
		{
			if (bytes == null)
			{
				return null;
			}
			if (bytes.Length == 0)
			{
				return string.Empty;
			}
			byte[] array = HttpUtility.UrlEncodeToBytes(bytes, offset, count);
			return Encoding.ASCII.GetString(array, 0, array.Length);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00007D29 File Offset: 0x00005F29
		public static byte[] UrlEncodeToBytes(string str)
		{
			return HttpUtility.UrlEncodeToBytes(str, Encoding.UTF8);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007D38 File Offset: 0x00005F38
		public static byte[] UrlEncodeToBytes(string str, Encoding e)
		{
			if (str == null)
			{
				return null;
			}
			if (str.Length == 0)
			{
				return new byte[0];
			}
			byte[] bytes = e.GetBytes(str);
			return HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007D6B File Offset: 0x00005F6B
		public static byte[] UrlEncodeToBytes(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			if (bytes.Length == 0)
			{
				return new byte[0];
			}
			return HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00007D88 File Offset: 0x00005F88
		public static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
		{
			if (bytes == null)
			{
				return null;
			}
			return HttpEncoder.UrlEncodeToBytes(bytes, offset, count);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00007D98 File Offset: 0x00005F98
		public static string UrlEncodeUnicode(string str)
		{
			if (str == null)
			{
				return null;
			}
			byte[] array = HttpUtility.UrlEncodeUnicodeToBytes(str);
			return Encoding.ASCII.GetString(array, 0, array.Length);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007DC0 File Offset: 0x00005FC0
		public static byte[] UrlEncodeUnicodeToBytes(string str)
		{
			if (str == null)
			{
				return null;
			}
			if (str.Length == 0)
			{
				return new byte[0];
			}
			MemoryStream memoryStream = new MemoryStream(str.Length);
			foreach (char c in str)
			{
				HttpEncoder.UrlEncodeChar(c, memoryStream, true);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007E16 File Offset: 0x00006016
		public static string HtmlDecode(string s)
		{
			return HttpEncoder.HtmlDecode(s);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00007E1E File Offset: 0x0000601E
		public static void HtmlDecode(string s, TextWriter output)
		{
			if (output == null)
			{
				throw new NullReferenceException(".NET emulation");
			}
			if (!string.IsNullOrEmpty(s))
			{
				output.Write(HttpEncoder.HtmlDecode(s));
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007E42 File Offset: 0x00006042
		public static string HtmlEncode(string s)
		{
			return HttpEncoder.HtmlEncode(s);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007E4A File Offset: 0x0000604A
		public static void HtmlEncode(string s, TextWriter output)
		{
			if (output == null)
			{
				throw new NullReferenceException(".NET emulation");
			}
			if (!string.IsNullOrEmpty(s))
			{
				output.Write(HttpEncoder.HtmlEncode(s));
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00007E6E File Offset: 0x0000606E
		public static string UrlPathEncode(string s)
		{
			return HttpEncoder.UrlPathEncode(s);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007E76 File Offset: 0x00006076
		public static NameValueCollection ParseQueryString(string query)
		{
			return HttpUtility.ParseQueryString(query, Encoding.UTF8);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007E84 File Offset: 0x00006084
		public static NameValueCollection ParseQueryString(string query, Encoding encoding)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			if (query.Length == 0 || (query.Length == 1 && query[0] == '?'))
			{
				return new NameValueCollection();
			}
			if (query[0] == '?')
			{
				query = query.Substring(1);
			}
			NameValueCollection result = new HttpUtility.HttpQsCollection();
			HttpUtility.ParseQueryString(query, encoding, result);
			return result;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007EF4 File Offset: 0x000060F4
		internal static void ParseQueryString(string query, Encoding encoding, NameValueCollection result)
		{
			if (query.Length == 0)
			{
				return;
			}
			string text = HttpUtility.HtmlDecode(query);
			int length = text.Length;
			int i = 0;
			bool flag = true;
			while (i <= length)
			{
				int num = -1;
				int num2 = -1;
				for (int j = i; j < length; j++)
				{
					if (num == -1 && text[j] == '=')
					{
						num = j + 1;
					}
					else if (text[j] == '&')
					{
						num2 = j;
						break;
					}
				}
				if (flag)
				{
					flag = false;
					if (text[i] == '?')
					{
						i++;
					}
				}
				string name;
				if (num == -1)
				{
					name = null;
					num = i;
				}
				else
				{
					name = HttpUtility.UrlDecode(text.Substring(i, num - i - 1), encoding);
				}
				if (num2 < 0)
				{
					i = -1;
					num2 = text.Length;
				}
				else
				{
					i = num2 + 1;
				}
				string value = HttpUtility.UrlDecode(text.Substring(num, num2 - num), encoding);
				result.Add(name, value);
				if (i == -1)
				{
					return;
				}
			}
		}

		// Token: 0x0200002B RID: 43
		private sealed class HttpQsCollection : NameValueCollection
		{
			// Token: 0x06000185 RID: 389 RVA: 0x00007FE4 File Offset: 0x000061E4
			public override string ToString()
			{
				int count = this.Count;
				if (count == 0)
				{
					return "";
				}
				StringBuilder stringBuilder = new StringBuilder();
				string[] allKeys = this.AllKeys;
				for (int i = 0; i < count; i++)
				{
					stringBuilder.AppendFormat("{0}={1}&", allKeys[i], base[allKeys[i]]);
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Length--;
				}
				return stringBuilder.ToString();
			}
		}
	}
}
