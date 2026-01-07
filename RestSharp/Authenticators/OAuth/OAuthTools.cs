using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using RestSharp.Authenticators.OAuth.Extensions;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	internal static class OAuthTools
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00003394 File Offset: 0x00001594
		static OAuthTools()
		{
			byte[] array = new byte[4];
			OAuthTools.rng.GetNonZeroBytes(array);
			OAuthTools.random = new Random(BitConverter.ToInt32(array, 0));
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000344C File Offset: 0x0000164C
		public static string GetNonce()
		{
			char[] array = new char[16];
			lock (OAuthTools.randomLock)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = "abcdefghijklmnopqrstuvwxyz1234567890"[OAuthTools.random.Next(0, "abcdefghijklmnopqrstuvwxyz1234567890".Length)];
				}
			}
			return new string(array);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000034C4 File Offset: 0x000016C4
		public static string GetTimestamp()
		{
			return OAuthTools.GetTimestamp(DateTime.UtcNow);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000034D0 File Offset: 0x000016D0
		public static string GetTimestamp(DateTime dateTime)
		{
			return dateTime.ToUnixTime().ToString();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000034EC File Offset: 0x000016EC
		public static string UrlEncodeRelaxed(string value)
		{
			StringBuilder stringBuilder = new StringBuilder(Uri.EscapeDataString(value));
			for (int i = 0; i < OAuthTools.uriRfc3986CharsToEscape.Length; i++)
			{
				string oldValue = OAuthTools.uriRfc3986CharsToEscape[i];
				stringBuilder.Replace(oldValue, OAuthTools.uriRfc3968EscapedHex[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003574 File Offset: 0x00001774
		public static string UrlEncodeStrict(string value)
		{
			string result = "";
			value.ForEach(delegate(char c)
			{
				result += ("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890-._~".Contains(c) ? c.ToString() : c.ToString().PercentEncode());
			});
			return result;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000035AC File Offset: 0x000017AC
		public static string NormalizeRequestParameters(WebParameterCollection parameters)
		{
			WebParameterCollection collection = OAuthTools.SortParametersExcludingSignature(parameters);
			return collection.Concatenate("=", "&");
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003640 File Offset: 0x00001840
		public static WebParameterCollection SortParametersExcludingSignature(WebParameterCollection parameters)
		{
			WebParameterCollection webParameterCollection = new WebParameterCollection(parameters);
			IEnumerable<WebPair> parametersToRemove = from n in webParameterCollection
			where n.Name.EqualsIgnoreCase("oauth_signature")
			select n;
			webParameterCollection.RemoveAll(parametersToRemove);
			webParameterCollection.ForEach(delegate(WebPair p)
			{
				p.Name = OAuthTools.UrlEncodeStrict(p.Name);
				p.Value = OAuthTools.UrlEncodeStrict(p.Value);
			});
			webParameterCollection.Sort(delegate(WebPair x, WebPair y)
			{
				if (string.CompareOrdinal(x.Name, y.Name) == 0)
				{
					return string.CompareOrdinal(x.Value, y.Value);
				}
				return string.CompareOrdinal(x.Name, y.Name);
			});
			return webParameterCollection;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000036C8 File Offset: 0x000018C8
		public static string ConstructRequestUrl(Uri url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			StringBuilder stringBuilder = new StringBuilder();
			string value = "{0}://{1}".FormatWith(new object[]
			{
				url.Scheme,
				url.Host
			});
			string text = ":{0}".FormatWith(new object[]
			{
				url.Port
			});
			bool flag = url.Scheme == "http" && url.Port == 80;
			bool flag2 = url.Scheme == "https" && url.Port == 443;
			stringBuilder.Append(value);
			stringBuilder.Append((!flag && !flag2) ? text : "");
			stringBuilder.Append(url.AbsolutePath);
			return stringBuilder.ToString();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000037B4 File Offset: 0x000019B4
		public static string ConcatenateRequestElements(string method, string url, WebParameterCollection parameters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = method.ToUpper().Then("&");
			string value2 = OAuthTools.UrlEncodeRelaxed(OAuthTools.ConstructRequestUrl(url.AsUri())).Then("&");
			string value3 = OAuthTools.UrlEncodeRelaxed(OAuthTools.NormalizeRequestParameters(parameters));
			stringBuilder.Append(value);
			stringBuilder.Append(value2);
			stringBuilder.Append(value3);
			return stringBuilder.ToString();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000381D File Offset: 0x00001A1D
		public static string GetSignature(OAuthSignatureMethod signatureMethod, string signatureBase, string consumerSecret)
		{
			return OAuthTools.GetSignature(signatureMethod, OAuthSignatureTreatment.Escaped, signatureBase, consumerSecret, null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003829 File Offset: 0x00001A29
		public static string GetSignature(OAuthSignatureMethod signatureMethod, OAuthSignatureTreatment signatureTreatment, string signatureBase, string consumerSecret)
		{
			return OAuthTools.GetSignature(signatureMethod, signatureTreatment, signatureBase, consumerSecret, null);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003835 File Offset: 0x00001A35
		public static string GetSignature(OAuthSignatureMethod signatureMethod, string signatureBase, string consumerSecret, string tokenSecret)
		{
			return OAuthTools.GetSignature(signatureMethod, OAuthSignatureTreatment.Escaped, consumerSecret, tokenSecret);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003840 File Offset: 0x00001A40
		public static string GetSignature(OAuthSignatureMethod signatureMethod, OAuthSignatureTreatment signatureTreatment, string signatureBase, string consumerSecret, string tokenSecret)
		{
			if (tokenSecret.IsNullOrBlank())
			{
				tokenSecret = string.Empty;
			}
			consumerSecret = OAuthTools.UrlEncodeRelaxed(consumerSecret);
			tokenSecret = OAuthTools.UrlEncodeRelaxed(tokenSecret);
			string text;
			switch (signatureMethod)
			{
			case OAuthSignatureMethod.HmacSha1:
			{
				HMACSHA1 hmacsha = new HMACSHA1();
				string s = "{0}&{1}".FormatWith(new object[]
				{
					consumerSecret,
					tokenSecret
				});
				hmacsha.Key = OAuthTools.encoding.GetBytes(s);
				text = signatureBase.HashWith(hmacsha);
				break;
			}
			case OAuthSignatureMethod.PlainText:
				text = "{0}&{1}".FormatWith(new object[]
				{
					consumerSecret,
					tokenSecret
				});
				break;
			default:
				throw new NotImplementedException("Only HMAC-SHA1 is currently supported.");
			}
			return (signatureTreatment == OAuthSignatureTreatment.Escaped) ? OAuthTools.UrlEncodeRelaxed(text) : text;
		}

		// Token: 0x0400003B RID: 59
		private const string ALPHA_NUMERIC = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";

		// Token: 0x0400003C RID: 60
		private const string DIGIT = "1234567890";

		// Token: 0x0400003D RID: 61
		private const string LOWER = "abcdefghijklmnopqrstuvwxyz";

		// Token: 0x0400003E RID: 62
		private const string UNRESERVED = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890-._~";

		// Token: 0x0400003F RID: 63
		private const string UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

		// Token: 0x04000040 RID: 64
		private static readonly Random random;

		// Token: 0x04000041 RID: 65
		private static readonly object randomLock = new object();

		// Token: 0x04000042 RID: 66
		private static readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();

		// Token: 0x04000043 RID: 67
		private static readonly Encoding encoding = Encoding.UTF8;

		// Token: 0x04000044 RID: 68
		private static readonly string[] uriRfc3986CharsToEscape = new string[]
		{
			"!",
			"*",
			"'",
			"(",
			")"
		};

		// Token: 0x04000045 RID: 69
		private static readonly string[] uriRfc3968EscapedHex = new string[]
		{
			"%21",
			"%2A",
			"%27",
			"%28",
			"%29"
		};
	}
}
