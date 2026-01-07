using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Provides extension methods for the <see cref="T:System.Net.Http.Headers.HttpRequestHeaders" /> class.</summary>
	// Token: 0x02000021 RID: 33
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpRequestHeadersExtensions
	{
		/// <summary>Gets any cookie headers present in the request.</summary>
		/// <returns>A collection of <see cref="T:System.Net.Http.Headers.CookieHeaderValue" /> instances.</returns>
		/// <param name="headers">The request headers.</param>
		// Token: 0x060000D3 RID: 211 RVA: 0x00005228 File Offset: 0x00003428
		public static Collection<CookieHeaderValue> GetCookies(this HttpRequestHeaders headers)
		{
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			Collection<CookieHeaderValue> collection = new Collection<CookieHeaderValue>();
			IEnumerable<string> enumerable;
			if (headers.TryGetValues("Cookie", out enumerable))
			{
				foreach (string input in enumerable)
				{
					CookieHeaderValue item;
					if (CookieHeaderValue.TryParse(input, out item))
					{
						collection.Add(item);
					}
				}
			}
			return collection;
		}

		/// <summary>Gets any cookie headers present in the request that contain a cookie state whose name that matches the specified value.</summary>
		/// <returns>A collection of <see cref="T:System.Net.Http.Headers.CookieHeaderValue" /> instances.</returns>
		/// <param name="headers">The request headers.</param>
		/// <param name="name">The cookie state name to match.</param>
		// Token: 0x060000D4 RID: 212 RVA: 0x000052DC File Offset: 0x000034DC
		public static Collection<CookieHeaderValue> GetCookies(this HttpRequestHeaders headers, string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IEnumerable<CookieHeaderValue> cookies = headers.GetCookies();
			CookieHeaderValue[] list = (from header in cookies
			where header.Cookies.Any((CookieState state) => string.Equals(state.Name, name, StringComparison.OrdinalIgnoreCase))
			select header).ToArray<CookieHeaderValue>();
			return new Collection<CookieHeaderValue>(list);
		}

		// Token: 0x0400003A RID: 58
		private const string Cookie = "Cookie";
	}
}
