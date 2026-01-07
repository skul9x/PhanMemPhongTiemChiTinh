using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides the options for loading or saving an Open XML Paper Specification (XPS) document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>XML Paper Specification|XPS</keywords>
	/// <remarks>
	///   <para>Open XML Paper Specification (XPS) files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>For more information, refer to  <see cref="T:L.Topics.FileFormatsXPSFormat">File Formats - XPS Format</see>.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsXpsOptionsExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.xps")
	///    Dim pngDestFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "PngCompressed.xps")
	///    Dim jpegDestFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "JpegCompressed.xps")
	///
	///    ' Set the resolution for loading XPS files to 300 by 300 DPI (Dots per inch)
	///    codecs.Options.RasterizeDocument.Load.XResolution = 300
	///    codecs.Options.RasterizeDocument.Load.YResolution = 300
	///
	///    ' Load the source file
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Save this file as XPS with PNG compression and quality factor of 9 (highest compression)
	///    codecs.Options.Xps.Save.PngQualityFactor = 9
	///    codecs.Save(image, pngDestFileName, RasterImageFormat.Xps, 24)
	///
	///    ' Save this file as XPS with JPEG 422 compression and quality factor of 255 (highest compression)
	///    codecs.Options.Xps.Save.JpegQualityFactor = 255
	///    codecs.Save(image, jpegDestFileName, RasterImageFormat.Xps, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsXpsOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.xps");
	///    string pngDestFileName = Path.Combine(LEAD_VARS.ImagesDir, "PngCompressed.xps");
	///    string jpegDestFileName = Path.Combine(LEAD_VARS.ImagesDir, "JpegCompressed.xps");
	///
	///    // Set the resolution for loading XPS files to 300 by 300 DPI (Dots per inch)
	///    codecs.Options.RasterizeDocument.Load.XResolution = 300;
	///    codecs.Options.RasterizeDocument.Load.YResolution = 300;
	///
	///    // Load the source file
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Save this file as XPS with PNG compression and quality factor of 9 (highest compression)
	///    codecs.Options.Xps.Save.PngQualityFactor = 9;
	///    codecs.Save(image, pngDestFileName, RasterImageFormat.Xps, 24);
	///
	///    // Save this file as XPS with JPEG 422 compression and quality factor of 255 (highest compression)
	///    codecs.Options.Xps.Save.JpegQualityFactor = 255;
	///    codecs.Save(image, jpegDestFileName, RasterImageFormat.Xps, 24);
	///
	///    // Clean up
	///    image.Dispose();
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x02000271 RID: 625
	public class CodecsXpsOptions
	{
		// Token: 0x060009F3 RID: 2547 RVA: 0x000260F0 File Offset: 0x000254F0
		internal CodecsXpsOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsXpsLoadOptions(owner);
			this._save = new CodecsXpsSaveOptions(this._owner);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsXpsOptions()
		{
		}

		/// <summary>Get the object to set the options for loading Open XML Paper Specification (XPS) documents as a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>XML Paper Specification|XPS</keywords>
		/// <value>The XPS options used to load Open XML Paper Specification (XPS) documents as a raster image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0001BC80 File Offset: 0x0001B080
		public CodecsXpsLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Get the object to set the options for saving a raster image as an Open XML Paper Specification (XPS) document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>XML Paper Specification|XPS</keywords>
		/// <value>The XPS options used to save Open XML Paper Specification (XPS) documents as a raster image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0001BC94 File Offset: 0x0001B094
		public CodecsXpsSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x0400088B RID: 2187
		private CodecsOptions _owner;

		// Token: 0x0400088C RID: 2188
		private CodecsXpsLoadOptions _load;

		// Token: 0x0400088D RID: 2189
		private CodecsXpsSaveOptions _save;
	}
}
