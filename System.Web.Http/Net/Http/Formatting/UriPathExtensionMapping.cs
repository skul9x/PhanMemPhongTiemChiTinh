using System;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Routing;

namespace System.Net.Http.Formatting
{
	/// <summary>Provides <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" />s from path extensions appearing in a <see cref="T:System.Uri" />. </summary>
	// Token: 0x02000083 RID: 131
	public class UriPathExtensionMapping : MediaTypeMapping
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.Formatting.UriPathExtensionMapping" /> class. </summary>
		/// <param name="uriPathExtension">The extension corresponding to mediaType. This value should not include a dot or wildcards.</param>
		/// <param name="mediaType">The media type that will be returned if uriPathExtension is matched.</param>
		// Token: 0x060002B4 RID: 692 RVA: 0x0000B983 File Offset: 0x00009B83
		public UriPathExtensionMapping(string uriPathExtension, string mediaType) : base(mediaType)
		{
			this.Initialize(uriPathExtension);
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.Formatting.UriPathExtensionMapping" /> class. </summary>
		/// <param name="uriPathExtension">The extension corresponding to mediaType. This value should not include a dot or wildcards.</param>
		/// <param name="mediaType">The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> that will be returned if uriPathExtension is matched.</param>
		// Token: 0x060002B5 RID: 693 RVA: 0x0000B993 File Offset: 0x00009B93
		public UriPathExtensionMapping(string uriPathExtension, MediaTypeHeaderValue mediaType) : base(mediaType)
		{
			this.Initialize(uriPathExtension);
		}

		/// <summary> Gets the <see cref="T:System.Uri" /> path extension. </summary>
		/// <returns>The <see cref="T:System.Uri" /> path extension.</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000B9A3 File Offset: 0x00009BA3
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000B9AB File Offset: 0x00009BAB
		public string UriPathExtension { get; private set; }

		/// <summary> Returns a value indicating whether this <see cref="T:System.Net.Http.Formatting.UriPathExtensionMapping" /> instance can provide a <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> for the <see cref="T:System.Uri" />  of request. </summary>
		/// <returns>If this instance can match a file extension in request it returns 1.0 otherwise 0.0.</returns>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> to check.</param>
		// Token: 0x060002B8 RID: 696 RVA: 0x0000B9B4 File Offset: 0x00009BB4
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string uriPathExtensionOrNull = UriPathExtensionMapping.GetUriPathExtensionOrNull(request);
			if (!string.Equals(uriPathExtensionOrNull, this.UriPathExtension, StringComparison.OrdinalIgnoreCase))
			{
				return 0.0;
			}
			return 1.0;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		private static string GetUriPathExtensionOrNull(HttpRequestMessage request)
		{
			IHttpRouteData routeData = request.GetRouteData();
			string result;
			if (routeData != null && routeData.Values.TryGetValue(UriPathExtensionMapping.UriPathExtensionKey, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000BA28 File Offset: 0x00009C28
		private void Initialize(string uriPathExtension)
		{
			if (string.IsNullOrWhiteSpace(uriPathExtension))
			{
				throw new ArgumentNullException("uriPathExtension");
			}
			this.UriPathExtension = uriPathExtension.Trim().TrimStart(new char[]
			{
				'.'
			});
		}

		/// <summary>The <see cref="T:System.Uri" /> path extension key.</summary>
		// Token: 0x040000C1 RID: 193
		public static readonly string UriPathExtensionKey = "ext";
	}
}
