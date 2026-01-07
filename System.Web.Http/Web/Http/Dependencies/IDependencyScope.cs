using System;
using System.Collections.Generic;

namespace System.Web.Http.Dependencies
{
	/// <summary>Represents an interface for the range of the dependencies.</summary>
	// Token: 0x0200001F RID: 31
	public interface IDependencyScope : IDisposable
	{
		/// <summary>Retrieves a service from the scope.</summary>
		/// <returns>The retrieved service.</returns>
		/// <param name="serviceType">The service to be retrieved.</param>
		// Token: 0x060000AA RID: 170
		object GetService(Type serviceType);

		/// <summary>Retrieves a collection of services from the scope.</summary>
		/// <returns>The retrieved collection of services.</returns>
		/// <param name="serviceType">The collection of services to be retrieved.</param>
		// Token: 0x060000AB RID: 171
		IEnumerable<object> GetServices(Type serviceType);
	}
}
