using System;
using System.ComponentModel;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Represents the message extensions for the HTTP response from an ASP.NET operation.</summary>
	// Token: 0x02000045 RID: 69
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpResponseMessageExtensions
	{
		/// <summary>Attempts to retrieve the value of the content for the <see cref="T:System.Net.Http.HttpResponseMessageExtensions" />.</summary>
		/// <returns>The result of the retrieval of value of the content.</returns>
		/// <param name="response">The response of the operation.</param>
		/// <param name="value">The value of the content.</param>
		/// <typeparam name="T">The type of the value to retrieve.</typeparam>
		// Token: 0x06000189 RID: 393 RVA: 0x00007AD8 File Offset: 0x00005CD8
		public static bool TryGetContentValue<T>(this HttpResponseMessage response, out T value)
		{
			if (response == null)
			{
				throw Error.ArgumentNull("response");
			}
			ObjectContent objectContent = response.Content as ObjectContent;
			if (objectContent != null && objectContent.Value is T)
			{
				value = (T)((object)objectContent.Value);
				return true;
			}
			value = default(T);
			return false;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007B2A File Offset: 0x00005D2A
		internal static void EnsureResponseHasRequest(this HttpResponseMessage response, HttpRequestMessage request)
		{
			if (response != null && response.RequestMessage == null)
			{
				response.RequestMessage = request;
			}
		}
	}
}
