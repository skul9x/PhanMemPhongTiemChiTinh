using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Provides information about an action method, such as its name, controller, parameters, attributes, and filters.</summary>
	// Token: 0x02000062 RID: 98
	public class ActionDescriptorFilterProvider : IFilterProvider
	{
		/// <summary>Returns the filters that are associated with this action method.</summary>
		/// <returns>The filters that are associated with this action method.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x0600022D RID: 557 RVA: 0x00009848 File Offset: 0x00007A48
		public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			IEnumerable<FilterInfo> first = from instance in actionDescriptor.ControllerDescriptor.GetFilters()
			select new FilterInfo(instance, FilterScope.Controller);
			IEnumerable<FilterInfo> second = from instance in actionDescriptor.GetFilters()
			select new FilterInfo(instance, FilterScope.Action);
			return first.Concat(second);
		}
	}
}
