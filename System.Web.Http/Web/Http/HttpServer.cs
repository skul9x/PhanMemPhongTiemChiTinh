using System;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Dispatcher;
using System.Web.Http.Hosting;
using System.Web.Http.Properties;

namespace System.Web.Http
{
	/// <summary> Defines an implementation of an <see cref="T:System.Net.Http.HttpMessageHandler" /> which dispatches an  incoming <see cref="T:System.Net.Http.HttpRequestMessage" /> and creates an <see cref="T:System.Net.Http.HttpResponseMessage" /> as a result. </summary>
	// Token: 0x02000058 RID: 88
	public class HttpServer : DelegatingHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpServer" /> class, using the default configuration and dispatcher.</summary>
		// Token: 0x06000207 RID: 519 RVA: 0x0000914D File Offset: 0x0000734D
		public HttpServer() : this(new HttpConfiguration())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpServer" /> class with a specified configuration.</summary>
		/// <param name="configuration">The <see cref="T:System.Web.Http.HttpConfiguration" /> used to configure this instance.</param>
		// Token: 0x06000208 RID: 520 RVA: 0x0000915A File Offset: 0x0000735A
		public HttpServer(HttpConfiguration configuration) : this(configuration, new HttpRoutingDispatcher(configuration))
		{
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.HttpServer" /> class with a specified dispatcher. </summary>
		/// <param name="dispatcher">The HTTP dispatcher that will handle incoming requests.</param>
		// Token: 0x06000209 RID: 521 RVA: 0x00009169 File Offset: 0x00007369
		public HttpServer(HttpMessageHandler dispatcher) : this(new HttpConfiguration(), dispatcher)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpServer" /> class with a specified configuration and dispatcher.</summary>
		/// <param name="configuration">The <see cref="T:System.Web.Http.HttpConfiguration" /> used to configure this instance.</param>
		/// <param name="dispatcher">The HTTP dispatcher that will handle incoming requests.</param>
		// Token: 0x0600020A RID: 522 RVA: 0x00009177 File Offset: 0x00007377
		public HttpServer(HttpConfiguration configuration, HttpMessageHandler dispatcher)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (dispatcher == null)
			{
				throw Error.ArgumentNull("dispatcher");
			}
			this._dispatcher = dispatcher;
			this._configuration = configuration;
		}

		/// <summary>Gets the HTTP dispatcher that handles incoming requests.</summary>
		/// <returns>The HTTP dispatcher that handles incoming requests.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000091B4 File Offset: 0x000073B4
		public HttpMessageHandler Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Http.HttpConfiguration" /> used to configure this instance.</summary>
		/// <returns>The <see cref="T:System.Web.Http.HttpConfiguration" /> used to configure this instance.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000091BC File Offset: 0x000073BC
		public HttpConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
		}

		/// <summary>Releases the unmanaged resources that are used by the object and, optionally, releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x0600020D RID: 525 RVA: 0x000091C4 File Offset: 0x000073C4
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
				if (disposing)
				{
					this._configuration.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		/// <summary>Dispatches an incoming <see cref="T:System.Net.Http.HttpRequestMessage" />.</summary>
		/// <returns> A task representing the asynchronous operation.</returns>
		/// <param name="request">The request to dispatch.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x0600020E RID: 526 RVA: 0x00009200 File Offset: 0x00007400
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (this._disposed)
			{
				return TaskHelpers.FromResult<HttpResponseMessage>(request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, SRResources.HttpServerDisposed));
			}
			this.EnsureInitialized();
			SynchronizationContext synchronizationContext = SynchronizationContext.Current;
			if (synchronizationContext != null)
			{
				request.Properties.Add(HttpPropertyKeys.SynchronizationContextKey, synchronizationContext);
			}
			request.Properties.Add(HttpPropertyKeys.HttpConfigurationKey, this._configuration);
			IPrincipal originalPrincipal = Thread.CurrentPrincipal;
			if (originalPrincipal == null)
			{
				Thread.CurrentPrincipal = HttpServer._anonymousPrincipal.Value;
			}
			bool runSynchronously = true;
			return base.SendAsync(request, cancellationToken).Finally(delegate()
			{
				Thread.CurrentPrincipal = originalPrincipal;
			}, runSynchronously);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000092BC File Offset: 0x000074BC
		private void EnsureInitialized()
		{
			LazyInitializer.EnsureInitialized<object>(ref this._initializationTarget, ref this._initialized, ref this._initializationLock, delegate()
			{
				this.Initialize();
				return null;
			});
		}

		/// <summary>Prepares the server for operation.</summary>
		// Token: 0x06000210 RID: 528 RVA: 0x000092E2 File Offset: 0x000074E2
		protected virtual void Initialize()
		{
			this._configuration.Initializer(this._configuration);
			base.InnerHandler = HttpClientFactory.CreatePipeline(this._dispatcher, this._configuration.MessageHandlers);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00009330 File Offset: 0x00007530
		// Note: this type is marked as 'beforefieldinit'.
		static HttpServer()
		{
			bool isThreadSafe = true;
			HttpServer._anonymousPrincipal = new Lazy<IPrincipal>(() => new GenericPrincipal(new GenericIdentity(string.Empty), new string[0]), isThreadSafe);
		}

		// Token: 0x0400008F RID: 143
		private static readonly Lazy<IPrincipal> _anonymousPrincipal;

		// Token: 0x04000090 RID: 144
		private readonly HttpConfiguration _configuration;

		// Token: 0x04000091 RID: 145
		private readonly HttpMessageHandler _dispatcher;

		// Token: 0x04000092 RID: 146
		private bool _disposed;

		// Token: 0x04000093 RID: 147
		private bool _initialized;

		// Token: 0x04000094 RID: 148
		private object _initializationLock = new object();

		// Token: 0x04000095 RID: 149
		private object _initializationTarget;
	}
}
