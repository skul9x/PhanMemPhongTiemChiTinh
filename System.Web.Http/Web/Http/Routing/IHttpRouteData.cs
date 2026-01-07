using System;
using System.Collections.Generic;

namespace System.Web.Http.Routing
{
	/// <summary>Provides information about a route.</summary>
	// Token: 0x02000070 RID: 112
	public interface IHttpRouteData
	{
		/// <summary>Gets the object that represents the route.</summary>
		/// <returns>The object that represents the route.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600025C RID: 604
		IHttpRoute Route { get; }

		/// <summary>Gets a collection of URL parameter values and default values for the route.</summary>
		/// <returns>The values that are parsed from the URL and from default values.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600025D RID: 605
		IDictionary<string, object> Values { get; }
	}
}
