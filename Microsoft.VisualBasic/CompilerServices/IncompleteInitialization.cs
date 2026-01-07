using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               The Visual Basic compiler uses this class during static local initialization; it is not meant to be called directly from your code. An exception of this type is thrown if a static local variable fails to initialize.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000A9 RID: 169
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Serializable]
	public sealed class IncompleteInitialization : Exception
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x0002E34C File Offset: 0x0002D34C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		private IncompleteInitialization(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.CompilerServices.IncompleteInitialization" /> class.
		///           </summary>
		/// <param name="message">
		///               A string representing the message to be sent.
		///           </param>
		// Token: 0x06000597 RID: 1431 RVA: 0x0002E358 File Offset: 0x0002D358
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public IncompleteInitialization(string message) : base(message)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.CompilerServices.IncompleteInitialization" /> class.
		///           </summary>
		/// <param name="message">
		///               A string representing the message to be sent.
		///           </param>
		/// <param name="innerException">
		///               An <see cref="T:System.Exception" /> object.
		///           </param>
		// Token: 0x06000598 RID: 1432 RVA: 0x0002E364 File Offset: 0x0002D364
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public IncompleteInitialization(string message, Exception innerException) : base(message, innerException)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.CompilerServices.IncompleteInitialization" /> class.
		///           </summary>
		// Token: 0x06000599 RID: 1433 RVA: 0x0002E370 File Offset: 0x0002D370
		public IncompleteInitialization()
		{
		}
	}
}
