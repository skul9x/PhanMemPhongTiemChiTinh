using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               When applied to a class, the compiler implicitly calls a component-initializing method from the default synthetic constructor.
	///           </summary>
	// Token: 0x02000062 RID: 98
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class DesignerGeneratedAttribute : Attribute
	{
	}
}
