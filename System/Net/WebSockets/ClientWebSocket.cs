using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.WebSockets
{
	// Token: 0x0200022A RID: 554
	public sealed class ClientWebSocket : WebSocket
	{
		// Token: 0x0600145E RID: 5214 RVA: 0x0006BA56 File Offset: 0x00069C56
		static ClientWebSocket()
		{
			WebSocket.RegisterPrefixes();
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0006BA60 File Offset: 0x00069C60
		public ClientWebSocket()
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.WebSockets, this, ".ctor", null);
			}
			if (!WebSocketProtocolComponent.IsSupported)
			{
				WebSocketHelpers.ThrowPlatformNotSupportedException_WSPC();
			}
			this.state = 0;
			this.options = new ClientWebSocketOptions();
			this.cts = new CancellationTokenSource();
			if (Logging.On)
			{
				Logging.Exit(Logging.WebSockets, this, ".ctor", null);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0006BACC File Offset: 0x00069CCC
		public ClientWebSocketOptions Options
		{
			get
			{
				return this.options;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0006BAD4 File Offset: 0x00069CD4
		public override WebSocketCloseStatus? CloseStatus
		{
			get
			{
				if (this.innerWebSocket != null)
				{
					return this.innerWebSocket.CloseStatus;
				}
				return null;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x0006BAFE File Offset: 0x00069CFE
		public override string CloseStatusDescription
		{
			get
			{
				if (this.innerWebSocket != null)
				{
					return this.innerWebSocket.CloseStatusDescription;
				}
				return null;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x0006BB15 File Offset: 0x00069D15
		public override string SubProtocol
		{
			get
			{
				if (this.innerWebSocket != null)
				{
					return this.innerWebSocket.SubProtocol;
				}
				return null;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0006BB2C File Offset: 0x00069D2C
		public override WebSocketState State
		{
			get
			{
				if (this.innerWebSocket != null)
				{
					return this.innerWebSocket.State;
				}
				switch (this.state)
				{
				case 0:
					return WebSocketState.None;
				case 1:
					return WebSocketState.Connecting;
				case 3:
					return WebSocketState.Closed;
				}
				return WebSocketState.Closed;
			}
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0006BB74 File Offset: 0x00069D74
		public Task ConnectAsync(Uri uri, CancellationToken cancellationToken)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!uri.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.GetString("net_uri_NotAbsolute"), "uri");
			}
			if (uri.Scheme != Uri.UriSchemeWs && uri.Scheme != Uri.UriSchemeWss)
			{
				throw new ArgumentException(SR.GetString("net_WebSockets_Scheme"), "uri");
			}
			int num = Interlocked.CompareExchange(ref this.state, 1, 0);
			if (num == 3)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (num != 0)
			{
				throw new InvalidOperationException(SR.GetString("net_WebSockets_AlreadyStarted"));
			}
			this.options.SetToReadOnly();
			return this.ConnectAsyncCore(uri, cancellationToken);
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0006BC34 File Offset: 0x00069E34
		private Task ConnectAsyncCore(Uri uri, CancellationToken cancellationToken)
		{
			ClientWebSocket.<ConnectAsyncCore>d__21 <ConnectAsyncCore>d__;
			<ConnectAsyncCore>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ConnectAsyncCore>d__.<>4__this = this;
			<ConnectAsyncCore>d__.uri = uri;
			<ConnectAsyncCore>d__.cancellationToken = cancellationToken;
			<ConnectAsyncCore>d__.<>1__state = -1;
			<ConnectAsyncCore>d__.<>t__builder.Start<ClientWebSocket.<ConnectAsyncCore>d__21>(ref <ConnectAsyncCore>d__);
			return <ConnectAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0006BC87 File Offset: 0x00069E87
		private void ConnectExceptionCleanup(HttpWebResponse response)
		{
			this.Dispose();
			if (response != null)
			{
				response.Dispose();
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0006BC98 File Offset: 0x00069E98
		private HttpWebRequest CreateAndConfigureRequest(Uri uri)
		{
			HttpWebRequest httpWebRequest = WebRequest.Create(uri) as HttpWebRequest;
			if (httpWebRequest == null)
			{
				throw new InvalidOperationException(SR.GetString("net_WebSockets_InvalidRegistration"));
			}
			foreach (object obj in this.options.RequestHeaders.Keys)
			{
				string name = (string)obj;
				httpWebRequest.Headers.Add(name, this.options.RequestHeaders[name]);
			}
			if (this.options.RequestedSubProtocols.Count > 0)
			{
				httpWebRequest.Headers.Add("Sec-WebSocket-Protocol", string.Join(", ", this.options.RequestedSubProtocols));
			}
			if (this.options.UseDefaultCredentials)
			{
				httpWebRequest.UseDefaultCredentials = true;
			}
			else if (this.options.Credentials != null)
			{
				httpWebRequest.Credentials = this.options.Credentials;
			}
			if (this.options.InternalClientCertificates != null)
			{
				httpWebRequest.ClientCertificates = this.options.InternalClientCertificates;
			}
			httpWebRequest.Proxy = this.options.Proxy;
			httpWebRequest.CookieContainer = this.options.Cookies;
			this.cts.Token.Register(new Action<object>(this.AbortRequest), httpWebRequest, false);
			return httpWebRequest;
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0006BE00 File Offset: 0x0006A000
		private string ValidateResponse(HttpWebRequest request, HttpWebResponse response)
		{
			if (response.StatusCode != HttpStatusCode.SwitchingProtocols)
			{
				throw new WebSocketException(SR.GetString("net_WebSockets_Connect101Expected", new object[]
				{
					(int)response.StatusCode
				}));
			}
			string text = response.Headers["Upgrade"];
			if (!string.Equals(text, "websocket", StringComparison.OrdinalIgnoreCase))
			{
				throw new WebSocketException(SR.GetString("net_WebSockets_InvalidResponseHeader", new object[]
				{
					"Upgrade",
					text
				}));
			}
			string text2 = response.Headers["Connection"];
			if (!string.Equals(text2, "Upgrade", StringComparison.OrdinalIgnoreCase))
			{
				throw new WebSocketException(SR.GetString("net_WebSockets_InvalidResponseHeader", new object[]
				{
					"Connection",
					text2
				}));
			}
			string text3 = response.Headers["Sec-WebSocket-Accept"];
			string secWebSocketAcceptString = WebSocketHelpers.GetSecWebSocketAcceptString(request.Headers["Sec-WebSocket-Key"]);
			if (!string.Equals(text3, secWebSocketAcceptString, StringComparison.OrdinalIgnoreCase))
			{
				throw new WebSocketException(SR.GetString("net_WebSockets_InvalidResponseHeader", new object[]
				{
					"Sec-WebSocket-Accept",
					text3
				}));
			}
			string text4 = response.Headers["Sec-WebSocket-Protocol"];
			if (!string.IsNullOrWhiteSpace(text4) && this.options.RequestedSubProtocols.Count > 0)
			{
				bool flag = false;
				foreach (string a in this.options.RequestedSubProtocols)
				{
					if (string.Equals(a, text4, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					throw new WebSocketException(SR.GetString("net_WebSockets_AcceptUnsupportedProtocol", new object[]
					{
						string.Join(", ", this.options.RequestedSubProtocols),
						text4
					}));
				}
			}
			if (!string.IsNullOrWhiteSpace(text4))
			{
				return text4;
			}
			return null;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0006BFE0 File Offset: 0x0006A1E0
		public override Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken)
		{
			this.ThrowIfNotConnected();
			return this.innerWebSocket.SendAsync(buffer, messageType, endOfMessage, cancellationToken);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0006BFF8 File Offset: 0x0006A1F8
		public override Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken)
		{
			this.ThrowIfNotConnected();
			return this.innerWebSocket.ReceiveAsync(buffer, cancellationToken);
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0006C00D File Offset: 0x0006A20D
		public override Task CloseAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			this.ThrowIfNotConnected();
			return this.innerWebSocket.CloseAsync(closeStatus, statusDescription, cancellationToken);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0006C023 File Offset: 0x0006A223
		public override Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			this.ThrowIfNotConnected();
			return this.innerWebSocket.CloseOutputAsync(closeStatus, statusDescription, cancellationToken);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0006C039 File Offset: 0x0006A239
		public override void Abort()
		{
			if (this.state == 3)
			{
				return;
			}
			if (this.innerWebSocket != null)
			{
				this.innerWebSocket.Abort();
			}
			this.Dispose();
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0006C060 File Offset: 0x0006A260
		private void AbortRequest(object obj)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)obj;
			httpWebRequest.Abort();
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0006C07C File Offset: 0x0006A27C
		public override void Dispose()
		{
			int num = Interlocked.Exchange(ref this.state, 3);
			if (num == 3)
			{
				return;
			}
			this.cts.Cancel(false);
			this.cts.Dispose();
			if (this.innerWebSocket != null)
			{
				this.innerWebSocket.Dispose();
			}
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0006C0C5 File Offset: 0x0006A2C5
		private void ThrowIfNotConnected()
		{
			if (this.state == 3)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (this.state != 2)
			{
				throw new InvalidOperationException(SR.GetString("net_WebSockets_NotConnected"));
			}
		}

		// Token: 0x04001618 RID: 5656
		private readonly ClientWebSocketOptions options;

		// Token: 0x04001619 RID: 5657
		private WebSocket innerWebSocket;

		// Token: 0x0400161A RID: 5658
		private readonly CancellationTokenSource cts;

		// Token: 0x0400161B RID: 5659
		private int state;

		// Token: 0x0400161C RID: 5660
		private const int created = 0;

		// Token: 0x0400161D RID: 5661
		private const int connecting = 1;

		// Token: 0x0400161E RID: 5662
		private const int connected = 2;

		// Token: 0x0400161F RID: 5663
		private const int disposed = 3;
	}
}
