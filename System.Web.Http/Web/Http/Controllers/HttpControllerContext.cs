using System;
using System.Net.Http;
using System.Web.Http.Routing;

namespace System.Web.Http.Controllers
{
	/// <summary>Contains information for a single HTTP operation.</summary>
	// Token: 0x020000BF RID: 191
	public class HttpControllerContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpControllerContext" /> class.</summary>
		/// <param name="configuration">The configuration.</param>
		/// <param name="routeData">The route data.</param>
		/// <param name="request">The request.</param>
		// Token: 0x0600045A RID: 1114 RVA: 0x0001061C File Offset: 0x0000E81C
		public HttpControllerContext(HttpConfiguration configuration, IHttpRouteData routeData, HttpRequestMessage request)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (routeData == null)
			{
				throw Error.ArgumentNull("routeData");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			this._configuration = configuration;
			this._routeData = routeData;
			this._request = request;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpControllerContext" /> class.</summary>
		// Token: 0x0600045B RID: 1115 RVA: 0x0001066E File Offset: 0x0000E86E
		public HttpControllerContext()
		{
		}

		/// <summary>Gets or sets the configuration.</summary>
		/// <returns>The configuration.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00010676 File Offset: 0x0000E876
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x0001067E File Offset: 0x0000E87E
		public HttpConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._configuration = value;
			}
		}

		/// <summary>Gets or sets the request.</summary>
		/// <returns>The request.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00010690 File Offset: 0x0000E890
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00010698 File Offset: 0x0000E898
		public HttpRequestMessage Request
		{
			get
			{
				return this._request;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._request = value;
			}
		}

		/// <summary>Gets or sets the route data.</summary>
		/// <returns>The route data.</returns>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000106AA File Offset: 0x0000E8AA
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000106B2 File Offset: 0x0000E8B2
		public IHttpRouteData RouteData
		{
			get
			{
				return this._routeData;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._routeData = value;
			}
		}

		/// <summary>Gets or sets the controller descriptor.</summary>
		/// <returns>The controller descriptor.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x000106C4 File Offset: 0x0000E8C4
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000106CC File Offset: 0x0000E8CC
		public HttpControllerDescriptor ControllerDescriptor
		{
			get
			{
				return this._controllerDescriptor;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controllerDescriptor = value;
			}
		}

		/// <summary>Gets or sets the HTTP controller.</summary>
		/// <returns>The HTTP controller.</returns>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000106DE File Offset: 0x0000E8DE
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x000106E6 File Offset: 0x0000E8E6
		public IHttpController Controller
		{
			get
			{
				return this._controller;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controller = value;
			}
		}

		// Token: 0x04000154 RID: 340
		private HttpConfiguration _configuration;

		// Token: 0x04000155 RID: 341
		private IHttpRouteData _routeData;

		// Token: 0x04000156 RID: 342
		private HttpRequestMessage _request;

		// Token: 0x04000157 RID: 343
		private HttpControllerDescriptor _controllerDescriptor;

		// Token: 0x04000158 RID: 344
		private IHttpController _controller;
	}
}
