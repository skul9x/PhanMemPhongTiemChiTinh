using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Serves as the base class for all classes that represent an ASP.NET route.</summary>
	// Token: 0x02000149 RID: 329
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class RouteBase
	{
		/// <summary>When overridden in a derived class, returns route information about the request.</summary>
		/// <returns>An object that contains the values from the route definition if the route matches the current request, or null if the route does not match the request.</returns>
		/// <param name="httpContext">An object that encapsulates information about the HTTP request.</param>
		// Token: 0x06001331 RID: 4913
		public abstract RouteData GetRouteData(HttpContextBase httpContext);

		/// <summary>When overridden in a derived class, checks whether the route matches the specified values, and if so, generates a URL and retrieves information about the route.</summary>
		/// <returns>An object that contains the generated URL and information about the route, or null if the route does not match <paramref name="values" />.</returns>
		/// <param name="requestContext">An object that encapsulates information about the requested route.</param>
		/// <param name="values">An object that contains the parameters for a route.</param>
		// Token: 0x06001332 RID: 4914
		public abstract VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values);

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x000379C8 File Offset: 0x00035BC8
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x000379D0 File Offset: 0x00035BD0
		public bool RouteExistingFiles
		{
			get
			{
				return this._routeExistingFiles;
			}
			set
			{
				this._routeExistingFiles = value;
			}
		}

		// Token: 0x040014D0 RID: 5328
		private bool _routeExistingFiles = true;
	}
}
