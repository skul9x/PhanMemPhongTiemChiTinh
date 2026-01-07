using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Dispatcher
{
	/// <summary>Dispatches an incoming <see cref="T:System.Net.Http.HttpRequestMessage" /> to an <see cref="T:System.Web.Http.Controllers.IHttpController" /> implementation for processing.</summary>
	// Token: 0x0200008E RID: 142
	public class HttpControllerDispatcher : HttpMessageHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Dispatcher.HttpControllerDispatcher" /> class with the specified configuration.</summary>
		/// <param name="configuration">The http configuration.</param>
		// Token: 0x060002FF RID: 767 RVA: 0x0000C4D7 File Offset: 0x0000A6D7
		public HttpControllerDispatcher(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
		}

		/// <summary>Gets the HTTP configuration.</summary>
		/// <returns>The HTTP configuration.</returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000C4F4 File Offset: 0x0000A6F4
		public HttpConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000C4FC File Offset: 0x0000A6FC
		private IHttpControllerSelector ControllerSelector
		{
			get
			{
				if (this._controllerSelector == null)
				{
					this._controllerSelector = this._configuration.Services.GetHttpControllerSelector();
				}
				return this._controllerSelector;
			}
		}

		/// <summary>Dispatches an incoming <see cref="T:System.Net.Http.HttpRequestMessage" /> to an <see cref="T:System.Web.Http.Controllers.IHttpController" />.</summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task`1" /> representing the ongoing operation.</returns>
		/// <param name="request">The request to dispatch</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x06000302 RID: 770 RVA: 0x0000C544 File Offset: 0x0000A744
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			Task<HttpResponseMessage> result;
			try
			{
				result = this.SendAsyncInternal(request, cancellationToken).Catch((CatchInfo<HttpResponseMessage> info) => info.Handled(HttpControllerDispatcher.HandleException(request, info.Exception)), default(CancellationToken));
			}
			catch (Exception exception)
			{
				result = TaskHelpers.FromResult<HttpResponseMessage>(HttpControllerDispatcher.HandleException(request, exception));
			}
			return result;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		private Task<HttpResponseMessage> SendAsyncInternal(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			IHttpRouteData routeData = request.GetRouteData();
			HttpControllerDescriptor httpControllerDescriptor = this.ControllerSelector.SelectController(request);
			if (httpControllerDescriptor == null)
			{
				return TaskHelpers.FromResult<HttpResponseMessage>(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
				{
					request.RequestUri
				}), SRResources.NoControllerSelected));
			}
			IHttpController httpController = httpControllerDescriptor.CreateController(request);
			if (httpController == null)
			{
				return TaskHelpers.FromResult<HttpResponseMessage>(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
				{
					request.RequestUri
				}), SRResources.NoControllerCreated));
			}
			HttpConfiguration configuration = request.GetConfiguration();
			if (configuration == null)
			{
				request.Properties.Add(HttpPropertyKeys.HttpConfigurationKey, httpControllerDescriptor.Configuration);
			}
			else if (configuration != httpControllerDescriptor.Configuration)
			{
				request.Properties[HttpPropertyKeys.HttpConfigurationKey] = httpControllerDescriptor.Configuration;
			}
			return httpController.ExecuteAsync(new HttpControllerContext(httpControllerDescriptor.Configuration, routeData, request)
			{
				Controller = httpController,
				ControllerDescriptor = httpControllerDescriptor
			}, cancellationToken);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		private static HttpResponseMessage HandleException(HttpRequestMessage request, Exception exception)
		{
			Exception baseException = exception.GetBaseException();
			HttpResponseException ex = baseException as HttpResponseException;
			if (ex != null)
			{
				return ex.Response;
			}
			return request.CreateErrorResponse(HttpStatusCode.InternalServerError, baseException);
		}

		// Token: 0x040000DE RID: 222
		private IHttpControllerSelector _controllerSelector;

		// Token: 0x040000DF RID: 223
		private readonly HttpConfiguration _configuration;
	}
}
