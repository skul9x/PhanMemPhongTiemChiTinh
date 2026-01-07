using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the type of text encoding to perform when saving PDF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsPdfTextEncoding" /> enumeration is used as the type for the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.TextEncoding">CodecsPdfSaveOptions.TextEncoding</see>
	///       property.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
	// Token: 0x02000283 RID: 643
	public enum CodecsPdfTextEncoding
	{
		/// <summary>
		///       Use ASCII HEX text encoding technique.
		///       </summary>
		// Token: 0x040008CA RID: 2250
		Hex = 2,
		/// <summary>
		///       Use ASCII 85 text encoding algorithm.
		///       </summary>
		// Token: 0x040008CB RID: 2251
		Base85 = 1,
		/// <summary>
		///       No text encoding at all.
		///       </summary>
		// Token: 0x040008CC RID: 2252
		None = 0
	}
}
