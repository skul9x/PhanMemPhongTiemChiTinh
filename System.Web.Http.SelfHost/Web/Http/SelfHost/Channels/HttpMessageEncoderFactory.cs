using System;
using System.IO;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.SelfHost.Properties;
using System.Web.Http.SelfHost.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x02000011 RID: 17
	internal class HttpMessageEncoderFactory : MessageEncoderFactory
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000044BE File Offset: 0x000026BE
		public HttpMessageEncoderFactory()
		{
			this._encoder = new HttpMessageEncoderFactory.HttpMessageEncoder();
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000044D1 File Offset: 0x000026D1
		public override MessageEncoder Encoder
		{
			get
			{
				return this._encoder;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000044D9 File Offset: 0x000026D9
		public override MessageVersion MessageVersion
		{
			get
			{
				return MessageVersion.None;
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000044E0 File Offset: 0x000026E0
		public override MessageEncoder CreateSessionEncoder()
		{
			throw Error.NotSupported(SRResources.HttpMessageEncoderFactoryDoesNotSupportSessionEncoder, new object[]
			{
				typeof(HttpMessageEncoderFactory).Name
			});
		}

		// Token: 0x04000012 RID: 18
		private HttpMessageEncoderFactory.HttpMessageEncoder _encoder;

		// Token: 0x02000012 RID: 18
		private class HttpMessageEncoder : MessageEncoder
		{
			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004511 File Offset: 0x00002711
			public override string ContentType
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004518 File Offset: 0x00002718
			public override string MediaType
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000451F File Offset: 0x0000271F
			public override MessageVersion MessageVersion
			{
				get
				{
					return MessageVersion.None;
				}
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00004526 File Offset: 0x00002726
			public override bool IsContentTypeSupported(string contentType)
			{
				if (contentType == null)
				{
					throw Error.ArgumentNull("contentType");
				}
				return true;
			}

			// Token: 0x060000A9 RID: 169 RVA: 0x00004538 File Offset: 0x00002738
			public override Message ReadMessage(ArraySegment<byte> buffer, BufferManager bufferManager, string contentType)
			{
				if (bufferManager == null)
				{
					throw Error.ArgumentNull("bufferManager");
				}
				HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
				httpRequestMessage.Content = new HttpMessageEncoderFactory.HttpMessageEncoder.ByteArrayBufferManagerContent(bufferManager, buffer.Array, buffer.Offset, buffer.Count);
				if (!string.IsNullOrEmpty(contentType))
				{
					httpRequestMessage.Content.Headers.TryAddWithoutValidation("Content-Type", contentType);
				}
				Message message = httpRequestMessage.ToMessage();
				message.Properties.Encoder = this;
				return message;
			}

			// Token: 0x060000AA RID: 170 RVA: 0x000045B0 File Offset: 0x000027B0
			public override Message ReadMessage(Stream stream, int maxSizeOfHeaders, string contentType)
			{
				if (stream == null)
				{
					throw Error.ArgumentNull("stream");
				}
				HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
				httpRequestMessage.Content = new StreamContent(stream);
				if (!string.IsNullOrEmpty(contentType))
				{
					httpRequestMessage.Content.Headers.TryAddWithoutValidation("Content-Type", contentType);
				}
				Message message = httpRequestMessage.ToMessage();
				message.Properties.Encoder = this;
				return message;
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00004610 File Offset: 0x00002810
			public override ArraySegment<byte> WriteMessage(Message message, int maxMessageSize, BufferManager bufferManager, int messageOffset)
			{
				if (message == null)
				{
					throw Error.ArgumentNull("message");
				}
				if (bufferManager == null)
				{
					throw Error.ArgumentNull("bufferManager");
				}
				if (maxMessageSize < 0)
				{
					throw Error.ArgumentOutOfRange("maxMessageSize", maxMessageSize, SRResources.NonnegativeNumberRequired, new object[0]);
				}
				if (messageOffset < 0)
				{
					throw Error.ArgumentOutOfRange("messageOffset", messageOffset, SRResources.NonnegativeNumberRequired, new object[0]);
				}
				if (messageOffset > maxMessageSize)
				{
					throw Error.Argument(string.Empty, SRResources.ParameterMustBeLessThanOrEqualSecondParameter, new object[]
					{
						"messageOffset",
						"maxMessageSize"
					});
				}
				ArraySegment<byte> result;
				using (BufferManagerOutputStream bufferManagerOutputStream = new BufferManagerOutputStream("MaxSentMessageSizeExceeded", 0, maxMessageSize, bufferManager))
				{
					bufferManagerOutputStream.Skip(messageOffset);
					this.WriteMessage(message, bufferManagerOutputStream);
					int num;
					byte[] array = bufferManagerOutputStream.ToArray(out num);
					ArraySegment<byte> arraySegment = new ArraySegment<byte>(array, 0, num - messageOffset);
					HttpMessageEncodingRequestContext contextFromMessage = HttpMessageEncodingRequestContext.GetContextFromMessage(message);
					contextFromMessage.BufferManager = bufferManager;
					contextFromMessage.BufferToReturn = array;
					result = arraySegment;
				}
				return result;
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004748 File Offset: 0x00002948
			public override void WriteMessage(Message message, Stream stream)
			{
				if (message == null)
				{
					throw Error.ArgumentNull("message");
				}
				if (stream == null)
				{
					throw Error.ArgumentNull("stream");
				}
				this.ThrowIfMismatchedMessageVersion(message);
				message.Properties.Encoder = this;
				HttpResponseMessage httpResponseMessageOrThrow = HttpMessageEncoderFactory.HttpMessageEncoder.GetHttpResponseMessageOrThrow(message);
				if (httpResponseMessageOrThrow.Content != null)
				{
					HttpMessageEncodingRequestContext requestContext = HttpMessageEncodingRequestContext.GetContextFromMessage(message);
					try
					{
						httpResponseMessageOrThrow.Content.CopyToAsync(stream).Catch(delegate(CatchInfo info)
						{
							if (requestContext != null)
							{
								requestContext.Exception = info.Exception;
							}
							return info.Throw();
						}, default(CancellationToken)).Wait();
					}
					catch (Exception exception)
					{
						if (requestContext != null)
						{
							requestContext.Exception = exception;
						}
						throw;
					}
				}
			}

			// Token: 0x060000AD RID: 173 RVA: 0x00004804 File Offset: 0x00002A04
			internal void ThrowIfMismatchedMessageVersion(Message message)
			{
				if (message.Version != this.MessageVersion)
				{
					throw new ProtocolException(Error.Format(SRResources.EncoderMessageVersionMismatch, new object[]
					{
						message.Version,
						this.MessageVersion
					}));
				}
			}

			// Token: 0x060000AE RID: 174 RVA: 0x0000484C File Offset: 0x00002A4C
			private static HttpResponseMessage GetHttpResponseMessageOrThrow(Message message)
			{
				HttpResponseMessage httpResponseMessage = message.ToHttpResponseMessage();
				if (httpResponseMessage == null)
				{
					throw Error.InvalidOperation(SRResources.MessageInvalidForHttpMessageEncoder, new object[]
					{
						HttpMessageEncoderFactory.HttpMessageEncoder._httpBindingClassName,
						"ToMessage",
						HttpMessageEncoderFactory.HttpMessageEncoder._httpResponseMessageClassName
					});
				}
				return httpResponseMessage;
			}

			// Token: 0x04000013 RID: 19
			private const string ContentTypeHeaderName = "Content-Type";

			// Token: 0x04000014 RID: 20
			private const string MaxSentMessageSizeExceededResourceStringName = "MaxSentMessageSizeExceeded";

			// Token: 0x04000015 RID: 21
			private static readonly string _httpBindingClassName = typeof(HttpBinding).FullName;

			// Token: 0x04000016 RID: 22
			private static readonly string _httpResponseMessageClassName = typeof(HttpResponseMessage).FullName;

			// Token: 0x02000013 RID: 19
			private class ByteArrayBufferManagerContent : ByteArrayContent
			{
				// Token: 0x060000B1 RID: 177 RVA: 0x000048C1 File Offset: 0x00002AC1
				public ByteArrayBufferManagerContent(BufferManager bufferManager, byte[] content, int offset, int count) : base(content, offset, count)
				{
					this._bufferManager = bufferManager;
					this._content = content;
				}

				// Token: 0x060000B2 RID: 178 RVA: 0x000048DC File Offset: 0x00002ADC
				protected override void Dispose(bool disposing)
				{
					try
					{
						if (disposing)
						{
							BufferManager bufferManager = Interlocked.Exchange<BufferManager>(ref this._bufferManager, null);
							if (bufferManager != null)
							{
								bufferManager.ReturnBuffer(this._content);
								this._content = null;
							}
						}
					}
					finally
					{
						base.Dispose(disposing);
					}
				}

				// Token: 0x04000017 RID: 23
				private BufferManager _bufferManager;

				// Token: 0x04000018 RID: 24
				private byte[] _content;
			}
		}
	}
}
