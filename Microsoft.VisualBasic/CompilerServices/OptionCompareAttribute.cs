using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Specifies that the current Option Compare setting should be passed as the default value for an argument. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000061 RID: 97
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class OptionCompareAttribute : Attribute
	{
	}
}
