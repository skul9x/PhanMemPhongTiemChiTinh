using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the transform to perform. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.Transform(System.String,System.String,Leadtools.Codecs.CodecsTransformFlags,System.Int32,Leadtools.Codecs.CodecsTransformMarkerCallback)">RasterCodecs.Transform</see>.</example>
	// Token: 0x02000220 RID: 544
	[Flags]
	public enum CodecsTransformFlags
	{
		/// <summary>
		///       None.
		///       </summary>
		// Token: 0x04000807 RID: 2055
		None = 0,
		/// <summary>
		///       Flip the image vertically.
		///       </summary>
		// Token: 0x04000808 RID: 2056
		Reverse = 2,
		/// <summary>
		///       Flip the image vertically.
		///       </summary>
		// Token: 0x04000809 RID: 2057
		Flip = 1,
		/// <summary>
		///       Rotate the image 270 degrees.
		///       </summary>
		// Token: 0x0400080A RID: 2058
		Rotate270 = 12,
		/// <summary>
		///       Rotate the image 190 degrees.
		///       </summary>
		// Token: 0x0400080B RID: 2059
		Rotate180 = 8,
		/// <summary>
		///       Rotate the image 90 degrees.
		///       </summary>
		// Token: 0x0400080C RID: 2060
		Rotate90 = 4
	}
}
