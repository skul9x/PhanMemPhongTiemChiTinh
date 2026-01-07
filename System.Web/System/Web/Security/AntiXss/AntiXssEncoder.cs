using System;
using System.IO;
using System.Text;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security.AntiXss
{
	// Token: 0x0200061C RID: 1564
	public class AntiXssEncoder : HttpEncoder
	{
		// Token: 0x06004E0F RID: 19983 RVA: 0x00110A8D File Offset: 0x0010EC8D
		protected internal override void HtmlAttributeEncode(string value, TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Write(UnicodeCharacterEncoder.HtmlAttributeEncode(value));
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x00110AA9 File Offset: 0x0010ECA9
		protected internal override void HtmlEncode(string value, TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Write(AntiXssEncoder.HtmlEncode(value, false));
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x00110AC8 File Offset: 0x0010ECC8
		protected internal override byte[] UrlEncode(byte[] bytes, int offset, int count)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			string @string = Encoding.UTF8.GetString(bytes, offset, count);
			string s = AntiXssEncoder.UrlEncode(@string, Encoding.UTF8);
			return Encoding.UTF8.GetBytes(s);
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x00110B08 File Offset: 0x0010ED08
		protected internal override string UrlPathEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			string str;
			string s;
			string str2;
			if (!UriUtil.TrySplitUriForPathEncode(value, out str, out s, out str2, false))
			{
				str = null;
				UriUtil.ExtractQueryAndFragment(value, out s, out str2);
			}
			return str + HtmlParameterEncoder.UrlPathEncode(s, Encoding.UTF8) + str2;
		}

		// Token: 0x06004E13 RID: 19987 RVA: 0x00110B4E File Offset: 0x0010ED4E
		public static void MarkAsSafe(LowerCodeCharts lowerCodeCharts, LowerMidCodeCharts lowerMidCodeCharts, MidCodeCharts midCodeCharts, UpperMidCodeCharts upperMidCodeCharts, UpperCodeCharts upperCodeCharts)
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpApplicationFactory.ThrowIfApplicationOnStartCalled();
			}
			UnicodeCharacterEncoder.MarkAsSafe(lowerCodeCharts, lowerMidCodeCharts, midCodeCharts, upperMidCodeCharts, upperCodeCharts);
		}

		// Token: 0x06004E14 RID: 19988 RVA: 0x00110B67 File Offset: 0x0010ED67
		public static string CssEncode(string input)
		{
			return CssEncoder.Encode(input);
		}

		// Token: 0x06004E15 RID: 19989 RVA: 0x00110B6F File Offset: 0x0010ED6F
		public static string HtmlEncode(string input, bool useNamedEntities)
		{
			return UnicodeCharacterEncoder.HtmlEncode(input, useNamedEntities);
		}

		// Token: 0x06004E16 RID: 19990 RVA: 0x00110B78 File Offset: 0x0010ED78
		public static string UrlEncode(string input)
		{
			return AntiXssEncoder.UrlEncode(input, Encoding.UTF8);
		}

		// Token: 0x06004E17 RID: 19991 RVA: 0x00110B85 File Offset: 0x0010ED85
		public static string HtmlFormUrlEncode(string input)
		{
			return AntiXssEncoder.HtmlFormUrlEncode(input, Encoding.UTF8);
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x00110B92 File Offset: 0x0010ED92
		public static string UrlEncode(string input, int codePage)
		{
			return AntiXssEncoder.UrlEncode(input, Encoding.GetEncoding(codePage));
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x00110BA0 File Offset: 0x0010EDA0
		public static string HtmlFormUrlEncode(string input, int codePage)
		{
			return AntiXssEncoder.HtmlFormUrlEncode(input, Encoding.GetEncoding(codePage));
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x00110BAE File Offset: 0x0010EDAE
		public static string UrlEncode(string input, Encoding inputEncoding)
		{
			if (inputEncoding == null)
			{
				inputEncoding = Encoding.UTF8;
			}
			return HtmlParameterEncoder.QueryStringParameterEncode(input, inputEncoding);
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x00110BC1 File Offset: 0x0010EDC1
		public static string HtmlFormUrlEncode(string input, Encoding inputEncoding)
		{
			if (inputEncoding == null)
			{
				inputEncoding = Encoding.UTF8;
			}
			return HtmlParameterEncoder.FormStringParameterEncode(input, inputEncoding);
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x00110BD4 File Offset: 0x0010EDD4
		public static string XmlEncode(string input)
		{
			return UnicodeCharacterEncoder.XmlEncode(input);
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x00110BDC File Offset: 0x0010EDDC
		public static string XmlAttributeEncode(string input)
		{
			return UnicodeCharacterEncoder.XmlAttributeEncode(input);
		}
	}
}
