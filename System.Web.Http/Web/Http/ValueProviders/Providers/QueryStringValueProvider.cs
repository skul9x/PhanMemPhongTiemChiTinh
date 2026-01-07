using System;
using System.Globalization;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>Represents a value provider for query strings that are contained in a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object.</summary>
	// Token: 0x02000117 RID: 279
	public class QueryStringValueProvider : NameValuePairsValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.QueryStringValueProvider" /> class.</summary>
		/// <param name="actionContext">An object that encapsulates information about the current HTTP request.</param>
		/// <param name="culture">An object that contains information about the target culture.</param>
		// Token: 0x060006D2 RID: 1746 RVA: 0x00019150 File Offset: 0x00017350
		public QueryStringValueProvider(HttpActionContext actionContext, CultureInfo culture) : base(() => actionContext.ControllerContext.Request.GetQueryNameValuePairs(), culture)
		{
		}
	}
}
