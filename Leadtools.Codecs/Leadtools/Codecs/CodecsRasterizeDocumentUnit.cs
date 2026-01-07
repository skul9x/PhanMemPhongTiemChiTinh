using System;

namespace Leadtools.Codecs
{
	/// <summary>Specifies the unit of a document page width, height or margins. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit" /> is used to specify the unit of a document page width, height or margins. By using
	///       this enumeration, you can define document (logical) sizes in pixels, inches or millimeters.</para>
	///   <para>The CodecsRasterizeDocumentUnit enumeration is used as the value for the following class members:</para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Class Member</term>
	///         <description>Units</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit">CodecsDocumentImageInfo.Unit</see>
	///         </term>
	///         <description>
	///           <para>As the units for <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth">CodecsDocumentImageInfo.PageWidth</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight">CodecsDocumentImageInfo.PageHeight</see></para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit">CodecsRasterizeDocumentLoadOptions.Unit</see>
	///         </term>
	///         <description>
	///           <para>As the units for <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see>,
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see>,
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin">CodecsRasterizeDocumentLoadOptions.LeftMargin</see>,
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin">CodecsRasterizeDocumentLoadOptions.TopMargin</see>,
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin">CodecsRasterizeDocumentLoadOptions.RightMargin</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin">CodecsRasterizeDocumentLoadOptions.BottomMargin</see></para>
	///         </description>
	///       </item>
	///     </list>
	///   </para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
	/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
	// Token: 0x020001E3 RID: 483
	public enum CodecsRasterizeDocumentUnit
	{
		/// <summary>
		///   <para>The page width, height or margins are in millimeters.</para>
		/// </summary>
		// Token: 0x04000655 RID: 1621
		Millimeter = 2,
		/// <summary>
		///   <para>The page width, height or margins are in inches.</para>
		/// </summary>
		// Token: 0x04000656 RID: 1622
		Inch = 1,
		/// <summary>
		///   <para>The page width, height or margins are in pixels.</para>
		/// </summary>
		// Token: 0x04000657 RID: 1623
		Pixel = 0
	}
}
