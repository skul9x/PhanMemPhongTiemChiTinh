using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides the options for loading Open XML Paper Specification (XPS) documents as a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>XML Paper Specification|XPS</keywords>
	/// <remarks>
	///   <para>Open XML Paper Specification (XPS) files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>For more information, refer to  <see cref="T:L.Topics.FileFormatsXPSFormat">File Formats - XPS Format</see>.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
	// Token: 0x0200026F RID: 623
	public class CodecsXpsLoadOptions
	{
		// Token: 0x060009E9 RID: 2537 RVA: 0x00026024 File Offset: 0x00025424
		internal CodecsXpsLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsXpsLoadOptions()
		{
		}

		// Token: 0x04000889 RID: 2185
		private CodecsOptions _owner;
	}
}
