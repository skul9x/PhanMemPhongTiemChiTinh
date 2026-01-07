using System;
using System.Collections.Generic;

namespace System.Web.Http.Controllers
{
	/// <summary> Represents a container for services that can be specific to a controller.  This shadows the services from its parent <see cref="T:System.Web.Http.Controllers.ServicesContainer" />. A controller can either set a service here, or fall through  to the more global set of services.  </summary>
	// Token: 0x0200009D RID: 157
	public class ControllerServices : ServicesContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.ControllerServices" /> class.</summary>
		/// <param name="parent">The parent services container.</param>
		// Token: 0x06000381 RID: 897 RVA: 0x0000E0A1 File Offset: 0x0000C2A1
		public ControllerServices(ServicesContainer parent)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			this._parent = parent;
		}

		/// <summary>Queries whether a service type is single-instance.</summary>
		/// <returns>true if the service type has at most one instance, or false if the service type supports multiple instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000382 RID: 898 RVA: 0x0000E0BE File Offset: 0x0000C2BE
		public override bool IsSingleService(Type serviceType)
		{
			return this._parent.IsSingleService(serviceType);
		}

		/// <summary>Gets a service of the specified type.</summary>
		/// <returns>The first instance of the service, or null if the service is not found.</returns>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x06000383 RID: 899 RVA: 0x0000E0CC File Offset: 0x0000C2CC
		public override object GetService(Type serviceType)
		{
			object result;
			if (this._overrideSingle != null && this._overrideSingle.TryGetValue(serviceType, out result))
			{
				return result;
			}
			return this._parent.GetService(serviceType);
		}

		/// <summary>Gets the list of service objects for a given service type.</summary>
		/// <returns>The list of service objects of the specified type, or an empty list if the service is not found.</returns>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x06000384 RID: 900 RVA: 0x0000E100 File Offset: 0x0000C300
		public override IEnumerable<object> GetServices(Type serviceType)
		{
			List<object> result;
			if (this._overrideMulti != null && this._overrideMulti.TryGetValue(serviceType, out result))
			{
				return result;
			}
			return this._parent.GetServices(serviceType);
		}

		/// <summary>Replaces a single-instance service object.</summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service object that replaces the previous instance.</param>
		// Token: 0x06000385 RID: 901 RVA: 0x0000E133 File Offset: 0x0000C333
		protected override void ReplaceSingle(Type serviceType, object service)
		{
			if (this._overrideSingle == null)
			{
				this._overrideSingle = new Dictionary<Type, object>();
			}
			this._overrideSingle[serviceType] = service;
		}

		/// <summary>Removes a single-instance service from the default services.</summary>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x06000386 RID: 902 RVA: 0x0000E155 File Offset: 0x0000C355
		protected override void ClearSingle(Type serviceType)
		{
			if (this._overrideSingle == null)
			{
				return;
			}
			this._overrideSingle.Remove(serviceType);
		}

		/// <summary>Gets the list of service objects for a given service type, and validates the service type.</summary>
		/// <returns>The list of service objects of the specified type.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000387 RID: 903 RVA: 0x0000E170 File Offset: 0x0000C370
		protected override List<object> GetServiceInstances(Type serviceType)
		{
			if (this._overrideMulti == null)
			{
				this._overrideMulti = new Dictionary<Type, List<object>>();
			}
			List<object> list;
			if (!this._overrideMulti.TryGetValue(serviceType, out list))
			{
				list = new List<object>(this._parent.GetServices(serviceType));
				this._overrideMulti[serviceType] = list;
			}
			return list;
		}

		// Token: 0x040000FE RID: 254
		private Dictionary<Type, object> _overrideSingle;

		// Token: 0x040000FF RID: 255
		private Dictionary<Type, List<object>> _overrideMulti;

		// Token: 0x04000100 RID: 256
		private readonly ServicesContainer _parent;
	}
}
