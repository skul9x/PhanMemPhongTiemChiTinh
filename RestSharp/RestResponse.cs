using System;
using System.Diagnostics;

namespace RestSharp
{
	// Token: 0x02000047 RID: 71
	[DebuggerDisplay("{DebuggerDisplay()}")]
	public class RestResponse<T> : RestResponseBase, IRestResponse<T>, IRestResponse
	{
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000CD86 File Offset: 0x0000AF86
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0000CD8E File Offset: 0x0000AF8E
		public T Data { get; set; }

		// Token: 0x0600046A RID: 1130 RVA: 0x0000CD98 File Offset: 0x0000AF98
		public static explicit operator RestResponse<T>(RestResponse response)
		{
			return new RestResponse<T>
			{
				ContentEncoding = response.ContentEncoding,
				ContentLength = response.ContentLength,
				ContentType = response.ContentType,
				Cookies = response.Cookies,
				ErrorMessage = response.ErrorMessage,
				ErrorException = response.ErrorException,
				Headers = response.Headers,
				RawBytes = response.RawBytes,
				ResponseStatus = response.ResponseStatus,
				ResponseUri = response.ResponseUri,
				Server = response.Server,
				StatusCode = response.StatusCode,
				StatusDescription = response.StatusDescription,
				Request = response.Request
			};
		}
	}
}
