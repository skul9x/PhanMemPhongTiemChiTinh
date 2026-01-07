using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Represents the configuration filter provider.</summary>
	// Token: 0x02000066 RID: 102
	public class ConfigurationFilterProvider : IFilterProvider
	{
		/// <summary>Returns the filters that are associated with this configuration method.</summary>
		/// <returns>The filters that are associated with this configuration method.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x0600023A RID: 570 RVA: 0x00009966 File Offset: 0x00007B66
		public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			return configuration.Filters;
		}
	}
}
