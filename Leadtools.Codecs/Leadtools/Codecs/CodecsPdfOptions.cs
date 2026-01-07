using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving PDF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <remarks>
	///   <para>To load or save PDF documents to/from a raster image in LEADTOOLS, you use the <strong>Leadtools.Pdf.dll</strong> assembly. This is the file
	///       filter for the PDF format (as well as Postscript and Enhanced Postscript). Use this assembly as any other file filter in LEADTOOLS, such as
	///       Leadtools.Codecs.Bmp.dll for BMP support and Leadtools.Codecs.Tif.dll for TIF support.</para>
	///   <para>In addition to <strong>Leadtools.Pdf.dll</strong>, the <strong>Leadtools.PdfEngine.dll</strong> assembly is required in the following
	///       situations:</para>
	///   <list type="bullet">
	///     <item>
	///       <description>
	///         <para>When loading Postscript (PS) or Enhanced Postscript (EPS) files. This is always needed regardless of the value of the
	///       <strong>UsePdfEngine</strong> option described below.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <description>
	///         <para>When using the <strong>LEADTOOLS DocumentReaders</strong> to read the objects of a PDF file (using the
	///       <strong>Leadtools.DocumentReaders.dll</strong> and <strong>Leadtools.DocumentReaders.Pdf.dll</strong> assemblies). Again,
	///       <strong>Leadtools.PdfEngine.dll</strong> is required regardless of the value of the <strong>UsePdfEngine</strong> option described below.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <description>
	///         <para>When the value of <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">CodecsPdfLoadOptions.UsePdfEngine</see> is set to <strong>true</strong> (the
	///       default value is <strong>false</strong>). When this option is used, then LEADTOOLS will use both <strong>Leadtools.Pdf.dll</strong> and
	///       <strong>Leadtools.PdfEngine.dll</strong> when loading PDF files. This is provided for legacy support.</para>
	///       </description>
	///     </item>
	///   </list>
	///   <para>
	///     <strong>Leadtools.PdfEngine.dll</strong> contains many resources such as tables and fonts required to render a PDF image (if one of the
	///       options above is satisfied and also always for PS and EPS files). This DLL is not referenced in a direct way by the file filter; instead it is
	///       loaded dynamically and out of a process if needed. You must ensure that this DLL is present on the machine. By default, it is required to have
	///       this DLL in the same directory where the file filter is located. However, to share many instances of the
	///       <strong>Leadtools.PdfEngine.dll</strong> assembly between many applications, use the <see cref="P:Leadtools.Codecs.CodecsPdfOptions.InitialPath">CodecsPdfOptions.InitialPath</see>
	///       property.</para>
	///   <para>Note that if the application does not required PDF Engine, for example, the application is only loading and saving PDF files as raster images.
	///       Then, <strong>Leadtools.PdfEngine.dll</strong> is not required to be present on the machine. <strong>Leadtools.Pdf.dll</strong> is always
	///       required regardless.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsPdfOptionsExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "PDFSegmentation.pdf")
	///    Dim destFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "PdfOptions.pdf")
	///    Dim destFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "PdfOptions.bmp")
	///
	///    ' Check if the PDF engine is installed then get the load and save options of the PDF files.
	///    If codecs.Options.Pdf.IsEngineInstalled Then
	///       ' Resulting image pixel depth.
	///       codecs.Options.Pdf.Load.DisplayDepth = 24
	///       codecs.Options.Pdf.Load.GraphicsAlpha = 4
	///       codecs.Options.Pdf.Load.Password = ""
	///
	///       ' Type of font anti-aliasing to use.
	///       codecs.Options.Pdf.Load.TextAlpha = 1
	///       codecs.Options.Pdf.Load.UseLibFonts = True
	///
	///       ' Horizontal,vertical  display resolution in dots per inch.
	///       codecs.Options.RasterizeDocument.Load.XResolution = 150
	///       codecs.Options.RasterizeDocument.Load.YResolution = 150
	///
	///       Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///          ' Set access rights for the user when he\she opens the file we create
	///          codecs.Options.Pdf.Save.AssembleDocument = True
	///          codecs.Options.Pdf.Save.ExtractText = True
	///          codecs.Options.Pdf.Save.ExtractTextGraphics = True
	///          codecs.Options.Pdf.Save.PrintDocument = False
	///          codecs.Options.Pdf.Save.FillForm = True
	///          codecs.Options.Pdf.Save.ModifyAnnotation = True
	///          codecs.Options.Pdf.Save.ModifyDocument = True
	///          codecs.Options.Pdf.Save.OwnerPassword = "LEAD Technologies"
	///          codecs.Options.Pdf.Save.PrintFaithful = False
	///          codecs.Options.Pdf.Save.TextEncoding = CodecsPdfTextEncoding.Hex
	///          codecs.Options.Pdf.Save.Use128BitEncryption = True
	///          codecs.Options.Pdf.Save.UserPassword = "LEAD"
	///          ' Set the PDF version to be v1.4
	///          codecs.Options.Pdf.Save.Version = CodecsRasterPdfVersion.V14
	///
	///          ' Save the image back as PDF
	///          codecs.Save(image, destFileName1, RasterImageFormat.RasPdf, 24)
	///       End Using
	///
	///       ' And load it back before saving it as BMP
	///       Using image As RasterImage = codecs.Load(destFileName1)
	///          codecs.Save(image, destFileName2, RasterImageFormat.Bmp, image.BitsPerPixel)
	///       End Using
	///    Else
	///       Console.WriteLine("PDF Engine is not found!")
	///    End If
	///
	///    ' Clean up
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsPdfOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "PDFSegmentation.pdf");
	///    string destFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "PdfOptions.pdf");
	///    string destFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "PdfOptions.bmp");
	///
	///    // Check if the PDF engine is installed then get the load and save options of the PDF files.
	///    if(codecs.Options.Pdf.IsEngineInstalled)
	///    {
	///       // Resulting image pixel depth.
	///       codecs.Options.Pdf.Load.DisplayDepth = 24;
	///       codecs.Options.Pdf.Load.GraphicsAlpha = 4;
	///       codecs.Options.Pdf.Load.Password = "";
	///
	///       // Type of font anti-aliasing to use.
	///       codecs.Options.Pdf.Load.TextAlpha = 1;
	///       codecs.Options.Pdf.Load.UseLibFonts = true;
	///
	///       // Horizontal,vertical  display resolution in dots per inch.
	///       codecs.Options.RasterizeDocument.Load.XResolution = 150;
	///       codecs.Options.RasterizeDocument.Load.YResolution = 150;
	///
	///       using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///       {
	///          // Set access rights for the user when he\she opens the file we create
	///          codecs.Options.Pdf.Save.AssembleDocument = true;
	///          codecs.Options.Pdf.Save.ExtractText = true;
	///          codecs.Options.Pdf.Save.ExtractTextGraphics = true;
	///          codecs.Options.Pdf.Save.PrintDocument = false;
	///          codecs.Options.Pdf.Save.FillForm = true;
	///          codecs.Options.Pdf.Save.ModifyAnnotation = true;
	///          codecs.Options.Pdf.Save.ModifyDocument = true;
	///          codecs.Options.Pdf.Save.OwnerPassword = "LEAD Technologies";
	///          codecs.Options.Pdf.Save.PrintFaithful = false;
	///          codecs.Options.Pdf.Save.TextEncoding = CodecsPdfTextEncoding.Hex;
	///          codecs.Options.Pdf.Save.Use128BitEncryption = true;
	///          codecs.Options.Pdf.Save.UserPassword = "LEAD";
	///          // Set the PDF version to be v1.4
	///          codecs.Options.Pdf.Save.Version = CodecsRasterPdfVersion.V14;
	///
	///          // Save the image back as PDF
	///          codecs.Save(image, destFileName1, RasterImageFormat.RasPdf, 24);
	///       }
	///
	///       // And load it back before saving it as BMP
	///       using(RasterImage image = codecs.Load(destFileName1))
	///       {
	///          codecs.Save(image, destFileName2, RasterImageFormat.Bmp, image.BitsPerPixel);
	///       }
	///    }
	///    else
	///    {
	///       Console.WriteLine("PDF Engine is not found!");
	///    }
	///
	///    // Clean up
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200025D RID: 605
	public class CodecsPdfOptions
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x00023854 File Offset: 0x00022C54
		internal static string GetGlobalPdfInitialPath()
		{
			string globalPdfInitialPath;
			lock (CodecsPdfOptions._pdfInitialPathLockObject)
			{
				globalPdfInitialPath = CodecsPdfOptions._globalPdfInitialPath;
			}
			return globalPdfInitialPath;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000237A0 File Offset: 0x00022BA0
		internal CodecsPdfOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsPdfLoadOptions(owner);
			this._save = new CodecsPdfSaveOptions(this._owner);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPdfOptions()
		{
		}

		/// <summary>Gets the options for loading PDF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
		/// <value>The PDF load options.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0001ABC8 File Offset: 0x00019FC8
		public CodecsPdfLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving PDF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The PDF save options.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0001ABDC File Offset: 0x00019FDC
		public CodecsPdfSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		/// <summary>Gets and sets the path to the PDF engine runtime DLL. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <remarks>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		///   <para>The PDF engine runtime DLL is <strong>Leadtools.PdfEngine.dll</strong>. This DLL is never referenced directly by the LEADTOOLS Raster PDF
		///       file filter (<strong>Leadtools.Pdf.dll</strong>) or PDF document readers (<strong>Leadtools.DocumentReaders.Pdf</strong>) instead it is loaded
		///       dynamically and out of process by the filter.</para>
		///   <para>By default, the LEADTOOLS installer will copy this DLL next to the filter (in the Bin\DotNet\Win32, Bin\DotNet\x64, Bin\DotNet4\Win32 and Bin\DotNet4\x64
		///       folders) and the filter will look for the engine DLL in the same folder it is located (default location).</para>
		///   <para>In some cases, you can share the same copy of <strong>Leadtools.PdfEngine.dll</strong> between different applications. For example, many
		///       ASP.NET web applications, in this case, you can copy <strong>Leadtools.PdfEngine.dll</strong> to a fixed directory on your server and pass the
		///       name of this directory to <see cref="P:Leadtools.Codecs.CodecsPdfOptions.InitialPath" />. From this point on, LEADTOOLS will use this value to locate and load
		///       <strong>Leadtools.PdfEngine.dll</strong>.</para>
		///   <para>
		///     <strong>Leadtools.PdfEngine.dll</strong> is not a standard .NET assembly. In some project types, such as web applications or services,
		///       the compiler will not copy this file to your binary folder even though you have a reference to it in your project. This could cause PDF files
		///       to fail to load since IIS will create a temporary folder and copy all other LEADTOOLS referenced assemblies to service a request, but it will
		///       not copy <strong>Leadtools.PdfEngine.dll</strong>. So, when using PDF in a web application, you must always use
		///       <see cref="P:Leadtools.Codecs.CodecsPdfOptions.InitialPath" /> to instruct LEADTOOLS on the location of the PDF engine DLL.</para>
		///   <para>You do not have access to this property when using the LEADTOOLS WCF services to load PDF files, instead you must add a section in the
		///       web configuration to instruct the LEADTOOLS WCF service on the location of the PDF engine's DLL. Refer to
		///       <see cref="T:Leadtools.Topics.ProgrammingWithWCF">Programming with LEADTOOLS WCF Services</see> for more information.</para>
		///   <para>Note that setting this value in a <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will affect all the <see cref="T:Leadtools.Codecs.RasterCodecs" /> objects that are
		///       currently created in the application (in all threads) or will be created in the future, for example:</para>
		///   <para>
		///     <pre>
		///       <code>
		///       RasterCodecs codecs1 = new RasterCodecs();
		///       codecs1.Options.Pdf.InitialPath = @"C:\MyApp\Bin";
		///       codecs1.Dispose();
		///       RasterCodecs codecs2 = new RasterCodecs();
		///       // This will work even though the RasterCodecs object that set this value has been disposed.
		///       System.Diagnostics.Debug.Assert(codecs2.Options.Pdf.InitialPath == @"C:\MyApp\Bin");
		///       </code>
		///     </pre>
		///   </para>
		/// </remarks>
		/// <value>The path to the PDF runtime files, or an empty string or null (Nothing in Visual Basic), if the default location is to be used.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.
		///       </example>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0001ABF0 File Offset: 0x00019FF0
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x000237D8 File Offset: 0x00022BD8
		public unsafe string InitialPath
		{
			get
			{
				return new string((char*)(this._owner.ThreadData + 3980L / (long)sizeof(_THREADDATA)));
			}
			set
			{
				lock (CodecsPdfOptions._pdfInitialPathLockObject)
				{
					CodecsPdfOptions._globalPdfInitialPath = value;
				}
				Tools.CopyString(value, (char*)(this._owner.ThreadData + 3980L / (long)sizeof(_THREADDATA)), 264UL);
				<Module>.L_SetPDFInitDir((char*)(this._owner.ThreadData + 3980L / (long)sizeof(_THREADDATA)));
			}
		}

		/// <summary>Determines whether or not the LEADTOOLS PDF Engine Runtime files are installed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the LEADTOOLS PDF Engine Runtime files are installed, <strong>false</strong> if they are missing.</value>
		/// <remarks>
		///   <para>Use this property to determine if the LEADTOOLS PDF Engine Runtime files (<strong>Leadtools.PDfEngine.dll</strong>) are installed on
		///       the system.</para>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x000238A0 File Offset: 0x00022CA0
		public unsafe bool IsEngineInstalled
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				string text = new string((char*)(this._owner.ThreadData + 3980L / (long)sizeof(_THREADDATA)));
				if (string.IsNullOrEmpty(text))
				{
					text = Path.GetDirectoryName(typeof(CodecsPdfOptions).Assembly.Location);
				}
				string text2 = "Leadtools.PdfEngine.dll\0";
				text2 = text2.Replace('\0', ' ').Trim();
				text = Path.Combine(text, text2);
				return File.Exists(text);
			}
		}

		// Token: 0x0400086B RID: 2155
		private CodecsOptions _owner;

		// Token: 0x0400086C RID: 2156
		private CodecsPdfLoadOptions _load;

		// Token: 0x0400086D RID: 2157
		private CodecsPdfSaveOptions _save;

		// Token: 0x0400086E RID: 2158
		private static object _pdfInitialPathLockObject = new object();

		// Token: 0x0400086F RID: 2159
		private static string _globalPdfInitialPath = null;
	}
}
