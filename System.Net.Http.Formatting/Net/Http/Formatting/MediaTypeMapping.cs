using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> An abstract base class used to create an association between <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have certain characteristics  and a specific <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" />.  </summary>
	// Token: 0x0200003E RID: 62
	public abstract class MediaTypeMapping
	{
		/// <summary> Initializes a new instance of a <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> with the given mediaType value. </summary>
		/// <param name="mediaType"> The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> that is associated with <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have the given characteristics of the  <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </param>
		// Token: 0x06000209 RID: 521 RVA: 0x000092ED File Offset: 0x000074ED
		protected MediaTypeMapping(MediaTypeHeaderValue mediaType)
		{
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = mediaType;
		}

		/// <summary> Initializes a new instance of a <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> with the given mediaType value. </summary>
		/// <param name="mediaType"> The <see cref="T:System.String" /> that is associated with <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have the given characteristics of the  <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </param>
		// Token: 0x0600020A RID: 522 RVA: 0x0000930A File Offset: 0x0000750A
		protected MediaTypeMapping(string mediaType)
		{
			if (string.IsNullOrWhiteSpace(mediaType))
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = new MediaTypeHeaderValue(mediaType);
		}

		/// <summary> Gets the <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> that is associated with <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have the given characteristics of the  <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </summary>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00009331 File Offset: 0x00007531
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00009339 File Offset: 0x00007539
		public MediaTypeHeaderValue MediaType { get; private set; }

		/// <summary> Returns the quality of the match of the <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> associated with request. </summary>
		/// <returns> The quality of the match. It must be between 0.0 and 1.0. A value of 0.0 signifies no match. A value of 1.0 signifies a complete match. </returns>
		/// <param name="request"> The <see cref="T:System.Net.Http.HttpRequestMessage" /> to evaluate for the characteristics  associated with the <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> of the <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </param>
		// Token: 0x0600020D RID: 525
		public abstract double TryMatchMediaType(HttpRequestMessage request);
	}
}
