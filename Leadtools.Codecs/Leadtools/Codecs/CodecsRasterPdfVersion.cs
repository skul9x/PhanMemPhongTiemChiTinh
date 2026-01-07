using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the PDF file version. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Used as value for <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Version">CodecsRasterPdfInfo.Version</see> to determine the version of the raster
	///       PDF file and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version">CodecsPdfSaveOptions.Version</see> to specifcy the version of the raster PDF file
	///       to save.</para>
	/// </remarks>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" /> and <see cref="T:Leadtools.Codecs.CodecsPdfSaveOptions" />.</example>
	// Token: 0x020001F1 RID: 497
	public enum CodecsRasterPdfVersion
	{
		/// <summary>
		///   <para>Adobe Acrobat PDF version 1.7</para>
		/// </summary>
		// Token: 0x04000682 RID: 1666
		V17 = 6,
		/// <summary>
		///   <para>Adobe Acrobat PDF version 1.3</para>
		/// </summary>
		// Token: 0x04000683 RID: 1667
		V13 = 5,
		/// <summary>
		///   <para>Adobe Acrobat PDF version 1.6</para>
		/// </summary>
		// Token: 0x04000684 RID: 1668
		V16 = 4,
		/// <summary>
		///   <para>Adobe Acrobat PDF version 1.5</para>
		/// </summary>
		// Token: 0x04000685 RID: 1669
		V15 = 3,
		/// <summary>
		///   <para>Adobe Acrobat PDF/A. PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival.
		///       Primarily this means that the document will be completely self-contained: it includes all content, font and color information</para>
		/// </summary>
		// Token: 0x04000686 RID: 1670
		PdfA = 2,
		/// <summary>
		///   <para>Adobe Acrobat PDF version 1.4</para>
		/// </summary>
		// Token: 0x04000687 RID: 1671
		V14 = 1,
		/// <summary>
		///   <para>Adobe Acrobat PDF version 1.2</para>
		/// </summary>
		// Token: 0x04000688 RID: 1672
		V12 = 0
	}
}
