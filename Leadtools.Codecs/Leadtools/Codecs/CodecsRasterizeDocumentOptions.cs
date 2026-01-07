using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides support for loading or saving a document file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>LEADTOOLS provides support for loading a document as a raster image. Document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX ,XLS/XLSX, RTF and Text
	///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
	///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
	// Token: 0x02000277 RID: 631
	public class CodecsRasterizeDocumentOptions
	{
		// Token: 0x06000A23 RID: 2595 RVA: 0x00024474 File Offset: 0x00023874
		internal CodecsRasterizeDocumentOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsRasterizeDocumentLoadOptions(owner);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsRasterizeDocumentOptions()
		{
		}

		/// <summary>Gets the object used to set the options for loading a document file as a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An instance of <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" /> object that contains the options
		///       to use for loading a document file as a raster image.</value>
		/// <remarks>
		///   <para>LEADTOOLS provides support for loading a document as a raster image. Documents formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
		///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
		///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0001C054 File Offset: 0x0001B454
		public CodecsRasterizeDocumentLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000895 RID: 2197
		private CodecsOptions _owner;

		// Token: 0x04000896 RID: 2198
		private CodecsRasterizeDocumentLoadOptions _load;
	}
}
