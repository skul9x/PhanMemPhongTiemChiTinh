using System;
using System.Net.Http;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.Properties;
using System.Xml;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x02000010 RID: 16
	internal sealed class HttpMessage : Message
	{
		// Token: 0x06000089 RID: 137 RVA: 0x00004140 File Offset: 0x00002340
		public HttpMessage(HttpRequestMessage request)
		{
			this._request = request;
			this.Headers.To = request.RequestUri;
			this.IsRequest = true;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004167 File Offset: 0x00002367
		public HttpMessage(HttpResponseMessage response)
		{
			this._response = response;
			this.IsRequest = false;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008B RID: 139 RVA: 0x0000417D File Offset: 0x0000237D
		public override MessageVersion Version
		{
			get
			{
				this.EnsureNotDisposed();
				return MessageVersion.None;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000418A File Offset: 0x0000238A
		public override MessageHeaders Headers
		{
			get
			{
				this.EnsureNotDisposed();
				if (this._headers == null)
				{
					this._headers = new MessageHeaders(MessageVersion.None);
				}
				return this._headers;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000041B0 File Offset: 0x000023B0
		public override MessageProperties Properties
		{
			get
			{
				this.EnsureNotDisposed();
				if (this._properties == null)
				{
					this._properties = new MessageProperties();
					this._properties.AllowOutputBatching = false;
				}
				return this._properties;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000041E0 File Offset: 0x000023E0
		public override bool IsEmpty
		{
			get
			{
				long? httpContentLength = this.GetHttpContentLength();
				return httpContentLength != null && httpContentLength.Value == 0L;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000420A File Offset: 0x0000240A
		public override bool IsFault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000420D File Offset: 0x0000240D
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004215 File Offset: 0x00002415
		public bool IsRequest { get; private set; }

		// Token: 0x06000092 RID: 146 RVA: 0x00004220 File Offset: 0x00002420
		public HttpRequestMessage GetHttpRequestMessage(bool extract)
		{
			this.EnsureNotDisposed();
			if (extract)
			{
				HttpRequestMessage request = this._request;
				this._request = null;
				return request;
			}
			return this._request;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000424C File Offset: 0x0000244C
		public HttpResponseMessage GetHttpResponseMessage(bool extract)
		{
			this.EnsureNotDisposed();
			if (extract)
			{
				HttpResponseMessage response = this._response;
				this._response = null;
				return response;
			}
			return this._response;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004278 File Offset: 0x00002478
		protected override void OnWriteBodyContents(XmlDictionaryWriter writer)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000428A File Offset: 0x0000248A
		protected override MessageBuffer OnCreateBufferedCopy(int maxBufferSize)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000429C File Offset: 0x0000249C
		protected override XmlDictionaryReader OnGetReaderAtBodyContents()
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000042AE File Offset: 0x000024AE
		protected override string OnGetBodyAttribute(string localName, string ns)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000042C0 File Offset: 0x000024C0
		protected override void OnWriteStartBody(XmlDictionaryWriter writer)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000042D2 File Offset: 0x000024D2
		protected override void OnWriteStartEnvelope(XmlDictionaryWriter writer)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000042E4 File Offset: 0x000024E4
		protected override void OnBodyToString(XmlDictionaryWriter writer)
		{
			if (writer == null)
			{
				throw Error.ArgumentNull("writer");
			}
			long? httpContentLength = this.GetHttpContentLength();
			string text;
			if (this.IsRequest)
			{
				text = ((httpContentLength != null) ? Error.Format(SRResources.MessageBodyIsHttpRequestMessageWithKnownContentLength, new object[]
				{
					httpContentLength.Value
				}) : SRResources.MessageBodyIsHttpRequestMessageWithUnknownContentLength);
			}
			else
			{
				text = ((httpContentLength != null) ? Error.Format(SRResources.MessageBodyIsHttpResponseMessageWithKnownContentLength, new object[]
				{
					httpContentLength.Value
				}) : SRResources.MessageBodyIsHttpResponseMessageWithUnknownContentLength);
			}
			writer.WriteString(text);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000437D File Offset: 0x0000257D
		protected override void OnWriteMessage(XmlDictionaryWriter writer)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000438F File Offset: 0x0000258F
		protected override void OnWriteStartHeaders(XmlDictionaryWriter writer)
		{
			throw Error.NotSupported(HttpMessage.GetNotSupportedMessage(), new object[0]);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000043A4 File Offset: 0x000025A4
		protected override void OnClose()
		{
			base.OnClose();
			if (this._request != null)
			{
				this._request.DisposeRequestResources();
				this._request.Dispose();
				this._request = null;
			}
			if (this._response != null)
			{
				this._response.Dispose();
				this._response = null;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000043F8 File Offset: 0x000025F8
		private static string GetNotSupportedMessage()
		{
			return Error.Format(SRResources.MessageReadWriteCopyNotSupported, new object[]
			{
				"ToHttpRequestMessage",
				"ToHttpResponseMessage",
				typeof(HttpMessage).Name
			});
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000443C File Offset: 0x0000263C
		private void EnsureNotDisposed()
		{
			if (base.IsDisposed)
			{
				throw Error.ObjectDisposed(SRResources.MessageClosed, new object[]
				{
					typeof(Message).Name
				});
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004478 File Offset: 0x00002678
		private long? GetHttpContentLength()
		{
			HttpContent httpContent = this.IsRequest ? this.GetHttpRequestMessage(false).Content : this.GetHttpResponseMessage(false).Content;
			if (httpContent == null)
			{
				return new long?(0L);
			}
			return httpContent.Headers.ContentLength;
		}

		// Token: 0x0400000D RID: 13
		private HttpRequestMessage _request;

		// Token: 0x0400000E RID: 14
		private HttpResponseMessage _response;

		// Token: 0x0400000F RID: 15
		private MessageHeaders _headers;

		// Token: 0x04000010 RID: 16
		private MessageProperties _properties;
	}
}
