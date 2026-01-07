using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides the options for loading Microsoft Word 2003 (DOC) documents as a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>DOC|Word</keywords>
	/// <remarks>
	///   <para>Microsoft Word 2003 (DOC) files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>For more information, refer to 
	///       <see cref="T:L.Topics.FileFormatsDOC">File Formats - DOC Format</see>.</para>
	///   <para>Important note: The DOC file format only supports the following rasterization size modes:
	///       <list type="bullet"><item><description><see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.None</see></description></item><item><description><see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.Fit</see></description></item></list></para>
	///   <para>All other size modes will be treated as <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.Fit</see></para>
	///   <para>DOC also does not support loading a document using different horizontal or vertical resolution. So if the value of
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution">CodecsRasterizeDocumentLoadOptions.XResolution</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution">CodecsRasterizeDocumentLoadOptions.YResolution</see> are different,
	///       the DOC codecs will use the larger of the two values as the resolution to use when rasterizing.</para>
	/// </remarks>
	/// <example>
	///   <para>
	///     <para>This example will load the given Word 2003 file and render it as a raster image</para>
	///   </para>
	///   <code lang="VB">      Public Sub CodecsDocLoadOptionsExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.doc")
	///
	///    ' Enable using the RasterizeDocumentOptions
	///    Dim rasterizeDocumentLoadOptions As CodecsRasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load
	///    ' Fit the document at 8.5 by 11 inches at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit
	///    rasterizeDocumentLoadOptions.PageWidth = 8.5
	///    rasterizeDocumentLoadOptions.PageHeight = 11
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch
	///    rasterizeDocumentLoadOptions.XResolution = 300
	///    rasterizeDocumentLoadOptions.YResolution = 300
	///
	///    ' Load each page at 1-bits/pixel
	///    codecs.Options.Doc.Load.BitsPerPixel = 1
	///
	///    ' Load the source file
	///    Using image As RasterImage = codecs.Load(srcFileName)
	///       ' Show the image information
	///       Console.WriteLine("Image has {0} pages", image.PageCount)
	///       Console.WriteLine("Image size: {0} by {1} pixels at {2} by {3} DPI", _
	///          image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution)
	///    End Using
	///
	///    ' Clean up
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsDocLoadOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.doc");
	///
	///    // Enable using the RasterizeDocumentOptions
	///    CodecsRasterizeDocumentLoadOptions rasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load;
	///    // Fit the document at 8.5 by 11 inches at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit;
	///    rasterizeDocumentLoadOptions.PageWidth = 8.5;
	///    rasterizeDocumentLoadOptions.PageHeight = 11;
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch;
	///    rasterizeDocumentLoadOptions.XResolution = 300;
	///    rasterizeDocumentLoadOptions.YResolution = 300;
	///
	///    // Load each page at 1-bits/pixel
	///    codecs.Options.Doc.Load.BitsPerPixel = 1;
	///
	///    // Load the source file
	///    using(RasterImage image = codecs.Load(srcFileName))
	///    {
	///       // Show the image information
	///       Console.WriteLine("Image has {0} pages", image.PageCount);
	///       Console.WriteLine("Image size: {0} by {1} pixels at {2} by {3} DPI",
	///          image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution);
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
	// Token: 0x02000274 RID: 628
	public class CodecsDocLoadOptions
	{
		// Token: 0x06000A00 RID: 2560 RVA: 0x0001EF98 File Offset: 0x0001E398
		internal CodecsDocLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsDocLoadOptions()
		{
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0001EF08 File Offset: 0x0001E308
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Doc.Load.BitsPerPixel", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1604L));
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0001EF40 File Offset: 0x0001E340
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1604L);
			int num = CodecsOptionsSerializer.ReadOption(dic, "Doc.Load.BitsPerPixel", defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1604L) = num;
		}

		/// <summary>Gets or sets the final bits per pixel of the loaded <see cref="T:Leadtools.RasterImage" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>One of the supported LEADTOOLS bits per pixel values.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocLoadOptions" />.</example>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0001BD5C File Offset: 0x0001B15C
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x0001BD88 File Offset: 0x0001B188
		public unsafe int BitsPerPixel
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1604L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1604L) = value;
			}
		}

		// Token: 0x04000891 RID: 2193
		private CodecsOptions _owner;
	}
}
