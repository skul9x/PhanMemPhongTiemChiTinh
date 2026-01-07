using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools
{
	/// <summary>The <see cref="T:Leadtools.RasterSupport" /> class provides methods for setting a LEADTOOLS runtime license and unlocking support for optional LEADTOOLS features,
	///       such as LEADTOOLS Document/Medical capabilities. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       For more information, refer to <see cref="T:Leadtools.Topics.UnlockingSpecialLEADFeatures">Unlocking Special LEAD Features</see>.
	///       </remarks>
	/// <example>
	///   <para>This example will set a runtime license and check for Document support.  You must obtain the proper license and developer key from LEAD.</para>
	///   <code lang="VB">      Dim MY_LICENSE_FILE As String = "d:\temp\TestLic.lic"
	/// Dim MY_DEVELOPER_KEY As String = "xyz123abc"
	///
	///   Public Sub SetLicenseFileExample()
	///       RasterSupport.SetLicense(MY_LICENSE_FILE, MY_DEVELOPER_KEY)
	///       Dim isLocked As Boolean = RasterSupport.IsLocked(RasterSupportType.Document)
	///       If (isLocked) Then
	///           Console.WriteLine("Document support is locked")
	///       Else
	///           Console.WriteLine("Document support is unlocked")
	///       End If
	///   End Sub</code>
	///   <code lang="CS">      string MY_LICENSE_FILE = "d:\\temp\\TestLic.lic";
	/// string MY_DEVELOPER_KEY = "xyz123abc";
	///
	/// public void SetLicenseFileExample()
	/// {
	///    RasterSupport.SetLicense(MY_LICENSE_FILE, MY_DEVELOPER_KEY);
	///    bool isLocked = RasterSupport.IsLocked(RasterSupportType.Document);
	///    if(isLocked)
	///       Console.WriteLine("Document support is locked");
	///    else
	///       Console.WriteLine("Document support is unlocked");
	/// }</code>
	///   <code lang="SilverlightCSharp">      internal static Uri GetPackResourceUri(string resourcePath)
	/// {
	///    System.Reflection.Assembly a = System.Reflection.Assembly.GetCallingAssembly();
	///
	///    // Pull out the short name.
	///    string assemblyShortName = a.ToString().Split(',')[0];
	///
	///    string uriString = "/" + assemblyShortName + ";component/" + resourcePath;
	///    return new Uri(uriString, UriKind.Relative);
	/// }
	///
	/// [TestMethod]
	/// public void UnlockDocumentSupportExample()
	/// {
	///    //The license file should be added as a Resource to your project.
	///    System.Windows.Resources.StreamResourceInfo licenseInfo = Application.GetResourceStream(GetPackResourceUri("Resources/License.lic"));
	///    string developerKey = "Place Developer Key here";
	///    RasterSupport.SetLicense(licenseInfo.Stream, developerKey);
	///
	///    // Check if the support is locked now
	///    bool isLocked = RasterSupport.IsLocked(RasterSupportType.Document);
	///    if(isLocked)
	///       Console.WriteLine("Document support is locked");
	///    else
	///       Console.WriteLine("Document support is unlocked");
	/// }</code>
	///   <code lang="SilverlightVB">     Friend Shared Function GetPackResourceUri(ByVal resourcePath As String) As Uri
	///  Dim a As System.Reflection.Assembly = System.Reflection.Assembly.GetCallingAssembly()
	///
	///  ' Pull out the short name.
	///  Dim assemblyShortName As String = a.ToString().Split(","c)(0)
	///
	///  Dim uriString As String = "/" &amp; assemblyShortName &amp; ";component/" &amp; resourcePath
	///  Return New Uri(uriString, UriKind.Relative)
	///      End Function
	///
	///
	/// &lt;TestMethod()&gt; _
	///      Public Sub UnlockDocumentSupportExample()
	///  'The license file should be added as a Resource to your project.
	///  Dim licenseInfo As System.Windows.Resources.StreamResourceInfo = Application.GetResourceStream(GetPackResourceUri("Resources/License.lic"))
	///  Dim developerKey As String = "Place Developer Key here"
	///  RasterSupport.SetLicense(licenseInfo.Stream, developerKey)
	///
	///  ' Check if the support is locked now
	///  Dim isLocked As Boolean = RasterSupport.IsLocked(RasterSupportType.Document)
	///  If isLocked Then
	///    Console.WriteLine("Document support is locked")
	///  Else
	///    Console.WriteLine("Document support is unlocked")
	///  End If
	///      End Sub</code>
	/// </example>
	// Token: 0x020002A6 RID: 678
	public static class RasterSupport
	{
		// Token: 0x0600098B RID: 2443 RVA: 0x00017308 File Offset: 0x00016708
		public unsafe static void EnableLicenseLogging([MarshalAs(UnmanagedType.U1)] bool enable, string logFile)
		{
			MyString myString = ref <Module>.??_7MyString@Leadtools@@6B@;
			if (logFile != null)
			{
				IntPtr intPtr = Marshal.StringToHGlobalUni(logFile);
				*(ref myString + 8) = intPtr.ToPointer();
			}
			else
			{
				*(ref myString + 8) = 0L;
			}
			try
			{
				int num = <Module>.L_EnableLicenseLogging(enable ? 1 : 0, *(ref myString + 8));
				if (num <= 0)
				{
					RasterException.CheckErrorCode(num);
				}
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.MyString.{dtor}), (void*)(&myString));
				throw;
			}
			if (*(ref myString + 8) != 0L)
			{
				IntPtr hglobal = new IntPtr(*(ref myString + 8));
				Marshal.FreeHGlobal(hglobal);
			}
		}

		/// <summary>Sets the runtime license for LEADTOOLS and unlocks support for optional features such as <see cref="T:Leadtools.Topics.UnlockingSpecialLEADFeatures">LEADTOOLS Imaging Pro, Document and Medical</see> capabilities, or PDF support. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="licenseBuffer">Byte array containing the LEADTOOLS runtime license to load.</param>
		/// <param name="developerKey">Character string containing the developer key.</param>
		/// <remarks>
		///   <para>
		///       You must use this function to set the runtime license for LEADTOOLS and to unlock support for any optional features that you have licensed. 
		///       If you do not set a runtime license, your application will display a "nag" message dialog at runtime, indicating that you have developed the 
		///       application without a valid runtime license.
		///       </para>
		///   <para>
		///       In order to obtain a runtime license and developer key, you must contact LEAD. For more information, refer to About LEADTOOLS Runtime Licenses.
		///       </para>
		///   <para>
		///       For information about LEADTOOLS Document/Medical capabilities, contact LEAD.
		///       </para>
		///   <para>
		///       To determine if support for optional features has been unlocked, use <see cref="M:Leadtools.RasterSupport.IsLocked(Leadtools.RasterSupportType)" /></para>
		///   <para>
		///       To set the runtime license from a disk file instead of memory buffer, use <see cref="M:Leadtools.RasterSupport.SetLicense(System.String,System.String)">SetLicense(string licenseFile, string developerKey)</see>.
		///       </para>
		///   <para>
		///     <b>NOTE:</b> As an alternative to calling RasterSupport.SetLicense, you can specify your runtime
		///       license in the Leadtools.dll.config file.  For more information, see <see cref="T:Leadtools.Topics.LEADTOOLSConfigLicense">LEADTOOLS Config License</see>.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterSupport" />.
		///       </example>
		// Token: 0x0600098C RID: 2444 RVA: 0x00017580 File Offset: 0x00016980
		public unsafe static void SetLicense(byte[] licenseBuffer, string developerKey)
		{
			if (licenseBuffer == null)
			{
				throw new ArgumentNullException("Null Buffer");
			}
			MyString myString = ref <Module>.??_7MyString@Leadtools@@6B@;
			if (developerKey != null)
			{
				IntPtr intPtr = Marshal.StringToHGlobalUni(developerKey);
				*(ref myString + 8) = intPtr.ToPointer();
			}
			else
			{
				*(ref myString + 8) = 0L;
			}
			try
			{
				byte[] array = licenseBuffer.Clone() as byte[];
				ref byte byte& = (array == null) ? 0L : ref array[0];
				int num = <Module>.L_SetLicenseBuffer(ref byte&, (long)licenseBuffer.Length, *(ref myString + 8));
				if (num <= 0)
				{
					RasterException.CheckErrorCode(num);
				}
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.MyString.{dtor}), (void*)(&myString));
				throw;
			}
			if (*(ref myString + 8) != 0L)
			{
				IntPtr hglobal = new IntPtr(*(ref myString + 8));
				Marshal.FreeHGlobal(hglobal);
			}
		}

		/// <summary>Sets the runtime license for LEADTOOLS and unlocks support for optional features such as <see cref="T:Leadtools.Topics.UnlockingSpecialLEADFeatures">LEADTOOLS Imaging Pro, Document and Medical</see> capabilities, or PDF support. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="licenseStream">
		///   <see cref="T:System.IO.Stream" /> containing the LEADTOOLS runtime license to load.</param>
		/// <param name="developerKey">Character string containing the developer key.</param>
		/// <remarks>
		///   <para>
		///       You must use this function to set the runtime license for LEADTOOLS and to unlock support for any optional features that you have licensed. 
		///       If you do not set a runtime license, your application will display a "nag" message dialog at runtime, indicating that you have developed the 
		///       application without a valid runtime license.
		///       </para>
		///   <para>
		///       In order to obtain a runtime license and developer key, you must contact LEAD. For more information, refer to About LEADTOOLS Runtime Licenses.
		///       </para>
		///   <para>
		///       For information about LEADTOOLS Document/Medical capabilities, contact LEAD.
		///       </para>
		///   <para>
		///       To determine if support for optional features has been unlocked, use <see cref="M:Leadtools.RasterSupport.IsLocked(Leadtools.RasterSupportType)" /></para>
		///   <para>
		///       To set the runtime license from a memory buffer instead of stream, use <see cref="M:Leadtools.RasterSupport.SetLicense(System.Byte[],System.String)">SetLicense(byte[] licenseBuffer, string developerKey)</see>.
		///       </para>
		///   <para>
		///     <b>NOTE:</b> As an alternative to calling RasterSupport.SetLicense, you can specify your runtime
		///       license in the Leadtools.dll.config file.  For more information, see <see cref="T:Leadtools.Topics.LEADTOOLSConfigLicense">LEADTOOLS Config License</see>.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterSupport" />.
		///       </example>
		// Token: 0x0600098D RID: 2445 RVA: 0x00017544 File Offset: 0x00016944
		public static void SetLicense(Stream licenseStream, string developerKey)
		{
			if (licenseStream == null)
			{
				throw new ArgumentNullException("Null Stream");
			}
			byte[] array = new byte[(int)licenseStream.Length];
			licenseStream.Read(array, 0, array.Length);
			RasterSupport.SetLicense(array, developerKey);
		}

		/// <summary>Sets the runtime license for LEADTOOLS and unlocks support for optional features such as <see cref="T:Leadtools.Topics.UnlockingSpecialLEADFeatures">LEADTOOLS Imaging Pro, Document and Medical</see> capabilities, or PDF support. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="licenseFile">Character string containing the name of the LEADTOOLS runtime license file to load.</param>
		/// <param name="developerKey">Character string containing the developer key.</param>
		/// <remarks>
		///   <para>
		///       You must use this function to set the runtime license for LEADTOOLS and to unlock support for any optional features that you have licensed. 
		///       If you do not set a runtime license, your application will display a "nag" message dialog at runtime, indicating that you have developed the 
		///       application without a valid runtime license.
		///       </para>
		///   <para>
		///       In order to obtain a runtime license and developer key, you must contact LEAD. For more information, refer to About LEADTOOLS Runtime Licenses.
		///       </para>
		///   <para>
		///       For information about LEADTOOLS Document/Medical capabilities, contact LEAD.
		///       </para>
		///   <para>
		///       To determine if support for optional features has been unlocked, use <see cref="M:Leadtools.RasterSupport.IsLocked(Leadtools.RasterSupportType)" /></para>
		///   <para>
		///       To set the runtime license from a memory buffer instead of disk file, use <see cref="M:Leadtools.RasterSupport.SetLicense(System.Byte[],System.String)">SetLicense(byte[] licenseBuffer, string developerKey)</see>.
		///       </para>
		///   <para>
		///     <b>NOTE:</b> As an alternative to calling RasterSupport.SetLicense, you can specify your runtime
		///       license in the Leadtools.dll.config file.  For more information, see <see cref="T:Leadtools.Topics.LEADTOOLSConfigLicense">LEADTOOLS Config License</see>.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterSupport" />.
		///       </example>
		// Token: 0x0600098E RID: 2446 RVA: 0x000173A0 File Offset: 0x000167A0
		public static void SetLicense(string licenseFile, string developerKey)
		{
			RasterSupport.IntSetLicense(licenseFile, developerKey, true);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000173B8 File Offset: 0x000167B8
		internal unsafe static int IntSetLicense(string licenseFile, string developerKey, [MarshalAs(UnmanagedType.U1)] bool throwException)
		{
			MyString myString = ref <Module>.??_7MyString@Leadtools@@6B@;
			if (developerKey != null)
			{
				IntPtr intPtr = Marshal.StringToHGlobalUni(developerKey);
				*(ref myString + 8) = intPtr.ToPointer();
			}
			else
			{
				*(ref myString + 8) = 0L;
			}
			int num2;
			try
			{
				MyString myString2 = ref <Module>.??_7MyString@Leadtools@@6B@;
				if (licenseFile != null)
				{
					IntPtr intPtr2 = Marshal.StringToHGlobalUni(licenseFile);
					*(ref myString2 + 8) = intPtr2.ToPointer();
				}
				else
				{
					*(ref myString2 + 8) = 0L;
				}
				try
				{
					if (*(ref myString2 + 8) != 0L)
					{
						long num = *(ref myString2 + 8);
						if (*(*(ref myString2 + 8)) != 0)
						{
							do
							{
								num += 2L;
							}
							while (*num != 0);
						}
						if (num - *(ref myString2 + 8) >> 1 >= 4L)
						{
							num2 = <Module>.L_SetLicenseFile(*(ref myString2 + 8), *(ref myString + 8));
							goto IL_BE;
						}
					}
					num2 = <Module>.L_SetLicenseBuffer(null, 0L, *(ref myString + 8));
				}
				catch
				{
					<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.MyString.{dtor}), (void*)(&myString2));
					throw;
				}
				IL_BE:
				if (*(ref myString2 + 8) != 0L)
				{
					IntPtr hglobal = new IntPtr(*(ref myString2 + 8));
					Marshal.FreeHGlobal(hglobal);
				}
				if (num2 > 0)
				{
					goto IL_116;
				}
				if (throwException)
				{
					RasterException.CheckErrorCode(num2);
					goto IL_116;
				}
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.MyString.{dtor}), (void*)(&myString));
				throw;
			}
			if (*(ref myString + 8) != 0L)
			{
				IntPtr hglobal2 = new IntPtr(*(ref myString + 8));
				Marshal.FreeHGlobal(hglobal2);
			}
			return num2;
			IL_116:
			if (*(ref myString + 8) != 0L)
			{
				IntPtr hglobal3 = new IntPtr(*(ref myString + 8));
				Marshal.FreeHGlobal(hglobal3);
			}
			return 1;
		}

		/// <summary>Gets the status of the <see cref="T:Leadtools.Topics.LEADTOOLSConfigLicense">LEADTOOLS Config License</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value> A <see cref="T:Leadtools.RasterExceptionCode" /> value the indicates if a valid license is found and set. If the license is found and set it returns <stong>Success</stong>. Otherwise, it will return an error, typically <strong>InvalidParameter</strong>.</value>
		/// <remarks>
		///       Check this property to determine the status of the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">LEADTOOLS Runtime License</see> 
		///       that was set in the <see cref="T:Leadtools.Topics.LEADTOOLSConfigLicense">LEADTOOLS Config License</see>.
		///       </remarks>
		/// <noexample />
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0001752C File Offset: 0x0001692C
		public static RasterExceptionCode ConfigLicenseStatus
		{
			get
			{
				return (RasterExceptionCode)LeadtoolsConfigReader.GetInstance().nSetLicenseStatus;
			}
		}

		/// <summary>Clears any LEADTOOLS runtime licenes that were previous set by calling <see cref="M:Leadtools.RasterSupport.SetLicense(System.String,System.String)" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       To set a LEADTOOLS runtime license, call <see cref="M:Leadtools.RasterSupport.SetLicense(System.String,System.String)" />.
		///       </remarks>
		/// <noexample />
		// Token: 0x06000991 RID: 2449 RVA: 0x00017644 File Offset: 0x00016A44
		public static void ResetLicense()
		{
			int num = <Module>.L_SetLicenseBuffer(null, 0L, null);
			if (num <= 0)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		/// <summary>Indicates whether support is locked for an optional feature, such as LEADTOOLS Document/Medical capabilities. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="support">Support type</param>
		/// <returns>true or false</returns>
		/// <remarks>
		///   <para>To set a runtime license and unlock a feature, use the <see cref="M:Leadtools.RasterSupport.SetLicense(System.String,System.String)" /> method.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.UnlockingSpecialLEADFeatures">Unlocking Special LEAD Features</see> 
		///       and <see cref="T:Leadtools.Topics.ASpecialNoteaboutLoading12and16BitGrayscaleImages">A Special Note about Loading 12 and 16 Bit Grayscale Images</see>.</para>
		///   <para>For information about LEADTOOLS Document/Medical capabilities, contact LEAD.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterSupport" />.
		///       </example>
		// Token: 0x06000992 RID: 2450 RVA: 0x00017668 File Offset: 0x00016A68
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsLocked(RasterSupportType support)
		{
			return <Module>.L_IsSupportLocked((uint)support) != 0;
		}

		/// <summary>Gets the type of the LEADTOOLS kernel. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Aa <see cref="T:Leadtools.RasterKernelType" /> enumeration member indicating the LEADTOOLS kernel type.</value>
		/// <remarks>
		///       There are 3 types of LEADTOOLS kernels, as described in the following table:
		///       <list type="table"><listheader><term>Kernel</term><description>Description</description></listheader><item><term>Release</term><description>
		///            This is the Release kernel.
		///            </description></item><item><term>Nag</term><description>
		///            This is a special build of the kernel, which has specialty features (such as Document Imaging and Medical Imaging)
		///            unlocked. This kernel is provided to Document and Medical imaging customers, and displays a "nag" message during execution.
		///            To remove the nag, you must sign a royalty agreement.  For more information, contact
		///            <a href="mailto::sales@leadtools.com">sales@leadtools.com</a>.
		///            </description></item><item><term>Evaluation</term><description>
		///            This is the Evaluation kernel, which has all features unlocked, but displays an "eval" message during execution.
		///            This kernel will also expire.
		///            </description></item></list></remarks>
		/// <example>
		///   <para>This example will check the LEADTOOLS kernel type and whether it has expired</para>
		///   <code lang="VB">        Public Sub LeadtoolsKernelExample()
		///    ' show current kernel
		///    Select Case RasterSupport.KernelType
		///       Case RasterKernelType.Release
		///          Console.WriteLine("Release kernel")
		///
		///       Case RasterKernelType.Evaluation
		///          Console.WriteLine("Evaluation kernel")
		///          ' show if the kernel has expired
		///          If RasterSupport.KernelExpired Then
		///             Console.WriteLine("Evaluation kernel has expired")
		///          Else
		///             Console.WriteLine("Evaluation kernel has not expired yet")
		///          End If
		///    End Select
		/// End Sub</code>
		///   <code lang="CS">      public void LeadtoolsKernelExample()
		/// {
		///    // show current kernel
		///    switch(RasterSupport.KernelType)
		///    {
		///       case RasterKernelType.Release:
		///          Console.WriteLine("Release kernel");
		///          break;
		///
		///       case RasterKernelType.Evaluation:
		///          Console.WriteLine("Evaluation kernel");
		///          // show if the kernel has expired
		///          if(RasterSupport.KernelExpired)
		///             Console.WriteLine("Evaluation kernel has expired");
		///          else
		///             Console.WriteLine("Evaluation kernel has not expired yet");
		///          break;
		///    }
		/// }</code>
		///   <code lang="SilverlightCSharp">      [TestMethod]
		/// public void LeadtoolsKernelExample()
		/// {
		///    // show current kernel
		///    switch(RasterSupport.KernelType)
		///    {
		///       case RasterKernelType.Release:
		///          Console.WriteLine("Release kernel");
		///          break;
		///       case RasterKernelType.Evaluation:
		///          Console.WriteLine("Evaluation kernel");
		///          // show if the kernel has expired
		///          if(RasterSupport.KernelExpired)
		///             Console.WriteLine("Evaluation kernel has expired");
		///          else
		///             Console.WriteLine("Evaluation kernel has not expired yet");
		///          break;
		///    }
		/// }</code>
		///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
		/// Public Sub LeadtoolsKernelExample()
		///    ' show current kernel
		///    Select Case RasterSupport.KernelType
		///       Case RasterKernelType.Release
		///          Console.WriteLine("Release kernel")
		///       Case RasterKernelType.Evaluation
		///          Console.WriteLine("Evaluation kernel")
		///          ' show if the kernel has expired
		///          If RasterSupport.KernelExpired Then
		///             Console.WriteLine("Evaluation kernel has expired")
		///          Else
		///             Console.WriteLine("Evaluation kernel has not expired yet")
		///          End If
		///    End Select
		/// End Sub</code>
		/// </example>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00017684 File Offset: 0x00016A84
		public unsafe static RasterKernelType KernelType
		{
			get
			{
				_VERSIONINFO versioninfo;
				<Module>.L_VersionInfo(&versioninfo, 112U);
				return (*(ref versioninfo + 64) != 3) ? RasterKernelType.Release : RasterKernelType.Evaluation;
			}
		}

		/// <summary>Checks whether the LEADTOOLS kernel has expired. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the LEADTOOLS kernel has expired; false otherwise.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="P:Leadtools.RasterSupport.KernelType" />.
		///       </example>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x000176A8 File Offset: 0x00016AA8
		public static bool KernelExpired
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return <Module>.L_HasExpired() != 0;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x000176C4 File Offset: 0x00016AC4
		public unsafe static bool KernelHasExpireDate
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				_VERSIONINFO versioninfo;
				<Module>.L_VersionInfo(&versioninfo, 112U);
				return *(ref versioninfo + 108) != 0;
			}
		}
	}
}
