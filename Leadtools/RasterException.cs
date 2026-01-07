using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Leadtools
{
	/// <summary>The exception that is thrown when a LEADTOOLS error occurs. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.RasterException" /> class defines a <see cref="P:Leadtools.RasterException.Code" /> property that you can examine to determine what caused the error.</para>
	///   <para>Default messages are implemented for each <see cref="P:Leadtools.RasterException.Code" />, you can get the message through the <see cref="M:Leadtools.RasterException.GetCodeMessage(Leadtools.RasterExceptionCode)" /> method.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">        Public Sub Example()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    ' Prompt the user for an image
	///    Dim dlg As OpenFileDialog = New OpenFileDialog()
	///    dlg.Filter = "All Files|*.*"
	///    If dlg.ShowDialog() = DialogResult.OK Then
	///       ' Try to load this image
	///       Try
	///          Dim img As RasterImage = codecs.Load(dlg.FileName)
	///          MessageBox.Show(String.Format("Image in file {0} is loaded", dlg.FileName))
	///          img.Dispose()
	///       Catch ex As RasterException
	///          ' See if LEADTOOLS could not recognize this image format
	///          If ex.Code = RasterExceptionCode.FileFormat Then
	///             MessageBox.Show(String.Format("File {0} does not contain an image format recognizable by LEADTOOLS", dlg.FileName))
	///          Else
	///             ' Other LEADTOOLS error (file might be corrupted, read error, etc)
	///             MessageBox.Show(String.Format("Could not load the file {0}.{1}Leadtools code: {2}{1}Message: {3}", dlg.FileName, Environment.NewLine, ex.Code, ex.Message))
	///          End If
	///       Catch ex As Exception
	///          ' Other errors
	///          MessageBox.Show(String.Format("Could not load the file {0}.{1}{2}", dlg.FileName, Environment.NewLine, ex.Message))
	///       End Try
	///    End If
	/// End Sub</code>
	///   <code lang="CS">      public void Example()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    // Prompt the user for an image
	///    OpenFileDialog dlg = new OpenFileDialog();
	///    dlg.Filter = "All Files|*.*";
	///    if(dlg.ShowDialog() == DialogResult.OK)
	///    {
	///       // Try to load this image
	///       try
	///       {
	///          RasterImage img = codecs.Load(dlg.FileName);
	///          MessageBox.Show(string.Format("Image in file {0} is loaded", dlg.FileName));
	///          img.Dispose();
	///       }
	///       catch(RasterException ex)
	///       {
	///          // See if LEADTOOLS could not recognize this image format
	///          if(ex.Code == RasterExceptionCode.FileFormat)
	///             MessageBox.Show(string.Format("File {0} does not contain an image format recognizable by LEADTOOLS", dlg.FileName));
	///          else
	///          {
	///             // Other LEADTOOLS error (file might be corrupted, read error, etc)
	///             MessageBox.Show(string.Format("Could not load the file {0}.{1}Leadtools code: {2}{1}Message: {3}", dlg.FileName, Environment.NewLine, ex.Code, ex.Message));
	///          }
	///       }
	///       catch(Exception ex)
	///       {
	///          // Other errors
	///          MessageBox.Show(string.Format("Could not load the file {0}.{1}{2}", dlg.FileName, Environment.NewLine, ex.Message));
	///       }
	///    }
	/// }</code>
	///   <code lang="SilverlightCSharp">      public void Example()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///    // Prompt the user for an image
	///    OpenFileDialog dlg = new OpenFileDialog();
	///    dlg.Filter = "All Files|*.*";
	///    if(dlg.ShowDialog() == true)
	///    {
	///       // Try to load this image
	///       try
	///       {
	///          using (FileStream fs = dlg.File.OpenRead())
	///          {
	///             RasterImage img = codecs.Load(fs);
	///             MessageBox.Show(string.Format("Image in file {0} is loaded", dlg.File.FullName));
	///             img.Dispose();
	///          }
	///       }
	///       catch(RasterException ex)
	///       {
	///          // See if LEADTOOLS could not recognize this image format
	///          if(ex.Code == RasterExceptionCode.FileFormat)
	///             MessageBox.Show(string.Format("File {0} does not contain an image format recognizable by LEADTOOLS", dlg.File.FullName));
	///          else
	///          {
	///             // Other LEADTOOLS error (file might be corrupted, read error, etc)
	///             MessageBox.Show(string.Format("Could not load the file {0}.{1}Leadtools code: {2}{1}Message: {3}", dlg.File.FullName, Environment.NewLine, ex.Code, ex.Message));
	///          }
	///       }
	///       catch(Exception ex)
	///       {
	///          // Other errors
	///          MessageBox.Show(string.Format("Could not load the file {0}.{1}{2}", dlg.File.FullName, Environment.NewLine, ex.Message));
	///       }
	///    }
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub Example()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///    ' Prompt the user for an image
	///    Dim dlg As OpenFileDialog = New OpenFileDialog()
	///    dlg.Filter = "All Files|*.*"
	///    If dlg.ShowDialog() = True Then
	///       ' Try to load this image
	///       Try
	///          Using fs As FileStream = dlg.File.OpenRead()
	///             Dim img As RasterImage = codecs.Load(fs)
	///             MessageBox.Show(String.Format("Image in file {0} is loaded", dlg.File.FullName))
	///             img.Dispose()
	///          End Using
	///       Catch ex As RasterException
	///          ' See if LEADTOOLS could not recognize this image format
	///          If ex.Code = RasterExceptionCode.FileFormat Then
	///             MessageBox.Show(String.Format("File {0} does not contain an image format recognizable by LEADTOOLS", dlg.File.FullName))
	///          Else
	///             ' Other LEADTOOLS error (file might be corrupted, read error, etc)
	///             MessageBox.Show(String.Format("Could not load the file {0}.{1}Leadtools code: {2}{1}Message: {3}", dlg.File.FullName, Environment.NewLine, ex.Code, ex.Message))
	///          End If
	///       Catch ex As Exception
	///          ' Other errors
	///          MessageBox.Show(String.Format("Could not load the file {0}.{1}{2}", dlg.File.FullName, Environment.NewLine, ex.Message))
	///       End Try
	///    End If
	/// End Sub</code>
	/// </example>
	// Token: 0x02000242 RID: 578
	[Serializable]
	public class RasterException : LeadtoolsException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterException" /> class with its <see cref="P:Leadtools.RasterException.Message" /> string set to the default message
		///       that corresponds to <paramref name="code" /> and its inner exception set to a null reference (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="code">An <see cref="T:Leadtools.RasterExceptionCode" /> that specifies what caused this exception.</param>
		/// <remarks>
		///       The <see cref="T:Leadtools.RasterException" /> class contains an internal list of messages that correspond to each <see cref="T:Leadtools.RasterExceptionCode" />
		///       value.  This constructor initializes the <see cref="P:Leadtools.RasterException.Message" /> property of the new instance with the corresponding string for <paramref name="code" />.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005ED RID: 1517 RVA: 0x00012B60 File Offset: 0x00011F60
		public RasterException(RasterExceptionCode code)
		{
			this.a = code;
			this.b = false;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterException" /> class with its <see cref="P:Leadtools.RasterException.Message" /> string set to <paramref name="message" />, its
		///       <see cref="P:Leadtools.RasterException.Code" /> set to <paramref name="code" /> and its inner exception set to a null reference (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of message is intended to be understood by humans.
		///       The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="code">An <see cref="T:Leadtools.RasterExceptionCode" /> that specifies what caused this exception.</param>
		/// <remarks>
		///       The constructor initializes the <see cref="P:Leadtools.RasterException.Message" /> property of the new instance using <paramref name="message" /> and the <see cref="P:Leadtools.RasterException.Code" />
		///       property of the new instance using <paramref name="code" />.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005EE RID: 1518 RVA: 0x00012B3C File Offset: 0x00011F3C
		public RasterException(string message, RasterExceptionCode code) : base(message)
		{
			this.a = code;
			this.b = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterException" /> class with a specified error message, its <see cref="P:Leadtools.RasterException.Code" /> set to 
		///       <see cref="T:Leadtools.RasterExceptionCode">RasterExceptionCode.Success</see> and a reference to the inner exception that is the cause of this exception. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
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
		// Token: 0x060005EF RID: 1519 RVA: 0x00012B18 File Offset: 0x00011F18
		public RasterException(string message, Exception inner) : base(message, inner)
		{
			this.a = RasterExceptionCode.Success;
			this.b = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterException" /> class with its <see cref="P:Leadtools.RasterException.Message" /> string set to <paramref name="message" />, its
		///       <see cref="P:Leadtools.RasterException.Code" /> set to <see cref="T:Leadtools.RasterExceptionCode">RasterExceptionCode.Success</see> and its inner exception set to a null reference
		///       (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of message is intended to be understood by humans.
		///       The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <remarks>
		///       The constructor initializes the <see cref="P:Leadtools.RasterException.Message" /> property of the new instance using <paramref name="message" />.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005F0 RID: 1520 RVA: 0x00012AF4 File Offset: 0x00011EF4
		public RasterException(string message) : base(message)
		{
			this.a = RasterExceptionCode.Success;
			this.b = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterException" /> class with its <see cref="P:Leadtools.RasterException.Message" /> string set to the empty string (""),
		///       its <see cref="P:Leadtools.RasterException.Code" /> set to <see cref="T:Leadtools.RasterExceptionCode">RasterExceptionCode.Success</see> and its inner exception set to a null reference
		///       (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060005F1 RID: 1521 RVA: 0x00012AD0 File Offset: 0x00011ED0
		public RasterException()
		{
			this.a = RasterExceptionCode.Success;
			this.b = false;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterException" /> class with the specified serialization and context information. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="info">The data for serializing or de-serializing the object.</param>
		/// <param name="context">The source and destination for the object.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060005F2 RID: 1522 RVA: 0x00012A3C File Offset: 0x00011E3C
		protected RasterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.a = (RasterExceptionCode)info.GetInt32("RasterExceptionCode");
			this.b = info.GetBoolean("RasterExceptionUserMessage");
		}

		/// <summary>When overridden in a derived class, sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <remarks>
		///   <see cref="M:Leadtools.RasterException.GetObjectData(System.Runtime.Serialization.SerializationInfo,System.Runtime.Serialization.StreamingContext)" /> sets a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with all the exception object data targeted for serialization. During
		///       de-serialization, the exception is reconstituted from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> transmitted over the stream.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005F3 RID: 1523 RVA: 0x00012A84 File Offset: 0x00011E84
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("RasterExceptionCode", this.a);
			info.AddValue("RasterExceptionUserMessage", this.b);
		}

		/// <summary>Gets or sets the code that caused this exception. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterExceptionCode" /> value that specifies what caused this exception.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterException" /></example>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x000037D8 File Offset: 0x00002BD8
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x000037EC File Offset: 0x00002BEC
		public RasterExceptionCode Code
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets a message that describes the current exception. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The error message that explains the reason for the exception, or an empty string("").</value>
		/// <remarks>
		///   <para>Overrides <see cref="P:System.Exception.Message" />.</para>
		///   <para>If this <see cref="T:Leadtools.RasterException" /> instance was initialized with a specific <see cref="P:Leadtools.RasterException.Code" /> but no specific message,
		///       then this property will return the default error string that corresponds to <see cref="P:Leadtools.RasterException.Code" />.</para>
		///   <para>You can get the error string that corresponds to any <see cref="P:Leadtools.RasterException.Code" /> through the <see cref="M:Leadtools.RasterException.GetCodeMessage(Leadtools.RasterExceptionCode)" /> method.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterException" /></example>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00012B84 File Offset: 0x00011F84
		public override string Message
		{
			get
			{
				if (this.b)
				{
					return base.Message;
				}
				return RasterException.GetCodeMessage(this.a);
			}
		}

		/// <summary>Gets the error string that corresponds to a specific <see cref="T:Leadtools.RasterExceptionCode">RasterExceptionCode</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="code">A <see cref="T:Leadtools.RasterExceptionCode" /> value to get the string message for.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the current message for <paramref name="code" /></returns>
		/// <remarks>
		///       By default, <see cref="T:Leadtools.RasterException" /> has a string message for each <see cref="T:Leadtools.RasterExceptionCode" />.  You can get this message by
		///       calling this method.
		///       </remarks>
		/// <noexample />
		// Token: 0x060005F7 RID: 1527 RVA: 0x00012BAC File Offset: 0x00011FAC
		public static string GetCodeMessage(RasterExceptionCode code)
		{
			int num = 0;
			if (0 < RasterExceptionMessages.Messages.Length)
			{
				while (RasterExceptionMessages.Messages[num].Code != code)
				{
					num++;
					if (num >= RasterExceptionMessages.Messages.Length)
					{
						goto IL_3E;
					}
				}
				return RasterExceptionMessages.Messages[num].Message;
			}
			IL_3E:
			return ((RasterExceptionCode)code).ToString();
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00012C10 File Offset: 0x00012010
		internal static void CheckErrorCode(int code)
		{
			if (code < 1)
			{
				throw new RasterException((RasterExceptionCode)code);
			}
		}

		// Token: 0x040007B9 RID: 1977
		private RasterExceptionCode a;

		// Token: 0x040007BA RID: 1978
		private bool b;
	}
}
