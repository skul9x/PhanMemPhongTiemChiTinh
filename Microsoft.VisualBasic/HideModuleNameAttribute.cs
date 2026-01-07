using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The HideModuleNameAttribute attribute, when applied to a module, allows the module members to be accessed using only the qualification needed for the module.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200005D RID: 93
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class HideModuleNameAttribute : Attribute
	{
	}
}
