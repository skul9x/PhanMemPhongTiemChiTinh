using System;
using System.Collections.Concurrent;
using System.IdentityModel.Claims;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http.SelfHost.Channels;
using System.Web.Http.SelfHost.Properties;
using System.Web.Http.SelfHost.ServiceModel.Channels;

namespace System.Web.Http.SelfHost
{
	/// <summary> Implementation of an <see cref="T:System.Web.Http.HttpServer" /> which listens directly to HTTP. </summary>
	// Token: 0x02000024 RID: 36
	public sealed class HttpSelfHostServer : HttpServer
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.SelfHost.HttpSelfHostServer" /> class. </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000174 RID: 372 RVA: 0x000064E8 File Offset: 0x000046E8
		public HttpSelfHostServer(HttpSelfHostConfiguration configuration) : base(configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
			this.InitializeCallbacks();
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.SelfHost.HttpSelfHostServer" /> class. </summary>
		/// <param name="configuration">The configuration.</param>
		/// <param name="dispatcher">The dispatcher.</param>
		// Token: 0x06000175 RID: 373 RVA: 0x00006538 File Offset: 0x00004738
		public HttpSelfHostServer(HttpSelfHostConfiguration configuration, HttpMessageHandler dispatcher) : base(configuration, dispatcher)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
			this.InitializeCallbacks();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000658C File Offset: 0x0000478C
		private void InitializeCallbacks()
		{
			this._onOpenListenerComplete = new AsyncCallback(this.OnOpenListenerComplete);
			this._onAcceptChannelComplete = new AsyncCallback(this.OnAcceptChannelComplete);
			this._onOpenChannelComplete = new AsyncCallback(this.OnOpenChannelComplete);
			this._onReceiveRequestContextComplete = new AsyncCallback(this.OnReceiveRequestContextComplete);
			this._onReplyComplete = new AsyncCallback(this.OnReplyComplete);
		}

		/// <summary> Opens the current <see cref="T:System.Web.Http.HttpServer" /> instance. </summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> representing the asynchronous <see cref="T:System.Web.Http.HttpServer" /> open operation. Once this task completes successfully the server is running.</returns>
		// Token: 0x06000177 RID: 375 RVA: 0x000065F4 File Offset: 0x000047F4
		public Task OpenAsync()
		{
			if (Interlocked.CompareExchange(ref this._state, 1, 0) == 1)
			{
				throw Error.InvalidOperation(SRResources.HttpServerAlreadyRunning, new object[]
				{
					typeof(HttpSelfHostServer).Name
				});
			}
			this._openTaskCompletionSource = new TaskCompletionSource<bool>();
			this.BeginOpenListener(this);
			return this._openTaskCompletionSource.Task;
		}

		/// <summary> Closes the current <see cref="T:System.Web.Http.HttpServer" /> instance. </summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> representing the asynchronous <see cref="T:System.Web.Http.HttpServer" /> close operation.</returns>
		// Token: 0x06000178 RID: 376 RVA: 0x00006653 File Offset: 0x00004853
		public Task CloseAsync()
		{
			if (Interlocked.CompareExchange(ref this._state, 2, 1) != 1)
			{
				return TaskHelpers.Completed();
			}
			this._closeTaskCompletionSource = new TaskCompletionSource<bool>();
			this._cancellationTokenSource.Cancel();
			HttpSelfHostServer.BeginCloseListener(this);
			return this._closeTaskCompletionSource.Task;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006692 File Offset: 0x00004892
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
				if (this._cancellationTokenSource != null)
				{
					this._cancellationTokenSource.Dispose();
					this._cancellationTokenSource = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000067A4 File Offset: 0x000049A4
		private void ProcessRequestContext(HttpSelfHostServer.ChannelContext channelContext, RequestContext requestContext)
		{
			HttpRequestMessage request = null;
			try
			{
				request = requestContext.RequestMessage.ToHttpRequestMessage();
				if (request == null)
				{
					throw Error.InvalidOperation(SRResources.HttpMessageHandlerInvalidMessage, new object[]
					{
						requestContext.RequestMessage.GetType()
					});
				}
				HttpSelfHostServer.SetCurrentPrincipal(request);
				request.Properties.Add(HttpPropertyKeys.RetrieveClientCertificateDelegateKey, HttpSelfHostServer._retrieveClientCertificate);
				request.Properties.Add(HttpPropertyKeys.IsLocalKey, new Lazy<bool>(() => HttpSelfHostServer.IsLocal(requestContext.RequestMessage)));
				HttpResponseMessage responseMessage = null;
				channelContext.Server.SendAsync(request, channelContext.Server._cancellationTokenSource.Token).Then(delegate(HttpResponseMessage response)
				{
					responseMessage = (response ?? request.CreateResponse(HttpStatusCode.InternalServerError));
				}, default(CancellationToken), false).Catch(delegate(CatchInfo info)
				{
					responseMessage = request.CreateErrorResponse(HttpStatusCode.InternalServerError, info.Exception);
					return info.Handled();
				}, default(CancellationToken)).Finally(delegate()
				{
					if (responseMessage == null)
					{
						responseMessage = request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, SRResources.RequestCancelled);
					}
					Message reply2 = responseMessage.ToMessage();
					this.BeginReply(new HttpSelfHostServer.ReplyContext(channelContext, requestContext, reply2));
				}, false);
			}
			catch (Exception exception)
			{
				HttpResponseMessage response2 = (request != null) ? request.CreateErrorResponse(HttpStatusCode.InternalServerError, exception) : new HttpResponseMessage(HttpStatusCode.BadRequest);
				Message reply = response2.ToMessage();
				this.BeginReply(new HttpSelfHostServer.ReplyContext(channelContext, requestContext, reply));
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006974 File Offset: 0x00004B74
		private static bool IsLocal(Message message)
		{
			RemoteEndpointMessageProperty remoteEndpointMessageProperty;
			IPAddress address;
			return message.Properties.TryGetValue(RemoteEndpointMessageProperty.Name, out remoteEndpointMessageProperty) && IPAddress.TryParse(remoteEndpointMessageProperty.Address, out address) && IPAddress.IsLoopback(address);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000069AC File Offset: 0x00004BAC
		private static void SetCurrentPrincipal(HttpRequestMessage request)
		{
			SecurityMessageProperty securityMessageProperty = request.GetSecurityMessageProperty();
			if (securityMessageProperty != null)
			{
				ServiceSecurityContext serviceSecurityContext = securityMessageProperty.ServiceSecurityContext;
				if (serviceSecurityContext != null && serviceSecurityContext.PrimaryIdentity != null)
				{
					WindowsIdentity windowsIdentity = serviceSecurityContext.PrimaryIdentity as WindowsIdentity;
					if (windowsIdentity != null)
					{
						Thread.CurrentPrincipal = new WindowsPrincipal(windowsIdentity);
					}
				}
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000069F0 File Offset: 0x00004BF0
		private static X509Certificate2 RetrieveClientCertificate(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			SecurityMessageProperty securityMessageProperty = request.GetSecurityMessageProperty();
			X509Certificate2 result = null;
			if (securityMessageProperty != null && securityMessageProperty.ServiceSecurityContext != null && securityMessageProperty.ServiceSecurityContext.AuthorizationContext != null)
			{
				foreach (ClaimSet claimSet in securityMessageProperty.ServiceSecurityContext.AuthorizationContext.ClaimSets)
				{
					X509CertificateClaimSet x509CertificateClaimSet = claimSet as X509CertificateClaimSet;
					if (x509CertificateClaimSet != null)
					{
						result = x509CertificateClaimSet.X509Certificate;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006A8C File Offset: 0x00004C8C
		private static void CancelTask(TaskCompletionSource<bool> taskCompletionSource)
		{
			taskCompletionSource.TrySetCanceled();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00006A95 File Offset: 0x00004C95
		private static void FaultTask(TaskCompletionSource<bool> taskCompletionSource, Exception exception)
		{
			taskCompletionSource.TrySetException(exception);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006A9F File Offset: 0x00004C9F
		private static void CompleteTask(TaskCompletionSource<bool> taskCompletionSource)
		{
			taskCompletionSource.TrySetResult(true);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006AAC File Offset: 0x00004CAC
		private void BeginOpenListener(HttpSelfHostServer server)
		{
			try
			{
				HttpBinding httpBinding = new HttpBinding();
				BindingParameterCollection bindingParameterCollection = server._configuration.ConfigureBinding(httpBinding);
				if (bindingParameterCollection == null)
				{
					bindingParameterCollection = new BindingParameterCollection();
				}
				server._listener = httpBinding.BuildChannelListener<IReplyChannel>(server._configuration.BaseAddress, bindingParameterCollection);
				if (server._listener == null)
				{
					throw Error.InvalidOperation(SRResources.InvalidChannelListener, new object[]
					{
						typeof(IChannelListener).Name,
						typeof(IReplyChannel).Name
					});
				}
				IAsyncResult asyncResult = server._listener.BeginOpen(this._onOpenListenerComplete, server);
				if (asyncResult.CompletedSynchronously)
				{
					this.OpenListenerComplete(asyncResult);
				}
			}
			catch (Exception exception)
			{
				HttpSelfHostServer.FaultTask(server._openTaskCompletionSource, exception);
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006B74 File Offset: 0x00004D74
		private void OnOpenListenerComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			this.OpenListenerComplete(result);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006B88 File Offset: 0x00004D88
		private void OpenListenerComplete(IAsyncResult result)
		{
			HttpSelfHostServer httpSelfHostServer = (HttpSelfHostServer)result.AsyncState;
			try
			{
				httpSelfHostServer._listener.EndOpen(result);
				this.BeginAcceptChannel(httpSelfHostServer);
			}
			catch (Exception exception)
			{
				HttpSelfHostServer.FaultTask(httpSelfHostServer._openTaskCompletionSource, exception);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006BD8 File Offset: 0x00004DD8
		private void BeginAcceptChannel(HttpSelfHostServer server)
		{
			IAsyncResult asyncResult = HttpSelfHostServer.BeginTryAcceptChannel(server, this._onAcceptChannelComplete);
			if (asyncResult.CompletedSynchronously)
			{
				this.AcceptChannelComplete(asyncResult);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006C01 File Offset: 0x00004E01
		private void OnAcceptChannelComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			this.AcceptChannelComplete(result);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006C14 File Offset: 0x00004E14
		private void AcceptChannelComplete(IAsyncResult result)
		{
			HttpSelfHostServer httpSelfHostServer = (HttpSelfHostServer)result.AsyncState;
			IReplyChannel replyChannel;
			if (!HttpSelfHostServer.EndTryAcceptChannel(result, out replyChannel))
			{
				this.BeginAcceptChannel(httpSelfHostServer);
				return;
			}
			if (replyChannel != null)
			{
				httpSelfHostServer._channels.Add(replyChannel);
				this.BeginOpenChannel(new HttpSelfHostServer.ChannelContext(httpSelfHostServer, replyChannel));
				return;
			}
			HttpSelfHostServer.CancelTask(httpSelfHostServer._openTaskCompletionSource);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006C68 File Offset: 0x00004E68
		private static IAsyncResult BeginTryAcceptChannel(HttpSelfHostServer server, AsyncCallback callback)
		{
			IAsyncResult result;
			try
			{
				result = server._listener.BeginAcceptChannel(HttpSelfHostServer._acceptTimeout, callback, server);
			}
			catch (CommunicationObjectAbortedException)
			{
				result = new CompletedAsyncResult<bool>(true, callback, server);
			}
			catch (CommunicationObjectFaultedException)
			{
				result = new CompletedAsyncResult<bool>(true, callback, server);
			}
			catch (TimeoutException)
			{
				result = new CompletedAsyncResult<bool>(false, callback, server);
			}
			catch (CommunicationException)
			{
				result = new CompletedAsyncResult<bool>(false, callback, server);
			}
			catch
			{
				result = new CompletedAsyncResult<bool>(false, callback, server);
			}
			return result;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006D08 File Offset: 0x00004F08
		private static bool EndTryAcceptChannel(IAsyncResult result, out IReplyChannel channel)
		{
			CompletedAsyncResult<bool> completedAsyncResult = result as CompletedAsyncResult<bool>;
			if (completedAsyncResult != null)
			{
				channel = null;
				return CompletedAsyncResult<bool>.End(completedAsyncResult);
			}
			bool result2;
			try
			{
				HttpSelfHostServer httpSelfHostServer = (HttpSelfHostServer)result.AsyncState;
				channel = httpSelfHostServer._listener.EndAcceptChannel(result);
				result2 = true;
			}
			catch (CommunicationObjectAbortedException)
			{
				channel = null;
				result2 = true;
			}
			catch (CommunicationObjectFaultedException)
			{
				channel = null;
				result2 = true;
			}
			catch (TimeoutException)
			{
				channel = null;
				result2 = false;
			}
			catch (CommunicationException)
			{
				channel = null;
				result2 = false;
			}
			catch
			{
				channel = null;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006DB0 File Offset: 0x00004FB0
		private void BeginOpenChannel(HttpSelfHostServer.ChannelContext channelContext)
		{
			try
			{
				IAsyncResult asyncResult = channelContext.Channel.BeginOpen(this._onOpenChannelComplete, channelContext);
				if (asyncResult.CompletedSynchronously)
				{
					this.OpenChannelComplete(asyncResult);
				}
			}
			catch (Exception exception)
			{
				HttpSelfHostServer.FaultTask(channelContext.Server._openTaskCompletionSource, exception);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006E08 File Offset: 0x00005008
		private void OnOpenChannelComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			this.OpenChannelComplete(result);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006E1C File Offset: 0x0000501C
		private void OpenChannelComplete(IAsyncResult result)
		{
			HttpSelfHostServer.ChannelContext channelContext = (HttpSelfHostServer.ChannelContext)result.AsyncState;
			try
			{
				channelContext.Channel.EndOpen(result);
				HttpSelfHostServer.CompleteTask(channelContext.Server._openTaskCompletionSource);
				int num = Math.Min(HttpSelfHostServer.InitialWindowSize, this._configuration.MaxConcurrentRequests);
				Interlocked.Add(ref this._windowSize, num);
				for (int i = 0; i < num; i++)
				{
					this.BeginReceiveRequestContext(channelContext);
				}
				this.BeginAcceptChannel(channelContext.Server);
			}
			catch (Exception exception)
			{
				HttpSelfHostServer.FaultTask(channelContext.Server._openTaskCompletionSource, exception);
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00006EBC File Offset: 0x000050BC
		private void BeginReceiveRequestContext(HttpSelfHostServer.ChannelContext context)
		{
			if (context.Channel.State != CommunicationState.Opened)
			{
				return;
			}
			IAsyncResult asyncResult = HttpSelfHostServer.BeginTryReceiveRequestContext(context, this._onReceiveRequestContextComplete);
			if (asyncResult.CompletedSynchronously)
			{
				this.ReceiveRequestContextComplete(asyncResult);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006EF4 File Offset: 0x000050F4
		private void OnReceiveRequestContextComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			this.ReceiveRequestContextComplete(result);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006F08 File Offset: 0x00005108
		private void ReceiveRequestContextComplete(IAsyncResult result)
		{
			HttpSelfHostServer.ChannelContext channelContext = (HttpSelfHostServer.ChannelContext)result.AsyncState;
			RequestContext requestContext;
			if (HttpSelfHostServer.EndTryReceiveRequestContext(result, out requestContext) && requestContext != null)
			{
				Interlocked.Increment(ref this._requestsOutstanding);
				if (this.TryIncreaseWindowSize())
				{
					this.BeginReceiveRequestContext(channelContext);
				}
				this.ProcessRequestContext(channelContext, requestContext);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006F54 File Offset: 0x00005154
		private static IAsyncResult BeginTryReceiveRequestContext(HttpSelfHostServer.ChannelContext channelContext, AsyncCallback callback)
		{
			IAsyncResult result;
			try
			{
				result = channelContext.Channel.BeginTryReceiveRequest(HttpSelfHostServer._receiveTimeout, callback, channelContext);
			}
			catch (CommunicationObjectAbortedException)
			{
				result = new CompletedAsyncResult<bool>(true, callback, channelContext);
			}
			catch (CommunicationObjectFaultedException)
			{
				result = new CompletedAsyncResult<bool>(true, callback, channelContext);
			}
			catch (CommunicationException)
			{
				result = new CompletedAsyncResult<bool>(false, callback, channelContext);
			}
			catch (TimeoutException)
			{
				result = new CompletedAsyncResult<bool>(false, callback, channelContext);
			}
			catch
			{
				result = new CompletedAsyncResult<bool>(false, callback, channelContext);
			}
			return result;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006FF4 File Offset: 0x000051F4
		private static bool EndTryReceiveRequestContext(IAsyncResult result, out RequestContext requestContext)
		{
			CompletedAsyncResult<bool> completedAsyncResult = result as CompletedAsyncResult<bool>;
			if (completedAsyncResult != null)
			{
				requestContext = null;
				return CompletedAsyncResult<bool>.End(completedAsyncResult);
			}
			bool result2;
			try
			{
				HttpSelfHostServer.ChannelContext channelContext = (HttpSelfHostServer.ChannelContext)result.AsyncState;
				result2 = channelContext.Channel.EndTryReceiveRequest(result, out requestContext);
			}
			catch (CommunicationObjectAbortedException)
			{
				requestContext = null;
				result2 = true;
			}
			catch (CommunicationObjectFaultedException)
			{
				requestContext = null;
				result2 = true;
			}
			catch (CommunicationException)
			{
				requestContext = null;
				result2 = false;
			}
			catch (TimeoutException)
			{
				requestContext = null;
				result2 = false;
			}
			catch
			{
				requestContext = null;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000709C File Offset: 0x0000529C
		private void BeginReply(HttpSelfHostServer.ReplyContext replyContext)
		{
			try
			{
				IAsyncResult asyncResult = replyContext.RequestContext.BeginReply(replyContext.Reply, this._onReplyComplete, replyContext);
				if (asyncResult.CompletedSynchronously)
				{
					this.ReplyComplete(asyncResult);
				}
			}
			catch
			{
				Interlocked.Decrement(ref this._requestsOutstanding);
				this.BeginNextRequest(replyContext.ChannelContext);
				replyContext.Dispose();
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00007104 File Offset: 0x00005304
		private void OnReplyComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			this.ReplyComplete(result);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00007118 File Offset: 0x00005318
		private void ReplyComplete(IAsyncResult result)
		{
			HttpSelfHostServer.ReplyContext replyContext = (HttpSelfHostServer.ReplyContext)result.AsyncState;
			try
			{
				replyContext.RequestContext.EndReply(result);
			}
			catch
			{
			}
			finally
			{
				Interlocked.Decrement(ref this._requestsOutstanding);
				this.BeginNextRequest(replyContext.ChannelContext);
				replyContext.Dispose();
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00007180 File Offset: 0x00005380
		private void BeginNextRequest(HttpSelfHostServer.ChannelContext context)
		{
			if (this.TryDecreaseWindowSize())
			{
				return;
			}
			this.BeginReceiveRequestContext(context);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00007194 File Offset: 0x00005394
		private bool TryIncreaseWindowSize()
		{
			if (this.ShouldIncreaseWindowSize() && Monitor.TryEnter(this._windowSizeLock))
			{
				try
				{
					if (this.ShouldIncreaseWindowSize())
					{
						this._windowSize++;
						return true;
					}
				}
				finally
				{
					Monitor.Exit(this._windowSizeLock);
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000071F4 File Offset: 0x000053F4
		private bool TryDecreaseWindowSize()
		{
			if (this.ShouldDecreaseWindowSize() && Monitor.TryEnter(this._windowSizeLock))
			{
				try
				{
					if (this.ShouldDecreaseWindowSize())
					{
						this._windowSize--;
						return true;
					}
				}
				finally
				{
					Monitor.Exit(this._windowSizeLock);
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00007254 File Offset: 0x00005454
		private bool ShouldIncreaseWindowSize()
		{
			return this._windowSize < this._configuration.MaxConcurrentRequests && (double)this._requestsOutstanding > (double)this._windowSize * 0.8;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00007285 File Offset: 0x00005485
		private bool ShouldDecreaseWindowSize()
		{
			return this._windowSize > HttpSelfHostServer.MinimumWindowSize && (double)this._requestsOutstanding < (double)this._windowSize * 0.2;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000072B0 File Offset: 0x000054B0
		private static void BeginCloseListener(HttpSelfHostServer server)
		{
			try
			{
				if (server._listener != null)
				{
					IAsyncResult asyncResult = server._listener.BeginClose(HttpSelfHostServer._onCloseListenerComplete, server);
					if (asyncResult.CompletedSynchronously)
					{
						HttpSelfHostServer.CloseListenerComplete(asyncResult);
					}
				}
			}
			catch
			{
				HttpSelfHostServer.CloseNextChannel(server);
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00007300 File Offset: 0x00005500
		private static void OnCloseListenerComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			HttpSelfHostServer.CloseListenerComplete(result);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00007314 File Offset: 0x00005514
		private static void CloseListenerComplete(IAsyncResult result)
		{
			HttpSelfHostServer httpSelfHostServer = (HttpSelfHostServer)result.AsyncState;
			try
			{
				httpSelfHostServer._listener.EndClose(result);
			}
			catch
			{
			}
			finally
			{
				HttpSelfHostServer.CloseNextChannel(httpSelfHostServer);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00007364 File Offset: 0x00005564
		private static void CloseNextChannel(HttpSelfHostServer server)
		{
			IReplyChannel channel;
			if (server._channels.TryTake(out channel))
			{
				HttpSelfHostServer.BeginCloseChannel(new HttpSelfHostServer.ChannelContext(server, channel));
				return;
			}
			HttpSelfHostServer.CompleteTask(server._closeTaskCompletionSource);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00007398 File Offset: 0x00005598
		private static void BeginCloseChannel(HttpSelfHostServer.ChannelContext channelContext)
		{
			try
			{
				IAsyncResult asyncResult = channelContext.Channel.BeginClose(HttpSelfHostServer._onCloseChannelComplete, channelContext);
				if (asyncResult.CompletedSynchronously)
				{
					HttpSelfHostServer.CloseChannelComplete(asyncResult);
				}
			}
			catch
			{
				HttpSelfHostServer.CloseNextChannel(channelContext.Server);
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000073E8 File Offset: 0x000055E8
		private static void OnCloseChannelComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			HttpSelfHostServer.CloseChannelComplete(result);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000073FC File Offset: 0x000055FC
		private static void CloseChannelComplete(IAsyncResult result)
		{
			HttpSelfHostServer.ChannelContext channelContext = (HttpSelfHostServer.ChannelContext)result.AsyncState;
			try
			{
				channelContext.Channel.EndClose(result);
			}
			catch
			{
			}
			finally
			{
				HttpSelfHostServer.CloseNextChannel(channelContext.Server);
			}
		}

		// Token: 0x0400005F RID: 95
		private const double IncreaseWindowSizeRatio = 0.8;

		// Token: 0x04000060 RID: 96
		private const double DecreaseWindowSizeRatio = 0.2;

		// Token: 0x04000061 RID: 97
		private const int InitialWindowSizeMultiplier = 8;

		// Token: 0x04000062 RID: 98
		private const int MinimumWindowSizeMultiplier = 1;

		// Token: 0x04000063 RID: 99
		private static readonly AsyncCallback _onCloseListenerComplete = new AsyncCallback(HttpSelfHostServer.OnCloseListenerComplete);

		// Token: 0x04000064 RID: 100
		private static readonly AsyncCallback _onCloseChannelComplete = new AsyncCallback(HttpSelfHostServer.OnCloseChannelComplete);

		// Token: 0x04000065 RID: 101
		private static readonly TimeSpan _acceptTimeout = TimeSpan.MaxValue;

		// Token: 0x04000066 RID: 102
		private static readonly TimeSpan _receiveTimeout = TimeSpan.MaxValue;

		// Token: 0x04000067 RID: 103
		private static readonly Func<HttpRequestMessage, X509Certificate2> _retrieveClientCertificate = new Func<HttpRequestMessage, X509Certificate2>(HttpSelfHostServer.RetrieveClientCertificate);

		// Token: 0x04000068 RID: 104
		private static readonly int InitialWindowSize = HttpSelfHostConfiguration.MultiplyByProcessorCount(8);

		// Token: 0x04000069 RID: 105
		private static readonly int MinimumWindowSize = HttpSelfHostConfiguration.MultiplyByProcessorCount(1);

		// Token: 0x0400006A RID: 106
		private AsyncCallback _onOpenListenerComplete;

		// Token: 0x0400006B RID: 107
		private AsyncCallback _onAcceptChannelComplete;

		// Token: 0x0400006C RID: 108
		private AsyncCallback _onOpenChannelComplete;

		// Token: 0x0400006D RID: 109
		private AsyncCallback _onReceiveRequestContextComplete;

		// Token: 0x0400006E RID: 110
		private AsyncCallback _onReplyComplete;

		// Token: 0x0400006F RID: 111
		private ConcurrentBag<IReplyChannel> _channels = new ConcurrentBag<IReplyChannel>();

		// Token: 0x04000070 RID: 112
		private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

		// Token: 0x04000071 RID: 113
		private bool _disposed;

		// Token: 0x04000072 RID: 114
		private HttpSelfHostConfiguration _configuration;

		// Token: 0x04000073 RID: 115
		private IChannelListener<IReplyChannel> _listener;

		// Token: 0x04000074 RID: 116
		private TaskCompletionSource<bool> _openTaskCompletionSource;

		// Token: 0x04000075 RID: 117
		private TaskCompletionSource<bool> _closeTaskCompletionSource;

		// Token: 0x04000076 RID: 118
		private int _state;

		// Token: 0x04000077 RID: 119
		private int _requestsOutstanding;

		// Token: 0x04000078 RID: 120
		private int _windowSize;

		// Token: 0x04000079 RID: 121
		private readonly object _windowSizeLock = new object();

		// Token: 0x02000025 RID: 37
		private class ChannelContext
		{
			// Token: 0x060001A1 RID: 417 RVA: 0x000074BA File Offset: 0x000056BA
			public ChannelContext(HttpSelfHostServer server, IReplyChannel channel)
			{
				this.Server = server;
				this.Channel = channel;
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060001A2 RID: 418 RVA: 0x000074D0 File Offset: 0x000056D0
			// (set) Token: 0x060001A3 RID: 419 RVA: 0x000074D8 File Offset: 0x000056D8
			public HttpSelfHostServer Server { get; private set; }

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060001A4 RID: 420 RVA: 0x000074E1 File Offset: 0x000056E1
			// (set) Token: 0x060001A5 RID: 421 RVA: 0x000074E9 File Offset: 0x000056E9
			public IReplyChannel Channel { get; private set; }
		}

		// Token: 0x02000026 RID: 38
		private class ReplyContext : IDisposable
		{
			// Token: 0x060001A6 RID: 422 RVA: 0x000074F2 File Offset: 0x000056F2
			public ReplyContext(HttpSelfHostServer.ChannelContext channelContext, RequestContext requestContext, Message reply)
			{
				this.ChannelContext = channelContext;
				this.RequestContext = requestContext;
				this.Reply = reply;
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000750F File Offset: 0x0000570F
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x00007517 File Offset: 0x00005717
			public HttpSelfHostServer.ChannelContext ChannelContext { get; private set; }

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060001A9 RID: 425 RVA: 0x00007520 File Offset: 0x00005720
			// (set) Token: 0x060001AA RID: 426 RVA: 0x00007528 File Offset: 0x00005728
			public RequestContext RequestContext { get; private set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060001AB RID: 427 RVA: 0x00007531 File Offset: 0x00005731
			// (set) Token: 0x060001AC RID: 428 RVA: 0x00007539 File Offset: 0x00005739
			public Message Reply { get; private set; }

			// Token: 0x060001AD RID: 429 RVA: 0x00007542 File Offset: 0x00005742
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00007551 File Offset: 0x00005751
			protected virtual void Dispose(bool disposing)
			{
				if (!this._disposed)
				{
					if (disposing)
					{
						this.RequestContext.Close();
						this.Reply.Close();
					}
					this._disposed = true;
				}
			}

			// Token: 0x0400007C RID: 124
			private bool _disposed;
		}
	}
}
