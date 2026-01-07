using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Leadtools.Codecs.Internal
{
	// Token: 0x020002A1 RID: 673
	internal static class MyHttpUtility
	{
		// Token: 0x06000AF7 RID: 2807 RVA: 0x0002714C File Offset: 0x0002654C
		public static Dictionary<string, string> ParseQueryString(string query, Encoding encoding)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			if (query.Length > 0 && query[0] == '?')
			{
				query = query.Substring(1);
			}
			return string.IsNullOrEmpty(query) ? new Dictionary<string, string>() : MyHttpUtility.FillFromString(query, true, encoding);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000271B0 File Offset: 0x000265B0
		private static Dictionary<string, string> HttpValueCollection(string str, [MarshalAs(UnmanagedType.U1)] bool urlencoded, Encoding encoding)
		{
			if (!string.IsNullOrEmpty(str))
			{
				return MyHttpUtility.FillFromString(str, urlencoded, encoding);
			}
			return new Dictionary<string, string>();
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000271D4 File Offset: 0x000265D4
		private static Dictionary<string, string> FillFromString(string s, [MarshalAs(UnmanagedType.U1)] bool urlencoded, Encoding encoding)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num;
			if (s != null)
			{
				num = s.Length;
			}
			else
			{
				num = 0;
			}
			int num2 = 0;
			if (0 < num)
			{
				int num3 = num - 1;
				do
				{
					int num4 = num2;
					int num5 = -1;
					if (num2 < num)
					{
						do
						{
							char c = s[num2];
							if (c == '=')
							{
								if (num5 < 0)
								{
									num5 = num2;
								}
							}
							else if (c == '&')
							{
								break;
							}
							num2++;
						}
						while (num2 < num);
					}
					string text = null;
					string text2;
					if (num5 >= 0)
					{
						text = s.Substring(num4, num5 - num4);
						text2 = s.Substring(num5 + 1, num2 - num5 - 1);
					}
					else
					{
						text2 = s.Substring(num4, num2 - num4);
					}
					if (urlencoded)
					{
						dictionary.Add(MyHttpUtility.UrlDecode(text, encoding), MyHttpUtility.UrlDecode(text2, encoding));
					}
					else
					{
						dictionary.Add(text, text2);
					}
					if (num2 == num3 && s[num2] == '&')
					{
						dictionary.Add(null, string.Empty);
					}
					num2++;
				}
				while (num2 < num);
			}
			return dictionary;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x000273F0 File Offset: 0x000267F0
		private static string UrlDecode(string s, Encoding e)
		{
			if (s == null)
			{
				return null;
			}
			int length = s.Length;
			MyHttpUtility.UrlDecoder urlDecoder = new MyHttpUtility.UrlDecoder(length, e);
			int num = 0;
			if (0 < length)
			{
				int num2 = 2;
				int num3 = 1;
				for (;;)
				{
					char c = s[num];
					if (c == '+')
					{
						c = ' ';
						goto IL_12D;
					}
					if (c != '%' || num >= length - 2)
					{
						goto IL_12D;
					}
					if (s[num3] == 'u' && num < length - 5)
					{
						int num4 = MyHttpUtility.HexToInt(s[num2]);
						int num5 = MyHttpUtility.HexToInt(s[num + 3]);
						int num6 = MyHttpUtility.HexToInt(s[num + 4]);
						int num7 = MyHttpUtility.HexToInt(s[num + 5]);
						if (num4 < 0 || num5 < 0 || num6 < 0 || num7 < 0)
						{
							goto IL_12D;
						}
						num += 5;
						num3 += 5;
						num2 += 5;
						urlDecoder.AddChar((char)(num6 << 4 | num5 << 8 | num4 << 12 | num7));
					}
					else
					{
						int num8 = MyHttpUtility.HexToInt(s[num3]);
						int num9 = MyHttpUtility.HexToInt(s[num2]);
						if (num8 < 0 || num9 < 0)
						{
							goto IL_12D;
						}
						num += 2;
						num3 += 2;
						num2 += 2;
						urlDecoder.AddByte((byte)(num8 << 4 | num9));
					}
					IL_14A:
					num++;
					num3++;
					num2++;
					if (num >= length)
					{
						break;
					}
					continue;
					IL_12D:
					if ((ushort)(c & 'ﾀ') == 0)
					{
						urlDecoder.AddByte((byte)c);
						goto IL_14A;
					}
					urlDecoder.AddChar(c);
					goto IL_14A;
				}
			}
			return urlDecoder.GetString();
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00027564 File Offset: 0x00026964
		private static int HexToInt([MarshalAs(UnmanagedType.U2)] char h)
		{
			if ((ushort)(h + '￐') <= 9)
			{
				return (int)(h - '0');
			}
			if ((ushort)(h + 'ﾟ') <= 5)
			{
				return (int)(h - 'W');
			}
			if ((ushort)(h + '﾿') <= 5)
			{
				return (int)(h - '7');
			}
			return -1;
		}

		// Token: 0x020002A2 RID: 674
		private class UrlDecoder
		{
			// Token: 0x06000AFC RID: 2812 RVA: 0x000272BC File Offset: 0x000266BC
			internal UrlDecoder(int bufferSize, Encoding encoding)
			{
				this._bufferSize = bufferSize;
				this._encoding = encoding;
				this._charBuffer = new char[bufferSize];
			}

			// Token: 0x06000AFD RID: 2813 RVA: 0x000272EC File Offset: 0x000266EC
			internal void AddByte(byte b)
			{
				if (this._byteBuffer == null)
				{
					this._byteBuffer = new byte[this._bufferSize];
				}
				this._byteBuffer[this._numBytes] = b;
				this._numBytes++;
			}

			// Token: 0x06000AFE RID: 2814 RVA: 0x00027330 File Offset: 0x00026730
			internal void AddChar([MarshalAs(UnmanagedType.U2)] char ch)
			{
				if (this._numBytes > 0)
				{
					this.FlushBytes();
				}
				this._charBuffer[this._numChars] = ch;
				this._numChars++;
			}

			// Token: 0x06000AFF RID: 2815 RVA: 0x00027368 File Offset: 0x00026768
			private void FlushBytes()
			{
				int numBytes = this._numBytes;
				if (numBytes > 0)
				{
					this._numChars = this._encoding.GetChars(this._byteBuffer, 0, numBytes, this._charBuffer, this._numChars) + this._numChars;
					this._numBytes = 0;
				}
			}

			// Token: 0x06000B00 RID: 2816 RVA: 0x000273B4 File Offset: 0x000267B4
			internal string GetString()
			{
				if (this._numBytes > 0)
				{
					this.FlushBytes();
				}
				int numChars = this._numChars;
				if (numChars > 0)
				{
					return new string(this._charBuffer, 0, numChars);
				}
				return string.Empty;
			}

			// Token: 0x040008D9 RID: 2265
			private int _bufferSize;

			// Token: 0x040008DA RID: 2266
			private byte[] _byteBuffer;

			// Token: 0x040008DB RID: 2267
			private char[] _charBuffer;

			// Token: 0x040008DC RID: 2268
			private Encoding _encoding;

			// Token: 0x040008DD RID: 2269
			private int _numBytes;

			// Token: 0x040008DE RID: 2270
			private int _numChars;
		}
	}
}
