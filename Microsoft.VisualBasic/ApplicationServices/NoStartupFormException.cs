using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               This exception is thrown by the Visual Basic Application Model when the <see cref="P:Microsoft.VisualBasic.ApplicationServices.WindowsFormsApplicationBase.MainForm" /> property has not been set.
	///           </summary>
	// Token: 0x02000012 RID: 18
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Serializable]
	public class NoStartupFormException : Exception
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.NoStartupFormException" /> class.
		///           </summary>
		// Token: 0x06000048 RID: 72 RVA: 0x00002880 File Offset: 0x00001880
		public NoStartupFormException() : base(Utils.GetResourceString("AppModel_NoStartupForm"))
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.NoStartupFormException" /> class with a specified error message.
		///           </summary>
		/// <param name="message">
		///               A message that describes the error.
		///           </param>
		// Token: 0x06000049 RID: 73 RVA: 0x00002894 File Offset: 0x00001894
		public NoStartupFormException(string message) : base(message)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.NoStartupFormException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.
		///           </summary>
		/// <param name="message">
		///               A <see cref="T:System.String" /> object describing the error.
		///           </param>
		/// <param name="inner">
		///               The <see cref="T:System.Exception" /> object that is the cause of the current exception. If the <see cref="P:System.Exception.InnerException" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception.
		///           </param>
		// Token: 0x0600004A RID: 74 RVA: 0x000028A0 File Offset: 0x000018A0
		public NoStartupFormException(string message, Exception inner) : base(message, inner)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.NoStartupFormException" /> class with serialized data.
		///           </summary>
		/// <param name="info">
		///               The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.
		///           </param>
		/// <param name="context">
		///               The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.
		///           </param>
		// Token: 0x0600004B RID: 75 RVA: 0x000028AC File Offset: 0x000018AC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected NoStartupFormException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
