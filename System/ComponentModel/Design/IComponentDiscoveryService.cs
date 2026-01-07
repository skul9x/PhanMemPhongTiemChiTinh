using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	/// <summary>Enables enumeration of components at design time.</summary>
	// Token: 0x020005E2 RID: 1506
	public interface IComponentDiscoveryService
	{
		/// <summary>Gets the list of available component types.</summary>
		/// <returns>The list of available component types.</returns>
		/// <param name="designerHost">The designer host providing design-time services. Can be null.</param>
		/// <param name="baseType">The base type specifying the components to retrieve. Can be null.</param>
		// Token: 0x060037CF RID: 14287
		ICollection GetComponentTypes(IDesignerHost designerHost, Type baseType);
	}
}
