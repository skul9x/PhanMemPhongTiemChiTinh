using System;
using System.Text;

namespace NLog.Internal
{
	/// <summary>
	/// URL Encoding helper.
	/// </summary>
	// Token: 0x0200008A RID: 138
	internal class UrlHelper
	{
		// Token: 0x0600033D RID: 829 RVA: 0x0000A518 File Offset: 0x00008718
		internal static string UrlEncode(string str, bool spaceAsPlus)
		{
			StringBuilder stringBuilder = new StringBuilder(str.Length + 20);
			foreach (char c in str)
			{
				if (c == ' ' && spaceAsPlus)
				{
					stringBuilder.Append('+');
				}
				else if (UrlHelper.IsSafeUrlCharacter(c))
				{
					stringBuilder.Append(c);
				}
				else if (c < 'Ā')
				{
					stringBuilder.Append('%');
					stringBuilder.Append(UrlHelper.hexChars[(int)(c >> 4 & '\u000f')]);
					stringBuilder.Append(UrlHelper.hexChars[(int)(c & '\u000f')]);
				}
				else
				{
					stringBuilder.Append('%');
					stringBuilder.Append('u');
					stringBuilder.Append(UrlHelper.hexChars[(int)(c >> 12 & '\u000f')]);
					stringBuilder.Append(UrlHelper.hexChars[(int)(c >> 8 & '\u000f')]);
					stringBuilder.Append(UrlHelper.hexChars[(int)(c >> 4 & '\u000f')]);
					stringBuilder.Append(UrlHelper.hexChars[(int)(c & '\u000f')]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000A630 File Offset: 0x00008830
		private static bool IsSafeUrlCharacter(char ch)
		{
			return (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9') || UrlHelper.safeUrlPunctuation.IndexOf(ch) >= 0;
		}

		// Token: 0x040000DE RID: 222
		private static string safeUrlPunctuation = ".()*-_!'";

		// Token: 0x040000DF RID: 223
		private static string hexChars = "0123456789abcdef";
	}
}
