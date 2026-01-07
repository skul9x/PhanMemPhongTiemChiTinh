using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               The exception thrown for internal Visual Basic compiler errors. 
	///           </summary>
	// Token: 0x02000074 RID: 116
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Serializable]
	public sealed class InternalErrorException : Exception
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x00016190 File Offset: 0x00015190
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		private InternalErrorException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.CompilerServices.InternalErrorException" /> class, specifying an error message. 
		///           </summary>
		/// <param name="message">
		///               The message that describes the error.
		///           </param>
		// Token: 0x060003AA RID: 938 RVA: 0x0001619C File Offset: 0x0001519C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public InternalErrorException(string message) : base(message)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.CompilerServices.InternalErrorException" /> class, specifying an error message and an inner exception.
		///           </summary>
		/// <param name="message">
		///               The message that describes the error.
		///           </param>
		/// <param name="innerException">
		///               The exception that is the cause of the current internal exception.
		///           </param>
		// Token: 0x060003AB RID: 939 RVA: 0x000161A8 File Offset: 0x000151A8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public InternalErrorException(string message, Exception innerException) : base(message, innerException)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.CompilerServices.InternalErrorException" /> class. 
		///           </summary>
		// Token: 0x060003AC RID: 940 RVA: 0x000161B4 File Offset: 0x000151B4
		public InternalErrorException() : base(Utils.GetResourceString("InternalError"))
		{
		}
	}
}
