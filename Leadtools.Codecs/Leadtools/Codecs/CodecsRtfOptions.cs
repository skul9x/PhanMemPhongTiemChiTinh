using System;
using System.Runtime.CompilerServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading RTF files as raster images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsRtfOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.rtf")
	///
	///    ' Setting new options.
	///    codecs.Options.RasterizeDocument.Load.LeftMargin = 1.0
	///    codecs.Options.RasterizeDocument.Load.TopMargin = 1.25
	///    codecs.Options.RasterizeDocument.Load.PageWidth = 8.5
	///    codecs.Options.RasterizeDocument.Load.PageHeight = 11.0
	///    codecs.Options.RasterizeDocument.Load.BottomMargin = 1.0
	///    codecs.Options.RasterizeDocument.Load.RightMargin = 1.25
	///
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "rtf.bmp"), RasterImageFormat.Bmp, image.BitsPerPixel)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsRtfOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.rtf");
	///
	///    // Setting new options.
	///    codecs.Options.RasterizeDocument.Load.LeftMargin = 1.00;
	///    codecs.Options.RasterizeDocument.Load.TopMargin = 1.25;
	///    codecs.Options.RasterizeDocument.Load.PageWidth = 8.50;
	///    codecs.Options.RasterizeDocument.Load.PageHeight = 11.00;
	///    codecs.Options.RasterizeDocument.Load.BottomMargin = 1.00;
	///    codecs.Options.RasterizeDocument.Load.RightMargin = 1.25;
	///
	///    RasterImage image = codecs.Load(srcFileName);
	///    codecs.Save(image,  Path.Combine(LEAD_VARS.ImagesDir, "rtf.bmp"), RasterImageFormat.Bmp, image.BitsPerPixel);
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
	// Token: 0x02000267 RID: 615
	public class CodecsRtfOptions
	{
		// Token: 0x06000987 RID: 2439 RVA: 0x000246DC File Offset: 0x00023ADC
		internal CodecsRtfOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsRtfLoadOptions(owner);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsRtfOptions()
		{
		}

		/// <summary>Gets the options for loading RTF files as raster images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The RTF load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRtfOptions" />.</example>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0001AED0 File Offset: 0x0001A2D0
		public CodecsRtfLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Loads the specified RTF file as a Windows Enhanced Metafile. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="fileName">The source RTF file.</param>
		/// <param name="pageNumber">The 1-based page number to load.</param>
		/// <returns>The Windows Enhanced Metafile this method creates.</returns>
		/// <remarks>
		///   <para>This method uses the following members of the current <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" /> set in
		///       <see cref="P:Leadtools.Codecs.CodecsOptions.RasterizeDocument">RasterCodecs.Options.RasterizeDocument.Load</see> to determine the page size, resolution and margins:</para>
		///   <list type="bullet">
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution">CodecsRasterizeDocumentLoadOptions.XResolution</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution">CodecsRasterizeDocumentLoadOptions.YResolution</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin">CodecsRasterizeDocumentLoadOptions.LeftMargin</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin">CodecsRasterizeDocumentLoadOptions.TopMargin</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin">CodecsRasterizeDocumentLoadOptions.RightMargin</see>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin">CodecsRasterizeDocumentLoadOptions.BottomMargin</see>
		///       </description>
		///     </item>
		///   </list>
		///   <para>Also, it uses the following members of the current <see cref="T:Leadtools.Codecs.CodecsRtfLoadOptions" /> set in <see cref="P:Leadtools.Codecs.CodecsOptions.Rtf">RasterCodecs.Options.Rtf.Load</see>
		///       to determine tha back color to use:</para>
		///   <list type="bullet">
		///     <item>
		///       <description>
		///         <see cref="P:Leadtools.Codecs.CodecsRtfLoadOptions.BackColor">CodecsRtfLoadOptions.BackColor</see>
		///       </description>
		///     </item>
		///   </list>
		///   <para>So you must set these options according to your application needs before calling this method. The number of pages inside the RTF file will depend on
		///       the Rasterize Document options.</para>
		///   <para>You must destroy the Windows Enhanced Metafile (EMF) handle this method creates manually using the <strong>DeleteEnhMetaFile</strong> Windows API.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      &lt;DllImport("Gdi32")&gt; _
		/// Private Shared Function DeleteEnhMetaFile(ByVal hemf As IntPtr) As Integer
		/// End Function
		/// Public Sub LoadRtfAsMetafileExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.rtf")
		///
		///    ' Load the source file as a metafile
		///    Dim hemf As IntPtr = codecs.Options.Rtf.LoadMetafile(srcFileName, 1)
		///
		///    If hemf &lt;&gt; IntPtr.Zero Then
		///       ' Use the metafile here
		///
		///       ' Finally, delete it using the Windows API
		///       DeleteEnhMetaFile(hemf)
		///    End If
		///
		///    ' Clean up
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      [DllImport("Gdi32")]
		/// private static extern int DeleteEnhMetaFile(IntPtr hemf);
		/// public void LoadRtfAsMetafileExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.rtf");
		///
		///    // Load the source file as a metafile
		///    IntPtr hemf = codecs.Options.Rtf.LoadMetafile(srcFileName, 1);
		///
		///    if(hemf != IntPtr.Zero)
		///    {
		///       // Use the metafile here
		///
		///       // Finally, delete it using the Windows API
		///       DeleteEnhMetaFile(hemf);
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
		// Token: 0x0600098A RID: 2442 RVA: 0x00024704 File Offset: 0x00023B04
		public unsafe IntPtr LoadMetafile(string fileName, int pageNumber)
		{
			HENHMETAFILE__* value = null;
			ref byte ptr = fileName;
			if (ref ptr != null)
			{
				ptr = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr;
			}
			ref char char_u0020modopt(IsConst)& = ref ptr;
			char* ptr2 = ref char_u0020modopt(IsConst)&;
			CodecsOptions owner = this._owner;
			RasterException.CheckErrorCode(<Module>.L_GetEmfHandleFromRtf(ptr2, pageNumber, *(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(_FILERTFOPTIONS) + 780L, *(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(_RASTERIZEDOCOPTIONS) + 1532L, &value));
			IntPtr result = new IntPtr((void*)value);
			return result;
		}

		// Token: 0x0400087C RID: 2172
		private CodecsOptions _owner;

		// Token: 0x0400087D RID: 2173
		private CodecsRtfLoadOptions _load;
	}
}
