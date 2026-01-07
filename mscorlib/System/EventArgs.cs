using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>
	///   <see cref="T:System.EventArgs" /> is the base class for classes containing event data. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000DF RID: 223
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.EventArgs" /> class.</summary>
		// Token: 0x06000E73 RID: 3699 RVA: 0x0002CC3F File Offset: 0x0002AE3F
		[__DynamicallyInvokable]
		public EventArgs()
		{
		}

		/// <summary>Represents an event with no event data.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400057C RID: 1404
		[__DynamicallyInvokable]
		public static readonly EventArgs Empty = new EventArgs();
	}
}
