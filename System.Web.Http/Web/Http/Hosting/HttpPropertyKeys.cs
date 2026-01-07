using System;

namespace System.Web.Http.Hosting
{
	/// <summary>Provides common keys for properties stored in the <see cref="P:System.Net.Http.HttpRequestMessage.Properties" />.</summary>
	// Token: 0x0200008D RID: 141
	public static class HttpPropertyKeys
	{
		/// <summary> Provides a key for the <see cref="T:System.Web.Http.HttpConfiguration" /> associated with this request. </summary>
		// Token: 0x040000D3 RID: 211
		public static readonly string HttpConfigurationKey = "MS_HttpConfiguration";

		/// <summary> Provides a key for the <see cref="T:System.Web.Http.Routing.IHttpRouteData" /> associated with this request. </summary>
		// Token: 0x040000D4 RID: 212
		public static readonly string HttpRouteDataKey = "MS_HttpRouteData";

		/// <summary> Provides a key for the current <see cref="T:System.Threading.SynchronizationContext" /> stored in <see cref="M:HttpRequestMessage.Properties" />. If <see cref="M:SynchronizationContext.Current" /> is null then no context is stored. </summary>
		// Token: 0x040000D5 RID: 213
		public static readonly string SynchronizationContextKey = "MS_SynchronizationContext";

		/// <summary> Provides a key for the collection of resources that should be disposed when a request is disposed. </summary>
		// Token: 0x040000D6 RID: 214
		public static readonly string DisposableRequestResourcesKey = "MS_DisposableRequestResources";

		/// <summary> Provides a key for the <see cref="T:System.Web.Http.Dependencies.IDependencyScope" /> associated with this request.</summary>
		// Token: 0x040000D7 RID: 215
		public static readonly string DependencyScope = "MS_DependencyScope";

		/// <summary>Provides a key for the client certificate for this request.</summary>
		// Token: 0x040000D8 RID: 216
		public static readonly string ClientCertificateKey = "MS_ClientCertificate";

		/// <summary>Provides a key for a delegate which can retrieve the client certificate for this request.</summary>
		// Token: 0x040000D9 RID: 217
		public static readonly string RetrieveClientCertificateDelegateKey = "MS_RetrieveClientCertificateDelegate";

		/// <summary> Provides a key for the <see cref="T:System.Guid" /> stored in <see cref="P:System.Net.Http.HttpRequestMessage.Properties" />. This is the correlation ID for that request. </summary>
		// Token: 0x040000DA RID: 218
		public static readonly string RequestCorrelationKey = "MS_RequestId";

		/// <summary>Provides a key that indicates whether the request originates from a local address.</summary>
		// Token: 0x040000DB RID: 219
		public static readonly string IsLocalKey = "MS_IsLocal";

		/// <summary>Provides a key that indicates whether error details are to be included in the response for this HTTP request.</summary>
		// Token: 0x040000DC RID: 220
		public static readonly string IncludeErrorDetailKey = "MS_IncludeErrorDetail";

		/// <summary>Provides a key for the parsed query string stored in <see cref="P:System.Net.Http.HttpRequestMessage.Properties" />.</summary>
		// Token: 0x040000DD RID: 221
		public static readonly string RequestQueryNameValuePairsKey = "MS_QueryNameValuePairs";
	}
}
