using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Provides filter information.</summary>
	// Token: 0x02000061 RID: 97
	public interface IFilterProvider
	{
		/// <summary>Returns an enumeration of filters.</summary>
		/// <returns>An enumeration of filters.</returns>
		/// <param name="configuration">The HTTP configuration.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x0600022C RID: 556
		IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor);
	}
}
