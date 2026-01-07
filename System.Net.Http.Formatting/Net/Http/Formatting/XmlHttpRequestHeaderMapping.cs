using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> A <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> that maps the X-Requested-With http header field set by AJAX XmlHttpRequest (XHR) to the media type application/json if no explicit Accept header fields are present in the request. </summary>
	// Token: 0x02000045 RID: 69
	public class XmlHttpRequestHeaderMapping : RequestHeaderMapping
	{
		/// <summary> Initializes a new instance of <see cref="T:System.Net.Http.Formatting.XmlHttpRequestHeaderMapping" /> class </summary>
		// Token: 0x06000237 RID: 567 RVA: 0x0000980C File Offset: 0x00007A0C
		public XmlHttpRequestHeaderMapping()
		{
			bool isValueSubstring = true;
			MediaTypeHeaderValue applicationJsonMediaType = MediaTypeConstants.ApplicationJsonMediaType;
			base..ctor("x-requested-with", "XMLHttpRequest", StringComparison.OrdinalIgnoreCase, isValueSubstring, applicationJsonMediaType);
		}

		/// <summary> Returns a value indicating whether the current <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> instance can return a <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> from request. </summary>
		/// <returns> The quality of the match. A value of 0.0 signifies no match. A value of 1.0 signifies a complete match and that the request was made using XmlHttpRequest without an Accept header. </returns>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> to check.</param>
		// Token: 0x06000238 RID: 568 RVA: 0x00009834 File Offset: 0x00007A34
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (request.Headers.Accept.Count == 0 || (request.Headers.Accept.Count == 1 && request.Headers.Accept.First<MediaTypeWithQualityHeaderValue>().MediaType.Equals("*/*", StringComparison.Ordinal)))
			{
				return base.TryMatchMediaType(request);
			}
			return 0.0;
		}
	}
}
