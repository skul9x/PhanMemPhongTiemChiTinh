using System;

namespace System.Web.Http.Dependencies
{
	/// <summary>Represents a dependency injection container.</summary>
	// Token: 0x0200008B RID: 139
	public interface IDependencyResolver : IDependencyScope, IDisposable
	{
		/// <summary> Starts a resolution scope. </summary>
		/// <returns>The dependency scope.</returns>
		// Token: 0x060002F6 RID: 758
		IDependencyScope BeginScope();
	}
}
