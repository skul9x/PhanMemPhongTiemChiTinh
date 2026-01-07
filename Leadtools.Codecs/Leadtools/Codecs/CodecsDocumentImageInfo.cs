using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information specific to document images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>LEADTOOLS provides support for loading a document as a raster image. Document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
	///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
	///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.
	///       For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" /> class contains properties that specify the original document logical size on disk.
	///       This can be useful when calculating the rasterization parameters based on your application viewing needs. The
	///       <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" /> class contains the following members:</para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Member</term>
	///         <description>Description</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile" />
	///         </term>
	///         <description>
	///           <para>
	///             <strong>true</strong> if the image file or stream passed to
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> or <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> was a document file such as PDF or XPS and the other
	///       members of <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" /> are valid. <strong>false</strong>, otherwise.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth" />
	///         </term>
	///         <description>
	///           <para>The original width of the document page in <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" /></para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight" />
	///         </term>
	///         <description>
	///           <para>The original height of the document page in <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" /></para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" />
	///         </term>
	///         <description>
	///           <para>The unit for <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight" /></para>
	///         </description>
	///       </item>
	///     </list>
	///   </para>
	///   <para>These values specify the original size of the document on disk regardless of the settings of current document rasterization. The
	///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.Width">CodecsImageInfo.Width</see>, <see cref="P:Leadtools.Codecs.CodecsImageInfo.Height">CodecsImageInfo.Height</see>,
	///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.XResolution">CodecsImageInfo.XResolution</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.YResolution">CodecsImageInfo.YResolution</see> contains the size of the final rasterized document in
	///       physical units.</para>
	///   <para>The original document format is returned as usual in <see cref="P:Leadtools.Codecs.CodecsImageInfo.Format">CodecsImageInfo.Format</see>.</para>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" /> instance is returned in the
	///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.Document">CodecsImageInfo.Document</see> property of the
	///       <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object returned by all the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> or
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> methods.</para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
	// Token: 0x020001D4 RID: 468
	public class CodecsDocumentImageInfo
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsDocumentImageInfo()
		{
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x000035FC File Offset: 0x000029FC
		internal unsafe CodecsDocumentImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		/// <summary>Gets a value indicating whether the image file or stream is a document format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the image file or stream is a document format, <strong>false</strong>; otherwise.</value>
		/// <remarks>
		///   <para>When the value of <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile" /> is <strong>true</strong>, then the image file or stream passed to the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> or <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> is a document file such as PDF or XPS. The rest of
		///       the members of this class are valid and contain the original document logical size. The physical load (rasterization size) is
		///       calculated based on the current rasterization values and is stored in <see cref="P:Leadtools.Codecs.CodecsImageInfo.Width">CodecsImageInfo.Width</see>,
		///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.Height">CodecsImageInfo.Height</see>,
		///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.XResolution">CodecsImageInfo.XResolution</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsImageInfo.YResolution">CodecsImageInfo.YResolution</see>.
		///       For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
		///   <para>If the value of <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile" /> is <strong>false</strong>, then the image file or stream is a raster image
		///       such as JPEG or TIFF. These files have physical size and the rest of the values of this class should not be used.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />.</example>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00003618 File Offset: 0x00002A18
		public unsafe bool IsDocumentFile
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._fileInfo + 2188L / (long)sizeof(_FILEINFO)) != 0;
			}
		}

		/// <summary>Gets the logical width of the document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that contains the logical width of the document. This value is in <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" />.</value>
		/// <remarks>
		///   <para>The logical width and height of the document is the original size before rasterization. LEADTOOLS usually returns the logical
		///       size in inches.</para>
		///   <para>The <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth" />, <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight" /> and <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" /> properties are only valid if the
		///       value of <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile" /> is <strong>true</strong>.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />.</example>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00003640 File Offset: 0x00002A40
		public unsafe double PageWidth
		{
			get
			{
				return *(double*)(this._fileInfo + 2192L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the logical height of the document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that contains the logical height of the document. This value is in <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" />.</value>
		/// <remarks>
		///   <para>The logical width and height of the document is the original size before rasterization. LEADTOOLS usually returns the logical
		///       size in inches.</para>
		///   <para>The <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth" />, <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight" /> and <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" /> properties are only valid if the
		///       value of <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile" /> is <strong>true</strong>.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />.</example>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00003660 File Offset: 0x00002A60
		public unsafe double PageHeight
		{
			get
			{
				return *(double*)(this._fileInfo + 2200L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the unit of the logical width and height of this document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit" /> enumeration member that specifies the unit for
		///       <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight" />.</value>
		/// <remarks>
		///   <para>The logical width and height of the document is the original size before rasterization. LEADTOOLS usually returns the logical
		///       size in inches.</para>
		///   <para>The <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth" />, <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight" /> and <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.Unit" /> properties are only valid if the
		///       value of <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile" /> is <strong>true</strong>.</para>
		///   <para>Possible values are:</para>
		///   <list type="table">
		///     <listheader>
		///       <term>Value</term>
		///       <description>Description</description>
		///     </listheader>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Pixel</see>
		///       </term>
		///       <description>
		///         <para>The page width and height are in pixels</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Inch</see>
		///       </term>
		///       <description>
		///         <para>The page width and height are in inches</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Millimeter</see>
		///       </term>
		///       <description>
		///         <para>The page width and height are in millimeters</para>
		///       </description>
		///     </item>
		///   </list>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />.</example>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00003680 File Offset: 0x00002A80
		public unsafe CodecsRasterizeDocumentUnit Unit
		{
			get
			{
				return (CodecsRasterizeDocumentUnit)(*(int*)(this._fileInfo + 2208L / (long)sizeof(_FILEINFO)));
			}
		}

		// Token: 0x0400061E RID: 1566
		private unsafe _FILEINFO* _fileInfo;
	}
}
