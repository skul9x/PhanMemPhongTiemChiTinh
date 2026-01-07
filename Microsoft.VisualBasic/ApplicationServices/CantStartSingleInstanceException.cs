using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               This exception is thrown when a subsequent instance of a single-instance application is unable to connect to the first application instance.
	///           </summary>
	// Token: 0x02000013 RID: 19
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Serializable]
	public class CantStartSingleInstanceException : Exception
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.CantStartSingleInstanceException" /> class.
		///           </summary>
		// Token: 0x0600004C RID: 76 RVA: 0x000028B8 File Offset: 0x000018B8
		public CantStartSingleInstanceException() : base(Utils.GetResourceString("AppModel_SingleInstanceCantConnect"))
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.CantStartSingleInstanceException" /> class with a specified error message.
		///           </summary>
		/// <param name="message">
		///               A message that describes the error.
		///           </param>
		// Token: 0x0600004D RID: 77 RVA: 0x000028CC File Offset: 0x000018CC
		public CantStartSingleInstanceException(string message) : base(message)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.CantStartSingleInstanceException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.
		///           </summary>
		/// <param name="message">
		///               A <see cref="T:System.String" /> object describing the error.
		///           </param>
		/// <param name="inner">
		///               The <see cref="T:System.Exception" /> object that is the cause of the current exception. If the <see cref="P:System.Exception.InnerException" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a Catch block that handles the inner exception.
		///           </param>
		// Token: 0x0600004E RID: 78 RVA: 0x000028D8 File Offset: 0x000018D8
		public CantStartSingleInstanceException(string message, Exception inner) : base(message, inner)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.CantStartSingleInstanceException" /> class with serialized data.
		///           </summary>
		/// <param name="info">
		///               The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.
		///           </param>
		/// <param name="context">
		///               The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.
		///           </param>
		// Token: 0x0600004F RID: 79 RVA: 0x000028E4 File Offset: 0x000018E4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected CantStartSingleInstanceException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
