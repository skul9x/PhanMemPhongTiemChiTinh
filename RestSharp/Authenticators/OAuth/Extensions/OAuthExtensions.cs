using System;
using System.Security.Cryptography;
using System.Text;

namespace RestSharp.Authenticators.OAuth.Extensions
{
	// Token: 0x0200000B RID: 11
	internal static class OAuthExtensions
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00002F7C File Offset: 0x0000117C
		public static string ToRequestValue(this OAuthSignatureMethod signatureMethod)
		{
			string text = signatureMethod.ToString().ToUpper();
			int num = text.IndexOf("SHA1");
			if (num <= -1)
			{
				return text;
			}
			return text.Insert(num, "-");
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002FB8 File Offset: 0x000011B8
		public static OAuthSignatureMethod FromRequestValue(this string signatureMethod)
		{
			if (signatureMethod != null)
			{
				if (signatureMethod == "HMAC-SHA1")
				{
					return OAuthSignatureMethod.HmacSha1;
				}
				if (signatureMethod == "RSA-SHA1")
				{
					return OAuthSignatureMethod.RsaSha1;
				}
			}
			return OAuthSignatureMethod.PlainText;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002FEC File Offset: 0x000011EC
		public static string HashWith(this string input, HashAlgorithm algorithm)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			byte[] inArray = algorithm.ComputeHash(bytes);
			return Convert.ToBase64String(inArray);
		}
	}
}
