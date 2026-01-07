using System;
using System.Runtime.Serialization;

namespace Leadtools
{
	/// <summary>Base class for all exception classes thrown by LEADTOOLS. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       The <see cref="T:Leadtools.LeadtoolsException" /> is an abstract class that provide common functionality for all the exception classes used in LEADTOOLS
	///       such as <see cref="T:Leadtools.RasterException" />.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="T:Leadtools.RasterException" /></example>
	// Token: 0x02000241 RID: 577
	[Serializable]
	public abstract class LeadtoolsException : Exception, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.LeadtoolsException" /> class with a specified error message and a reference to the inner
		///       exception that is the cause of this exception. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If the innerException parameter is not a null reference
		///       (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception.</param>
		/// <remarks>
		///       An exception that is thrown as a direct result of a previous exception should include a reference to the previous exception in the
		///       <see cref="P:System.Exception.InnerException" /> property. The InnerException property returns the same value that is passed into the constructor,
		///       or a null reference (Nothing in Visual Basic) if the InnerException property does not supply the inner exception value to the
		///       constructor.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005E9 RID: 1513 RVA: 0x000037C0 File Offset: 0x00002BC0
		protected LeadtoolsException(string message, Exception inner) : base(message, inner)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.LeadtoolsException" /> class with its <see cref="P:System.Exception.Message" /> string set to
		///       <paramref name="message" />, and its inner exception set to a null reference (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of message is intended to be understood by humans.
		///       The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <remarks>
		///       The constructor initializes the <see cref="P:System.Exception.Message" /> property of the new instance using <paramref name="message" />.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005EA RID: 1514 RVA: 0x000037AC File Offset: 0x00002BAC
		protected LeadtoolsException(string message) : base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.LeadtoolsException" /> class with its <see cref="P:System.Exception.Message" /> string set to the empty
		///       string ("") and its inner exception set to a null reference (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060005EB RID: 1515 RVA: 0x00003798 File Offset: 0x00002B98
		protected LeadtoolsException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.LeadtoolsException" /> class with the specified serialization and context information. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="info">The data for serializing or de-serializing the object.</param>
		/// <param name="context">The source and destination for the object.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060005EC RID: 1516 RVA: 0x00003780 File Offset: 0x00002B80
		protected LeadtoolsException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
