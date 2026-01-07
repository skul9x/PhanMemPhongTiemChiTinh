using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>Represents a value provider for route data that is contained in an object that implements the IDictionary(Of TKey, TValue) interface.</summary>
	// Token: 0x02000115 RID: 277
	public class RouteDataValueProvider : NameValuePairsValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.RouteDataValueProvider" /> class.</summary>
		/// <param name="actionContext">An object that contain information about the HTTP request.</param>
		/// <param name="culture">An object that contains information about the target culture.</param>
		// Token: 0x060006CE RID: 1742 RVA: 0x00018ECC File Offset: 0x000170CC
		public RouteDataValueProvider(HttpActionContext actionContext, CultureInfo culture) : base(() => RouteDataValueProvider.GetRoutes(actionContext.ControllerContext.RouteData), culture)
		{
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000190B8 File Offset: 0x000172B8
		internal static IEnumerable<KeyValuePair<string, string>> GetRoutes(IHttpRouteData routeData)
		{
			foreach (KeyValuePair<string, object> pair in routeData.Values)
			{
				KeyValuePair<string, object> keyValuePair = pair;
				string key = keyValuePair.Key;
				KeyValuePair<string, object> keyValuePair2 = pair;
				yield return new KeyValuePair<string, string>(key, keyValuePair2.Value.ToString());
			}
			yield break;
		}
	}
}
