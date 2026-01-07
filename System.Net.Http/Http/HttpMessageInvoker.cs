using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	/// <summary>The base type for <see cref="T:System.Net.Http.HttpClient" /> and other message originators.</summary>
	// Token: 0x02000039 RID: 57
	public class HttpMessageInvoker : IDisposable
	{
		/// <summary>Initializes an instance of a <see cref="T:System.Net.Http.HttpMessageInvoker" /> class with a specific <see cref="T:System.Net.Http.HttpMessageHandler" />.</summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpMessageHandler" /> responsible for processing the HTTP response messages.</param>
		// Token: 0x0600031B RID: 795 RVA: 0x0000C76E File Offset: 0x0000A96E
		public HttpMessageInvoker(HttpMessageHandler handler) : this(handler, true)
		{
		}

		/// <summary>Initializes an instance of a <see cref="T:System.Net.Http.HttpMessageInvoker" /> class with a specific <see cref="T:System.Net.Http.HttpMessageHandler" />.</summary>
		/// <param name="handler">The <see cref="T:System.Net.Http.HttpMessageHandler" /> responsible for processing the HTTP response messages.</param>
		/// <param name="disposeHandler">true if the inner handler should be disposed of by Dispose(),false if you intend to reuse the inner handler.</param>
		// Token: 0x0600031C RID: 796 RVA: 0x0000C778 File Offset: 0x0000A978
		public HttpMessageInvoker(HttpMessageHandler handler, bool disposeHandler)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", handler);
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (Logging.On)
			{
				Logging.Associate(Logging.Http, this, handler);
			}
			this.handler = handler;
			this.disposeHandler = disposeHandler;
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		/// <summary>Send an HTTP request as an asynchronous operation.</summary>
		/// <returns>Returns <see cref="T:System.Threading.Tasks.Task`1" />.The task object representing the asynchronous operation.</returns>
		/// <param name="request">The HTTP request message to send.</param>
		/// <param name="cancellationToken">The cancellation token to cancel operation.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="request" /> was null.</exception>
		// Token: 0x0600031D RID: 797 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		public virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			this.CheckDisposed();
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, "SendAsync", Logging.GetObjectLogHash(request) + ": " + request);
			}
			Task<HttpResponseMessage> task = this.handler.SendAsync(request, cancellationToken);
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, "SendAsync", task);
			}
			return task;
		}

		/// <summary>Releases the unmanaged resources and disposes of the managed resources used by the <see cref="T:System.Net.Http.HttpMessageInvoker" />.</summary>
		// Token: 0x0600031E RID: 798 RVA: 0x0000C85C File Offset: 0x0000AA5C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Http.HttpMessageInvoker" /> and optionally disposes of the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to releases only unmanaged resources.</param>
		// Token: 0x0600031F RID: 799 RVA: 0x0000C86B File Offset: 0x0000AA6B
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.disposeHandler)
				{
					this.handler.Dispose();
				}
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000C896 File Offset: 0x0000AA96
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x040000D8 RID: 216
		private volatile bool disposed;

		// Token: 0x040000D9 RID: 217
		private bool disposeHandler;

		// Token: 0x040000DA RID: 218
		private HttpMessageHandler handler;
	}
}
