using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> This class provides a mapping from an arbitrary HTTP request header field to a <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> used to select <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> instances for handling the entity body of an <see cref="T:System.Net.Http.HttpRequestMessage" /> or <see cref="T:System.Net.Http.HttpResponseMessage" />. &lt;remarks&gt;This class only checks header fields associated with <see cref="M:HttpRequestMessage.Headers" /> for a match. It does not check header fields associated with <see cref="M:HttpResponseMessage.Headers" /> or <see cref="M:HttpContent.Headers" /> instances.&lt;/remarks&gt;</summary>
	// Token: 0x02000041 RID: 65
	public class RequestHeaderMapping : MediaTypeMapping
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> class. </summary>
		/// <param name="headerName">Name of the header to match.</param>
		/// <param name="headerValue">The header value to match.</param>
		/// <param name="valueComparison">The value comparison to use when matching headerValue.</param>
		/// <param name="isValueSubstring">if set to true then headerValue is  considered a match if it matches a substring of the actual header value.</param>
		/// <param name="mediaType">The media type to use if headerName and headerValue  is considered a match.</param>
		// Token: 0x0600021E RID: 542 RVA: 0x00009590 File Offset: 0x00007790
		public RequestHeaderMapping(string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, string mediaType) : base(mediaType)
		{
			this.Initialize(headerName, headerValue, valueComparison, isValueSubstring);
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> class. </summary>
		/// <param name="headerName">Name of the header to match.</param>
		/// <param name="headerValue">The header value to match.</param>
		/// <param name="valueComparison">The <see cref="T:System.StringComparison" /> to use when matching headerValue.</param>
		/// <param name="isValueSubstring">if set to true then headerValue is  considered a match if it matches a substring of the actual header value.</param>
		/// <param name="mediaType">The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> to use if headerName and headerValue  is considered a match.</param>
		// Token: 0x0600021F RID: 543 RVA: 0x000095A5 File Offset: 0x000077A5
		public RequestHeaderMapping(string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, MediaTypeHeaderValue mediaType) : base(mediaType)
		{
			this.Initialize(headerName, headerValue, valueComparison, isValueSubstring);
		}

		/// <summary> Gets the name of the header to match. </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000220 RID: 544 RVA: 0x000095BA File Offset: 0x000077BA
		// (set) Token: 0x06000221 RID: 545 RVA: 0x000095C2 File Offset: 0x000077C2
		public string HeaderName { get; private set; }

		/// <summary> Gets the header value to match. </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000095CB File Offset: 0x000077CB
		// (set) Token: 0x06000223 RID: 547 RVA: 0x000095D3 File Offset: 0x000077D3
		public string HeaderValue { get; private set; }

		/// <summary> Gets the <see cref="T:System.StringComparison" /> to use when matching <see cref="M:HeaderValue" />. </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000224 RID: 548 RVA: 0x000095DC File Offset: 0x000077DC
		// (set) Token: 0x06000225 RID: 549 RVA: 0x000095E4 File Offset: 0x000077E4
		public StringComparison HeaderValueComparison { get; private set; }

		/// <summary> Gets a value indicating whether <see cref="M:HeaderValue" /> is  a matched as a substring of the actual header value. this instance is value substring. </summary>
		/// <returns>true<see cref="P:System.Net.Http.Formatting.RequestHeaderMapping.HeaderValue" />false</returns>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000095ED File Offset: 0x000077ED
		// (set) Token: 0x06000227 RID: 551 RVA: 0x000095F5 File Offset: 0x000077F5
		public bool IsValueSubstring { get; private set; }

		/// <summary> Returns a value indicating whether the current <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> instance can return a <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> from request. </summary>
		/// <returns> The quality of the match. It must be between 0.0 and 1.0. A value of 0.0 signifies no match. A value of 1.0 signifies a complete match. </returns>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> to check.</param>
		// Token: 0x06000228 RID: 552 RVA: 0x000095FE File Offset: 0x000077FE
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return RequestHeaderMapping.MatchHeaderValue(request, this.HeaderName, this.HeaderValue, this.HeaderValueComparison, this.IsValueSubstring);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000962C File Offset: 0x0000782C
		private static double MatchHeaderValue(HttpRequestMessage request, string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring)
		{
			IEnumerable<string> enumerable;
			if (request.Headers.TryGetValues(headerName, out enumerable))
			{
				foreach (string text in enumerable)
				{
					if (isValueSubstring)
					{
						if (text.IndexOf(headerValue, valueComparison) != -1)
						{
							return 1.0;
						}
					}
					else if (text.Equals(headerValue, valueComparison))
					{
						return 1.0;
					}
				}
			}
			return 0.0;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000096BC File Offset: 0x000078BC
		private void Initialize(string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring)
		{
			if (string.IsNullOrWhiteSpace(headerName))
			{
				throw Error.ArgumentNull("headerName");
			}
			if (string.IsNullOrWhiteSpace(headerValue))
			{
				throw Error.ArgumentNull("headerValue");
			}
			StringComparisonHelper.Validate(valueComparison, "valueComparison");
			this.HeaderName = headerName;
			this.HeaderValue = headerValue;
			this.HeaderValueComparison = valueComparison;
			this.IsValueSubstring = isValueSubstring;
		}
	}
}
