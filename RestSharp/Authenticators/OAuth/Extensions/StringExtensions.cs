using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RestSharp.Authenticators.OAuth.Extensions
{
	// Token: 0x0200000C RID: 12
	internal static class StringExtensions
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00003013 File Offset: 0x00001213
		public static bool IsNullOrBlank(this string value)
		{
			return string.IsNullOrEmpty(value) || (!string.IsNullOrEmpty(value) && value.Trim() == string.Empty);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003039 File Offset: 0x00001239
		public static bool EqualsIgnoreCase(this string left, string right)
		{
			return string.Compare(left, right, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003060 File Offset: 0x00001260
		public static bool EqualsAny(this string input, params string[] args)
		{
			return args.Aggregate(false, (bool current, string arg) => current | input.Equals(arg));
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000308D File Offset: 0x0000128D
		public static string FormatWith(this string format, params object[] args)
		{
			return string.Format(format, args);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003096 File Offset: 0x00001296
		public static string FormatWithInvariantCulture(this string format, params object[] args)
		{
			return string.Format(CultureInfo.InvariantCulture, format, args);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000030A4 File Offset: 0x000012A4
		public static string Then(this string input, string value)
		{
			return input + value;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000030AD File Offset: 0x000012AD
		public static string UrlEncode(this string value)
		{
			return Uri.EscapeDataString(value);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000030B5 File Offset: 0x000012B5
		public static string UrlDecode(this string value)
		{
			return Uri.UnescapeDataString(value);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000030BD File Offset: 0x000012BD
		public static Uri AsUri(this string value)
		{
			return new Uri(value);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000030C5 File Offset: 0x000012C5
		public static string ToBase64String(this byte[] input)
		{
			return Convert.ToBase64String(input);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000030CD File Offset: 0x000012CD
		public static byte[] GetBytes(this string input)
		{
			return Encoding.UTF8.GetBytes(input);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000030DC File Offset: 0x000012DC
		public static string PercentEncode(this string s)
		{
			byte[] bytes = s.GetBytes();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in bytes)
			{
				stringBuilder.Append(string.Format("%{0:X2}", b));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003158 File Offset: 0x00001358
		public static IDictionary<string, string> ParseQueryString(this string query)
		{
			if (query.StartsWith("?"))
			{
				query = query.Substring(1);
			}
			if (query.Equals(string.Empty))
			{
				return new Dictionary<string, string>();
			}
			string[] source = query.Split(new char[]
			{
				'&'
			});
			return (from part in source
			select part.Split(new char[]
			{
				'='
			})).ToDictionary((string[] pair) => pair[0], (string[] pair) => pair[1]);
		}
	}
}
