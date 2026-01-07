using System;
using System.Net.Http;
using System.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x0200001E RID: 30
	internal static class HttpMessageExtensions
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00005BC8 File Offset: 0x00003DC8
		public static HttpRequestMessage ToHttpRequestMessage(this Message message)
		{
			if (message == null)
			{
				throw Error.ArgumentNull("message");
			}
			HttpMessage httpMessage = message as HttpMessage;
			if (httpMessage != null && httpMessage.IsRequest)
			{
				return httpMessage.GetHttpRequestMessage(false);
			}
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005C00 File Offset: 0x00003E00
		public static HttpRequestMessage ExtractHttpRequestMessage(this Message message)
		{
			if (message == null)
			{
				throw Error.ArgumentNull("message");
			}
			HttpMessage httpMessage = message as HttpMessage;
			if (httpMessage != null && httpMessage.IsRequest)
			{
				return httpMessage.GetHttpRequestMessage(true);
			}
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005C38 File Offset: 0x00003E38
		public static HttpResponseMessage ToHttpResponseMessage(this Message message)
		{
			if (message == null)
			{
				throw Error.ArgumentNull("message");
			}
			HttpMessage httpMessage = message as HttpMessage;
			if (httpMessage != null && !httpMessage.IsRequest)
			{
				return httpMessage.GetHttpResponseMessage(false);
			}
			return null;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005C70 File Offset: 0x00003E70
		public static HttpResponseMessage ExtractHttpResponseMessage(this Message message)
		{
			if (message == null)
			{
				throw Error.ArgumentNull("message");
			}
			HttpMessage httpMessage = message as HttpMessage;
			if (httpMessage != null && !httpMessage.IsRequest)
			{
				return httpMessage.GetHttpResponseMessage(true);
			}
			return null;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005CA6 File Offset: 0x00003EA6
		public static Message ToMessage(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return new HttpMessage(request);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005CBC File Offset: 0x00003EBC
		public static Message ToMessage(this HttpResponseMessage response)
		{
			if (response == null)
			{
				throw Error.ArgumentNull("response");
			}
			return new HttpMessage(response);
		}

		// Token: 0x04000039 RID: 57
		internal const string ToHttpRequestMessageMethodName = "ToHttpRequestMessage";

		// Token: 0x0400003A RID: 58
		internal const string ToHttpResponseMessageMethodName = "ToHttpResponseMessage";

		// Token: 0x0400003B RID: 59
		internal const string ToMessageMethodName = "ToMessage";
	}
}
