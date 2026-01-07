using System;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;

namespace System.Net.Http
{
	/// <summary>Represents a HTTP response message.</summary>
	// Token: 0x02000044 RID: 68
	public class HttpResponseMessage : IDisposable
	{
		/// <summary>Gets or sets the HTTP message version. </summary>
		/// <returns>Returns <see cref="T:System.Version" />.The HTTP message version. The default is 1.1. </returns>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000F059 File Offset: 0x0000D259
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000F061 File Offset: 0x0000D261
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.CheckDisposed();
				this.version = value;
			}
		}

		/// <summary>Gets or sets the content of a HTTP response message. </summary>
		/// <returns>Returns <see cref="T:System.Net.Http.HttpContent" />.The content of the HTTP response message.</returns>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000F084 File Offset: 0x0000D284
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000F08C File Offset: 0x0000D28C
		public HttpContent Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.CheckDisposed();
				if (Logging.On)
				{
					if (value == null)
					{
						Logging.PrintInfo(Logging.Http, this, SR.net_http_log_content_null);
					}
					else
					{
						Logging.Associate(Logging.Http, this, value);
					}
				}
				this.content = value;
			}
		}

		/// <summary>Gets or sets the status code of the HTTP response.</summary>
		/// <returns>Returns <see cref="T:System.Net.HttpStatusCode" />.The status code of the HTTP response.</returns>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000F0C3 File Offset: 0x0000D2C3
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000F0CB File Offset: 0x0000D2CB
		public HttpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
			set
			{
				if (value < (HttpStatusCode)0 || value > (HttpStatusCode)999)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.CheckDisposed();
				this.statusCode = value;
			}
		}

		/// <summary>Gets or sets the reason phrase which typically is sent by servers together with the status code. </summary>
		/// <returns>Returns <see cref="T:System.String" />.The reason phrase sent by the server.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000F0F1 File Offset: 0x0000D2F1
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0000F10D File Offset: 0x0000D30D
		public string ReasonPhrase
		{
			get
			{
				if (this.reasonPhrase != null)
				{
					return this.reasonPhrase;
				}
				return HttpStatusDescription.Get(this.StatusCode);
			}
			set
			{
				if (value != null && this.ContainsNewLineCharacter(value))
				{
					throw new FormatException(SR.net_http_reasonphrase_format_error);
				}
				this.CheckDisposed();
				this.reasonPhrase = value;
			}
		}

		/// <summary>Gets the collection of HTTP response headers. </summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.HttpResponseHeaders" />.The collection of HTTP response headers.</returns>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000F133 File Offset: 0x0000D333
		public HttpResponseHeaders Headers
		{
			get
			{
				if (this.headers == null)
				{
					this.headers = new HttpResponseHeaders();
				}
				return this.headers;
			}
		}

		/// <summary>Gets or sets the request message which led to this response message.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.HttpRequestMessage" />.The request message which led to this response message.</returns>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000F14E File Offset: 0x0000D34E
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x0000F156 File Offset: 0x0000D356
		public HttpRequestMessage RequestMessage
		{
			get
			{
				return this.requestMessage;
			}
			set
			{
				this.CheckDisposed();
				if (Logging.On && value != null)
				{
					Logging.Associate(Logging.Http, this, value);
				}
				this.requestMessage = value;
			}
		}

		/// <summary>Gets a value that indicates if the HTTP response was successful.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.A value that indicates if the HTTP response was successful. true if <see cref="P:System.Net.Http.HttpResponseMessage.StatusCode" /> was in the range 200-299; otherwise false.</returns>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000F17B File Offset: 0x0000D37B
		public bool IsSuccessStatusCode
		{
			get
			{
				return this.statusCode >= HttpStatusCode.OK && this.statusCode <= (HttpStatusCode)299;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.HttpResponseMessage" /> class.</summary>
		// Token: 0x060003D6 RID: 982 RVA: 0x0000F19C File Offset: 0x0000D39C
		public HttpResponseMessage() : this(HttpStatusCode.OK)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.HttpResponseMessage" /> class with a specific <see cref="P:System.Net.Http.HttpResponseMessage.StatusCode" />.</summary>
		/// <param name="statusCode">The status code of the HTTP response.</param>
		// Token: 0x060003D7 RID: 983 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		public HttpResponseMessage(HttpStatusCode statusCode)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", string.Concat(new object[]
				{
					"StatusCode: ",
					(int)statusCode,
					", ReasonPhrase: '",
					this.reasonPhrase,
					"'"
				}));
			}
			if (statusCode < (HttpStatusCode)0 || statusCode > (HttpStatusCode)999)
			{
				throw new ArgumentOutOfRangeException("statusCode");
			}
			this.statusCode = statusCode;
			this.version = HttpUtilities.DefaultVersion;
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		/// <summary>Throws an exception if the <see cref="P:System.Net.Http.HttpResponseMessage.IsSuccessStatusCode" /> property for the HTTP response is false.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.HttpResponseMessage" />.The HTTP response message if the call is successful.</returns>
		// Token: 0x060003D8 RID: 984 RVA: 0x0000F250 File Offset: 0x0000D450
		public HttpResponseMessage EnsureSuccessStatusCode()
		{
			if (!this.IsSuccessStatusCode)
			{
				if (this.content != null)
				{
					this.content.Dispose();
				}
				throw new HttpRequestException(string.Format(CultureInfo.InvariantCulture, SR.net_http_message_not_success_statuscode, new object[]
				{
					(int)this.statusCode,
					this.ReasonPhrase
				}));
			}
			return this;
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string representation of the current object.</returns>
		// Token: 0x060003D9 RID: 985 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("StatusCode: ");
			stringBuilder.Append((int)this.statusCode);
			stringBuilder.Append(", ReasonPhrase: '");
			stringBuilder.Append(this.ReasonPhrase ?? "<null>");
			stringBuilder.Append("', Version: ");
			stringBuilder.Append(this.version);
			stringBuilder.Append(", Content: ");
			stringBuilder.Append((this.content == null) ? "<null>" : this.content.GetType().FullName);
			stringBuilder.Append(", Headers:\r\n");
			stringBuilder.Append(HeaderUtilities.DumpHeaders(new HttpHeaders[]
			{
				this.headers,
				(this.content == null) ? null : this.content.Headers
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000F394 File Offset: 0x0000D594
		private bool ContainsNewLineCharacter(string value)
		{
			foreach (char c in value)
			{
				if (c == '\r' || c == '\n')
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Http.HttpResponseMessage" /> and optionally disposes of the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to releases only unmanaged resources.</param>
		// Token: 0x060003DB RID: 987 RVA: 0x0000F3CD File Offset: 0x0000D5CD
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.content != null)
				{
					this.content.Dispose();
				}
			}
		}

		/// <summary>Releases the unmanaged resources and disposes of unmanaged resources used by the <see cref="T:System.Net.Http.HttpResponseMessage" />.</summary>
		// Token: 0x060003DC RID: 988 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000F403 File Offset: 0x0000D603
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x04000120 RID: 288
		private const HttpStatusCode defaultStatusCode = HttpStatusCode.OK;

		// Token: 0x04000121 RID: 289
		private HttpStatusCode statusCode;

		// Token: 0x04000122 RID: 290
		private HttpResponseHeaders headers;

		// Token: 0x04000123 RID: 291
		private string reasonPhrase;

		// Token: 0x04000124 RID: 292
		private HttpRequestMessage requestMessage;

		// Token: 0x04000125 RID: 293
		private Version version;

		// Token: 0x04000126 RID: 294
		private HttpContent content;

		// Token: 0x04000127 RID: 295
		private bool disposed;
	}
}
