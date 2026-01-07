using System;
using System.IO;
using System.Net;
using System.Text;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B5 RID: 437
	internal class c0001c4
	{
		// Token: 0x06000FF6 RID: 4086 RVA: 0x0003CCD8 File Offset: 0x0003AED8
		private c0001c4()
		{
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0003CD1C File Offset: 0x0003AF1C
		public static string m000669(string p0)
		{
			int num = p0.IndexOf('#');
			if (num < 0)
			{
				return p0;
			}
			return p0.Substring(0, num);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0003CD40 File Offset: 0x0003AF40
		public static string m00066a(string p0)
		{
			int num = p0.IndexOf('#');
			if (num < 0)
			{
				return string.Empty;
			}
			return p0.Substring(num + 1);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0003CD6C File Offset: 0x0003AF6C
		public static string m00066b(string p0, string p1)
		{
			if (p0 == null)
			{
				p0 = string.Empty;
			}
			if (c0001c3.m00064e(p1))
			{
				return p0 + "#" + p1;
			}
			return p0;
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0003CD90 File Offset: 0x0003AF90
		public static bool m00066c(string p0)
		{
			return c0001c4.m00066d(p0) || c0001c4.m00066f(p0) || c0001c4.m000670(p0);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0003CDAC File Offset: 0x0003AFAC
		public static bool m00066d(string p0)
		{
			return p0.IndexOf(':') > 1;
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0003CDBC File Offset: 0x0003AFBC
		public static bool m00066e(string p0)
		{
			return c0001c4.m00066f(p0) || c0001c4.m000670(p0);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0003CDD0 File Offset: 0x0003AFD0
		public static bool m00066f(string p0)
		{
			return p0.Length > 2 && c0001c4.m000672(p0[0]) && p0[1] == ':' && (p0[2] == '\\' || p0[2] == '/');
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0003CE10 File Offset: 0x0003B010
		public static bool m000670(string p0)
		{
			return p0.StartsWith("\\\\");
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0003CE20 File Offset: 0x0003B020
		public static bool m000671(string p0)
		{
			return p0.StartsWith("cid:");
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0003CE30 File Offset: 0x0003B030
		private static bool m000672(char p0)
		{
			return (p0 >= 'a' && p0 <= 'z') || (p0 >= 'A' && p0 <= 'Z');
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0003CE50 File Offset: 0x0003B050
		public static string m000673(string p0, string p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return p1;
			}
			string text;
			if (p0.IndexOf("/") != -1)
			{
				text = "/";
			}
			else
			{
				text = "\\";
			}
			if (p0.EndsWith(text))
			{
				return p0 + p1;
			}
			return p0 + text + p1;
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0003CE9C File Offset: 0x0003B09C
		public static string m000674(string p0)
		{
			int num = p0.LastIndexOfAny(c0001c4.f000940);
			if (num >= 0)
			{
				return p0.Substring(0, Math.Max(num, 1));
			}
			return ".";
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0003CED0 File Offset: 0x0003B0D0
		public static bool m000675(string p0)
		{
			return p0.StartsWith("#");
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0003CEE0 File Offset: 0x0003B0E0
		public static Stream m000676(string p0)
		{
			if (c0001c4.m00066d(p0))
			{
				WebRequest webRequest = WebRequest.Create(p0);
				WebResponse response = webRequest.GetResponse();
				MemoryStream memoryStream = new MemoryStream();
				using (Stream responseStream = response.GetResponseStream())
				{
					c0001c3.m000646(responseStream, memoryStream);
				}
				memoryStream.Position = 0L;
				return memoryStream;
			}
			return File.OpenRead(p0);
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0003CF44 File Offset: 0x0003B144
		public static string m000677(string p0)
		{
			if (!c0001c4.m00067b(p0))
			{
				return p0;
			}
			return c0001c4.m000678(p0);
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0003CF58 File Offset: 0x0003B158
		public static string m000678(string p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in p0)
			{
				if (c0001c4.m00067a(c))
				{
					stringBuilder.Append(c0001c4.m00067e(c));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0003CFAC File Offset: 0x0003B1AC
		public static string m000679(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return p0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				char c = p0[i];
				if (c == '%' && i + 2 < p0.Length)
				{
					string p = p0.Substring(i, 3);
					if (c0001c4.m00067c(p))
					{
						stringBuilder.Append(c0001c4.m00067d(p));
						i += 3;
						continue;
					}
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0003D024 File Offset: 0x0003B224
		private static bool m00067a(char p0)
		{
			return " <>{}|^[]`\"%".IndexOf(p0) >= 0;
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0003D038 File Offset: 0x0003B238
		private static bool m00067b(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return false;
			}
			if (c0001c4.m00066f(p0) || c0001c4.m000670(p0))
			{
				return false;
			}
			if (p0.IndexOfAny(" <>{}|^[]`\"".ToCharArray()) >= 0)
			{
				return true;
			}
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] == '%' && i + 2 < p0.Length && !c0001c4.m00067c(p0.Substring(i, 3)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0003D0B0 File Offset: 0x0003B2B0
		private static bool m00067c(string p0)
		{
			return p0.Length == 3 && p0[0] == '%' && c0001c3.m000665(p0[1]) && c0001c3.m000665(p0[2]) && " <>{}|^[]`\"%".IndexOf(c0001c4.m00067d(p0)) >= 0;
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0003D108 File Offset: 0x0003B308
		private static char m00067d(string p0)
		{
			return (char)(c0001c3.m000664(p0[1]) * 16 + c0001c3.m000664(p0[2]));
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0003D128 File Offset: 0x0003B328
		private static string m00067e(char p0)
		{
			StringBuilder stringBuilder = new StringBuilder(3);
			stringBuilder.Length = 3;
			stringBuilder[0] = '%';
			stringBuilder[1] = c0001c4.f00093f[(int)((p0 & 'ð') >> 4)];
			stringBuilder[2] = c0001c4.f00093f[(int)(p0 & '\u000f')];
			return stringBuilder.ToString();
		}

		// Token: 0x04000ED0 RID: 3792
		private const string f00093d = " <>{}|^[]`\"%";

		// Token: 0x04000ED1 RID: 3793
		private const string f00093e = " <>{}|^[]`\"";

		// Token: 0x04000ED2 RID: 3794
		private static readonly char[] f00093f = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F'
		};

		// Token: 0x04000ED3 RID: 3795
		private static readonly char[] f000940 = new char[]
		{
			'/',
			'\\'
		};
	}
}
