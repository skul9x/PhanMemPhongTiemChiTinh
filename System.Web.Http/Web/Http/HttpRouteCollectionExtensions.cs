using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Web.Http.Routing;

namespace System.Web.Http
{
	/// <summary> Extension methods for <see cref="T:System.Web.Http.HttpRouteCollection" /></summary>
	// Token: 0x0200006C RID: 108
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpRouteCollectionExtensions
	{
		/// <summary>Maps the specified route template.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		// Token: 0x0600024D RID: 589 RVA: 0x00009D1C File Offset: 0x00007F1C
		public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate)
		{
			object defaults = null;
			object constraints = null;
			HttpMessageHandler handler = null;
			return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, handler);
		}

		/// <summary>Maps the specified route template and sets default route values.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		// Token: 0x0600024E RID: 590 RVA: 0x00009D3C File Offset: 0x00007F3C
		public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate, object defaults)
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
		/// <param name="constraints">A set of expressions that constrain the values for routeTemplate.</param>
		// Token: 0x0600024F RID: 591 RVA: 0x00009D58 File Offset: 0x00007F58
		public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate, object defaults, object constraints)
		{
			HttpMessageHandler handler = null;
			return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, handler);
		}

		/// <summary> Maps the specified route template and sets default route values, constraints, and end-point message handler. </summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that constrain the values for routeTemplate.</param>
		/// <param name="handler">The handler to which the request will be dispatched.</param>
		// Token: 0x06000250 RID: 592 RVA: 0x00009D74 File Offset: 0x00007F74
		public static IHttpRoute MapHttpRoute(this HttpRouteCollection routes, string name, string routeTemplate, object defaults, object constraints, HttpMessageHandler handler)
		{
			if (routes == null)
			{
				throw Error.ArgumentNull("routes");
			}
			HttpRouteValueDictionary defaults2 = new HttpRouteValueDictionary(defaults);
			HttpRouteValueDictionary constraints2 = new HttpRouteValueDictionary(constraints);
			IDictionary<string, object> dataTokens = null;
			IHttpRoute httpRoute = routes.CreateRoute(routeTemplate, defaults2, constraints2, dataTokens, handler);
			routes.Add(name, httpRoute);
			return httpRoute;
		}
	}
}
