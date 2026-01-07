using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               The Visual Basic compiler uses this class internally when initializing static local members; it is not meant to be called directly from your code.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000A8 RID: 168
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Serializable]
	public sealed class StaticLocalInitFlag
	{
		/// <summary>
		///               Returns the state of the static local member's initialization flag (initialized or not).
		///           </summary>
		// Token: 0x04000449 RID: 1097
		public short State;
	}
}
