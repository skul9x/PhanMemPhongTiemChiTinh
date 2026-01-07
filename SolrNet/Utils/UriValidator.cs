using System;
using SolrNet.Exceptions;

namespace SolrNet.Utils
{
	// Token: 0x02000151 RID: 337
	public static class UriValidator
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x00022920 File Offset: 0x00020B20
		public static string ValidateHTTP(string s)
		{
			try
			{
				Uri uri = new Uri(s);
				if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
				{
					throw new InvalidURLException("Only HTTP or HTTPS protocols are supported");
				}
			}
			catch (ArgumentException innerException)
			{
				throw new InvalidURLException(string.Format("Invalid URL '{0}'", s), innerException);
			}
			catch (UriFormatException innerException2)
			{
				throw new InvalidURLException(string.Format("Invalid URL '{0}'", s), innerException2);
			}
			return s;
		}
	}
}
