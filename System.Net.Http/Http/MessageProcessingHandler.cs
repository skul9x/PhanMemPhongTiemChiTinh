using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	/// <summary>A base type for handlers which only do some small processing of request and/or response messages.</summary>
	// Token: 0x02000047 RID: 71
	public abstract class MessageProcessingHandler : DelegatingHandler
	{
		/// <summary>Creates an instance of a <see cref="T:System.Net.Http.MessageProcessingHandler" /> class.</summary>
		// Token: 0x060003F2 RID: 1010 RVA: 0x0000FA0A File Offset: 0x0000DC0A
		protected MessageProcessingHandler()
		{
		}

		/// <summary>Creates an instance of a <see cref="T:System.Net.Http.MessageProcessingHandler" /> class with a specific inner handler.</summary>
		/// <param name="innerHandler">The inner handler which is responsible for processing the HTTP response messages.</param>
		// Token: 0x060003F3 RID: 1011 RVA: 0x0000FA12 File Offset: 0x0000DC12
		protected MessageProcessingHandler(HttpMessageHandler innerHandler) : base(innerHandler)
		{
		}

		/// <summary>Processes an HTTP request message.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.HttpRequestMessage" />.The HTTP request message that was processed.</returns>
		/// <param name="request">The HTTP request message to process.</param>
		/// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
		// Token: 0x060003F4 RID: 1012
		protected abstract HttpRequestMessage ProcessRequest(HttpRequestMessage request, CancellationToken cancellationToken);

		/// <summary>Processes an HTTP response message.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.HttpResponseMessage" />.The HTTP response message that was processed.</returns>
		/// <param name="response">The HTTP response message to process.</param>
		/// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
		// Token: 0x060003F5 RID: 1013
		protected abstract HttpResponseMessage ProcessResponse(HttpResponseMessage response, CancellationToken cancellationToken);

		/// <summary>Sends an HTTP request to the inner handler to send to the server as an asynchronous operation.</summary>
		/// <returns>Returns <see cref="T:System.Threading.Tasks.Task`1" />.The task object representing the asynchronous operation.</returns>
		/// <param name="request">The HTTP request message to send to the server.</param>
		/// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="request" /> was null.</exception>
		// Token: 0x060003F6 RID: 1014 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		protected internal sealed override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request", SR.net_http_handler_norequest);
			}
			TaskCompletionSource<HttpResponseMessage> tcs = new TaskCompletionSource<HttpResponseMessage>();
			try
			{
				HttpRequestMessage request2 = this.ProcessRequest(request, cancellationToken);
				Task<HttpResponseMessage> task2 = base.SendAsync(request2, cancellationToken);
				task2.ContinueWithStandard(delegate(Task<HttpResponseMessage> task)
				{
					if (task.IsFaulted)
					{
						tcs.TrySetException(task.Exception.GetBaseException());
						return;
					}
					if (task.IsCanceled)
					{
						tcs.TrySetCanceled();
						return;
					}
					if (task.Result == null)
					{
						tcs.TrySetException(new InvalidOperationException(SR.net_http_handler_noresponse));
						return;
					}
					try
					{
						HttpResponseMessage result = this.ProcessResponse(task.Result, cancellationToken);
						tcs.TrySetResult(result);
					}
					catch (OperationCanceledException e2)
					{
						MessageProcessingHandler.HandleCanceledOperations(cancellationToken, tcs, e2);
					}
					catch (Exception exception2)
					{
						tcs.TrySetException(exception2);
					}
				});
			}
			catch (OperationCanceledException e)
			{
				MessageProcessingHandler.HandleCanceledOperations(cancellationToken, tcs, e);
			}
			catch (Exception exception)
			{
				tcs.TrySetException(exception);
			}
			return tcs.Task;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000FBC4 File Offset: 0x0000DDC4
		private static void HandleCanceledOperations(CancellationToken cancellationToken, TaskCompletionSource<HttpResponseMessage> tcs, OperationCanceledException e)
		{
			if (cancellationToken.IsCancellationRequested && e.CancellationToken == cancellationToken)
			{
				tcs.TrySetCanceled();
				return;
			}
			tcs.TrySetException(e);
		}
	}
}
