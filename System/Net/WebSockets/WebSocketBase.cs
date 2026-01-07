using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.WebSockets
{
	// Token: 0x02000230 RID: 560
	internal abstract class WebSocketBase : WebSocket, IDisposable
	{
		// Token: 0x060014B3 RID: 5299 RVA: 0x0006C828 File Offset: 0x0006AA28
		protected WebSocketBase(Stream innerStream, string subProtocol, TimeSpan keepAliveInterval, WebSocketBuffer internalBuffer)
		{
			WebSocketHelpers.ValidateInnerStream(innerStream);
			WebSocketHelpers.ValidateOptions(subProtocol, internalBuffer.ReceiveBufferSize, internalBuffer.SendBufferSize, keepAliveInterval);
			WebSocketBase.s_LoggingEnabled = (Logging.On && Logging.WebSockets.Switch.ShouldTrace(TraceEventType.Critical));
			string text = string.Empty;
			if (WebSocketBase.s_LoggingEnabled)
			{
				text = string.Format(CultureInfo.InvariantCulture, "ReceiveBufferSize: {0}, SendBufferSize: {1},  Protocols: {2}, KeepAliveInterval: {3}, innerStream: {4}, internalBuffer: {5}", new object[]
				{
					internalBuffer.ReceiveBufferSize,
					internalBuffer.SendBufferSize,
					subProtocol,
					keepAliveInterval,
					Logging.GetObjectLogHash(innerStream),
					Logging.GetObjectLogHash(internalBuffer)
				});
				Logging.Enter(Logging.WebSockets, this, "Initialize", text);
			}
			this.m_ThisLock = new object();
			try
			{
				this.m_InnerStream = innerStream;
				this.m_InternalBuffer = internalBuffer;
				if (WebSocketBase.s_LoggingEnabled)
				{
					Logging.Associate(Logging.WebSockets, this, this.m_InnerStream);
					Logging.Associate(Logging.WebSockets, this, this.m_InternalBuffer);
				}
				this.m_CloseOutstandingOperationHelper = new WebSocketBase.OutstandingOperationHelper();
				this.m_CloseOutputOutstandingOperationHelper = new WebSocketBase.OutstandingOperationHelper();
				this.m_ReceiveOutstandingOperationHelper = new WebSocketBase.OutstandingOperationHelper();
				this.m_SendOutstandingOperationHelper = new WebSocketBase.OutstandingOperationHelper();
				this.m_State = WebSocketState.Open;
				this.m_SubProtocol = subProtocol;
				this.m_SendFrameThrottle = new SemaphoreSlim(1, 1);
				this.m_CloseStatus = null;
				this.m_CloseStatusDescription = null;
				this.m_InnerStreamAsWebSocketStream = (innerStream as WebSocketBase.IWebSocketStream);
				if (this.m_InnerStreamAsWebSocketStream != null)
				{
					this.m_InnerStreamAsWebSocketStream.SwitchToOpaqueMode(this);
				}
				this.m_KeepAliveTracker = WebSocketBase.KeepAliveTracker.Create(keepAliveInterval);
			}
			finally
			{
				if (WebSocketBase.s_LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "Initialize", text);
				}
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x0006C9E8 File Offset: 0x0006ABE8
		internal static bool LoggingEnabled
		{
			get
			{
				return WebSocketBase.s_LoggingEnabled;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0006C9F1 File Offset: 0x0006ABF1
		public override WebSocketState State
		{
			get
			{
				return this.m_State;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x0006C9FB File Offset: 0x0006ABFB
		public override string SubProtocol
		{
			get
			{
				return this.m_SubProtocol;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x0006CA03 File Offset: 0x0006AC03
		public override WebSocketCloseStatus? CloseStatus
		{
			get
			{
				return this.m_CloseStatus;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0006CA0B File Offset: 0x0006AC0B
		public override string CloseStatusDescription
		{
			get
			{
				return this.m_CloseStatusDescription;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x0006CA13 File Offset: 0x0006AC13
		internal WebSocketBuffer InternalBuffer
		{
			get
			{
				return this.m_InternalBuffer;
			}
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0006CA1B File Offset: 0x0006AC1B
		protected void StartKeepAliveTimer()
		{
			this.m_KeepAliveTracker.StartTimer(this);
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060014BB RID: 5307
		internal abstract SafeHandle SessionHandle { get; }

		// Token: 0x060014BC RID: 5308 RVA: 0x0006CA29 File Offset: 0x0006AC29
		public override Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken)
		{
			WebSocketHelpers.ValidateArraySegment<byte>(buffer, "buffer");
			return this.ReceiveAsyncCore(buffer, cancellationToken);
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0006CA40 File Offset: 0x0006AC40
		private Task<WebSocketReceiveResult> ReceiveAsyncCore(ArraySegment<byte> buffer, CancellationToken cancellationToken)
		{
			WebSocketBase.<ReceiveAsyncCore>d__45 <ReceiveAsyncCore>d__;
			<ReceiveAsyncCore>d__.<>t__builder = AsyncTaskMethodBuilder<WebSocketReceiveResult>.Create();
			<ReceiveAsyncCore>d__.<>4__this = this;
			<ReceiveAsyncCore>d__.buffer = buffer;
			<ReceiveAsyncCore>d__.cancellationToken = cancellationToken;
			<ReceiveAsyncCore>d__.<>1__state = -1;
			<ReceiveAsyncCore>d__.<>t__builder.Start<WebSocketBase.<ReceiveAsyncCore>d__45>(ref <ReceiveAsyncCore>d__);
			return <ReceiveAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0006CA94 File Offset: 0x0006AC94
		public override Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken)
		{
			if (messageType != WebSocketMessageType.Binary && messageType != WebSocketMessageType.Text)
			{
				throw new ArgumentException(SR.GetString("net_WebSockets_Argument_InvalidMessageType", new object[]
				{
					messageType,
					"SendAsync",
					WebSocketMessageType.Binary,
					WebSocketMessageType.Text,
					"CloseOutputAsync"
				}), "messageType");
			}
			WebSocketHelpers.ValidateArraySegment<byte>(buffer, "buffer");
			return this.SendAsyncCore(buffer, messageType, endOfMessage, cancellationToken);
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x0006CB04 File Offset: 0x0006AD04
		private Task SendAsyncCore(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken)
		{
			WebSocketBase.<SendAsyncCore>d__47 <SendAsyncCore>d__;
			<SendAsyncCore>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SendAsyncCore>d__.<>4__this = this;
			<SendAsyncCore>d__.buffer = buffer;
			<SendAsyncCore>d__.messageType = messageType;
			<SendAsyncCore>d__.endOfMessage = endOfMessage;
			<SendAsyncCore>d__.cancellationToken = cancellationToken;
			<SendAsyncCore>d__.<>1__state = -1;
			<SendAsyncCore>d__.<>t__builder.Start<WebSocketBase.<SendAsyncCore>d__47>(ref <SendAsyncCore>d__);
			return <SendAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0006CB68 File Offset: 0x0006AD68
		private Task SendFrameAsync(IList<ArraySegment<byte>> sendBuffers, CancellationToken cancellationToken)
		{
			WebSocketBase.<SendFrameAsync>d__48 <SendFrameAsync>d__;
			<SendFrameAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SendFrameAsync>d__.<>4__this = this;
			<SendFrameAsync>d__.sendBuffers = sendBuffers;
			<SendFrameAsync>d__.cancellationToken = cancellationToken;
			<SendFrameAsync>d__.<>1__state = -1;
			<SendFrameAsync>d__.<>t__builder.Start<WebSocketBase.<SendFrameAsync>d__48>(ref <SendFrameAsync>d__);
			return <SendFrameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x0006CBBC File Offset: 0x0006ADBC
		public override void Abort()
		{
			if (WebSocketBase.s_LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "Abort", string.Empty);
			}
			bool flag = false;
			bool flag2 = false;
			try
			{
				if (!WebSocket.IsStateTerminal(this.State))
				{
					this.TakeLocks(ref flag, ref flag2);
					if (!WebSocket.IsStateTerminal(this.State))
					{
						this.m_State = WebSocketState.Aborted;
						if (this.SessionHandle != null && !this.SessionHandle.IsClosed && !this.SessionHandle.IsInvalid)
						{
							WebSocketProtocolComponent.WebSocketAbortHandle(this.SessionHandle);
						}
						this.m_ReceiveOutstandingOperationHelper.CancelIO();
						this.m_SendOutstandingOperationHelper.CancelIO();
						this.m_CloseOutputOutstandingOperationHelper.CancelIO();
						this.m_CloseOutstandingOperationHelper.CancelIO();
						if (this.m_InnerStreamAsWebSocketStream != null)
						{
							this.m_InnerStreamAsWebSocketStream.Abort();
						}
						this.CleanUp();
					}
				}
			}
			finally
			{
				this.ReleaseLocks(ref flag, ref flag2);
				if (WebSocketBase.s_LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "Abort", string.Empty);
				}
			}
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x0006CCD0 File Offset: 0x0006AED0
		public override Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			WebSocketHelpers.ValidateCloseStatus(closeStatus, statusDescription);
			return this.CloseOutputAsyncCore(closeStatus, statusDescription, cancellationToken);
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0006CCE4 File Offset: 0x0006AEE4
		private Task CloseOutputAsyncCore(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			WebSocketBase.<CloseOutputAsyncCore>d__51 <CloseOutputAsyncCore>d__;
			<CloseOutputAsyncCore>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CloseOutputAsyncCore>d__.<>4__this = this;
			<CloseOutputAsyncCore>d__.closeStatus = closeStatus;
			<CloseOutputAsyncCore>d__.statusDescription = statusDescription;
			<CloseOutputAsyncCore>d__.cancellationToken = cancellationToken;
			<CloseOutputAsyncCore>d__.<>1__state = -1;
			<CloseOutputAsyncCore>d__.<>t__builder.Start<WebSocketBase.<CloseOutputAsyncCore>d__51>(ref <CloseOutputAsyncCore>d__);
			return <CloseOutputAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0006CD40 File Offset: 0x0006AF40
		private bool OnCloseOutputCompleted()
		{
			if (WebSocket.IsStateTerminal(this.State))
			{
				return false;
			}
			WebSocketState state = this.State;
			if (state != WebSocketState.Open)
			{
				return state == WebSocketState.CloseReceived;
			}
			this.m_State = WebSocketState.CloseSent;
			return false;
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x0006CD7C File Offset: 0x0006AF7C
		private Task<bool> StartOnCloseCompleted(bool thisLockTakenSnapshot, bool sessionHandleLockTakenSnapshot, CancellationToken cancellationToken)
		{
			WebSocketBase.<StartOnCloseCompleted>d__53 <StartOnCloseCompleted>d__;
			<StartOnCloseCompleted>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<StartOnCloseCompleted>d__.<>4__this = this;
			<StartOnCloseCompleted>d__.thisLockTakenSnapshot = thisLockTakenSnapshot;
			<StartOnCloseCompleted>d__.sessionHandleLockTakenSnapshot = sessionHandleLockTakenSnapshot;
			<StartOnCloseCompleted>d__.cancellationToken = cancellationToken;
			<StartOnCloseCompleted>d__.<>1__state = -1;
			<StartOnCloseCompleted>d__.<>t__builder.Start<WebSocketBase.<StartOnCloseCompleted>d__53>(ref <StartOnCloseCompleted>d__);
			return <StartOnCloseCompleted>d__.<>t__builder.Task;
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0006CDD7 File Offset: 0x0006AFD7
		private void FinishOnCloseCompleted()
		{
			this.CleanUp();
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x0006CDDF File Offset: 0x0006AFDF
		public override Task CloseAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			WebSocketHelpers.ValidateCloseStatus(closeStatus, statusDescription);
			return this.CloseAsyncCore(closeStatus, statusDescription, cancellationToken);
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0006CDF4 File Offset: 0x0006AFF4
		private Task CloseAsyncCore(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			WebSocketBase.<CloseAsyncCore>d__56 <CloseAsyncCore>d__;
			<CloseAsyncCore>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CloseAsyncCore>d__.<>4__this = this;
			<CloseAsyncCore>d__.closeStatus = closeStatus;
			<CloseAsyncCore>d__.statusDescription = statusDescription;
			<CloseAsyncCore>d__.cancellationToken = cancellationToken;
			<CloseAsyncCore>d__.<>1__state = -1;
			<CloseAsyncCore>d__.<>t__builder.Start<WebSocketBase.<CloseAsyncCore>d__56>(ref <CloseAsyncCore>d__);
			return <CloseAsyncCore>d__.<>t__builder.Task;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0006CE50 File Offset: 0x0006B050
		public override void Dispose()
		{
			if (this.m_IsDisposed)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			try
			{
				this.TakeLocks(ref flag, ref flag2);
				if (!this.m_IsDisposed)
				{
					if (!WebSocket.IsStateTerminal(this.State))
					{
						this.Abort();
					}
					else
					{
						this.CleanUp();
					}
					this.m_IsDisposed = true;
				}
			}
			finally
			{
				this.ReleaseLocks(ref flag, ref flag2);
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0006CEC4 File Offset: 0x0006B0C4
		private void ResetFlagAndTakeLock(object lockObject, ref bool thisLockTaken)
		{
			thisLockTaken = false;
			Monitor.Enter(lockObject, ref thisLockTaken);
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0006CED0 File Offset: 0x0006B0D0
		private void ResetFlagsAndTakeLocks(ref bool thisLockTaken, ref bool sessionHandleLockTaken)
		{
			thisLockTaken = false;
			sessionHandleLockTaken = false;
			this.TakeLocks(ref thisLockTaken, ref sessionHandleLockTaken);
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0006CEE0 File Offset: 0x0006B0E0
		private void TakeLocks(ref bool thisLockTaken, ref bool sessionHandleLockTaken)
		{
			Monitor.Enter(this.SessionHandle, ref sessionHandleLockTaken);
			Monitor.Enter(this.m_ThisLock, ref thisLockTaken);
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x0006CEFC File Offset: 0x0006B0FC
		private void ReleaseLocks(ref bool thisLockTaken, ref bool sessionHandleLockTaken)
		{
			if (thisLockTaken | sessionHandleLockTaken)
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					if (thisLockTaken)
					{
						Monitor.Exit(this.m_ThisLock);
						thisLockTaken = false;
					}
					if (sessionHandleLockTaken)
					{
						Monitor.Exit(this.SessionHandle);
						sessionHandleLockTaken = false;
					}
				}
			}
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x0006CF4C File Offset: 0x0006B14C
		private void EnsureReceiveOperation()
		{
			if (this.m_ReceiveOperation == null)
			{
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					if (this.m_ReceiveOperation == null)
					{
						this.m_ReceiveOperation = new WebSocketBase.WebSocketOperation.ReceiveOperation(this);
					}
				}
			}
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x0006CFA8 File Offset: 0x0006B1A8
		private void EnsureSendOperation()
		{
			if (this.m_SendOperation == null)
			{
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					if (this.m_SendOperation == null)
					{
						this.m_SendOperation = new WebSocketBase.WebSocketOperation.SendOperation(this);
					}
				}
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x0006D004 File Offset: 0x0006B204
		private void EnsureKeepAliveOperation()
		{
			if (this.m_KeepAliveOperation == null)
			{
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					if (this.m_KeepAliveOperation == null)
					{
						this.m_KeepAliveOperation = new WebSocketBase.WebSocketOperation.SendOperation(this)
						{
							BufferType = (WebSocketProtocolComponent.BufferType)2147483654U
						};
					}
				}
			}
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x0006D070 File Offset: 0x0006B270
		private void EnsureCloseOutputOperation()
		{
			if (this.m_CloseOutputOperation == null)
			{
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					if (this.m_CloseOutputOperation == null)
					{
						this.m_CloseOutputOperation = new WebSocketBase.WebSocketOperation.CloseOutputOperation(this);
					}
				}
			}
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x0006D0CC File Offset: 0x0006B2CC
		private static void ReleaseLock(object lockObject, ref bool lockTaken)
		{
			if (lockTaken)
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					Monitor.Exit(lockObject);
					lockTaken = false;
				}
			}
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x0006D100 File Offset: 0x0006B300
		private static WebSocketProtocolComponent.BufferType GetBufferType(WebSocketMessageType messageType, bool endOfMessage)
		{
			if (messageType == WebSocketMessageType.Text)
			{
				if (endOfMessage)
				{
					return (WebSocketProtocolComponent.BufferType)2147483648U;
				}
				return (WebSocketProtocolComponent.BufferType)2147483649U;
			}
			else
			{
				if (endOfMessage)
				{
					return (WebSocketProtocolComponent.BufferType)2147483650U;
				}
				return (WebSocketProtocolComponent.BufferType)2147483651U;
			}
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0006D124 File Offset: 0x0006B324
		private static WebSocketMessageType GetMessageType(WebSocketProtocolComponent.BufferType bufferType)
		{
			switch (bufferType)
			{
			case (WebSocketProtocolComponent.BufferType)2147483648U:
			case (WebSocketProtocolComponent.BufferType)2147483649U:
				return WebSocketMessageType.Text;
			case (WebSocketProtocolComponent.BufferType)2147483650U:
			case (WebSocketProtocolComponent.BufferType)2147483651U:
				return WebSocketMessageType.Binary;
			case (WebSocketProtocolComponent.BufferType)2147483652U:
				return WebSocketMessageType.Close;
			default:
				throw new WebSocketException(WebSocketError.NativeError, SR.GetString("net_WebSockets_InvalidBufferType", new object[]
				{
					bufferType,
					(WebSocketProtocolComponent.BufferType)2147483652U,
					(WebSocketProtocolComponent.BufferType)2147483651U,
					(WebSocketProtocolComponent.BufferType)2147483650U,
					(WebSocketProtocolComponent.BufferType)2147483649U,
					(WebSocketProtocolComponent.BufferType)2147483648U
				}));
			}
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0006D1B9 File Offset: 0x0006B3B9
		internal void ValidateNativeBuffers(WebSocketProtocolComponent.Action action, WebSocketProtocolComponent.BufferType bufferType, WebSocketProtocolComponent.Buffer[] dataBuffers, uint dataBufferCount)
		{
			this.m_InternalBuffer.ValidateNativeBuffers(action, bufferType, dataBuffers, dataBufferCount);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0006D1CC File Offset: 0x0006B3CC
		internal void ThrowIfClosedOrAborted()
		{
			if (this.State == WebSocketState.Closed || this.State == WebSocketState.Aborted)
			{
				throw new WebSocketException(WebSocketError.InvalidState, SR.GetString("net_WebSockets_InvalidState_ClosedOrAborted", new object[]
				{
					base.GetType().FullName,
					this.State
				}));
			}
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0006D21F File Offset: 0x0006B41F
		private void ThrowIfAborted(bool aborted, Exception innerException)
		{
			if (aborted)
			{
				throw new WebSocketException(WebSocketError.InvalidState, SR.GetString("net_WebSockets_InvalidState_ClosedOrAborted", new object[]
				{
					base.GetType().FullName,
					WebSocketState.Aborted
				}), innerException);
			}
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0006D254 File Offset: 0x0006B454
		private bool CanHandleExceptionDuringClose(Exception error)
		{
			return this.State == WebSocketState.Closed && (error is OperationCanceledException || error is WebSocketException || error is SocketException || error is HttpListenerException || error is IOException);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0006D28C File Offset: 0x0006B48C
		private void ThrowIfConvertibleException(string methodName, Exception exception, CancellationToken cancellationToken, bool aborted)
		{
			if (WebSocketBase.s_LoggingEnabled && !string.IsNullOrEmpty(methodName))
			{
				Logging.Exception(Logging.WebSockets, this, methodName, exception);
			}
			OperationCanceledException ex = exception as OperationCanceledException;
			if (ex != null)
			{
				if (cancellationToken.IsCancellationRequested || !aborted)
				{
					return;
				}
				this.ThrowIfAborted(aborted, exception);
			}
			WebSocketException ex2 = exception as WebSocketException;
			if (ex2 != null)
			{
				cancellationToken.ThrowIfCancellationRequested();
				this.ThrowIfAborted(aborted, ex2);
				return;
			}
			SocketException ex3 = exception as SocketException;
			if (ex3 != null)
			{
				ex2 = new WebSocketException(ex3.NativeErrorCode, ex3);
			}
			HttpListenerException ex4 = exception as HttpListenerException;
			if (ex4 != null)
			{
				ex2 = new WebSocketException(ex4.ErrorCode, ex4);
			}
			IOException ex5 = exception as IOException;
			if (ex5 != null)
			{
				ex3 = (exception.InnerException as SocketException);
				if (ex3 != null)
				{
					ex2 = new WebSocketException(ex3.NativeErrorCode, ex5);
				}
			}
			if (ex2 != null)
			{
				cancellationToken.ThrowIfCancellationRequested();
				this.ThrowIfAborted(aborted, ex2);
				throw ex2;
			}
			AggregateException ex6 = exception as AggregateException;
			if (ex6 != null)
			{
				ReadOnlyCollection<Exception> innerExceptions = ex6.Flatten().InnerExceptions;
				if (innerExceptions.Count == 0)
				{
					return;
				}
				foreach (Exception exception2 in innerExceptions)
				{
					this.ThrowIfConvertibleException(null, exception2, cancellationToken, aborted);
				}
			}
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0006D3CC File Offset: 0x0006B5CC
		private void CleanUp()
		{
			if (this.m_CleanedUp)
			{
				return;
			}
			this.m_CleanedUp = true;
			if (this.SessionHandle != null)
			{
				this.SessionHandle.Dispose();
			}
			if (this.m_InternalBuffer != null)
			{
				this.m_InternalBuffer.Dispose(this.State);
			}
			if (this.m_ReceiveOutstandingOperationHelper != null)
			{
				this.m_ReceiveOutstandingOperationHelper.Dispose();
			}
			if (this.m_SendOutstandingOperationHelper != null)
			{
				this.m_SendOutstandingOperationHelper.Dispose();
			}
			if (this.m_CloseOutputOutstandingOperationHelper != null)
			{
				this.m_CloseOutputOutstandingOperationHelper.Dispose();
			}
			if (this.m_CloseOutstandingOperationHelper != null)
			{
				this.m_CloseOutstandingOperationHelper.Dispose();
			}
			if (this.m_InnerStream != null)
			{
				try
				{
					this.m_InnerStream.Close();
				}
				catch (ObjectDisposedException)
				{
				}
				catch (IOException)
				{
				}
				catch (SocketException)
				{
				}
				catch (HttpListenerException)
				{
				}
			}
			this.m_KeepAliveTracker.Dispose();
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0006D4C8 File Offset: 0x0006B6C8
		private void OnBackgroundTaskException(Exception exception)
		{
			if (Interlocked.CompareExchange<Exception>(ref this.m_PendingException, exception, null) == null)
			{
				if (WebSocketBase.s_LoggingEnabled)
				{
					Logging.Exception(Logging.WebSockets, this, "Fault", exception);
				}
				this.Abort();
			}
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0006D4FC File Offset: 0x0006B6FC
		private void ThrowIfPendingException()
		{
			Exception ex = Interlocked.Exchange<Exception>(ref this.m_PendingException, null);
			if (ex != null)
			{
				throw new WebSocketException(WebSocketError.Faulted, ex);
			}
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0006D521 File Offset: 0x0006B721
		private void ThrowIfDisposed()
		{
			if (this.m_IsDisposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x0006D540 File Offset: 0x0006B740
		private void UpdateReceiveState(int newReceiveState, int expectedReceiveState)
		{
			int num = Interlocked.Exchange(ref this.m_ReceiveState, newReceiveState);
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x0006D560 File Offset: 0x0006B760
		private bool StartOnCloseReceived(ref bool thisLockTaken)
		{
			this.ThrowIfDisposed();
			if (WebSocket.IsStateTerminal(this.State) || this.State == WebSocketState.CloseReceived)
			{
				return false;
			}
			Monitor.Enter(this.m_ThisLock, ref thisLockTaken);
			if (WebSocket.IsStateTerminal(this.State) || this.State == WebSocketState.CloseReceived)
			{
				return false;
			}
			if (this.State == WebSocketState.Open)
			{
				this.m_State = WebSocketState.CloseReceived;
				if (this.m_CloseReceivedTaskCompletionSource == null)
				{
					this.m_CloseReceivedTaskCompletionSource = new TaskCompletionSource<object>();
				}
				return false;
			}
			return true;
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0006D5DC File Offset: 0x0006B7DC
		private void FinishOnCloseReceived(WebSocketCloseStatus closeStatus, string closeStatusDescription)
		{
			if (this.m_CloseReceivedTaskCompletionSource != null)
			{
				this.m_CloseReceivedTaskCompletionSource.TrySetResult(null);
			}
			this.m_CloseStatus = new WebSocketCloseStatus?(closeStatus);
			this.m_CloseStatusDescription = closeStatusDescription;
			if (WebSocketBase.s_LoggingEnabled)
			{
				string param = string.Format(CultureInfo.InvariantCulture, "closeStatus: {0}, closeStatusDescription: {1}, m_State: {2}", new object[]
				{
					closeStatus,
					closeStatusDescription,
					this.m_State
				});
				Logging.PrintInfo(Logging.WebSockets, this, "FinishOnCloseReceived", param);
			}
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0006D664 File Offset: 0x0006B864
		private static void OnKeepAlive(object sender)
		{
			WebSocketBase.<OnKeepAlive>d__81 <OnKeepAlive>d__;
			<OnKeepAlive>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnKeepAlive>d__.sender = sender;
			<OnKeepAlive>d__.<>1__state = -1;
			<OnKeepAlive>d__.<>t__builder.Start<WebSocketBase.<OnKeepAlive>d__81>(ref <OnKeepAlive>d__);
		}

		// Token: 0x0400163D RID: 5693
		private static volatile bool s_LoggingEnabled;

		// Token: 0x0400163E RID: 5694
		private readonly WebSocketBase.OutstandingOperationHelper m_CloseOutstandingOperationHelper;

		// Token: 0x0400163F RID: 5695
		private readonly WebSocketBase.OutstandingOperationHelper m_CloseOutputOutstandingOperationHelper;

		// Token: 0x04001640 RID: 5696
		private readonly WebSocketBase.OutstandingOperationHelper m_ReceiveOutstandingOperationHelper;

		// Token: 0x04001641 RID: 5697
		private readonly WebSocketBase.OutstandingOperationHelper m_SendOutstandingOperationHelper;

		// Token: 0x04001642 RID: 5698
		private readonly Stream m_InnerStream;

		// Token: 0x04001643 RID: 5699
		private readonly WebSocketBase.IWebSocketStream m_InnerStreamAsWebSocketStream;

		// Token: 0x04001644 RID: 5700
		private readonly string m_SubProtocol;

		// Token: 0x04001645 RID: 5701
		private readonly SemaphoreSlim m_SendFrameThrottle;

		// Token: 0x04001646 RID: 5702
		private readonly object m_ThisLock;

		// Token: 0x04001647 RID: 5703
		private readonly WebSocketBuffer m_InternalBuffer;

		// Token: 0x04001648 RID: 5704
		private readonly WebSocketBase.KeepAliveTracker m_KeepAliveTracker;

		// Token: 0x04001649 RID: 5705
		private volatile bool m_CleanedUp;

		// Token: 0x0400164A RID: 5706
		private volatile TaskCompletionSource<object> m_CloseReceivedTaskCompletionSource;

		// Token: 0x0400164B RID: 5707
		private volatile Task m_CloseOutputTask;

		// Token: 0x0400164C RID: 5708
		private volatile bool m_IsDisposed;

		// Token: 0x0400164D RID: 5709
		private volatile Task m_CloseNetworkConnectionTask;

		// Token: 0x0400164E RID: 5710
		private volatile bool m_CloseAsyncStartedReceive;

		// Token: 0x0400164F RID: 5711
		private volatile WebSocketState m_State;

		// Token: 0x04001650 RID: 5712
		private volatile Task m_KeepAliveTask;

		// Token: 0x04001651 RID: 5713
		private volatile WebSocketBase.WebSocketOperation.ReceiveOperation m_ReceiveOperation;

		// Token: 0x04001652 RID: 5714
		private volatile WebSocketBase.WebSocketOperation.SendOperation m_SendOperation;

		// Token: 0x04001653 RID: 5715
		private volatile WebSocketBase.WebSocketOperation.SendOperation m_KeepAliveOperation;

		// Token: 0x04001654 RID: 5716
		private volatile WebSocketBase.WebSocketOperation.CloseOutputOperation m_CloseOutputOperation;

		// Token: 0x04001655 RID: 5717
		private WebSocketCloseStatus? m_CloseStatus;

		// Token: 0x04001656 RID: 5718
		private string m_CloseStatusDescription;

		// Token: 0x04001657 RID: 5719
		private int m_ReceiveState;

		// Token: 0x04001658 RID: 5720
		private Exception m_PendingException;

		// Token: 0x0200076A RID: 1898
		private abstract class WebSocketOperation
		{
			// Token: 0x17000F21 RID: 3873
			// (get) Token: 0x06004230 RID: 16944 RVA: 0x00112882 File Offset: 0x00110A82
			// (set) Token: 0x06004231 RID: 16945 RVA: 0x0011288A File Offset: 0x00110A8A
			protected bool AsyncOperationCompleted { get; set; }

			// Token: 0x06004232 RID: 16946 RVA: 0x00112893 File Offset: 0x00110A93
			internal WebSocketOperation(WebSocketBase webSocket)
			{
				this.m_WebSocket = webSocket;
				this.AsyncOperationCompleted = false;
			}

			// Token: 0x17000F22 RID: 3874
			// (get) Token: 0x06004233 RID: 16947 RVA: 0x001128A9 File Offset: 0x00110AA9
			// (set) Token: 0x06004234 RID: 16948 RVA: 0x001128B1 File Offset: 0x00110AB1
			public WebSocketReceiveResult ReceiveResult { get; protected set; }

			// Token: 0x17000F23 RID: 3875
			// (get) Token: 0x06004235 RID: 16949
			protected abstract int BufferCount { get; }

			// Token: 0x17000F24 RID: 3876
			// (get) Token: 0x06004236 RID: 16950
			protected abstract WebSocketProtocolComponent.ActionQueue ActionQueue { get; }

			// Token: 0x06004237 RID: 16951
			protected abstract void Initialize(ArraySegment<byte>? buffer, CancellationToken cancellationToken);

			// Token: 0x06004238 RID: 16952
			protected abstract bool ShouldContinue(CancellationToken cancellationToken);

			// Token: 0x06004239 RID: 16953
			protected abstract bool ProcessAction_NoAction();

			// Token: 0x0600423A RID: 16954 RVA: 0x001128BA File Offset: 0x00110ABA
			protected virtual void ProcessAction_IndicateReceiveComplete(ArraySegment<byte>? buffer, WebSocketProtocolComponent.BufferType bufferType, WebSocketProtocolComponent.Action action, WebSocketProtocolComponent.Buffer[] dataBuffers, uint dataBufferCount, IntPtr actionContext)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600423B RID: 16955
			protected abstract void Cleanup();

			// Token: 0x0600423C RID: 16956 RVA: 0x001128C4 File Offset: 0x00110AC4
			internal Task<WebSocketReceiveResult> Process(ArraySegment<byte>? buffer, CancellationToken cancellationToken)
			{
				WebSocketBase.WebSocketOperation.<Process>d__19 <Process>d__;
				<Process>d__.<>t__builder = AsyncTaskMethodBuilder<WebSocketReceiveResult>.Create();
				<Process>d__.<>4__this = this;
				<Process>d__.buffer = buffer;
				<Process>d__.cancellationToken = cancellationToken;
				<Process>d__.<>1__state = -1;
				<Process>d__.<>t__builder.Start<WebSocketBase.WebSocketOperation.<Process>d__19>(ref <Process>d__);
				return <Process>d__.<>t__builder.Task;
			}

			// Token: 0x04003244 RID: 12868
			private readonly WebSocketBase m_WebSocket;

			// Token: 0x02000914 RID: 2324
			public class ReceiveOperation : WebSocketBase.WebSocketOperation
			{
				// Token: 0x06004616 RID: 17942 RVA: 0x00124864 File Offset: 0x00122A64
				public ReceiveOperation(WebSocketBase webSocket) : base(webSocket)
				{
				}

				// Token: 0x17000FD5 RID: 4053
				// (get) Token: 0x06004617 RID: 17943 RVA: 0x0012486D File Offset: 0x00122A6D
				protected override WebSocketProtocolComponent.ActionQueue ActionQueue
				{
					get
					{
						return WebSocketProtocolComponent.ActionQueue.Receive;
					}
				}

				// Token: 0x17000FD6 RID: 4054
				// (get) Token: 0x06004618 RID: 17944 RVA: 0x00124870 File Offset: 0x00122A70
				protected override int BufferCount
				{
					get
					{
						return 1;
					}
				}

				// Token: 0x06004619 RID: 17945 RVA: 0x00124874 File Offset: 0x00122A74
				protected override void Initialize(ArraySegment<byte>? buffer, CancellationToken cancellationToken)
				{
					this.m_PongReceived = false;
					this.m_ReceiveCompleted = false;
					this.m_WebSocket.ThrowIfDisposed();
					switch (Interlocked.CompareExchange(ref this.m_WebSocket.m_ReceiveState, 1, 0))
					{
					case 0:
						this.m_ReceiveState = 1;
						return;
					case 1:
						break;
					case 2:
					{
						WebSocketReceiveResult receiveResult;
						if (!this.m_WebSocket.m_InternalBuffer.ReceiveFromBufferedPayload(buffer.Value, out receiveResult))
						{
							this.m_WebSocket.UpdateReceiveState(0, 2);
						}
						base.ReceiveResult = receiveResult;
						this.m_ReceiveCompleted = true;
						break;
					}
					default:
						return;
					}
				}

				// Token: 0x0600461A RID: 17946 RVA: 0x001248FE File Offset: 0x00122AFE
				protected override void Cleanup()
				{
				}

				// Token: 0x0600461B RID: 17947 RVA: 0x00124900 File Offset: 0x00122B00
				protected override bool ShouldContinue(CancellationToken cancellationToken)
				{
					cancellationToken.ThrowIfCancellationRequested();
					if (this.m_ReceiveCompleted)
					{
						return false;
					}
					this.m_WebSocket.ThrowIfDisposed();
					this.m_WebSocket.ThrowIfPendingException();
					WebSocketProtocolComponent.WebSocketReceive(this.m_WebSocket);
					return true;
				}

				// Token: 0x0600461C RID: 17948 RVA: 0x00124935 File Offset: 0x00122B35
				protected override bool ProcessAction_NoAction()
				{
					if (this.m_PongReceived)
					{
						this.m_ReceiveCompleted = false;
						this.m_PongReceived = false;
						return false;
					}
					this.m_ReceiveCompleted = true;
					return base.ReceiveResult.MessageType == WebSocketMessageType.Close;
				}

				// Token: 0x0600461D RID: 17949 RVA: 0x00124968 File Offset: 0x00122B68
				protected override void ProcessAction_IndicateReceiveComplete(ArraySegment<byte>? buffer, WebSocketProtocolComponent.BufferType bufferType, WebSocketProtocolComponent.Action action, WebSocketProtocolComponent.Buffer[] dataBuffers, uint dataBufferCount, IntPtr actionContext)
				{
					int num = 0;
					this.m_PongReceived = false;
					if (bufferType == (WebSocketProtocolComponent.BufferType)2147483653U)
					{
						this.m_PongReceived = true;
						WebSocketProtocolComponent.WebSocketCompleteAction(this.m_WebSocket, actionContext, num);
						return;
					}
					WebSocketReceiveResult receiveResult;
					try
					{
						WebSocketMessageType messageType = WebSocketBase.GetMessageType(bufferType);
						int newReceiveState = 0;
						if (bufferType == (WebSocketProtocolComponent.BufferType)2147483652U)
						{
							ArraySegment<byte> payload = WebSocketHelpers.EmptyPayload;
							WebSocketCloseStatus value;
							string closeStatusDescription;
							this.m_WebSocket.m_InternalBuffer.ConvertCloseBuffer(action, dataBuffers[0], out value, out closeStatusDescription);
							receiveResult = new WebSocketReceiveResult(num, messageType, true, new WebSocketCloseStatus?(value), closeStatusDescription);
						}
						else
						{
							ArraySegment<byte> payload = this.m_WebSocket.m_InternalBuffer.ConvertNativeBuffer(action, dataBuffers[0], bufferType);
							bool endOfMessage = bufferType == (WebSocketProtocolComponent.BufferType)2147483650U || bufferType == (WebSocketProtocolComponent.BufferType)2147483648U || bufferType == (WebSocketProtocolComponent.BufferType)2147483652U;
							if (payload.Count > buffer.Value.Count)
							{
								this.m_WebSocket.m_InternalBuffer.BufferPayload(payload, buffer.Value.Count, messageType, endOfMessage);
								newReceiveState = 2;
								endOfMessage = false;
							}
							num = Math.Min(payload.Count, buffer.Value.Count);
							if (num > 0)
							{
								Buffer.BlockCopy(payload.Array, payload.Offset, buffer.Value.Array, buffer.Value.Offset, num);
							}
							receiveResult = new WebSocketReceiveResult(num, messageType, endOfMessage);
						}
						this.m_WebSocket.UpdateReceiveState(newReceiveState, this.m_ReceiveState);
					}
					finally
					{
						WebSocketProtocolComponent.WebSocketCompleteAction(this.m_WebSocket, actionContext, num);
					}
					base.ReceiveResult = receiveResult;
				}

				// Token: 0x04003D5B RID: 15707
				private int m_ReceiveState;

				// Token: 0x04003D5C RID: 15708
				private bool m_PongReceived;

				// Token: 0x04003D5D RID: 15709
				private bool m_ReceiveCompleted;
			}

			// Token: 0x02000915 RID: 2325
			public class SendOperation : WebSocketBase.WebSocketOperation
			{
				// Token: 0x0600461E RID: 17950 RVA: 0x00124B0C File Offset: 0x00122D0C
				public SendOperation(WebSocketBase webSocket) : base(webSocket)
				{
				}

				// Token: 0x17000FD7 RID: 4055
				// (get) Token: 0x0600461F RID: 17951 RVA: 0x00124B15 File Offset: 0x00122D15
				protected override WebSocketProtocolComponent.ActionQueue ActionQueue
				{
					get
					{
						return WebSocketProtocolComponent.ActionQueue.Send;
					}
				}

				// Token: 0x17000FD8 RID: 4056
				// (get) Token: 0x06004620 RID: 17952 RVA: 0x00124B18 File Offset: 0x00122D18
				protected override int BufferCount
				{
					get
					{
						return 2;
					}
				}

				// Token: 0x06004621 RID: 17953 RVA: 0x00124B1C File Offset: 0x00122D1C
				protected virtual WebSocketProtocolComponent.Buffer? CreateBuffer(ArraySegment<byte>? buffer)
				{
					if (buffer == null)
					{
						return null;
					}
					WebSocketProtocolComponent.Buffer value = default(WebSocketProtocolComponent.Buffer);
					this.m_WebSocket.m_InternalBuffer.PinSendBuffer(buffer.Value, out this.m_BufferHasBeenPinned);
					value.Data.BufferData = this.m_WebSocket.m_InternalBuffer.ConvertPinnedSendPayloadToNative(buffer.Value);
					value.Data.BufferLength = (uint)buffer.Value.Count;
					return new WebSocketProtocolComponent.Buffer?(value);
				}

				// Token: 0x06004622 RID: 17954 RVA: 0x00124BA5 File Offset: 0x00122DA5
				protected override bool ProcessAction_NoAction()
				{
					return false;
				}

				// Token: 0x06004623 RID: 17955 RVA: 0x00124BA8 File Offset: 0x00122DA8
				protected override void Cleanup()
				{
					if (this.m_BufferHasBeenPinned)
					{
						this.m_BufferHasBeenPinned = false;
						this.m_WebSocket.m_InternalBuffer.ReleasePinnedSendBuffer();
					}
				}

				// Token: 0x17000FD9 RID: 4057
				// (get) Token: 0x06004624 RID: 17956 RVA: 0x00124BC9 File Offset: 0x00122DC9
				// (set) Token: 0x06004625 RID: 17957 RVA: 0x00124BD1 File Offset: 0x00122DD1
				internal WebSocketProtocolComponent.BufferType BufferType { get; set; }

				// Token: 0x06004626 RID: 17958 RVA: 0x00124BDC File Offset: 0x00122DDC
				protected override void Initialize(ArraySegment<byte>? buffer, CancellationToken cancellationToken)
				{
					this.m_WebSocket.ThrowIfDisposed();
					this.m_WebSocket.ThrowIfPendingException();
					WebSocketProtocolComponent.Buffer? buffer2 = this.CreateBuffer(buffer);
					if (buffer2 != null)
					{
						WebSocketProtocolComponent.WebSocketSend(this.m_WebSocket, this.BufferType, buffer2.Value);
						return;
					}
					WebSocketProtocolComponent.WebSocketSendWithoutBody(this.m_WebSocket, this.BufferType);
				}

				// Token: 0x06004627 RID: 17959 RVA: 0x00124C3A File Offset: 0x00122E3A
				protected override bool ShouldContinue(CancellationToken cancellationToken)
				{
					if (base.AsyncOperationCompleted)
					{
						return false;
					}
					cancellationToken.ThrowIfCancellationRequested();
					return true;
				}

				// Token: 0x04003D5E RID: 15710
				protected bool m_BufferHasBeenPinned;
			}

			// Token: 0x02000916 RID: 2326
			public class CloseOutputOperation : WebSocketBase.WebSocketOperation.SendOperation
			{
				// Token: 0x06004628 RID: 17960 RVA: 0x00124C4E File Offset: 0x00122E4E
				public CloseOutputOperation(WebSocketBase webSocket) : base(webSocket)
				{
					base.BufferType = (WebSocketProtocolComponent.BufferType)2147483652U;
				}

				// Token: 0x17000FDA RID: 4058
				// (get) Token: 0x06004629 RID: 17961 RVA: 0x00124C62 File Offset: 0x00122E62
				// (set) Token: 0x0600462A RID: 17962 RVA: 0x00124C6A File Offset: 0x00122E6A
				internal WebSocketCloseStatus CloseStatus { get; set; }

				// Token: 0x17000FDB RID: 4059
				// (get) Token: 0x0600462B RID: 17963 RVA: 0x00124C73 File Offset: 0x00122E73
				// (set) Token: 0x0600462C RID: 17964 RVA: 0x00124C7B File Offset: 0x00122E7B
				internal string CloseReason { get; set; }

				// Token: 0x0600462D RID: 17965 RVA: 0x00124C84 File Offset: 0x00122E84
				protected override WebSocketProtocolComponent.Buffer? CreateBuffer(ArraySegment<byte>? buffer)
				{
					this.m_WebSocket.ThrowIfDisposed();
					this.m_WebSocket.ThrowIfPendingException();
					if (this.CloseStatus == WebSocketCloseStatus.Empty)
					{
						return null;
					}
					WebSocketProtocolComponent.Buffer value = default(WebSocketProtocolComponent.Buffer);
					if (this.CloseReason != null)
					{
						byte[] bytes = Encoding.UTF8.GetBytes(this.CloseReason);
						ArraySegment<byte> payload = new ArraySegment<byte>(bytes, 0, Math.Min(123, bytes.Length));
						this.m_WebSocket.m_InternalBuffer.PinSendBuffer(payload, out this.m_BufferHasBeenPinned);
						value.CloseStatus.ReasonData = this.m_WebSocket.m_InternalBuffer.ConvertPinnedSendPayloadToNative(payload);
						value.CloseStatus.ReasonLength = (uint)payload.Count;
					}
					value.CloseStatus.CloseStatus = (ushort)this.CloseStatus;
					return new WebSocketProtocolComponent.Buffer?(value);
				}
			}
		}

		// Token: 0x0200076B RID: 1899
		private abstract class KeepAliveTracker : IDisposable
		{
			// Token: 0x0600423D RID: 16957
			public abstract void OnDataReceived();

			// Token: 0x0600423E RID: 16958
			public abstract void OnDataSent();

			// Token: 0x0600423F RID: 16959
			public abstract void Dispose();

			// Token: 0x06004240 RID: 16960
			public abstract void StartTimer(WebSocketBase webSocket);

			// Token: 0x06004241 RID: 16961
			public abstract void ResetTimer();

			// Token: 0x06004242 RID: 16962
			public abstract bool ShouldSendKeepAlive();

			// Token: 0x06004243 RID: 16963 RVA: 0x00112917 File Offset: 0x00110B17
			public static WebSocketBase.KeepAliveTracker Create(TimeSpan keepAliveInterval)
			{
				if ((int)keepAliveInterval.TotalMilliseconds > 0)
				{
					return new WebSocketBase.KeepAliveTracker.DefaultKeepAliveTracker(keepAliveInterval);
				}
				return new WebSocketBase.KeepAliveTracker.DisabledKeepAliveTracker();
			}

			// Token: 0x02000918 RID: 2328
			private class DisabledKeepAliveTracker : WebSocketBase.KeepAliveTracker
			{
				// Token: 0x06004630 RID: 17968 RVA: 0x0012558E File Offset: 0x0012378E
				public override void OnDataReceived()
				{
				}

				// Token: 0x06004631 RID: 17969 RVA: 0x00125590 File Offset: 0x00123790
				public override void OnDataSent()
				{
				}

				// Token: 0x06004632 RID: 17970 RVA: 0x00125592 File Offset: 0x00123792
				public override void ResetTimer()
				{
				}

				// Token: 0x06004633 RID: 17971 RVA: 0x00125594 File Offset: 0x00123794
				public override void StartTimer(WebSocketBase webSocket)
				{
				}

				// Token: 0x06004634 RID: 17972 RVA: 0x00125596 File Offset: 0x00123796
				public override bool ShouldSendKeepAlive()
				{
					return false;
				}

				// Token: 0x06004635 RID: 17973 RVA: 0x00125599 File Offset: 0x00123799
				public override void Dispose()
				{
				}
			}

			// Token: 0x02000919 RID: 2329
			private class DefaultKeepAliveTracker : WebSocketBase.KeepAliveTracker
			{
				// Token: 0x06004637 RID: 17975 RVA: 0x001255A3 File Offset: 0x001237A3
				public DefaultKeepAliveTracker(TimeSpan keepAliveInterval)
				{
					this.m_KeepAliveInterval = keepAliveInterval;
					this.m_LastSendActivity = new Stopwatch();
					this.m_LastReceiveActivity = new Stopwatch();
				}

				// Token: 0x06004638 RID: 17976 RVA: 0x001255C8 File Offset: 0x001237C8
				public override void OnDataReceived()
				{
					this.m_LastReceiveActivity.Restart();
				}

				// Token: 0x06004639 RID: 17977 RVA: 0x001255D5 File Offset: 0x001237D5
				public override void OnDataSent()
				{
					this.m_LastSendActivity.Restart();
				}

				// Token: 0x0600463A RID: 17978 RVA: 0x001255E4 File Offset: 0x001237E4
				public override void ResetTimer()
				{
					this.ResetTimer((int)this.m_KeepAliveInterval.TotalMilliseconds);
				}

				// Token: 0x0600463B RID: 17979 RVA: 0x00125608 File Offset: 0x00123808
				public override void StartTimer(WebSocketBase webSocket)
				{
					int dueTime = (int)this.m_KeepAliveInterval.TotalMilliseconds;
					if (ExecutionContext.IsFlowSuppressed())
					{
						this.m_KeepAliveTimer = new Timer(WebSocketBase.KeepAliveTracker.DefaultKeepAliveTracker.s_KeepAliveTimerElapsedCallback, webSocket, -1, -1);
						this.m_KeepAliveTimer.Change(dueTime, -1);
						return;
					}
					using (ExecutionContext.SuppressFlow())
					{
						this.m_KeepAliveTimer = new Timer(WebSocketBase.KeepAliveTracker.DefaultKeepAliveTracker.s_KeepAliveTimerElapsedCallback, webSocket, -1, -1);
						this.m_KeepAliveTimer.Change(dueTime, -1);
					}
				}

				// Token: 0x0600463C RID: 17980 RVA: 0x00125698 File Offset: 0x00123898
				public override bool ShouldSendKeepAlive()
				{
					TimeSpan idleTime = this.GetIdleTime();
					if (idleTime >= this.m_KeepAliveInterval)
					{
						return true;
					}
					this.ResetTimer((int)(this.m_KeepAliveInterval - idleTime).TotalMilliseconds);
					return false;
				}

				// Token: 0x0600463D RID: 17981 RVA: 0x001256D8 File Offset: 0x001238D8
				public override void Dispose()
				{
					this.m_KeepAliveTimer.Dispose();
				}

				// Token: 0x0600463E RID: 17982 RVA: 0x001256E5 File Offset: 0x001238E5
				private void ResetTimer(int dueInMilliseconds)
				{
					this.m_KeepAliveTimer.Change(dueInMilliseconds, -1);
				}

				// Token: 0x0600463F RID: 17983 RVA: 0x001256F8 File Offset: 0x001238F8
				private TimeSpan GetIdleTime()
				{
					TimeSpan timeElapsed = this.GetTimeElapsed(this.m_LastSendActivity);
					TimeSpan timeElapsed2 = this.GetTimeElapsed(this.m_LastReceiveActivity);
					if (timeElapsed2 < timeElapsed)
					{
						return timeElapsed2;
					}
					return timeElapsed;
				}

				// Token: 0x06004640 RID: 17984 RVA: 0x0012572B File Offset: 0x0012392B
				private TimeSpan GetTimeElapsed(Stopwatch watch)
				{
					if (watch.IsRunning)
					{
						return watch.Elapsed;
					}
					return this.m_KeepAliveInterval;
				}

				// Token: 0x04003D71 RID: 15729
				private static readonly TimerCallback s_KeepAliveTimerElapsedCallback = new TimerCallback(WebSocketBase.OnKeepAlive);

				// Token: 0x04003D72 RID: 15730
				private readonly TimeSpan m_KeepAliveInterval;

				// Token: 0x04003D73 RID: 15731
				private readonly Stopwatch m_LastSendActivity;

				// Token: 0x04003D74 RID: 15732
				private readonly Stopwatch m_LastReceiveActivity;

				// Token: 0x04003D75 RID: 15733
				private Timer m_KeepAliveTimer;
			}
		}

		// Token: 0x0200076C RID: 1900
		private class OutstandingOperationHelper : IDisposable
		{
			// Token: 0x06004245 RID: 16965 RVA: 0x00112938 File Offset: 0x00110B38
			public bool TryStartOperation(CancellationToken userCancellationToken, out CancellationToken linkedCancellationToken)
			{
				linkedCancellationToken = CancellationToken.None;
				this.ThrowIfDisposed();
				object thisLock = this.m_ThisLock;
				bool result;
				lock (thisLock)
				{
					int num = this.m_OperationsOutstanding + 1;
					this.m_OperationsOutstanding = num;
					int num2 = num;
					if (num2 == 1)
					{
						linkedCancellationToken = this.CreateLinkedCancellationToken(userCancellationToken);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}

			// Token: 0x06004246 RID: 16966 RVA: 0x001129B4 File Offset: 0x00110BB4
			public void CompleteOperation(bool ownsCancellationTokenSource)
			{
				if (this.m_IsDisposed)
				{
					return;
				}
				CancellationTokenSource cancellationTokenSource = null;
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					this.m_OperationsOutstanding--;
					if (ownsCancellationTokenSource)
					{
						cancellationTokenSource = this.m_CancellationTokenSource;
						this.m_CancellationTokenSource = null;
					}
				}
				if (cancellationTokenSource != null)
				{
					cancellationTokenSource.Dispose();
				}
			}

			// Token: 0x06004247 RID: 16967 RVA: 0x00112A2C File Offset: 0x00110C2C
			private CancellationToken CreateLinkedCancellationToken(CancellationToken cancellationToken)
			{
				CancellationTokenSource cancellationTokenSource;
				if (cancellationToken == CancellationToken.None)
				{
					cancellationTokenSource = new CancellationTokenSource();
				}
				else
				{
					cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, new CancellationTokenSource().Token);
				}
				this.m_CancellationTokenSource = cancellationTokenSource;
				return cancellationTokenSource.Token;
			}

			// Token: 0x06004248 RID: 16968 RVA: 0x00112A70 File Offset: 0x00110C70
			public void CancelIO()
			{
				CancellationTokenSource cancellationTokenSource = null;
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					if (this.m_OperationsOutstanding == 0)
					{
						return;
					}
					cancellationTokenSource = this.m_CancellationTokenSource;
				}
				if (cancellationTokenSource != null)
				{
					try
					{
						cancellationTokenSource.Cancel();
					}
					catch (ObjectDisposedException)
					{
					}
				}
			}

			// Token: 0x06004249 RID: 16969 RVA: 0x00112ADC File Offset: 0x00110CDC
			public void Dispose()
			{
				if (this.m_IsDisposed)
				{
					return;
				}
				CancellationTokenSource cancellationTokenSource = null;
				object thisLock = this.m_ThisLock;
				lock (thisLock)
				{
					if (this.m_IsDisposed)
					{
						return;
					}
					this.m_IsDisposed = true;
					cancellationTokenSource = this.m_CancellationTokenSource;
					this.m_CancellationTokenSource = null;
				}
				if (cancellationTokenSource != null)
				{
					cancellationTokenSource.Dispose();
				}
			}

			// Token: 0x0600424A RID: 16970 RVA: 0x00112B54 File Offset: 0x00110D54
			private void ThrowIfDisposed()
			{
				if (this.m_IsDisposed)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
			}

			// Token: 0x04003246 RID: 12870
			private volatile int m_OperationsOutstanding;

			// Token: 0x04003247 RID: 12871
			private volatile CancellationTokenSource m_CancellationTokenSource;

			// Token: 0x04003248 RID: 12872
			private volatile bool m_IsDisposed;

			// Token: 0x04003249 RID: 12873
			private readonly object m_ThisLock = new object();
		}

		// Token: 0x0200076D RID: 1901
		internal interface IWebSocketStream
		{
			// Token: 0x0600424C RID: 16972
			void SwitchToOpaqueMode(WebSocketBase webSocket);

			// Token: 0x0600424D RID: 16973
			void Abort();

			// Token: 0x17000F25 RID: 3877
			// (get) Token: 0x0600424E RID: 16974
			bool SupportsMultipleWrite { get; }

			// Token: 0x0600424F RID: 16975
			Task MultipleWriteAsync(IList<ArraySegment<byte>> buffers, CancellationToken cancellationToken);

			// Token: 0x06004250 RID: 16976
			Task CloseNetworkConnectionAsync(CancellationToken cancellationToken);
		}

		// Token: 0x0200076E RID: 1902
		private static class ReceiveState
		{
			// Token: 0x0400324A RID: 12874
			internal const int SendOperation = -1;

			// Token: 0x0400324B RID: 12875
			internal const int Idle = 0;

			// Token: 0x0400324C RID: 12876
			internal const int Application = 1;

			// Token: 0x0400324D RID: 12877
			internal const int PayloadAvailable = 2;
		}

		// Token: 0x0200076F RID: 1903
		internal static class Methods
		{
			// Token: 0x0400324E RID: 12878
			internal const string ReceiveAsync = "ReceiveAsync";

			// Token: 0x0400324F RID: 12879
			internal const string SendAsync = "SendAsync";

			// Token: 0x04003250 RID: 12880
			internal const string CloseAsync = "CloseAsync";

			// Token: 0x04003251 RID: 12881
			internal const string CloseOutputAsync = "CloseOutputAsync";

			// Token: 0x04003252 RID: 12882
			internal const string Abort = "Abort";

			// Token: 0x04003253 RID: 12883
			internal const string Initialize = "Initialize";

			// Token: 0x04003254 RID: 12884
			internal const string Fault = "Fault";

			// Token: 0x04003255 RID: 12885
			internal const string StartOnCloseCompleted = "StartOnCloseCompleted";

			// Token: 0x04003256 RID: 12886
			internal const string FinishOnCloseReceived = "FinishOnCloseReceived";

			// Token: 0x04003257 RID: 12887
			internal const string OnKeepAlive = "OnKeepAlive";
		}
	}
}
