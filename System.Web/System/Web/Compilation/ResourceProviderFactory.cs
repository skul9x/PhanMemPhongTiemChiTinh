using System;

namespace System.Web.Compilation
{
	/// <summary>Serves as the base class for classes that create resource providers.</summary>
	// Token: 0x02000859 RID: 2137
	public abstract class ResourceProviderFactory
	{
		/// <summary>When overridden in a derived class, creates a global resource provider. </summary>
		/// <returns>An <see cref="T:System.Web.Compilation.IResourceProvider" />.</returns>
		/// <param name="classKey">The name of the resource class.</param>
		// Token: 0x0600653A RID: 25914
		public abstract IResourceProvider CreateGlobalResourceProvider(string classKey);

		/// <summary>When overridden in a derived class, creates a local resource provider. </summary>
		/// <returns>An <see cref="T:System.Web.Compilation.IResourceProvider" />.</returns>
		/// <param name="virtualPath">The path to a resource file.</param>
		// Token: 0x0600653B RID: 25915
		public abstract IResourceProvider CreateLocalResourceProvider(string virtualPath);
	}
}
