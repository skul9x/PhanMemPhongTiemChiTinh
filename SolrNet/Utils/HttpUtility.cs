using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;

namespace SolrNet.Utils
{
	// Token: 0x02000149 RID: 329
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class HttpUtility
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x000215FC File Offset: 0x0001F7FC
		public static void HtmlAttributeEncode(string s, TextWriter output)
		{
			if (output == null)
			{
				throw new NullReferenceException(".NET emulation");
			}
			output.Write(HttpEncoder.HtmlAttributeEncode(s));
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00021630 File Offset: 0x0001F830
		public static string HtmlAttributeEncode(string s)
		{
			return HttpEncoder.HtmlAttributeEncode(s);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00021648 File Offset: 0x0001F848
		public static string UrlDecode(string str)
		{
			return HttpUtility.UrlDecode(str, Encoding.UTF8);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00021668 File Offset: 0x0001F868
		private static char[] GetChars(MemoryStream b, Encoding e)
		{
			return e.GetChars(b.GetBuffer(), 0, (int)b.Length);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00021690 File Offset: 0x0001F890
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
			}
			else
			{
				buf.Add((byte)ch);
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000216FC File Offset: 0x0001F8FC
		public static string UrlDecode(string s, Encoding e)
		{
			string result;
			if (null == s)
			{
				result = null;
			}
			else if (s.IndexOf('%') == -1 && s.IndexOf('+') == -1)
			{
				result = s;
			}
			else
			{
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
				byte[] bytes = list.ToArray();
				result = e.GetString(bytes);
			}
			return result;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0002188C File Offset: 0x0001FA8C
		public static string UrlDecode(byte[] bytes, Encoding e)
		{
			string result;
			if (bytes == null)
			{
				result = null;
			}
			else
			{
				result = HttpUtility.UrlDecode(bytes, 0, bytes.Length, e);
			}
			return result;
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000218B8 File Offset: 0x0001FAB8
		private static int GetInt(byte b)
		{
			int result;
			if (b >= 48 && b <= 57)
			{
				result = (int)(b - 48);
			}
			else if (b >= 97 && b <= 102)
			{
				result = (int)(b - 97 + 10);
			}
			else if (b >= 65 && b <= 70)
			{
				result = (int)(b - 65 + 10);
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00021920 File Offset: 0x0001FB20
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

		// Token: 0x06000769 RID: 1897 RVA: 0x00021970 File Offset: 0x0001FB70
		private static int GetChar(string str, int offset, int length)
		{
			int num = 0;
			int num2 = length + offset;
			int i = offset;
			while (i < num2)
			{
				char c = str[i];
				int result;
				if (c > '\u007f')
				{
					result = -1;
				}
				else
				{
					int @int = HttpUtility.GetInt((byte)c);
					if (@int != -1)
					{
						num = (num << 4) + @int;
						i++;
						continue;
					}
					result = -1;
				}
				return result;
			}
			return num;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x000219E0 File Offset: 0x0001FBE0
		public static string UrlDecode(byte[] bytes, int offset, int count, Encoding e)
		{
			string result;
			if (bytes == null)
			{
				result = null;
			}
			else if (count == 0)
			{
				result = string.Empty;
			}
			else
			{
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
				using (MemoryStream memoryStream = new MemoryStream())
				{
					int num = count + offset;
					int i = offset;
					while (i < num)
					{
						if (bytes[i] == 37 && i + 2 < count && bytes[i + 1] != 37)
						{
							int @char;
							if (bytes[i + 1] == 117 && i + 5 < num)
							{
								if (memoryStream.Length > 0L)
								{
									stringBuilder.Append(HttpUtility.GetChars(memoryStream, e));
									memoryStream.SetLength(0L);
								}
								@char = HttpUtility.GetChar(bytes, i + 2, 4);
								if (@char != -1)
								{
									stringBuilder.Append((char)@char);
									i += 5;
									goto IL_1C8;
								}
							}
							else if ((@char = HttpUtility.GetChar(bytes, i + 1, 2)) != -1)
							{
								memoryStream.WriteByte((byte)@char);
								i += 2;
								goto IL_1C8;
							}
							goto IL_170;
						}
						goto IL_170;
						IL_1C8:
						i++;
						continue;
						IL_170:
						if (memoryStream.Length > 0L)
						{
							stringBuilder.Append(HttpUtility.GetChars(memoryStream, e));
							memoryStream.SetLength(0L);
						}
						if (bytes[i] == 43)
						{
							stringBuilder.Append(' ');
						}
						else
						{
							stringBuilder.Append((char)bytes[i]);
						}
						goto IL_1C8;
					}
					if (memoryStream.Length > 0L)
					{
						stringBuilder.Append(HttpUtility.GetChars(memoryStream, e));
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00021C2C File Offset: 0x0001FE2C
		public static byte[] UrlDecodeToBytes(byte[] bytes)
		{
			byte[] result;
			if (bytes == null)
			{
				result = null;
			}
			else
			{
				result = HttpUtility.UrlDecodeToBytes(bytes, 0, bytes.Length);
			}
			return result;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00021C58 File Offset: 0x0001FE58
		public static byte[] UrlDecodeToBytes(string str)
		{
			return HttpUtility.UrlDecodeToBytes(str, Encoding.UTF8);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00021C78 File Offset: 0x0001FE78
		public static byte[] UrlDecodeToBytes(string str, Encoding e)
		{
			byte[] result;
			if (str == null)
			{
				result = null;
			}
			else
			{
				if (e == null)
				{
					throw new ArgumentNullException("e");
				}
				result = HttpUtility.UrlDecodeToBytes(e.GetBytes(str));
			}
			return result;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00021CBC File Offset: 0x0001FEBC
		public static byte[] UrlDecodeToBytes(byte[] bytes, int offset, int count)
		{
			byte[] result;
			if (bytes == null)
			{
				result = null;
			}
			else if (count == 0)
			{
				result = new byte[0];
			}
			else
			{
				int num = bytes.Length;
				if (offset < 0 || offset >= num)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				if (count < 0 || offset > num - count)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				using (MemoryStream memoryStream = new MemoryStream())
				{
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
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00021DF0 File Offset: 0x0001FFF0
		public static string UrlEncode(string str)
		{
			return HttpUtility.UrlEncode(str, Encoding.UTF8);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00021E10 File Offset: 0x00020010
		public static string UrlEncode(string s, Encoding Enc)
		{
			string result;
			if (s == null)
			{
				result = null;
			}
			else if (s == string.Empty)
			{
				result = string.Empty;
			}
			else
			{
				bool flag = false;
				int length = s.Length;
				for (int i = 0; i < length; i++)
				{
					char c = s[i];
					if (c < '0' || (c < 'A' && c > '9') || (c > 'Z' && c < 'a') || c > 'z')
					{
						if (!HttpEncoder.NotEncoded(c))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					result = s;
				}
				else
				{
					byte[] bytes = new byte[Enc.GetMaxByteCount(s.Length)];
					int bytes2 = Enc.GetBytes(s, 0, s.Length, bytes, 0);
					result = Encoding.ASCII.GetString(HttpUtility.UrlEncodeToBytes(bytes, 0, bytes2));
				}
			}
			return result;
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00021F08 File Offset: 0x00020108
		public static string UrlEncode(byte[] bytes)
		{
			string result;
			if (bytes == null)
			{
				result = null;
			}
			else if (bytes.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				result = Encoding.ASCII.GetString(HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length));
			}
			return result;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00021F54 File Offset: 0x00020154
		public static string UrlEncode(byte[] bytes, int offset, int count)
		{
			string result;
			if (bytes == null)
			{
				result = null;
			}
			else if (bytes.Length == 0)
			{
				result = string.Empty;
			}
			else
			{
				result = Encoding.ASCII.GetString(HttpUtility.UrlEncodeToBytes(bytes, offset, count));
			}
			return result;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00021F9C File Offset: 0x0002019C
		public static byte[] UrlEncodeToBytes(string str)
		{
			return HttpUtility.UrlEncodeToBytes(str, Encoding.UTF8);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00021FBC File Offset: 0x000201BC
		public static byte[] UrlEncodeToBytes(string str, Encoding e)
		{
			byte[] result;
			if (str == null)
			{
				result = null;
			}
			else if (str.Length == 0)
			{
				result = new byte[0];
			}
			else
			{
				byte[] bytes = e.GetBytes(str);
				result = HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length);
			}
			return result;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00022008 File Offset: 0x00020208
		public static byte[] UrlEncodeToBytes(byte[] bytes)
		{
			byte[] result;
			if (bytes == null)
			{
				result = null;
			}
			else if (bytes.Length == 0)
			{
				result = new byte[0];
			}
			else
			{
				result = HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length);
			}
			return result;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002204C File Offset: 0x0002024C
		public static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
		{
			byte[] result;
			if (bytes == null)
			{
				result = null;
			}
			else
			{
				result = HttpEncoder.UrlEncodeToBytes(bytes, offset, count);
			}
			return result;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00022078 File Offset: 0x00020278
		public static string UrlEncodeUnicode(string str)
		{
			string result;
			if (str == null)
			{
				result = null;
			}
			else
			{
				result = Encoding.ASCII.GetString(HttpUtility.UrlEncodeUnicodeToBytes(str));
			}
			return result;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000220AC File Offset: 0x000202AC
		public static byte[] UrlEncodeUnicodeToBytes(string str)
		{
			byte[] result;
			if (str == null)
			{
				result = null;
			}
			else if (str.Length == 0)
			{
				result = new byte[0];
			}
			else
			{
				using (MemoryStream memoryStream = new MemoryStream(str.Length))
				{
					foreach (char c in str)
					{
						HttpEncoder.UrlEncodeChar(c, memoryStream, true);
					}
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00022150 File Offset: 0x00020350
		public static string HtmlDecode(string s)
		{
			return HttpEncoder.HtmlDecode(s);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00022168 File Offset: 0x00020368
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

		// Token: 0x0600077B RID: 1915 RVA: 0x000221A8 File Offset: 0x000203A8
		public static string HtmlEncode(string s)
		{
			return HttpEncoder.HtmlEncode(s);
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x000221C0 File Offset: 0x000203C0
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

		// Token: 0x0600077D RID: 1917 RVA: 0x00022200 File Offset: 0x00020400
		public static string UrlPathEncode(string s)
		{
			return HttpEncoder.UrlPathEncode(s);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00022218 File Offset: 0x00020418
		public static NameValueCollection ParseQueryString(string query)
		{
			return HttpUtility.ParseQueryString(query, Encoding.UTF8);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00022238 File Offset: 0x00020438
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
			NameValueCollection result;
			if (query.Length == 0 || (query.Length == 1 && query[0] == '?'))
			{
				result = new NameValueCollection();
			}
			else
			{
				if (query[0] == '?')
				{
					query = query.Substring(1);
				}
				NameValueCollection nameValueCollection = new HttpUtility.HttpQSCollection();
				HttpUtility.ParseQueryString(query, encoding, nameValueCollection);
				result = nameValueCollection;
			}
			return result;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x000222D4 File Offset: 0x000204D4
		internal static void ParseQueryString(string query, Encoding encoding, NameValueCollection result)
		{
			if (query.Length != 0)
			{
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
						break;
					}
				}
			}
		}

		// Token: 0x0200014A RID: 330
		private sealed class HttpQSCollection : NameValueCollection
		{
			// Token: 0x06000781 RID: 1921 RVA: 0x0002242C File Offset: 0x0002062C
			public override string ToString()
			{
				int count = this.Count;
				string result;
				if (count == 0)
				{
					result = "";
				}
				else
				{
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
					result = stringBuilder.ToString();
				}
				return result;
			}
		}
	}
}
