using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               The exception that is thrown when the <see cref="M:Microsoft.VisualBasic.FileIO.TextFieldParser.ReadFields" /> method cannot parse a row using the specified format.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class MalformedLineException : Exception
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> class.
		///           </summary>
		// Token: 0x06000215 RID: 533 RVA: 0x0000A8D8 File Offset: 0x000098D8
		public MalformedLineException()
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> class with a specified error message and a line number.
		///           </summary>
		/// <param name="message">
		///               The message for the exception.
		///           </param>
		/// <param name="lineNumber">
		///               The line number of the malformed line.
		///           </param>
		// Token: 0x06000216 RID: 534 RVA: 0x0000A8E0 File Offset: 0x000098E0
		public MalformedLineException(string message, long lineNumber) : base(message)
		{
			this.m_LineNumber = lineNumber;
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> class with a specified error message.
		///           </summary>
		/// <param name="message">
		///               A message that describes the error.
		///           </param>
		// Token: 0x06000217 RID: 535 RVA: 0x0000A8F0 File Offset: 0x000098F0
		public MalformedLineException(string message) : base(message)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> class with a specified error message, a line number, and a reference to the inner exception that is the cause of this exception.
		///           </summary>
		/// <param name="message">
		///               The message for the exception.
		///           </param>
		/// <param name="lineNumber">
		///               The line number of the malformed line.
		///           </param>
		/// <param name="innerException">
		///               The <see cref="T:System.Exception" /> that is the cause of the current exception. If the <see cref="P:System.Exception.InnerException" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception.
		///           </param>
		// Token: 0x06000218 RID: 536 RVA: 0x0000A8FC File Offset: 0x000098FC
		public MalformedLineException(string message, long lineNumber, Exception innerException) : base(message, innerException)
		{
			this.m_LineNumber = lineNumber;
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.
		///           </summary>
		/// <param name="message">
		///               A <see cref="T:System.String" /> describing the error.
		///           </param>
		/// <param name="innerException">
		///               The <see cref="T:System.Exception" /> object that is the cause of the current exception. If the <see cref="P:System.Exception.InnerException" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception.
		///           </param>
		// Token: 0x06000219 RID: 537 RVA: 0x0000A910 File Offset: 0x00009910
		public MalformedLineException(string message, Exception innerException) : base(message, innerException)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> class with serialized data.
		///           </summary>
		/// <param name="info">
		///               The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.
		///           </param>
		/// <param name="context">
		///               The <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains contextual information about the source or destination.
		///           </param>
		// Token: 0x0600021A RID: 538 RVA: 0x0000A91C File Offset: 0x0000991C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected MalformedLineException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			if (info != null)
			{
				this.m_LineNumber = (long)info.GetInt32("LineNumber");
			}
			else
			{
				this.m_LineNumber = -1L;
			}
		}

		/// <summary>
		///               Gets the line number of the malformed line.
		///           </summary>
		/// <returns>
		///               The line number of the malformed line.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000A948 File Offset: 0x00009948
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000A95C File Offset: 0x0000995C
		[EditorBrowsable(EditorBrowsableState.Always)]
		public long LineNumber
		{
			get
			{
				return this.m_LineNumber;
			}
			set
			{
				this.m_LineNumber = value;
			}
		}

		/// <summary>
		///               Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with information about the exception.
		///           </summary>
		/// <param name="info">
		///               The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.
		///           </param>
		/// <param name="context">
		///               The <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains contextual information about the source or destination.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="ControlEvidence, SerializationFormatter" />
		/// </PermissionSet>
		// Token: 0x0600021D RID: 541 RVA: 0x0000A968 File Offset: 0x00009968
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info != null)
			{
				info.AddValue("LineNumber", this.m_LineNumber, typeof(long));
			}
			base.GetObjectData(info, context);
		}

		/// <summary>
		///               Creates and returns a string representation of the current exception. 
		///           </summary>
		/// <returns>
		///               A string representation of the current exception.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600021E RID: 542 RVA: 0x0000A998 File Offset: 0x00009998
		public override string ToString()
		{
			return base.ToString() + " " + Utils.GetResourceString("TextFieldParser_MalformedExtraData", new string[]
			{
				this.LineNumber.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x04000148 RID: 328
		private long m_LineNumber;

		// Token: 0x04000149 RID: 329
		private const string LINE_NUMBER_PROPERTY = "LineNumber";
	}
}
