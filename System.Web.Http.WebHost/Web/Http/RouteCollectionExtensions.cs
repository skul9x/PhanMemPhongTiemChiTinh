using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Web.Http.Routing;
using System.Web.Http.WebHost.Routing;
using System.Web.Routing;

namespace System.Web.Http
{
	/// <summary> Extension methods for <see cref="T:System.Web.Routing.RouteCollection" /></summary>
	// Token: 0x02000024 RID: 36
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class RouteCollectionExtensions
	{
		/// <summary>Maps the specified route template.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		// Token: 0x060000FD RID: 253 RVA: 0x00005D94 File Offset: 0x00003F94
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate)
		{
			object defaults = null;
			object constraints = null;
			HttpMessageHandler handler = null;
			return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, handler);
		}

		/// <summary>Maps the specified route template and sets default route.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		// Token: 0x060000FE RID: 254 RVA: 0x00005DB4 File Offset: 0x00003FB4
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate, object defaults)
		{
			object constraints = null;
			HttpMessageHandler handler = null;
			return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, handler);
		}

		/// <summary>Maps the specified route template and sets default route values and constraints.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that specify values for routeTemplate.</param>
		// Token: 0x060000FF RID: 255 RVA: 0x00005DD0 File Offset: 0x00003FD0
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate, object defaults, object constraints)
		{
			HttpMessageHandler handler = null;
			return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, handler);
		}

		/// <summary>Maps the specified route template and sets default route values, constraints,  and end-point message handler.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that specify values for routeTemplate.</param>
		/// <param name="handler">The handler to which the request will be dispatched.</param>
		// Token: 0x06000100 RID: 256 RVA: 0x00005DEC File Offset: 0x00003FEC
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate, object defaults, object constraints, HttpMessageHandler handler)
		{
			if (routes == null)
			{
				throw Error.ArgumentNull("routes");
			}
			HttpRouteValueDictionary defaults2 = new HttpRouteValueDictionary(defaults);
			HttpRouteValueDictionary constraints2 = new HttpRouteValueDictionary(constraints);
			HttpRouteCollection routes2 = GlobalConfiguration.Configuration.Routes;
			IDictionary<string, object> dataTokens = null;
			HostedHttpRoute hostedHttpRoute = (HostedHttpRoute)routes2.CreateRoute(routeTemplate, defaults2, constraints2, dataTokens, handler);
			Route originalRoute = hostedHttpRoute.OriginalRoute;
			routes.Add(name, originalRoute);
			return originalRoute;
		}
	}
}
