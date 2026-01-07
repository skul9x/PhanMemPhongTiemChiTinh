using System;

namespace Leadtools.Codecs
{
	/// <summary>Specifies the transformation to use when converting the logical size specified in the current document rasterization options
	///       to the final physical raster image size. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode" /> enumeration type is used as the value for
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode">CodecsRasterizeDocumentLoadOptions.SizeMode</see> property.</para>
	///   <para>LEADTOOLS provides support for loading a document as a raster image. Document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
	///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
	///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.
	///       For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>You can use the <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode">CodecsRasterizeDocumentLoadOptions.SizeMode</see> property
	///       to control how to use <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> to control the final
	///       raster image size. LEADTOOLS will determine the original document size (a value that can be obtained in
	///       <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth">CodecsDocumentImageInfo.PageWidth</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight">CodecsDocumentImageInfo.PageHeight</see> and then apply the transformation
	///       from this value to determine the final <see cref="T:Leadtools.RasterImage" /> width and height.</para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
	// Token: 0x020001E4 RID: 484
	public enum CodecsRasterizeDocumentSizeMode
	{
		/// <summary>
		///   <para>The resulting raster image width and height will be exactly equal to
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see>. Aspect ratio
		///       might be different than the original document.</para>
		///   <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width and height equal to the requested
		///       page width and height.</para>
		/// </summary>
		// Token: 0x04000659 RID: 1625
		Stretch = 4,
		/// <summary>
		///   <para>Fit the result raster image width into
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> while
		///       maintaining the aspect ratio. The image height will be calculated based on the transformation and 
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> is not used.</para>
		///   <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width equal to the requested
		///       page width. The height depends on the original document height.</para>
		/// </summary>
		// Token: 0x0400065A RID: 1626
		FitWidth = 3,
		/// <summary>
		///   <para>Always fit the result raster image into
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> while
		///       maintaining the aspect ratio. If the original document size is smaller than the requested page size, then the result
		///       image is scaled up.</para>
		///   <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width or height equal to the requested
		///       page width or height. Not less and not greater.</para>
		/// </summary>
		// Token: 0x0400065B RID: 1627
		FitAlways = 2,
		/// <summary>
		///   <para>Fit the result raster image into
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> while
		///       maintaining the aspect ratio. If the original document size is smaller than the requested page size, no transformation is performed.</para>
		///   <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width or height equal to or less than the requested
		///       page width or height but not greater.</para>
		/// </summary>
		// Token: 0x0400065C RID: 1628
		Fit = 1,
		/// <summary>
		///   <para>Use the original document width and height. No transformation will be performed and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> are not used.</para>
		///   <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width or height value equals to the original document size.</para>
		/// </summary>
		// Token: 0x0400065D RID: 1629
		None = 0
	}
}
