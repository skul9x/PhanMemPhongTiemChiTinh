using System;
using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing
{
	/// <summary>
	///   <see cref="T:System.Web.Http.Routing.IHttpRoute" /> defines the interface for a route expressing how to map an incoming <see cref="T:System.Net.Http.HttpRequestMessage" /> to a particular controller and action. </summary>
	// Token: 0x02000071 RID: 113
	public interface IHttpRoute
	{
		/// <summary> Gets the route template describing the URI pattern to match against.  </summary>
		/// <returns>The route template.</returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600025E RID: 606
		string RouteTemplate { get; }

		/// <summary> Gets the default values for route parameters if not provided by the incoming <see cref="T:System.Net.Http.HttpRequestMessage" />. </summary>
		/// <returns>The default values for route parameters.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600025F RID: 607
		IDictionary<string, object> Defaults { get; }

		/// <summary> Gets the constraints for the route parameters. </summary>
		/// <returns>The constraints for the route parameters.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000260 RID: 608
		IDictionary<string, object> Constraints { get; }

		/// <summary> Gets any additional data tokens not used directly to determine whether a route matches an incoming <see cref="T:System.Net.Http.HttpRequestMessage" />. </summary>
		/// <returns>The additional data tokens.</returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000261 RID: 609
		IDictionary<string, object> DataTokens { get; }

		/// <summary>Gets the message handler that will be the recipient of the request.</summary>
		/// <returns>The message handler.</returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000262 RID: 610
		HttpMessageHandler Handler { get; }

		/// <summary> Determine whether this route is a match for the incoming request by looking up the &lt;see cref="!:IRouteData" /&gt; for the route. </summary>
		/// <returns>The &lt;see cref="!:RouteData" /&gt; for a route if matches; otherwise null.</returns>
		/// <param name="virtualPathRoot">The virtual path root.</param>
		/// <param name="request">The request.</param>
		// Token: 0x06000263 RID: 611
		IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request);

		/// <summary>Gets a virtual path data based on the route and the values provided.</summary>
		/// <returns>The virtual path data.</returns>
		/// <param name="request">The request message.</param>
		/// <param name="values">The values.</param>
		// Token: 0x06000264 RID: 612
		IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values);
	}
}
