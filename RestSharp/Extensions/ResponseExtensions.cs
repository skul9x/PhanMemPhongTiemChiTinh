using System;

namespace RestSharp.Extensions
{
	// Token: 0x0200002D RID: 45
	public static class ResponseExtensions
	{
		// Token: 0x0600018D RID: 397 RVA: 0x0000819C File Offset: 0x0000639C
		public static IRestResponse<T> ToAsyncResponse<T>(this IRestResponse response)
		{
			return new RestResponse<T>
			{
				ContentEncoding = response.ContentEncoding,
				ContentLength = response.ContentLength,
				ContentType = response.ContentType,
				Cookies = response.Cookies,
				ErrorException = response.ErrorException,
				ErrorMessage = response.ErrorMessage,
				Headers = response.Headers,
				RawBytes = response.RawBytes,
				ResponseStatus = response.ResponseStatus,
				ResponseUri = response.ResponseUri,
				Server = response.Server,
				StatusCode = response.StatusCode,
				StatusDescription = response.StatusDescription
			};
		}
	}
}
