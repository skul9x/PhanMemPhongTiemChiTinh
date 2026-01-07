using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;
using Aspose.Words.NS043;

namespace Aspose.Words.NS052
{
	// Token: 0x0200043E RID: 1086
	internal class c0003e5
	{
		// Token: 0x0600272A RID: 10026 RVA: 0x000DA3D0 File Offset: 0x000D85D0
		internal void m00001a(Stream p0, Encoding p1, Document p2)
		{
			string text;
			using (StreamReader streamReader = c0003e5.m000bc1(p0, p1))
			{
				text = streamReader.ReadToEnd();
			}
			c00033c c00033c = new c00033c();
			Match match = c0003e5.m000bc2(c0003e5.f00152f, text, 0);
			if (!match.Success)
			{
				throw new InvalidOperationException("Content-Type declaration is missing in the main header.");
			}
			int num = match.Index + match.Length;
			string a = match.Groups[1].Value.ToLower();
			bool flag = a == "text/html";
			string p3 = string.Empty;
			string text2 = null;
			int num2;
			int num3;
			if (flag)
			{
				match = c0003e5.m000bc2(c0003e5.f001531, text, num);
				if (match.Success)
				{
					p3 = match.Groups[1].Value.ToLower();
				}
				match = c0003e5.m000bc2(c0003e5.f001535, text, num);
				if (!match.Success)
				{
					throw new InvalidOperationException("Unexpected format of the main header.");
				}
				num = match.Index + match.Length;
				num2 = num;
				num3 = text.Length - num;
			}
			else
			{
				if (a != "multipart/related")
				{
					throw new InvalidOperationException("Specified Content-Type is not supported.");
				}
				match = c0003e5.m000bc2(c0003e5.f001530, text, num);
				if (!match.Success)
				{
					throw new InvalidOperationException("Boundary declaration is missing in the main header.");
				}
				num = match.Index + match.Length;
				string value = match.Groups[1].Value;
				string text3 = string.Format("--{0}", value);
				int num4 = text.IndexOf(text3, num, Math.Min(text.Length - num, 2048));
				if (num4 < 0)
				{
					throw new InvalidOperationException("Unexpected format of the main header.");
				}
				match = c0003e5.m000bc2(c0003e5.f001533, text, 0);
				if (match.Success && match.Index < num4)
				{
					text2 = match.Groups[1].Value;
				}
				num = num4 + text3.Length;
				match = c0003e5.m000bc2(c0003e5.f001535, text, num);
				if (!match.Success)
				{
					throw new InvalidOperationException("Unexpected format of the the root document header.");
				}
				int index = match.Index;
				int length = match.Length;
				match = c0003e5.m000bc2(c0003e5.f00152f, text, num);
				if (!match.Success || match.Index >= index)
				{
					throw new InvalidOperationException("Content-Type declaration is missing in the root document header.");
				}
				a = match.Groups[1].Value.ToLower();
				if (a != "text/html")
				{
					throw new InvalidOperationException("Specified Content-Type is not supported.");
				}
				match = c0003e5.m000bc2(c0003e5.f001533, text, num);
				if (match.Success && match.Index < index)
				{
					text2 = match.Groups[1].Value;
				}
				match = c0003e5.m000bc2(c0003e5.f001531, text, num);
				if (match.Success && match.Index < index)
				{
					p3 = match.Groups[1].Value.ToLower();
				}
				num = index + length;
				num2 = num;
				num3 = text.Length - num2;
				num4 = text.IndexOf(text3, num2, num3);
				if (num4 >= 0)
				{
					num3 = num4 - num2;
				}
				num = num4;
				while (text.IndexOf(text3, num) == num)
				{
					num += text3.Length;
					if (text.Length - num < 2 || (text[num] == '-' && text[num + 1] == '-'))
					{
						break;
					}
					match = c0003e5.m000bc2(c0003e5.f001535, text, num);
					if (!match.Success)
					{
						if (!c0001c3.m000663(text, num))
						{
							throw new InvalidOperationException("Unexpected format of a subsidary header.");
						}
						break;
					}
					else
					{
						index = match.Index;
						length = match.Length;
						match = c0003e5.m000bc2(c0003e5.f00152f, text, num);
						if (!match.Success || match.Index >= index)
						{
							throw new InvalidOperationException("Content-Type declaration is missing in a subsidary header.");
						}
						string text4 = match.Groups[1].Value.ToLower();
						match = c0003e5.m000bc2(c0003e5.f001531, text, num);
						string p4 = match.Success ? match.Groups[1].Value.ToLower() : string.Empty;
						string text5 = null;
						string text6 = null;
						string text7 = null;
						match = c0003e5.m000bc2(c0003e5.f001532, text, num);
						if (match.Success && match.Index < index)
						{
							text5 = "cid:" + match.Groups[1].Value;
						}
						match = c0003e5.m000bc2(c0003e5.f001533, text, num);
						if (match.Success && match.Index < index)
						{
							text6 = match.Groups[1].Value;
						}
						match = c0003e5.m000bc2(c0003e5.f001534, text, num);
						if (match.Success && match.Index < index)
						{
							text7 = match.Groups[1].Value;
						}
						if (text5 == null && text6 == null && text7 == null)
						{
							throw new InvalidOperationException("Content-ID, Content-Location and Content-Disposition declarations are missing in a subsidary header.");
						}
						int num5 = index + length;
						int num6 = text.Length - num5;
						num4 = text.IndexOf(text3, num5, num6);
						if (num4 >= 0)
						{
							num6 = num4 - num5;
						}
						num = num4;
						if (text4.StartsWith("image/") || text4 == "text/css")
						{
							using (MemoryStream memoryStream = new MemoryStream())
							{
								c0003e5.m000bbc(memoryStream, text, num5, num6, p4);
								memoryStream.Position = 0L;
								byte[] p5 = memoryStream.ToArray();
								if (text5 != null)
								{
									c00033c.m000a06(text5, p5);
								}
								if (text6 != null)
								{
									c00033c.m000a06(text6, p5);
									if (text2 != null && text6.ToLower().StartsWith(text2))
									{
										int num7 = text2.Length;
										int length2 = text6.Length;
										while (num7 < length2 && text6[num7] == '/')
										{
											num7++;
										}
										if (num7 < length2)
										{
											string p6 = text6.Substring(num7);
											c00033c.m000a06(p6, p5);
										}
									}
								}
								if (text7 != null && text7 != text6)
								{
									c00033c.m000a06(text7, p5);
								}
							}
						}
					}
				}
			}
			using (MemoryStream memoryStream2 = new MemoryStream())
			{
				c0003e5.m000bbc(memoryStream2, text, num2, num3, p3);
				memoryStream2.Position = 0L;
				if (text2 != null)
				{
					p2.p0006c2 = text2;
				}
				c00033c.m00001a(memoryStream2, null, p2);
			}
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x000DAA1C File Offset: 0x000D8C1C
		private static void m000bbc(Stream p0, string p1, int p2, int p3, string p4)
		{
			if (p4 != null)
			{
				if (p4 == "quoted-printable")
				{
					c0003e5.m000bbd(p0, p1, p2, p3);
					return;
				}
				if (p4 == "base64")
				{
					c0003e5.m000bbe(p0, p1, p2, p3);
					return;
				}
				if (p4 == "7bit" || p4 == "8bit" || p4 == "")
				{
					c0003e5.m000bbf(p0, p1, p2, p3);
					return;
				}
			}
			throw new InvalidOperationException("Unexpected transfer encoding.");
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x000DAA9C File Offset: 0x000D8C9C
		private static void m000bbd(Stream p0, string p1, int p2, int p3)
		{
			int i = p2;
			int num = p2 + p3;
			while (i < num)
			{
				char c = p1[i];
				if (c != '=')
				{
					p0.WriteByte((byte)c);
					i++;
				}
				else if (++i < num)
				{
					c = p1[i];
					if (c0003e5.m000bc0(c))
					{
						while (++i < num)
						{
							if (!c0003e5.m000bc0(p1[i]))
							{
								break;
							}
						}
					}
					else if (++i < num)
					{
						char p4 = p1[i];
						p0.WriteByte((byte)(c0001c3.m000664(c) * 16 + c0001c3.m000664(p4)));
						i++;
					}
				}
			}
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x000DAB34 File Offset: 0x000D8D34
		private static void m000bbe(Stream p0, string p1, int p2, int p3)
		{
			string s = p1.Substring(p2, p3);
			byte[] array = Convert.FromBase64String(s);
			p0.Write(array, 0, array.Length);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x000DAB5C File Offset: 0x000D8D5C
		private static void m000bbf(Stream p0, string p1, int p2, int p3)
		{
			int i = p2;
			int num = p2 + p3;
			while (i < num)
			{
				p0.WriteByte((byte)p1[i++]);
			}
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x000DAB88 File Offset: 0x000D8D88
		private static bool m000bc0(char p0)
		{
			return p0 == '\r' || p0 == '\n';
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x000DAB98 File Offset: 0x000D8D98
		private static StreamReader m000bc1(Stream p0, Encoding p1)
		{
			if (p1 == null)
			{
				return new StreamReader(p0, true);
			}
			return new StreamReader(p0, p1);
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x000DABAC File Offset: 0x000D8DAC
		private static Match m000bc2(Regex p0, string p1, int p2)
		{
			return p0.Match(p1, p2, Math.Min(p1.Length - p2, 2048));
		}

		// Token: 0x0400204A RID: 8266
		private const int f00152e = 2048;

		// Token: 0x0400204B RID: 8267
		internal static readonly Regex f00152f = new Regex("^Content-Type:\\s+([a-zA-Z0-9\\/\\._\\-]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);

		// Token: 0x0400204C RID: 8268
		private static readonly Regex f001530 = new Regex("boundary=\"([a-zA-Z0-9\\/\\._\\-=]+)\"", RegexOptions.IgnoreCase | RegexOptions.Multiline);

		// Token: 0x0400204D RID: 8269
		private static readonly Regex f001531 = new Regex("^Content-Transfer-Encoding:\\s+([a-zA-Z0-9\\/\\._\\-]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);

		// Token: 0x0400204E RID: 8270
		private static readonly Regex f001532 = new Regex("^Content-ID:\\s+<([a-zA-Z0-9\\/\\._\\-@]+)>", RegexOptions.IgnoreCase | RegexOptions.Multiline);

		// Token: 0x0400204F RID: 8271
		private static readonly Regex f001533 = new Regex("^Content-Location:\\s+([a-zA-Z0-9\\/\\._\\-:]+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);

		// Token: 0x04002050 RID: 8272
		private static readonly Regex f001534 = new Regex("^Content-Disposition:.+filename=\"([a-zA-Z0-9\\/\\._\\-:]+)\"", RegexOptions.IgnoreCase | RegexOptions.Multiline);

		// Token: 0x04002051 RID: 8273
		private static readonly Regex f001535 = new Regex("(\\r?\\n){2,}", RegexOptions.Multiline);
	}
}
