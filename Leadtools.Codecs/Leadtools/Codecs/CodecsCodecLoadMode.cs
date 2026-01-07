using System;

namespace Leadtools.Codecs
{
	/// <summary>The handling mode for a file codec. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>LEADTOOLS maintains a list of codecs used for querying for the file information.</para>
	///   <para>Fixed codecs are never unloaded from the list. This makes the file detection of file formats very fast.</para>
	///   <para>Dynamic codecs are dynamically unloaded when the number of loaded codecs exceeds the number set through
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.PreloadCodecs(System.Int32,System.Int32,System.String)">RasterCodecs.PreloadCodecs</see>.</para>
	///   <para>Ignored codecs will never be used. You cannot load, save or obtain information on file formats normally handled by a
	///       codec that is ignored.</para>
	///   <para>Once you save or load a file handled by a certain codec, that codec will be permanently loaded into memory. From that
	///       point on, setting the codecs load mode has no effect.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
	// Token: 0x020001E7 RID: 487
	public enum CodecsCodecLoadMode
	{
		/// <summary>
		///       The codec is ignored. You cannot load, save or get the file information for any files normally handled by this codec.
		///       </summary>
		// Token: 0x04000670 RID: 1648
		Ignored = 2,
		/// <summary>
		///       The codec is loaded into memory and will never be unloaded. (This makes the file handling very fast).
		///       </summary>
		// Token: 0x04000671 RID: 1649
		Fixed = 1,
		/// <summary>
		///       The codec is dynamically loaded and freed as necessary.
		///       </summary>
		// Token: 0x04000672 RID: 1650
		Dynamic = 0
	}
}
