using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the action to take when processing a marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.Transform(System.String,System.String,Leadtools.Codecs.CodecsTransformFlags,System.Int32,Leadtools.Codecs.CodecsTransformMarkerCallback)">RasterCodecs.Transform</see>.</example>
	// Token: 0x02000221 RID: 545
	public enum CodecsTransformMarkerAction
	{
		/// <summary>
		///       Abort the process.
		///       </summary>
		// Token: 0x0400080E RID: 2062
		Abort = 2,
		/// <summary>
		///       Default.  Pass to LEADTOOLS for normal processing.
		///       </summary>
		// Token: 0x0400080F RID: 2063
		Default = 0,
		/// <summary>
		///       Ignore this marker.
		///       </summary>
		// Token: 0x04000810 RID: 2064
		Ignore
	}
}
