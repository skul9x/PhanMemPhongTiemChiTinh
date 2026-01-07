using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.Properties;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x0200001D RID: 29
	internal class HttpMessageEncodingRequestContext : RequestContext
	{
		// Token: 0x0600011A RID: 282 RVA: 0x000056AA File Offset: 0x000038AA
		public HttpMessageEncodingRequestContext(RequestContext innerContext)
		{
			this._innerContext = innerContext;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000056B9 File Offset: 0x000038B9
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000056C1 File Offset: 0x000038C1
		internal Exception Exception { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000056CA File Offset: 0x000038CA
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000056D2 File Offset: 0x000038D2
		internal BufferManager BufferManager { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000056DB File Offset: 0x000038DB
		// (set) Token: 0x06000120 RID: 288 RVA: 0x000056E3 File Offset: 0x000038E3
		internal byte[] BufferToReturn { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000056EC File Offset: 0x000038EC
		public override Message RequestMessage
		{
			get
			{
				if (this._configuredRequestMessage == null)
				{
					this._configuredRequestMessage = HttpMessageEncodingRequestContext.ConfigureRequestMessage(this._innerContext.RequestMessage);
				}
				return this._configuredRequestMessage;
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005712 File Offset: 0x00003912
		public override void Abort()
		{
			this.Cleanup();
			this._innerContext.Abort();
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005725 File Offset: 0x00003925
		public override IAsyncResult BeginReply(Message message, TimeSpan timeout, AsyncCallback callback, object state)
		{
			this.ConfigureResponseMessage(message);
			return this._innerContext.BeginReply(message, timeout, callback, state);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000573E File Offset: 0x0000393E
		public override IAsyncResult BeginReply(Message message, AsyncCallback callback, object state)
		{
			this.ConfigureResponseMessage(message);
			return this._innerContext.BeginReply(message, callback, state);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005755 File Offset: 0x00003955
		public override void Close(TimeSpan timeout)
		{
			this.Cleanup();
			this._innerContext.Close(timeout);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005769 File Offset: 0x00003969
		public override void Close()
		{
			this.Cleanup();
			this._innerContext.Close();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000577C File Offset: 0x0000397C
		public override void EndReply(IAsyncResult result)
		{
			try
			{
				this._innerContext.EndReply(result);
			}
			catch (Exception exception)
			{
				this.Exception = exception;
				throw;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000057B4 File Offset: 0x000039B4
		public override void Reply(Message message, TimeSpan timeout)
		{
			this.ConfigureResponseMessage(message);
			this._innerContext.Reply(message, timeout);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000057CA File Offset: 0x000039CA
		public override void Reply(Message message)
		{
			this.ConfigureResponseMessage(message);
			this._innerContext.Reply(message);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000057DF File Offset: 0x000039DF
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.BufferManager != null && this.BufferToReturn != null)
			{
				this.BufferManager.ReturnBuffer(this.BufferToReturn);
				this.BufferToReturn = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00005814 File Offset: 0x00003A14
		internal static HttpMessageEncodingRequestContext GetContextFromMessage(Message message)
		{
			HttpMessageEncodingRequestContext result = null;
			message.Properties.TryGetValue("MS_HttpMessageEncodingRequestContextKey", out result);
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005838 File Offset: 0x00003A38
		private void Cleanup()
		{
			if (this._configuredRequestMessage != null)
			{
				try
				{
					this._configuredRequestMessage.Close();
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005870 File Offset: 0x00003A70
		private static void CopyHeadersToNameValueCollection(HttpHeaders headers, NameValueCollection nameValueCollection)
		{
			foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in headers)
			{
				foreach (string value in keyValuePair.Value)
				{
					nameValueCollection.Add(keyValuePair.Key, value);
				}
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000058F8 File Offset: 0x00003AF8
		private static Message ConfigureRequestMessage(Message message)
		{
			if (message == null)
			{
				return null;
			}
			HttpRequestMessageProperty httpRequestMessageProperty;
			if (!message.Properties.TryGetValue(HttpRequestMessageProperty.Name, out httpRequestMessageProperty))
			{
				throw Error.InvalidOperation(SRResources.RequestMissingHttpRequestMessageProperty, new object[]
				{
					HttpRequestMessageProperty.Name,
					typeof(HttpRequestMessageProperty).Name
				});
			}
			Uri to = message.Headers.To;
			if (to == null)
			{
				throw Error.InvalidOperation(SRResources.RequestMissingToHeader, new object[0]);
			}
			HttpRequestMessage httpRequestMessage = message.ToHttpRequestMessage();
			if (httpRequestMessage == null)
			{
				if (!message.IsEmpty)
				{
					throw Error.InvalidOperation(SRResources.NonHttpMessageMustBeEmpty, new object[]
					{
						"ToHttpRequestMessage",
						typeof(HttpMessage).Name
					});
				}
				httpRequestMessage = new HttpRequestMessage();
				Message message2 = message;
				message = httpRequestMessage.ToMessage();
				message.Properties.CopyProperties(message2.Properties);
				message2.Close();
			}
			else
			{
				message.Headers.Clear();
			}
			foreach (KeyValuePair<string, object> keyValuePair in ((IEnumerable<KeyValuePair<string, object>>)message.Properties))
			{
				httpRequestMessage.Properties.Add(keyValuePair.Key, keyValuePair.Value);
			}
			if (httpRequestMessage.Content == null)
			{
				httpRequestMessage.Content = new ByteArrayContent(new byte[0]);
			}
			else
			{
				httpRequestMessage.Content.Headers.Clear();
			}
			message.Headers.To = to;
			httpRequestMessage.RequestUri = to;
			httpRequestMessage.Method = HttpMethodHelper.GetHttpMethod(httpRequestMessageProperty.Method);
			WebHeaderCollection headers = httpRequestMessageProperty.Headers;
			foreach (string name in headers.AllKeys)
			{
				string value = headers[name];
				if (!httpRequestMessage.Headers.TryAddWithoutValidation(name, value))
				{
					httpRequestMessage.Content.Headers.TryAddWithoutValidation(name, value);
				}
			}
			return message;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005AF0 File Offset: 0x00003CF0
		private void ConfigureResponseMessage(Message message)
		{
			HttpResponseMessageProperty httpResponseMessageProperty = new HttpResponseMessageProperty();
			HttpResponseMessage httpResponseMessage = message.ToHttpResponseMessage();
			if (httpResponseMessage == null)
			{
				httpResponseMessageProperty.StatusCode = HttpStatusCode.InternalServerError;
				httpResponseMessageProperty.SuppressEntityBody = true;
			}
			else
			{
				httpResponseMessageProperty.StatusCode = httpResponseMessage.StatusCode;
				if (httpResponseMessage.ReasonPhrase != null && httpResponseMessage.ReasonPhrase != "OK")
				{
					httpResponseMessageProperty.StatusDescription = httpResponseMessage.ReasonPhrase;
				}
				HttpMessageEncodingRequestContext.CopyHeadersToNameValueCollection(httpResponseMessage.Headers, httpResponseMessageProperty.Headers);
				HttpContent content = httpResponseMessage.Content;
				if (content != null)
				{
					HttpMessageEncodingRequestContext.CopyHeadersToNameValueCollection(httpResponseMessage.Content.Headers, httpResponseMessageProperty.Headers);
				}
				else
				{
					httpResponseMessageProperty.SuppressEntityBody = true;
				}
			}
			message.Properties.Clear();
			message.Headers.Clear();
			message.Properties.Add(HttpResponseMessageProperty.Name, httpResponseMessageProperty);
			message.Properties.Add("MS_HttpMessageEncodingRequestContextKey", this);
		}

		// Token: 0x04000032 RID: 50
		private const string HttpMessageEncodingRequestContextPropertyName = "MS_HttpMessageEncodingRequestContextKey";

		// Token: 0x04000033 RID: 51
		private const string DefaultReasonPhrase = "OK";

		// Token: 0x04000034 RID: 52
		private RequestContext _innerContext;

		// Token: 0x04000035 RID: 53
		private Message _configuredRequestMessage;
	}
}
