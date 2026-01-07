using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class provides attributes that are applied to the standard module construct when it is emitted to Intermediate Language (IL). It is not intended to be called directly from your code.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200005F RID: 95
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class StandardModuleAttribute : Attribute
	{
	}
}
