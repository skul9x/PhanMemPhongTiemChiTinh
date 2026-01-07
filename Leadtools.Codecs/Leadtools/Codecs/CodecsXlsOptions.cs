using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides the options for loading or saving a Microsoft Excel 2003 (XLS) document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>XLS</keywords>
	/// <remarks>
	///   <para>Microsoft Excel 2003 (XLS) documents have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>Currently, LEADTOOLS does not support saving a raster image as a XLS document.</para>
	///   <para>For more information, refer to 
	///       <see cref="T:L.Topics.FileFormatsXLS">File Formats - XLS Format</see>.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXlsLoadOptions" />.</example>
	// Token: 0x02000273 RID: 627
	public class CodecsXlsOptions
	{
		// Token: 0x060009FD RID: 2557 RVA: 0x00025FFC File Offset: 0x000253FC
		internal CodecsXlsOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsXlsLoadOptions(owner);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsXlsOptions()
		{
		}

		/// <summary>Get the object to set the options for loading Microsoft Excel 2003 (XLS) documents as a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>XLS</keywords>
		/// <value>The XLS options used to load Microsoft Excel 2003 (XLS) documents as a raster image..</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXlsLoadOptions" />.</example>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0001BD34 File Offset: 0x0001B134
		public CodecsXlsLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x0400088F RID: 2191
		private CodecsOptions _owner;

		// Token: 0x04000890 RID: 2192
		private CodecsXlsLoadOptions _load;
	}
}
