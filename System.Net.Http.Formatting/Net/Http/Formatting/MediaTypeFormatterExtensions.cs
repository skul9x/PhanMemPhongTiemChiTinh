using System;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003C RID: 60
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class MediaTypeFormatterExtensions
	{
		/// <summary> Updates the given set of formatter of <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> elements so that it associates the mediaType with <see cref="T:System.Uri" />s containing a specific query parameter and value. </summary>
		/// <param name="formatter">The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> to receive the new <see cref="T:System.Net.Http.Formatting.QueryStringMapping" /> item.</param>
		/// <param name="queryStringParameterName">The name of the query parameter.</param>
		/// <param name="queryStringParameterValue">The value assigned to that query parameter.</param>
		/// <param name="mediaType">The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> to associate  with a <see cref="T:System.Uri" /> containing a query string matching queryStringParameterName  and queryStringParameterValue.</param>
		// Token: 0x06000200 RID: 512 RVA: 0x000090E4 File Offset: 0x000072E4
		public static void AddQueryStringMapping(this MediaTypeFormatter formatter, string queryStringParameterName, string queryStringParameterValue, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			QueryStringMapping item = new QueryStringMapping(queryStringParameterName, queryStringParameterValue, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		/// <summary> Updates the given set of formatter of <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> elements so that it associates the mediaType with <see cref="T:System.Uri" />s containing a specific query parameter and value. </summary>
		/// <param name="formatter">The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> to receive the new <see cref="T:System.Net.Http.Formatting.QueryStringMapping" /> item.</param>
		/// <param name="queryStringParameterName">The name of the query parameter.</param>
		/// <param name="queryStringParameterValue">The value assigned to that query parameter.</param>
		/// <param name="mediaType">The media type to associate  with a <see cref="T:System.Uri" /> containing a query string matching queryStringParameterName and queryStringParameterValue.</param>
		// Token: 0x06000201 RID: 513 RVA: 0x00009114 File Offset: 0x00007314
		public static void AddQueryStringMapping(this MediaTypeFormatter formatter, string queryStringParameterName, string queryStringParameterValue, string mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			QueryStringMapping item = new QueryStringMapping(queryStringParameterName, queryStringParameterValue, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		/// <summary> Updates the given set of formatter of <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> elements so that it associates the mediaType with a specific HTTP request header field with a specific value. </summary>
		/// <param name="formatter">The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> to receive the new <see cref="T:System.Net.Http.Formatting.MediaRangeMapping" /> item.</param>
		/// <param name="headerName">Name of the header to match.</param>
		/// <param name="headerValue">The header value to match.</param>
		/// <param name="valueComparison">The <see cref="T:System.StringComparison" /> to use when matching headerValue.</param>
		/// <param name="isValueSubstring">if set to true then headerValue is  considered a match if it matches a substring of the actual header value.</param>
		/// <param name="mediaType">The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> to associate  with a <see cref="M:HttpRequestMessage.Header" /> entry with a name matching headerName and a value matching headerValue.</param>
		// Token: 0x06000202 RID: 514 RVA: 0x00009144 File Offset: 0x00007344
		public static void AddRequestHeaderMapping(this MediaTypeFormatter formatter, string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			RequestHeaderMapping item = new RequestHeaderMapping(headerName, headerValue, valueComparison, isValueSubstring, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		/// <summary> Updates the given set of formatter of <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> elements so that it associates the mediaType with a specific HTTP request header field with a specific value. </summary>
		/// <param name="formatter">The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> to receive the new <see cref="T:System.Net.Http.Formatting.MediaRangeMapping" /> item.</param>
		/// <param name="headerName">Name of the header to match.</param>
		/// <param name="headerValue">The header value to match.</param>
		/// <param name="valueComparison">The <see cref="T:System.StringComparison" /> to use when matching headerValue.</param>
		/// <param name="isValueSubstring">if set to true then headerValue is  considered a match if it matches a substring of the actual header value.</param>
		/// <param name="mediaType">The media type to associate  with a <see cref="M:HttpRequestMessage.Header" /> entry with a name matching headerName and a value matching headerValue.</param>
		// Token: 0x06000203 RID: 515 RVA: 0x00009178 File Offset: 0x00007378
		public static void AddRequestHeaderMapping(this MediaTypeFormatter formatter, string headerName, string headerValue, StringComparison valueComparison, bool isValueSubstring, string mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			RequestHeaderMapping item = new RequestHeaderMapping(headerName, headerValue, valueComparison, isValueSubstring, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}
	}
}
